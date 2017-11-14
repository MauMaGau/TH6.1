namespace Mars.Character.Action
{
    using Mars.Item.Resource;
    using Mars.Character.Stat;
    using UnityEngine;

    public class Devour : Action2
    {
        public Devour(Character character) : base(character)
        {

        }

        public override bool Run()
        {
            SolidResourceContainer food = new SolidResourceContainer();
            food.ResourceCarried = new World.Resource(World.ResourceType.potato, 1);

            if (!Character.Inventory.Has(food))
            {
                return true;
            }

            // Take from inventory
            Character.Inventory.RemoveResource(food.ResourceCarried);

            // Reduce hunger
            Character.Stats[typeof(Stat.Hunger)].Value = 100;

            return true;
        }

        public override void Cancel() { }
    }
}
