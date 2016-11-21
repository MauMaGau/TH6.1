namespace Mars.World
{
    using System;

    [Serializable]
    public struct Tile
    {
        public byte Value;
        public byte BuildingValue;
        public byte BuildingSpriteValue;
        public byte SecondaryValue;
        public byte SecondarySpriteValue;
        public byte ItemValue;
        public byte ItemSpriteValue;
        public Resource[] Resources;
    }
}