namespace Mars.Character.Action
{
    using System.Collections.Generic;
    using UnityEngine;
    using Item;
    using Item.Wearable;

    class PickUpItem : Action2
    {
        protected AItem Item;
        protected List<Vector2> Path;

        public PickUpItem(Character character, AItem item) : base(character)
        {
            Character = character;
            Item = item;
        }

        protected override void Start()
        {
            base.Start();
        }

        public override bool Run()
        {
            if (Item.GetType().IsSubclassOf(typeof(AWearable)))
            {
                Character.AddWearable(Item as AWearable);
            } else
            {
                Character.Inventory.Add(Item);
            }

            return true;
        }

        public override void Cancel() { }
    }
}