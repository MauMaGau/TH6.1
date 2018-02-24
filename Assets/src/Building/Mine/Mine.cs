namespace Mars.Building.Mine
{
    using Character.Action;
    using Mars.Building.Storage;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class AMine : Storage
    {
        public static new string DisplayText = "AbstractMine";
        public static new bool IsMultiPlaceable { get { return false; } }
        public Resource ResourceToMine;

        protected byte ResourceMinedPerProcess = 1;
        protected int Layer = 0;
        protected int Speed = 5;
        protected float LastDigTime;
        protected bool CanMine = false;
        protected bool MineFromTile = true;

        public AMine(int x, int y) : base(x, y, DisplayText)
        {
            MaxStoredAmount = 1;
        }

        public override void Built()
        {
            base.Built();

            if (MineFromTile)
            {
                Resource resource = World.GetTileResource(PosX, PosY, Layer);

                if (resource != null && resource.Type == ResourceToMine.Type)
                {
                    CanMine = true;

                    ResourceToMine = resource;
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

            // Ensure mining wont override max storage
            if (Time.time > LastDigTime + Speed)
            {
                LastDigTime = Time.time;

                if (!MineFromTile || HaveResourceType(ResourceToMine.Type) + ResourceMinedPerProcess <= MaxStoredAmount)
                {
                    Complete();
                }

                if (HaveResourceType(ResourceToMine.Type) > ResourcesScheduledForPickup)
                {
                    OffloadStorage();
                }
            }
        }

        protected void Complete()
        {
            if (ResourceToMine.Amount > 0 || !MineFromTile)
            {
                if (MineFromTile)
                {
                    ResourceToMine.Amount -= ResourceMinedPerProcess;

                    World.SetTileResource(PosX, PosY, Layer, ResourceToMine);
                }

                Resource mined = new Resource(ResourceToMine.Type, ResourceMinedPerProcess);

                AddResource(mined, true);
            }
            else
            {
                CanMine = false;
                Debug.Log("Mine out of resource");
            }
        }
    }
}