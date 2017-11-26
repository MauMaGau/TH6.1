namespace Mars.World
{
    using System.Collections.Generic;
    using Mars.Input.Global;
    using Mars.Time;
    using Mars.UI;
    using UnityEngine;

    public class Reference : ScriptableObject
    {
        public HighlightRoom HighlightRoom;
        public HighlightField HighlightField;
        public HighlightStorage HighlighStorage;
        public Tick Tick;
        public Day Day;
        public System.Random Random = new System.Random();
        public float BuildingUpdateInterval = 0.5f;
        public float PlantUpdateInterval = 1f;
        public List<Notification> Notifications = new List<Notification>();
        public Dictionary<Vector2, List<Selectable>> Selectables = new Dictionary<Vector2, List<Selectable>>();

        public GameObject Canvas;
        public GameObject WorldSpaceCanvas;
        public GameObject NotificationsGO;
        public GameObject Manager;
        public SelectItem SelectItem;

        public void Init()
        {
            Canvas = GameObject.Find("Canvas");
            WorldSpaceCanvas = GameObject.Find("WorldSpaceCanvas");
            NotificationsGO = Canvas.transform.Find("Notifications").gameObject;
            Manager = GameObject.Find("Manager");
            SelectItem = Manager.transform.Find("Input").transform.Find("Global").GetComponent<SelectItem>();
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