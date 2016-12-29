namespace Mars.UI
{
    using UnityEngine;
    using System.Collections;
    using UnityEngine.UI;
    using UnityEngine.Events;
    public class AbstractPanel : MonoBehaviour
    {

        protected virtual void SetupListeners() { }

        // Use this for initialization
        void Start()
        {
            SetupListeners();
        }

        // Update is called once per frame
        void Update()
        {

        }

        protected GameObject AddButton(string text, Vector3 localPos, Transform parent, UnityAction clickListener)
        {
            GameObject btnPrefab = Resources.Load("Prefabs/UI/Global/Button") as GameObject;

            GameObject btnGO = Instantiate(btnPrefab);

            btnGO.transform.SetParent(parent);

            btnGO.transform.Find("DisplayText").GetComponent<Text>().text = text;

            btnGO.transform.localPosition = localPos;
            btnGO.transform.localScale = new Vector3(1, 1, 1);

            btnGO.GetComponent<Button>().onClick.AddListener(clickListener);

            return btnGO;
        }
    }
}