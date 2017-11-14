namespace Mars.Character.Action
{
    using System.Collections.Generic;
    using UnityEngine;
    using Mars.World;
    using Mars.Building.Storage;

    class TakeResourceFromStorage : Action2
    {
        protected Resource Resource;
        protected Storage Storage;

        public TakeResourceFromStorage(Character character, Resource resource, Storage storage) : base(character)
        {
            Character = character;
            Resource = resource;
            Storage = storage;
        }

        protected override void Start()
        {
            base.Start();
        }

        public override bool Run()
        {
            Resource resource = Storage.TakeResource(Resource, false, true);

            Character.Inventory.AddResource(resource);

            return true;
        }

        public override void Cancel() { }
    }
}