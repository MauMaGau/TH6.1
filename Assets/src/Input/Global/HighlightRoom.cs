namespace Mars.Input.Global
{
    using UnityEngine;
    using Mars.World;

    public class HighlightRoom : MonoBehaviour
    {
        protected bool Enabled = false;

        protected Room Room;
        protected Mars.UI.Helper.HighlightArea Area;

        public void On()
        {
            Enabled = true;
        }

        public void Off()
        {
            Enabled = false;
        }

        void Start()
        {
            World.Instance.Reference.HighlightRoom = this;
        }

        void Update()
        {
            if (!Enabled)
            {
                return;
            }

            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

            if (hit.collider != null)
            {
                if (hit.collider.transform.gameObject.layer == World.TerrainLayer)
                {
                    Room room = World.Instance.GetRoom((int)hit.point.x, (int)hit.point.y);
                    
                    if (room != null && (Area == null || (Area != null && room != Room)))
                    {
                        if (Area != null)
                        {
                            Area.Destroy();
                        }

                        Area = new Mars.UI.Helper.HighlightArea(room.Members, room.Boundary);
                    }
                    else if (Area != null && room != Room)
                    {
                        Area.Destroy();
                    }

                    Room = room;
                }
            }
        }

        public void Enable()
        {
            Enabled = true;
        }

        public void Disable()
        {
            Enabled = false;
        }
    }
}
