namespace Mars.World
{
    using Mars.Subscriber;
    using Mars.Building;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class Field : IFieldPublisher, IWallObserver
    {
        public Dictionary<ResourceType, byte> Values = new Dictionary<ResourceType, byte>();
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

            FieldObservers.Add(World);

            if (!Build(startX, startY))
            {
                Delete();
            } else
            {
                Contained = true;

                FieldCreated();
            }
        }
        
        public byte ValueAmount(ResourceType type)
        {
            if (!Values.ContainsKey(type))
            {
                return 0;
            }

            return Values[type];
        }

        public float ValuePercent(ResourceType type)
        {
            if (!ValuesPerSquare.ContainsKey(type))
            {
                return 0;
            }

            if (type == ResourceType.pressure)
            {
                return (byte)ValuesPerSquare[ResourceType.pressure];
            }

            return (byte)((ValuesPerSquare[type] / ValuesPerSquare[ResourceType.pressure]) * 100);
        }

        //public float ValueAmountPerSquare(ResourceType type)
        //{
        //    float total = ValueAmount(type);

        //    return total / MembersCount;
        //}

        public int AddValue(ResourceType type, byte amount)
        {
            byte leftover = 0;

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

            ValuesPerSquare[type] = (float)Values[type] / MembersCount;

            UpdatePressure();

            return leftover;
        }

        public byte TakeValue(ResourceType type, byte amount)
        {
            byte take = 0;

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

        public bool IsBreathable()
        {
            if (ValuesPerSquare.ContainsKey(ResourceType.pressure) && ValuesPerSquare.ContainsKey(ResourceType.oxygen) && ValuesPerSquare[ResourceType.pressure] > 1)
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

        public void Equalize(Field otherField)
        {
            Dictionary<ResourceType, byte> currentValues = new Dictionary<ResourceType, byte>(Values);

            foreach (KeyValuePair<ResourceType, byte> kv in currentValues)
            {
                if (otherField.ValueAmount(kv.Key) < ValueAmount(kv.Key) - 1)
                {
                    otherField.AddValue(kv.Key, TakeValue(kv.Key, 1));
                }
            }

            currentValues = new Dictionary<ResourceType, byte>(otherField.Values);

            foreach (KeyValuePair<ResourceType, byte> kv in currentValues)
            {
                if (ValueAmount(kv.Key) < otherField.ValueAmount(kv.Key) - 1)
                {
                    AddValue(kv.Key, otherField.TakeValue(kv.Key, 1));
                }
            }
        }

        public void Depressurise()
        {
            Dictionary<ResourceType, byte> currentValues = new Dictionary<ResourceType, byte>(Values);

            foreach (KeyValuePair<ResourceType, byte> kv in currentValues)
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

            if (value == 10 || value == 11 || value == 12)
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
            foreach (IFieldObserver observer in FieldObservers)
            {
                observer.FieldCreated(this);
            }
        }

        public void FieldDeleted()
        {
            Debug.Log("Deleted");
            int i = 0;

            foreach (IFieldObserver observer in FieldObservers)
            {
                observer.FieldDeleted(this);

                i++;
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
            Delete();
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
