namespace Mars.Building.Structure
{
    using World;
    using Subscriber;
    using System.Collections.Generic;

    public class Door : Building, IWallPublisher
    {
        public static new string DisplayText = "Door";
        public static new bool IsMultiPlaceable { get { return false; } }
        protected bool IsOpen;
        protected bool HoldOpen;

        protected List<IWallObserver> Observers = new List<IWallObserver>();

        // Use this for initialization
        public Door(int x, int y) : base(x, y, DisplayText) {}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {12}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            return Info;
        }

        public override void Built()
        {

            Field northWestField = NorthWestField();
            Field southEastField = SouthEastField();

            if (northWestField != null)
            {
                RegisterObserver(northWestField);
            }

            if (southEastField != null)
            {
                RegisterObserver(southEastField);
            }

            base.Built();

            UpdateObservers();

            PopulateRooms();
        }

        public override void Removed()
        {
            base.Removed();

            UpdateObservers();
        }

        public override void Update()
        {
            if (IsOpen && !HoldOpen)
            {
                Close();
            }

            if (HoldOpen)
            {
                HoldOpen = false;
            }

            base.Update();
        }

        public void Open()
        {
            HoldOpen = true;

            bool horizontal = Horizontal();

            Field northWestField = NorthWestField();
            Field southEastField = SouthEastField();

            if (!IsOpen)
            {
                IsOpen = true;

                DrawOnNextTick(false);

                if (southEastField == null)
                {
                    southEastField = new Field(PosX + (horizontal ? 0 : 1), PosY + (horizontal ? -1 : 0), World.AirBlockingTypes);

                    if (!southEastField.Contained)
                    {
                        southEastField = null;
                    }
                }

                if (northWestField == null)
                {
                    northWestField = new Field(PosX + (horizontal ? 0 : -1), PosY + (horizontal ? 1 : 0), World.AirBlockingTypes);

                    if (!northWestField.Contained)
                    {
                        northWestField = null;
                    }
                }
            }

            if (northWestField != null && southEastField != null && northWestField != southEastField)
            {
                northWestField.Equalize(southEastField);
            }
            else if (northWestField == null && southEastField != null)
            {
                southEastField.Depressurise();
            }
            else if (southEastField == null && northWestField != null)
            {
                northWestField.Depressurise();
            }
        }

        public void Close()
        {
            IsOpen = false;

            DrawOnNextTick(false);
        }

        public override void Draw()
        {
            if (!Deleted)
            {
                bool horizontal = Horizontal();

                if (IsOpen)
                {
                    SpriteValueMap[0, 0] = (byte)(horizontal ? 2 : 8);
                }
                else
                {
                    SpriteValueMap[0, 0] = (byte)(horizontal ? 1 : 7);
                }
            }

            base.Draw();
        }

        public void RegisterObserver(IWallObserver observer)
        {
            if (!Observers.Contains(observer))
            {
                Observers.Add(observer);
            }
        }

        public void UnsubscribeObserver(IWallObserver observer)
        {
            Observers.Remove(observer);
        }

        public void UpdateObservers()
        {
            foreach (IWallObserver observer in new List<IWallObserver>(Observers))
            {
                UpdateObserver(observer);
            }
        }

        public void UpdateObserver(IWallObserver observer)
        {
            observer.ObserverUpdate(this);
        }
    }
}