using UnityEngine;
using System.Collections;
using UnityEditor;
using Mars.World;
using System.Collections.Generic;

public class Debugger : MonoBehaviour {

    protected World World;

	// Use this for initialization
	void Start () {
        World = GameObject.Find("Mars").GetComponent<World>();
	}
	
	// Update is called once per frame
	void Update () {
	
	}

}
