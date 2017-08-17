namespace Mars.Character.Action
{
    using Pathfind;
    using Mars.Character.Behaviour;
    using Mars.UI.Helper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;

    class MoveTo : AAction
    {
        protected int EndX;
        protected int EndY;
        protected List<Vector2> Path;
        protected bool WaitOne = true;
        protected Path UIPath;
        protected Mars.Pathfind.AStar.Callback Condition;

        public MoveTo(Character character, int endX, int endY, Callback doOnComplete, Callback doOnCancel, Mars.Pathfind.AStar.Callback condition = null) : base ((int)character.transform.position.x, (int)character.transform.position.y, doOnComplete, doOnCancel)
        {
            Character = character;
            EndX = endX;
            EndY = endY;
            DoOnComplete = doOnComplete;
            DoOnCancel = doOnCancel;
            Condition = condition;
        }

        public override bool Run()
        {
            Vector2? dest = null;

            if (Path == null && !WaitOne)
            {
                AStar pathfinder = new AStar((int)Character.transform.position.x, (int)Character.transform.position.y, EndX, EndY, true, Condition);

                Path = pathfinder.Path;

                UIPath = new Path(Path.ToArray());

                // If destination has no air find an o2 tank first
                if (!Character.HasAirTank() && !World.World.Instance.HasAir(EndX, EndY))
                {
                    Character.SetBehaviour(new SeekAirTank(Character));
                }
            }

            if (WaitOne)
            {
                WaitOne = false;
                return false;
            }

            if (Path == null)
            {
                Debug.Log("Null path");

                return false;
            }

            if (Path.Count > 0)
            {
                dest = Path.First();
            } else
            {
                if (DoOnComplete != null)
                {
                    DoOnComplete();
                }

                if (UIPath != null)
                {
                    UIPath.Destroy();
                }

                return true;
            }

            if (dest != null)
            {
                Vector2 destx = (Vector2)dest;

                if(Character.CharacterController.MoveTo((int)destx.x, (int)destx.y))
                {
                    Path.RemoveAt(0);

                    if (UIPath != null)
                    {
                        UIPath.Destroy();
                    }

                    UIPath = new Path(Path.ToArray());
                }
            }

            return false;
        }

        public override void Cancel()
        {
            if (UIPath != null)
            {
                UIPath.Destroy();
            }

            base.Cancel();
        }
    }
}