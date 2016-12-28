namespace Mars.Building.Sensor.Gas
{ 
    using Action;
    using System;
    using System.Collections.Generic;
    using World;

    public class GasSensorSwitch : Building
    {
        public static new string DisplayText = "Gas Sensor Switch";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected Field Field;
        protected ResourceType ResourceType;

        public GasSensorSwitch(int x, int y) : base(x, y)
        {
            Circuitry = new Components.Circuitry(this, 0, 0);

            BuildingActionTypes = new List<Type>()
            {
                typeof(Disable),
                typeof(Enable),
                typeof(SetStorageType),
            };
        }

        public override void Update()
        {
            if (Field == null)
            {
                Field = World.GetField(PosX, PosY);
            }

            if (Field == null)
            {
                
            }
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {11}
            };

            SpriteValueMap = new byte[1, 1] {
                {21}
            };
        }
    }
}
