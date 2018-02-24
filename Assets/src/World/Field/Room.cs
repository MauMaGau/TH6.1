namespace Mars.World
{
    using UnityEngine;
    using System.Collections.Generic;
    using System.Linq;

    public class Room
    {
        public List<Vector2> Boundary;
        public List<Vector2> Members;
        public int MembersCount;
        public Vector2[] Bounds;
        public List<Building.Furniture.Light> Lights = new List<Building.Furniture.Light>();

        public Room(int startX, int startY, List<Vector2> boundary, List<Vector2> members, int membersCount, Vector2[] bounds, List<Building.Furniture.Light> lights)
        {
            Boundary = boundary;
            Members = members;
            membersCount = MembersCount;
            Bounds = bounds;
            Lights = lights;

            World.Instance.Rooms.Add(Bounds, this);

            DrawFloor();
        }

        public bool IsIn(int x, int y)
        {
            return Members.Contains(new Vector2(x, y));
        }

        public void AddLight(Mars.Building.Furniture.Light light)
        {
            if (Lights.Contains(light))
            {
                return;
            }

            Lights.Add(light);
        }

        public int TotalLight()
        {
            return Lights.Count; // TODO: Have a light value for each type of light
        }

        public float LightPercentAtPoint(int x, int y)
        {
            float score = 0f;
            float maxDistanceFromLight = 50f; // cheapDistance doesn't return a tile distance
            int maxLights = 2; // The maximum efficiency - eg two lights next to the plant

            foreach (Building.Furniture.Light light in Lights)
            {
                if (!light.Enabled)
                {
                    continue;
                }

                float distance = Utility.CheapDistance(x, y, light.PosX, light.PosY);

                if (distance <= maxDistanceFromLight)
                {
                    score += (maxDistanceFromLight - distance);
                }
            }

            float lightPercent = (float)Utility.PercentageOf(score, maxLights * maxDistanceFromLight, 2);

            return lightPercent > 100f ? 100f : lightPercent;
        }

        public static Room Create(int startX, int startY)
        {
            // Is a wall?
            if (World.Instance.AirBlockingTypes.Contains(World.Instance.GetTileBuildingValue(startX, startY)))
            {
                return null;
            }

            // Already a room here?
            if (World.Instance.GetRoom(startX, startY) != null)
            {
                // Room already exists
                return null;
            }

            World.Instance.DebugField3.Add(new Vector2(startX, startY));

            Dictionary<Vector2, List<int>> partiallyChecked = new Dictionary<Vector2, List<int>>();
            List<Vector2> boundary = new List<Vector2>();
            List<Vector2> members = new List<Vector2>();
            List<Building.Furniture.Light> lights = new List<Building.Furniture.Light>();
            int membersCount = 0;
            Vector2[] bounds = new Vector2[2] { new Vector2(startX, startY), new Vector2(startX, startY) };
            List<Vector2> checkedTiles = new List<Vector2>();
            Vector2 currentTile = new Vector2();

            partiallyChecked.Add(new Vector2(startX, startY), new List<int>());

            int safety = 0;
            int max = 300;
            while (partiallyChecked.Count > 0 && safety < max)
            {
                CheckTile((int)partiallyChecked.First().Key.x, (int)partiallyChecked.First().Key.y, currentTile, partiallyChecked, boundary, checkedTiles, bounds, members, membersCount, lights);

                safety++;
            }

            if (safety == max)
            {
                // We haven't found containing walls
                return null;
            }

            // A room has been found
            return new Room(startX, startY, boundary, members, membersCount, bounds, lights);
        }

        public void Delete()
        {
            World.Instance.Rooms.Remove(Bounds);
        }

        protected static void CheckTile(int x, int y, Vector2 currentTile, Dictionary<Vector2, List<int>> partiallyChecked, List<Vector2> boundary, List<Vector2> checkedTiles, Vector2[] bounds, List<Vector2> members, int membersCount, List<Building.Furniture.Light> lights)
        {
            currentTile.x = x;
            currentTile.y = y;

            Vector2 tile = new Vector2();

            // Is a wall
            byte value = World.Instance.GetTileBuildingValue(x, y);

            if (World.Instance.LightEmittingTypes.Contains(value))
            {
                checkedTiles.Add(currentTile);

                lights.Add(World.Instance.GetBuilding(x, y) as Building.Furniture.Light);
            }

            if (World.Instance.AirBlockingTypes.Contains(value))
            {
                boundary.Add(new Vector2(x, y));

                checkedTiles.Add(currentTile);

                partiallyChecked.Remove(currentTile);

                return;
            }

            UpdateBounds(x, y, bounds);

            members.Add(currentTile);

            membersCount++;

            if (!partiallyChecked.ContainsKey(currentTile))
            {
                partiallyChecked.Add(currentTile, new List<int>());
            }

            List<int> dirsToSkip = partiallyChecked[currentTile];
            
            // Pick a direction to move to
            for (int dir=0; dir < 8; dir++)
            {
                // We've already checked this direction
                if (dirsToSkip.Contains(dir))
                {
                    continue;
                }

                // Get tile to check
                Vector2 vector = World.Instance.DirectionToCoords(dir);

                tile.x = x + vector.x;
                tile.y = y + vector.y;
                
                // Record that we've checked the new direction
                dirsToSkip.Add(dir);

                // Tile has already been checked
                if (checkedTiles.Contains(tile))
                {
                    continue;
                }

                // Add the tile to the list of tiles to check
                if (!partiallyChecked.ContainsKey(tile))
                {
                    partiallyChecked.Add(tile, new List<int>());
                }
            }

            partiallyChecked[currentTile] = dirsToSkip;

            // Mark current tile as fully checked if we've looked in every direction
            if (partiallyChecked[currentTile].Count == 8)
            {
                checkedTiles.Add(currentTile);

                partiallyChecked.Remove(currentTile);
            }
        }

        public static int AdjoiningWalls(int x, int y)
        {
            int numberOfWalls = 0;

            for (int dir = 0; dir < 8; dir++)
            {
                // Get tile to check
                Vector2 vector = World.Instance.DirectionToCoords(dir);

                if (World.Instance.AirBlockingTypes.Contains(World.Instance.GetTileBuildingValue((int)(x + vector.x), (int)(y + vector.y))))
                {
                    numberOfWalls++;
                }
            }
            
            return numberOfWalls;
        }

        /*   1
         * 0
         */
        protected static void UpdateBounds(int x, int y, Vector2[] bounds)
        {
            if (x < bounds[0].x)
            {
                bounds[0].x = x;
            }

            if (x > bounds[1].x)
            {
                bounds[1].x = x;
            }

            if (y < bounds[0].y)
            {
                bounds[0].y = y;
            }

            if (y > bounds[1].y)
            {
                bounds[1].y = y;
            }
        }

        protected void DrawFloor()
        {
            foreach (Vector2 tile in Members)
            {
                World.Instance.SetTileValue((int)tile.x, (int)tile.y, 255);
            }

            // Add floor on left and bottom & bottom left & top right walls
            foreach (Vector2 tile in Boundary)
            {
                bool l = !World.Instance.IsWallConnecting((int)tile.x - 1, (int)tile.y);
                bool b = !World.Instance.IsWallConnecting((int)tile.x, (int)tile.y - 1);
                
                if (World.Instance.GetRoom((int)tile.x, (int)tile.y + 1) != null ||
                    World.Instance.GetRoom((int)tile.x + 1, (int)tile.y) != null ||
                    (l && b)
                )
                {
                    World.Instance.SetTileValue((int)tile.x, (int)tile.y, 255);
                }
            }
        }

    }
}
