namespace Mars.UI.Elements.DisplayValues
{
    using UnityEngine;
    using UnityEngine.UI;
    using System;
    using System.Collections.Generic;

    public class PercentageDisplayValue : DisplayValue
    {
        protected Func<float> Amount;
        private Text ValueText;

        public PercentageDisplayValue(string label, Transform parent, Func<float> getAmount) : base(label, parent, true, false)
        {
            Amount = getAmount;
            
            ValueText = SetValue(Math.Round(Amount(), 2) + "%");
        }

        public override void UpdateValue()
        {
            ValueText.text = Math.Round(Amount(), 2) + "%";
        }
    }
}
