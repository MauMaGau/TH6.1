namespace Mars.Character.Action
{
    using Mars.World;
    using System.Collections.Generic;
    using UnityEngine;
    using Building.Storage;
    using Item.Resource;
    using Building.Mine;

    public class CarryResourceFromStorageToStorage : AAction
    {
        protected Mars.World.Resource Resource;
        protected Storage From;
        protected Storage To;
        protected Mars.Item.Resource.Resource ResourceItem;
        protected List<Vector2> Path;
        protected bool IsPickingUp = false;
        protected AAction MoveJob;
        protected AAction CarryJob;
        protected World World;

        // Set resource amount to 0 to take all
        public CarryResourceFromStorageToStorage(Mars.World.Resource resource, Storage from, Storage to, int posX, int posY) : base(posX, posY, null, null)
        {
            Resource = resource;
            From = from;
            To = to;
        }

        public override void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            Vector2? endN = World.NearestWalkableNeighbour(From.PosX, From.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            MoveJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(PickUp), new Callback(Cancel));

            Character.AddActionBefore(this, MoveJob);

            base.Start();
        }

        public void PickUp()
        {
            IsPickingUp = true;
        }

        public void GiveResourceItemToStorage()
        {
            To.AddResource(ResourceItem.ResourceCarried, true);

            To.DroppedOff(From);

            Character.DestroyCarriedItem();
        }

        public override bool Run()
        {
            if (IsPickingUp)
            {
                ResourceItem = new GaseousResource();
                ResourceItem.PosX = PosX;
                ResourceItem.PosY = PosY;

                ResourceItem.ResourceCarried = From.TakeResource(Resource, Resource.Amount == 0);

                From.PickedUp();

                Character.CarryItem(ResourceItem);

                Vector2? endN = World.NearestWalkableNeighbour(To.PosX, To.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

                if (endN == null)
                {
                    return true;
                }

                Vector2 end = endN.GetValueOrDefault();

                CarryJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(GiveResourceItemToStorage), new Callback(Cancel));

                Character.AddAction(CarryJob);

                return true;
            }
            
            return false;
        }

        public override void Cancel()
        {
            if (Character == null)
            {
                return;
            }

            if (MoveJob != null)
            {
                Character.RemoveAction(MoveJob);
            }

            if (CarryJob != null)
            {
                Character.DropItem();

                Character.RemoveAction(CarryJob);
            }

            base.Cancel();
        }
    }
}