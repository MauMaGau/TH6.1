namespace Mars.Character.Action
{
    using System.Collections.Generic;
    using UnityEngine;
    using Mars.World;
    using Mars.Building.Storage;

    class PutResourceInStorage : Action2
    {
        protected Resource Resource;
        protected Storage Storage;

        public PutResourceInStorage(Character character, Resource resource, Storage storage) : base(character)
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
            Resource.RemoveAmount(Storage.AddResource(Resource));

            Character.Inventory.RemoveResource(Resource);

            return true;
        }

        public override void Cancel() { }
    }
}