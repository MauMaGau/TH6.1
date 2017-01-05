namespace Mars.Building.Storage
{
    using Mars.World;
    using System.Collections.Generic;
    using Action;
    using System;
    using Interfaces;
    public class SolidStorage : Storage, IResourceSettable
    {
        public static new string DisplayText = "Solid Storage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public SolidStorage(int x, int y) : base(x, y)
        {
            MaxStoredAmount = 255;

            WantResourceTypes.Add((ResourceType)0);

            BuildingActionTypes = new Dictionary<string, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
                {"StorageType", typeof(SetStorageType) },
                {"Stockpile", typeof(Stockpile) },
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

        public void SetResourceType(ResourceType type)
        {
            Empty();

            if (type == 0)
            {
                SetWantResourceType(type, true);
            }
            else
            {
                SetWantResourceType(type, true);
            }
        }

        public bool AllowableResourceType(ResourceType type)
        {
            return true;
        }
    }
}