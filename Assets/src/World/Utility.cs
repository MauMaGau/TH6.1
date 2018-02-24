namespace Mars.World
{
    using System;
    using System.Collections.Generic;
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

        public static GameObject BuildFromPrefab(string prefab, Transform parent, Vector3 pos)
        {
            GameObject p = Resources.Load(prefab) as GameObject;
            GameObject go = GameObject.Instantiate(p);

            go.transform.SetParent(parent);
            go.transform.localScale = new Vector3(1, 1, 1);
            go.transform.position = pos;

            return go;
        }

        public static GameObject BuildFromPrefab(string prefab, Transform parent)
        {
            return BuildFromPrefab(prefab, parent, new Vector3(0, 0, 0));
        }

        public static bool IsOnScreen()
        {
            return true;
        }

        public static double PercentageOf(float x, float total, int rounding)
        {
            return Math.Round((100 / total) * x, rounding);
        }

        public static void ShuffleList<T>(List<T> list)
        {
            int n = list.Count;
            UnityEngine.Random rnd = new UnityEngine.Random();
            while (n > 1)
            {
                int k = (UnityEngine.Random.Range(0, n) % n);
                n--;
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

    }
}