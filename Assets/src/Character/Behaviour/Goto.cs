namespace Mars.Character.Behaviour
{
    using System;
    using Mars.Character.Action;

    class Goto : Behaviour2
    {
        int PosX, PosY;

        public Goto(int posX, int posY) : base()
        {
            PosX = posX;
            PosY = posY;
        }

        public override void Init(Character character)
        {
            Actions.Add(new MoveTo(character, PosX, PosY));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}
