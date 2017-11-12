namespace Mars.Character.Behaviour
{
    using Action;
    using Item.Wearable;
    using Mars.World;
    using System;

    public class SeekAirTank : Behaviour2
    {
        public override void Init(Character character)
        {
            Priority = 2;

            Airtank nearestAirtank = World.Instance.NearestItem(typeof(Airtank), (int)character.transform.position.x, (int)character.transform.position.y, 64) as Airtank;

            Actions.Add(new MoveTo(Character, nearestAirtank.PosX, nearestAirtank.PosY));
            Actions.Add(new PickUpItem(character, nearestAirtank));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}