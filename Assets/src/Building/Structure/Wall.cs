namespace Mars.Building.Structure
{
    using Mars.World;
    using Mars.Subscriber;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System;

    public class Wall : Building, IWallPublisher
    {
        public static new string DisplayText = "Thin Wall";
        public static new bool IsMultiPlaceable { get { return true; } }
        protected List<IWallObserver> Observers = new List<IWallObserver>();

        // Use this for initialization
        public Wall(int x, int y) : base(x, y, DisplayText) {}

        public override void SetTileValues()
        {
            if (ValueMap == null)
            {
                ValueMap = new byte[1, 1] {
                    {10}
                };
            }

            if (SpriteValueMap == null)
            {
                SpriteValueMap = new byte[1, 1] {
                    {21}
                };
            }
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            return Info;
        }

        public override void Built()
        {
            Field field = World.GetField(PosX, PosY);

            if (field != null)
            {
                RegisterObserver(field);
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

        public override void Draw()
        {
            if (!Deleted)
            {
                int x = PosX;
                int y = PosY;

                bool bl = World.IsWallConnecting(x - 1, y - 1);
                bool b = World.IsWallConnecting(x, y - 1);
                bool br = World.IsWallConnecting(x + 1, y - 1);
                bool r = World.IsWallConnecting(x + 1, y);
                bool tr = World.IsWallConnecting(x + 1, y + 1);
                bool t = World.IsWallConnecting(x, y + 1);
                bool tl = World.IsWallConnecting(x - 1, y + 1);
                bool l = World.IsWallConnecting(x - 1, y);

                SpriteValueMap[0, 0] = (byte)(CalculateTileIndex(bl, b, br, r, tr, t, tl, l) + 1); // +1 because textures are 1-based (we use 0 for empty)
            }

            base.Draw();
        }

        protected int CalculateTileIndex(bool bl, bool b, bool br, bool r, bool tr, bool t, bool tl, bool l)
        {
            int sum = 0;

            int[] map = World.WallMap();

            sum += b ? 2 : 0;
            sum += r ? 8 : 0;
            sum += t ? 32 : 0;
            sum += l ? 128 : 0;

            if (sum > 0)
            {
                sum += bl ? 1 : 0;
                sum += br ? 4 : 0;
                sum += tr ? 16 : 0;
                sum += tl ? 64 : 0;
            }

            if (Application.isEditor)
            {
                Chunk.DebugValues[PosX % Chunk.Size, PosY % Chunk.Size] = sum;
            }

            sum = map[sum];

            return sum;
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