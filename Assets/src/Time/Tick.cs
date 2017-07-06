using UnityEngine;
using System.Collections;

public class Tick : MonoBehaviour {

    public bool BuildingUpdate;
    protected float LastBuildingUpdate;
    protected float PreviousBuildingUpdate;
    protected float BuildingUpdateInterval = 0.5f;

    public float CurrentBuildingTick()
    {
        return LastBuildingUpdate;
    }

    public float PreviousLastBuildingUpdate()
    {
        return PreviousBuildingUpdate;
    }

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
        // TODO: Call building update here
        if (Time.time > LastBuildingUpdate + BuildingUpdateInterval)
        {
            PreviousBuildingUpdate = LastBuildingUpdate;
            LastBuildingUpdate = Time.time;
            BuildingUpdate = true;
        }
        else
        {
            BuildingUpdate = false;
        }
    }
}
