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
    public class SeekAir : Behaviour
    {

        public SeekAir(Character character) : base(character)
        {
            World World = GameObject.Find("Mars").GetComponent<World>();

            Vector2? nearestAirN = World.NearestAir((int)character.transform.position.x, (int)character.transform.position.y);
            Airtank nearestAirtank = World.NearestItem(typeof(Airtank), (int)character.transform.position.x, (int)character.transform.position.y, 64) as Airtank;

            if (nearestAirN == null && nearestAirtank == null)
            {
                Debug.Log("No air. You dead dude.");

                return;
            }

            Vector2 nearestAir = nearestAirN.GetValueOrDefault();

            float distanceAir = Mathf.Sqrt(Mathf.Pow(nearestAir.x - character.transform.position.x, 2) + Mathf.Pow(nearestAir.y - character.transform.position.y, 2));
            float distanceAirtank = Mathf.Sqrt(Mathf.Pow(nearestAirtank.PosX - character.transform.position.x, 2) + Mathf.Pow(nearestAirtank.PosY - character.transform.position.y, 2));

            if (distanceAir < distanceAirtank)
            {
                character.AddAction(new MoveTo(
                    character,
                    (int)nearestAir.x,
                    (int)nearestAir.y,
                    null
                ));
            } else
            {
                character.AddAction(new PickUpItem(
                    character,
                    nearestAirtank,
                    nearestAirtank.PosX,
                    nearestAirtank.PosY
                ));
            }

            
        }
    }
}