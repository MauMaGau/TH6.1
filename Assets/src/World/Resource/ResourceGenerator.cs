namespace Mars.World
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;

    public static class ResourceGenerator
    {
        public static ResourceType TopLayer(int x, int y)
        {
            ResourceType topResourceType = (ResourceType)(ValueAtPoint((int)(10000 + x * Chunk.Size) + x, (int)(10000 + y * Chunk.Size) + y) * 100);

            return (byte)topResourceType % 10 == 1 ? topResourceType : ResourceType.regolith; // should be mostly regolith
        }

        public static ResourceType MiddleLayer(int x, int y)
        {
            ResourceType topResourceType = (ResourceType)(ValueAtPoint((int)(20000 + x * Chunk.Size) + x, (int)(20000 + y * Chunk.Size) + y) * 100);

            return (byte)topResourceType % 10 == 1 ? topResourceType : ResourceType.regolith; // should be mostly regolith
        }

        public static ResourceType BottomLayer(int x, int y)
        {
            ResourceType topResourceType = (ResourceType)(ValueAtPoint((int)(20000 + x * Chunk.Size) + x, (int)(20000 + y * Chunk.Size) + y) * 100);

            return topResourceType;
        }


        public static bool ExistsAtPoint(int x, int y, float boundary)
        {
            return Mathf.PerlinNoise(x, y) > boundary;
        }

        public static float ValueAtPoint(int x, int y)
        {
            return Mathf.PerlinNoise(x * 0.021f, y * 0.021f);
        }
    }
}