namespace Mars.Character.DialogActions
{
    using Action;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;

    class SeekAir : CharacterAction
    {
        public SeekAir(Character character, Button button) : base(character, button)
        {
            DisplayText = "Move";
        }

        public override void OnClick()
        {

            Character.AddAction(new MoveTo(
                Character, 
                (int)Camera.main.ScreenToWorldPoint(Input.mousePosition).x, 
                (int)Camera.main.ScreenToWorldPoint(Input.mousePosition).y,
                null
            ));

            base.OnClick();
        }
    }
}