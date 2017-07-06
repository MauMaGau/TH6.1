namespace Mars.Character.Action
{
    using Mars.World;
    using Pathfind;
    using Mars.Character.Component;
    using Mars.Building;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    class Build : AAction
    {
        protected Building Building;
        protected List<Vector2> Path;
        protected bool IsDoingBuild = false;
        protected AAction MoveJob;

        public Build(Building building, int posX, int posY) : base(posX, posY, null, null)
        {
            Building = building;
        }

        public override void Start()
        {
            World world = GameObject.Find("Mars").GetComponent<World>();

            Vector2? endN = world.NearestWalkableNeighbour(Building.PosX, Building.PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            MoveJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(DoBuild), new Callback(Cancel));

            Character.AddActionBefore(this, MoveJob);

            base.Start();
        }

        public void DoBuild()
        {
            IsDoingBuild = true;
        }

        public override bool Run()
        {
            if (IsDoingBuild)
            {
                Building.Built();

                return true;
            }

            return false;
        }

        public override void Cancel()
        {
            Character.RemoveAction(MoveJob);

            base.Cancel();
        }
    }
}