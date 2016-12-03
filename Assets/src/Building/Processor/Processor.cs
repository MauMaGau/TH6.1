namespace Mars.Building.Processor
{
    using Character.Action;
    using Mars.Building.Storage;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Processor : Storage
    {
        public static new string DisplayText = "AbstractProcessor";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected int ProcessSpeed = 10;
        protected float ProcessStartTime;
        protected List<Resource> ResourcesRequiredPerProcess = new List<Resource>();
        protected List<Resource> ResourcesCreatedPerProcess = new List<Resource>();

        public Processor(int x, int y) : base(x, y) {
        }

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

            if (Time.time > ProcessStartTime + ProcessSpeed)
            {
                Process();
            }

        }

        protected bool Process()
        {
            ProcessStartTime = Time.time;

            bool canProcess = true;

            foreach (Resource required in ResourcesRequiredPerProcess)
            {
                if (HaveResourceType(required.Type) >= required.Amount)
                {
                    continue;
                }

                if (CanTakeFromNeighbours(required))
                {
                    continue;
                }

                AskForResources();

                canProcess = false;
            }

            if (canProcess)
            {
                foreach (Resource required in ResourcesRequiredPerProcess)
                {
                    if (HaveResourceType(required.Type) > 0)
                    {
                        required.Amount -= TakeResource(required).Amount;
                    }

                    if (required.Amount > 0)
                    {
                        TakeFromNeighbours(required);
                    }
                }

                foreach (Resource created in ResourcesCreatedPerProcess)
                {
                    AddResource(new Resource(created.Type, created.Amount));
                }
            }

            return true;
        }

        protected bool AskForResources()
        {
            foreach (ResourceType want in WantResourceTypes)
            {
                Storage nearestStorage = World.NearestStorageHaving(PosX, PosY, want);

                if (nearestStorage == null)
                {
                    return false;
                }

                if (SpacialUtility.IsNeighbour(PosX, PosY, nearestStorage.PosX, nearestStorage.PosY))
                {
                    Resource toTake = new Resource(want);
                    toTake.Type = want;
                    foreach (Resource required in ResourcesRequiredPerProcess)
                    {
                        if (required.Type == want)
                        {
                            toTake.Amount = required.Amount;
                        }
                    }

                    Resource taken = nearestStorage.TakeResource(toTake);

                    AddResource(taken);

                    if (taken.Amount < toTake.Amount)
                    {
                        return false;
                    }
                }
                else
                {
                    foreach (Resource required in ResourcesRequiredPerProcess)
                    {
                        if (required.Type == want)
                        {
                            AAction job = new CarryResourceFromStorageToStorage(required, nearestStorage, this, PosX, PosY);

                            World.JobQueue.AddJob(job);
                        }
                    }
                }
            }

            return true;
        }

        protected bool DeductResourcesFromHave()
        {
            List<Resource> resourcesToDeduct = new List<Resource>();

            foreach (Resource required in ResourcesRequiredPerProcess)
            {
                bool enoughResource = false;

                foreach (Resource have in HaveResources)
                {
                    if (have.Type == required.Type && have.Amount >= required.Amount)
                    {
                        enoughResource = true;

                        resourcesToDeduct.Add(have);
                    }
                }

                if (!enoughResource)
                {
                    return false;
                }
            }

            foreach (Resource deduct in resourcesToDeduct)
            {
                foreach (Resource have in HaveResources)
                {
                    if (have.Type == deduct.Type)
                    {
                        have.Amount -= deduct.Amount;
                    }
                }
            }

            return true;
        }
    }
}