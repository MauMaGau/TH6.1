namespace Mars.Subscriber
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public interface IWallPublisher
    {
        void RegisterObserver(IWallObserver observer);
        void UnsubscribeObserver(IWallObserver observer);
        void UpdateObservers();
        void UpdateObserver(IWallObserver observer);
    }
}