namespace Mars.World
{
    using UnityEngine;
    using System.Collections.Generic;
    using System.Linq;
    using System;

    public class Field2
    {
        protected byte[] BoundaryTypes;
        protected List<Vector2> Boundary;
        protected List<Vector2> Walls = new List<Vector2>();
        protected List<Vector2> Checked = new List<Vector2>();
        protected Dictionary<Vector2, List<int>> PartiallyChecked = new Dictionary<Vector2, List<int>>();
        protected int StartX;
        protected int StartY;
        protected World World;

        public Field2(byte[] boundaryTypes, int startX, int startY)
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            BoundaryTypes = boundaryTypes;
            Boundary = new List<Vector2>();
            StartX = startX;
            StartY = startY;
            MakeBoundary();
        }

        // Does this field contain the pos
        public bool IsIn(int x, int y)
        {

            return false;
        }

        protected void MakeBoundary()
        {
            // go west until wall
            if (!FindWall())
            {
                //Debug.Log("Failed to find wall");
                return;
            }

            // follow wall that borders on space which is a neighbour of previous wall
            FollowWall((int)Boundary[0].x, (int)Boundary[0].y);
            
            // Check any tiles that weren't completely followed
            int s = 0;
            while (PartiallyChecked.Count > 0 && s < 2000)
            {
                //Debug.Log(PartiallyChecked.Count);
                //World.DebugField2.Add(new Vector2((int)PartiallyChecked.First().Key.x, (int)PartiallyChecked.First().Key.y));
                FollowWall((int)PartiallyChecked.First().Key.x, (int)PartiallyChecked.First().Key.y);
                s++;
            }
            Debug.Log(s);

            ConnectWalls();
            //Debug.Log("Failed to follow wall");

            //Debug.Log("Followed wall!");

            World.DebugField2 = Walls;
        }

        protected bool FindWall()
        {
            int currentX = StartX;
            int currentY = StartY;

            for (int i = 0; i < 100; i++)
            {
                if (World.IsBlockingMovement(currentX, currentY))
                {
                    Boundary.Add(new Vector2(currentX + 1, currentY));
                    World.DebugField.Add(new Vector2(currentX + 1, currentY));
                    return true;
                }

                currentX -= 1;
            }

            return false;
        }

        /**
         * Follow open spaces that border walls
         */
        protected bool FollowWall(int startX, int startY)
        {

            //Debug.Log("Start Follow");
            List<Vector2> Ignore = new List<Vector2>();
            int currentX = startX;
            int currentY = startY;
            int previousSpaceX = currentX + 1;
            int previousSpaceY = currentY;
            int maxX = currentX;
            int minX = currentX;
            int maxY = currentY;
            int minY = currentY;
            int dir = 7;

            for (int i = 0; i < 100; i++)
            {
                if (Checked.Contains(new Vector2(currentX, currentY)))
                {
                    return false;
                }

                Ignore.Add(new Vector2(currentX, currentY));


                // Add this tile to PartiallyChecked
                if (!PartiallyChecked.ContainsKey(new Vector2(currentX, currentY)))
                {
                    PartiallyChecked.Add(new Vector2(currentX, currentY), new List<int>());
                }

                // find a direction to move to
                int[] nextDir = CheckTileDirections(currentX, currentY, dir, Ignore);

                if(currentX == nextDir[0] &&  currentY == nextDir[1])
                {
                    return false;
                }

                // Move to next tile
                currentX = nextDir[0];
                currentY = nextDir[1];

                if (currentX == (int)Boundary[0].x && currentY == (int)Boundary[0].y)
                {
                    return true;
                }

                // Has no walls? go to previous space and try next dir
                int wallDir = AdjacentWallDir(currentX, currentY, dir);

                bool hasWall = wallDir < 8;
                if (wallDir < 8)
                {
                    dir = wallDir;
                }

                // If the tile has been checked in every direction, has no walls, but is beyond the current bounds - follow it
                if (Checked.Contains(new Vector2(currentX, currentY)) && !hasWall && (currentX < minX || currentX > maxX || currentY < minY || currentY > maxY))
                {
                    Ignore.Add(new Vector2(currentX, currentY));
                    //World.DebugField2.Add(new Vector2(currentX + 0.5f, currentY + 0.5f));

                    previousSpaceX = currentX;
                    previousSpaceY = currentY;
                }
                else if (!hasWall)
                {
                    // Go back to previous tile, and don't look at this one again
                    Ignore.Add(new Vector2(currentX, currentY));
                    PartiallyChecked.Remove(new Vector2(currentX, currentY));
                    Checked.Add(new Vector2(currentX, currentY));
                    //World.DebugField2.Add(new Vector2(currentX + 0.5f, currentY + 0.5f));

                    currentX = previousSpaceX;
                    currentY = previousSpaceY;
                } else {
                    // Tile has a wall so add to boundary
                    if (!Boundary.Contains(new Vector2(currentX, currentY)))
                    {
                        Boundary.Add(new Vector2(currentX, currentY));
                        World.DebugField.Add(new Vector2(currentX, currentY));
                    }

                    previousSpaceX = currentX;
                    previousSpaceY = currentY;
                }

                // Update bounds
                minX = currentX < minX ? currentX : minX;
                maxX = currentX > maxX ? currentX : maxX;
                minY = currentY < minY ? currentY : minY;
                maxY = currentY > maxY ? currentY : maxY;
            }

            return false;
        }

        protected int[] CheckTileDirections(int currentX, int currentY, int startDir, List<Vector2> Ignore)
        {
            for (int j = 0; j < 7; j += 2)
            {
                startDir += j;

                if (startDir > 7)
                {
                    startDir -= 8;
                }

                // Add this direction to the list of directions checked for this tile
                if (!PartiallyChecked[new Vector2(currentX, currentY)].Contains(startDir))
                {
                    PartiallyChecked[new Vector2(currentX, currentY)].Add(startDir);
                }
                else
                {
                    // If we've checked every direction for this tile remove it from tiles that have been partially checked
                    if (PartiallyChecked[new Vector2(currentX, currentY)].Count == 4)
                    {
                        //Debug.Log("AllCHECKED");
                        Checked.Add(new Vector2(currentX, currentY));
                        PartiallyChecked.Remove(new Vector2(currentX, currentY));
                        return (new int[2] { currentX, currentY });
                    }
                    // This direction has already been checked for this tile so don't look again
                    continue;
                }

                Vector2 v2Dir = World.DirectionToCoords(startDir);
                int testDirX = currentX + (int)v2Dir.x;
                int testDirY = currentY + (int)v2Dir.y;

                // Is the start? Hooray!
                if (testDirX == (int)Boundary[0].x && testDirY == (int)Boundary[0].y)
                {
                    //Debug.Log("Found Start");
                    continue;
                }
                if (Boundary.Contains(new Vector2(testDirX, testDirY)))
                {
                    //Debug.Log("Contained by boundary");
                }
                // Is wall? ignore
                if (World.IsBlockingMovement(testDirX, testDirY))
                {
                    Checked.Add(new Vector2(testDirX, testDirY));
                    continue;
                }
                // Have we been to this tile before in this round? Ignore
                if (Ignore.Contains(new Vector2(testDirX, testDirY)))
                {
                    continue;
                }

                // Space is unvisited and not a wall
                currentX = testDirX;
                currentY = testDirY;

                break;
            }

            return (new int[2] { currentX, currentY});
        }

        protected int AdjacentWallDir(int currentX, int currentY, int startDir)
        {
            for (int k = 0; k < 8; k++)
            {
                startDir += k;

                if (startDir > 7)
                {
                    startDir -= 8;
                }

                Vector2 v2Dir = World.DirectionToCoords(startDir);
                int testDirX = currentX + (int)v2Dir.x;
                int testDirY = currentY + (int)v2Dir.y;

                // Keep the direction facing the first wall found
                if (World.IsBlockingMovement(testDirX, testDirY))
                {
                    // Only move to tiles in 1,3,5,7 direction
                    if (startDir % 2 == 0)
                    {
                        startDir++;
                        if (startDir > 7)
                        {
                            startDir -= 8;
                        }
                    }
                    return startDir;
                }
            }

            return 8;
        }

        protected bool ConnectWalls()
        {
            foreach(Vector2 boundary in Boundary)
            {
                for (int k = 0; k < 8; k++)
                {
                    Vector2 v2Dir = World.DirectionToCoords(k);
                    int testDirX = (int)boundary.x + (int)v2Dir.x;
                    int testDirY = (int)boundary.y + (int)v2Dir.y;

                    // Keep the direction facing the first wall found
                    if (World.IsBlockingMovement(testDirX, testDirY) && !Walls.Contains(new Vector2(testDirX, testDirY)))
                    {
                        Walls.Add(new Vector2(testDirX, testDirY));
                    }
                }
            }

            return false;
        }
    }
}
