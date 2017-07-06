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

    class PickUpItem : AAction
    {
        protected AItem Item;
        protected List<Vector2> Path;
        protected bool IsPickingUp = false;
        protected AAction MoveJob;

        public PickUpItem(Character character, AItem item, int posX, int posY, Callback doOnComplete, Callback doOnCancel) : base(posX, posY, doOnComplete, doOnCancel)
        {
            Character = character;
            Item = item;
        }

        public override void Start()
        {
            World world = GameObject.Find("Mars").GetComponent<World>();

            Vector2? endN = world.NearestWalkableNeighbour(Item.PosX, Item.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            MoveJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(PickUp), new Callback(DoOnCancel));

            Character.AddActionBefore(this, MoveJob);

            base.Start();
        }

        public void PickUp()
        {
            IsPickingUp = true;
        }

        public override bool Run()
        {
            if (IsPickingUp)
            {
                Character.AddWearable(Item as AWearable);

                if (DoOnComplete != null)
                {
                    DoOnComplete();
                }

                return true;
            }

            return false;
        }

        public override void Cancel()
        {
            Character.RemoveAction(MoveJob);

            base.Cancel();
        }
    }
}