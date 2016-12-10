namespace Mars.Building.Oxygen
{
    using Mine;
    using System.Collections.Generic;
    using World;

    public class Atmosphere : Mine
    {
        public static new string DisplayText = "Atmosphere Mine";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Atmosphere(int x, int y) : base(x, y)
        {
            Layer = 0;
            Speed = 5;
            ResourceToMine = new Resource(ResourceType.atmosphere);
            MineFromTile = false;
        }

        public override void Built()
        {
            CanMine = true;

            base.Built();
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Type", DisplayText);

            return Info;
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {61}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }
    }
}