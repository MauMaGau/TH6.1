namespace Mars.Character.Behaviour
{
    using Mars.World;
    using System.Collections.Generic;
    using UnityEngine;
    using Building.Storage;
    using Item.Resource;
    using Mars.Character.Action;
    using System;

    public class CarryResourceFromStorageToStorage : Behaviour2
    {
        protected Mars.World.Resource Resource;
        protected Storage From;
        protected Storage To;
        protected Mars.Item.Resource.Resource ResourceItem;
        protected List<Vector2> Path;
        protected bool IsPickingUp = false;
        protected World World;

        // Set resource amount to 0 to take all
        public CarryResourceFromStorageToStorage(Mars.World.Resource resource, Storage from, Storage to) : base()
        {
            Resource = resource;
            From = from;
            To = to;
        }

        public override void Init(Character character)
        {
            // Nearest tile to From
            Vector2? startN = World.NearestWalkableNeighbour(From.PosX, From.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (startN == null)
            {
                Debug.Log("Cannot find tile");
                return;
            }

            // Nearest tile to To
            Vector2 start = startN.GetValueOrDefault();

            Vector2? endN = World.NearestWalkableNeighbour(To.PosX, To.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                Debug.Log("Cannot find tile");
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            Actions.Add(new MoveTo(Character, (int)start.x, (int)start.y));
            Actions.Add(new TakeResourceFromStorage(Character, Resource, From));
            Actions.Add(new MoveTo(Character, (int)end.x, (int)end.y));
            Actions.Add(new PutResourceInStorage(Character, Resource, To));
        }

        public override void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}