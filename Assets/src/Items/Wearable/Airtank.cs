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

            Respiration respiration = Character.Stats[typeof(Respiration)] as Respiration;
            AirAvailable airAvailable = Character.Stats[typeof(AirAvailable)] as AirAvailable;

            if (respiration.Value < 99)
            {
                CurrentAir += respiration.ChangePerTick;
                respiration.Value = 100;
            }

            airAvailable.Value += CurrentAir;

            base.Update();
        }

        public override void Don(Character character)
        {
            base.Don(character);
        }
    }
}