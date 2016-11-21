namespace Mars.Subscriber
{
    using Mars.Building;
    using UnityEngine;
    using System.Collections;

    public interface IWallObserver
    {
        void ObserverUpdate(Building building);
    }
}