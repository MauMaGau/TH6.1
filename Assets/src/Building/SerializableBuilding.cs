namespace Mars.Building
{
    using UnityEngine;
    using System;

    [Serializable]
    public struct SerializableBuilding
    {
        public string ID;
        public Type Type;
        public int PosX;
        public int PosY;
        public int HP;
    }
}
