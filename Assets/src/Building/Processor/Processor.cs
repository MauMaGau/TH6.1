namespace Mars.Building.Processor
{
    using Character.Action;
    using Mars.Building.Storage;
    using UnityEngine;
    using World;
    public abstract class Processor : Building
    {
        public static new string DisplayText = "AbstractProcessor";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected bool Processing;
        protected int ProcessSpeed = 60;
        protected int SearchSpeed = 10;
        protected float ProcessStartTime;
        protected float LastSearchTime;
        protected Resource ResourceToProcess = new Resource();
        protected ResourceType ResourceToCreate;
        protected int StoredAmount;

        public Processor(int x, int y) : base(x, y) { }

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

            if (!Processing && ResourceToProcess.Amount > 0)
            {
                Processing = true;

                ProcessStartTime = Time.time;

                ResourceToProcess.Amount -= 1;
            }

            if (Processing)
            {
                if (Time.time > ProcessStartTime + ProcessSpeed)
                {
                    Processing = false;

                    StoredAmount += 1;

                    Storage nearestStorage = World.NearestStorage(PosX, PosY, ResourceToCreate);

                    if (nearestStorage != null)
                    {
                        nearestStorage.SetResource(ResourceToCreate);
                        nearestStorage.ChangeResourceAmount(1);
                    }
                }

                return;
            }

            if (Time.time > LastSearchTime + SearchSpeed)
            {
                LastSearchTime = Time.time;

                Storage nearestStorage = World.NearestStorage(PosX, PosY, (ResourceType)ResourceToProcess.Type);

                if (nearestStorage != null && nearestStorage.Resource.Amount > 0)
                {
                    AAction job = new CarryResourceFromStorageToProcessor(nearestStorage, this, PosX, PosY);

                    World.JobQueue.AddJob(job);

                    //nearestStorage.ChangeResourceAmount(-1);
                    //ResourceToProcess.Amount -= 1;
                }
            }
        }

        public void AddRequiredResource(byte amount)
        {
            ResourceToProcess.Amount += 1;
        }
    }
}