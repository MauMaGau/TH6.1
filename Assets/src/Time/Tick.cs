namespace Mars.Time
{
    using UnityEngine;
    using System.Collections;
    using Mars.World;

    public class Tick : MonoBehaviour
    {

        public bool BuildingUpdate;
        protected float LastBuildingUpdate;
        protected float PreviousBuildingUpdate;
        protected float BuildingUpdateInterval;
        public bool PlantUpdate;
        protected float LastPlantUpdate;
        protected float PreviousPlantUpdate;
        protected float PlantUpdateInterval;

        public float CurrentBuildingTick()
        {
            return LastBuildingUpdate;
        }

        public float PreviousLastBuildingUpdate()
        {
            return PreviousBuildingUpdate;
        }

        void Start()
        {
            BuildingUpdateInterval = World.Instance.Reference.BuildingUpdateInterval;
            PlantUpdateInterval = World.Instance.Reference.PlantUpdateInterval;
            World.Instance.Reference.Tick = this;
        }

        void Update()
        {
            // TODO: Call building update here
            if (Time.time > LastBuildingUpdate + BuildingUpdateInterval)
            {
                PreviousBuildingUpdate = LastBuildingUpdate;
                LastBuildingUpdate = Time.time;
                BuildingUpdate = true;

                if (Time.time > LastPlantUpdate + PlantUpdateInterval)
                {
                    PreviousPlantUpdate = LastPlantUpdate;
                    LastPlantUpdate = Time.time;
                    PlantUpdate = true;
                }
            }
            else
            {
                BuildingUpdate = false;
                PlantUpdate = false;
            }
        }
    }
}