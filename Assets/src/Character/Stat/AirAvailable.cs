namespace Mars.Character.Stat
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class AirAvailable : AStat
    {
        public AirAvailable() : base()
        {
            Label = "O2 supply";
            AlarmValue = 30;
            Value = 100;
            ChangePerTick = 0f;
        }
    }
}