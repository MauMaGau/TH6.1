namespace Mars.UI.Panels
{
    using UnityEngine;
    using System.Collections;
    using UnityEngine.UI;
    public class BuildFolderButton : MonoBehaviour
    {
        protected BuildPanel BuildPanel;
        protected GameObject BuildItemsPanel;
        protected GameObject BuildButtonPanel;

        // Use this for initialization
        void Start()
        {
            BuildPanel = GameObject.Find("BuildPanel").GetComponent<BuildPanel>();
            BuildItemsPanel = GameObject.Find("BuildItemsPanel");
            BuildButtonPanel = transform.Find("BuildButtonPanel").gameObject;

            BuildButtonPanel.transform.SetParent(BuildItemsPanel.transform);

            gameObject.GetComponent<Button>().onClick.AddListener(FolderClick);

        }

        public void MakeChildrenActive()
        {
            BuildButtonPanel.SetActive(true);
        }

        public void MakeChildrenInactive()
        {
            BuildButtonPanel.SetActive(false);
        }

        protected void FolderClick()
        {
            BuildPanel.SetActiveFolder(gameObject);
        }
    }
}