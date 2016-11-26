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
        public byte OxygenValue; // 0 - 100%
        public byte PressureValue;
        public byte TemperatureValue; // 128 = 0, increments of 1 byte = 0.5 c

        public List<Vector2> Boundary;
        public List<Vector2> Members;
        public Vector2[] Bounds;
        public bool Contained; // If the build was successful and we have a steady (contained) field @TODO this should be replaced by the field uninstantiating
        protected List<Vector2> Checked;
        protected Dictionary<Vector2, List<int>> PartiallyChecked;
        protected World World;
        protected List<Chunk> Chunks;
        protected List<IFieldObserver> FieldObservers = new List<IFieldObserver>();
        protected byte[] EdgeTypes;

        public Field(int startX, int startY, byte[] edgeTypes)
        {
            EdgeTypes = edgeTypes;

            World = GameObject.Find("Mars").GetComponent<World>();

            FieldObservers.Add(World);
            Debug.Log("Field started");
            if(!Build(startX, startY))
            {
                Delete();
            } else
            {
                Contained = true;
                FieldCreated();
            }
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
            Bounds = new Vector2[2] { new Vector2(startX, startY), new Vector2(startX, startY) };
            Checked = new List<Vector2>();
            Chunks = new List<Chunk>();

            PartiallyChecked.Add(new Vector2(startX, startY), new List<int>());

            int safety = 0;
            int max = 1000;
            while (PartiallyChecked.Count > 0 && safety < max)
            {
                CheckTile((int)PartiallyChecked.First().Key.x, (int)PartiallyChecked.First().Key.y);

                safety++;
            }
            Debug.Log(safety);
            if (safety == max)
            {
                Debug.Log("Field failed to create");
                // We haven't found containing walls
                return false;
            }

            PopulateChunks();

            AddObservers();

            SubscribeToWalls();
            Debug.Log("Field Finished Creating Successfully");
            return true;
        }

        public void Delete()
        {
            Contained = false;
            FieldDeleted();
        }

        public void CheckTile(int x, int y)
        {
            Vector2 currentTile = new Vector2(x, y);

            // Is a wall
            if (EdgeTypes.Contains(World.GetTileBuildingValue(x, y)))
            {
                Boundary.Add(new Vector2(x, y));

                Checked.Add(currentTile);

                PartiallyChecked.Remove(currentTile);

                return;
            }

            UpdateBounds(x, y);

            Members.Add(currentTile);

            if (!PartiallyChecked.ContainsKey(currentTile))
            {
                PartiallyChecked.Add(currentTile, new List<int>());
            }

            // Pick a direction to move to
            for (int dir=0; dir < 8; dir++)
            {
                // We've already checked this direction
                if (PartiallyChecked[currentTile].Contains(dir))
                {
                    continue;
                }

                // Get tile to check
                Vector2 vector = World.DirectionToCoords(dir);

                Vector2 tile = new Vector2(x + vector.x, y + vector.y);
                
                // Record that we've checked the new direction
                PartiallyChecked[currentTile].Add(dir);

                // Tile has already been checked
                if (Checked.Contains(tile))
                {
                    continue;
                }

                // Add the tile to the list of tiles to check
                if (!PartiallyChecked.ContainsKey(tile))
                {
                    PartiallyChecked.Add(tile, new List<int>());
                }
            }

            // Mark current tile as fully checked if we've looked in every direction
            if (PartiallyChecked[currentTile].Count == 8)
            {
                Checked.Add(currentTile);

                PartiallyChecked.Remove(currentTile);
            }

            // Tile is fully checked
            if (!Checked.Contains(currentTile))
            {
                Debug.Log("It went wrong");
            }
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
            int i = 0;
            foreach (IFieldObserver observer in FieldObservers)
            {
                observer.FieldDeleted(this);
                i++;
            }

            Debug.Log("Tell "+i+" observers");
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
            Debug.Log(safety);
        }

        /**
         * Delete this field whenever a new building we're subscribed to is created within it
         * A new one will be created in its place
         */
        public void ObserverUpdate(Building building)
        {
            Debug.Log("forget me and let me die!");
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
