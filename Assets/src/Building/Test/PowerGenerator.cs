namespace Mars.Building.Test
{
    using Action;
    using System;
    using System.Collections.Generic;

    class PowerGenerator : Building
    {
        public static new string DisplayText = "Nuclear Generator";
        public static new bool IsMultiPlaceable { get { return false; } }

        public PowerGenerator(int x, int y) : base(x, y){
            Circuitry = new Components.Circuitry(this, 0, 10);
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {40}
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

        public override void Off()
        {
            SpriteValueMap[0, 0] = 2;
            DrawOnNextTick(false);

            base.Off();
        }

        public override void On()
        {
            SpriteValueMap[0, 0] = 1;
            DrawOnNextTick(false);

            base.On();
        }
    }
}