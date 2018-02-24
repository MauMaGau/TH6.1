namespace Mars.Input.Build
{
    using Mars.Building;
    using UnityEngine;
    using System.Collections;
    using UnityEngine.UI;
    using System;
    using System.Reflection;
    public class Placement : MonoBehaviour
    {
        public Type PlacingBuildingType;
        public bool Placing;
        public bool Removing;
        public const int TerrainLayer = 8;
        public bool JustCancelled;
        protected BuildingPlacement BuildingPlacement;


        void Update()
        {
            JustCancelled = false;

            if (PlacingBuildingType != null)
            {
                if (Input.GetButtonDown("Cancel") || Input.GetButtonDown("Mouse2"))
                {
                    SetBuildingType(null);
                    JustCancelled = true;
                    return;
                }

                if (BuildingPlacement == null)
                {
                    AssignPlacement();
                }

                RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (hit && hit.transform.gameObject.layer == TerrainLayer && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    if (!Placing && !Removing)
                    {
                        if (Input.GetButtonDown("Mouse1"))
                        {
                            BuildingPlacement.PlaceDown(hit.point);
                            Placing = true;
                        }

                        if (Input.GetButtonDown("Mouse2"))
                        {
                            BuildingPlacement.PlaceDown(hit.point);
                            Removing = true;
                        }
                    }
                    

                    if (Placing)
                    {
                        BuildingPlacement.Placing(hit.point);

                        // Cancel
                        if (Input.GetButtonDown("Mouse2"))
                        {
                            BuildingPlacement.PlaceCancel();
                            Placing = false;
                            return;
                        }

                        if (Input.GetButtonUp("Mouse1"))
                        {
                            BuildingPlacement.PlaceUp(hit.point);
                            Placing = false;
                        }
                    } else if (Removing)
                    {
                        BuildingPlacement.Placing(hit.point);
                        // Cancel
                        if (Input.GetButtonDown("Mouse1"))
                        {
                            BuildingPlacement.PlaceCancel();
                            Removing = false;
                            return;
                        }

                        if (Input.GetButtonUp("Mouse2"))
                        {
                            BuildingPlacement.RemoveUp(hit.point);
                            Removing = false;
                        }
                    } else
                    {
                        BuildingPlacement.Choosing(new Vector3((int)hit.point.x + 0.5f, (int)hit.point.y + 0.5f));
                    }
                }
            }
        }

        public void SetBuildingType(Type buildingType)
        {
            Placing = false;
            Removing = false;
            if (BuildingPlacement != null)
            {
                BuildingPlacement.PlaceCancel();
            }
            PlacingBuildingType = buildingType;
            BuildingPlacement = null;

        }

        protected void AssignPlacement()
        {
            // Error here? Ensure building has a IsMultiPlaceable public static boolean
            if ((Boolean)PlacingBuildingType.GetProperty("IsMultiPlaceable", BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).GetValue(null, null) == true)
            {
                BuildingPlacement = new MultiBuildingPlacement(PlacingBuildingType);
            }
            else
            {
                BuildingPlacement = new BuildingPlacement(PlacingBuildingType);
            }
        }
    }
}
