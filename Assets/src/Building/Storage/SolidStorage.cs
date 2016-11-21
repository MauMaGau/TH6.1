namespace Mars.Building.Test
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using World;
    public class SolidStorage : Storage
    {
        public static new string DisplayText = "Solid Storage";
        public static new bool IsMultiPlaceable { get { return false; } }

        public SolidStorage(int x, int y) : base(x, y)
        {
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {70}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override void Update()
        {
            base.Update();

            if (!Enabled)
            {
                return;
            }
        }
    }
}