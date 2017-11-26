namespace Mars.UI.Build
{
    using Mars.World;
    using UnityEngine;
    using Input.Global;

    public class FieldPanel : AbstractPanel
    {
        protected World World;
        protected SelectItem Input;
        protected bool UIOn;

        // Use this for initialization
        void Start()
        {
            World = GameObject.Find("Mars").GetComponent<World>();
            Input = World.Instance.Reference.SelectItem;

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