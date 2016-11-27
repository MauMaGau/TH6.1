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
            ResourceToProcess.Type = (byte)ResourceType.regolith;
            ResourceToCreate = ResourceType.oxygen;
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
            return new Dictionary<string, string>
            {
                { "Type", DisplayText},
                { "O2 Stored",  StoredAmount.ToString()}
            };
        }
    }
}