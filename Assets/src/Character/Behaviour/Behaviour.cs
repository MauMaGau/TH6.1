namespace Mars.Character.Behaviour
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public abstract class ABehaviour
    {
        protected Character Character;

        public ABehaviour(Character character) {
            Character = character;
            // assign this behaviour to character.currentbehaviour in all children
        }

        protected virtual void BehaviourStarted()
        {

        }

        protected virtual void BehaviourEnded()
        {

        }
    }
}