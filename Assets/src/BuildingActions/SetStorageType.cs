//namespace Mars.Building.Action
//{
//    using Storage;
//    using System;
//    using System.Reflection;
//    using UnityEngine;
//    using UnityEngine.UI;
//    using World;
//    class SetStorageType : BuildingAction
//    {
//        protected Storage Storage;
//        protected Dropdown Dropdown;
//        protected GameObject DropdownPrefab;

//        public SetStorageType(Storage storage, Button button) : base(storage, button)
//        {
//            DisplayText = "Storage type";

//            Storage = storage;

//            DropdownPrefab = Resources.Load("Prefabs/UI/Build/StorageResourceDropdown") as GameObject;

//            if (storage.Resource.Amount > 0)
//            {
//                Button.gameObject.SetActive(false);
//            }
//        }

//        public override void OnClick()
//        {
//            // Open select dialog
//            SetDropdown();

//            base.OnClick();
//        }

//        public override void Update()
//        {
//            if (Button == null)
//            {
//                return;
//            }

//            if (Storage.Resource.Amount > 0)
//            {
//                Button.gameObject.SetActive(false);
//            }

//            base.Update();
//        }

//        protected void SelectResourceFromDropdown(Dropdown dropdown)
//        {
//            if (dropdown.value == 0)
//            {
//                Storage.SetResource((ResourceType)0);
//            } else
//            {
//                Storage.SetResource((ResourceType)Enum.Parse(typeof(ResourceType), dropdown.options[dropdown.value].text));
//            }

//            Dropdown.onValueChanged.RemoveAllListeners();

//            GameObject.Destroy(Dropdown.gameObject);

//            Dropdown = null;
//        }

//        protected void SetDropdown()
//        {
//            GameObject dropdownGO = GameObject.Instantiate(DropdownPrefab, GameObject.Find("Canvas").transform, false) as GameObject;
//            //dropdownGO.transform.localPosition = new Vector2(0, 0);
//            dropdownGO.transform.localScale = new Vector3(1, 1, 1);

//            Dropdown = dropdownGO.GetComponent<Dropdown>();

//            Dropdown.ClearOptions();

//            Dropdown.options.Add(new Dropdown.OptionData("Allow any"));

//            int i = 1;
//            foreach (ResourceType resourceType in Enum.GetValues(typeof(ResourceType)))
//            {
//                Dropdown.options.Add(new Dropdown.OptionData(resourceType.ToString()));

//                if (Storage.Resource.Type == (byte)resourceType)
//                {
//                    Dropdown.value = i;
//                }

//                i++;
//            }

//            Dropdown.RefreshShownValue();

//            Dropdown.onValueChanged.AddListener(delegate {
//                SelectResourceFromDropdown(Dropdown);
//            });

            
//        }
//    }
//}
