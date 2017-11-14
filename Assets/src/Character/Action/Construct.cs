using System;

namespace Mars.Character.Action
{
    using Mars.Building;

    public class Construct : Action2
    {
        protected Building Building;

        public Construct(Character character, Building building) : base(character)
        {
            Building = building;
        }

        public override bool Run()
        {
            Building.Built();

            return true;
        }

        public override void Cancel() { }
    }
}
