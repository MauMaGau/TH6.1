namespace Mars.Building.Processor
{
    using Mars.Building.Storage;
    using UnityEngine;
    using World;
    public abstract class Processor : Building
    {
        public static new string DisplayText = "AbstractProcessor";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected int Speed = 60;
        protected float LastProcessTime;
        protected ResourceType ResourceToProcess;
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

            if (Time.time > LastProcessTime + Speed)
            {
                LastProcessTime = Time.time;

                Storage nearestStorage = World.NearestStorage(PosX, PosY, ResourceToProcess, true);

                if (nearestStorage != null)
                {
                    nearestStorage.ChangeResourceAmount(-1);

                    nearestStorage = World.NearestStorage(PosX, PosY, ResourceToCreate, false);

                    if (nearestStorage != null)
                    {
                        nearestStorage.SetResource(ResourceToCreate);
                        nearestStorage.ChangeResourceAmount(1);
                    } else
                    {
                        StoredAmount += 1;
                    }
                }
            }
        }
    }
}