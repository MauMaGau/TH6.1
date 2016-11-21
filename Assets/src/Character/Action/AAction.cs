namespace Mars.Character.Action
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public delegate void Callback();

    public abstract class AAction
    {
        public int PosX;
        public int PosY;
        public bool Started;
        public Character Character;

        public AAction(int posX, int posY)
        {
            PosX = posX;
            PosY = posY;
        }

        public virtual void Start()
        {
            Started = true;
        }

        public virtual bool Run()
        {
            return false;
        }

        public virtual void Cancel()
        {
            if (Character != null)
            {
                Character.CancelAction(this);
            }
        }
    }
}