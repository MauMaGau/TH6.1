namespace Mars.UI.Build
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;
    using Input.Build;
    using UnityEngine.UI;
    public class FieldInfoPanel : AbstractPanel
    {
        protected World World;
        protected Text OxygenAmount;
        protected Text PressureAmount;
        protected Text TemperatureAmount;

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }

        public void SetInfo(Field field)
        {
            if (field == null)
            {
                OxygenAmount.text = 0.ToString();
                PressureAmount.text = 0.ToString();
                TemperatureAmount.text = 0.ToString();

                return;
            }

            OxygenAmount.text = field.OxygenValue.ToString();
            PressureAmount.text = field.PressureValue.ToString();
            TemperatureAmount.text = field.TemperatureValue.ToString();
        }

        protected void Awake()
        {
            Debug.Log("start");
            OxygenAmount = transform.Find("OxygenAmount").GetComponent<Text>();
            PressureAmount = transform.Find("PressureAmount").GetComponent<Text>();
            TemperatureAmount = transform.Find("TemperatureAmount").GetComponent<Text>();
        }
    }
}