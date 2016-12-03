namespace Mars.Building.Consumer
{
    using Character.Action;
    using Mars.Building.Storage;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Consumer : Storage
    {
        public static new string DisplayText = "AbstractProcessor";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected bool HasResource;
        protected int ConsumeSpeed = 60;
        protected float LastConsumeTime;
        protected List<Resource> ResourcesConsumedPerProcess = new List<Resource>();

        public Consumer(int x, int y) : base(x, y) { }

        public override void Built()
        {
            base.Built();
        }

        public override void Update()
        {
            base.Update();

            if (!Enabled)
            {
                return;
            }

            if (Time.time > LastConsumeTime + ConsumeSpeed)
            {
                if (Consume())
                {
                    LastConsumeTime = Time.time;

                    HasResource = true;
                }
                else
                {
                    HasResource = false;
                }
            }
        }

        protected bool Consume()
        {
            bool canConsume = true;

            foreach (Resource have in HaveResources)
            {
                foreach (Resource toConsume in ResourcesConsumedPerProcess)
                {
                    if (toConsume.Type == have.Type)
                    {
                        if (have.Amount >= toConsume.Amount)
                        {
                            continue;
                        }
                        else
                        {
                            Storage nearestStorage = World.NearestStorageHaving(PosX, PosY, toConsume.Type);

                            if (nearestStorage == null)
                            {
                                return false;
                            }

                            if (SpacialUtility.IsNeighbour(PosX, PosY, nearestStorage.PosX, nearestStorage.PosY))
                            {
                                Resource taken = nearestStorage.TakeResource(toConsume);

                                AddResource(taken);

                                if (taken.Amount < toConsume.Amount)
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                canConsume = false;

                                AAction job = new CarryResourceFromStorageToStorage(toConsume, nearestStorage, this, PosX, PosY);

                                World.JobQueue.AddJob(job);
                            }
                        }
                    }
                }
            }

            if (!canConsume)
            {
                return false;
            }

            return true;
        }
    }
}