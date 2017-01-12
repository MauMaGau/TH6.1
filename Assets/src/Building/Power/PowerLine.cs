namespace Mars.Building.Power
{
    using Mars.Character.Action;
    using Mars.World;
    using System;
    using UnityEngine;
    using World.Power;

    public class PowerLine : Building
    {
        public static new string DisplayText = "PowerLine";
        public static new bool IsMultiPlaceable { get { return true; } }

        public Circuit Circuit;

        public PowerLine(int x, int y) : base(x, y)
        {

        }

        public override void Update()
        {
            if (Circuit != null || Circuit.Broken)
            {
                World.DebugField2.Add(new Vector2(PosX, PosY));
            }
            else
            {
                World.DebugField3.Add(new Vector2(PosX, PosY));
            }

            base.Update();

            if (Circuit.Broken)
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
                Debug.Log("Already have circuit");
                return;
            }

            bool firstCircuitFound = false;

            foreach (Vector2 pos in World.NeighbourTiles(PosX, PosY))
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

                AAction job = new Build(this, PosX, PosY);

                JobsPending.Add(job);

                World.JobQueue.AddJob(job);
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

            foreach (AAction job in JobsPending)
            {
                World.JobQueue.CancelJob(job);
            }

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
            int[] map = new int[256];
            map[0] = 20;
            map[2] = 23;
            map[3] = 23;
            map[6] = 23;
            map[7] = 23;
            map[8] = 2;
            map[9] = 2;
            map[10] = 35;
            map[11] = 35;
            map[12] = 2;
            map[13] = 2;
            map[14] = 5;
            map[15] = 5;
            map[18] = 23;
            map[19] = 23;
            map[22] = 23;
            map[23] = 23;
            map[24] = 2;
            map[25] = 2;
            map[26] = 35;
            map[27] = 35;
            map[28] = 2;
            map[29] = 2;
            map[30] = 5;
            map[31] = 5;
            map[32] = 21;
            map[33] = 21;
            map[34] = 22;
            map[35] = 22;
            map[36] = 21;
            map[37] = 21;
            map[38] = 22;
            map[39] = 22;
            map[40] = 33;
            map[41] = 33;
            map[42] = 34;
            map[43] = 34;
            map[44] = 33;
            map[45] = 33;
            map[46] = 12;
            map[47] = 12;
            map[48] = 21;
            map[49] = 21;
            map[50] = 22;
            map[51] = 22;
            map[52] = 21;
            map[53] = 21;
            map[54] = 22;
            map[55] = 22;
            map[56] = 33;
            map[57] = 33;
            map[58] = 25;
            map[59] = 25;
            map[60] = 33;
            map[61] = 33;
            map[62] = 4;
            map[63] = 4;
            map[66] = 23;
            map[67] = 23;
            map[70] = 23;
            map[71] = 23;
            map[72] = 2;
            map[73] = 2;
            map[74] = 35;
            map[76] = 2;
            map[77] = 2;
            map[78] = 5;
            map[79] = 5;
            map[82] = 23;
            map[83] = 23;
            map[86] = 23;
            map[87] = 23;
            map[88] = 2;
            map[89] = 2;
            map[90] = 35;
            map[91] = 35;
            map[92] = 2;
            map[93] = 2;
            map[94] = 5;
            map[95] = 5;
            map[96] = 21;
            map[97] = 21;
            map[98] = 22;
            map[99] = 22;
            map[100] = 21;
            map[101] = 21;
            map[102] = 22;
            map[103] = 22;
            map[104] = 33;
            map[105] = 33;
            map[106] = 34;
            map[107] = 34;
            map[108] = 33;
            map[109] = 33;
            map[110] = 12;
            map[111] = 12;
            map[112] = 21;
            map[113] = 21;
            map[114] = 22;
            map[115] = 22;
            map[117] = 21;
            map[116] = 21;
            map[118] = 22;
            map[119] = 22;
            map[120] = 33;
            map[121] = 33;
            map[122] = 25;
            map[123] = 25;
            map[124] = 33;
            map[125] = 33;
            map[126] = 4;
            map[127] = 4;
            map[128] = 14;
            map[129] = 14;
            map[130] = 47;
            map[131] = 47;
            map[132] = 14;
            map[133] = 14;
            map[134] = 47;
            map[135] = 47;
            map[136] = 8;
            map[137] = 8;
            map[138] = 41;
            map[139] = 13;
            map[140] = 8;
            map[141] = 8;
            map[142] = 41;
            map[143] = 11;
            map[144] = 14;
            map[145] = 14;
            map[146] = 47;
            map[147] = 47;
            map[148] = 14;
            map[149] = 14;
            map[150] = 47;
            map[151] = 47;
            map[152] = 8;
            map[153] = 8;
            map[154] = 13;
            map[156] = 8;
            map[157] = 8;
            map[158] = 41;
            map[159] = 11;
            map[160] = 45;
            map[161] = 45;
            map[162] = 46;
            map[163] = 30;
            map[164] = 45;
            map[165] = 45;
            map[166] = 46;
            map[168] = 23;
            map[167] = 30;
            map[168] = 39;
            map[169] = 39;
            map[170] = 33;
            map[171] = 36;
            map[172] = 9;
            map[173] = 39;
            map[174] = 42;
            map[175] = 32;
            map[176] = 45;
            map[177] = 45;
            map[178] = 46;
            map[179] = 30;
            map[180] = 45;
            map[181] = 45;
            map[182] = 46;
            map[183] = 30;
            map[184] = 18;
            map[185] = 18;
            map[186] = 43;
            map[187] = 28;
            map[188] = 18;
            map[189] = 18;
            map[190] = 26;
            map[191] = 6;
            map[192] = 14;
            map[193] = 14;
            map[194] = 47;
            map[195] = 47;
            map[196] = 14;
            map[197] = 14;
            map[198] = 47;
            map[199] = 47;
            map[200] = 8;
            map[201] = 8;
            map[202] = 41;
            map[203] = 13;
            map[204] = 8;
            map[205] = 8;
            map[206] = 41;
            map[207] = 11;
            map[208] = 14;
            map[209] = 14;
            map[212] = 14;
            map[213] = 14;
            map[214] = 47;
            map[215] = 47;
            map[216] = 8;
            map[217] = 8;
            map[218] = 41;
            map[219] = 13;
            map[220] = 8;
            map[221] = 8;
            map[222] = 41;
            map[223] = 11;
            map[224] = 15;
            map[225] = 15;
            map[226] = 19;
            map[227] = 16;
            map[228] = 15;
            map[229] = 15;
            map[230] = 19;
            map[231] = 16;
            map[232] = 24;
            map[233] = 24;
            map[234] = 37;
            map[235] = 38;
            map[236] = 24;
            map[237] = 24;
            map[238] = 29;
            map[239] = 0;
            map[240] = 15;
            map[241] = 15;
            map[242] = 19;
            map[243] = 16;
            map[244] = 15;
            map[245] = 15;
            map[246] = 19;
            map[247] = 16;
            map[248] = 9;
            map[249] = 9;
            map[250] = 44;
            map[251] = 1;
            map[252] = 9;
            map[253] = 9;
            map[254] = 7;
            map[255] = 10;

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