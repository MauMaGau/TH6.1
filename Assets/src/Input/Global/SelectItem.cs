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

        protected BuildingPanel BuildingPanel;
        protected FieldInfoPanel FieldInfoPanel;
        protected CharacterPanel CharacterPanel;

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

        void Awake()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            BuildingPanel = GameObject.Find("BuildingPanel").GetComponent<BuildingPanel>();
            CharacterPanel = GameObject.Find("CharacterPanel").GetComponent<CharacterPanel>();
        }

        // Use this for initialization
        void Start()
        {
            CreateFieldInfoPanel();
        }

        // Update is called once per frame
        void Update()
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

            //UpdateInfoPanel(hit.point, true);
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
                }

                if (hit.collider != null)
                {
                    if (hit.collider.transform.gameObject.layer == TerrainLayer)
                    {
                        Building = World.GetBuilding((int)hit.point.x, (int)hit.point.y);

                        if (Building != null)
                        {
                            BuildingPanel.SetBuilding(Building);

                            BuildingPanel.Show();

                            DialogOpen = true;

                            return;
                        }
                    }

                    if (hit.collider.transform.gameObject.layer == CharacterLayer)
                    {
                        Character = hit.transform.gameObject.GetComponent<Character>();

                        if (Character != null && Character.CharacterActionTypes.Count > 0)
                        {
                            CharacterPanel.SetCharacter(Character);

                            CharacterPanel.Show();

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
                BuildingPanel.Hide();
            }

            if (Character != null)
            {
                CharacterPanel.Hide();
            }

            DialogOpen = false;
        }

        //protected void UpdateInfoPanel(Vector2 pos, bool active)
        //{
        //    Building building = World.GetBuilding((int)pos.x, (int)pos.y);

        //    if (building == null)
        //    {
        //        BuildingInfoPanelGO.SetActive(false);

        //        return;
        //    }

        //    Dictionary<string, string> info = building.GetInfo();

        //    BuildingInfoPanel.SetInfo(info);

        //    BuildingInfoPanelGO.transform.position = new Vector2(pos.x, pos.y - 3);

        //    BuildingInfoPanelGO.SetActive(active);
        //}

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
            if (CharacterPanel == null)
            {
                return;
            }

            CharacterPanel.Update();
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
    }
}