namespace Mars.UI.Character
{
    using UnityEngine;
    using UnityEngine.UI;

    public class Vital
    {
        protected GameObject GO;
        protected float Value;
        protected Image VitalImage;

        public Vital(string label)
        {
            CharacterPanel CharacterPanel = GameObject.Find("Canvas").GetComponent<UICanvas>().CharacterPanel;

            GO = CharacterPanel.AddVital(label, this);

            VitalImage = GO.transform.Find("Bar").GetComponent<Image>();
        }

        public void Update(float value)
        {
            if (GO == null || GO.activeSelf == false)
            {
                return;
            }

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

        public void Remove()
        {
            GameObject.Destroy(GO);
        }
    }
}