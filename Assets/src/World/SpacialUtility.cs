namespace Mars.World
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class SpacialUtility
    {
        public static bool IsNeighbour(int ax, int ay, int bx, int by)
        {
            return (
                ax - bx <= 1 &&
                ax - bx >= -1 &&
                ay - by <= 1 &&
                ay - by >= -1
            );
        }

        public static float CheapDistance(float ax, float ay, float bx, float by)
        {
            return (bx - ax) * (bx - ax) + (by - ay) * (by - ay);
        }
    }
}