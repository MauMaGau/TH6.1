namespace Mars.Building.Oxygen
{
    using Mine;

    public class Regolith : Mine
    {
        public static new string DisplayText = "Regolith Mine";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Regolith(int x, int y) : base(x, y)
        {
            Layer = 0;
            Speed = 20;
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {60}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }
    }
}