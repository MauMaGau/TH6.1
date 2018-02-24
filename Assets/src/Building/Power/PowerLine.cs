namespace Mars.Building.Power
{
    using Mars.World;
    using Mars.Character.JobOrder;
    using UnityEngine;
    using World.Power;
    using System.Collections.Generic;

    public class PowerLine : Building
    {
        public static new string DisplayText = "PowerLine";
        public static new bool IsMultiPlaceable { get { return true; } }

        public Circuit Circuit;

        public PowerLine(int x, int y) : base(x, y, DisplayText) {}

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            if (Circuit != null)
            {
                Info.Add("debug-Circuit", Circuit.ID.ToString());
                Info.Add("Power Level", Circuit.PowerAmount().ToString());
            }
            else
            {
                Info.Add("debug-Circuit", "No Circuit");
            }

            return Info;
        }

        public override void Update()
        {
            if (Circuit == null || Circuit.Broken)
            {
                World.DebugField2.Add(new Vector2(PosX, PosY));
            }
            else
            {
                //World.DebugField3.Add(new Vector2(PosX, PosY));
            }

            base.Update();

            if (Circuit != null && Circuit.Broken)
            {
                FindCircuit();
            }
        }

        public bool Consume(int power)
        {
            if (Circuit == null)
            {
                // Circuit may be placed but not built
                return false;
            }

            return Circuit.TakePower(power);
        }

        public void Generate(int power)
        {
            if (Circuit == null)
            {
                return;
            }

            Circuit.AddPower(power);
        }

        public void CircuitBroken()
        {
            Circuit = null;
            
            FindCircuit();
        }

        private void FindCircuit()
        {
            if (Circuit != null && !Circuit.Broken)
            {
                return;
            }

            bool firstCircuitFound = false;

            foreach (Vector2 pos in World.QuadNeighbourTiles(PosX, PosY))
            {
                PowerLine neighbourPowerLine = World.GetPowerLine((int)pos.x, (int)pos.y);

                if (neighbourPowerLine != null && !neighbourPowerLine.UserDisabled)
                {
                    if (!firstCircuitFound)
                    {
                        // Join the first circuit we find

                        Circuit = neighbourPowerLine.Circuit;

                        if (Circuit != null && !Circuit.Broken)
                        {
                            Circuit.Join(this);

                            firstCircuitFound = true;
                        }
                    }
                    else
                    {
                        // Merge any other circuits we find with the first one
                        if (neighbourPowerLine.Circuit != null && !neighbourPowerLine.Circuit.Broken && !neighbourPowerLine.UserDisabled)
                        {
                            Circuit.Merge(neighbourPowerLine.Circuit);
                        }
                    }
                }
            }

            if (!firstCircuitFound)
            {
                Circuit = World.CreateCircuit();

                Circuit.Join(this);
            }

        }

        public void SwitchToCircuit(Circuit circuit)
        {
            Circuit = circuit;

            Circuit.Join(this);
        }

        public override void Placed()
        {
            if (!RequireBuilding || World.DebugMode)
            {
                Built();
            }
            else
            {
                Chunk.PlacePowerLine(this);

                BuildOrder = new ConstructBuilding(this);

                World.JobQueue.AddJob(BuildOrder);
            }
        }

        public override void Built()
        {
            IsBuilt = true;

            Chunk.AddPowerLine(this);

            On();

            DrawOnNextTick(true);

            FindCircuit();
        }

        public override void Removed()
        {
            Deleted = true;
            
            World.JobQueue.CancelJob(BuildOrder);

            for (int x = 0; x < SpriteValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < SpriteValueMap.GetLength(1); y++)
                {
                    SpriteValueMap[x, y] = 0;
                }
            }

            Chunk.RemovePowerLine(this);

            if (Circuit != null)
            {
                Circuit.Break(this);
            }

            Circuit = null;

            DrawOnNextTick(true);
        }

        public override void DrawOnNextTick(bool updateNeighbours)
        {
            DoDrawOnNextTick = true;

            if (updateNeighbours)
            {
                PowerLine[] buildings = new PowerLine[8];
                buildings[0] = World.GetPowerLine(PosX - 1, PosY - 1);
                buildings[1] = World.GetPowerLine(PosX, PosY - 1);
                buildings[2] = World.GetPowerLine(PosX + 1, PosY - 1);
                buildings[3] = World.GetPowerLine(PosX + 1, PosY);
                buildings[4] = World.GetPowerLine(PosX + 1, PosY + 1);
                buildings[5] = World.GetPowerLine(PosX, PosY + 1);
                buildings[6] = World.GetPowerLine(PosX - 1, PosY + 1);
                buildings[7] = World.GetPowerLine(PosX - 1, PosY);

                foreach (PowerLine building in buildings)
                {
                    if (building != null)
                    {
                        building.DrawOnNextTick();
                    }
                }
            }
        }

        public override void SetTileValues()
        {
            if (ValueMap == null)
            {
                ValueMap = new byte[1, 1] {
                    {9}
                };
            }

            if (SpriteValueMap == null)
            {
                SpriteValueMap = new byte[1, 1] {
                    {21}
                };
            }
        }

        public override void Draw()
        {
            if (!Deleted)
            {
                int x = PosX;
                int y = PosY;

                bool bl = World.IsPowerCable(x - 1, y - 1);
                bool b = World.IsPowerCable(x, y - 1);
                bool br = World.IsPowerCable(x + 1, y - 1);
                bool r = World.IsPowerCable(x + 1, y);
                bool tr = World.IsPowerCable(x + 1, y + 1);
                bool t = World.IsPowerCable(x, y + 1);
                bool tl = World.IsPowerCable(x - 1, y + 1);
                bool l = World.IsPowerCable(x - 1, y);

                SpriteValueMap[0, 0] = (byte)(CalculateTileIndex(bl, b, br, r, tr, t, tl, l) + 1); // +1 to compensate for 0 being null
            }

            for (int x = 0; x < SpriteValueMap.GetLength(0); x++)
            {
                for (int y = 0; y < SpriteValueMap.GetLength(1); y++)
                {
                    World.SetTileSecondarySpriteValue(
                        PosX + x,
                        PosY + y,
                        SpriteValueMap[x, y]
                    );
                }
            }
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

    }
}