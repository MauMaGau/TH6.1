namespace Mars.Building.Oxygen
{
    using Mars.Building.Processor;
    using Action;
    using System;
    using System.Collections.Generic;
    using World;

    public class NitrogenAdsorber : Processor
    {
        public static new string DisplayText = "Nitrogen Adsorber";
        public static new bool IsMultiPlaceable { get { return false; } }

        public NitrogenAdsorber(int x, int y) : base(x, y)
        {
            ResourcesRequiredPerProcess.Add(new Resource(ResourceType.atmosphere, 1));

            ResourcesCreatedPerProcess.Add(new Resource(ResourceType.nitrogen, 1));
            ResourcesCreatedPerProcess.Add(new Resource(ResourceType.carbondioxide, 1));
        }

        public override void Start()
        {
            BuildingActionTypes = new Dictionary<String, Type>()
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