namespace Mars.Character.Action
{
    public abstract class Action2
    {
        protected Character Character;
        protected bool Started = false;

        public Action2(Character character)
        {
            Character = character;
        }

        protected virtual void Start()
        {
            Started = true;
        }

        public bool Update()
        {
            if (!Started)
            {
                Start();

                return false;
            }

            return Run();
        }

        // Logic goes in here
        public abstract bool Run();

        public abstract void Cancel();
    }
}
