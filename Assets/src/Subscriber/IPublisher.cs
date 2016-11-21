namespace Mars.Subscriber
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public interface IPublisher
    {
        void RegisterObserver(IObserver observer);
        void UnsubscribeObserver(IObserver observer);
        void UpdateObserver(IObserver observer);
    }
}