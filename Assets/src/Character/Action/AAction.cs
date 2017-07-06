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
        protected Callback DoOnComplete;
        protected Callback DoOnCancel;

        public AAction(int posX, int posY, Callback doOnComplete, Callback doOnCancel)
        {
            PosX = posX;
            PosY = posY;
            DoOnComplete = doOnComplete;
            DoOnCancel = doOnCancel;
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
            if (DoOnCancel != null)
            {
                DoOnCancel();
            }

            if (Character != null)
            {
                Character.RemoveAction(this);
            }
        }
    }
}