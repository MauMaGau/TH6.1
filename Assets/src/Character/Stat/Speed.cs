namespace Mars.Character.Stat
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class Speed : AStat
    {
        public Speed()
        {
            Label = "Speed";
            AlarmValue = 20;
            Value = 50;
            ChangePerTick = 0f;
        }
    }
}