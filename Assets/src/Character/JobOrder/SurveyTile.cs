namespace Mars.Character.JobOrder
{
    using System;
    using Mars.Character.Behaviour;

    class SurveyTile : JobOrder
    {
        protected int Layer;

        public SurveyTile(int posX, int posY, int layer) : base(posX, posY)
        {
            Layer = layer;
        }

        public override void Assign(Character character)
        {
            character.AddBehaviour(new Survey(PosX, PosY, Layer));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}
