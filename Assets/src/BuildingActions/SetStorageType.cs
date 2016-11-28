namespace Mars.Building.Action
{
    using Storage;
    using System;
    using System.Reflection;
    using UnityEngine;
    using UnityEngine.UI;
    using World;
    class SetStorageType : BuildingAction
    {
        protected Storage Storage;
        protected Dropdown Dropdown;

        public SetStorageType(Storage storage, Button button) : base(storage, button)
        {
            DisplayText = "Storage type";

            Storage = storage;
            
            SetDropdown();

            if (storage.Resource.Amount > 0)
            {
                Button.gameObject.SetActive(false);
            }
        }

        public override void OnClick()
        {
            // Open select dialog
            //Storage.SetResource(World.ResourceType.)
            Dropdown.gameObject.SetActive(true);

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

        protected void SelectResourceFromDropdown(Dropdown dropdown)
        {
            if (dropdown.value == 0)
            {
                Storage.SetResource((ResourceType)0);
            } else
            {
                Storage.SetResource((ResourceType)Enum.Parse(typeof(ResourceType), dropdown.options[dropdown.value].text));
            }

            Dropdown.onValueChanged.RemoveAllListeners();

            Dropdown.gameObject.SetActive(false);
        }

        protected void SetDropdown()
        {
            Dropdown = GameObject.Find("Canvas").transform.Find("StorageResourceDropdown").GetComponent<Dropdown>();
            Dropdown.onValueChanged.AddListener(delegate {
                SelectResourceFromDropdown(Dropdown);
            });
            Dropdown.ClearOptions();

            Dropdown.options.Add(new Dropdown.OptionData("Allow any"));

            int i = 0;
            foreach (ResourceType resourceType in Enum.GetValues(typeof(ResourceType)))
            {
                Dropdown.options.Add(new Dropdown.OptionData(resourceType.ToString()));

                if (Storage.Resource.Type == (byte)resourceType)
                {
                    Dropdown.value = i;
                }

                i++;
            }

            Dropdown.RefreshShownValue();
        }
    }
}
