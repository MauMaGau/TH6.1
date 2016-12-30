namespace Mars.Building
{
    using UnityEngine;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UI;
    using Test;
    public class MultiBuildingPlacement : BuildingPlacement
    {
        protected Vector3 StartPos;
        protected List<GameObject> Placeholders = new List<GameObject>();

        public MultiBuildingPlacement(Type buildingType) : base(buildingType)
        {
        }

        public override void PlaceDown(Vector3 position)
        {
            StartPos = position;

            base.PlaceDown(position);
        }

        public override void Placing(Vector3 position)
        {
            Placeholder.SetActive(false);

            IsBlocked = false;

            ClearPlaceholders();

            float diffX = Mathf.Abs(StartPos.x - position.x);
            float diffY = Mathf.Abs(StartPos.y - position.y);

            if (diffX > diffY)
            {
                // Horizontal
                bool right = StartPos.x > position.x;

                for (int x = 0; x < diffX; x++)
                {
                    GameObject placeholder = CreatePlaceholder((int)(StartPos.x + (right ? -x : x)), (int)(StartPos.y));
                    if (!World.CanBuild((int)StartPos.x + (right ? -x : x), (int)StartPos.y, IsPowerLine))
                    {
                        IsBlocked = true;
                        placeholder.GetComponent<Placeholder>().Block();
                    }

                    Placeholders.Add(placeholder);
                }
            }
            else
            {
                // Vertical
                bool up = StartPos.y > position.y;

                for (int y = 0; y < diffY; y++)
                {
                    GameObject placeholder = CreatePlaceholder((int)(StartPos.x), (int)(StartPos.y + (up ? -y : y)));

                    if (!World.CanBuild((int)StartPos.x, (int)StartPos.y + (up ? -y : y), IsPowerLine))
                    {
                        IsBlocked = true;
                        placeholder.GetComponent<Placeholder>().Block();
                    }

                    Placeholders.Add(placeholder);
                }
            }
        }

        public override void PlaceUp(Vector3 position)
        {
            Placeholder.SetActive(true);

            float diffX = Mathf.Abs(StartPos.x - position.x);
            float diffY = Mathf.Abs(StartPos.y - position.y);

            if (diffX > diffY)
            {
                // Horizontal
                bool right = StartPos.x > position.x;

                for (int x = 0; x < diffX; x++)
                {
                    if (World.CanBuild((int)StartPos.x + (right ? -x : x), (int)StartPos.y, IsPowerLine))
                    {
                        CreateBuilding(new Vector2((int)StartPos.x + (right ? -x : x), (int)StartPos.y));
                    }
                }
            }
            else if (diffX < diffY)
            {
                // Vertical
                bool up = StartPos.y > position.y;

                for (int y = 0; y < diffY; y++)
                {
                    if (World.CanBuild((int)StartPos.x, (int)StartPos.y + (up ? -y : y), IsPowerLine))
                    {
                        CreateBuilding(new Vector2((int)StartPos.x, (int)StartPos.y + (up ? -y : y)));
                    }
                }
            } else
            {
                if (World.CanBuild((int)StartPos.x, (int)StartPos.y, IsPowerLine))
                {
                    Building building = CreateBuilding(new Vector2((int)StartPos.x, (int)StartPos.y));
                }
            }

            ClearPlaceholders();
        }

        public override void RemoveUp(Vector3 position)
        {
            Placeholder.SetActive(true);

            float diffX = Mathf.Abs(StartPos.x - position.x);
            float diffY = Mathf.Abs(StartPos.y - position.y);

            if (diffX > diffY)
            {
                // Horizontal
                bool right = StartPos.x > position.x;
                for (int x = 0; x < diffX; x++)
                {
                    if (IsPowerLine)
                    {
                        PowerLine powerLine = World.GetPowerLine((int)StartPos.x + (right ? -x : x), (int)StartPos.y);

                        if (powerLine != null)
                        {
                            RemoveBuilding(powerLine);
                        }
                    }
                    else
                    {
                        Building building = World.GetBuilding((int)StartPos.x + (right ? -x : x), (int)StartPos.y);

                        if (building != null)
                        {
                            RemoveBuilding(building);
                        }
                    }
                }
            }
            else if (diffX < diffY)
            {
                // Vertical
                bool up = StartPos.y > position.y;

                for (int y = 0; y < diffY; y++)
                {
                    if (IsPowerLine)
                    {
                        PowerLine powerLine = World.GetPowerLine((int)StartPos.x, (int)StartPos.y + (up ? -y : y));

                        if (powerLine != null)
                        {
                            RemoveBuilding(powerLine);
                        }
                    }
                    else
                    {
                        Building building = World.GetBuilding((int)StartPos.x, (int)StartPos.y + (up ? -y : y));
                            
                        if (building != null)
                        {
                            RemoveBuilding(building);
                        }
                    }
                }
            }
            else
            {
                if (IsPowerLine)
                {
                    RemoveBuilding(World.GetPowerLine((int)StartPos.x, (int)StartPos.y));
                }
                else
                {
                    RemoveBuilding(World.GetBuilding((int)StartPos.x, (int)StartPos.y));
                }
            }

            ClearPlaceholders();
        }

        protected void ClearPlaceholders()
        {
            foreach (GameObject placeholder in Placeholders)
            {
                MonoBehaviour.Destroy(placeholder);
            }
            Placeholders.Clear();
        }

        public override void PlaceCancel()
        {
            base.PlaceCancel();
        }
    }
}