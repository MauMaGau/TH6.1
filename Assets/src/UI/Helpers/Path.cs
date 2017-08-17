namespace Mars.UI.Helper
{
    using UnityEngine;
    using System.Collections.Generic;

    public class Path
    {
        protected GameObject Line;

        public Path(Vector2[] path)
        {
            GameObject linePrefab = Resources.Load<GameObject>("Prefabs/UI/Helper/Path");

            Line = GameObject.Instantiate(linePrefab);

            LineRenderer lineRenderer = Line.GetComponent<LineRenderer>();

            // Convert path to Vector3[]
            Vector3[] path3 = new Vector3[path.Length];
            int i = 0;
            foreach (Vector2 tile in path)
            {

                path3[i] = new Vector3(tile.x + 0.5f, tile.y + 0.5f);
                i++;
            }

            lineRenderer.positionCount = path3.Length;
            lineRenderer.SetPositions(path3);
            lineRenderer.sortingLayerName = "UIObjects";
        }

        public void Destroy()
        {
            GameObject.Destroy(Line);
        }
    }
}
