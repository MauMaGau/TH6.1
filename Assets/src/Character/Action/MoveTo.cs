namespace Mars.Character.Action
{
    using Mars.World;
    using Pathfind;
    using Mars.Character.Behaviour;
    using Mars.UI.Helper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;

    class MoveTo : Action2
    {
        protected int EndX;
        protected int EndY;
        protected List<Vector2> Path;
        protected bool WaitOne = true;
        protected Path UIPath;
        protected Mars.Pathfind.AStar.Callback Condition;

        public MoveTo(Character character, int endX, int endY, Mars.Pathfind.AStar.Callback condition = null) : base (character)
        {
            Character = character;
            Condition = condition;

            // Find nearest walkable tile to end
            Vector2? endN = World.Instance.NearestWalkableNeighbour(endX, endY, (int)Character.transform.position.x, (int)Character.transform.position.y);

            if (endN == null)
            {
                Debug.Log("Cannot find a path");
                return;
            }

            Vector2 end = endN.GetValueOrDefault();

            EndX = (int)end.x;
            EndY = (int)end.y;

            World.Instance.SetReserved(EndX, EndY, true);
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
                if (!Character.HasAirTank() && !World.Instance.HasAir(EndX, EndY))
                {
                    Character.AddBehaviour(new SeekAirTank());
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
                if (UIPath != null)
                {
                    UIPath.Destroy();
                }

                World.Instance.SetReserved(EndX, EndY, false);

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

            if (Path != null)
            {
                Path = null;
            }

            World.Instance.SetReserved(EndX, EndY, false);
        }
    }
}