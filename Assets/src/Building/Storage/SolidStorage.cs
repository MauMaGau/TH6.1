using Mars.World;
using System.Collections.Generic;

namespace Mars.Building.Storage
{
    public class SolidStorage : Storage
    {
        public static new string DisplayText = "Solid Storage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public SolidStorage(int x, int y) : base(x, y)
        {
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
            return new Dictionary<string, string>
            {
                {"Type", DisplayText},
                {"Storage",  ((ResourceType)Resource.Type).ToString()},
                {"Amount",  Resource.Amount.ToString()}
            };
        }
    }
}