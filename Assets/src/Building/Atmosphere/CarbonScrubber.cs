namespace Mars.Building.Air
{
    using Mars.World;
    using Mars.Subscriber;
    using Mars.Building.Consumer;
    using UnityEngine;
    using System.Collections.Generic;
    using System;
    using Action;

    public class CarbonScrubber : Consumer, IFieldObserver
    {
        public static new string DisplayText = "Regenerative carbon dioxide removal system";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected Field Field;
        protected bool CheckForFieldInNextTick;
        protected bool Alarm;

        public CarbonScrubber(int x, int y) : base(x, y)
        {
            PowerConsumedPerTick = 1;

            ConsumeSpeed = 5;
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {20}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Type", DisplayText);

            return Info;
        }

        public override void Start()
        {
            BuildingActionTypes = new Dictionary<String, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
            };

            base.Start();
        }

        public override void Update()
        {
            base.Update();

            if (!Enabled)
            {
                return;
            }
        }

        public override void Built()
        {
            base.Built();

            Field existingField = World.GetField(PosX, PosY);

            if (existingField != null)
            {
                Field = existingField;

                Field.RegisterObserver(this);
            }
        }


        public void FieldDeleted(Field field)
        {
            Field = null;
        }

        public void FieldCreated(Field field)
        {
            if (field == null)
            {
                return;
            }

            Field = field;
        }

        protected override void Consumed()
        {
            base.Consumed();

            if (Field == null)
            {
                return;
            }

            Field.AddValue(ResourceType.oxygen, Field.TakeValue(ResourceType.carbondioxide, 1));
        }
    }
}