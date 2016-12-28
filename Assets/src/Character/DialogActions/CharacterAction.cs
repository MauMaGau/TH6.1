namespace Mars.Character
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UI.Character;
    using UnityEngine;
    using UnityEngine.UI;
    public class CharacterAction
    {
        public string DisplayText
        {
            get
            {
                return displayText;
            }
            set
            {
                displayText = value;
            }
        }
        protected string displayText = "unnamed";
        protected CharacterPanel ActionsPanel;
        protected Button Button;
        protected Character Character;

        public CharacterAction(CharacterPanel actionsPanel, Button button, Character character)
        {
            Character = character;
            ActionsPanel = actionsPanel;
            Button = button;
        }

        public virtual void OnClick()
        {
            //ActionsPanel.CloseDialog();
        }

        public virtual bool Selected()
        {
            return false;
        }

        public virtual void Update()
        {

        }

        public virtual void Remove()
        {
            GameObject.Destroy(Button.gameObject);
        }
    }
}
