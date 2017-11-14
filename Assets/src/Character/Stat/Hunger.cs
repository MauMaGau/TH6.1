namespace Mars.Character.Stat
{
    using UnityEngine;
    using Item.Resource;
    using Behaviour;
    using Mars.World;

    public class Hunger : AStat
    {
        protected float LastSeekedFood = 0f;
        protected float SeekFoodInterval = 10f;

        public Hunger() : base()
        {
            Label = "Hunger";
            AlarmValue = 20;
            Value = 100;
            ChangePerTick = -0.01f;
        }

        public override void Update(Character character)
        {
            if (Value < 75 && LastSeekedFood < Time.time - SeekFoodInterval)
            {
                Debug.Log("Seek food");
                LastSeekedFood = Time.time;

                SolidResourceContainer food = new SolidResourceContainer();
                food.ResourceCarried = new Resource(ResourceType.potato, 1);

                if (!character.Inventory.Has(food))
                {
                    character.AddBehaviour(new SeekFood());
                }

                character.AddBehaviour(new Eat());
            }

            base.Update(character);
        }

    }
}