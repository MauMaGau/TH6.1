namespace Mars.Building.Action
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine.UI;
    class Reset : BuildingAction
    {
        public Reset(String key, Building building, Button button) : base(key, building, button)
        {
            DisplayText = "Reset";
            if (!building.UserDisabled)
            {
                Button.gameObject.SetActive(false);
            }
        }

        public override void OnClick()
        {
            Building.Off();

            Building.On();

            base.OnClick();
        }

        public override void Update()
        {
            if (Button == null)
            {
                return;
            }

            if (Building.UserDisabled || !Building.States.Contains("needs-reset"))
            {
                Button.gameObject.SetActive(false);
            } else
            {
                Button.gameObject.SetActive(true);
            }

            base.Update();
        }
    }
}
