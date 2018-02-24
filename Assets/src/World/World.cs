namespace Mars.World
{
    using Mars.Building;
    using Mars.Subscriber;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System;
    using Power;
    using Item;
    using Item.Wearable;
    using Building.Power;
    using System.Linq;
    using Mars.Utility;

    public class World : Singleton<World>, IFieldObserver
    {
        public Reference Reference;

        public GameObject PFChunk;

        /* 2,0 2,1 2,2
         * 1,0 1,1 1,2
         * 0,0 0,1 0,2
         */
        public Chunk[,] ActiveChunks;
        public GameObject CenterChunkGo;
        public Chunk CenterChunk;

        /* 32
         * 01
         */
        public Dictionary<Vector2, Chunk> LoadedChunks;
        public Vector2[] Bounds;

        public JobQueue JobQueue = new JobQueue();

        /* Airfields, keyed by bottom left and top right bounds
         * 
         */
        public Dictionary<Vector2[], Field> Fields;
        public Dictionary<Vector2[], Room> Rooms;

        public bool DebugMode = false;
        public List<Vector2> DebugField;
        public List<Vector2> DebugField2;
        public List<Vector2> DebugField3;
        public int FieldCount;
        public int RoomCount;

        public List<Circuit> Circuits;
        public int CircuitCount;

        public List<Mars.Building.Storage.Storage> Storages;
        public List<Building> Buildings = new List<Building>();
        protected List<Vector2> ReservedBuildings = new List<Vector2>();

        public byte[] MovementBlockingTypes;
        public byte[] AirBlockingTypes;
        public byte[] LightEmittingTypes;
        public byte[] WallConnectingTypes;
        public byte[] DoorTypes;

        public const int TerrainLayer = 8;
        public const int CharacterLayer = 9;

        public byte BuildingPlaceholderValue;
        public byte BuildingPlaceholderSpriteValue;
        protected string[] buildingSpriteSheets = new string[256];
        protected string[] secondarySpriteSheets;
        protected string[] itemSpriteSheets;
        protected string[] resourceSpriteSheets;
        protected int MaxHorChunks = 5;
        protected int MaxVertChunks = 5;

        public string[] BuildingSpriteSheets
        {
            get
            {
                return buildingSpriteSheets;
            }
        }

        public string[] SecondarySpriteSheets
        {
            get
            {
                return secondarySpriteSheets;
            }
        }

        public string[] ItemSpriteSheets
        {
            get
            {
                return itemSpriteSheets;
            }
        }

        public string[] ResourceSpriteSheets
        {
            get
            {
                return resourceSpriteSheets;
            }
        }

        // Use this for initialization
        public void Awake()
        {
            Reference = ScriptableObject.CreateInstance(typeof(Reference)) as Reference;
            Reference.Init();

            SetBuildingSpriteSheets();
            SetSecondarySpriteSheets();
            SetItemSpriteSheets();
            SetResourceSpriteSheets();

            LoadedChunks = new Dictionary<Vector2, Chunk>();
            Fields = new Dictionary<Vector2[], Field>();
            Rooms = new Dictionary<Vector2[], Room>();
            Circuits = new List<Circuit>();
            Storages = new List<Mars.Building.Storage.Storage>();
            ActiveChunks = new Chunk[MaxHorChunks, MaxVertChunks];

            for (int x = 0; x < MaxHorChunks; x++)
            {
                for (int y = 0; y < MaxVertChunks; y++)
                {
                    Chunk chunk = CreateChunk(new Vector3(x * Chunk.Size, y * Chunk.Size));

                    ActiveChunks[x, y] = chunk;

                    if (x == 2 && y == 2)
                    {
                        CenterChunk = chunk;
                        CenterChunkGo = chunk.transform.gameObject;
                    }
                }
            }

            Bounds = new Vector2[4];

            if (Application.isEditor)
            {
                DebugField = new List<Vector2>();
            }
        }

        // Update is called once per frame
        void Update()
        {
            FieldCount = Fields.Count;
            RoomCount = Rooms.Count;
            CircuitCount = Circuits.Count;

            JobQueue.Update();
        }

        public void ToggleResourceOverlay(int layer, bool show)
        {
            foreach (Chunk chunk in ActiveChunks)
            {
                if (show)
                {
                    chunk.DrawResource(layer);
                    chunk.ShowResource();
                }
                else
                {
                    chunk.HideResource();
                }
            }
        }

        public bool HasAir(int x, int y)
        {
            foreach(KeyValuePair<Vector2[], Field> airField in Fields)
            {
                if (airField.Value.Members.Contains(new Vector2(x, y)))
                {
                    if (airField.Value.ValueAmount(ResourceType.oxygen) > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /*
         * Find center of nearest breathable field
         */
        public Vector2? NearestAir(int x, int y)
        {
            int minDistance = 10000;
            Field nearestField = null;
            Vector2 nearestAir = new Vector2();

            foreach(KeyValuePair<Vector2[], Field> field in Fields)
            {
                if (!field.Value.IsBreathable())
                {
                    continue;
                }

                if(
                    (x - field.Key[0].x) + (y - field.Key[0].y) < minDistance
                    
                )
                {
                    minDistance = (int)((x - field.Key[0].x) + (y - field.Key[0].y));
                    nearestField = field.Value;
                }

                if (
                    (x - field.Key[1].x) + (y - field.Key[1].y) < minDistance

                )
                {
                    minDistance = (int)((x - field.Key[1].x) + (y - field.Key[1].y));
                    nearestField = field.Value;
                }
            }

            if (nearestField == null)
            {
                return null;
            }

            nearestAir = nearestField.Members[nearestField.MembersCount / 2];

            return nearestAir;
            //if (nearestField.Bounds[0].x > x)
            //{
            //    nearestAir.x = nearestField.Bounds[0].x;
            //} else if (nearestField.Bounds[1].x < x)
            //{
            //    nearestAir.x = nearestField.Bounds[1].x;
            //}
            //else
            //{
            //    nearestAir.x = x;
            //}

            //if (nearestField.Bounds[0].y > y)
            //{
            //    nearestAir.y = nearestField.Bounds[0].y;
            //}
            //else if (nearestField.Bounds[1].y < y)
            //{
            //    nearestAir.y = nearestField.Bounds[1].y;
            //}
            //else
            //{
            //    nearestAir.y = y;
            //}

            //return nearestAir;
        }

        // @TODO This can be hugely optimised
        public AItem NearestItem(Type itemType, int x, int y, int radius)
        {
            AItem nearestItem = null;
            int numChunks = radius / Chunk.Size;
            int finalChunkTiles = radius % Chunk.Size;
            int chunkPosX = x / Chunk.Size;
            int chunkPosY = y / Chunk.Size;
            float minDistance = 10000f;

            // x+ y+
            for (int chunkX = 0; chunkX < numChunks; chunkX++)
            {
                for (int chunkY = 0; chunkY < numChunks; chunkY++)
                {
                    Chunk chunk = GetChunk(chunkPosX + chunkX, chunkPosY + chunkY);

                    foreach (KeyValuePair<Vector2, AItem> item in chunk.Items)
                    {
                        if (item.Value.GetType() == itemType)
                        {
                            float distance = Mathf.Sqrt(Mathf.Pow(x - item.Key.x, 2) + Mathf.Pow(y - item.Key.y, 2));

                            if (distance < minDistance)
                            {
                                nearestItem = item.Value;
                            }
                        }
                    }
                }
            }
            
            // x+ y-
            for (int chunkX = 0; chunkX < numChunks; chunkX++)
            {
                for (int chunkY = numChunks; chunkY > 0; chunkY--)
                {
                    Chunk chunk = GetChunk(chunkPosX + chunkX, chunkPosY - chunkY);
                    foreach (KeyValuePair<Vector2, AItem> item in chunk.Items)
                    {
                        if (item.Value.GetType() == itemType)
                        {
                            float distance = Mathf.Sqrt(Mathf.Pow(x - item.Key.x, 2) + Mathf.Pow(y - item.Key.y, 2));

                            if (distance < minDistance)
                            {
                                nearestItem = item.Value;
                            }
                        }
                    }
                }
            }

            // x- y+
            for (int chunkX = numChunks; chunkX > 0; chunkX--)
            {
                for (int chunkY = 0; chunkY < numChunks; chunkY++)
                {
                    Chunk chunk = GetChunk(chunkPosX - chunkX, chunkPosY + chunkY);
                    foreach (KeyValuePair<Vector2, AItem> item in chunk.Items)
                    {
                        if (item.Value.GetType() == itemType)
                        {
                            float distance = Mathf.Sqrt(Mathf.Pow(x - item.Key.x, 2) + Mathf.Pow(y - item.Key.y, 2));

                            if (distance < minDistance)
                            {
                                nearestItem = item.Value;
                            }
                        }
                    }
                }
            }

            // x- y-
            for (int chunkX = numChunks; chunkX > 0; chunkX--)
            {
                for (int chunkY = numChunks; chunkY > 0; chunkY--)
                {
                    Chunk chunk = GetChunk(chunkPosX - chunkX, chunkPosY - chunkY);
                    foreach (KeyValuePair<Vector2, AItem> item in chunk.Items)
                    {
                        if (item.Value.GetType() == itemType)
                        {
                            float distance = Utility.CheapDistance(x, y, item.Key.x, item.Key.y);

                            if (distance < minDistance)
                            {
                                nearestItem = item.Value;
                            }
                        }
                    }
                }
            }

            return nearestItem;
        }

        public Building NearestBuilding(int x, int y, Type type)
        {
            if (type == null)
            {
                Debug.LogError("Null type");

                return null;
            }

            return Buildings
                .Where(s => (s.GetType() ==  type))
                .Where(s => (s.Chunk.IsReserved(s.PosX, s.PosY) != true))
                .OrderBy(s => Utility.CheapDistance(x, y, s.PosX, s.PosY))
                .FirstOrDefault();
        }

        public Mars.Building.Storage.Storage NearestStorage(int x, int y, bool includeStockpiles = false)
        {
            return Storages
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .OrderBy(s => Utility.CheapDistance(x, y, s.PosX, s.PosY))
                .FirstOrDefault();
        }

        public Mars.Building.Storage.Storage NearestStorageHaving(int x, int y, ResourceType type, byte amount = 1, bool includeStockpiles = false)
        {
            if (Storages.Count < 1)
            {
                Debug.Log("No storages in the world");
                return null;
            }

            Mars.Building.Storage.Storage storage = Storages
                .OrderBy(s => Utility.CheapDistance(x, y, s.PosX, s.PosY))
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => (s.HaveResourceType(type) >= amount))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .FirstOrDefault();

            if (storage == null || storage.Equals(default(Mars.Building.Storage.Storage)))
            {
                return null;
            }

            return storage;
        }

        public List<Mars.Building.Storage.Storage> StoragesInRangeHaving(int x, int y, ResourceType type, byte amount = 1, int radius = 1, bool includeStockpiles = false)
        {
            if (Storages.Count < 1)
            {
                Debug.Log("No storages in the world");
                return null;
            }

            return Storages
                .OrderBy(s => Utility.CheapDistance(x, y, s.PosX, s.PosY) - s.HaveResourceType(type))
                .Where(s => Utility.CheapDistance(x, y, s.PosX, s.PosY) <= radius)
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => (s.HaveResourceType(type) >= amount))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .ToList();
        }

        public Mars.Building.Storage.Storage NearestStorageWanting(int x, int y, ResourceType type, byte amount = 1, bool includeStockpiles = false)
        {
            if (Storages.Count < 1)
            {
                Debug.Log("No storages in the world");
                return null;
            }

            return Storages
                .OrderBy(s => Utility.CheapDistance(x, y, s.PosX, s.PosY))
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => (s.WantResourceType(type)))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .FirstOrDefault();
        }

        public Vector2? NearestWalkableNeighbour(int x, int y, int currentX, int currentY, bool onlyNeighbours = false)
        {
            Vector2? nearest = null;
            float minDistance = 10000;

            if(!onlyNeighbours && CanWalk(x, y))
            {
                return new Vector2(x, y);
            }

            foreach (Vector2 neighbour in NeighbourTiles(x, y))
            {
                if (CanWalk((int)neighbour.x, (int)neighbour.y))
                {
                    float distance = Utility.CheapDistance(neighbour.x, neighbour.y, currentX, currentY);

                    if (distance < minDistance)
                    {
                        minDistance = distance;

                        nearest = neighbour;
                    }
                }
            }

            if (nearest == null)
            {
                Debug.Log("Cannot find nearest walkable neighbour");
            }

            return nearest;
        }

        public Vector2? NearestUnsurveyedTile(int x, int y, int layer = 0)
        {
            int distanceFromCenter = 1;

            while (distanceFromCenter < 50)
            {
                foreach (Vector2 neighbour in NeighbourTiles(x, y, distanceFromCenter))
                {
                    if (GetTileResource((int)neighbour.x, (int)neighbour.y, layer) == null && !IsReserved((int)neighbour.x, (int)neighbour.y))
                    {
                        return new Vector2((int)neighbour.x, (int)neighbour.y);
                    }
                }

                distanceFromCenter++;
            }
            //Debug.Log("No unsurveyed tile found " + distanceFromCenter);

            return null;
        }

        public bool CanBuild(int x, int y, bool secondary = false)
        {
            if (secondary)
            {
                return GetTileSecondaryValue(x, y) == 0;
            }

            return GetTileBuildingValue(x, y) < 10;
        }

        public bool IsBlockingMovement(int x, int y)
        {
            byte value = GetTileBuildingValue(x, y);

            foreach (byte movementBlockingVal in MovementBlockingTypes)
            {
                if (movementBlockingVal == value )
                {
                    return true;
                }
            }

            return false;
        }

        public void SetReserved(int x, int y, bool reserve)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);

            chunk.SetReserved(x, y, reserve);
        }

        public bool IsReserved(int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);

            return chunk.IsReserved(x, y);
        }

        public void SetBuildingReserved(int x, int y, bool reserve)
        {
            if (reserve)
            {
                ReservedBuildings.Add(new Vector2(x, y));
            }
            else
            {
                ReservedBuildings.Remove(new Vector2(x, y));
            }
        }

        public bool IsBuildingReserved(int x, int y)
        {
            return ReservedBuildings.Contains(new Vector2(x, y));
        }

        public bool IsBlockingAir(int x, int y)
        {
            byte value = GetTileBuildingValue(x, y);

            foreach (byte airBlockingVal in AirBlockingTypes)
            {
                if (airBlockingVal == value)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsWallConnecting(int x, int y)
        {
            byte value = GetTileBuildingValue(x, y);

            foreach (byte wallConnectingVal in WallConnectingTypes)
            {
                if (wallConnectingVal == value)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsDoor(int x, int y)
        {
            byte value = GetTileBuildingValue(x, y);

            foreach (byte doorVal in DoorTypes)
            {
                if (doorVal == value)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CanWalk(int x, int y)
        {
            byte value = GetTileBuildingValue(x, y);

            foreach (byte wallVal in MovementBlockingTypes)
            {
                if (wallVal == value)
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsPowerCable(int x, int y)
        {
            return GetTileSecondaryValue(x, y) == 9;
        }

        public PowerLine GetPowerLine(int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);

            return chunk.GetPowerLine(x, y);
        }



        /**
         * Get a field that covers a point
         */
        public Field GetField(int x, int y)
        {
            foreach(KeyValuePair<Vector2[], Field> field in Fields)
            {
                if (field.Value.Members.Contains(new Vector2(x, y)))
                {
                    return field.Value;
                }
            }

            return null;
        }

        public Room GetRoom(int x, int y)
        {
            foreach (KeyValuePair<Vector2[], Room> room in Rooms)
            {
                if (room.Value.Members.Contains(new Vector2(x, y)))
                {
                    return room.Value;
                }
            }

            return null;
        }

        public Circuit CreateCircuit()
        {
            Circuit circuit = new Circuit();

            Circuits.Add(circuit);

            CircuitCount += 1;

            return circuit;
        }

        public void RemoveCircuit(Circuit circuit)
        {
            Circuits.Remove(circuit);

            CircuitCount -= 1;
        }

        /*
        public void AddCircuit(Circuit circuit)
        {
            Circuits.Add(circuit);
        }

        public Circuit GetCircuit(int x, int y)
        {
            foreach (Circuit circuit in Circuits)
            {
                if (circuit.Tiles.Contains(new Vector2(x, y)))
                {
                    return circuit;
                }
            }

            return null;
        }

        public void RemoveCircuit(Circuit circuit)
        {
            Circuits.Remove(circuit);
        }*/

        public void AddItem(AItem item, int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);

            chunk.AddItem(item);
        }

        public void RemoveItem(AItem item)
        {
            Chunk chunk = GetChunkFromWorldPos(item.PosX, item.PosY);

            chunk.RemoveItem(item);
        }

        /**
         * Get a building from world space coord
         */
        public Building GetBuilding(int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            return chunk.GetBuilding(x, y);
        }

        /**
         * Get a tile value from world space coords
         */
        public byte GetTileValue(int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            byte value = chunk.GetTileValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y));

            return value;
        }

        public byte GetTileBuildingValue(int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            byte value = chunk.GetTileBuildingValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y));

            return value;
        }

        public byte GetTileSecondaryValue(int x, int y)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            byte value = chunk.GetTileSecondaryValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y));

            return value;
        }

        public Resource GetTileResource(int x, int y, int layer)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);

            return chunk.GetTileResourceValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), layer);
        }

        /**
         * Set a tile value from world space coords
         */
        public Chunk SetTileValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public Chunk SetTileBuildingValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileBuildingValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public Chunk SetTileSecondaryValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileSecondaryValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public Chunk SetTileItemValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileItemValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public Chunk SetTileBuildingSpriteValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileBuildingSpriteValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public Chunk SetTileSecondarySpriteValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileSecondarySpriteValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public Chunk SetTileItemSpriteValue(int x, int y, byte value)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileItemSpriteValue(WorldPosToChunkPos(x), WorldPosToChunkPos(y), value);

            return chunk;
        }

        public void SetTileResource(int x, int y, int layer, Resource resource)
        {
            Chunk chunk = GetChunkFromWorldPos(x, y);
            chunk.SetTileResource(WorldPosToChunkPos(x), WorldPosToChunkPos(y), layer, resource);
        }

        public void MakeCenterChunk(GameObject goChunk)
        {
            if (goChunk == CenterChunkGo)
            {
                return;
            }

            CenterChunkGo = goChunk;
            CenterChunk = goChunk.GetComponent<Chunk>();

            StartCoroutine(PopulateChunksAroundCenter());

            //StartCoroutine(OffloadChunks());
        }

        public Chunk CreateChunk(Vector2 position)
        {
            GameObject go = GameObject.Instantiate(
                PFChunk,
                new Vector3(
                    position.x,
                    position.y,
                    0f
                ),
                Quaternion.identity
            ) as GameObject;

            Chunk chunk = go.GetComponent<Chunk>();

            LoadedChunks.Add(chunk.Pos, chunk);

            return chunk;
        }

        public Chunk GetChunkFromWorldPos(int x, int y)
        {
            if (x < 0)
            {
                x = x / Chunk.Size - 1;
            }

            if (y < 0)
            {
                y = y / Chunk.Size - 1;
            }

            return GetChunk(x / Chunk.Size, y / Chunk.Size);
        }

        public Chunk GetChunk(int x, int y)
        {
            if (LoadedChunks.ContainsKey(new Vector2(x, y)))
            {
                return LoadedChunks[new Vector2(x, y)];
            }

            return CreateChunk(new Vector2(x * Chunk.Size, y * Chunk.Size));
        }

        public int WorldPosToChunkPos(int x)
        {
            if (x > -1)
            {
                return x % Chunk.Size;
            }

            return Chunk.Size - 1 - Mathf.Abs(x % Chunk.Size);
        }


        /**
         * 6 5 4
         * 7   3
         * 0 1 2
         */
        public Vector2 DirectionToCoords(int dir)
        {
            switch (dir)
            {
                case 0: return new Vector2(-1, -1);
                case 1: return new Vector2(0, -1);
                case 2: return new Vector2(+1, -1);
                case 3: return new Vector2(+1, 0);
                case 4: return new Vector2(+1, +1);
                case 5: return new Vector2(0, +1);
                case 6: return new Vector2(-1, +1);
                case 7: return new Vector2(-1, 0);
            }
            Debug.LogError("Bad joojoo");
            return new Vector2(0, 0);
        }

        /**
         * 7 2 6
         * 3   1
         * 4 0 5
         */
        public Vector2 FunnyDirectionToCoords(int dir)
        {
            switch (dir)
            {
                case 0: return new Vector2(0, -1);
                case 1: return new Vector2(+1, 0);
                case 2: return new Vector2(0, +1);
                case 3: return new Vector2(-1, 0);
                case 4: return new Vector2(-1, -1);
                case 5: return new Vector2(+1, -1);
                case 6: return new Vector2(+1, +1);
                case 7: return new Vector2(-1, +1);
            }
            Debug.LogError("Bad joojoo");
            return new Vector2(0, 0);
        }

        IEnumerator OffloadChunks()
        {
            
            Dictionary<Vector2, Chunk> chunksToOffload = new Dictionary<Vector2, Chunk>();

            foreach (KeyValuePair<Vector2, Chunk> chunk in LoadedChunks)
            {
                Vector2 centerPos = CenterChunk.Pos;
                Vector2 chunkPos = chunk.Value.Pos;
                if (
                    chunkPos.x > centerPos.x + 2 ||
                    chunkPos.x < centerPos.x - 2 ||
                    chunkPos.y > centerPos.y + 2 ||
                    chunkPos.y < centerPos.y - 2
                )
                {
                    chunk.Value.Save();

                    chunksToOffload.Add(chunk.Key, chunk.Value);
                }
            }

            foreach (KeyValuePair<Vector2, Chunk> chunk in chunksToOffload)
            {
                yield return null;
                Destroy(chunk.Value.gameObject);
                LoadedChunks.Remove(chunk.Key);
            }
        }

        IEnumerator PopulateChunksAroundCenter()
        {
            int minX = (int)CenterChunk.Pos.x - 2;
            int minY = (int)CenterChunk.Pos.y - 2;

            for (int x = 0; x < MaxHorChunks; x++)
            {
                for (int y = 0; y < MaxVertChunks; y++)
                {
                    ActiveChunks[x, y] = GetChunk(minX + x, minY + y);

                    yield return null;
                }
            }

            ////
            //yield return new WaitForSeconds(0.1f);
            //Vector2 centerPos = CenterChunk.Pos;
            //// bottom left
            //ActiveChunks[0, 0] = GetChunk((int)centerPos.x - 1, (int)centerPos.y - 1);
            //yield return new WaitForSeconds(0.1f);
            //// bottom middle
            //ActiveChunks[1, 0] = GetChunk((int)centerPos.x, (int)centerPos.y - 1);
            //yield return new WaitForSeconds(0.1f);
            //// bottom right
            //ActiveChunks[2, 0] = GetChunk((int)centerPos.x + 1, (int)centerPos.y - 1);
            //yield return new WaitForSeconds(0.1f);
            //// center left
            //ActiveChunks[0, 1] = GetChunk((int)centerPos.x - 1, (int)centerPos.y);
            //yield return new WaitForSeconds(0.1f);
            //// center middle
            //ActiveChunks[1, 1] = GetChunk((int)centerPos.x, (int)centerPos.y);
            //yield return new WaitForSeconds(0.1f);
            //// center right
            //ActiveChunks[2, 1] = GetChunk((int)centerPos.x + 1, (int)centerPos.y);
            //yield return new WaitForSeconds(0.1f);
            //// top left
            //ActiveChunks[0, 2] = GetChunk((int)centerPos.x - 1, (int)centerPos.y + 1);
            //yield return new WaitForSeconds(0.1f);
            //// top middle
            //ActiveChunks[1, 2] = GetChunk((int)centerPos.x, (int)centerPos.y + 1);
            //yield return new WaitForSeconds(0.1f);
            //// top right
            //ActiveChunks[2, 2] = GetChunk((int)centerPos.x + 1, (int)centerPos.y + 1);
        }

        public void FieldCreated(Field field)
        {
            if (!Fields.ContainsValue(field))
            {
                Fields.Add(field.Bounds, field);
            }
        }

        public void FieldDeleted(Field field)
        {
            Vector2[] key = null;

            foreach (KeyValuePair<Vector2[], Field> kv1 in Fields)
            {
                if (kv1.Value.Equals(field))
                {
                    key = kv1.Key;

                    break;
                }
            }

            if (key != null)
            {
                Fields.Remove(key);
            }

            foreach (Vector2 pos in field.Boundary)
            {
                DebugField.Remove(pos);
            }

            foreach (Vector2 pos in field.Members)
            {
                DebugField2.Remove(pos);
            }
        }

        public void OnDrawGizmos()
        {
            foreach(Vector2 pos in DebugField)
            {
                //Gizmos.color = new Color(1, 0, 0, 0.5f);
                //Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));

                Vector3 forward = transform.TransformDirection(Vector3.left) * 0.5f;
                Debug.DrawRay(new Vector2(pos.x + 0.5f, pos.y + 0.5f), forward, Color.green, 0.5f);
            }

            DebugField.Clear();

            foreach (Vector2 pos in DebugField2)
            {
                //Gizmos.color = new Color(0, 1, 0, 0.5f);
                //Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));

                Vector3 forward = transform.TransformDirection(Vector3.right) * 0.5f;
                Debug.DrawRay(new Vector2(pos.x + 0.5f, pos.y + 0.5f), forward, Color.red, 0.5f);
            }

            DebugField2.Clear();

            foreach (Vector2 pos in DebugField3)
            {
                Gizmos.color = new Color(0, 1, 0, 0.5f);
                Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));

                Vector3 forward = transform.TransformDirection(Vector3.right) * 0.5f;
                Debug.DrawRay(new Vector2(pos.x + 0.5f, pos.y + 0.5f), forward, Color.yellow, 0.5f);
            }

            //DebugField3.Clear();

            if (Application.isPlaying)
            {
                foreach (KeyValuePair<Vector2[], Field> field in Fields)
                {
                    foreach (Vector2 pos in field.Value.Members)
                    {
                        //Gizmos.color = new Color(0, 0, 1, 0.5f);
                        //Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));
                    }

                    foreach (Vector2 pos in field.Value.Boundary)
                    {
                        //Gizmos.color = new Color(0, 1, 0, 0.5f);
                        //Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));
                    }
                }

                foreach (KeyValuePair<Vector2[], Room> field in Rooms)
                {
                    foreach (Vector2 pos in field.Value.Members)
                    {
                        Gizmos.color = new Color(0, 1, 0, 0.5f);
                        Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));
                    }

                    foreach (Vector2 pos in field.Value.Boundary)
                    {
                        //Gizmos.color = new Color(0, 1, 0, 0.5f);
                        //Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));
                    }
                }
            }
        }

        public int[] WallMap()
        {
            int[] map = new int[256];
            map[0] = 20;
            map[2] = 23;
            map[3] = 23;
            map[4] = 23;
            map[5] = 23;
            map[6] = 23;
            map[7] = 23;
            map[8] = 2;
            map[9] = 2;
            map[10] = 35;
            map[11] = 35;
            map[12] = 2;
            map[13] = 2;
            map[14] = 5;
            map[15] = 5;
            map[18] = 23;
            map[19] = 23;
            map[22] = 23;
            map[23] = 23;
            map[24] = 2;
            map[25] = 2;
            map[26] = 35;
            map[27] = 35;
            map[28] = 2;
            map[29] = 2;
            map[30] = 5;
            map[31] = 5;
            map[32] = 21;
            map[33] = 21;
            map[34] = 22;
            map[35] = 22;
            map[36] = 21;
            map[37] = 21;
            map[38] = 22;
            map[39] = 22;
            map[40] = 33;
            map[41] = 33;
            map[42] = 34;
            map[43] = 34;
            map[44] = 3;
            map[45] = 33;
            map[46] = 12;
            map[47] = 12;
            map[48] = 21;
            map[49] = 21;
            map[50] = 22;
            map[51] = 22;
            map[52] = 21;
            map[53] = 21;
            map[54] = 22;
            map[55] = 22;
            map[56] = 3;
            map[57] = 3;
            map[58] = 25;
            map[59] = 25;
            map[60] = 33;
            map[61] = 3;
            map[62] = 4;
            map[63] = 4;
            map[66] = 23;
            map[67] = 23;
            map[70] = 23;
            map[71] = 23;
            map[72] = 2;
            map[73] = 2;
            map[74] = 35;
            map[76] = 2;
            map[77] = 2;
            map[78] = 5;
            map[79] = 5;
            map[82] = 23;
            map[83] = 23;
            map[86] = 23;
            map[87] = 23;
            map[88] = 2;
            map[89] = 2;
            map[90] = 35;
            map[91] = 35;
            map[92] = 2;
            map[93] = 2;
            map[94] = 5;
            map[95] = 5;
            map[96] = 21;
            map[97] = 21;
            map[98] = 22;
            map[99] = 22;
            map[100] = 21;
            map[101] = 21;
            map[102] = 22;
            map[103] = 22;
            map[104] = 33;
            map[105] = 33;
            map[106] = 34;
            map[107] = 34;
            map[109] = 33;
            map[110] = 12;
            map[111] = 12;
            map[112] = 21;
            map[113] = 21;
            map[114] = 22;
            map[115] = 22;
            map[117] = 21;
            map[116] = 21;
            map[118] = 22;
            map[119] = 22;
            map[120] = 3;
            map[121] = 3;
            map[122] = 25;
            map[123] = 25;
            map[124] = 3;
            map[125] = 3;
            map[126] = 4;
            map[127] = 4;
            map[128] = 14;
            map[129] = 14;
            map[130] = 47;
            map[131] = 17;
            map[132] = 14;
            map[133] = 14;
            map[134] = 47;
            map[135] = 17;
            map[136] = 8;
            map[137] = 8;
            map[138] = 41;
            map[139] = 13;
            map[140] = 8;
            map[141] = 8;
            map[142] = 31;
            map[143] = 11;
            map[144] = 14;
            map[145] = 14;
            map[146] = 46;
            map[147] = 17;
            map[148] = 14;
            map[149] = 14;
            map[150] = 4;
            map[151] = 17;
            map[152] = 8;
            map[153] = 8;
            map[154] = 13;
            map[156] = 8;
            map[157] = 8;
            map[158] = 31;
            map[159] = 11;
            map[160] = 45;
            map[161] = 45;
            map[162] = 16;
            map[163] = 30;
            map[164] = 45;
            map[165] = 45;
            map[166] = 4;
            map[168] = 23;
            map[167] = 30;
            map[168] = 39;
            map[169] = 39;
            map[170] = 40;
            map[171] = 36;
            map[172] = 9;
            map[173] = 39;
            map[174] = 42;
            map[175] = 32;
            map[176] = 45;
            map[177] = 45;
            map[178] = 4;
            map[179] = 30;
            map[180] = 45;
            map[181] = 45;
            map[182] = 4;
            map[183] = 30;
            map[184] = 18;
            map[185] = 18;
            map[186] = 43;
            map[187] = 28;
            map[188] = 18;
            map[189] = 18;
            map[190] = 26;
            map[191] = 6;
            map[192] = 14;
            map[193] = 14;
            map[194] = 47;
            map[195] = 17;
            map[196] = 14;
            map[197] = 14;
            map[198] = 17;
            map[199] = 17;
            map[200] = 8;
            map[201] = 8;
            map[202] = 41;
            map[203] = 13;
            map[204] = 8;
            map[205] = 8;
            map[206] = 31;
            map[207] = 11;
            map[208] = 14;
            map[209] = 14;
            map[212] = 14;
            map[213] = 14;
            map[214] = 46;
            map[215] = 17;
            map[216] = 8;
            map[217] = 8;
            map[218] = 41;
            map[219] = 13;
            map[220] = 8;
            map[221] = 8;
            map[222] = 31;
            map[223] = 11;
            map[224] = 15;
            map[225] = 15;
            map[226] = 47;
            map[227] = 16;
            map[228] = 15;
            map[229] = 15;
            map[230] = 19;
            map[231] = 16;
            map[232] = 24;
            map[233] = 24;
            map[234] = 37;
            map[235] = 38;
            map[236] = 24;
            map[237] = 24;
            map[238] = 29;
            map[239] = 0;
            map[240] = 15;
            map[241] = 15;
            map[242] = 19;
            map[243] = 16;
            map[244] = 15;
            map[245] = 15;
            map[246] = 19;
            map[247] = 16;
            map[248] = 9;
            map[249] = 9;
            map[250] = 44;
            map[251] = 1;
            map[252] = 9;
            map[253] = 9;
            map[254] = 7;
            map[255] = 10;

            return map;
        }

        protected void SetBuildingSpriteSheets()
        {
            MovementBlockingTypes = new byte[3] {10, 11, 13};
            AirBlockingTypes = new byte[5] {10, 11, 12, 13, 14};
            LightEmittingTypes = new byte[1] {50};
            WallConnectingTypes = new byte[5] {10, 11, 12, 13, 14};
            DoorTypes = new byte[2] {12, 14};
            BuildingPlaceholderValue = 1;
            BuildingPlaceholderSpriteValue = 1;

            BuildingSpriteSheets[1] = "Sprites/BuildingPlacement";
            BuildingSpriteSheets[10] = "Sprites/wall/ThickWallIso";
            BuildingSpriteSheets[11] = "Sprites/wall/PlasticWallIso";
            BuildingSpriteSheets[12] = "Sprites/door";
            BuildingSpriteSheets[13] = "Sprites/wall/plastic";
            BuildingSpriteSheets[14] = "Sprites/wall/plasticDoorIso";
            BuildingSpriteSheets[20] = "Sprites/AirGen";
            BuildingSpriteSheets[30] = "Sprites/AirAlarm";
            BuildingSpriteSheets[40] = "Sprites/PowerGenerator";
            BuildingSpriteSheets[50] = "Sprites/Light";
            BuildingSpriteSheets[60] = "Sprites/Mine/Regolith";
            BuildingSpriteSheets[61] = "Sprites/Mine/Atmosphere";
            BuildingSpriteSheets[70] = "Sprites/Storage/SolidStorage";
            BuildingSpriteSheets[80] = "Sprites/Processor/SoilOven";
            BuildingSpriteSheets[90] = "Sprites/Switch/ManualSwitch";
            BuildingSpriteSheets[100] = "Sprites/Food/Hydroponic";
            BuildingSpriteSheets[150] = "Sprites/Furniture/Table";
            BuildingSpriteSheets[155] = "Sprites/Furniture/Bed";
            BuildingSpriteSheets[160] = "Sprites/Furniture/Toilet";
        }

        protected void SetSecondarySpriteSheets()
        {
            secondarySpriteSheets = new string[10];
            SecondarySpriteSheets[1] = "Sprites/BuildingPlacement";
            SecondarySpriteSheets[9] = "Sprites/wall/PowerLine";
        }

        protected void SetItemSpriteSheets()
        {
            itemSpriteSheets = new string[10];

            ItemSpriteSheets[2] = "Sprites/Items/Airtank";
            ItemSpriteSheets[3] = "Sprites/Items/ResourceSurveyFlag";
        }

        protected void SetResourceSpriteSheets()
        {
            resourceSpriteSheets = new string[2];

            ResourceSpriteSheets[1] = "Sprites/Resource/TopSoilOverlay";
        }

        /* 6 5 4
         * 7   3
         * 0 1 2
         */
        public List<Vector2> NeighbourTiles(int x, int y, int distanceFromCenter = 1)
        {
            //return new Vector2[8]
            //{
            //    new Vector2(x - (1 * distanceFromCenter), y - (1 * distanceFromCenter)),
            //    new Vector2(x, y - (1 * distanceFromCenter)),
            //    new Vector2(x + (1 * distanceFromCenter), y - (1 * distanceFromCenter)),
            //    new Vector2(x + (1 * distanceFromCenter), y),
            //    new Vector2(x + (1 * distanceFromCenter), y + (1 * distanceFromCenter)),
            //    new Vector2(x, y + (1 * distanceFromCenter)),
            //    new Vector2(x - (1 * distanceFromCenter), y + (1 * distanceFromCenter)),
            //    new Vector2(x - (1 * distanceFromCenter), y),
            //};

            List<Vector2> neighbours = new List<Vector2>();

            int sx = x - distanceFromCenter;
            int sy = y - distanceFromCenter;
            int ix = x + distanceFromCenter;
            int iy = y + distanceFromCenter;
            
            while (sx <= ix)
            {
                while (sy <= iy)
                {
                    neighbours.Add(new Vector2(ix, iy));

                    iy--;
                }

                iy = y + distanceFromCenter;

                ix--;
            }

            Utility.ShuffleList<Vector2>(neighbours);
            
            return neighbours;
        }

        /*   3 
         * 4   2
         *   1 
         */
        public Vector2[] QuadNeighbourTiles(int x, int y)
        {
            return new Vector2[4]
            {
                new Vector2(x , y - 1),
                new Vector2(x + 1, y),
                new Vector2(x, y + 1),
                new Vector2(x - 1, y),
            };
        }
    }
}