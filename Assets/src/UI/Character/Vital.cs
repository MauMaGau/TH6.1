namespace Mars.UI.Character
{
    using Mars.Character.Stat;
    using UnityEngine;
    using UnityEngine.UI;

    public class Vital
    {
        public GameObject GO;
        protected AStat Stat;
        protected float Value;
        protected Image VitalImage;

        public Vital(AStat stat, GameObject go)
        {
            CharacterPanel CharacterPanel = GameObject.Find("Canvas").transform.Find("CharacterPanel").GetComponent<CharacterPanel>();

            Stat = stat;

            GO = go;

            VitalImage = GO.transform.Find("Bar").GetComponent<Image>();
        }

        public void Update()
        {
            if (GO == null || GO.activeSelf == false)
            {
                return;
            }

            Value = Stat.Value;
            VitalImage.fillAmount = Value / 100;

            if (Value < 25)
            {
                VitalImage.color = Color.red;
            } else if (Value < 50)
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