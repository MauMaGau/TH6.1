namespace Mars.Building.Components
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using World.Power;
    public class Sensor
    {
        protected Building Building;

        public event Consume On;
        public event MemberLeft Off;

        public Sensor(Building building)
        {
            Building = building;
        }

        public void Start()
        {
            
        }

        public void Update()
        {
            if (!Building.UserDisabled && !Building.Enabled)
            {
                return;
            }

            if (Building.Enabled)
            {
            }
        }
    }
}