using UnityEngine;
using System.Collections;

public class Tick : MonoBehaviour {

    public bool BuildingUpdate;
    protected float LastBuildingUpdate;
    protected float BuildingUpdateInterval = 0.5f;

    public float CurrentBuildingTick()
    {
        return LastBuildingUpdate;
    }

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
        // TODO: Call building update here
        if (Time.time > LastBuildingUpdate + BuildingUpdateInterval)
        {
            LastBuildingUpdate = Time.time;
            BuildingUpdate = true;
        }
        else
        {
            BuildingUpdate = false;
        }
    }
}
