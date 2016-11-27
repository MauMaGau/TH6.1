namespace Mars.Building.Action
{
    using Storage;
    using UnityEngine.UI;

    class SetStorageType : BuildingAction
    {
        protected Storage Storage;

        public SetStorageType(Storage storage, Button button) : base(storage, button)
        {
            DisplayText = "Storage type";

            Storage = storage;

            if (storage.Resource.Amount > 0)
            {
                Button.gameObject.SetActive(false);
            }
        }

        public override void OnClick()
        {
            // Open select dialog
            //Storage.SetResource(World.ResourceType.)

            base.OnClick();
        }

        public override void Update()
        {
            if (Button == null)
            {
                return;
            }

            if (Storage.Resource.Amount > 0)
            {
                Button.gameObject.SetActive(false);
            }

            base.Update();
        }
    }
}
