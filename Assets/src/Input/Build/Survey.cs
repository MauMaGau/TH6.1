namespace Mars.Input.Build
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;
    using World;
    public class Survey : MonoBehaviour
    {
        protected GameObject Placeholder;
        protected GameObject InfoPanel;
        protected Text InfoPanelTextType;
        protected Text InfoPanelTextAmount;
        protected Text InfoPanelTextLayer;
        protected World World;
        protected bool Active;
        protected const int TerrainLayer = 8;
        protected bool Selecting;
        protected Vector2 From;
        protected Vector2 To;
        protected int Layer;

        public void SetActive(bool active)
        {
            Active = active;

            Placeholder.SetActive(active);

            InfoPanel.SetActive(active);
        }

        public void SetLayer(int layer)
        {
            Layer = layer;
        }

        void Start()
        {
            GameObject placeholderPrefab = Resources.Load("Prefabs/UI/SolidPlaceholder") as GameObject;
            Placeholder = CreatePlaceholder(0, 0, placeholderPrefab);

            GameObject infoPanelPrefab = Resources.Load("Prefabs/UI/Survey/ResourceInfo") as GameObject;
            InfoPanel = CreateInfoPanel(infoPanelPrefab);
            InfoPanelTextType = InfoPanel.transform.Find("Type").GetComponent<Text>();
            InfoPanelTextAmount = InfoPanel.transform.Find("Value").GetComponent<Text>();
            InfoPanelTextLayer = InfoPanel.transform.Find("Layer").GetComponent<Text>();

            World = GameObject.Find("Mars").GetComponent<World>();
        }

        void Update()
        {
            if (Active)
            {
                if (Input.GetButtonDown("Cancel"))
                {
                    Selecting = false;

                    Placeholder.transform.localScale = new Vector2(1, 1);

                    return;
                }

                RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (hit && hit.transform.gameObject.layer == TerrainLayer && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    UpdateInfoPanel(hit.point, true);

                    if (!Selecting)
                    {
                        if (Input.GetButtonDown("Mouse2"))
                        {
                            Selecting = false;

                            Placeholder.transform.localScale = new Vector2(1, 1);

                            return;
                        }

                            From = new Vector2((int)hit.point.x + 0.5f, (int)hit.point.y + 0.5f);

                        if (Input.GetButtonDown("Mouse1"))
                        {
                            Selecting = true;

                            return;
                        }

                        Placeholder.transform.position = new Vector2(From.x, From.y);
                    }

                    if (Selecting)
                    {
                        To = new Vector2((int)hit.point.x + 0.5f, (int)hit.point.y + 0.5f);

                        if (Input.GetButtonUp("Mouse1"))
                        {
                            Selecting = false;

                            SetSurveyArea(From, To);

                            Placeholder.transform.localScale = new Vector2(1, 1);

                            return;
                        }

                        // Cancel
                        if (Input.GetButtonDown("Mouse2"))
                        {
                            Selecting = false;

                            Placeholder.transform.localScale = new Vector2(1, 1);

                            return;
                        }

                        Vector2 scale = Placeholder.transform.localScale;

                        float scaleX = To.x - From.x;
                        float scaleY = To.y - From.y;

                        scaleX += scaleX > 0 ? 1 : -1;
                        scaleY += scaleY > 0 ? 1 : -1;

                        // clamp
                        scaleX = scaleX == 0 ? 1 : scaleX;
                        scaleY = scaleY == 0 ? 1 : scaleY;

                        Placeholder.transform.localScale = new Vector2(scaleX, scaleY);

                        Placeholder.transform.position = new Vector2(
                            From.x + (scale.x / 2) + (-0.5f * (scaleX > 0 ? 1 : -1)),
                            From.y + (scale.y / 2) + (-0.5f * (scaleY > 0 ? 1 : -1))
                        );
                    }
                }
            }
        }

        protected GameObject CreatePlaceholder(float x, float y, GameObject prefab)
        {
            GameObject placeholder = GameObject.Instantiate(prefab, new Vector3(x + 0.5f, y + 0.5f, -0.01f), Quaternion.identity) as GameObject;

            placeholder.SetActive(false);

            return placeholder;
        }

        protected GameObject CreateInfoPanel(GameObject prefab)
        {
            GameObject panel = GameObject.Instantiate(prefab, new Vector3(0, 0, -0.01f), Quaternion.identity) as GameObject;

            panel.transform.SetParent(GameObject.Find("Canvas").transform);
            panel.transform.localScale = new Vector3(1, 1, 1);
            panel.transform.localPosition = new Vector2(0, 0);

            panel.SetActive(false);

            return panel;
        }

        protected void UpdateInfoPanel(Vector2 pos, bool active)
        {
            Resource resource = World.GetTileResource((int)pos.x, (int)pos.y, Layer);

            if (resource == null)
            {
                InfoPanelTextType.text = "Unsurveyed";

                InfoPanelTextAmount.text = "?";
            } else
            {
                InfoPanelTextType.text = (resource.Type).ToString();

                InfoPanelTextAmount.text = resource.Amount.ToString();
            }

            InfoPanelTextLayer.text = LayerIntToString(Layer) + " Layer";

            InfoPanel.transform.position = new Vector2(pos.x, pos.y - 3);

            InfoPanel.SetActive(active);
        }

        protected void SetSurveyArea(Vector2 from, Vector2 to)
        {
            int width = (int)Mathf.Abs(To.x - From.x) + 1;
            int height = (int)Mathf.Abs(To.y - From.y) + 1;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int posX = (int)from.x + (to.x > from.x ? x : -x);
                    int posY = (int)from.y + (to.y > from.y ? y : -y);

                    World.JobQueue.AddJob(new Mars.Character.JobOrder.SurveyTile(posX, posY, Layer));

                    World.SetTileItemValue(posX, posY, 3);
                    World.SetTileItemSpriteValue(posX, posY, 1);
                }
            }
        }

        protected string LayerIntToString(int layer)
        {
            switch (layer)
            {
                case (0): return "Top";
                case (1): return "Middle";
                case (2): return "Bottom";
            }

            return "";
        }
    }
}