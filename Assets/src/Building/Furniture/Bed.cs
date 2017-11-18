namespace Mars.Building.Furniture
{
    public class Bed : Building
    {
        public static new string DisplayText = "Bed";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Bed(int x, int y) : base(x, y){}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {155}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }
    }
}
