namespace Mars.Building.Action
{
    using Interfaces;
    using Storage;
    using System;
    using System.Reflection;
    using UI.Elements;
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.UI;
    using World;

    public class Number : BuildingAction, INumberSettable
    {
        protected GameObject NumberPrefab;
        protected INumberSettable NumberSetter;
        protected NumberInputPanel NumberInput;
        protected UnityAction Callback;
        protected Text ButtonText;

        public Number(String key, INumberSettable numberSetter, Button button) : base(key, button)
        {
            DisplayText = String.Join(" ", key.Split('_'));

            ButtonText = Button.transform.Find("Text").GetComponent<Text>();

            NumberSetter = numberSetter;

            NumberPrefab = Resources.Load("Prefabs/UI/Build/NumberInputPanel") as GameObject;
        }

        public override void OnClick()
        {
            // Open input dialog
            OpenInput();

            base.OnClick();
        }

        public override void Update()
        {
            if (Button == null)
            {
                return;
            }

            ButtonText.text = DisplayText + " (" + NumberSetter.GetNumber(Key).ToString() + ")";

            base.Update();
        }

        protected void OpenInput()
        {
            GameObject numberGO = GameObject.Instantiate(NumberPrefab, GameObject.Find("Canvas").transform, false) as GameObject;
            numberGO.transform.localPosition = new Vector2(0, 0);
            numberGO.transform.localScale = new Vector3(1, 1, 1);

            NumberInput = numberGO.GetComponent<NumberInputPanel>();

            NumberInput.SetupSlider(this, 0, 100, GetNumber(Key));
        }

        public void SetNumber(string key, float value)
        {
            NumberSetter.SetNumber(Key, value);

            NumberInput.Remove();
        }

        public float GetNumber(string key)
        {
            return NumberSetter.GetNumber(key);
        }
    }
}
