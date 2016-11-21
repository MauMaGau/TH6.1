namespace Mars.Building.Test
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using World;
    public abstract class Storage : Building
    {
        public static new string DisplayText = "AbstractStorage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public Resource Resource;

        public Storage(int x, int y) : base(x, y) {}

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
            Debug.Log(Resource.Amount);

        }
    }
}