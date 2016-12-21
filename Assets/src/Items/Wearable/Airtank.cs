namespace Mars.Item.Wearable
{
    using Mars.Character;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UI.Character;
    using UnityEngine;
    public class Airtank : AWearable
    {
        protected int MaxAir = 10;
        protected float CurrentAir = 100;
        protected Vital Vital;

        public Airtank() : base()
        {
            Value = 2;
            SpriteValue = 1;
            SpriteSheet = "Sprites/Items/Airtank";
        }

        public override void Update()
        {
            if (!Character.CanBreathe && Time.time > Character.LastBreath + Character.BreathingRate)
            {
                if (CurrentAir < 1)
                {
                    Character.CanBreathe = false;
                }
                else
                {
                    Character.LastBreath = Time.time;

                    Character.CanBreathe = true;

                    CurrentAir -= 1;
                }
            }

            Vital.Update(CurrentAir);

            base.Update();
        }

        public override void Don(Character character)
        {
            Vital = new Vital(character.VitalPanel, "O2");

            character.CanBreathe = true;

            base.Don(character);
        }
    }
}