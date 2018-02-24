namespace Mars.Building.Power
{
    using Action;
    using System;
    using System.Collections.Generic;

    public class PowerGenerator : Building
    {
        public static new string DisplayText = "Nuclear Generator";
        public static new bool IsMultiPlaceable { get { return false; } }

        public PowerGenerator(int x, int y) : base(x, y, DisplayText)
        {
            PowerGeneratedPerTick = 10;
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

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            PowerLine powerLine = World.GetPowerLine(PosX, PosY);
            if (powerLine != null)
            {
                if (powerLine.Circuit != null)
                {
                    Info.Add("debug-Circuit", powerLine.Circuit.ID.ToString());
                    Info.Add("Power Level", powerLine.Circuit.PowerAmount().ToString());
                }
                else
                {
                    Info.Add("debug-Circuit", "No Circuit");
                }
            }
            else
            {
                Info.Add("debug-Circuit", "No powerline");
            }

            return Info;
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
            base.Off();
        }

        public override void On()
        {
            base.On();
        }
    }
}