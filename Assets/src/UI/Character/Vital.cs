namespace Mars.UI.Character
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    using UnityEngine.UI;
    public class Vital
    {
        protected string Label;
        protected float Value;
        protected GameObject VitalGo;
        protected Image VitalImage;

        public Vital(VitalPanel vitalPanel, string label)
        {
            vitalPanel.AddVital(this);

            Label = label;

            GameObject vitalPrefab = Resources.Load("Prefabs/UI/Character/Vitals/Vital") as GameObject;

            VitalGo = GameObject.Instantiate(vitalPrefab, vitalPanel.VitalPanelGO.transform) as GameObject;

            VitalGo.transform.localPosition = new Vector3(0, 0, 0);

            VitalImage = VitalGo.transform.Find("Bar").GetComponent<Image>();

            VitalGo.transform.Find("Label").GetComponent<Text>().text = label;
        }

        public void Update(float value)
        {
            Value = value;
            VitalImage.fillAmount = value / 100;

            if (value < 25)
            {
                VitalImage.color = Color.red;
            } else if (value < 50)
            {
                VitalImage.color = Color.yellow;
            }
            else
            {
                VitalImage.color = Color.green;
            }
        }
    }
}