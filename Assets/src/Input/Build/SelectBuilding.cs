namespace Mars.Building
{
    using Mars.World;
    using Mars.Character;
    using UnityEngine;
    using System.Collections.Generic;
    using UI.Build;

    public class SelectBuilding : MonoBehaviour
    {
        public const int TerrainLayer = 8;
        public const int CharacterLayer = 9;

        protected GameObject BuildingInfoPanelGO;
        protected BuildingInfoPanel BuildingInfoPanel;

        protected World World;
        protected Building Building;
        protected Character Character;
        protected bool DialogOpen;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            GameObject buildingInfoPanelPrefab = Resources.Load("Prefabs/UI/Build/BuildingInfo") as GameObject;
            BuildingInfoPanelGO = GameObject.Instantiate(buildingInfoPanelPrefab, new Vector3(), Quaternion.identity) as GameObject;
            BuildingInfoPanelGO.transform.SetParent(GameObject.Find("Canvas").transform);
            BuildingInfoPanelGO.transform.localScale = new Vector3(1, 1, 1);
            BuildingInfoPanelGO.transform.localPosition = new Vector2(0, 0);
            BuildingInfoPanelGO.SetActive(false);
            BuildingInfoPanel = BuildingInfoPanelGO.GetComponent<BuildingInfoPanel>();
        }

        // Update is called once per frame
        void Update()
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

            UpdateInfoPanel(hit.point, true);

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

        protected void UpdateInfoPanel(Vector2 pos, bool active)
        {
            Building building = World.GetBuilding((int)pos.x, (int)pos.y);

            if (building == null)
            {
                BuildingInfoPanelGO.SetActive(false);

                return;
            }

            Dictionary<string, string> info = building.GetInfo();

            BuildingInfoPanel.SetInfo(info);

            BuildingInfoPanelGO.transform.position = new Vector2(pos.x, pos.y - 3);

            BuildingInfoPanelGO.SetActive(active);
        }
    }
}