namespace Mars.Character.Behaviour
{
    using Action;
    using Item.Wearable;
    using Mars.World;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;

    public class SeekAirTank : ABehaviour
    {

        public SeekAirTank(Character character) : base(character)
        {
            if (character.CurrentBehaviour != null && character.CurrentBehaviour.GetType() == this.GetType() && !System.Object.ReferenceEquals(character.CurrentBehaviour, this))
            {
                return;
            }
            World World = GameObject.Find("Mars").GetComponent<World>();

            Airtank nearestAirtank = World.NearestItem(typeof(Airtank), (int)character.transform.position.x, (int)character.transform.position.y, 64) as Airtank;

            character.SetCurrentAction(new PickUpItem(
                character,
                nearestAirtank,
                nearestAirtank.PosX,
                nearestAirtank.PosY,
                new Callback(BehaviourEnded),
                new Callback(BehaviourEnded)
            ));

            BehaviourStarted();
        }

        protected override void BehaviourStarted()
        {
            Character.CurrentBehaviour = this;
        }

        protected override void BehaviourEnded()
        {
            if (System.Object.ReferenceEquals(Character.CurrentBehaviour, this))
            {
                Character.CurrentBehaviour = null;
            }
        }
    }
}