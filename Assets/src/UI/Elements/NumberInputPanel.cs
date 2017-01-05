namespace Mars.UI.Elements
{
    using Building.Interfaces;
    using UnityEngine;
    using UnityEngine.UI;
    public class NumberInputPanel : MonoBehaviour
    {
        protected Button Submit;
        protected Button Cancel;
        protected Slider Slider;
        protected Text Value;
        protected INumberSettable NumberSettable;

        public void Update()
        {
            float value = Mathf.Round(Slider.value * 100) / 100;

            Value.text = value.ToString();
        }

        public void SetupSlider(INumberSettable numberSettable, float min, float max, float current)
        {
            NumberSettable = numberSettable;

            Submit = transform.Find("Submit").GetComponent<Button>();
            Cancel = transform.Find("Cancel").GetComponent<Button>();
            Slider = transform.Find("Slider").GetComponent<Slider>();
            Value = transform.Find("Value").GetComponent<Text>();

            Submit.onClick.AddListener(DoSubmit);
            Cancel.onClick.AddListener(DoCancel);

            Slider.minValue = min;
            Slider.maxValue = max;
            Slider.value = current;
        }

        public void DoSubmit()
        {
            NumberSettable.SetNumber("", Mathf.Round(Slider.value * 100) / 100);
        }
        
        public void DoCancel()
        {
            Remove();
        }

        public void Remove()
        {
            GameObject.Destroy(gameObject);
        }
    }
}
