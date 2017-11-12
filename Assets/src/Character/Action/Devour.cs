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
            SolidResource food = new SolidResource();

            if (!Character.Inventory.Has(food))
            {
                Debug.LogError("Character has no food to devour");
            }

            // Take from inventory
            Character.Inventory.RemoveResource(food.ResourceCarried);

            // Reduce hunger
            Character.Stats[typeof(Stat.Hunger)].Value = 100;

            return true;
        }

    }
}
