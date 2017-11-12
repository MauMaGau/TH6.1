namespace Mars.UI.Elements.DisplayValues
{
    using UnityEngine;
    using UnityEngine.UI;
    using System;
    using System.Collections.Generic;

    public class DisplayValue
    {
        protected GameObject Prefab;
        protected GameObject LabelGO;
        protected GameObject ValueGO;
        protected Transform Parent;

        private Text ValueText;

        public DisplayValue(string label, Transform parent, bool createLabel = true, bool createValue = true)
        {
            Parent = parent;

            if (createLabel)
            {
                SetLabel(label);
            }

            if (createValue)
            {
                SetValue("");
            }
        }

        public virtual void UpdateValue()
        {
            Debug.Log("BASE UPDATE");
        }

        protected virtual void SetLabel(string label)
        {
            Prefab = Resources.Load("Prefabs/UI/Elements/DisplayValueLabel") as GameObject;

            LabelGO = GameObject.Instantiate(Prefab, Parent, false) as GameObject;
            LabelGO.transform.localPosition = new Vector3(0, 0, 0);
            LabelGO.transform.localScale = new Vector3(1, 1, 1);

            LabelGO.GetComponent<Text>().text = label;

        }

        protected virtual Text SetValue(string amount)
        {
            Prefab = Resources.Load("Prefabs/UI/Elements/DisplayValue") as GameObject;
            ValueGO = GameObject.Instantiate(Prefab, Parent, false) as GameObject;
            ValueGO.transform.localPosition = new Vector3(0, 0, 0);
            ValueGO.transform.localScale = new Vector3(1, 1, 1);

            ValueText = ValueGO.GetComponent<Text>();

            return ValueText;
        }

        public virtual void Destroy()
        {
            GameObject.Destroy(ValueGO);
            GameObject.Destroy(LabelGO);
        }
    }
}
