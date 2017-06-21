namespace Mars.Item.Wearable
{
    using Mars.Character;
    using Mars.Character.Stat;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UI.Character;
    using UnityEngine;
    public class Airtank : AWearable
    {
        protected int MaxAir = 200;
        protected float CurrentAir = 100;

        public Airtank() : base()
        {
            Value = 2;
            SpriteValue = 1;
            SpriteSheet = "Sprites/Items/Airtank";
        }

        public override void Update()
        {
            if (CurrentAir < 1)
            {
                return;
            }

            Respiration Respiration = Character.Stats[typeof(Respiration)] as Respiration;

            if (Respiration.Value < 99)
            {
                CurrentAir -= Respiration.ChangePerTick;
                Respiration.Value = 100;
            }

            base.Update();
        }

        public override void Don(Character character)
        {
            base.Don(character);
        }
    }
}