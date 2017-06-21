namespace Mars.Character.Stat
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class Respiration : AStat
    {
        public Respiration() : base()
        {
            Label = "Respiration";
            AlarmValue = 98;
            Value = 100;
            ChangePerTick = -0.01f;
        }
    }
}