namespace Mars.Building
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;
    using System;
    using UI;
    using Power;

    public class BuildingPlacement
    {

        protected Type BuildingType;
        protected GameObject PlaceholderPrefab;
        protected GameObject Placeholder;
        protected bool IsBlocked;
        protected bool IsPowerLine;

        protected World World;

        public BuildingPlacement(Type buildingType)
        {
            BuildingType = buildingType;
            if (BuildingType.Equals(typeof(PowerLine)))
            {
                IsPowerLine = true;
            }
            World = GameObject.Find("Mars").GetComponent<World>();
            PlaceholderPrefab = Resources.Load("Prefabs/UI/Placeholder") as GameObject;
            Placeholder = CreatePlaceholder(0, 0);
        }

        public virtual GameObject CreatePlaceholder(float x, float y)
        {
            return GameObject.Instantiate(PlaceholderPrefab, new Vector3(x + 0.5f, y + 0.5f, -0.01f), Quaternion.identity) as GameObject;
        }

        public virtual void PlaceDown(Vector3 position)
        {
            
        }

        public virtual void PlaceUp(Vector3 position)
        {
            Placeholder.SetActive(true);

            if (World.CanBuild((int)position.x, (int)position.y))
            {
                CreateBuilding(position);
            }
        }

        public virtual void RemoveUp(Vector3 position)
        {
            if (IsPowerLine)
            {
                PowerLine building = World.GetPowerLine((int)position.x, (int)position.y);
                if (building != null)
                {
                    RemoveBuilding(building);
                }
            } else
            {
                Building building = World.GetBuilding((int)position.x, (int)position.y);
                if (building != null)
                {
                    RemoveBuilding(building);
                }
            }
        }

        public virtual void Placing(Vector3 position)
        {
        }

        public virtual void Choosing(Vector3 position)
        {
            Placeholder.transform.position = new Vector3(position.x, position.y, -0.01f);

            if (!World.CanBuild((int)position.x, (int)position.y, IsPowerLine))
            {
                IsBlocked = true;
                Placeholder.GetComponent<Placeholder>().Block();
            } else if (IsBlocked)
            {
                IsBlocked = false;
                Placeholder.GetComponent<Placeholder>().UnBlock();
            }
        }

        public virtual void PlaceCancel()
        {
            Placeholder.SetActive(false);
        }

        protected Building PlaceBuilding(Building building, Vector2 position)
        {
            building.Chunk = World.GetChunk((int)position.x / Chunk.Size, (int)position.y / Chunk.Size);

            building.Placed();
            
            return building;
        }

        protected Building CreateBuilding(Vector2 position)
        {
            var obj = Activator.CreateInstance(BuildingType, (int)position.x, (int)position.y);
            Building building = obj as Building;

            return PlaceBuilding(building, position);
        }

        protected void RemoveBuilding(Building building)
        {
            if (building == null)
            {
                return;
            }

            building.Removed();
        }
    }
}