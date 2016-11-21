namespace Mars.Building.Test
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using World;
    public abstract class Mine : Building
    {
        public static new string DisplayText = "AbstractMine";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected int Layer = 0;
        protected int Speed = 60;
        protected float LastDigTime;
        protected bool CanMine = false;
        protected Resource ResourceToMine;
        protected int StoredAmount;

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
                LastDigTime = Time.time;

                if (ResourceToMine.Amount > 0)
                {
                    ResourceToMine.Amount -= 1;

                    Storage nearestStorage = World.NearestStorage(PosX, PosY, (ResourceType)ResourceToMine.Type);

                    if (nearestStorage != null)
                    {
                        nearestStorage.SetResource((ResourceType)ResourceToMine.Type);
                        nearestStorage.ChangeResourceAmount(1);
                    }
                    else
                    {
                        StoredAmount += 1;
                        Debug.Log("Self storing");
                    }
                }
            }
        }
    }
}