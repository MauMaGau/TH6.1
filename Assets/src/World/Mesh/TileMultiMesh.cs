namespace Mars.World
{
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;

    public class TileMultiMesh : MonoBehaviour
    {
        protected int Width;
        protected int Depth;
        public float TileSize = 1f;

        public static Texture Texture;
        public static float Height = 0f;

        private MeshFilter MeshFilter;
        private MeshRenderer MeshRenderer;

        private TextureMap TextureMap;

        private Tile[,] TileMap;

        private Mesh Mesh;

        private byte[,] PreviousValues;
        private int[,] PreviousSpriteSheet;
        private bool[] SpriteSheetValuesChanged;

        bool FirstRun = true;
        int MaterialsLength;
        int TextureMapMapsLength;
        int SpriteSheetLength;
        int TrisLength;
        protected List<int> SpriteTriangles = new List<int>();


        public void Build(Tile[,] tileMap, TextureMap textureMap, string[] spriteSheets, string shader = "Sprites/Diffuse", string layer = "building", bool clear = false)
        {
            if (FirstRun)
            {
                TextureMap = textureMap;
                TileMap = tileMap;

                Width = (int)TileMap.GetLength(0);
                Depth = (int)TileMap.GetLength(1);

                SpriteSheetLength = spriteSheets.GetLength(0);
                
                MaterialsLength = SpriteSheetLength;
                TextureMapMapsLength = TextureMap.Map.GetLength(0);

                if (PreviousValues == null)
                {
                    PreviousValues = new byte[Width, Depth];
                }

                if (PreviousSpriteSheet == null)
                {
                    PreviousSpriteSheet = new int[Width, Depth];
                }

                MeshFilter = GetComponent<MeshFilter>() as MeshFilter;
                MeshRenderer = GetComponent<MeshRenderer>() as MeshRenderer;

                if (MeshFilter == null)
                {
                    MeshFilter = gameObject.AddComponent<MeshFilter>() as MeshFilter;
                }
                if (MeshRenderer == null)
                {
                    MeshRenderer = gameObject.AddComponent<MeshRenderer>() as MeshRenderer;
                }


                Material[] materials = new Material[SpriteSheetLength];
                for (int i = 0; i < SpriteSheetLength; i++)
                {
                    Texture2D texture = Resources.Load<Texture2D>(spriteSheets[i]);
                    materials[i] = new Material(MeshRenderer.material);
                    materials[i].shader = Shader.Find(shader);
                    materials[i].mainTexture = texture;
                }
                MeshRenderer.materials = materials;

                FirstRun = false;
            }

            SpriteSheetValuesChanged = new bool[SpriteSheetLength];

            int[,] tris = createMesh(layer);
            TrisLength = tris.GetLength(1);

            int j = 0;
            foreach (string spriteSheet in spriteSheets)
            {
                if (FirstRun || SpriteSheetValuesChanged[j] || clear)
                {
                    createSubMesh(j, tris);
                }
                j++;
            }

            Mesh.RecalculateNormals();
        }

        /* Create a submesh for each spritesheet
         * And apply the tris relating to that sheet
         */
        private void createSubMesh(int spriteSheetIndex, int[,] tris)
        {
            SpriteTriangles.Clear();// = new int[TrisLength];

            for (int i = 0; i < TrisLength; i++)
            {
                SpriteTriangles.Add(tris[spriteSheetIndex, i]);
            }

            Mesh.SetTriangles(SpriteTriangles, spriteSheetIndex);
        }

        private int[,] createMesh(string layer = "building")
        {
            int totalTiles = Width * Depth;
            Vector3[] verts = new Vector3[totalTiles * 4];
            Vector2[] uvs = new Vector2[totalTiles * 4];
            int[,] tris = new int[MaterialsLength, totalTiles * 6];
            byte value = 0;
            bool isEmpty = false;
            int spriteSheetIndex;

            Mesh = MeshFilter.mesh;

            // For each tile (each xz), create 4 verts, 4 uvs, and 2 triangles
            int Vi = 0;
            int Ti = 0;
            int TlV = 0;
            int TrV = 0;
            int BrV = 0;
            int BlV = 0;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Depth; y++)
                {
                    isEmpty = false;

                    switch (layer)
                    {
                        case "building":
                            spriteSheetIndex = TileMap[x, y].BuildingValue;
                            value = TileMap[x, y].BuildingSpriteValue;
                            break;
                        case "secondary":
                            spriteSheetIndex = TileMap[x, y].SecondaryValue;
                            value = TileMap[x, y].SecondarySpriteValue;
                            break;
                        case "item":
                            spriteSheetIndex = TileMap[x, y].ItemValue;
                            value = TileMap[x, y].ItemSpriteValue;
                            break;
                        case "resourceTop":
                            spriteSheetIndex = 1;

                            if ((TileMap[x, y].Resources[0] != null)) {
                                value = (byte)TileMap[x, y].Resources[0].Type;
                            }
                            else
                            {
                                value = 0;
                            }

                            break;
                        case "resourceMiddle":
                            spriteSheetIndex = 1;

                            if ((TileMap[x, y].Resources[1] != null)) {
                                value = (byte)TileMap[x, y].Resources[1].Type;
                            }
                            else
                            {
                                value = 0;
                            }

                            break;
                        case "resourceBottom":
                            spriteSheetIndex = 1;

                            if ((TileMap[x, y].Resources[2] != null)) {
                                value = (byte)TileMap[x, y].Resources[2].Type;
                            }
                            else
                            {
                                value = 0;
                            }

                            break;
                        default:
                            Debug.LogError("Incorrect layer name");
                            return tris;
                    }


                    if (spriteSheetIndex != PreviousSpriteSheet[x, y] || value != PreviousValues[x, y])
                    {
                        // Let the submesh generator know it should remake the submesh for this sprite
                        SpriteSheetValuesChanged[spriteSheetIndex] = true;
                        SpriteSheetValuesChanged[PreviousSpriteSheet[x, y]] = true;
                    }
                    
                    // Cache this value to check for changes
                    PreviousValues[x, y] = value;
                    PreviousSpriteSheet[x, y] = spriteSheetIndex;

                    //if (!FirstRun && value != 0) Debug.Log(value + ", " + spriteSheetIndex);

                    // values are base-1 as we use 0 for empty, but texures are base-0
                    if (value == 0 || spriteSheetIndex == 0)
                    {
                        isEmpty = true;
                    } else
                    {
                        value--;
                    }

                    if (value >= TextureMapMapsLength || value < 0)
                    {
                        Debug.LogError(value);
                    }
                    if (Vi >= uvs.Length)
                    {
                        Debug.LogError("Vi not in " + Vi);
                    }

                    // Top left vert
                    verts[Vi].x = x * TileSize;
                    verts[Vi].y = y * TileSize;
                    verts[Vi].z = Height;

                    // Top left uv
                    if (!isEmpty) {
                        uvs[Vi].x = TextureMap.Map[value, 0].x;
                        uvs[Vi].y = TextureMap.Map[value, 0].y;
                    }
                    TlV = Vi;
                    Vi++;

                    // Top right vert
                    verts[Vi].x = x * TileSize + TileSize;
                    verts[Vi].y = y * TileSize;
                    verts[Vi].z = Height;
                    // Top right uv
                    if (!isEmpty)
                    {
                        uvs[Vi].x = TextureMap.Map[value, 1].x;
                        uvs[Vi].y = TextureMap.Map[value, 1].y;
                    }
                    TrV = Vi;
                    Vi++;

                    // Bottom right vert
                    verts[Vi].x = x * TileSize + TileSize;
                    verts[Vi].y = y * TileSize + TileSize;
                    verts[Vi].z = Height;
                    // Bottom right uv
                    if (!isEmpty)
                    {
                        uvs[Vi].x = TextureMap.Map[value, 2].x;
                        uvs[Vi].y = TextureMap.Map[value, 2].y;
                    }
                    BrV = Vi;
                    Vi++;

                    // Bottom left vert
                    verts[Vi].x = x * TileSize;
                    verts[Vi].y = y * TileSize + TileSize;
                    verts[Vi].z = Height;

                    // Bottom left uv
                    if (!isEmpty)
                    {
                        uvs[Vi].x = TextureMap.Map[value, 3].x;
                        uvs[Vi].y = TextureMap.Map[value, 3].y;
                    }
                    BlV = Vi;
                    Vi++;

                    if (!isEmpty)
                    {
                        // Give the triangles the index of the vertices to form a triangle
                        // Top triangle
                        tris[spriteSheetIndex, Ti] = BrV; // Bottom left
                        Ti++;
                        tris[spriteSheetIndex, Ti] = TrV; // Top right
                        Ti++;
                        tris[spriteSheetIndex, Ti] = TlV; // Bottom right
                        Ti++;
                        // Bottom triangle
                        tris[spriteSheetIndex, Ti] = TlV; // Top left
                        Ti++;
                        tris[spriteSheetIndex, Ti] = BlV; // Bottom right
                        Ti++;
                        tris[spriteSheetIndex, Ti] = BrV; // Bottom left
                        Ti++;
                    }
                }
            }


            // Add the verts, uvs, and triangles to the mesh
            Mesh.vertices = verts;
            Mesh.uv = uvs;
            Mesh.subMeshCount = MaterialsLength;

            Mesh.RecalculateBounds();

            return tris;
        }
    }
}