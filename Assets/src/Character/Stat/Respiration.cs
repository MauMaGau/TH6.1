namespace Mars.Character.Stat
{
    using World;
    using UnityEngine;
    using Behaviour;

    public class Respiration : AStat
    {
        protected float LastSeekedAir = 0f;
        protected float SeekAirInterval = 5f;

        public Respiration() : base()
        {
            Label = "Respiration";
            AlarmValue = 98;
            Value = 100;
            ChangePerTick = -0.01f;
        }

        public override void Update(Character character)
        {
            if (Value < 99f)
            {
                if (BreathInField(character))
                {
                    return;
                } else if (LastSeekedAir < Time.time - SeekAirInterval)
                {
                    character.AddBehaviour(new SeekAir());
                }
            }
        }

        protected bool BreathInField(Character character)
        {
            
            Field field = World.Instance.GetField((int)character.PosX, (int)character.PosY);

            if (field == null)
            {
                return false;
            }

            if (!field.IsBreathable())
            {
                return false;
            }

            float o2 = field.TakeValue(ResourceType.oxygen, 1);
            field.AddValue(ResourceType.carbondioxide, o2);

            Value += o2;

            return true;
        }
    }
}