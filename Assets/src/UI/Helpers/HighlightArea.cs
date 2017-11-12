namespace Mars.UI.Helper
{
    using UnityEngine;
    using System.Collections.Generic;

    public class HighlightArea
    {
        public Vector2 Members;
        public Vector2 Boundary;

        protected List<GameObject> Tiles = new List<GameObject>();

        public HighlightArea(List<Vector2> members, List<Vector2> boundary)
        {
            GameObject prefab = Resources.Load("Prefabs/UI/Global/50aTile") as GameObject;

            foreach (Vector2 tile in members)
            {
                GameObject GO = GameObject.Instantiate(prefab, new Vector3(), Quaternion.identity) as GameObject;

                GO.transform.localScale = new Vector3(1, 1, 1);
                GO.transform.localPosition = new Vector2(tile.x + 0.5f, tile.y + 0.5f);

                Tiles.Add(GO);
            }

            prefab = Resources.Load("Prefabs/UI/Global/50aTileBlue") as GameObject;

            foreach (Vector2 tile in boundary)
            {
                GameObject GO = GameObject.Instantiate(prefab, new Vector3(), Quaternion.identity) as GameObject;

                GO.transform.localScale = new Vector3(1, 1, 1);
                GO.transform.localPosition = new Vector2(tile.x + 0.5f, tile.y + 0.5f);

                Tiles.Add(GO);
            }
        }

        public void Destroy()
        {
            foreach (GameObject go in Tiles)
            {
                UnityEngine.Object.Destroy(go);
            }
        }
    }
}
