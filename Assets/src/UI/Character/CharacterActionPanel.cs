namespace Mars.UI.Character
{
    using Mars.Character;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;
    public class CharacterActionPanel
    {
        protected Character Character;
        protected List<CharacterAction> CharacterActionDialogs;

        public CharacterActionPanel()
        {
        }

        public void ShowDialog(Character character)
        {
            Character = character;

            CharacterActionDialogs = new List<CharacterAction>();

            GameObject dialogPrefab = Resources.Load("Prefabs/UI/Build/BuildingDialog") as GameObject;
            GameObject actionPrefab = Resources.Load("Prefabs/UI/Build/BuildingAction") as GameObject;

            GameObject dialog = GameObject.Instantiate(dialogPrefab, GameObject.Find("Canvas").transform) as GameObject;
            dialog.transform.localScale = new Vector3(1, 1, 1);
            dialog.transform.localPosition = new Vector3(0, 0, 0);

            dialog.name = "CharacterDialog";

            foreach (Type buildingActionType in Character.CharacterActionTypes)
            {
                GameObject action = GameObject.Instantiate(actionPrefab);

                var obj = Activator.CreateInstance(buildingActionType, this, action.GetComponent<Button>(), Character);
                CharacterAction buildingAction = obj as CharacterAction;

                action.transform.SetParent(dialog.transform);
                action.transform.localScale = new Vector3(1, 1, 1);
                action.transform.localPosition = new Vector2(0, 0);
                action.transform.Find("Text").GetComponent<Text>().text = buildingAction.DisplayText;

                action.GetComponent<Button>().onClick.AddListener(buildingAction.OnClick);

                CharacterActionDialogs.Add(buildingAction);
            }
        }

        public void CloseDialog()
        {
            if (CharacterActionDialogs == null)
            {
                return;
            }

            CharacterActionDialogs.Clear();

            GameObject.Destroy(GameObject.Find("CharacterDialog"));
        }

        public void Update(Vector2 pos)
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
    }
}
