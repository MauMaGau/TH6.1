namespace Mars.Building.Furniture
{
    using System.Collections.Generic;

    public class Table : Building
    {
        public static new string DisplayText = "Table";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Table(int x, int y) : base(x, y, DisplayText){}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {150}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            return Info;
        }
    }
}
