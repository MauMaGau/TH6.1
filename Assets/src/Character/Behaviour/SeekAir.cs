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
    public class SeekAir : Behaviour2
    {
        public override void Init(Character character)
        {
            Priority = 1;

            // Find nearest air (building or item)
            Vector2? nearestAirN = World.Instance.NearestAir((int)character.transform.position.x, (int)character.transform.position.y);
            Airtank nearestAirtank = World.Instance.NearestItem(typeof(Airtank), (int)character.transform.position.x, (int)character.transform.position.y, 64) as Airtank;

            // No air available. Oh dear.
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

            // Move to air or pickup airtank
            if (distanceAir < distanceAirtank)
            {
                Actions.Add(new MoveTo(character, (int)nearestAir.x, (int)nearestAir.y, World.Instance.HasAir));
            } else
            {
                Actions.Add(new MoveTo(Character, nearestAirtank.PosX, nearestAirtank.PosY));
                Actions.Add(new PickUpItem(character, nearestAirtank));
            }
        }

        public override void Cancel()
        {

        }
    }
}