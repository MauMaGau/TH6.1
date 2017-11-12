namespace Mars.Character.Behaviour
{
    using UnityEngine;
    using Action;
    using Mars.World;
    using System.Collections.Generic;
    using Mars.Building.Storage;
    using Mars.Item;
    using System;

    public class SeekFood : Behaviour2
    {
        protected AAction MoveJob;
        protected bool IsPickingUp = false;
        protected Resource Food;
        protected Storage NearestStorage;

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
                Debug.Log("Cannot find food!");
            }
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}