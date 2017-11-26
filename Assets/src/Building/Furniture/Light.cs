namespace Mars.Building.Furniture
{
    using Power;
    using Action;
    using System;
    using UnityEngine;
    using System.Collections.Generic;

    public class Light : Building
    {
        public static new string DisplayText = "Light";
        public static new bool IsMultiPlaceable { get { return false; } }

        protected GameObject LightSource;
        protected UnityEngine.Light LightSourceLight;

        public Light(int x, int y) : base(x, y)
        {
            PowerConsumedPerTick = 1;
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {50}
            };

            SpriteValueMap = new byte[1, 1] {
                {1}
            };
        }

        public override void Start()
        {
            BuildingActionTypes = new Dictionary<string, Type>()
            {
                {"Disable", typeof(Disable) },
                {"Enable", typeof(Enable) },
            };

            base.Start();
        }

        public override void Placed()
        {
            LightSource = Mars.World.Utility.BuildFromPrefab("Prefabs/Light/PointLight", Chunk.transform, new Vector3(PosX + 0.5f, PosY + 0.5f, -1));
            LightSourceLight = LightSource.GetComponent<UnityEngine.Light>();
            LightSourceLight.intensity = 0;

            base.Placed();
        }

        public override void On()
        {
            SpriteValueMap[0, 0] = 1;
            DrawOnNextTick(false);

            LightSourceLight.intensity = 1;

            base.On();
        }

        public override void Off()
        {
            SpriteValueMap[0, 0] = 2;
            DrawOnNextTick(false);
            
            LightSourceLight.intensity = 0;

            base.Off();
        }

        public override Dictionary<string, string> GetInfo()
        {
            base.GetInfo();

            Info.Add("Enabled", Enabled.ToString());
            Info.Add("States", String.Join(", ", States.ToArray()));
            Info.Add("User Disabled", UserDisabled.ToString());
            Info.Add("Power", HasPower.ToString());
            PowerLine powerLine = World.GetPowerLine(PosX, PosY);
            if (powerLine != null)
            {
                if (powerLine.Circuit != null)
                {
                    Info.Add("Circuit", powerLine.Circuit.ToString());
                    Info.Add("Power Level", powerLine.Circuit.PowerAmount().ToString());
                }
                else
                {
                    Info.Add("Circuit", "No Circuit");
                }
            }
            else
            {
                Info.Add("Circuit", "No powerline");
            }

            return Info;
        }

    }
}