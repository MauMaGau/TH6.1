namespace Mars.Building.Mine
{
    using Character.Action;
    using Mars.Building.Storage;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Mine : Building
    {
        public static new string DisplayText = "AbstractMine";
        public static new bool IsMultiPlaceable { get { return false; } }
        public Resource ResourceToMine;
        public byte StoredAmount;

        protected int Layer = 0;
        protected int Speed = 10;
        protected float LastDigTime;
        protected bool CanMine = false;

        public Mine(int x, int y) : base(x, y)
        {
            Resource? resourceN = World.GetTileResource(x, y, 0);

            if (resourceN != null)
            {
                ResourceToMine = resourceN.GetValueOrDefault();

                if (ResourceToMine.Type == (byte)ResourceType.regolith)
                {
                    CanMine = true;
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
                ResourceToMine.Amount -= 1;
                StoredAmount += 1;

                Storage nearestStorage = World.NearestStorage(PosX, PosY, (ResourceType)ResourceToMine.Type);

                if (nearestStorage != null)
                {
                    AAction job = new CarryResourceFromMineToStorage(this, nearestStorage, PosX, PosY);

                    World.JobQueue.AddJob(job);
                }
            }
        }

        public override Dictionary<string, string> GetInfo()
        {
            return new Dictionary<string, string>
            {
                {"Type", DisplayText},
                {"Stored",  StoredAmount.ToString()}
            };
        }
    }
}