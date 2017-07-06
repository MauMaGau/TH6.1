namespace Mars.Character.DialogActions
{
    using Action;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UI.Character;
    using UnityEngine;
    using UnityEngine.UI;

    class Move : CharacterAction
    {
        protected const int TerrainLayer = 8;
        protected bool WaitingForPosition;

        public Move(CharacterPanel actionsPanel, Button button, Character character) : base(actionsPanel, button, character)
        {
            DisplayText = "Move";
        }

        public override void Update()
        {
            if (WaitingForPosition)
            {
                RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

                if (Input.GetButtonDown("Mouse1"))
                {
                    if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                    {
                        return;
                    }

                    if (hit.collider.transform.gameObject.layer == TerrainLayer)
                    {
                        OnWorldClick();

                        WaitingForPosition = false;
                    }
                }
            }
        }

        public override void OnClick()
        {
            WaitingForPosition = true;

            base.OnClick();
        }

        protected void OnWorldClick()
        {
            Character.AddAction(new MoveTo(
                Character,
                (int)Camera.main.ScreenToWorldPoint(Input.mousePosition).x,
                (int)Camera.main.ScreenToWorldPoint(Input.mousePosition).y,
                null,
                null
            ));
        }
    }
}