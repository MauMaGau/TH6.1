namespace Mars.Character.JobOrder
{
    using System;
    using Mars.Building;
    using Mars.Character.Behaviour;

    public class ConstructBuilding : JobOrder
    {
        protected Building Building;

        public ConstructBuilding(Building building) : base (building.PosX, building.PosY)
        {
            Building = building;
        }

        public override void Assign(Character character)
        {
            character.AddBehaviour(new Build(Building));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}
