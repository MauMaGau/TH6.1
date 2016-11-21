namespace Mars.World
{
    using UnityEngine;
    using System.Collections;

    public class TextureMap
    {

        public Vector2[,] Map;

        /*
            xtiles = how many tiles wide?
            ytiles = how many tiles high?
            tileWidth = how wide is each tile (implies square tiles)

            return an array of V2s whose index is a block type then 0-3 (corresponding to tl, tr, br, bl) and V2 is pos of tile in sprite
        */
        public TextureMap(int xTiles, int yTiles, int tileWidth)
        {
            int totalTiles = xTiles * yTiles;

            int textureWidth = xTiles * tileWidth;
            int textureHeight = yTiles * tileWidth;

            float tileWidthFraction = (float)tileWidth / (float)textureWidth;
            float tileHeightFraction = (float)tileWidth / (float)textureHeight;

            Map = new Vector2[totalTiles, 4];

            int I = 0; // each I is a block type, from top left to bottom right
            for (int x = 0; x < xTiles; x++)
            {
                for (int y = 0; y < yTiles; y++)
                {
                    // TopLeft
                    Map[I, 0] = new Vector2(x * tileWidthFraction, y * tileHeightFraction);
                    // TopRight
                    Map[I, 1] = new Vector2(x * tileWidthFraction + tileWidthFraction, y * tileHeightFraction);
                    // BottomRight
                    Map[I, 2] = new Vector2(x * tileWidthFraction + tileWidthFraction, y * tileHeightFraction + tileHeightFraction);
                    // BottomLeft
                    Map[I, 3] = new Vector2(x * tileWidthFraction, y * tileHeightFraction + tileHeightFraction);
                    I++;
                }
            }
        }

    }
}