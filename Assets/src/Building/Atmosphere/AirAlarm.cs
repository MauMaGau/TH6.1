namespace Mars.Building.Air
{
    using Mars.Subscriber;
    using Mars.World;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using Action;
    public class AirAlarm : Building, IFieldObserver
    {
        public static new string DisplayText = "Air Alaram";
        public static new bool IsMultiPlaceable { get { return false; } }
        protected Field Field;
        protected bool Alarm;
        protected GameObject SoundGO;
        protected bool GetFieldOnNextTick;

        // Use this for initialization
        public AirAlarm(int x, int y) : base(x, y, DisplayText) {}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {30}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override void Start()
        {
            BuildingActionTypes = new Dictionary<String, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) }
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

            if (GetFieldOnNextTick)
            {
                GetFieldOnNextTick = false;

                GetField();

            }

            if (Field == null)
            {
                GetFieldOnNextTick = true;
            }

            if (Alarm && Field != null && Field.ValueAmount(ResourceType.oxygen) > 0)
            {
                EndAlarm();
            }

            if (!Alarm && (Field == null || Field.ValueAmount(ResourceType.oxygen) < 1))
            {
                StartAlarm();
            }
        }

        public void StartAlarm()
        {
            SoundGO = new GameObject();
            SoundGO.name = "AirAlarm";
            SoundGO.transform.position = new Vector2(PosX, PosY);
            AudioSource audioSource = SoundGO.AddComponent<AudioSource>();
            audioSource.clip = Resources.Load("Sounds/AirAlarm") as AudioClip;
            audioSource.loop = true;
            audioSource.Play();
            audioSource.spatialBlend = 1;

            Alarm = true;
            SpriteValueMap[0, 0] = 2;
            DrawOnNextTick(false);
        }

        public void EndAlarm()
        {
            Alarm = false;
            SpriteValueMap[0, 0] = 1;
            DrawOnNextTick(false);

            GameObject.Destroy(SoundGO);
        }

        public override void Built()
        {
            On();

            base.Built();
        }

        public override void On()
        {
            SpriteValueMap[0, 0] = 1;
            DrawOnNextTick(false);

            GetField();

            base.On();
        }

        public override void Off()
        {
            EndAlarm();

            SpriteValueMap[0, 0] = 3;

            base.Off();
        }

        protected void GetField()
        {
            Field field = World.GetField(PosX, PosY);

            if (field != null)
            {
                Field = field;
                field.RegisterObserver(this);
            }
        }

        public void FieldCreated(Field field)
        {
            Debug.Log("FC");
            Field = field;
        }

        public void FieldDeleted(Field field)
        {
            Debug.Log("AirAlarm lost fiedl");
            Field = null;
        }
    }
}