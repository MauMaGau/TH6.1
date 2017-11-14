namespace Mars.Character.Action
{
    using Mars.World;

    class SurveyLayer : Action2
    {
        protected int PosX, PosY, Layer;

        public SurveyLayer(Character character, int posX, int posY, int layer) : base(character)
        {
            PosX = posX;
            PosY = posY;
            Layer = layer;
        }

        public override bool Run()
        {
            World.Instance.SetTileResource(PosX, PosY, Layer, null);
            World.Instance.SetTileItemValue(PosX, PosY, 0);
            World.Instance.SetTileItemSpriteValue(PosX, PosY, 0);

            return true;
        }

        public override void Cancel() { }
    }
}
