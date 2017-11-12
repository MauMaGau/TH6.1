namespace Mars.UI.Character
{
    using Building.Action;
    using Mars.Character;
    using Mars.Character.Stat;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;
    using Utility;
    public class CharacterPanel : MonoBehaviour
    {
        protected GameObject Panel;
        protected GameObject ActionPanel;
        protected GameObject InfoPanel;

        protected Character Character;

        protected GameObject ActionPrefab;
        protected List<CharacterAction> CharacterActionDialogs = new List<CharacterAction>();

        protected GameObject InfoRowPrefab;
        protected Dictionary<string, string> Info = new Dictionary<string, string>();
        protected Dictionary<Text, Text> InfoRows = new Dictionary<Text, Text>();

        protected GameObject VitalPanel;
        protected GameObject VitalPrefab;
        protected List<Vital> Vitals = new List<Vital>();

        protected GameObject AmountPrefab;
        protected GameObject LabelPrefab;

        public void Start()
        {
            ActionPrefab = Resources.Load("Prefabs/UI/Build/BuildingAction") as GameObject;
            VitalPrefab = Resources.Load("Prefabs/UI/Character/Vitals/Vital") as GameObject;
            Panel = GameObject.Find("CharacterPanel");
            ActionPanel = Panel.transform.Find("CharacterActionPanel").gameObject;
            InfoPanel = Panel.transform.Find("CharacterInfoPanel").gameObject;
            InfoRowPrefab = Resources.Load("Prefabs/UI/Build/BuildingInfoRow") as GameObject;
            VitalPanel = Panel.transform.Find("CharacterVitalPanel").gameObject;

            LabelPrefab = Resources.Load("Prefabs/UI/Elements/DisplayValueLabel") as GameObject;
            AmountPrefab = Resources.Load("Prefabs/UI/Elements/DisplayValue") as GameObject;

            gameObject.SetActive(false);
        }

        public void Update()
        {
            if (Character == null)
            {
                return;
            }

            UpdateActionPanel();

            UpdateInfoPanel();

            UpdateVitals();
        }

        public void SetCharacter(Character character)
        {
            Character = character;

            ClearVitals();

            foreach (KeyValuePair<Type, AStat> kv in Character.Stats)
            {
                AddVital(kv.Value.Label, kv.Value);
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);

            CreateActionItems();

            CreateInfoItems();
        }

        public void Hide()
        {
            //ClearActionItems();

            //ClearInfoItems();

            //ClearVitals();

            gameObject.SetActive(false);
        }

        protected GameObject AddVital(string label, AStat stat)
        {
            GameObject vitalGO = GameObject.Instantiate(VitalPrefab, VitalPanel.transform) as GameObject;

            Vital vital = new Vital(stat, vitalGO);
            Vitals.Add(vital);

            VitalPanel.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(1, 0.3f * Vitals.Count);

            vitalGO.transform.localPosition = new Vector2(0, 0);
            vitalGO.transform.localScale = new Vector3(1, 1, 1);

            vitalGO.transform.Find("Label").GetComponent<Text>().text = label;

            vital.GO = vitalGO;

            return vitalGO;
        }

        protected void UpdateActionPanel()
        {
            if (CharacterActionDialogs == null)
            {
                return;
            }

            foreach (CharacterAction characterAction in CharacterActionDialogs)
            {
                characterAction.Update();
            }
        }

        protected void UpdateInfoPanel()
        {
            Dictionary<string, string> info = Character.GetInfo();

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

            Dictionary<string, string> Info = new Dictionary<string, string>(Character.GetInfo());

            foreach (KeyValuePair<string, string> keyVal in Info)
            {
                CreateInfoRow(keyVal.Key, keyVal.Value);
            }
        }

        protected void CreateActionItems()
        {
            ClearActionItems();

            foreach (Type characterActionType in Character.CharacterActionTypes)
            {
                GameObject action = GameObject.Instantiate(ActionPrefab);

                var obj = Activator.CreateInstance(characterActionType, this, action.GetComponent<Button>(), Character);
                CharacterAction buildingAction = obj as CharacterAction;

                action.transform.SetParent(ActionPanel.transform);
                action.transform.localScale = new Vector3(1, 1, 1);
                action.transform.localPosition = new Vector2(0, 0);
                action.transform.Find("Text").GetComponent<Text>().text = buildingAction.DisplayText;

                action.GetComponent<Button>().onClick.AddListener(buildingAction.OnClick);

                CharacterActionDialogs.Add(buildingAction);
            }
        }

        protected void ClearInfoItems()
        {
            foreach (KeyValuePair<Text, Text> oldInfo in InfoRows)
            {
                Destroy(oldInfo.Key.transform.gameObject);
                Destroy(oldInfo.Value.transform.gameObject);
            }

            InfoRows.Clear();
        }

        protected void ClearActionItems()
        {
            foreach (CharacterAction action in CharacterActionDialogs)
            {
                action.Remove();
            }

            CharacterActionDialogs.Clear();
        }

        protected void ClearVitals()
        {
            foreach (Vital vital in Vitals)
            {
                vital.Remove();
            }

            Vitals.Clear();
        }

        protected void CreateInfoRow(string key, string val)
        {
            GameObject label = Instantiate(LabelPrefab, InfoPanel.transform, false) as GameObject;
            label.transform.localPosition = new Vector3(0, 0, 0);
            label.transform.localScale = new Vector3(1, 1, 1);

            GameObject amount = Instantiate(AmountPrefab, InfoPanel.transform, false) as GameObject;
            amount.transform.localPosition = new Vector3(0, 0, 0);
            amount.transform.localScale = new Vector3(1, 1, 1);

            Text labelText = label.GetComponent<Text>();
            Text amountText = amount.GetComponent<Text>();

            labelText.text = key;
            amountText.text = val;

            InfoRows.Add(labelText, amountText);

            //GameObject GO = GameObject.Instantiate(InfoRowPrefab, new Vector3(), Quaternion.identity) as GameObject;

            //GO.transform.SetParent(InfoPanel.transform);
            //GO.transform.localScale = new Vector3(1, 1, 1);
            //GO.transform.localPosition = new Vector2(0, 0);

            //Text keyText = GO.transform.Find("Key").GetComponent<Text>();
            //Text valText = GO.transform.Find("Val").GetComponent<Text>();

            //keyText.text = key;
            //valText.text = val;

            //InfoRows.Add(keyText, valText);

            //return GO;
        }

        protected void UpdateVitals()
        {
            foreach (Vital vital in Vitals)
            {
                vital.Update();
            }
        }
    }
}
