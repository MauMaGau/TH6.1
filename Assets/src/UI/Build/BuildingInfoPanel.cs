using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Mars.UI.Build
{
    public class BuildingInfoPanel : MonoBehaviour
    {
        protected GameObject InfoRowPrefab;
        protected List<GameObject> InfoRows = new List<GameObject>();

        public void SetInfo(Dictionary<string, string> info)
        {
            if (InfoRowPrefab == null)
            {
                InfoRowPrefab = Resources.Load("Prefabs/UI/Build/BuildingInfoRow") as GameObject;
            }

            foreach(GameObject oldInfo in InfoRows)
            {
                Destroy(oldInfo);
            }

            InfoRows.Clear();

            foreach (KeyValuePair<string, string> keyVal in info)
            {
                CreateInfoRow(keyVal.Key, keyVal.Value);
            }
        }

        protected GameObject CreateInfoRow(string key, string val)
        {
            GameObject GO = GameObject.Instantiate(InfoRowPrefab, new Vector3(), Quaternion.identity) as GameObject;

            GO.transform.SetParent(transform);
            GO.transform.localScale = new Vector3(1, 1, 1);
            GO.transform.localPosition = new Vector2(0, 0);

            GO.transform.Find("Key").GetComponent<Text>().text = key;
            GO.transform.Find("Val").GetComponent<Text>().text = val;

            InfoRows.Add(GO);

            return GO;
        }
    }
}