namespace Mars.Character.Component
{

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    public class CharacterController
    {
        protected Character Character;

        public CharacterController(Character character)
        {
            Character = character;
        }

        public bool MoveTo(int x, int y)
        {
            float x5 = x + 0.5f;
            float y5 = y + 0.5f;

            var offset = new Vector3(x5, y5) - Character.transform.position;
            //Get the difference.
            if (offset.magnitude > Character.MoveSpeed * Time.deltaTime)
            {
                //actually move the character.
                Character.transform.position = Vector3.MoveTowards(Character.transform.position, new Vector2(x5, y5), Character.MoveSpeed * Time.deltaTime);
            }
            else
            {
                // Cheat and place the character directly at position
                Character.transform.position = new Vector2(x5, y5);

                return true;
            }

            return false;
        }
    }
}