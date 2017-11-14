namespace Mars.Character.Behaviour
{
    using System;
    using Action;
    using Mars.Character.Stat;
    using UnityEngine;

    public class Eat : Behaviour2
    {
        public override bool AllowMultiple()
        {
            return false;
        }

        public override int Priority()
        {
            return 3;
        }

        public override void Init(Character character)
        {
            if (character.Stats[typeof(Hunger)].Value > 25)
            {
                // Find nearest table
                Debug.Log("Find nearest table");
                //Actions.Add(new MoveTo(Character, 1, 1));
            }

            Actions.Add(new Devour(Character));
        }
    }
}
