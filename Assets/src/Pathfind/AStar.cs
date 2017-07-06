namespace Mars.Pathfind
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;

    public class AStar
    {
        public List<Vector2> Path = new List<Vector2>();
        public delegate bool Callback(int x, int y);

        protected World World;
        protected List<Waypoint> Open;
        protected Dictionary<Vector2, Waypoint> Closed;
        protected Waypoint Start;
        protected Waypoint End;
        protected Callback Condition;

        public AStar(int startX, int startY, int endX, int endY, bool allowAir = true, Callback condition = null)
        {
            Condition = condition;

            World = GameObject.Find("Mars").GetComponent<World>();
            Open = new List<Waypoint>();
            Closed = new Dictionary<Vector2, Waypoint>();

            Start = new Waypoint(startX, startY);
            End = new Waypoint(endX, endY);
            
            if (Start.Equals(End))
            {
                return;
            }

            if (allowAir && !World.CanWalk(endX, endY))
            {
                Vector2 nearestEnd = nearestWalkable(startX, startY, endX, endY);

                End = new Waypoint((int)nearestEnd.x, (int)nearestEnd.y);
            }

            Open.Add(Start);

            int maxTries = 1000;

            int safety = 0;
            while (Open.Count > 0 && safety < maxTries)
            {
                int bestOpen = BestOpen();

                Waypoint current = Open[bestOpen];

                Open.RemoveAt(bestOpen);

                if (CheckNeighbours(current, allowAir))
                {
                    break;
                }

                Closed.Add(new Vector2(current.X, current.Y), current);

                safety++;
            }

            Path = getPath();
        }

        private List<Vector2> getPath()
        {
            List<Vector2> path = new List<Vector2>();
            
            // Loop back from the final tile to the start
            Waypoint t = End;

            while (t.parent != null)
            {
                path.Add(new Vector2(t.X, t.Y));

                t = t.parent;
            }
                        
            path.Reverse();

            return path;
        }

        // home is the current tile we're checking
        private bool CheckNeighbours(Waypoint home, bool allowAir = true)
        {
            // Create and check each neighbour (x, y, g)
            foreach (Vector3 neighbour in Neighbours(home))
            {
                // If neighbour meets condition
                if (Condition != null && Condition((int)neighbour.x, (int)neighbour.y))
                {
                    End = new Waypoint((int)neighbour.x, (int)neighbour.y);

                    End.parent = home;

                    if (!Closed.ContainsKey(new Vector2(End.X, End.Y)))
                    {
                        Closed.Add(new Vector2(End.X, End.Y), End);
                    }

                    return true;
                }

                // If neighbour is target, add target to closed list
                if (neighbour.x == End.X && neighbour.y == End.Y)
                {
                    //Waypoint target = Open.Find(waypoint => waypoint.X == (int)neighbour.x && waypoint.Y == (int)neighbour.y);

                    End.parent = home;

                    if (!Closed.ContainsKey(new Vector2(End.X, End.Y)))
                    {
                        Closed.Add(new Vector2(End.X, End.Y), End);
                    }

                    return true;
                }

                // If neighbour is on closed list, ignore it
                if (Closed.ContainsKey(new Vector2(neighbour.x, neighbour.y )))
                {
                    continue;
                }

                // If neighbour is unwalkable `or out of bounds, ignore it
                if (allowAir)
                {
                    if (!World.CanWalk((int)neighbour.x, (int)neighbour.y))
                    {
                        continue;
                    }
                }
                else
                {
                    if (World.IsBlockingAir((int)neighbour.x, (int)neighbour.y))
                    {
                        continue;
                    }
                }

                // If neighbour is on open list, if new F is lower than neighbour F, add home as parent and set new F
                Waypoint openTile = Open.Find(tile => tile.X == (int)neighbour.x && tile.Y == (int)neighbour.y);

                if (openTile != null)
                {
                    int h = openTile.H;

                    int g = (int)neighbour.z;
                    
                    // If better path from openTile to End via home than openTile already has, replace it's parent with home
                    if (openTile.F > h + g)
                    {
                        openTile.H = h;
                        openTile.G = g;
                        openTile.parent = home;
                    }
                    continue;
                }

                // If neighbour is not on a list, add it to the open list and set home as parent
                Waypoint t = CreateNeighbour(home, (int)neighbour.x, (int)neighbour.y);

                t.H = Heuristic(t, End);

                t.F = t.H + (int)neighbour.z;

                t.G = (int)neighbour.z;

                Open.Add(t);
            }

            return false;
        }

        // Estimate cost from one tile to another
        private int Heuristic(Waypoint home, Waypoint target)
        {
            // Manhattan method
            return (Mathf.Abs((int)home.X - (int)target.X) + Mathf.Abs((int)home.Y - (int)target.Y)) * 10;
        }

        private Waypoint CreateNeighbour(Waypoint home, int x, int y)
        {
            Waypoint tile = new Waypoint(x, y);

            tile.parent = home;

            return tile;
        }

        /*
            012
            7 3
            654
            Z is G (movement speed)
        */
        private Vector3[] Neighbours(Waypoint tile)
        {
            Vector3[] neighbours = new Vector3[8];
            neighbours[0] = new Vector3(tile.X - 1, tile.Y + 1, 14);
            neighbours[1] = new Vector3(tile.X, tile.Y + 1, 10);
            neighbours[2] = new Vector3(tile.X + 1, tile.Y + 1, 14);
            neighbours[3] = new Vector3(tile.X + 1, tile.Y, 10);
            neighbours[4] = new Vector3(tile.X + 1, tile.Y - 1, 14);
            neighbours[5] = new Vector3(tile.X, tile.Y - 1, 10);
            neighbours[6] = new Vector3(tile.X - 1, tile.Y - 1, 14);
            neighbours[7] = new Vector3(tile.X - 1, tile.Y, 10);

            return neighbours;
        }

        private int BestOpen()
        {
            int openCount = Open.Count;
            int min = 10000;
            int index = 0;
            for (int i = 0; i < openCount; i++)
            {
                if (Open[i].F < min)
                {
                    min = Open[i].F;
                    index = i;
                }
            }

            return index;
        }

        private Vector2 nearestWalkable(int startX, int startY, int endX, int endY, bool requireAir = false)
        {
            // Prefer breathable tiles
            Vector2? nearestAirn = World.NearestAir(endX, endY);
            Vector2? nearestWalkablen = World.NearestWalkableNeighbour(endX, endY, startX, startY);

            if (nearestAirn != null)
            {
                Vector2 nearestAir = nearestAirn.GetValueOrDefault();

                if (nearestWalkablen == null)
                {
                    return nearestAir;
                }
                else
                {
                    Vector2 nearestWalkable = nearestWalkablen.GetValueOrDefault();

                    float airWalkDistance = SpacialUtility.CheapDistance(nearestAir.x, nearestAir.y, nearestWalkable.x, nearestWalkable.y);

                    if (requireAir || airWalkDistance < 10)
                    {
                        return nearestAir;
                    }
                    else
                    {
                        return nearestWalkable;
                    }
                }
            }
            else
            {
                return nearestWalkablen.GetValueOrDefault();
            }
        }

    }
}