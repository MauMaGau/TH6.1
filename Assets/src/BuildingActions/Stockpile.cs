namespace Mars.Building.Action
{
    using Storage;
    using System;
    using UnityEngine;
    using UnityEngine.UI;
    using World;
    class Stockpile : BuildingAction
    {
        protected Storage Storage;

        public Stockpile(String key, Storage storage, Button button) : base(key, storage, button)
        {
            if (storage.IsStockpiling())
            {
                DisplayText = "Stop Stockpiling";
            }
            else
            {
                DisplayText = "Stockpile";
            }

            Storage = storage;
        }

        public override void OnClick()
        {
            // Open select dialog
            Storage.ToggleStockpile();

            base.OnClick();
        }

        public override void Update()
        {
            if (Button == null)
            {
                return;
            }

            base.Update();
        }
    }
}