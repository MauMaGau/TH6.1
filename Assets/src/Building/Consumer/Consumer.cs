namespace Mars.Building.Consumer
{
    using Mars.Building.Storage;
    using UnityEngine;
    using World;
    public abstract class Consumer : Building
    {
        public static new string DisplayText = "AbstractProcessor";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected bool HasResource;
        protected int ConsumeSpeed = 60;
        protected float LastConsumeTime;
        protected ResourceType ResourceToConsume;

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
                LastConsumeTime = Time.time;

                Storage nearestStorage = World.NearestStorage(PosX, PosY, ResourceToConsume);

                if (nearestStorage != null && nearestStorage.Resource.Amount > 0)
                {
                    HasResource = true;

                    nearestStorage.ChangeResourceAmount(-1);
                } else
                {
                    HasResource = false;
                }
            }
        }
    }
}