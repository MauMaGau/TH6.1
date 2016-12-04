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
        protected int ConsumeSpeed = 10;
        protected float LastConsumeTime;
        protected List<Resource> ResourcesConsumedPerProcess = new List<Resource>();

        public Consumer(int x, int y) : base(x, y)
        {
            foreach (Resource required in ResourcesConsumedPerProcess)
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

            if (Time.time > LastConsumeTime + ConsumeSpeed)
            {
                Consume();
            }
        }

        public override byte AddResource(Resource resource, bool force = false)
        {
            byte leftover = base.AddResource(resource, force);

            if (Time.time > LastConsumeTime + ConsumeSpeed || !HasResource)
            {
                Consume();
            }

            return leftover;
        }

        protected bool Consume()
        {
            LastConsumeTime = Time.time;

            HasResource = false;
            bool canConsume = true;

            foreach (Resource toConsume in ResourcesConsumedPerProcess)
            {
                if (HaveResourceType(toConsume.Type) >= toConsume.Amount)
                {
                    continue;
                }
                        
                if (CanTakeFromNeighbours(toConsume))
                {
                    continue;
                }

                if (toConsume.Amount > ResourcesScheduledForPickup)
                {
                    AskForResource(toConsume);
                }

                canConsume = false;
            }

            if (canConsume)
            {
                foreach (Resource toConsume in ResourcesConsumedPerProcess)
                {
                    Resource consume = new Resource(toConsume.Type, toConsume.Amount);

                    // Add any to required that is in local storage
                    if (HaveResourceType(consume.Type) > 0)
                    {
                        consume.Amount -= TakeResource(consume).Amount;
                    }

                    // Add any from neighbours to local storage
                    if (consume.Amount > 0)
                    {
                        TakeFromNeighbours(consume);
                    }

                    // Add any to required from local storage (added from neighbours)
                    if (HaveResourceType(consume.Type) > 0 && consume.Amount > 0)
                    {
                        consume.Amount -= TakeResource(consume).Amount;
                    }

                    if (consume.Amount > 0)
                    {
                        return false;
                    }
                }

                Consumed();
            }

            return canConsume;
        }

        protected virtual void Consumed() {
            HasResource = true;
        }
    }
}