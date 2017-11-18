namespace Mars.Character.Behaviour
{
    using Mars.World;
    using Action;
    using Mars.Character.Stat;
    using Mars.Building;
    using Mars.Building.Furniture;
    using Mars.Item.Resource;

    public class Eat : Behaviour2
    {
        public override bool AllowMultiple()
        {
            return false;
        }

        public override int Priority()
        {
            return 3;
        }

        public override void Init(Character character)
        {
            SolidResourceContainer food = new SolidResourceContainer();
            food.ResourceCarried = new Mars.World.Resource(Mars.World.ResourceType.potato, 1);
            if (!character.Inventory.Has(food))
            {
                return;
            }

            if (character.Stats[typeof(Hunger)].Value > 25)
            {
                Building nearestTable = World.Instance.NearestBuilding(Character.PosX, Character.PosY, typeof(Table));

                if (nearestTable != null)
                {
                    Actions.Add(new MoveTo(Character, nearestTable.PosX, nearestTable.PosY));
                }
            }

            Actions.Add(new Devour(Character));
        }
    }
}
