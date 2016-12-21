namespace Mars.UI.Build
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;
    using Input.Build;
    using Building;
    using Input;
    public class FieldPanel : AbstractPanel
    {
        protected World World;
        protected SelectItem Input;
        protected bool UIOn;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            Input = GameObject.Find("Manager").transform.Find("Input").transform.Find("Build").GetComponent<SelectItem>();

            UIOn = false;

            AddButton("Life Support", new Vector3(0, 60, 0), transform, FieldClick);

        }

        protected void FieldClick()
        {
            if (!UIOn)
            {
                UIOn = true;

                Input.SetFieldInfoActive(true);
            }
            else
            {
                UIOn = false;

                Input.SetFieldInfoActive(false);
            }
        }
    }
}