namespace Mars.Building.Sensor
{
    using Action;
    using Interfaces;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using World;

    public class GasSensorSwitch : Building, IResourceSettable, INumberSettable
    {
        public static new string DisplayText = "Gas Sensor Switch";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected float OnValue;
        protected float OffValue;

        protected Field Field;
        protected ResourceType ResourceType;

        public GasSensorSwitch(int x, int y) : base(x, y)
        {
            Circuitry = new Components.Circuitry(this, 0, 0);

            BuildingActionTypes = new Dictionary<String, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
                {"SetType", typeof(SetStorageType) },
                {"Off_Number", typeof(Number) },
                {"On_Number", typeof(Number) },
            };
        }

        public override void Update()
        {
            if (Field == null)
            {
                Field = World.GetField(PosX, PosY);
            }

            if (Field == null)
            {
                return;
            }

            if (OnValue == OffValue)
            {
                return;
            }

            if (OnValue > OffValue)
            {
                if (Field.ValueAmount(ResourceType) > OnValue || Field.ValueAmount(ResourceType) < OffValue)
                {
                    // turn on
                    Circuitry.Start();
                    Debug.Log("ON");
                }
                else
                {
                    // turn off
                    Circuitry.Removed();
                    Debug.Log("Off");
                }
            }
            else
            {
                if (Field.ValueAmount(ResourceType) < OffValue || Field.ValueAmount(ResourceType) < OnValue)
                {
                    // turn on
                    Circuitry.Start();
                    Debug.Log("ON2");
                }
                else
                {
                    // turn off
                    Circuitry.Removed();
                    Debug.Log("Off2");
                }
            }
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {11}
            };

            SpriteValueMap = new byte[1, 1] {
                {21}
            };
        }

        public void SetResourceType(ResourceType type)
        {
            ResourceType = type;
        }

        public bool WantResourceType(ResourceType type)
        {
            return ResourceType == type;
        }

        public void SetNumber(string key, float number)
        {
            if (key == "Off_Number")
            {
                OffValue = number;
            }
            else
            {
                OnValue = number;
            }
        }

        public float GetNumber(string key)
        {
            if (key == "Off_Number")
            {
                return OffValue;
            }

            return OnValue;
        }
    }
}
