namespace Mars.Character.Behaviour
{
    using Action;
    using Mars.World;
    using Mars.Building.Storage;
    using UnityEngine;

    public class SeekFood : Behaviour2
    {
        protected Resource Food;
        protected Storage NearestStorage;

        public override bool AllowMultiple()
        {
            return false;
        }

        public override int Priority()
        {
            return 2;
        }

        public override void Init(Character character)
        {
            // Look for nearest food
            NearestStorage = World.Instance.NearestStorageHaving((int)character.transform.position.x, (int)character.transform.position.y, ResourceType.potato, 1, true);

            Food = new Mars.World.Resource(ResourceType.potato, 1);

            if (NearestStorage != null)
            {
                Actions.Add(new MoveTo(Character, NearestStorage.PosX, NearestStorage.PosY));
                Actions.Add(new TakeResourceFromStorage(Character, Food, NearestStorage));
            } else
            {
                new UI.Notification(character, ":name: cannot find a food source");
            }
        }
    }
}