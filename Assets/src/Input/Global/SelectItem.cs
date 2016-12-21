namespace Mars.Input
{
    using Mars.World;
    using Mars.Building;
    using Mars.Character;
    using UnityEngine;
    using System.Collections.Generic;
    using UI.Build;
    using UI.Character;
    public class SelectItem : MonoBehaviour
    {
        public const int TerrainLayer = 8;
        public const int CharacterLayer = 9;

        protected GameObject BuildingInfoPanelGO;
        protected BuildingInfoPanel BuildingInfoPanel;
        protected FieldInfoPanel FieldInfoPanel;
        protected CharacterActionPanel CharacterActionPanel;

        protected World World;
        protected Building Building;
        protected Character Character;
        protected bool DialogOpen;
        protected bool FieldInfoOpen;

        public void SetFieldInfoActive(bool active)
        {
            FieldInfoOpen = active;

            FieldInfoPanel.SetActive(active);
        }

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

            CreateFieldInfoPanel();
            CreateCharacterActionPanel();
        }

        // Update is called once per frame
        void Update()
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

            UpdateInfoPanel(hit.point, true);
            UpdateFieldPanel(hit.point);
            UpdateCharacterActionPanel(hit.point);

            if (Input.GetButtonDown("Mouse1"))
            {
                if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    // Ignore UI hits
                    return;
                }

                if (DialogOpen)
                {
                    CloseDialog();

                    return;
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
                            ShowCharacterActionPanel();

                            DialogOpen = true;

                            return;
                        }
                    }
                    
                }
            }
        }

        protected void CloseDialog()
        {
            if (Building != null)
            {
                Building.CloseDialog();
            }

            if (Character != null)
            {
                CharacterActionPanel.CloseDialog();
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

        protected void UpdateFieldPanel(Vector2 pos)
        {
            if (!FieldInfoOpen)
            {
                return;
            }

            Field field = World.GetField((int)pos.x, (int)pos.y);

            FieldInfoPanel.SetInfo(field);
        }

        protected void UpdateCharacterActionPanel(Vector2 pos)
        {
            if (CharacterActionPanel == null)
            {
                return;
            }

            CharacterActionPanel.Update(pos);
        }

        protected void CreateFieldInfoPanel()
        {
            GameObject fieldInfoPanelPrefab = Resources.Load("Prefabs/UI/Field/FieldInfo") as GameObject;
            GameObject fieldInfoPanelGO = GameObject.Instantiate(fieldInfoPanelPrefab, new Vector3(), Quaternion.identity) as GameObject;
            fieldInfoPanelGO.transform.SetParent(GameObject.Find("Canvas").transform);
            fieldInfoPanelGO.transform.localScale = new Vector3(1, 1, 1);
            fieldInfoPanelGO.transform.localPosition = new Vector2(0, 0);
            fieldInfoPanelGO.SetActive(false);
            FieldInfoPanel = fieldInfoPanelGO.GetComponent<FieldInfoPanel>();
        }

        protected void CreateCharacterActionPanel()
        {
            CharacterActionPanel = new CharacterActionPanel();
        }

        protected void ShowCharacterActionPanel()
        {
            CharacterActionPanel.ShowDialog(Character);
        }
    }
}