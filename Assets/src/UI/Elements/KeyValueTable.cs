namespace Mars.UI.Elements
{
    using UnityEngine;
    using UnityEngine.UI;
    using System.Collections.Generic;
    using Mars.UI.Elements.DisplayValues;

    public class KeyValueTable
    {
        public GameObject GO;

        protected List<DisplayValue> DisplayValues = new List<DisplayValue>();

        public KeyValueTable()
        {
            GameObject Prefab = Resources.Load("Prefabs/UI/Elements/KeyValueTable") as GameObject;
            GO = GameObject.Instantiate(Prefab, GameObject.Find("InfoPanelParent").transform);
        }

        public void AddDisplayValue(DisplayValue displayValue)
        {
            DisplayValues.Add(displayValue);
        }

        public void Destroy()
        {
            foreach (DisplayValue displayValue in DisplayValues)
            {
                displayValue.Destroy();
            }

            GameObject.Destroy(GO);
        }
    }
}
