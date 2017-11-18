namespace Mars.Character.Behaviour
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Mars.Character.Action;

    public abstract class Behaviour2
    {
        public List<Action2> Actions = new List<Action2>();
        
        protected bool Started = false;

        protected Character Character;

        // Logic goes in here
        public Behaviour2(){}

        public virtual int Priority()
        {
            return 100;
        }

        public void AddCharacter(Character character)
        {
            Character = character;
        }

        public abstract void Init(Character character);

        public virtual bool AllowMultiple()
        {
            return true;
        }

        public void Update()
        {
            if (!Started)
            {
                Init(Character);

                Started = true;

                return;
            }

            if (Actions.Count() < 1)
            {
                Character.Behaviours.RemoveAt(0);

                return;
            }

            if (Actions.First().Update())
            {
                Actions.RemoveAt(0);
            }
        }

        public virtual void Interupt()
        {
            foreach (Action2 action in Actions)
            {
                action.Cancel();
            }

            Actions.Clear();

            Started = false;
        }

        public virtual void Cancel()
        {
            foreach (Action2 action in Actions)
            {
                action.Cancel();
            }

            Character.RemoveBehaviour(this);
        }
    }
}
