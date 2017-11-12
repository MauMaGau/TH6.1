namespace Mars.Building.Storage
{
    using Character.Action;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    using UnityEngine.UI;

    public abstract class Storage : Building
    {
        public static new string DisplayText = "AbstractStorage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public List<Resource> HaveResources = new List<Resource>();
        public List<ResourceType> WantResourceTypes = new List<ResourceType>();
        protected byte MaxStoredAmount = 1;
        protected byte ResourcesScheduledForPickup = 0;
        protected List<Storage> StoragesScheduledForPickup = new List<Storage>();
        protected List<CarryResourceFromStorageToStorage> PickUpJobs = new List<CarryResourceFromStorageToStorage>();
        protected bool ShouldStockpile;
        protected float LastAskedTime;
        protected int AskSpeed = 5;
        protected GameObject ProgressBar;
        protected Image ProgressBarImage;
        protected Text ProgressBarLabel;

        public Storage(int x, int y) : base(x, y) { }

        public override void Start()
        {
            base.Start();
        }

        public override void Built()
        {
            World.Storages.Add(this);

            CreateUIOverlay();

            base.Built();
        }

        public override void Update()
        {
            base.Update();

            UpdateUIOverlay();

            if (ShouldStockpile && Time.time > LastAskedTime + AskSpeed)
            {
                LastAskedTime = Time.time;

                foreach (ResourceType want in WantResourceTypes)
                {
                    RequestResource(want);
                }
            }
        }

        public bool ToggleStockpile()
        {
            ShouldStockpile = !ShouldStockpile;

            if (ShouldStockpile == false)
            {
                foreach (CarryResourceFromStorageToStorage job in PickUpJobs)
                {
                    job.Cancel();
                }

                PickUpJobs.Clear();

                StoragesScheduledForPickup.Clear();
            }

            return ShouldStockpile;
        }

        public bool IsStockpiling()
        {
            return ShouldStockpile;
        }

        public bool WantResourceType(ResourceType resourceType)
        {
            foreach (ResourceType type in WantResourceTypes)
            {
                if (type == resourceType || type == 0)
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

        public void RequestResource(ResourceType wantType)
        {
            TakeFromNeighbours(new Resource(wantType, MaxStoredAmount));

            AskForResource(new Resource(wantType, MaxStoredAmount));
        }

        public void Empty()
        {
            HaveResources.Clear();
        }

        /*
         * Returns resources leftover
         */
        public virtual byte AddResource(Resource resource, bool force = false)
        {
            if (resource.Amount < 1)
            {
                return 0;
            }

            // If we'll accept any resource, accept this and set as the resource we want
            if (WantResourceType((ResourceType)(0)))
            {
                SetWantResourceType(resource.Type, true);
            }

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

        public Resource TakeResource(Resource resource, bool takeAll = false, bool includeStockpiles = false)
        {
            Resource take = new Resource(resource.Type);

            if (ShouldStockpile && !includeStockpiles)
            {
                return take;
            }

            foreach (Resource have in HaveResources)
            {
                if (have.Type == resource.Type)
                {
                    take.Amount += (takeAll ? have.Amount : (resource.Amount > have.Amount ? have.Amount : resource.Amount));

                    have.Amount -= take.Amount;

                    break;
                }
            }
            return take;
        }

        public bool CanTakeFromNeighbours(Resource resource, bool includeStockpiles = false)
        {
            if (resource.Amount == 0)
            {
                Debug.LogError("Amount cannot be 0");

                return false;
            }

            if (ShouldStockpile)
            {
                return false;
            }

            byte amount = 0;

            List<Storage> storages = World.StoragesInRangeHaving(PosX, PosY, resource.Type, 1, 2, includeStockpiles);

            if (storages.Count < 1)
            {
                return false;
            }

            foreach (Storage storage in storages)
            {
                if (Utility.IsNeighbour(PosX, PosY, storage.PosX, storage.PosY))
                {
                    amount += storage.HaveResourceType(resource.Type);
                }
            }

            return amount >= resource.Amount;
        }

        public bool TakeFromNeighbours(Resource resource, bool includeStockpiles = false)
        {
            if (resource.Amount == 0)
            {
                Debug.LogError("Amount cannot be 0");

                return false;
            }

            List<Storage> storages = World.StoragesInRangeHaving(PosX, PosY, resource.Type, 1, 2, includeStockpiles);

            if (storages.Count < 1)
            {
                return false;
            }

            foreach (Storage storage in storages)
            {
                if (Utility.IsNeighbour(PosX, PosY, storage.PosX, storage.PosY))
                {
                    Resource taken = storage.TakeResource(resource);

                    AddResource(taken, true);

                    if (taken.Amount < resource.Amount)
                    {
                        continue;
                    }
                }
            }

            return true;
        }

        public void PickedUp()
        {
            ResourcesScheduledForPickup = 0;
        }

        public void DroppedOff(Storage from)
        {
            StoragesScheduledForPickup.Remove(from);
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

        protected bool AskForResource(Resource required, int range = 100, bool includeStockpiles = false)
        {
            List<Storage> storages = World.StoragesInRangeHaving(PosX, PosY, required.Type, 1, range, includeStockpiles);

            if (storages == null)
            {
                return false;
            }

            foreach (Storage storage in storages)
            {
                if (StoragesScheduledForPickup.Contains(storage))
                {
                    continue;
                }

                CarryResourceFromStorageToStorage job = new CarryResourceFromStorageToStorage(required, storage, this, PosX, PosY);

                PickUpJobs.Add(job);

                World.JobQueue.AddJob(job);

                StoragesScheduledForPickup.Add(storage);

                // TODO: Fix this for multiple requried types
                ResourcesScheduledForPickup += HaveResourceType(required.Type);
            }
            return true;
        }

        protected void OffloadStorage()
        {
            foreach (Resource have in HaveResources)
            {
                if (have.Amount < 1 || WantResourceType(have.Type))
                {
                    continue;
                }

                Storage nearestStorage = World.NearestStorageWanting(PosX, PosY, have.Type);

                if (nearestStorage != null)
                {
                    if (Utility.IsNeighbour(PosX, PosY, nearestStorage.PosX, nearestStorage.PosY))
                    {
                        // Transfer to neighbour
                        nearestStorage.AddResource(TakeResource(have, true));
                    }
                    else
                    {
                        AAction job = new CarryResourceFromStorageToStorage(new Resource(have.Type, 0), this, nearestStorage, PosX, PosY);

                        World.JobQueue.AddJob(job);

                        ResourcesScheduledForPickup = HaveResourceType(have.Type);
                    }
                }
            }
        }

        protected void CreateUIOverlay()
        {
            ProgressBar = Utility.BuildFromPrefab("Prefabs/UI/Elements/ProgressBar", World.Instance.Reference.Canvas.transform);
            ProgressBarImage = ProgressBar.transform.Find("Bar").GetComponent<Image>();
            ProgressBarLabel = ProgressBar.transform.Find("Label").GetComponent<Text>();
        }

        protected void UpdateUIOverlay()
        {
            if (!Utility.IsOnScreen())
            {
                return;
            }

            if (HaveResources.Count < 1)
            {
                return;
            }

            float percent = Utility.PercentageOf(HaveResources[0].Amount, 255);

            ProgressBarImage.fillAmount = percent;
            ProgressBarLabel.text = (string)(HaveResources[0].Type).ToString() + " " + percent + "%";

            ProgressBar.transform.position = new Vector2(PosX + 0.5f, PosY + 0.25f);
        }
    }
}