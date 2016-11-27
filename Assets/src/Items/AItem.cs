namespace Mars.Item
{
    using Mars.World;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;

    public abstract class AItem
    {
        public byte Value;
        public byte SpriteValue;
        public string SpriteSheet;
        public int PosX;
        public int PosY;

        protected World World;

        public AItem()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
        }

        public virtual void Update() { }
    }
}