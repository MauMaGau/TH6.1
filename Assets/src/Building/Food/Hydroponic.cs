namespace Mars.Building.Food
{
    using Mars.World;
    using Mars.Subscriber;
    using Mars.Building.Consumer;
    using UnityEngine;
    using System.Collections.Generic;
    using System;
    using Action;

    public class Hydroponic : Consumer, IFieldObserver
    {
        public static new string DisplayText = "Hydroponic unit";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected Field Field;
        protected Room Room;
        protected bool CheckForFieldInNextTick;
        protected bool Alarm;

        protected float MaxGrowSpeed = 1f;
        protected float GrowPercent = 0f;
        protected float LightPercent = 0f;

        public Hydroponic(int x, int y) : base(x, y, DisplayText)
        {
            //ResourcesConsumedPerProcess.Add(new Resource(ResourceType.fertiliser, 1));

            MaxStoredAmount = 255;

            PowerConsumedPerTick = 1;

            ConsumeSpeed = 1;
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {100}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Growth", Math.Floor(GrowPercent).ToString() + "%");

            Info.Add("Light", LightPercent.ToString() + "%");

            if (Field != null)
            {
                Info.Add("debug-Field", Field.ID.ToString());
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

            if (Room == null)
            {
                Room = World.GetRoom(PosX, PosY);
            }

            if (!HasResource || !Enabled)
            {
                return;
            }

            if (World.Instance.Reference.Tick.PlantUpdate)
            {
                LightPercent = Room.LightPercentAtPoint(PosX, PosY);
                GrowPercent += (MaxGrowSpeed * (LightPercent / 100));

                if (LightPercent < 1)
                {
                    new UI.Notification(this, ":name: has no light");

                    AddState("alert");
                } else
                {
                    RemoveState("alert");
                }
            }

            if (GrowPercent >= 100)
            {
                AddResource(new Resource(ResourceType.potato, 10), true);

                GrowPercent = 0;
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

            Field.AddValue(ResourceType.oxygen, Field.TakeValue(ResourceType.carbondioxide, 1));
            Field.TakeValue(ResourceType.nitrogen, 1);
        }
    }
}