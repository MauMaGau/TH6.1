namespace Mars.Building.Action
{
    using Interfaces;
    using Storage;
    using System;
    using System.Reflection;
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.UI;
    using World;
    class SetStorageType : BuildingAction
    {

        protected IResourceSettable ResourceSetter;
        protected Dropdown Dropdown;
        protected GameObject DropdownPrefab;
        protected UnityAction Callback;

        public SetStorageType(String key, IResourceSettable building, Button button) : base(key, button)
        {
            DisplayText = "Storage type";

            ResourceSetter = building;

            DropdownPrefab = Resources.Load("Prefabs/UI/Build/StorageResourceDropdown") as GameObject;
        }

        public override void OnClick()
        {
            // Open select dialog
            SetDropdown();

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

        protected void SelectResourceFromDropdown(Dropdown dropdown)
        {
            ResourceType type = (ResourceType)Enum.Parse(typeof(ResourceType), dropdown.options[dropdown.value].text);

            ResourceSetter.SetResourceType(type);

            Dropdown.onValueChanged.RemoveAllListeners();

            GameObject.Destroy(Dropdown.gameObject);

            Dropdown = null;
        }

        protected void SetDropdown()
        {
            GameObject dropdownGO = GameObject.Instantiate(DropdownPrefab, GameObject.Find("Canvas").transform, false) as GameObject;
            //dropdownGO.transform.localPosition = new Vector2(0, 0);
            dropdownGO.transform.localScale = new Vector3(1, 1, 1);

            Dropdown = dropdownGO.GetComponent<Dropdown>();

            Dropdown.ClearOptions();

            Dropdown.options.Add(new Dropdown.OptionData("Allow any"));

            int i = 1;
            foreach (ResourceType resourceType in Enum.GetValues(typeof(ResourceType)))
            {
                Dropdown.options.Add(new Dropdown.OptionData(resourceType.ToString()));

                if (ResourceSetter.WantResourceType(resourceType))
                {
                    Dropdown.value = i;
                }

                i++;
            }

            Dropdown.RefreshShownValue();

            Dropdown.onValueChanged.AddListener(delegate {
                SelectResourceFromDropdown(Dropdown);
            });

            
        }
    }
}
