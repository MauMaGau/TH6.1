namespace Mars.Character.Stat
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class AStat
    {
        public string Label = "unnamed stat";
        public float Value;
        public int AlarmValue;
        public float ChangePerTick = -0.1f;


        public AStat(){}

        public AStat(float value) : base()
        {
            Value = value;
        }

        public void Update()
        {
            Value += ChangePerTick;

            if (Value > 100)
            {
                Value = 100;
            }

            if (Value < 0)
            {
                Value = 0;
            }
        }
    }
}