namespace Mars.Input.Global
{
    using Mars.Input.Build;
    using Mars.World;
    using UnityEngine;
    using System.Collections;
    using UnityEngine.UI;
    using System.Collections.Generic;
    using System.IO;
    public class Escape : MonoBehaviour {

        public GameObject EscapeMenuPrefab;
        public GameObject EscapeMenu;
        protected World World;
        protected Placement Placement;
        protected bool IsOpen;

        // Use this for initialization
        void Start() {
            Placement = GameObject.Find("Manager").transform.Find("Input").transform.Find("Build").GetComponent<Placement>();
            World = GameObject.Find("Mars").GetComponent<World>();
        }

        // Update is called once per frame
        void Update() {
            if (Input.GetButtonDown("Cancel") && Placement.PlacingBuildingType == null && ! Placement.JustCancelled)
            {
                if (!IsOpen)
                {
                    IsOpen = true;

                    EscapeMenu = GameObject.Instantiate(EscapeMenuPrefab, new Vector3(0, 0, 0), Quaternion.identity) as GameObject;

                    EscapeMenu.transform.SetParent(GameObject.Find("Canvas").transform, false);

                    GameObject.Find("Save").transform.GetComponent<Button>().onClick.AddListener(Save);
                    GameObject.Find("New Game").transform.GetComponent<Button>().onClick.AddListener(New);
                    GameObject.Find("Exit").transform.GetComponent<Button>().onClick.AddListener(Exit);
                    GameObject.Find("Close").transform.GetComponent<Button>().onClick.AddListener(Close);

                    return;
                } else
                {
                    Close();
                }

            }
        }

        protected void Save()
        {
            foreach(KeyValuePair<Vector2, Chunk> chunk in World.LoadedChunks)
            {
                chunk.Value.Save();
            }

            Close();
        }

        protected void New()
        {
            System.IO.DirectoryInfo di = new DirectoryInfo(Application.persistentDataPath);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }

            foreach (KeyValuePair<Vector2, Chunk> chunk in World.LoadedChunks)
            {
                Destroy(chunk.Value.gameObject);
            }

            World.Awake();

            Close();
        }

        protected void Exit()
        {
            Application.Quit();
        }

        protected void Close()
        {
            IsOpen = false;

            Destroy(EscapeMenu);
        }
    }
}