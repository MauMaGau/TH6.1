namespace Mars.Building.Sensor
{
    using Action;
    using Interfaces;
    using System;
    using System.Collections.Generic;
    using Test;
    using UnityEngine;
    using World;

    public class GasSensorSwitch : Building, IResourceSettable, INumberSettable
    {
        public static new string DisplayText = "Gas Sensor Switch";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected float OnValue;
        protected float OffValue;
        protected bool CircuitBroken;

        protected Field Field;
        protected ResourceType ResourceType;

        public GasSensorSwitch(int x, int y) : base(x, y)
        {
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
                if (Field.ValuePercent(ResourceType) > OnValue || Field.ValuePercent(ResourceType) < OffValue)
                {
                    // turn on
                    Debug.Log("ON");

                    CompleteCircuit();
                }
                else
                {
                    // turn off
                    Debug.Log("Off");
                    BreakCircuit();
                }
            }
            else
            {
                if (Field.ValuePercent(ResourceType) < OffValue || Field.ValuePercent(ResourceType) < OnValue)
                {
                    // turn on
                    Debug.Log("ON2");

                    CompleteCircuit();
                }
                else
                {
                    // turn off
                    Debug.Log("Off2");

                    BreakCircuit();
                }
            }
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {90}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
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

        protected void CompleteCircuit()
        {
            if (!CircuitBroken)
            {
                return;
            }

            var obj = Activator.CreateInstance(typeof(PowerLine), PosX, PosY);
            Building building = obj as Building;

            building.Chunk = World.GetChunk(PosX / Chunk.Size, PosY / Chunk.Size);

            building.RequireBuilding = false;

            building.Placed();

            building.Built();

            CircuitBroken = false;
        }

        protected void BreakCircuit()
        {
            if (CircuitBroken)
            {
                return;
            }

            World.GetPowerLine(PosX, PosY).Removed();

            CircuitBroken = true;
        }
    }
}
