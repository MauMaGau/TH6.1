namespace Mars.Building
{
    using Mars.World;
    using UI;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.IO;
    using Mars.Character.JobOrder;
    using Power;

    public abstract class Building : Selectable, Infoable, Notifiable
    {
        public string ID;
        public int PosX; // Global space
        public int PosY; // Global space
        public bool Vertical;
        public SerializableBuilding SerializableBuilding;
        private string displayText = "Unnamed";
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
        public Dictionary<String, Type> BuildingActionTypes = new Dictionary<String, Type>();
        public bool IsBuilt;
        public bool Enabled = false;
        public bool UserDisabled;
        public List<String> States = new List<string>();
        public bool RequireBuilding = true;

        protected bool DoDrawOnNextTick;
        protected JobOrder BuildOrder;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();

        // Power
        protected bool HasPower = false;
        protected int PowerGeneratedPerTick;
        protected int PowerConsumedPerTick;

        protected Dictionary<string, GameObject> StateGOs = new Dictionary<string, GameObject>();

        public Building(int x, int y, string name)
        {
            Awake();

            PosX = x;
            PosY = y;
            World = GameObject.Find("Mars").GetComponent<World>();

            DisplayText = name;

            PopulateStateGOs();

            SetTileValues();

            Start();
        }

        public abstract void SetTileValues();

        public virtual Dictionary<string, string> GetInfo()
        {
            Info.Clear();

            Info.Add("Type", DisplayText);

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
            AddToSelectables();

            if (!RequireBuilding || World.DebugMode)
            {
                Built();
            } else
            {
                Chunk.PlaceBuilding(this);

                BuildOrder = new ConstructBuilding(this);

                World.JobQueue.AddJob(BuildOrder);
            }
        }

        public virtual void Built()
        {
            IsBuilt = true;

            World.Instance.Buildings.Add(this);

            Chunk.AddBuilding(this);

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

            if (PowerConsumedPerTick > 0)
            {
                ConsumePower();

                if (IsOff() && HasPower && !UserDisabled)
                {
                    RemoveState("no-power");

                    On();
                }
                else if (IsOn() && !HasPower)
                {
                    AddState("no-power");

                    Off();
                }
            }

            GeneratePower(); // Power is generated for the next tick's consumption.
        }

        public virtual void Removed()
        {
            Deleted = true;

            World.JobQueue.CancelJob(BuildOrder);

            for (int x = 0; x < SpriteValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < SpriteValueMap.GetLength(1); y++)
                {
                    SpriteValueMap[x, y] = 0;
                }
            }

            Chunk.RemoveBuilding(this);

            World.Instance.Buildings.Remove(this);

            DrawOnNextTick(true);
        }

        public virtual void Enable()
        {
            UserDisabled = false;

            RemoveState("user-disabled");

            On();
        }

        public virtual void Disable()
        {
            UserDisabled = true;

            AddState("user-disabled");

            Off();
        }

        public virtual void On()
        {
            RemoveState("off");
            AddState("on");

            Enabled = true;
        }

        public virtual void Off()
        {
            RemoveState("on");
            AddState("off");

            Enabled = false;
        }

        public bool Horizontal()
        {
            int x = PosX;
            int y = PosY;

            bool r = World.IsWallConnecting(x + 1, y);
            bool l = World.IsWallConnecting(x - 1, y);

            if (r || l)
            {
                return true;
            }

            return false;
        }

        public Field NorthWestField()
        {
            bool horizontal = Horizontal();

            if (horizontal)
            {
                return World.GetField(PosX, PosY + 1);
            }
            else
            {
                return World.GetField(PosX - 1, PosY);
            }
        }

        public Field SouthEastField()
        {
            bool horizontal = Horizontal();

            if (horizontal)
            {
                return World.GetField(PosX, PosY - 1);
            }
            else
            {
                return World.GetField(PosX + 1, PosY);
            }
        }

        protected void PopulateRooms()
        {
            // Wall on two or more sides?
            if (Room.AdjoiningWalls(PosX, PosY) < 2)
            {
                return;
            }

            if (Horizontal())
            {
                Room.Create(PosX, PosY + 1);
                Room.Create(PosX, PosY - 1);
            }
            else
            {
                Room.Create(PosX - 1, PosY);
                Room.Create(PosX + 1, PosY);
            }
        }

        protected bool IsOn()
        {
            return States.Contains("on");
        }

        protected bool IsOff()
        {
            return States.Contains("off");
        }

        protected void ConsumePower()
        {
            if (PowerConsumedPerTick == 0)
            {
                return;
            }

            PowerLine powerLine = World.GetPowerLine(PosX, PosY);

            if (powerLine == null)
            {
                HasPower = false;

                return;
            }

            HasPower = powerLine.Consume(PowerConsumedPerTick);
        }

        protected void GeneratePower()
        {
            if (PowerGeneratedPerTick == 0)
            {
                return;
            }

            if (!Enabled || UserDisabled)
            {
                return;
            }

            PowerLine powerLine = World.GetPowerLine(PosX, PosY);

            if (powerLine == null)
            {
                return;
            }

            powerLine.Generate(PowerGeneratedPerTick);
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

                    if (Application.isEditor)
                    {
                        Chunk.DebugValues[PosX % Chunk.Size, PosY % Chunk.Size] = SpriteValueMap[x, y];
                    }
                }
            }
        }

        protected void AddState(string state)
        {
            if (!States.Contains(state))
            {
                States.Add(state);

                UpdateIcon();
            }
        }

        protected void RemoveState(string state)
        {
            States.Remove(state);

            UpdateIcon();
        }

        protected void UpdateIcon()
        {
            if (States.Contains("needs-reset"))
            {
                SpriteValueMap[0, 0] = 6;
                DrawOnNextTick(false);

                return;
            }

            if (States.Contains("no-resource"))
            {
                SpriteValueMap[0, 0] = 4;
                DrawOnNextTick(false);

                return;
            }

            if (States.Contains("no-power"))
            {
                StateGOs["power"].SetActive(true);
                DrawOnNextTick(false);

                return;
            } else
            {
                StateGOs["power"].SetActive(false);
            }

            if (States.Contains("alert"))
            {
                StateGOs["alert"].SetActive(true);
                DrawOnNextTick(false);

                return;
            }
            else
            {
                StateGOs["alert"].SetActive(false);
            }

            if (States.Contains("user-disabled"))
            {
                SpriteValueMap[0, 0] = 2;
                DrawOnNextTick(false);

                return;
            }

            if (SpriteValueMap[0, 0] != 1)
            {
                SpriteValueMap[0, 0] = 1;
                DrawOnNextTick(false);
            }
        }

        protected void PopulateStateGOs()
        {
            StateGOs.Add("power", GameObject.Instantiate(World.Instance.Reference.BuildingAlertNoPower, new Vector3(PosX + 0.5f, PosY + 0.5f, -0.03f), new Quaternion(), World.Instance.Reference.BuildingPowerStatesGO.transform));
            StateGOs.Add("alert", GameObject.Instantiate(World.Instance.Reference.BuildingAlert, new Vector3(PosX + 0.5f, PosY + 0.5f, -0.03f), new Quaternion(), World.Instance.Reference.BuildingPowerStatesGO.transform));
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

        // Selectable
        public void AddToSelectables()
        {
            World.Instance.Reference.AddSelectable(new Vector2(PosX, PosY), this);
        }

        public Building GetBuilding()
        {
            return this;
        }

        public void Select()
        {
            World.Instance.Reference.SelectItem.SelectBuilding(this);
        }

        public Vector2 GetPos()
        {
            return new Vector2(PosX, PosY);
        }

        public string GetName()
        {
            return DisplayText;
        }
    }
}
