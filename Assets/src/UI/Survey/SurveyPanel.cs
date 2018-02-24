namespace Mars.UI.Panels
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;
    using Input.Build;
    public class SurveyPanel : AbstractPanel
    {
        protected bool OverlayOn;
        protected int ActiveLayer;
        protected GameObject BtnTop;
        protected GameObject BtnMiddle;
        protected GameObject BtnBottom;
        protected World World;
        protected Survey UI;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            UI = GameObject.Find("Manager").transform.Find("Input").transform.Find("Build").GetComponent<Survey>();

            ActiveLayer = 0;

            AddButton("Survey", new Vector3(0, 60, 0), transform, SurveyClick);

            BtnTop = AddButton("Top soil", new Vector3(50, 90, 0), transform, TopClick);
            BtnMiddle = AddButton("Buried", new Vector3(50, 60, 0), transform, MiddleClick);
            BtnBottom = AddButton("Deep", new Vector3(50, 30, 0), transform, BottomClick);

            HideLayerButtons();
        }

        protected void SurveyClick()
        {
            if (!OverlayOn)
            {
                OverlayOn = true;

                UI.SetActive(true);

                UI.SetLayer(ActiveLayer);

                // Show panel for adding survey field / switching depth of survey display and set
                World.ToggleResourceOverlay(ActiveLayer, true);

                ShowLayerButtons();
            }
            else
            {
                OverlayOn = false;

                UI.SetActive(false);

                World.ToggleResourceOverlay(ActiveLayer, false);

                HideLayerButtons();
            }
        }

        protected void TopClick()
        {
            ActiveLayer = 0;

            UI.SetLayer(ActiveLayer);

            // Build & Show chunks survey texture layer
            World.ToggleResourceOverlay(0, true);
        }

        protected void MiddleClick()
        {
            ActiveLayer = 1;

            UI.SetLayer(ActiveLayer);

            // Build & Show chunks survey texture layer
            World.ToggleResourceOverlay(1, true);
        }

        protected void BottomClick()
        {
            ActiveLayer = 2;

            UI.SetLayer(ActiveLayer);

            // Build & Show chunks survey texture layer
            World.ToggleResourceOverlay(2, true);
        }

        protected void ShowLayerButtons()
        {
            BtnTop.SetActive(true);
            BtnMiddle.SetActive(true);
            BtnBottom.SetActive(true);
        }

        protected void HideLayerButtons()
        {
            BtnTop.SetActive(false);
            BtnMiddle.SetActive(false);
            BtnBottom.SetActive(false);
        }
    }
}