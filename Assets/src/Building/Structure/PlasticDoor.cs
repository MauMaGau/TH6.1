namespace Mars.Building.Structure
{
    public class PlasticDoor : Door
    {
        public static new string DisplayText = "Plastic Door";
        public static new bool IsMultiPlaceable { get { return true; } }

        // Use this for initialization
        public PlasticDoor(int x, int y) : base(x, y){}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {14}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }
    }
}