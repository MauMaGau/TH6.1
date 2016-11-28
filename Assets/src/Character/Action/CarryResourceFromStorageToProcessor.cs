namespace Mars.Character.Action
{
    using Mars.World;
    using Pathfind;
    using Mars.Character.Component;
    using Mars.Building;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using Item;
    using Item.Wearable;
    using Building.Storage;
    using Item.Resource;
    using Building.Mine;
    using Building.Processor;
    class CarryResourceFromStorageToProcessor : AAction
    {
        protected Processor Processor;
        protected Storage Storage;
        protected Mars.Item.Resource.Resource ResourceItem;
        protected List<Vector2> Path;
        protected bool IsPickingUp = false;
        protected AAction MoveJob;
        protected AAction CarryJob;
        protected World World;

        public CarryResourceFromStorageToProcessor(Storage storage, Processor processor, int posX, int posY) : base(posX, posY)
        {
            Processor = processor;
            Storage = storage;
        }

        public override void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            Vector2? endN = World.NearestWalkableNeighbour(Storage.PosX, Storage.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            MoveJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(PickUp));

            Character.AddActionBefore(this, MoveJob);

            base.Start();
        }

        public void PickUp()
        {
            IsPickingUp = true;
        }

        public void GiveResourceItemToProcessor()
        {
            Processor.AddRequiredResource(ResourceItem.ResourceCarried.Amount);
            Character.DestroyCarriedItem();
        }

        public override bool Run()
        {
            if (IsPickingUp)
            {
                ResourceItem = new GaseousResource();
                ResourceItem.PosX = PosX;
                ResourceItem.PosY = PosY;

                ResourceItem.ResourceCarried.Type = Storage.Resource.Type;
                ResourceItem.ResourceCarried.Amount = Storage.Resource.Amount;

                Storage.Resource.Amount = 0;
                
                Character.CarryItem(ResourceItem);

                Vector2? endN = World.NearestWalkableNeighbour(Processor.PosX, Processor.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

                if (endN == null)
                {
                    return true;
                }

                Vector2 end = endN.GetValueOrDefault();

                CarryJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(GiveResourceItemToProcessor));

                Character.AddAction(CarryJob);

                return true;
            }
            
            return false;
        }

        public override void Cancel()
        {
            Character.CancelAction(MoveJob);
            Character.CancelAction(CarryJob);

            base.Cancel();
        }
    }
}