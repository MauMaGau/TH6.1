namespace Mars.Building.Test
{
    using UnityEngine;
    using System.Collections;
    using System;

    public class Door : Building
    {
        public static new string DisplayText = "Door";
        public static new bool IsMultiPlaceable { get { return false; } }

        // Use this for initialization
        public Door(int x, int y) : base(x, y){}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {12}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }
    }
}