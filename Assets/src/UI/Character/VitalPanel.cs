namespace Mars.UI.Character
{
    using Mars.Character;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using UnityEngine;
    public class VitalPanel
    {
        public GameObject VitalPanelGO;

        protected List<Vital> Vitals = new List<Vital>();

        public VitalPanel(Character character)
        {
            GameObject vitalPanelPrefab = Resources.Load("Prefabs/UI/Character/Vitals/VitalPanel") as GameObject;

            VitalPanelGO = GameObject.Instantiate(vitalPanelPrefab, character.transform) as GameObject;
            VitalPanelGO.transform.localPosition = new Vector3(0.8f, -0.2f, 0);
        }

        public void AddVital(Vital vital)
        {
            Vitals.Add(vital);

            VitalPanelGO.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(1, 0.3f * Vitals.Count);
        }
    }
}