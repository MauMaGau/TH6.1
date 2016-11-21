namespace Mars.Character
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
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
        protected Character Character;
        protected Button Button;

        public CharacterAction(Character character, Button button)
        {
            Character = character;
            Button = button;
        }

        public virtual void OnClick()
        {
            Character.CloseDialog();
        }

        public virtual bool Selected()
        {
            return false;
        }

        public virtual void Update()
        {

        }
    }
}
