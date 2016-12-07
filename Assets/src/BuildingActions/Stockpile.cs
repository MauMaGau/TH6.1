namespace Mars.Building.Action
{
    using Storage;
    using UnityEngine;
    using UnityEngine.UI;
    using World;
    class Stockpile : BuildingAction
    {
        protected Storage Storage;
        protected bool ShouldStockpile;

        public Stockpile(Storage storage, Button button) : base(storage, button)
        {
            DisplayText = "Stockpile";

            Storage = storage;
        }

        public override void OnClick()
        {
            // Open select dialog
            ShouldStockpile = !ShouldStockpile;

            Storage.Stockpile(ShouldStockpile);

            DisplayText = "Stop Stockpiling";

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