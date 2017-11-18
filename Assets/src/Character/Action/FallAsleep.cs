namespace Mars.Character.Action
{
    using Mars.Item.Resource;

    public class FallAsleep : Action2
    {
        public FallAsleep(Character character) : base(character)
        {

        }

        public override bool Run()
        {
            // Reduce sleep
            Character.Stats[typeof(Stat.Tiredness)].Value = 100;

            return true;
        }

        public override void Cancel() { }
    }
}
