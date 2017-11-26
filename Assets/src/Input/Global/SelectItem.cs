namespace Mars.Input.Global
{
    using Mars.World;
    using Mars.Building;
    using Mars.Character;
    using UnityEngine;
    using Mars.UI;
    using UI.Build;
    using UI.Character;
    using System.Collections.Generic;

    public class SelectItem : MonoBehaviour
    {
        public const int TerrainLayer = 8;
        public const int CharacterLayer = 9;

        protected BuildingPanel BuildingPanel;
        protected FieldInfoPanel FieldInfoPanel;
        protected CharacterPanel CharacterPanel;

        protected World World;
        protected Selectable Selected;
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
                    List<Selectable> selectables = new List<Selectable>();

                    if (hit.collider.transform.gameObject.layer == CharacterLayer)
                    {
                        selectables.Add(hit.transform.gameObject.GetComponent<Character>());
                        
                        
                    }

                    if (hit.collider.transform.gameObject.layer == TerrainLayer)
                    {
                        selectables.AddRange(World.Instance.Reference.GetSelectables(hit.point));
                    }

                    if (selectables.Count < 1)
                    {
                        return;
                    }

                    // Select next selectable in list
                    int i = 1;
                    foreach (Selectable selectable in selectables)
                    {
                        if (selectable == Selected)
                        {
                            break;
                        }

                        i++;
                    }

                    if (i >= selectables.Count)
                    {
                        i = 0;
                    }

                    if (Selected != selectables[i])
                    {
                        selectables[i].Select();

                        Selected = selectables[i];
                    } else
                    {
                        Selected = null;
                    }
                }
            }
        }

        public void SelectCharacter(Character character)
        {
            CharacterPanel.SetCharacter(character);

            CharacterPanel.Show();

            DialogOpen = true;
        }

        public void SelectBuilding(Building building)
        {
            BuildingPanel.SetBuilding(building);

            BuildingPanel.Show();

            DialogOpen = true;
        }

        protected void CloseDialog()
        {
            BuildingPanel.Hide();

            CharacterPanel.Hide();

            DialogOpen = false;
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