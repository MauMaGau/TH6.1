namespace Mars.UI.Panels
{
    using Mars.Input.Build;
    using Mars.Building;
    using UnityEngine;
    using System.Collections;
    using UnityEngine.UI;
    using System;
    using System.Reflection;
    public class BuildingButton : AbstractPanel
    {

        public Type BuildingType;
        public bool Disabled;
        protected Button Button;

        protected Placement InputManager;

        protected override void SetupListeners()
        {
            base.SetupListeners();

            InputManager = GameObject.Find("Manager").transform.Find("Input").transform.Find("Build").GetComponent<Placement>();

            Button = GetComponent<Button>();

            gameObject.GetComponent<Button>().onClick.AddListener(BuildClick);
        }

        protected void BuildClick()
        {
            if (!Disabled)
            {
                InputManager.SetBuildingType(BuildingType);

                Button.Select();
            }
        }
    }
}