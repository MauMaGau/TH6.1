namespace Mars.Building.Storage
{
    using Action;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using World;
    public abstract class Storage : Building
    {
        public static new string DisplayText = "AbstractStorage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Resource Resource;

        public Storage(int x, int y) : base(x, y) {}

        public override void Start()
        {
            BuildingActionTypes = new List<Type>()
            {
                typeof(Disable),
                typeof(Enable),
                typeof(SetStorageType)
            };

            base.Start();
        }

        public override void Built()
        {
            World.Storages.Add(this);

            base.Built();
        }

        public void SetResource(ResourceType resource)
        {
            Resource.Type = (byte)resource;
        }

        public void ChangeResourceAmount(int change)
        {
            Resource.Amount += (byte)change;
        }
    }
}