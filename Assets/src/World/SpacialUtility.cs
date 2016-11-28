namespace Mars.World
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class SpacialUtility
    {
        public static float CheapDistance(float ax, float ay, float bx, float by)
        {
            return (bx - ax) * (bx - ax) + (by - ay) * (by - ay);
        }
    }
}