namespace Mars.Building.Sensor
{
    using Action;
    using Interfaces;
    using System;
    using System.Collections.Generic;
    using Power;
    using UnityEngine;
    using World;

    public class ManualSwitch : Building
    {
        public static new string DisplayText = "Manual Switch";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected float OnValue;
        protected float OffValue;

        protected Field Field;
        protected ResourceType ResourceType;

        public ManualSwitch(int x, int y) : base(x, y)
        {
            BuildingActionTypes = new Dictionary<String, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
            };
        }

        public override void Update() {}

        public override void Enable()
        {
            // turn on
            var obj = Activator.CreateInstance(typeof(PowerLine), PosX, PosY);
            Building building = obj as Building;

            building.Chunk = World.GetChunk(PosX / Chunk.Size, PosY / Chunk.Size);

            building.Placed();

            base.Enable();
        }

        public override void Disable()
        {
            // turn on
            PowerLine powerLine = World.GetPowerLine(PosX, PosY);

            if (powerLine != null)
            {
                powerLine.Removed();
            }

            base.Disable();
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {90}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }
    }
}
