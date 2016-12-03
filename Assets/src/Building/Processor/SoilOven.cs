namespace Mars.Building.Oxygen
{
    using Mars.Building.Processor;
    using Action;
    using System;
    using System.Collections.Generic;
    using World;

    public class SoilOven : Processor
    {
        public static new string DisplayText = "Soil Oven";
        public static new bool IsMultiPlaceable { get { return false; } }

        public SoilOven(int x, int y) : base(x, y)
        {
            WantResourceTypes.Add(ResourceType.regolith);

            Resource water = new Resource(ResourceType.water, 1);

            ResourcesCreatedPerProcess.Add(water);

            Resource regolith = new Resource(ResourceType.regolith, 1);

            ResourcesRequiredPerProcess.Add(regolith);
        }

        public override void Start()
        {
            BuildingActionTypes = new List<Type>()
            {
                typeof(Disable),
                typeof(Enable),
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