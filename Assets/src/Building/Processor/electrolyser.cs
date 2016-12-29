namespace Mars.Building.Oxygen
{
    using Mars.Building.Processor;
    using Action;
    using System;
    using System.Collections.Generic;
    using World;

    public class Electolyser : Processor
    {
        public static new string DisplayText = "Electrolyser";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Electolyser(int x, int y) : base(x, y)
        {
            ResourcesRequiredPerProcess.Add(new Resource(ResourceType.water, 1));

            ResourcesCreatedPerProcess.Add(new Resource(ResourceType.oxygen, 1));
            ResourcesCreatedPerProcess.Add(new Resource(ResourceType.hydrogen, 1));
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

        public override void Built()
        {
            base.Built();
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {80}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Type", DisplayText);

            return Info;
        }
    }
}