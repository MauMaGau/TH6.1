namespace Mars.Character.Behaviour
{
    using Action;
    using Item.Wearable;
    using Mars.World;

    public class SeekAirTank : Behaviour2
    {
        public override int Priority()
        {
            return 2;
        }

        public override void Init(Character character)
        {
            Airtank nearestAirtank = World.Instance.NearestItem(typeof(Airtank), (int)character.transform.position.x, (int)character.transform.position.y, 64) as Airtank;

            if (nearestAirtank == null)
            {
                return;
            }

            Actions.Add(new MoveTo(Character, nearestAirtank.PosX, nearestAirtank.PosY));
            Actions.Add(new PickUpItem(character, nearestAirtank));
        }
    }
}