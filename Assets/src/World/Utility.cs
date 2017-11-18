namespace Mars.World
{
    using System;
    using UnityEngine;

    public class Utility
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

        public static GameObject BuildFromPrefab(string prefab, Transform parent)
        {
            GameObject p = Resources.Load(prefab) as GameObject;
            GameObject go = GameObject.Instantiate(p);

            go.transform.SetParent(parent);
            go.transform.localScale = new Vector3(1, 1, 1);
            go.transform.localPosition = new Vector2(0, 0);

            return go;
        }

        public static bool IsOnScreen()
        {
            return true;
        }

        public static double PercentageOf(float x, float total, int rounding)
        {
            return Math.Round((100 / total) * x, rounding);
        }

    }
}