namespace Mars.World
{
    using System.Collections.Generic;
    using Mars.Input.Global;
    using Mars.Time;
    using Mars.UI;
    using UnityEngine;

    public class Reference : ScriptableObject
    {
        public bool DebugMode;
        public HighlightRoom HighlightRoom;
        public HighlightField HighlightField;
        public HighlightStorage HighlighStorage;
        public Tick Tick;
        public Day Day;
        public System.Random Random;
        public float BuildingUpdateInterval;
        public float PlantUpdateInterval;
        public List<Notification> Notifications;
        public Dictionary<Vector2, List<Selectable>> Selectables;
        public GameObject Canvas;
        public GameObject WorldSpaceCanvas;
        public GameObject NotificationsGO;
        public GameObject Manager;
        public GameObject Items;
        public GameObject Characters;
        public Select SelectItem;
        public string[] CharacterNames;
        public GameObject BuildingPowerStatesGO;
        public GameObject BuildingAlert;
        public GameObject BuildingAlertNoPower;

        public void Init()
        {
            DebugMode = World.Instance.DebugMode;
            BuildingUpdateInterval = 0.5f;
            PlantUpdateInterval = 1f;
            Random = new System.Random();
            Notifications = new List<Notification>();
            Selectables = new Dictionary<Vector2, List<Selectable>>();
            Canvas = GameObject.Find("Canvas");
            WorldSpaceCanvas = GameObject.Find("WorldSpaceCanvas");
            NotificationsGO = Canvas.transform.Find("Notifications").gameObject;
            Manager = GameObject.Find("Manager");
            Items = GameObject.Find("Items");
            Characters = GameObject.Find("Characters");
            SelectItem = Manager.transform.Find("Input").transform.Find("Global").GetComponent<Select>();
            CharacterNames = new string[5] { "John", "Jane", "Julie", "James", "Judy" };
            BuildingPowerStatesGO = GameObject.Find("BuildingPowerStates");
            BuildingAlertNoPower = Resources.Load("Prefabs/World/BuildingStates/NoPower") as GameObject;
            BuildingAlert = Resources.Load("Prefabs/World/BuildingStates/Alert") as GameObject;
        }

        public void AddSelectable(Vector2 pos, Selectable selectable)
        {
            pos = new Vector2((int)pos.x, (int)pos.y);

            if (!Selectables.ContainsKey(pos))
            {
                Selectables.Add(new Vector2((int)pos.x, (int)pos.y), new List<Selectable>());
            }

            Selectables[pos].Add(selectable);
        }

        public List<Selectable> GetSelectables(Vector2 pos)
        {
            pos = new Vector2((int)pos.x, (int)pos.y);

            if (!Selectables.ContainsKey(pos))
            {
                return new List<Selectable>();
            }

            List<Selectable> selectables = Selectables[pos];

            return selectables;
        }
        
    }
}