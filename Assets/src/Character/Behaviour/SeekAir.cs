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
    public class SeekAir : ABehaviour
    {

        public SeekAir(Character character) : base(character)
        {
            if (character.CurrentBehaviour != null && character.CurrentBehaviour.GetType() == this.GetType() && !System.Object.ReferenceEquals(character.CurrentBehaviour, this))
            {
                return;
            }
            World World = GameObject.Find("Mars").GetComponent<World>();

            Vector2? nearestAirN = World.NearestAir((int)character.transform.position.x, (int)character.transform.position.y);
            Airtank nearestAirtank = World.NearestItem(typeof(Airtank), (int)character.transform.position.x, (int)character.transform.position.y, 64) as Airtank;

            if (nearestAirN == null && nearestAirtank == null)
            {
                Debug.Log("No air. You dead dude.");

                return;
            }

            Vector2 nearestAir = nearestAirN.GetValueOrDefault();

            float distanceAir = 10000;
            float distanceAirtank = 10000;

            if (nearestAir != null)
            {
                distanceAir = Mathf.Sqrt(Mathf.Pow(nearestAir.x - character.transform.position.x, 2) + Mathf.Pow(nearestAir.y - character.transform.position.y, 2));

            }

            if (nearestAirtank != null)
            {
                distanceAirtank = Mathf.Sqrt(Mathf.Pow(nearestAirtank.PosX - character.transform.position.x, 2) + Mathf.Pow(nearestAirtank.PosY - character.transform.position.y, 2));
            }

            character.CancelAllActions();

            if (distanceAir < distanceAirtank)
            {
                character.AddAction(new MoveTo(
                    character,
                    (int)nearestAir.x,
                    (int)nearestAir.y,
                    new Callback(BehaviourEnded),
                    new Callback(BehaviourEnded),
                    World.HasAir
                ));
            } else
            {
                character.AddAction(new PickUpItem(
                    character,
                    nearestAirtank,
                    nearestAirtank.PosX,
                    nearestAirtank.PosY,
                    new Callback(BehaviourEnded),
                    new Callback(BehaviourEnded)
                ));
            }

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