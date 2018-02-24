namespace Mars.Building.Test
{
    using UnityEngine;
    using System.Collections;
    using System;

    public class Cube : Building
    {
        public static new string DisplayText = "Test Cube";
        public static new bool IsMultiPlaceable { get { return false; } }

        // Use this for initialization
        public Cube(int x, int y) : base(x, y, DisplayText) {}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {11}
            };

            SpriteValueMap = new byte[1, 1] {
                {21}
            };
        }
    }
}