namespace Mars.Building.Action
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine.UI;
    class Disable : BuildingAction
    {
        public Disable(String key, Building building, Button button) : base(key, building, button)
        {
            DisplayText = "Disable";

            if (building.UserDisabled)
            {
                Button.gameObject.SetActive(false);
            }
        }

        public override void OnClick()
        {
            Building.Disable();

            base.OnClick();
        }

        public override void Update()
        {
            if (Button == null)
            {
                return;
            }

            if (Building.UserDisabled)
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
