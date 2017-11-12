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

            ConsumeSpeed = 1;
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

            if (Field != null)
            {
                Info.Add("Field", Field.ID.ToString());
            }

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

            Field existingField = World.GetField(PosX, PosY);

            if (existingField != null && existingField != Field)
            {
                if (Field != null)
                {
                    Field.UnsubscribeObserver(this);
                }

                Field = existingField;

                Field.RegisterObserver(this);
            }
        }

        public override void Built()
        {
            base.Built();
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

            Field.AddValue(ResourceType.oxygen, Field.TakeValue(ResourceType.carbondioxide, 20));
        }
    }
}