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
    class CarryResourceFromMineToStorage : AAction
    {
        protected Mine Mine;
        protected Storage Storage;
        protected Mars.Item.Resource.Resource ResourceItem;
        protected List<Vector2> Path;
        protected bool IsPickingUp = false;
        protected AAction MoveJob;
        protected AAction CarryJob;
        protected World World;

        public CarryResourceFromMineToStorage(Mine mine, Storage storage, int posX, int posY) : base(posX, posY)
        {
            Mine = mine;
            Storage = storage;
        }

        public override void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            Vector2? endN = World.NearestWalkableNeighbour(Mine.PosX, Mine.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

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

        public void GiveResourceItemToStorage()
        {
            Storage.SetResource((ResourceType)ResourceItem.ResourceCarried.Type);
            Storage.ChangeResourceAmount(ResourceItem.ResourceCarried.Amount);
            Character.DestroyCarriedItem();
        }

        public override bool Run()
        {
            if (IsPickingUp)
            {
                ResourceItem = new GaseousResource();
                ResourceItem.PosX = PosX;
                ResourceItem.PosY = PosY;

                ResourceItem.ResourceCarried.Type = Mine.ResourceToMine.Type;
                ResourceItem.ResourceCarried.Amount = Mine.StoredAmount;

                Mine.StoredAmount = 0;
                
                Character.CarryItem(ResourceItem);

                Vector2? endN = World.NearestWalkableNeighbour(Storage.PosX, Storage.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

                if (endN == null)
                {
                    return true;
                }

                Vector2 end = endN.GetValueOrDefault();

                CarryJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(GiveResourceItemToStorage));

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