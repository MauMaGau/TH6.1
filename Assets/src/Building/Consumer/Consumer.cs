namespace Mars.Building.Consumer
{
    using Action;
    using Character.Action;
    using Mars.Building.Storage;
    using Power;
    using System;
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
        protected bool Consuming;
        protected List<Resource> ResourcesConsumedPerProcess = new List<Resource>();

        public Consumer(int x, int y, string name) : base(x, y, name)
        {
            foreach (Resource required in ResourcesConsumedPerProcess)
            {
                SetWantResourceType(required.Type, false);
            }
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Enabled", Enabled.ToString());
            Info.Add("debug-States", String.Join(", ", States.ToArray()));
            Info.Add("debug-Has resource", HasResource.ToString());
            Info.Add("User Disabled", UserDisabled.ToString());
            Info.Add("Power", HasPower.ToString());
            PowerLine powerLine = World.GetPowerLine(PosX, PosY);
            if (powerLine != null)
            {
                if (powerLine.Circuit != null)
                {
                    Info.Add("debug-Circuit", powerLine.Circuit.ID.ToString());
                    Info.Add("Power Level", powerLine.Circuit.PowerAmount().ToString());
                }
                else
                {
                    Info.Add("debug-Circuit", "No Circuit");
                }
            }
            else
            {
                Info.Add("debug-Circuit", "No powerline");
            }

            return Info;
        }

        public override void Built()
        {
            base.Built();
        }

        public override void Start()
        {
            BuildingActionTypes = new Dictionary<String, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
                {"Reset", typeof(Reset) },
            };

            base.Start();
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
                HasResource = Consume();

                if (!HasResource)
                {
                    AddState("no-resource");
                }
                else
                {
                    RemoveState("no-resource");
                }
            }
        }

        public override byte AddResource(Resource resource, bool force = false)
        {
            byte leftover = base.AddResource(resource, force);

            if (!Consuming && (Time.time > LastConsumeTime + ConsumeSpeed || !HasResource))
            {
                Consume(true);
            }

            return leftover;
        }

        protected bool Consume(bool onlyLocal = false)
        {
            Consuming = true;

            LastConsumeTime = Time.time;

            bool canConsume = true;

            foreach (Resource toConsume in ResourcesConsumedPerProcess)
            {
                if (HaveResourceType(toConsume.Type) >= toConsume.Amount)
                {
                    continue;
                }
                        
                if (CanTakeFromNeighbours(toConsume, true))
                {
                    continue;
                }

                if (!onlyLocal && toConsume.Amount > ResourcesScheduledForPickup)
                {
                    AskForResource(toConsume, 100, true);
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
                        TakeFromNeighbours(consume, true);
                    }

                    // Add any to required from local storage (added from neighbours)
                    if (HaveResourceType(consume.Type) > 0 && consume.Amount > 0)
                    {
                        consume.Amount -= TakeResource(consume).Amount;
                    }

                    if (consume.Amount > 0)
                    {
                        Consuming = false;

                        return false;
                    }
                }

                Consumed();
            }

            Consuming = false;

            return canConsume;
        }

        protected virtual void Consumed() {}
    }
}