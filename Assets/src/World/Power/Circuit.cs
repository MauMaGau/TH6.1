namespace Mars.World.Power
{
    using Mars.Time;
    using Building.Power;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class Circuit
    {
        protected World World;
        protected Tick Tick;
        protected Dictionary<float, int> PowerTickGeneration = new Dictionary<float, int>();
        protected List<PowerLine> PowerLines = new List<PowerLine>();
        public bool Broken;
        public int ID = World.Instance.Reference.Random.Next();

        public Circuit()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            Tick = GameObject.Find("Manager").transform.Find("Tick").GetComponent<Tick>();
        }

        public void Join(PowerLine powerLine)
        {
            if (PowerLines.Contains(powerLine))
            {
                Debug.Log("already heere");
            }
            PowerLines.Add(powerLine);
        }

        // Merge another circuit in to this one
        public void Merge(Circuit circuit)
        {
            if (circuit == this)
            {
                return;
            }

            foreach (KeyValuePair<float, int> kv in circuit.PowerTickGeneration)
            {
                if (PowerTickGeneration.ContainsKey(kv.Key))
                {
                    PowerTickGeneration[kv.Key] += kv.Value;
                }
                else
                {
                    PowerTickGeneration.Add(kv.Key, kv.Value);
                }
            }

            foreach(PowerLine powerLine in circuit.PowerLines)
            {
                powerLine.SwitchToCircuit(this);
            }

            circuit.Remove();
        }

        public int PowerAmount()
        {
            foreach (PowerLine pLine in PowerLines)
            {
                World.DebugField.Add(new Vector2(pLine.PosX, pLine.PosY));
            }

            float currentTick = Tick.CurrentBuildingTick();

            if (!PowerTickGeneration.ContainsKey(currentTick))
            {
                return 0;
            }

            return PowerTickGeneration[currentTick];
        }

        public bool TakePower(int power)
        {
            float currentTick = Tick.PreviousLastBuildingUpdate();

            if (!PowerTickGeneration.ContainsKey(currentTick))
            {
                return false;
            }

            int lastTickPower = PowerTickGeneration[currentTick];

            if (lastTickPower >= power)
            {
                lastTickPower -= power;

                return true;
            }

            return false;
        }

        public void AddPower(int power)
        {
            float currentTick = Tick.CurrentBuildingTick();

            if (PowerTickGeneration.ContainsKey(currentTick))
            {
                PowerTickGeneration[currentTick] += power;
            }
            else
            {
                PowerTickGeneration.Add(currentTick, power);
            }
        }

        // Break the circuit (eg a powerline has been removed)
        public void Break(PowerLine removedPowerLine)
        {
            Broken = true;

            PowerLines.Remove(removedPowerLine);

            foreach (PowerLine powerLine in PowerLines)
            {
                powerLine.CircuitBroken();
            }

            Remove();
        }

        public void Remove()
        {
            World.RemoveCircuit(this);

            PowerLines.Clear();

            PowerTickGeneration.Clear();
        }
    }
}