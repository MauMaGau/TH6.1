namespace Mars.Building
{
    using Mars.World;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.IO;
    using UnityEngine.UI;
    using Components;
    using Character.Action;
    using Action;
    public abstract class Building
    {
        public string ID;
        public int PosX; // Global space
        public int PosY; // Global space
        public bool Vertical;
        public SerializableBuilding SerializableBuilding;
        //public BuildingPlacement Placement;
        public static string displayText = "Unnamed";
        public string DisplayText
        {
            get
            {
                return displayText;
            }
            set
            {
                displayText = value;
            }
        }
        public static bool IsMultiPlaceable { get { return false; } }
        public byte[,] ValueMap; // this is also the index of the spritesheep in world.BuildingSpriteSheets
        public byte[,] SpriteValueMap;
        public byte[,] MovementMap = new byte[0, 0] { };
        public byte[,] AirMap = new byte[0, 0] { };
        public byte[,] HeatMap = new byte[0, 0] { };
        public Chunk Chunk;
        public World World;
        public bool Deleted;
        public List<Type> BuildingActionTypes = new List<Type>();
        public bool IsBuilt;
        public bool Enabled;
        public bool UserDisabled;
        public List<String> States = new List<string>();

        // Components
        public Circuitry Circuitry;

        protected bool RequireBuilding = true;
        protected List<BuildingAction> BuildingActionDialogs;
        protected bool DoDrawOnNextTick;
        protected List<AAction> JobsPending = new List<AAction>();
        protected Dictionary<string, string> Info = new Dictionary<string, string>();

        public Building(string id) : base()
        {
            ID = id;

            Start();
        }

        public Building(int x, int y)
        {
            Awake();

            PosX = x;
            PosY = y;
            World = GameObject.Find("Mars").GetComponent<World>();

            SetTileValues();

            Start();
        }

        public abstract void SetTileValues();

        public virtual Dictionary<string, string> GetInfo()
        {
            Info.Clear();

            return Info;
        }

        public virtual void Awake()
        {

        }

        public virtual void Start()
        {
        }

        public virtual void Placed()
        {
            if (!RequireBuilding || World.DebugMode)
            {
                Built();
            } else
            {
                Chunk.PlaceBuilding(this);

                AAction job = new Build(this, PosX, PosY);

                JobsPending.Add(job);

                World.JobQueue.AddJob(job);
            }
        }

        public virtual void Built()
        {
            IsBuilt = true;
            
            Chunk.AddBuilding(this);

            if (Circuitry != null)
            {
                Circuitry.Start();
            }

            On();

            DrawOnNextTick(true);
        }

        public virtual void Update()
        {
            if (DoDrawOnNextTick)
            {
                DoDrawOnNextTick = false;

                Draw();
            }

            if (Circuitry != null)
            {
                Circuitry.Update();
            }

            UpdateDialogs();
        }

        public virtual void Removed()
        {
            Deleted = true;

            foreach (AAction job in JobsPending)
            {
                World.JobQueue.CancelJob(job);
            }

            for (int x = 0; x < SpriteValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < SpriteValueMap.GetLength(1); y++)
                {
                    SpriteValueMap[x, y] = 0;
                }
            }

            if (Circuitry != null)
            {
                Circuitry.Removed();
            }

            Chunk.RemoveBuilding(this);

            DrawOnNextTick(true);
        }

        public virtual void Enable()
        {
            UserDisabled = false;

            On();
        }

        public virtual void Disable()
        {
            UserDisabled = true;

            Off();
        }

        public virtual void On()
        {
            States.Remove("off");
            States.Add("on");

            Enabled = true;

            if (Circuitry != null)
            {
                Circuitry.On();
            }
        }

        public virtual void Off()
        {
            States.Remove("on");
            States.Add("off");

            Enabled = false;

            if (Circuitry != null)
            {
                Circuitry.Off();
            }
        }

        public void ShowDialog()
        {
            BuildingActionDialogs = new List<BuildingAction>();

            GameObject dialogPrefab = Resources.Load("Prefabs/UI/Build/BuildingDialog") as GameObject;
            GameObject actionPrefab = Resources.Load("Prefabs/UI/Build/BuildingAction") as GameObject;

            GameObject dialog = GameObject.Instantiate(dialogPrefab);

            dialog.name = "BuildingDialog";

            dialog.transform.SetParent(GameObject.Find("Canvas").transform);
            dialog.transform.localScale = new Vector3(1, 1, 1);
            dialog.transform.localPosition = new Vector2(0, 0);


            foreach (Type buildingActionType in BuildingActionTypes)
            {
                GameObject action = GameObject.Instantiate(actionPrefab);

                var obj = Activator.CreateInstance(buildingActionType, this, action.GetComponent<Button>());
                BuildingAction buildingAction = obj as BuildingAction;

                action.transform.SetParent(dialog.transform);
                action.transform.localScale = new Vector3(1, 1, 1);
                action.transform.localPosition = new Vector2(0, 0);
                action.transform.Find("Text").GetComponent<Text>().text = buildingAction.DisplayText;

                action.GetComponent<Button>().onClick.AddListener(buildingAction.OnClick);

                BuildingActionDialogs.Add(buildingAction);
            }
        }

        public void CloseDialog()
        {
            if (BuildingActionDialogs == null)
            {
                return;
            }

            BuildingActionDialogs.Clear();

            GameObject.Destroy(GameObject.Find("BuildingDialog"));
        }

        protected void UpdateDialogs()
        {
            if (BuildingActionDialogs == null)
            {
                return;
            }

            foreach (BuildingAction buildingAction in BuildingActionDialogs)
            {
                buildingAction.Update();
            }
        }

        public virtual void DrawOnNextTick(bool updateNeighbours)
        {
            DoDrawOnNextTick = true;

            if (updateNeighbours)
            {
                Building[] buildings = new Building[8];
                buildings[0] = World.GetBuilding(PosX - 1, PosY - 1);
                buildings[1] = World.GetBuilding(PosX, PosY - 1);
                buildings[2] = World.GetBuilding(PosX + 1, PosY - 1);
                buildings[3] = World.GetBuilding(PosX + 1, PosY);
                buildings[4] = World.GetBuilding(PosX + 1, PosY + 1);
                buildings[5] = World.GetBuilding(PosX, PosY + 1);
                buildings[6] = World.GetBuilding(PosX - 1, PosY + 1);
                buildings[7] = World.GetBuilding(PosX - 1, PosY);

                foreach(Building building in buildings)
                {
                    if (building != null)
                    {
                        building.DrawOnNextTick();
                    }
                }
            }
        }

        public void DrawOnNextTick()
        {
            DrawOnNextTick(false);
        }

        public virtual void Draw()
        {
            for (int x = 0; x < SpriteValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < SpriteValueMap.GetLength(1); y++)
                {
                    World.SetTileBuildingSpriteValue(
                        PosX + x,
                        PosY + y,
                        IsBuilt ? SpriteValueMap[x, y] : (byte)1
                    );
                }
            }
        }

        public void Offload()
        {
            Save();
        }

        public SerializableBuilding Serialize()
        {
            SerializableBuilding serializableBuilding = new SerializableBuilding();
            serializableBuilding.ID = ID;
            serializableBuilding.PosX = PosX;
            serializableBuilding.PosY = PosY;
            serializableBuilding.Type = GetType();

            return serializableBuilding;
        }

        public Building UnSerialize(SerializableBuilding serializableBuilding)
        {
            PosX = serializableBuilding.PosX;
            PosY = serializableBuilding.PosY;
            Chunk = World.GetChunk(PosX / Chunk.Size, PosY / Chunk.Size);

            return this;
        }

        public void Save()
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Create(Application.persistentDataPath + "/building/" + ID + ".dat");

            bf.Serialize(file, Serialize());
            file.Close();
        }

        public bool Load()
        {
            if (File.Exists(Application.persistentDataPath + "/building/" + ID + ".dat"))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream file = File.Open(Application.persistentDataPath + "/building/" + ID + ".dat", FileMode.Open);
                SerializableBuilding serializableBuilding = (SerializableBuilding)bf.Deserialize(file);
                file.Close();

                UnSerialize(serializableBuilding);


                return true;
            }

            return false;
        }
    }
}
