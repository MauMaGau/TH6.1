namespace Mars.Item.Wearable
{
    using Mars.Character;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UI.Character;
    public class Airtank : AWearable
    {
        protected int MaxAir = 100;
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
            if (CurrentAir < 1)
            {
                Character.NoAir();
            } else
            {
                CurrentAir -= Character.BreathingRate;
            }

            Vital.Update(CurrentAir);

            base.Update();
        }

        public override void Don(Character character)
        {
            character.GiveAir();

            Vital = new Vital(character.VitalPanel, "O2");

            base.Don(character);
        }
    }
}