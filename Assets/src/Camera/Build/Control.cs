namespace Mars.Camera.Build
{
    using UnityEngine;
    using Mars.World;
    using System.Collections;

    public class Control : MonoBehaviour
    {

        public bool Enabled;
        public int Sensitivity = 20;
        public int TerrainLayerMask = 1 << 8;

        protected float MouseX;
        protected float MouseY;
        protected World World;
        protected Vector2 CamSize;

        protected void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            float camHeight = Camera.main.orthographicSize;
            CamSize = new Vector2(
                camHeight * Camera.main.aspect,
                camHeight
            );
        }

        public void Right(float amount = 1f)
        {
            transform.Translate(Vector3.right * Time.deltaTime * Sensitivity * amount, Space.World);

            MakeCameraCenterChunkActive();
        }

        public void Left(float amount = 1f)
        {
            transform.Translate(Vector3.left * Time.deltaTime * Sensitivity * amount, Space.World);

            MakeCameraCenterChunkActive();
        }

        public void Forward(float amount = 1f)
        {
            transform.Translate(Vector3.up * Time.deltaTime * Sensitivity * amount, Space.World);

            MakeCameraCenterChunkActive();
        }

        public void Backward(float amount = 1f)
        {
            transform.Translate(Vector3.down * Time.deltaTime * Sensitivity * amount, Space.World);

            MakeCameraCenterChunkActive();
        }

        public void ZoomIn()
        {
            if (Camera.main.orthographicSize > 4)
            {
                Camera.main.orthographicSize -= 1;
            }
        }

        public void ZoomOut()
        {
            if (Camera.main.orthographicSize < 30)
            {
                Camera.main.orthographicSize += 1;
            }
        }

        public void MakeCameraCenterChunkActive()
        {
            Transform cam = Camera.main.transform;

            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity, TerrainLayerMask);

            if (hit)
            {
                if (hit.transform.gameObject == World.ActiveChunks[1, 1])
                {
                    return;
                }

                World.MakeCenterChunk(hit.transform.gameObject);
            }
        }
    }
}