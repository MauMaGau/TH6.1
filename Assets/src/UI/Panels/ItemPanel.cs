namespace Mars.UI.Panels
{
    using Mars.Items;
    using Mars.Building.Action;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;
    using Utility;

    public class ItemPanel : MonoBehaviour
    {
        protected GameObject Panel;
        protected GameObject ActionPanel;
        protected GameObject InfoPanel;

        protected Item Item;

        protected GameObject ButtonPrefab;
        //protected List<BuildingAction> ActionDialogs = new List<BuildingAction>();

        protected GameObject InfoRowPrefab;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();
        protected Dictionary<Text, Text> InfoRows = new Dictionary<Text, Text>();

        public void Start()
        {
            Panel = GameObject.Find("ItemPanel");
            ButtonPrefab = Resources.Load("Prefabs/UI/Elements/PanelButton") as GameObject;
            ActionPanel = Panel.transform.Find("ActionPanel").gameObject;
            InfoPanel = Panel.transform.Find("InfoPanel").gameObject;
            InfoRowPrefab = Resources.Load("Prefabs/UI/Elements/InfoRow") as GameObject;

            gameObject.SetActive(false);
        }

        public void Update()
        {
            if (Item == null)
            {
                return;
            }

            UpdateActionPanel();

            UpdateInfoPanel();
        }

        public void SetItem(Item item)
        {
            Item = item;
        }

        public void Show()
        {
            gameObject.SetActive(true);

            CreateActionItems();

            CreateInfoItems();
        }

        public void Hide()
        {
            ClearActionItems();

            ClearInfoItems();

            gameObject.SetActive(false);
        }

        protected void UpdateActionPanel()
        {
            //if (ActionDialogs == null)
            //{
            //    return;
            //}

            //foreach (BuildingAction buildingAction in ActionDialogs)
            //{
            //    buildingAction.Update();
            //}
        }

        protected void UpdateInfoPanel()
        {
            Dictionary<string, string> info = Item.GetInfo();

            if (info.ContentEquals(Info))
            {
                return;
            }

            // No new info row
            if (info.KeysEqual(Info))
            {
                foreach (KeyValuePair<Text, Text> infoRow in InfoRows)
                {
                    infoRow.Value.text = info[infoRow.Key.text];
                }
            }
            else
            {
                CreateInfoItems();
            }

            Info = new Dictionary<string, string>(info);
        }

        protected void CreateInfoItems()
        {
            ClearInfoItems();

            Dictionary<string, string> Info = new Dictionary<string, string>(Item.GetInfo());

            foreach (KeyValuePair<string, string> keyVal in Info)
            {
                CreateInfoRow(keyVal.Key, keyVal.Value);
            }
        }

        protected void CreateActionItems()
        {
            ClearActionItems();

            //foreach (KeyValuePair<String, Type> KeyType in Item.ActionTypes)
            //{
            //    GameObject action = GameObject.Instantiate(ButtonPrefab);

            //    var obj = Activator.CreateInstance(KeyType.Value, KeyType.Key, Item, action.GetComponent<Button>());
            //    BuildingAction buildingAction = obj as BuildingAction;

            //    action.transform.SetParent(ActionPanel.transform);
            //    action.transform.localScale = new Vector3(1, 1, 1);
            //    action.transform.localPosition = new Vector2(0, 0);
            //    action.transform.Find("Text").GetComponent<Text>().text = buildingAction.DisplayText;

            //    action.GetComponent<Button>().onClick.AddListener(buildingAction.OnClick);

            //    ActionDialogs.Add(buildingAction);
            //}
        }

        protected void ClearInfoItems()
        {
            foreach (KeyValuePair<Text, Text> oldInfo in InfoRows)
            {
                Destroy(oldInfo.Key.transform.parent.gameObject);
            }

            InfoRows.Clear();
        }

        protected void ClearActionItems()
        {
            //foreach (BuildingAction action in ActionDialogs)
            //{
            //    action.Remove();
            //}

            //ActionDialogs.Clear();
        }

        protected GameObject CreateInfoRow(string key, string val)
        {
            GameObject GO = GameObject.Instantiate(InfoRowPrefab, new Vector3(), Quaternion.identity) as GameObject;

            GO.transform.SetParent(InfoPanel.transform);
            GO.transform.localScale = new Vector3(1, 1, 1);
            GO.transform.localPosition = new Vector2(0, 0);

            Text keyText = GO.transform.Find("Key").GetComponent<Text>();
            Text valText = GO.transform.Find("Val").GetComponent<Text>();

            keyText.text = key;
            valText.text = val;

            InfoRows.Add(keyText, valText);

            return GO;
        }


    }
}