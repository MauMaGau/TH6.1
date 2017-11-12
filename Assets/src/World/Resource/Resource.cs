namespace Mars.World
{
    using System;

    [Serializable]
    public class Resource
    {
        public ResourceType Type;
        public byte Amount;

        public Resource(ResourceType type, byte amount)
        {
            Type = type;
            Amount = amount;
        }

        public Resource(ResourceType type)
        {
            Type = type;
        }

        public bool IsGaseous()
        {
            return (byte)Type >= 200;
        }

        public byte AddAmount(byte amount)
        {
            if (Amount + amount <= 255)
            {
                Amount += amount;

                return 0;
            } else
            {
                byte leftover = (byte)(255 - (Amount - amount));

                Amount = 255;

                return leftover; 
            }
        }

        public byte RemoveAmount(byte amount)
        {
            if (Amount - amount >= 0)
            {
                Amount -= amount;

                return 0;
            } else
            {
                byte leftover = (byte)(amount - Amount);

                Amount = 0;

                return leftover;
            }
        }
    }
}