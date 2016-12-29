namespace Mars.Building.Action
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;
    class Enable : BuildingAction
    {
        public Enable(String key, Building building, Button button) : base(key, building, button)
        {
            DisplayText = "Enable";

            if (!building.UserDisabled)
            {
                Button.gameObject.SetActive(false);
            }
        }

        public override void OnClick()
        {
            Building.Enable();

            base.OnClick();
        }

        public override void Update()
        {
            if (Button == null)
            {
                return;
            }

            if (!Building.UserDisabled)
            {
                Button.gameObject.SetActive(false);
            }
            else
            {
                Button.gameObject.SetActive(true);
            }

            base.Update();
        }
    }
}
