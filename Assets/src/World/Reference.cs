namespace Mars.World
{
    using System;
    using Mars.Input.Global;
    using Mars.Time;
    using UnityEngine;

    public class Reference : ScriptableObject
    {
        public HighlightRoom HighlightRoom;
        public HighlightField HighlightField;
        public Tick Tick;
        public System.Random Random = new System.Random();
        public float BuildingUpdateInterval = 0.5f;
        public float PlantUpdateInterval = 1f;
        public GameObject Canvas;

        public void Init()
        {
            Debug.Log("STARTING");
            Canvas = GameObject.Find("Canvas");
        }

    }
}