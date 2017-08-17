namespace Mars.Character.Component
{
    using Mars.Character.Stat;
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
            float speed = 100 / Character.Stats[typeof(Speed)].Value;

            var offset = new Vector3(x5, y5) - Character.transform.position;
            //Get the difference.
            if (offset.magnitude > speed * Time.deltaTime)
            {
                //actually move the character.
                Character.transform.position = Vector3.MoveTowards(Character.transform.position, new Vector2(x5, y5), speed * Time.deltaTime);
                Character.transform.right = x5 >= Character.transform.position.x ? new Vector2(1, 0) : new Vector2(-1, 0);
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