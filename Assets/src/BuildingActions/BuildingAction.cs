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
        protected String Key;
        protected Building Building;
        protected Button Button;

        public BuildingAction(String key, Building building, Button button)
        {
            Key = key;
            Building = building;
            Button = button;
        }

        public BuildingAction(String key, Button button)
        {
            Key = key;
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
