namespace Mars.Building.Storage
{
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Storage : Building
    {
        public static new string DisplayText = "AbstractStorage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public List<Resource> HaveResources = new List<Resource>();
        public List<ResourceType> WantResourceTypes = new List<ResourceType>();
        protected byte MaxStoredAmount = 255;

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
            Debug.Log("hmm");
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
        public byte AddResource(Resource resource, bool force = false)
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
                Resource taken = nearestStorage.TakeResource(resource);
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

                AddResource(taken);

                if (taken.Amount < resource.Amount)
                {
                    return TakeFromNeighbours(resource);
                }
            }

            return true;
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

    }
}