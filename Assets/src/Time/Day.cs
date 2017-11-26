namespace Mars.Time
{
    using Mars.World;
    using UnityEngine;
    using UnityEngine.UI;
    using System;

    public class Day : MonoBehaviour
    {
        protected DateTime TheTime = new DateTime(2025,1,1,0,0,0);
        protected float TickOffset = 0.1f;
        protected float LastTimeUpdate;
        protected Text Text;

        public void Start()
        {
            World.Instance.Reference.Day = this;

            LastTimeUpdate = Time.time;

            Text = World.Instance.Reference.Canvas.transform.Find("Time").transform.Find("Text").GetComponent<Text>();
        }

        public void Update()
        {
            if (Time.time > LastTimeUpdate + TickOffset)
            {
                LastTimeUpdate = Time.time;

                TheTime = TheTime.AddMinutes(1);

                Text.text = GetTime();
            }
        }

        public string GetTime()
        {
            return TheTime.ToString("HH:mm");
        }

        public double GetTimePercentage()
        {
            return Utility.PercentageOf((float)(TheTime - new DateTime(TheTime.Year, TheTime.Month, TheTime.Day, 0, 0, 0)).TotalMinutes, 1440, 2);
        }
    }
}
