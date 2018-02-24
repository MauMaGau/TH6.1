namespace Mars.UI.Panels
{

    using Mars.Building;
    using UnityEngine;
    using System.Collections;
    using System.Reflection;
    using System.Linq;
    using System.Collections.Generic;
    using System;
    using UnityEngine.UI;
    public class BuildPanel : AbstractPanel
    {

        public List<Type> Buildings = new List<Type>();
        public GameObject BuildingPrefab;
        public GameObject FolderPrefab;
        public List<Type> Disabled = new List<Type>();

        protected GameObject BuildItemPanels;
        protected Dictionary<string, GameObject> Folders = new Dictionary<string, GameObject>();
        protected GameObject CurrentActiveFolder;

        // Use this for initialization
        void Start()
        {
            BuildItemPanels = GameObject.Find("BuildItemsPanel");

            BuildList();
        }

        public void SetActiveFolder(GameObject folder)
        {
            foreach (KeyValuePair<string, GameObject> otherFolder in Folders)
            {
                //otherFolder.Value.transform.Find("BuildButtonPanel").gameObject.SetActive(false);
                otherFolder.Value.GetComponent<BuildFolderButton>().MakeChildrenInactive();
            }

            if (CurrentActiveFolder == folder)
            {
                CurrentActiveFolder = null;

                return;
            }

            folder.GetComponent<BuildFolderButton>().MakeChildrenActive();

            CurrentActiveFolder = folder;
        }

        public void AddDisabled(Type type)
        {
            Disabled.Add(type);
            BuildList();
        }

        protected void BuildList()
        {
            Buildings.Clear();

            for (int i = 0; i < gameObject.transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            var q = from t in Assembly.GetExecutingAssembly().GetTypes()
                    where t.BaseType != null
                    where t.IsSubclassOf(typeof(Building))
                    where !t.IsAbstract
                    select t;
            q.ToList().ForEach(t => Buildings.Add(t));

            foreach (var building in Buildings)
            {
                string[] folders = building.Namespace.Split('.');
                GameObject buildingFolder = gameObject;

                foreach (string folder in folders)
                {
                    if (folder == "Mars" || folder == "Building")
                    {
                        continue;
                    }

                    if (!Folders.ContainsKey(folder))
                    {
                        buildingFolder = Instantiate(FolderPrefab);
                        buildingFolder.transform.SetParent(transform);
                        buildingFolder.transform.localPosition = new Vector3(0, 0, 0);
                        buildingFolder.transform.localScale = new Vector3(1, 1, 1);
                        buildingFolder.transform.Find("DisplayText").GetComponent<Text>().text = folder;

                        Folders.Add(folder, buildingFolder);
                    } else
                    {
                        buildingFolder = Folders[folder];
                    }
                }

                GameObject buildingGO = Instantiate(BuildingPrefab);

                buildingGO.transform.SetParent(buildingFolder.transform.Find("BuildButtonPanel").transform);

                buildingGO.transform.localPosition = new Vector3(0, 0, 0);
                buildingGO.transform.localScale = new Vector3(1, 1, 1);

                string displayText = building.GetField("DisplayText").GetValue(null).ToString();

                buildingGO.transform.Find("DisplayText").GetComponent<Text>().text = displayText;

                BuildingButton buildingPanel = buildingGO.GetComponent<BuildingButton>();

                buildingPanel.BuildingType = building;

                buildingPanel.Disabled = Disabled.IndexOf(building) > -1;

                if (Disabled.IndexOf(building) > -1)
                {
                    buildingGO.transform.GetComponent<Button>().enabled = false;

                    buildingGO.transform.GetComponent<Image>().color = Color.grey;
                }
            }
        }
    }
}