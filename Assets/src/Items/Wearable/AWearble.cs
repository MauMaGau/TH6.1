namespace Mars.Item.Wearable
{
    using Mars.Character;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public abstract class AWearable : AItem
    {
        public Character Character;

        public virtual void Don(Character character)
        {
            World.RemoveItem(this);

            Character = character;

            //character.AddWearable(this);
        }
        public virtual void Doff(int posX, int posY)
        {
            PosX = posX;
            PosY = posY;

            World.AddItem(this, PosX, PosY);
        }
    }
}