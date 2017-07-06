namespace Mars.World
{
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;

    public class TileMesh : MonoBehaviour
    {
        protected int Width;
        protected int Depth;
        public float TileSize = 1f;

        public static Texture Texture;
        public static float Height = 0f;

        private MeshFilter MeshFilter;
        private MeshRenderer MeshRenderer;
        private BoxCollider2D BoxCollider2D;

        private TextureMap TextureMap;

        private Tile[,] TileMap;
        private string ValueType;

        public void Build(Tile[,] tileMap, TextureMap textureMap, string valueType = "terrain", string sprite = "Sprites/dirt", string shader = "Sprites/Default")
        {
            TextureMap = textureMap;
            TileMap = tileMap;
            ValueType = valueType;

            Width = (int)TileMap.GetLength(0);
            Depth = (int)TileMap.GetLength(1);

            MeshFilter = GetComponent<MeshFilter>() as MeshFilter;
            MeshRenderer = GetComponent<MeshRenderer>() as MeshRenderer;
            BoxCollider2D = GetComponent<BoxCollider2D>() as BoxCollider2D;

            if (MeshFilter == null)
            {
                MeshFilter = gameObject.AddComponent<MeshFilter>() as MeshFilter;
            }
            if (MeshRenderer == null)
            {
                MeshRenderer = gameObject.AddComponent<MeshRenderer>() as MeshRenderer;
            }
            if (BoxCollider2D == null)
            {
                BoxCollider2D = gameObject.AddComponent<BoxCollider2D>() as BoxCollider2D;
            }

            createMesh();

            Texture2D texture = Resources.Load<Texture2D>(sprite);
            MeshRenderer.material.shader = Shader.Find(shader);
            MeshRenderer.material.mainTexture = texture;
        }

        private void createMesh()
        {
            // Get the objects mesh
            Mesh mesh = MeshFilter.mesh as Mesh;
            mesh.Clear(false);

            int totalTiles = Width * Depth;
            // Debug.Log(totalTiles);

            // Setup the arrays
            Vector3[] verts = new Vector3[totalTiles * 4];
            Vector2[] uvs = new Vector2[totalTiles * 4];
            int[] tris = new int[totalTiles * 6];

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
                    byte value = 0;
                    switch (ValueType)
                    {
                        case ("terrain"):
                            value = (byte)Random.Range(0,255);
                            //value = TileMap[x, y].Value;
                            break;
                        case ("building"):
                            value = TileMap[x, y].BuildingSpriteValue;
                            if (value < 1)
                            {
                                continue;
                            }
                            value -= 1; // To compensate for 0 being null and all values being 1 higher than actual pos
                            break;
                    }
                    // Get the block type for this tile from the map
                    int blockType = value;

                    if (blockType >= TextureMap.Map.GetLength(0) || blockType < 0)
                    {
                        Debug.LogError(blockType);
                    }
                    if (Vi >= uvs.Length)
                    {
                        Debug.LogError("Vi not in " + Vi);
                    }

                    // Top left vert
                    verts[Vi] = new Vector3(
                        x * TileSize,
                        y * TileSize,
                        Height
                    );
                    // Top left uv
                    uvs[Vi] = new Vector2(
                        TextureMap.Map[blockType, 0].x,
                        TextureMap.Map[blockType, 0].y
                    );
                    TlV = Vi;
                    Vi++;

                    // Top right vert
                    verts[Vi] = new Vector3(
                        x * TileSize + TileSize,
                        y * TileSize,
                        Height
                    );
                    // Top right uv
                    uvs[Vi] = new Vector2(
                        TextureMap.Map[blockType, 1].x,
                        TextureMap.Map[blockType, 1].y
                    );
                    TrV = Vi;
                    Vi++;

                    // Bottom right vert
                    verts[Vi] = new Vector3(
                        x * TileSize + TileSize,
                        y * TileSize + TileSize,
                        Height
                    );
                    // Bottom right uv
                    uvs[Vi] = new Vector2(
                        TextureMap.Map[blockType, 2].x,
                        TextureMap.Map[blockType, 2].y
                    );
                    BrV = Vi;
                    Vi++;

                    // Bottom left vert
                    verts[Vi] = new Vector3(
                        x * TileSize,
                        y * TileSize + TileSize,
                        Height
                    );
                    // Bottom left uv
                    uvs[Vi] = new Vector2(
                        TextureMap.Map[blockType, 3].x,
                        TextureMap.Map[blockType, 3].y
                    );
                    BlV = Vi;
                    Vi++;

                    // Don't generate a triangle if it would be out of bounds.
                    // if (x < 0 || z < 0 || x > width)
                    // {
                    //     continue;
                    // }


                    // Give the triangles the index of the vertices to form a triangle
                    // Top triangle
                    tris[Ti] = BrV; // Bottom left
                    Ti++;
                    tris[Ti] = TrV; // Top right
                    Ti++;
                    tris[Ti] = TlV; // Bottom right
                    Ti++;
                    // Bottom triangle
                    tris[Ti] = TlV; // Top left
                    Ti++;
                    tris[Ti] = BlV; // Bottom right
                    Ti++;
                    tris[Ti] = BrV; // Bottom left
                    Ti++;
                }
            }


            // Add the verts, uvs, and triangles to the mesh
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.uv = uvs;

            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            // Apply the mesh to the mesh collider as well

            BoxCollider2D.offset = new Vector2(Chunk.Size / 2, Chunk.Size / 2);
            BoxCollider2D.size = new Vector2(Chunk.Size, Chunk.Size);
        }
    }
}