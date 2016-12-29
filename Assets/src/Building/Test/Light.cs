namespace Mars.Building.Test
{
    using Action;
    using System;
    using System.Collections.Generic;
    class Light : Building
    {
        public static new string DisplayText = "Light";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Light(int x, int y) : base(x, y){
            Circuitry = new Components.Circuitry(this, 1, 0);
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {50}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override void Start()
        {
            BuildingActionTypes = new Dictionary<string, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
            };

            base.Start();
        }

        public override void On()
        {
            SpriteValueMap[0, 0] = 1;
            DrawOnNextTick(false);

            base.On();
        }

        public override void Off()
        {
            SpriteValueMap[0, 0] = 2;
            DrawOnNextTick(false);

            base.Off();
        }

    }
}