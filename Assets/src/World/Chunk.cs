namespace Mars.World
{
    using Mars.Building;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.IO;
    using Item;

    public class Chunk : MonoBehaviour
    {
        public Vector2 Pos;
        public Tile[,] Tiles;
        public int[,] DebugValues;
        public static int Size = 64;
        public int TileSize;
        public Dictionary<Vector2, Building> Buildings = new Dictionary<Vector2, Building>(); // List of buildings in world space
        public Dictionary<Vector2, SecondaryBuilding> SecondaryBuildings = new Dictionary<Vector2, SecondaryBuilding>(); // List of buildings in world space
        public Dictionary<Vector2, AItem> Items = new Dictionary<Vector2, AItem>(); // List of items in world space

        protected World World;
        public Tick Tick;
        protected TileMesh TerrainTileMesh;
        protected TileMultiMesh BuildingTileMesh;
        protected TileMultiMesh SecondaryTileMesh;
        protected TileMultiMesh ItemTileMesh;
        protected TileMultiMesh ResourceTileMesh;
        protected TextureMap TerrainTextureMap;
        protected TextureMap BuildingTextureMap;
        protected TextureMap ResourceTextureMap;

        protected bool RedrawTerrainOnNextTick;
        protected bool RedrawBuildingOnNextTick;
        protected bool RedrawSecondaryOnNextTick;
        protected bool RedrawItemOnNextTick;
        protected bool RedrawResourceOnNextTick;
        protected int ActiveResourceLayer;

        public string[] BuildingSpriteSheets;
        public string[] SecondarySpriteSheets;
        public string[] ItemSpriteSheets;
        public string[] ResourceSpriteSheets;

        public ResourceGenerator ResourceGenerator = new ResourceGenerator();

        void Awake()
        {
            SetPos();
        }

        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            Tick = GameObject.Find("Manager").transform.Find("Tick").GetComponent<Tick>();
            BuildingSpriteSheets = World.BuildingSpriteSheets;
            SecondarySpriteSheets = World.SecondarySpriteSheets;
            ItemSpriteSheets = World.ItemSpriteSheets;
            ResourceSpriteSheets = World.ResourceSpriteSheets;

            if (Application.isEditor)
            {
                DebugValues = new int[Size, Size];
            }

            if (!Load())
            {
                Build();
                Save();
            }

            TerrainTextureMap = new TextureMap(16, 16, 64);
            TerrainTileMesh = GetComponent<TileMesh>();
            TerrainTileMesh.TileSize = TileSize;
            DrawTerrain();
            CreateBuildingLayer();
            CreateSecondaryLayer();
            CreateItemLayer();
            CreateResourceLayer();
            DrawBuilding();
        }

        protected void LateUpdate()
        {
            if (RedrawTerrainOnNextTick)
            {
                DrawTerrain();
                RedrawTerrainOnNextTick = false;
            }

            if (RedrawBuildingOnNextTick)
            {
                DrawBuilding();
                RedrawBuildingOnNextTick = false;
            }

            if (RedrawSecondaryOnNextTick)
            {
                DrawSecondary();
                RedrawSecondaryOnNextTick = false;
            }

            if (RedrawItemOnNextTick)
            {
                DrawItem();
                RedrawItemOnNextTick = false;
            }

            if (RedrawResourceOnNextTick)
            {
                DrawResource(ActiveResourceLayer);
                RedrawResourceOnNextTick = false;
            }

            if (Tick.BuildingUpdate)
            {
                List<Building> toDelete = new List<Building>();

                foreach (KeyValuePair<Vector2, Building> building in Buildings)
                {
                    building.Value.Update();

                    if (building.Value.Deleted)
                    {
                        toDelete.Add(building.Value);
                    }
                }

                foreach (KeyValuePair<Vector2, SecondaryBuilding> building in SecondaryBuildings)
                {
                    building.Value.Update();

                    if (building.Value.Deleted)
                    {
                        toDelete.Add(building.Value);
                    }
                }

                foreach (Building building in toDelete)
                {
                    Buildings.Remove(new Vector2(building.PosX, building.PosY));
                }
            }
        }

        protected void SetPos()
        {
            Pos = new Vector2((int)transform.position.x / Size, (int)transform.position.y / Size);
        }

        public void DrawTerrain()
        {
            TerrainTileMesh.Build(Tiles, TerrainTextureMap, "terrain", "Sprites/dirt");
        }

        public void DrawBuilding()
        {
            BuildingTileMesh.Build(Tiles, BuildingTextureMap, BuildingSpriteSheets);
        }

        public void DrawSecondary()
        {
            SecondaryTileMesh.Build(Tiles, BuildingTextureMap, SecondarySpriteSheets, "Sprites/Default", "secondary");
        }

        public void DrawItem()
        {
            ItemTileMesh.Build(Tiles, BuildingTextureMap, ItemSpriteSheets, "Sprites/Default", "item");
        }

        public void DrawResource(int layer)
        {
            ActiveResourceLayer = layer;

            string layerStr = "resourceTop";

            switch (layer)
            {
                case (0):
                    layerStr = "resourceTop";
                    break;
                case (1):
                    layerStr = "resourceMiddle";
                    break;
                case (2):
                    layerStr = "resourceBottom";
                    break;
            }

            //ResourceTileMesh.transform.gameObject.SetActive(true);

            ResourceTileMesh.Build(Tiles, ResourceTextureMap, ResourceSpriteSheets, "Sprites/Default", layerStr);
        }

        public void ShowResource()
        {
            ResourceTileMesh.transform.gameObject.SetActive(true);
        }

        public void HideResource()
        {
            ResourceTileMesh.transform.gameObject.SetActive(false);
        }

        protected void CreateBuildingLayer()
        {
            GameObject buildingGO = new GameObject();
            buildingGO.name = "BuildingTexture";
            buildingGO.transform.SetParent(gameObject.transform);
            buildingGO.transform.localPosition = new Vector3(0, 0, -0.001f);

            BuildingTextureMap = new TextureMap(8, 6, 64);
            BuildingTileMesh = buildingGO.AddComponent<TileMultiMesh>();
            BuildingTileMesh.TileSize = TileSize;
        }

        protected void CreateSecondaryLayer()
        {
            GameObject buildingGO = new GameObject();
            buildingGO.name = "SecondaryTexture";
            buildingGO.transform.SetParent(gameObject.transform);
            buildingGO.transform.localPosition = new Vector3(0, 0, -0.002f);

            SecondaryTileMesh = buildingGO.AddComponent<TileMultiMesh>();
            SecondaryTileMesh.TileSize = TileSize;
        }

        protected void CreateItemLayer()
        {
            GameObject itemGO = new GameObject();
            itemGO.name = "ItemTexture";
            itemGO.transform.SetParent(gameObject.transform);
            itemGO.transform.localPosition = new Vector3(0, 0, -0.003f);

            ItemTileMesh = itemGO.AddComponent<TileMultiMesh>();
            ItemTileMesh.TileSize = TileSize;
        }

        protected void CreateResourceLayer()
        {
            GameObject resourceGO = new GameObject();
            resourceGO.name = "ResourceTexture";
            resourceGO.transform.SetParent(gameObject.transform);
            resourceGO.transform.localPosition = new Vector3(0, 0, -0.004f);

            ResourceTextureMap = new TextureMap(8, 32, 64);
            ResourceTileMesh = resourceGO.AddComponent<TileMultiMesh>();
            ResourceTileMesh.TileSize = TileSize;
        }

        public void Build()
        {
            if (Tiles != null)
            {
                Debug.Log("Already have a map");
            }
            else
            {
                Debug.Log("Building map");
            }

            Tiles = new Tile[(int)Size, (int)Size];

            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    Tiles[x, y].Value = 1;
                    Tiles[x, y].Resources = new Resource[3];
                    Tiles[x, y].Resources[0].Type = (byte)ResourceGenerator.TopLayer(x, y);
                    Tiles[x, y].Resources[0].Amount = 255;
                }
            }
        }

        public void PlaceBuilding(Building building)
        {
            if (!Buildings.ContainsKey(new Vector2(building.PosX, building.PosY)))
            {
                Buildings.Add(new Vector2(building.PosX, building.PosY), building);
            }

            for (int x = 0; x < building.ValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < building.ValueMap.GetLength(1); y++)
                {
                    World.SetTileBuildingValue(building.PosX + x, building.PosY + y, World.BuildingPlaceholderValue);
                    World.SetTileBuildingSpriteValue(building.PosX + x, building.PosY + y, World.BuildingPlaceholderSpriteValue);
                }
            }
        }

        public void PlaceSecondary(SecondaryBuilding building)
        {
            if (!SecondaryBuildings.ContainsKey(new Vector2(building.PosX, building.PosY)))
            {
                SecondaryBuildings.Add(new Vector2(building.PosX, building.PosY), building);
            } else
            {
                Debug.Log("Secondary already exists");
            }

            for (int x = 0; x < building.ValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < building.ValueMap.GetLength(1); y++)
                {
                    World.SetTileSecondaryValue(building.PosX + x, building.PosY + y, World.BuildingPlaceholderValue);
                    World.SetTileSecondarySpriteValue(building.PosX + x, building.PosY + y, World.BuildingPlaceholderSpriteValue);
                }
            }
        }

        public void AddBuilding(Building building)
        {
            if (!Buildings.ContainsKey(new Vector2(building.PosX, building.PosY)))
            { 
                Buildings.Add(new Vector2(building.PosX, building.PosY), building);
            }

            for (int x = 0; x < building.ValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < building.ValueMap.GetLength(1); y++)
                {
                    World.SetTileBuildingValue(building.PosX + x, building.PosY + y, building.ValueMap[x, y]);
                }
            }
        }

        public void AddSecondary(SecondaryBuilding building)
        {
            if (!SecondaryBuildings.ContainsKey(new Vector2(building.PosX, building.PosY)))
            {
                SecondaryBuildings.Add(new Vector2(building.PosX, building.PosY), building);
            }

            for (int x = 0; x < building.ValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < building.ValueMap.GetLength(1); y++)
                {
                    World.SetTileSecondaryValue(building.PosX + x, building.PosY + y, building.ValueMap[x, y]);
                }
            }
        }

        public void AddItem(AItem item)
        {
            if (!Items.ContainsKey(new Vector2(item.PosX, item.PosY)))
            {
                Items.Add(new Vector2(item.PosX, item.PosY), item);
            }

            World.SetTileItemValue(item.PosX, item.PosY, item.Value);
            World.SetTileItemSpriteValue(item.PosX, item.PosY, item.SpriteValue);
        }

        public void RemoveBuilding(Building building)
        {
            for (int x = 0; x < building.ValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < building.ValueMap.GetLength(1); y++)
                {
                    World.SetTileBuildingValue(building.PosX + x, building.PosY + y, 0);
                }
            }
        }

        public void RemoveSecondary(SecondaryBuilding building)
        {
            for (int x = 0; x < building.ValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < building.ValueMap.GetLength(1); y++)
                {
                    World.SetTileSecondaryValue(building.PosX + x, building.PosY + y, 0);
                }
            }
        }

        public void RemoveItem(AItem item)
        {
            Items.Remove(new Vector2(item.PosX, item.PosY));

            World.SetTileItemValue(item.PosX, item.PosY, 0);
        }

        public Building GetBuilding(int x, int y)
        {
            Vector2 pos = new Vector2(x, y);

            if (Buildings.ContainsKey(pos))
            {
                return Buildings[pos];
            }

            return null;
        }

        public SecondaryBuilding GetSecondaryBuilding(int x, int y)
        {
            Vector2 pos = new Vector2(x, y);

            if (SecondaryBuildings.ContainsKey(pos))
            {
                return SecondaryBuildings[pos];
            }

            return null;
        }

        public byte GetTileValue(int x, int y)
        {
            return Tiles[x, y].Value;
        }

        public byte GetTileBuildingValue(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Tiles.GetLength(0) || y >= Tiles.GetLength(1))
            {
                Debug.LogError(new Vector2(x, y));
            }

            return Tiles[x, y].BuildingValue;
        }

        public byte GetTileSecondaryValue(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Tiles.GetLength(0) || y >= Tiles.GetLength(1))
            {
                Debug.LogError(new Vector2(x, y));
            }

            return Tiles[x, y].SecondaryValue;
        }

        public Resource? GetTileResourceValue(int x, int y, int layer)
        {
            return (Resource)Tiles[x, y].Resources[layer];
        }

        public void SetTileValue(int x, int y, byte value)
        {
            if (x >= Size && y >= Size)
            {
                Debug.LogError("Cannot find chunk");
            } else if (x < Size && y < Size)
            {
                Tiles[x, y].Value = value;
            } else
            {
                Debug.LogError("Not This Chunk");
            }

            RedrawTerrainOnNextTick = true;
        }

        public void SetTileResource(int x, int y, int layer, Resource? resourceN)
        {
            Resource resource = new Resource();

            if (resourceN == null)
            {
                resource = new Resource();

                switch (layer)
                {
                    case (0):
                        resource.Type = (byte)ResourceGenerator.TopLayer(x, y);

                        resource.Amount = 255;

                        Tiles[x, y].Resources[0] = resource;

                        break;
                    case (1):
                        resource.Type = (byte)ResourceGenerator.MiddleLayer(x, y);

                        resource.Amount = 255;

                        Tiles[x, y].Resources[1] = resource;

                        break;
                    case (2):
                        resource.Type = (byte)ResourceGenerator.BottomLayer(x, y);

                        resource.Amount = 255;

                        Tiles[x, y].Resources[2] = resource;

                        break;
                }
            }
            else
            {
                resource = resourceN.GetValueOrDefault();
            }

            Tiles[x, y].Resources[layer] = resource;

            if (ActiveResourceLayer == layer)
            {
                RedrawResourceOnNextTick = true;
            }
        }

        public void SetTileBuildingValue(int x, int y, byte value)
        {
            Tiles[x, y].BuildingValue = value;
            RedrawBuildingOnNextTick = true;
        }

        public void SetTileSecondaryValue(int x, int y, byte value)
        {
            Tiles[x, y].SecondaryValue = value;
            RedrawSecondaryOnNextTick = true;
        }

        public void SetTileItemValue(int x, int y, byte value)
        {
            Tiles[x, y].ItemValue = value;
            RedrawItemOnNextTick = true;
        }

        public void SetTileBuildingSpriteValue(int x, int y, byte value)
        {
            Tiles[x, y].BuildingSpriteValue = value;
            RedrawBuildingOnNextTick = true;
        }

        public void SetTileSecondarySpriteValue(int x, int y, byte value)
        {
            Tiles[x, y].SecondarySpriteValue = value;
            RedrawSecondaryOnNextTick = true;
        }

        public void SetTileItemSpriteValue(int x, int y, byte value)
        {
            Tiles[x, y].ItemSpriteValue = value;
            RedrawItemOnNextTick = true;
        }

        // draws tile values
        public void OnDrawGizmos()
        {
            if (Tiles == null)
            {
                return;
            }
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    if (Tiles[x, y].ItemValue > 0)
                    {
                        UnityEditor.Handles.color = Color.red;
                        UnityEditor.Handles.Label(new Vector3((Pos.x * Size) + x - 0.5f, (Pos.y * Size) + y - 0.5f), Tiles[x, y].ItemValue.ToString());
                    }

                    if (DebugValues[x,y] > 0)
                    {
                        UnityEditor.Handles.color = Color.black;
                        UnityEditor.Handles.Label(new Vector3((Pos.x * Size) + x, (Pos.y * Size) + y), DebugValues[x, y].ToString());
                    }
                }
            }
        }

        protected string MakeId()
        {
            return Pos.x + "," + Pos.y;
        }

        protected Vector2 IDToPos(string id)
        {
            string[] parts = id.Split(',');
            return new Vector2(Int32.Parse(parts[0]), Int32.Parse(parts[1]));
        }

        public void Save()
        {
            string id = MakeId();

            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Create(Application.persistentDataPath + "/" + id + ".dat");
            SerializableChunk serializableChunk = new SerializableChunk();

            serializableChunk.Tiles = Tiles;
            serializableChunk.Pos = id;

            foreach (KeyValuePair<Vector2, Building> building in Buildings)
            {
                serializableChunk.Buildings.Add(building.Value.Serialize());
            }

            bf.Serialize(file, serializableChunk);
            file.Close();
        }

        protected bool Load()
        {
            string id = MakeId();

            if (File.Exists(Application.persistentDataPath + "/" + id + ".dat"))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream file = File.Open(Application.persistentDataPath + "/" + id + ".dat", FileMode.Open);
                SerializableChunk serializableChunk = (SerializableChunk)bf.Deserialize(file);
                file.Close();

                Tiles = serializableChunk.Tiles;
                Pos = IDToPos(serializableChunk.Pos);

                foreach (SerializableBuilding serializableBuilding in serializableChunk.Buildings)
                {
                    var obj = Activator.CreateInstance(serializableBuilding.Type, serializableBuilding.PosX, serializableBuilding.PosY);
                    Building building = obj as Building;

                    Buildings.Add(new Vector2(serializableBuilding.PosX, serializableBuilding.PosY), building.UnSerialize(serializableBuilding));
                }

                return true;
            }

            return false;
        }

        [Serializable]
        protected class SerializableChunk
        {
            public string Pos;
            public Tile[,] Tiles;
            public List<SerializableBuilding> Buildings = new List<SerializableBuilding>();
        }
    }
}