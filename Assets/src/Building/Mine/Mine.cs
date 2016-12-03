namespace Mars.Building.Mine
{
    using Character.Action;
    using Mars.Building.Storage;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Mine : Storage
    {
        public static new string DisplayText = "AbstractMine";
        public static new bool IsMultiPlaceable { get { return false; } }
        public Resource ResourceToMine;

        protected byte ResourceMinedPerProcess = 1;
        protected int Layer = 0;
        protected int Speed = 5;
        protected float LastDigTime;
        protected bool CanMine = false;

        public Mine(int x, int y) : base(x, y){}

        public override void Built()
        {
            base.Built();

            Resource resource = World.GetTileResource(PosX, PosY, Layer);

            if (resource != null && resource.Type == ResourceToMine.Type)
            {
                if (ResourceToMine.Type == ResourceType.regolith)
                {
                    CanMine = true;

                    ResourceToMine = resource;
                }
            }
        }

        public override void Update()
        {
            base.Update();

            if (!Enabled)
            {
                return;
            }

            if (!CanMine)
            {
                return;
            }

            if (Time.time > LastDigTime + Speed)
            {
                Complete();
            }
        }

        protected void Complete()
        {
            LastDigTime = Time.time;

            if (ResourceToMine.Amount > 0)
            {
                ResourceToMine.Amount -= ResourceMinedPerProcess;

                World.SetTileResource(PosX, PosY, Layer, ResourceToMine);

                Resource mined = new Resource(ResourceToMine.Type, ResourceMinedPerProcess);

                AddResource(mined, true);

                Storage nearestStorage = World.NearestStorageWanting(PosX, PosY, ResourceToMine.Type);
                
                if (nearestStorage != null)
                {
                    if (SpacialUtility.IsNeighbour(PosX, PosY, nearestStorage.PosX, nearestStorage.PosY))
                    {
                        // Transfer to neighbour
                        nearestStorage.AddResource(TakeResource(ResourceToMine, true));
                    }
                    //else
                    //{
                    //    AAction job = new CarryResourceFromStorageToStorage(ResourceToMine, this, nearestStorage, PosX, PosY);

                    //    World.JobQueue.AddJob(job);
                    //}
                }
            }
            else
            {
                CanMine = false;
                Debug.Log("Mine out of resource");
            }
        }
    }
}