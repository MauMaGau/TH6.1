namespace Mars.Building.Processor
{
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

        public Processor(int x, int y, string name) : base(x, y, name)
        {
            foreach (Resource required in ResourcesRequiredPerProcess)
            {
                SetWantResourceType(required.Type, false);
            }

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

                OffloadStorage();
            }
        }

        public override byte AddResource(Resource resource, bool force = false)
        {
            byte leftover = base.AddResource(resource, force);


            if (Time.time > ProcessStartTime + ProcessSpeed)
            {
                Process();

                OffloadStorage();
            }

            return leftover;
        }

        protected bool Process()
        {
            ProcessStartTime = Time.time;

            bool canProcess = true;

            int havesFull = 0;

            // Do not process if no space in storage
            foreach (Resource toCreate in ResourcesCreatedPerProcess)
            {
                if (HaveResourceType(toCreate.Type) + toCreate.Amount > MaxStoredAmount)
                {
                    havesFull++;
                }
            }

            if (havesFull == ResourcesCreatedPerProcess.Count)
            {
                return false;
            }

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

                if (required.Amount > ResourcesScheduledForPickup)
                {
                    AskForResource(required);
                }

                Debug.Log("Have no " + required.Type);

                canProcess = false;
            }

            if (canProcess)
            {
                foreach (Resource required in ResourcesRequiredPerProcess)
                {
                    Resource toTake = new Resource(required.Type, required.Amount);

                    // Add any to required that is in local storage
                    if (HaveResourceType(required.Type) > 0)
                    {
                        toTake.Amount -= TakeResource(toTake).Amount;
                    }

                    // Add any from neighbours to local storage
                    if (toTake.Amount > 0)
                    {
                        TakeFromNeighbours(toTake);
                    }

                    // Add any to required from local storage (added from neighbours)
                    if (HaveResourceType(toTake.Type) > 0 && toTake.Amount > 0)
                    {
                        toTake.Amount -= TakeResource(toTake).Amount;
                    }

                    if (toTake.Amount > 0)
                    {
                        return false;
                    }
                }

                foreach (Resource created in ResourcesCreatedPerProcess)
                {
                    AddResource(new Resource(created.Type, created.Amount), true);
                }
            }

            return true;
        }
    }
}