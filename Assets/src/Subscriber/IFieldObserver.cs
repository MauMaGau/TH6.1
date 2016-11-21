namespace Mars.Subscriber
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;

    public interface IFieldObserver
    {
        void FieldCreated(Field field);
        void FieldDeleted(Field field);
    }
}