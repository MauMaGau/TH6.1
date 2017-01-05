namespace Mars.Building.Structure
{
    using UnityEngine;
    using System.Collections;
    using System;
    using World;
    public class Door : Building
    {
        public static new string DisplayText = "Door";
        public static new bool IsMultiPlaceable { get { return false; } }
        protected bool Horizontal;
        protected bool IsOpen;
        protected bool HoldOpen;

        protected Field NorthWestField;
        protected Field SouthEastField;

        // Use this for initialization
        public Door(int x, int y) : base(x, y){}

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {12}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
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

            if (!IsOpen)
            {
                IsOpen = true;

                DrawOnNextTick(false);

                if (Horizontal)
                {
                    NorthWestField = World.GetField(PosX, PosY + 1);
                    SouthEastField = World.GetField(PosX, PosY - 1);
                }
                else
                {
                    NorthWestField = World.GetField(PosX + 1, PosY);
                    SouthEastField = World.GetField(PosX - 1, PosY);
                }

                if (SouthEastField == null)
                {
                    SouthEastField = new Field(PosX + (Horizontal ? 0 : 1), PosY + (Horizontal ? -1 : 0), World.AirBlockingTypes);

                    if (!SouthEastField.Contained)
                    {
                        SouthEastField = null;
                    }
                }

                if (NorthWestField == null)
                {
                    NorthWestField = new Field(PosX + (Horizontal ? 0 : 1), PosY + (Horizontal ? 1 : 0), World.AirBlockingTypes);

                    if (!NorthWestField.Contained)
                    {
                        NorthWestField = null;
                    }
                }
            }

            if (NorthWestField != null && SouthEastField != null)
            {
                NorthWestField.Equalize(SouthEastField);
            }
            else if (NorthWestField == null)
            {
                SouthEastField.Depressurise();
            }
            else if (SouthEastField == null)
            {
                NorthWestField.Depressurise();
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
                int x = PosX;
                int y = PosY;

                bool r = World.IsWallConnecting(x + 1, y);
                bool l = World.IsWallConnecting(x - 1, y);

                if (r || l)
                {
                    Horizontal = true;
                }

                if (IsOpen)
                {
                    SpriteValueMap[0, 0] = (byte)(Horizontal ? 2 : 8);
                }
                else
                {
                    SpriteValueMap[0, 0] = (byte)(Horizontal ? 1 : 7);
                }
            }

            base.Draw();
        }
    }
}