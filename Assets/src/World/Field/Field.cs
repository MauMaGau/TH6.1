namespace Mars.World
{
    using Mars.Subscriber;
    using Mars.Building;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Pathfind;
    public class Field : IFieldPublisher, IWallObserver
    {
        public Dictionary<ResourceType, float> Values = new Dictionary<ResourceType, float>();
        public Dictionary<ResourceType, float> ValuesPerSquare = new Dictionary<ResourceType, float>();
        public List<Vector2> Boundary;
        public List<Vector2> Members;
        public int MembersCount;
        public Vector2[] Bounds;
        public bool Contained; // If the build was successful and we have a steady (contained) field @TODO this should be replaced by the field uninstantiating
        protected List<Vector2> Checked;
        protected Dictionary<Vector2, List<int>> PartiallyChecked;
        protected World World;
        protected List<Chunk> Chunks;
        protected List<IFieldObserver> FieldObservers = new List<IFieldObserver>();
        protected byte[] EdgeTypes;

        protected Vector2 CurrentTile;
        protected Vector2 Vector;
        protected Vector2 Tile;

        public Field(int startX, int startY, byte[] edgeTypes)
        {
            EdgeTypes = edgeTypes;

            World = GameObject.Find("Mars").GetComponent<World>();

            Create(startX, startY);
        }

        public void Create(int startX, int startY)
        {
            if (!Build(startX, startY))
            {
                Delete();
            }
            else
            {
                Contained = true;

                FieldCreated();
            }
        }

        public void MergeValues(Field field)
        {
            foreach(KeyValuePair<ResourceType, float> kv in field.Values)
            {
                if (!Values.ContainsKey(kv.Key))
                {
                    Values.Add(kv.Key, kv.Value);
                }
                else
                {
                    Values[kv.Key] += kv.Value;
                }
            }

            UpdatePressure();
        }

        public float ValueAmount(ResourceType type)
        {
            if (!Values.ContainsKey(type))
            {
                return 0;
            }

            return Values[type];
        }

        public float ValuePerSquare(ResourceType type)
        {
            if (!ValuesPerSquare.ContainsKey(type))
            {
                return 0f;
            }

            return ValuesPerSquare[type];
        }

        public float ValuePercent(ResourceType type)
        {
            if (!ValuesPerSquare.ContainsKey(type))
            {
                return 0f;
            }

            if (type == ResourceType.pressure)
            {
                return ValuesPerSquare[ResourceType.pressure];
            }

            if (!ValuesPerSquare.ContainsKey(ResourceType.pressure))
            {
                UpdatePressure();
            }

            return ((ValuesPerSquare[type] / ValuesPerSquare[ResourceType.pressure]) * 100);
        }

        public float AddValue(ResourceType type, float amount)
        {
            float leftover = 0;

            if (!Values.ContainsKey(type))
            {
                Values.Add(type, 0);

                ValuesPerSquare.Add(type, 0);
            }

            if (Values[type] + amount < 255)
            {
                Values[type] += amount;
            }
            else
            {
                leftover = (byte)(255 - Values[type]);

                Values[type] = 255;
            }

            ValuesPerSquare[type] = Values[type] / MembersCount;

            UpdatePressure();

            return leftover;
        }

        public float TakeValue(ResourceType type, byte amount)
        {
            float take = 0;

            if (!Values.ContainsKey(type))
            {
                return take;
            }

            if (Values[type] >= amount)
            {
                take = amount;

                Values[type] -= amount;
            }
            else
            {
                take = Values[type];

                Values[type] = 0;
            }

            ValuesPerSquare[type] = Values[type] / MembersCount;

            UpdatePressure();

            return take;
        }

        public void SetValue(ResourceType type, float amount)
        {
            if (!Values.ContainsKey(type))
            {
                Values.Add(type, amount);
            }
            else
            {
                Values[type] = amount;
            }

            ValuesPerSquare[type] = Values[type] / MembersCount;
        }

        public void SetPercentPerSquare(ResourceType type, float amount)
        {
            amount = amount * MembersCount;

            SetValue(type, amount);
        }

        public bool IsBreathable()
        {
            if (ValuesPerSquare.ContainsKey(ResourceType.pressure) && ValuesPerSquare.ContainsKey(ResourceType.oxygen) && ValuesPerSquare[ResourceType.pressure] > 0.8f)
            {
                return ValuePercent(ResourceType.oxygen) > 10 && ValuePercent(ResourceType.oxygen) < 30;
            }

            return false;
        }

        public bool IsIn(int x, int y)
        {
            return Members.Contains(new Vector2(x, y));
        }

        public bool Build(int startX, int startY)
        {
            PartiallyChecked = new Dictionary<Vector2, List<int>>();
            Boundary = new List<Vector2>();
            Members = new List<Vector2>();
            MembersCount = 0;
            Bounds = new Vector2[2] { new Vector2(startX, startY), new Vector2(startX, startY) };
            Checked = new List<Vector2>();
            Chunks = new List<Chunk>();
            CurrentTile = new Vector2();

            PartiallyChecked.Add(new Vector2(startX, startY), new List<int>());

            int safety = 0;
            int max = 500;
            while (PartiallyChecked.Count > 0 && safety < max)
            {
                CheckTile((int)PartiallyChecked.First().Key.x, (int)PartiallyChecked.First().Key.y);

                safety++;
            }

            if (safety == max)
            {
                // We haven't found containing walls
                return false;
            }

            PopulateChunks();

            AddObservers();

            SubscribeToWalls();

            return true;
        }

        public void Delete()
        {
            Contained = false;

            FieldDeleted();
        }

        // TODO: This should be proportional to tile area of each field
        public void Equalize(Field otherField)
        {
            Debug.Log("Equalizing");

            if (otherField == this)
            {
                Debug.LogError("Same field");
            }

            int thisArea = Members.Count();
            int otherArea = otherField.Members.Count();

            Dictionary<ResourceType, float> currentValues = new Dictionary<ResourceType, float>(Values);

            foreach (KeyValuePair<ResourceType, float> kv in otherField.Values)
            {
                if (!currentValues.ContainsKey(kv.Key))
                {
                    currentValues.Add(kv.Key, kv.Value);
                }
                else
                {
                    currentValues[kv.Key] += kv.Value;
                }
            }

            // Equalize all our resources...
            foreach (KeyValuePair<ResourceType, float> kv in currentValues)
            {
                if (kv.Key == ResourceType.pressure)
                {
                    continue;
                }

                float totalValuePerSquare = kv.Value / (thisArea + otherArea);

                otherField.SetValue(kv.Key, otherArea * totalValuePerSquare);

                SetValue(kv.Key, thisArea * totalValuePerSquare);
            }


            UpdatePressure();
            otherField.UpdatePressure();
        }

        public void Depressurise()
        {
            Debug.Log("Despressurising");
            Dictionary<ResourceType, float> currentValues = new Dictionary<ResourceType, float>(Values);

            foreach (KeyValuePair<ResourceType, float> kv in currentValues)
            {
                TakeValue(kv.Key, 1);
            }
        }

        protected void CheckTile(int x, int y)
        {
            CurrentTile.x = x;
            CurrentTile.y = y;

            // Is a wall
            byte value = World.GetTileBuildingValue(x, y);

            if (World.AirBlockingTypes.Contains(value))
            {
                Boundary.Add(new Vector2(x, y));

                Checked.Add(CurrentTile);

                PartiallyChecked.Remove(CurrentTile);

                return;
            }

            UpdateBounds(x, y);

            Members.Add(CurrentTile);

            MembersCount++;

            if (!PartiallyChecked.ContainsKey(CurrentTile))
            {
                PartiallyChecked.Add(CurrentTile, new List<int>());
            }

            List<int> dirsToSkip = PartiallyChecked[CurrentTile];
            
            // Pick a direction to move to
            for (int dir=0; dir < 8; dir++)
            {
                // We've already checked this direction
                if (dirsToSkip.Contains(dir))
                {
                    continue;
                }

                // Get tile to check
                Vector = World.DirectionToCoords(dir);

                Tile.x = x + Vector.x;
                Tile.y = y + Vector.y;
                
                // Record that we've checked the new direction
                dirsToSkip.Add(dir);

                // Tile has already been checked
                if (Checked.Contains(Tile))
                {
                    continue;
                }

                // Add the tile to the list of tiles to check
                if (!PartiallyChecked.ContainsKey(Tile))
                {
                    PartiallyChecked.Add(Tile, new List<int>());
                }
            }
            PartiallyChecked[CurrentTile] = dirsToSkip;

            // Mark current tile as fully checked if we've looked in every direction
            if (PartiallyChecked[CurrentTile].Count == 8)
            {
                Checked.Add(CurrentTile);

                PartiallyChecked.Remove(CurrentTile);
            }

            // Tile is fully checked
            //if (!Checked.Contains(CurrentTile))
            //{
            //    Debug.Log("It went wrong");
            //}
        }

        /*   1
         * 0
         */
        protected void UpdateBounds(int x, int y)
        {
            if (x < Bounds[0].x)
            {
                Bounds[0].x = x;
            }

            if (x > Bounds[1].x)
            {
                Bounds[1].x = x;
            }

            if (y < Bounds[0].y)
            {
                Bounds[0].y = y;
            }

            if (y > Bounds[1].y)
            {
                Bounds[1].y = y;
            }
        }

        protected void UpdatePressure()
        {
            float pressure = 0;

            foreach (KeyValuePair<ResourceType, float> kv in ValuesPerSquare.Where(v => v.Key != ResourceType.pressure))
            {
                pressure += kv.Value;
            }

            if (pressure < 0)
            {
                pressure = 0;
            }

            if (pressure > 255)
            {
                pressure = 255;
            }

            if (!ValuesPerSquare.ContainsKey(ResourceType.pressure))
            {
                ValuesPerSquare.Add(ResourceType.pressure, 0);
            }

            ValuesPerSquare[ResourceType.pressure] = pressure;
        }

        public void AddObservers()
        {
            FieldObservers.Add(World);

            foreach (Chunk chunk in Chunks)
            {
                foreach (KeyValuePair<Vector2, Building> building in chunk.Buildings)
                {
                    if (Members.Contains(new Vector2(building.Value.PosX, building.Value.PosY)))
                    {
                        Type[] interfaces = building.Value.GetType().GetInterfaces();

                        foreach (Type i in interfaces)
                        {
                            if (i == typeof(IFieldObserver))
                            {
                                FieldObservers.Add((IFieldObserver)building.Value);
                            }
                        }
                    }
                }
            }
        }

        public void RegisterObserver(IFieldObserver observer)
        {
            FieldObservers.Add(observer);
        }

        public void UnsubscribeObserver(IFieldObserver observer)
        {
            FieldObservers.Remove(observer);
        }

        public void FieldCreated()
        {
            if (FieldObservers == null)
            {
                return;
            }

            foreach (IFieldObserver observer in FieldObservers)
            {
                observer.FieldCreated(this);
            }
        }

        public void FieldDeleted()
        {
            if (FieldObservers == null)
            {
                return;
            }

            foreach (IFieldObserver observer in FieldObservers)
            {
                observer.FieldDeleted(this);
            }
        }

        protected void PopulateChunks()
        {
            int startX = (int)Bounds[0].x / Chunk.Size;
            int startY = (int)Bounds[0].y / Chunk.Size;
            int endX = (int)Bounds[1].x / Chunk.Size;
            int endY = (int)Bounds[1].y / Chunk.Size;

            int x = startX;
            int y = startY;
            int safety = 0;

            Chunks.Add(World.GetChunk(x, y));

            while (x <= endX && y <= endY && safety < 100)
            {
                x++;

                Chunks.Add(World.GetChunk(x, y));

                if (y == endY)
                {
                    y++;
                    x = startX;
                }

                safety++;
            }
        }

        /**
         * Delete this field whenever a new building we're subscribed to is created within it
         * A new one will be created in its place
         */
        public void ObserverUpdate(Building building)
        {
            Field nwf = building.NorthWestField();
            Field sef = building.SouthEastField();
            bool horizontal = building.Horizontal();

            int nwX = building.PosX + (horizontal ? 0 : -1);
            int nwY = building.PosY + (horizontal ? 1 : 0);
            int seX = building.PosX + (horizontal ? 0 : 1);
            int seY = building.PosY + (horizontal ? -1 : 0);

            if (nwf == null && sef == null)
            {
                Debug.LogError("Why are they both null - where's this field?!");
            }

            // If not surrounded by fields then recreate this field and we're done
            if (nwf == null)
            {
                sef.Create(nwX, nwY);

                return;
            }

            if (sef == null)
            {
                nwf.Create(seX, seY);

                return;
            }

            // Pathfind from nw to se
            AStar pathfinder = new AStar(nwX, nwY, seX, seY, false);

            List<Vector2> path = pathfinder.Path;

            // if !path recreate nw
            if (path.Count < 1)
            {
                // nwf and sef are seperated
                if (nwf == sef)
                {
                    // create new se field
                    sef = new Field(seX, seY, World.AirBlockingTypes);
                }
                else
                {
                    sef.Create(seX, seY);
                }

                // Update nwf
                nwf.Create(nwX, nwY);
                
                // split nw values to se values proportionally
                nwf.Equalize(sef);

            }
            else
            {
                // nwf and sef are still connected
                if (!nwf.Equals(sef))
                {
                    // If they're two different fields merge and delete one
                    nwf.MergeValues(sef);

                    sef.Delete();
                }

                nwf.Create(nwX, nwY);
            }
        }

        public void SubscribeToWalls()
        {
            foreach (Vector2 tile in Boundary)
            {
                Building building = World.GetBuilding((int)tile.x, (int)tile.y);
                if (building.GetType().GetInterface("IWallPublisher") != null)
                {
                    IWallPublisher publisher = (IWallPublisher)building;
                    publisher.RegisterObserver(this);
                }
            }
        }
    }
}
