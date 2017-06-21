namespace Mars.Character.Stat
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class Hunger : AStat
    {
        public Hunger() : base()
        {
            Label = "Hunger";
            AlarmValue = 20;
            Value = 100;
            ChangePerTick = -0.001f;
        }

    }
}