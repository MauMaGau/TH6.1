namespace Mars.Building.Sensor
{
    using Action;
    using Interfaces;
    using System;
    using System.Collections.Generic;
    using Power;
    using UnityEngine;
    using World;
    using Subscriber;

    public class GasSensorSwitch : Building, IResourceSettable, INumberSettable, IFieldObserver
    {
        public static new string DisplayText = "Gas Sensor Switch";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected float OnValue;
        protected float OffValue;
        protected bool CircuitBroken;

        protected Field Field;
        protected ResourceType ResourceType;
        protected List<ResourceType> GaseousResourceTypes = new List<ResourceType>()
        {
            ResourceType.oxygen,
            ResourceType.hydrogen,
            ResourceType.nitrogen,
            ResourceType.carbondioxide,
            ResourceType.pressure,
        };

        public GasSensorSwitch(int x, int y) : base(x, y)
        {
            BuildingActionTypes = new Dictionary<String, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
                {"Set_Type", typeof(SetStorageType) },
                {"Off_Value", typeof(Number) },
                {"On_Value", typeof(Number) },
            };
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Type", DisplayText);

            if (ResourceType > 0 && Field != null)
            {
                if (ResourceType == ResourceType.pressure)
                {
                    Info.Add(ResourceType.ToString(), Field.ValuePercent(ResourceType).ToString() + " psi");
                }
                else
                {
                    Info.Add(ResourceType.ToString(), Field.ValuePercent(ResourceType).ToString() + "%");
                }
            }

            return Info;
        }

        public override void Update()
        {
            base.Update();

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
                    CompleteCircuit();
                }
                else
                {
                    // turn off
                    BreakCircuit();
                }
            }
            else
            {
                if (Field.ValuePercent(ResourceType) < OffValue || Field.ValuePercent(ResourceType) < OnValue)
                {
                    // turn on
                    CompleteCircuit();
                }
                else
                {
                    // turn off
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

        public bool AllowableResourceType(ResourceType type)
        {
            return GaseousResourceTypes.Contains(type);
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
            if (key == "Off_Value")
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
            if (key == "Off_Value")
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

            SpriteValueMap[0, 0] = 1;
            DrawOnNextTick(false);
        }

        protected void BreakCircuit()
        {
            if (CircuitBroken)
            {
                return;
            }

            PowerLine powerLine = World.GetPowerLine(PosX, PosY);

            if (powerLine != null)
            {
                powerLine.Removed();
            }

            CircuitBroken = true;

            SpriteValueMap[0, 0] = 2;
            DrawOnNextTick(false);
        }

        public void FieldCreated(Field field)
        {
            Field = field;
        }

        public void FieldDeleted(Field field)
        {
            Field = null;
        }
    }
}
