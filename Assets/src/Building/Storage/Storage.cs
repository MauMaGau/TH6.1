namespace Mars.Building.Storage
{
    using Character.Action;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Storage : Building
    {
        public static new string DisplayText = "AbstractStorage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public List<Resource> HaveResources = new List<Resource>();
        public List<ResourceType> WantResourceTypes = new List<ResourceType>();
        protected byte MaxStoredAmount = 1;
        protected byte ResourcesScheduledForPickup = 0;

        public Storage(int x, int y) : base(x, y) {}

        public override void Start()
        {
            base.Start();
        }

        public override void Built()
        {
            World.Storages.Add(this);

            base.Built();
        }

        public bool WantResourceType(ResourceType resourceType)
        {
            foreach (ResourceType type in WantResourceTypes)
            {
                if (type == resourceType)
                {
                    return true;
                }
            }

            return false;
        }

        public byte HaveResourceType(ResourceType resourceType)
        {
            foreach (Resource have in HaveResources)
            {
                if (have.Type == resourceType)
                {
                    return have.Amount;
                }
            }
            
            return 0;
        }

        public void SetWantResourceType(ResourceType resourceType, bool overideExisting = true)
        {
            if (overideExisting)
            {
                WantResourceTypes.Clear();
            }

            WantResourceTypes.Add(resourceType);
        }

        /*
         * Returns resources leftover
         */
        public virtual byte AddResource(Resource resource, bool force = false)
        {
            if (!WantResourceTypes.Contains(resource.Type) && !force)
            {
                Debug.Log("I do not want this resource");
                return resource.Amount;
            }

            bool alreadyHaveResourceType = false;
            byte leftover = 0;

            foreach (Resource have in HaveResources)
            {
                if (have.Type == resource.Type)
                {
                    // Only allow storage up to max amount
                    if (have.Amount + resource.Amount > MaxStoredAmount)
                    {
                        return resource.Amount;
                    }

                        alreadyHaveResourceType = true;

                    if (have.Amount + resource.Amount < MaxStoredAmount)
                    {
                        have.Amount += resource.Amount;
                    }
                    else
                    {
                        leftover -= (byte)(MaxStoredAmount - resource.Amount);
                        have.Amount = MaxStoredAmount;
                    }
                }
            }

            if (!alreadyHaveResourceType)
            {
                HaveResources.Add(resource);
            }


            return leftover;
        }

        public Resource TakeResource(Resource resource, bool takeAll = false)
        {
            Resource take = new Resource(resource.Type);

            foreach (Resource have in HaveResources)
            {
                if (have.Type == resource.Type)
                {
                    take.Amount += (takeAll ? have.Amount : resource.Amount);

                    have.Amount -= take.Amount;

                    break;
                }
            }
            
            return take;
        }

        public bool CanTakeFromNeighbours(Resource resource)
        {
            if (resource.Amount == 0)
            {
                Debug.LogError("Amount cannot be 0");

                return false;
            }

            byte amount = 0;

            Storage nearestStorage = World.NearestStorageHaving(PosX, PosY, resource.Type);

            if (nearestStorage == null)
            {
                return false;
            }

            if (SpacialUtility.IsNeighbour(PosX, PosY, nearestStorage.PosX, nearestStorage.PosY))
            {
                amount += nearestStorage.HaveResourceType(resource.Type);
            }

            return amount >= resource.Amount;
        }

        public bool TakeFromNeighbours(Resource resource)
        {
            if (resource.Amount == 0)
            {
                Debug.LogError("Amount cannot be 0");

                return false;
            }

            Storage nearestStorage = World.NearestStorageHaving(PosX, PosY, resource.Type);

            if (nearestStorage == null)
            {
                return false;
            }

            if (SpacialUtility.IsNeighbour(PosX, PosY, nearestStorage.PosX, nearestStorage.PosY))
            {
                Resource taken = nearestStorage.TakeResource(resource);

                AddResource(taken, true);

                if (taken.Amount < resource.Amount)
                {
                    return TakeFromNeighbours(resource);
                }
            }

            return true;
        }

        public void PickedUp()
        {
            ResourcesScheduledForPickup = 0;
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            foreach (Resource have in HaveResources)
            {
                if (have.Amount > 0)
                {
                    Info.Add(have.Type.ToString(), have.Amount.ToString());
                }
            }

            return Info;
        }

        protected bool AskForResource(Resource required)
        {
            Storage nearestStorage = World.NearestStorageHaving(PosX, PosY, required.Type);

            if (nearestStorage == null)
            {
                return false;
            }

            AAction job = new CarryResourceFromStorageToStorage(required, nearestStorage, this, PosX, PosY);

            World.JobQueue.AddJob(job);

            // TODO: Fix this for multiple requried types
            ResourcesScheduledForPickup = HaveResourceType(required.Type);

            return true;
        }
    }
}