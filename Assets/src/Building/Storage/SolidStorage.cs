namespace Mars.Building.Storage
{
    using Mars.World;
    using System.Collections.Generic;
    using Action;
    using System;

    public class SolidStorage : Storage
    {
        public static new string DisplayText = "Solid Storage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public SolidStorage(int x, int y) : base(x, y)
        {
            MaxStoredAmount = 255;

            WantResourceTypes.Add((ResourceType)0);

            BuildingActionTypes = new List<Type>()
            {
                typeof(Disable),
                typeof(Enable),
                typeof(SetStorageType),
                typeof(Stockpile),
            };
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {70}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override void Update()
        {
            base.Update();

            if (!Enabled)
            {
                return;
            }
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Type", DisplayText);
            
            return Info;
        }
    }
}