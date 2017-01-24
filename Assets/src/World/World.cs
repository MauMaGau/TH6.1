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

    public class World : MonoBehaviour, IFieldObserver
    {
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

        public bool DebugMode = false;
        public List<Vector2> DebugField;
        public List<Vector2> DebugField2;
        public List<Vector2> DebugField3;
        public int FieldCount;

        public List<Circuit> Circuits;
        public int CircuitCount;

        public List<Mars.Building.Storage.Storage> Storages;

        public byte[] MovementBlockingTypes;
        public byte[] AirBlockingTypes;
        public byte[] WallConnectingTypes;
        public byte[] DoorTypes;

        public byte BuildingPlaceholderValue;
        public byte BuildingPlaceholderSpriteValue;
        protected string[] buildingSpriteSheets = new string[128];
        protected string[] secondarySpriteSheets;
        protected string[] itemSpriteSheets;
        protected string[] resourceSpriteSheets;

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
            SetBuildingSpriteSheets();
            SetSecondarySpriteSheets();
            SetItemSpriteSheets();
            SetResourceSpriteSheets();

            LoadedChunks = new Dictionary<Vector2, Chunk>();
            Fields = new Dictionary<Vector2[], Field>();
            Circuits = new List<Circuit>();
            Storages = new List<Mars.Building.Storage.Storage>();
            ActiveChunks = new Chunk[3, 3];

            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    Chunk chunk = CreateChunk(new Vector3(x * Chunk.Size, y * Chunk.Size));

                    ActiveChunks[x, y] = chunk;

                    if (x == 1 && y == 1)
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

        public Vector2? NearestAir(int x, int y)
        {
            int minDistance = 10000;
            Field nearestField = null;
            Vector2 nearestAir = new Vector2();

            foreach(KeyValuePair<Vector2[], Field> field in Fields)
            {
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
            
            if (nearestField.Bounds[0].x > x)
            {
                nearestAir.x = nearestField.Bounds[0].x;
            } else if (nearestField.Bounds[1].x < x)
            {
                nearestAir.x = nearestField.Bounds[1].x;
            }
            else
            {
                nearestAir.x = x;
            }

            if (nearestField.Bounds[0].y > y)
            {
                nearestAir.y = nearestField.Bounds[0].y;
            }
            else if (nearestField.Bounds[1].y < y)
            {
                nearestAir.y = nearestField.Bounds[1].y;
            }
            else
            {
                nearestAir.y = y;
            }

            return nearestAir;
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
                            float distance = SpacialUtility.CheapDistance(x, y, item.Key.x, item.Key.y);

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

        public Mars.Building.Storage.Storage NearestStorage(int x, int y, bool includeStockpiles = false)
        {
            return Storages
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .OrderBy(s => SpacialUtility.CheapDistance(x, y, s.PosX, s.PosY)).FirstOrDefault();
        }

        public Mars.Building.Storage.Storage NearestStorageHaving(int x, int y, ResourceType type, byte amount = 1, bool includeStockpiles = false)
        {
            if (Storages.Count < 1)
            {
                Debug.Log("No storages in the world");
                return null;
            }

            return Storages
                .OrderBy(s => SpacialUtility.CheapDistance(x, y, s.PosX, s.PosY))
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => (s.HaveResourceType(type) >= amount))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .FirstOrDefault();
        }

        public List<Mars.Building.Storage.Storage> StoragesInRangeHaving(int x, int y, ResourceType type, byte amount = 1, int radius = 1, bool includeStockpiles = false)
        {
            if (Storages.Count < 1)
            {
                Debug.Log("No storages in the world");
                return null;
            }

            return Storages
                .OrderBy(s => SpacialUtility.CheapDistance(x, y, s.PosX, s.PosY) - s.HaveResourceType(type))
                .Where(s => SpacialUtility.CheapDistance(x, y, s.PosX, s.PosY) <= radius)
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
                .OrderBy(s => SpacialUtility.CheapDistance(x, y, s.PosX, s.PosY))
                .Where(s => !(s.PosX == x && s.PosY == y))
                .Where(s => (s.WantResourceType(type)))
                .Where(s => includeStockpiles || !s.IsStockpiling())
                .FirstOrDefault();
        }

        public Vector2? NearestWalkableNeighbour(int x, int y, int currentX, int currentY)
        {
            Vector2? nearest = null;
            float minDistance = 10000;

            foreach (Vector2 neighbour in NeighbourTiles(x, y))
            {
                if (CanWalk((int)neighbour.x, (int)neighbour.y))
                {
                    float distance = SpacialUtility.CheapDistance(neighbour.x, neighbour.y, currentX, currentY);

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

        public Circuit CreateCircuit()
        {
            Debug.Log("Circuit Created");

            Circuit circuit = new Circuit();

            Circuits.Add(circuit);

            CircuitCount += 1;

            return circuit;
        }

        public void RemoveCircuit(Circuit circuit)
        {
            Debug.Log("Circuit Destroyed");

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

            PopulateChunksAroundCenter();

            OffloadChunks();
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

        protected void OffloadChunks()
        {
            List<Vector2> chunksToOffload = new List<Vector2>();
            foreach (KeyValuePair<Vector2, Chunk> chunk in LoadedChunks)
            {
                Vector2 centerPos = CenterChunk.Pos;
                Vector2 chunkPos = chunk.Value.Pos;
                if (
                    chunkPos.x > centerPos.x + 1 ||
                    chunkPos.x < centerPos.x - 1 ||
                    chunkPos.y > centerPos.y + 1 ||
                    chunkPos.y < centerPos.y - 1
                )
                {
                    chunk.Value.Save();

                    Destroy(chunk.Value.gameObject);

                    chunksToOffload.Add(chunk.Key);
                }
            }

            foreach (Vector2 key in chunksToOffload)
            {
                LoadedChunks.Remove(key);
            }
        }

        protected void PopulateChunksAroundCenter()
        {
            Vector2 centerPos = CenterChunk.Pos;
            // bottom left
            ActiveChunks[0, 0] = GetChunk((int)centerPos.x - 1, (int)centerPos.y - 1);

            // bottom middle
            ActiveChunks[1, 0] = GetChunk((int)centerPos.x, (int)centerPos.y - 1);

            // bottom right
            ActiveChunks[2, 0] = GetChunk((int)centerPos.x + 1, (int)centerPos.y - 1);

            // center left
            ActiveChunks[0, 1] = GetChunk((int)centerPos.x - 1, (int)centerPos.y);

            // center middle
            ActiveChunks[1, 1] = GetChunk((int)centerPos.x, (int)centerPos.y);

            // center right
            ActiveChunks[2, 1] = GetChunk((int)centerPos.x + 1, (int)centerPos.y);

            // top left
            ActiveChunks[0, 2] = GetChunk((int)centerPos.x - 1, (int)centerPos.y + 1);

            // top middle
            ActiveChunks[1, 2] = GetChunk((int)centerPos.x, (int)centerPos.y + 1);

            // top right
            ActiveChunks[2, 2] = GetChunk((int)centerPos.x + 1, (int)centerPos.y + 1);
        }

        public void FieldCreated(Field field)
        {
            if (!Fields.ContainsValue(field))
            {
                Fields.Add(field.Bounds, field);
            }

            //foreach (Vector2 pos in field.Boundary)
            //{
            //    DebugField.Add(pos);
            //}

            //foreach (Vector2 pos in field.Members)
            //{
            //    DebugField2.Add(pos);
            //}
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
                //Gizmos.color = new Color(0, 1, 0, 0.5f);
                //Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));

                Vector3 forward = transform.TransformDirection(Vector3.right) * 0.5f;
                Debug.DrawRay(new Vector2(pos.x + 0.5f, pos.y + 0.5f), forward, Color.yellow, 0.5f);
            }

            DebugField3.Clear();

            if (Application.isPlaying)
            {
                foreach (KeyValuePair<Vector2[], Field> field in Fields)
                {
                    foreach (Vector2 pos in field.Value.Members)
                    {
                        Gizmos.color = new Color(0, 0, 1, 0.5f);
                        Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));
                    }

                    foreach (Vector2 pos in field.Value.Boundary)
                    {
                        Gizmos.color = new Color(0, 1, 0, 0.5f);
                        Gizmos.DrawCube(new Vector2(pos.x + 0.5f, pos.y + 0.5f), new Vector3(1, 1, 0));
                    }
                }
            }
        }

        protected void SetBuildingSpriteSheets()
        {
            MovementBlockingTypes = new byte[2] {10, 11};
            AirBlockingTypes = new byte[3] {10, 11, 12};
            WallConnectingTypes = new byte[3] {10, 11, 12};
            DoorTypes = new byte[1] { 12 };
            BuildingPlaceholderValue = 1;
            BuildingPlaceholderSpriteValue = 1;

            BuildingSpriteSheets[1] = "Sprites/BuildingPlacement";
            BuildingSpriteSheets[10] = "Sprites/wall/ThinWall";
            BuildingSpriteSheets[11] = "Sprites/wall/wall";
            BuildingSpriteSheets[12] = "Sprites/door";
            BuildingSpriteSheets[20] = "Sprites/AirGen";
            BuildingSpriteSheets[30] = "Sprites/AirAlarm";
            BuildingSpriteSheets[40] = "Sprites/PowerGenerator";
            BuildingSpriteSheets[50] = "Sprites/Light";
            BuildingSpriteSheets[60] = "Sprites/Mine/Regolith";
            BuildingSpriteSheets[61] = "Sprites/Mine/Atmosphere";
            BuildingSpriteSheets[70] = "Sprites/Storage/SolidStorage";
            BuildingSpriteSheets[80] = "Sprites/Processor/SoilOven";
            BuildingSpriteSheets[90] = "Sprites/Switch/ManualSwitch";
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
        public Vector2[] NeighbourTiles(int x, int y)
        {
            return new Vector2[8]
            {
                new Vector2(x - 1, y - 1),
                new Vector2(x , y - 1),
                new Vector2(x + 1, y - 1),
                new Vector2(x + 1, y),
                new Vector2(x + 1, y + 1),
                new Vector2(x, y + 1),
                new Vector2(x - 1, y + 1),
                new Vector2(x - 1, y),
            };
        }
    }
}