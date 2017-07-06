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
    class Survey : AAction
    {
        protected List<Vector2> Path;
        protected bool IsDoing = false;
        protected AAction MoveJob;
        protected World World;
        protected int Layer;

        public Survey(int posX, int posY, int layer) : base(posX, posY, null, null)
        {
            Layer = layer;
        }

        public override void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();

            Vector2? endN = World.NearestWalkableNeighbour(PosX, PosY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            MoveJob = new MoveTo(Character, (int)end.x, (int)end.y, new Callback(DoSurvey), new Callback(Cancel));

            Character.AddActionBefore(this, MoveJob);

            base.Start();
        }

        public void DoSurvey()
        {
            IsDoing = true;
        }

        public override bool Run()
        {
            if (IsDoing)
            {
                World.SetTileResource(PosX, PosY, Layer, null);
                World.SetTileItemValue(PosX, PosY, 0);
                World.SetTileItemSpriteValue(PosX, PosY, 0);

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