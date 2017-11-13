namespace Mars.Character.JobOrder
{
    using System;
    using Mars.Building;
    using Mars.Character.Behaviour;
    using Mars.Building.Storage;
    using Mars.World;

    public class TransportResource : JobOrder
    {
        protected Resource Resource;
        protected Storage From;
        protected Storage To;

        public TransportResource(Resource resource, Storage from, Storage to) : base (from.PosX, from.PosY)
        {
            Resource = resource;
            From = from;
            To = to;
        }

        public override void Assign(Character character)
        {
            character.AddBehaviour(new CarryResourceFromStorageToStorage(Resource, From, To));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}
