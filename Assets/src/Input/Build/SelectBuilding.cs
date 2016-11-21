namespace Mars.Building
{
    using Mars.World;
    using Mars.Character;
    using UnityEngine;
    using System.Collections;

    public class SelectBuilding : MonoBehaviour
    {
        public const int TerrainLayer = 8;
        public const int CharacterLayer = 9;
        protected World World;
        protected Building Building;
        protected Character Character;
        protected bool DialogOpen;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetButtonDown("Mouse1"))
            {

                if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    // Ignore UI hits
                    return;
                }

                if (DialogOpen)
                {
                    if (!UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                    {
                        CloseDialog();

                        return;
                    }
                }

                RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

                if (hit.collider != null)
                {
                    if (hit.collider.transform.gameObject.layer == TerrainLayer)
                    {
                        Building = World.GetBuilding((int)hit.point.x, (int)hit.point.y);

                        if (Building != null && Building.BuildingActionTypes.Count > 0)
                        {
                            Building.ShowDialog();

                            DialogOpen = true;

                            return;
                        }
                    }

                    if (hit.collider.transform.gameObject.layer == CharacterLayer)
                    {
                        Character = hit.transform.gameObject.GetComponent<Character>();

                        if (Character != null && Character.CharacterActionTypes.Count > 0)
                        {
                            Debug.Log("Hit char and");

                            Character.ShowDialog();

                            DialogOpen = true;

                            return;
                        }
                    }
                    
                }
            }
        }

        void CloseDialog()
        {
            if (Building != null)
            {
                Building.CloseDialog();
            }

            if (Character != null)
            {
                Character.CloseDialog();
            }

            DialogOpen = false;
        }
    }
}