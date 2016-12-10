namespace Mars.Building.Oxygen
{
    using Mars.World;
    using Mars.Subscriber;
    using Mars.Building.Consumer;
    using UnityEngine;
    using System.Collections.Generic;
    using System;
    using Action;

    public class NitrogenDisperser : Consumer, IFieldObserver
    {
        public static new string DisplayText = "Nitrogen Disperser";
        public int AirValue = 1;
        public static new bool IsMultiPlaceable { get { return false; } }

        protected Field Field;
        protected bool CheckForFieldInNextTick;
        protected GameObject SoundGO;
        protected bool Alarm;
        protected byte MaxNitrogen = 255;

        public NitrogenDisperser(int x, int y) : base(x, y)
        {
            Circuitry = new Components.Circuitry(this, 1, 0);

            ResourcesConsumedPerProcess.Add(new Resource(ResourceType.nitrogen, 1));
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
            BuildingActionTypes = new List<Type>()
            {
                typeof(Disable),
                typeof(Enable),
                typeof(Reset),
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

            if (CheckForFieldInNextTick)
            {
                CheckForFieldInNextTick = false;

                FindOrCreateField();
            }

            if (Field == null)
            {
                CheckForFieldInNextTick = true;
            }
            else
            {
                if (!Alarm && (!Field.Contained || !HasResource))
                {
                    AlarmStart();
                }
                else if (Alarm && Field.Contained && HasResource)
                {
                    AlarmStop();
                }
            }
        }

        public override void On()
        {
            FindOrCreateField();

            base.On();
        }

        public override void Off()
        {
            if (Field != null)
            {
                Field.Delete();
            }

            AlarmStop();

            base.Off();
        }

        protected void AlarmStart()
        {
            SoundGO = new GameObject();
            SoundGO.name = "AirGenAlarm";
            SoundGO.transform.position = new Vector2(PosX, PosY);
            AudioSource audioSource = SoundGO.AddComponent<AudioSource>();
            audioSource.clip = Resources.Load("Sounds/AirGenAlarm") as AudioClip;
            audioSource.loop = true;
            audioSource.Play();
            audioSource.spatialBlend = 1;

            if (!States.Contains("needs-reset"))
            {
                SpriteValueMap[0, 0] = 2;
                DrawOnNextTick(false);

                States.Add("needs-reset");
            }

            Alarm = true;
        }

        protected void AlarmStop()
        {
            Alarm = false;

            GameObject.Destroy(SoundGO);

            SpriteValueMap[0, 0] = 1;

            DrawOnNextTick(false);
        }

        protected void FindOrCreateField()
        {
            Field existingField = World.GetField(PosX, PosY);

            if (existingField != null)
            {
                Field = existingField;

                Field.RegisterObserver(this);
            }
            else
            {
                Field field = new Field(PosX, PosY, World.AirBlockingTypes);

                field.RegisterObserver(this);

                Field = field;
            }

            FieldCreated(Field);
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

            if (States.Contains("needs-reset"))
            {
                SpriteValueMap[0, 0] = 1;
                DrawOnNextTick(false);

                States.Remove("needs-reset");
            }
        }

        protected override void Consumed()
        {
            base.Consumed();

            if (Field.PressureValue + 1 < MaxNitrogen)
            {
                Field.PressureValue++;
            }
        }
    }
}