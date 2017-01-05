namespace Mars.Building.Structure
{
    using Mars.World;
    using Mars.Subscriber;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System;

    public class ThickWall : Wall
    {
        public static new string DisplayText = "Thick Wall";
        public static new bool IsMultiPlaceable { get { return true; } }

        // Use this for initialization
        public ThickWall(int x, int y) : base(x, y){}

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