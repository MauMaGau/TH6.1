namespace Mars.Building.Structure
{
    public class PlasticWall : Wall
    {
        public static new string DisplayText = "Plastic Wall";
        public static new bool IsMultiPlaceable { get { return true; } }

        // Use this for initialization
        public PlasticWall(int x, int y) : base(x, y){}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {11}
            };

            SpriteValueMap = new byte[1, 1] {
                {21}
            };
        }
    }
}