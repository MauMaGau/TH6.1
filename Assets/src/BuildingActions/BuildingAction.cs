namespace Mars.Building.Action
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;
    public class BuildingAction
    {
        public string DisplayText {
            get
            {
                return displayText;
            }
            set
            {
                displayText = value;
            }
        }
        protected string displayText = "unnamed";
        protected Building Building;
        protected Button Button;

        public BuildingAction(Building building, Button button)
        {
            Building = building;
            Button = button;
        }

        public virtual void OnClick()
        {
            //Building.CloseDialog();
        }

        public virtual bool Selected()
        {
            return false;
        }

        public virtual void Update()
        {

        }

        public virtual void Remove()
        {
            GameObject.Destroy(Button.gameObject);
        }
    }
}
