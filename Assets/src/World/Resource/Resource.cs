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
    }
}