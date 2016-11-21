namespace Mars.Subscriber
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public interface IFieldPublisher
    {
        void RegisterObserver(IFieldObserver observer);
        void UnsubscribeObserver(IFieldObserver observer);
        void FieldCreated();
        void FieldDeleted();
    }
}