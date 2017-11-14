namespace Mars.Character.Stat
{
    public class AStat
    {
        public string Label = "unnamed stat";
        public float Value;
        public int AlarmValue;
        public float ChangePerTick = -0.1f;


        public AStat(){}

        public AStat(float value) : base()
        {
            Value = value;
        }

        public virtual void Update(Character character)
        {
            Value += ChangePerTick;

            if (Value > 100f)
            {
                Value = 100f;
            }

            if (Value < 0f)
            {
                Value = 0f;
            }
        }
    }
}