namespace Mars.World.Power
{
    using Building.Components;
    using System.Collections.Generic;
    using UnityEngine;
    public class Circuit
    {
        public delegate void CircuitCompleted();
        public event CircuitCompleted OnComplete;

        public delegate void CircuitPoweredOn();
        public event CircuitPoweredOn OnPowerOn;

        public delegate void CircuitPowerOff();
        public event CircuitPowerOff OnPowerOff;

        public delegate void CircuitJoinOtherCircuit(Circuit circuit);
        public event CircuitJoinOtherCircuit OnJoinOtherCircuit;

        public delegate void CircuitDestroyed();
        public event CircuitDestroyed OnDestroyed;

        public List<Vector2> Tiles = new List<Vector2>();

        protected World World;

        protected int Power;
        protected int MaxPowerStorage = 10;
        protected bool IsOn;

        // This is the circuit that circuitry joins
        public Circuit()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            World.AddCircuit(this);
        }

        public void ConnectMember(Circuitry member, int posX, int posY)
        {
            Tiles.Add(new Vector2(posX, posY));

            member.OnPowerOff += Member_OnPowerOff; ;
            member.OnPowerOn += Member_OnPowerOn;
            member.OnMemberLeft += Member_OnMemberLeft;
            member.OnConsume += Member_OnConsume;
        }

        private void Member_OnConsume(int consumption, int generation = 0)
        {
            if (Power + generation < MaxPowerStorage)
            {
                Power += generation;
            }
            else
            {
                Power = MaxPowerStorage;
            }

            if (Power - consumption < 0)
            {
                Power = 0;

                IsOn = false;

                if (OnPowerOff != null)
                {
                    OnPowerOff();
                }
            }
            else
            {
                Power -= consumption;
                if (!IsOn)
                {
                    IsOn = true;

                    if (OnPowerOn != null)
                    {
                        OnPowerOn();
                    }
                }
            }

        }

        private void Member_OnMemberLeft(ICircuitMember member, int posX, int posY)
        {
            // Circuit is probably broken so destroy this one and let circuitry create a new one
            Destroy();
        }

        private void Member_OnPowerOn()
        {
            
        }

        private void Member_OnPowerOff()
        {
            
        }

        public void MergeWithCircuit(Circuit circuit)
        {
            Debug.Log("Merge");
            if(circuit != null && circuit != this)
            {
                OnJoinOtherCircuit(circuit);

                circuit.Destroy();
            }
        }

        public void Destroy()
        {
            Debug.Log("D");

            World.RemoveCircuit(this);

            if (OnDestroyed != null)
            {
                OnDestroyed();
            }

            Tiles = null;
            World = null;
        }
    }
}