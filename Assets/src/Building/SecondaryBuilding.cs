namespace Mars.Building
{
    using Mars.World;
    using Mars.Subscriber;
    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.IO;
    using Test;
    using UnityEngine.UI;
    using Character.Action;
    public abstract class SecondaryBuilding : Building
    {
        public SecondaryBuilding(string id) : base(id)
        {
            ID = id;

            Start();
        }

        public SecondaryBuilding(int x, int y) : base(x, y)
        {
        }

        public override void Placed()
        {
            if (!RequireBuilding || World.DebugMode)
            {
                Built();
            }
            else
            {
                Chunk.PlaceSecondary(this);

                AAction job = new Build(this, PosX, PosY);

                JobsPending.Add(job);

                World.JobQueue.AddJob(job);
            }
        }

        public override void Built()
        {
            IsBuilt = true;

            Chunk.AddSecondary(this);

            if (Circuitry != null)
            {
                Circuitry.Start();
            }

            On();

            DrawOnNextTick(true);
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

            Chunk.RemoveSecondary(this);

            DrawOnNextTick(true);
        }

        public override void DrawOnNextTick(bool updateNeighbours)
        {
            DoDrawOnNextTick = true;

            if (updateNeighbours)
            {
                SecondaryBuilding[] buildings = new SecondaryBuilding[8];
                buildings[0] = World.GetSecondary(PosX - 1, PosY - 1);
                buildings[1] = World.GetSecondary(PosX, PosY - 1);
                buildings[2] = World.GetSecondary(PosX + 1, PosY - 1);
                buildings[3] = World.GetSecondary(PosX + 1, PosY);
                buildings[4] = World.GetSecondary(PosX + 1, PosY + 1);
                buildings[5] = World.GetSecondary(PosX, PosY + 1);
                buildings[6] = World.GetSecondary(PosX - 1, PosY + 1);
                buildings[7] = World.GetSecondary(PosX - 1, PosY);

                foreach(SecondaryBuilding building in buildings)
                {
                    if (building != null)
                    {
                        building.DrawOnNextTick();
                    }
                }
            }
        }

        public override void Draw()
        {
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
    }
}
