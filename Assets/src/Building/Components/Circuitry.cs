namespace Mars.Building.Components
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using World.Power;
    public class Circuitry : ICircuitMember
    {
        public Circuit Circuit;

        protected Building Building;

        public event Consume OnConsume;
        public event MemberLeft OnMemberLeft;
        public event PowerOff OnPowerOff;
        public event PowerOn OnPowerOn; 

        protected System.Random Random = new System.Random();
        protected int PowerConsumption;
        protected int PowerGeneration;
        protected float LastOnTime;
        protected bool TurnOnAfterDelay;

        public Circuitry(Building building, int consumption, int generation)
        {
            Building = building;
            PowerConsumption = consumption;
            PowerGeneration = generation;
        }

        public void Start()
        {
            FindCircuit();
        }

        public void Update()
        {
            if (!Building.UserDisabled && !Building.Enabled)
            {
                if (TurnOnAfterDelay && Time.time > LastOnTime + (Random.Next(0, 1000)))
                {
                    Building.On();
                }

                return;
            }

            if (Building.Enabled)
            {
                OnConsume(PowerConsumption, PowerGeneration);
            }
        }

        public void On()
        {
            TurnOnAfterDelay = false;

            OnPowerOn();
        }

        public void Off()
        {
            LastOnTime = Time.time;

            TurnOnAfterDelay = false;

            OnPowerOff();
        }

        public void Removed()
        {
            OnPowerOff();

            OnMemberLeft(this, Building.PosX, Building.PosY);
        }

        // Finds an existing circuit on or touching the Buildings position, or creates a new one if none exist
        private void FindCircuit()
        {
            Circuit circuit = Building.World.GetCircuit(Building.PosX, Building.PosY);

            if (circuit == null)
            {
                foreach (Vector2 pos in Building.World.NeighbourTiles(Building.PosX, Building.PosY))
                {
                    if (circuit != null)
                    {
                        // If we found a circuit in a previous iteration of this loop, look for any circuits we've connected
                        Circuit neighbourCircuit = Building.World.GetCircuit((int)pos.x, (int)pos.y);

                        if (neighbourCircuit != null)
                        {
                            circuit.MergeWithCircuit(neighbourCircuit);
                        }
                    }
                    else
                    {
                        circuit = Building.World.GetCircuit((int)pos.x, (int)pos.y);
                    }
                }
            }

            if (circuit == null)
            {
                circuit = Building.World.CreateCircuit();
            }

            JoinCircuit(circuit);
        }

        private void JoinCircuit(Circuit circuit)
        {
            Circuit = circuit;

            circuit.ConnectMember(this, Building.PosX, Building.PosY);
            circuit.OnPowerOn += Circuit_OnPowerOn;
            circuit.OnPowerOff += Circuit_OnPowerOff;
            circuit.OnDestroyed += Circuit_OnDestroyed;
            circuit.OnJoinOtherCircuit += Circuit_OnJoinOtherCircuit;

            if (!Building.UserDisabled)
            {
                Building.On();
            }
        }

        private void LeaveCircuit()
        {
            Circuit.OnPowerOn -= Circuit_OnPowerOn;
            Circuit.OnPowerOff -= Circuit_OnPowerOff;
            Circuit.OnDestroyed -= Circuit_OnDestroyed;
            Circuit.OnDestroyed -= Circuit_OnDestroyed;
            Circuit.OnJoinOtherCircuit -= Circuit_OnJoinOtherCircuit;

            Circuit = null;
        }

        private void Circuit_OnJoinOtherCircuit(Circuit circuit)
        {
            LeaveCircuit();

            JoinCircuit(circuit);
        }

        private void Circuit_OnPowerOff()
        {
            // Hacky. Only turn off if this is a consumer
            if (PowerGeneration < 1)
            {
                Building.Off();
            }
        }

        private void Circuit_OnPowerOn()
        {
            TurnOnAfterDelay = true;
        }


        private void Circuit_OnDestroyed()
        {
            LeaveCircuit();

            FindCircuit();
        }

    }
}