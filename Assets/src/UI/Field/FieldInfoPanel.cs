namespace Mars.UI.Panels
{
    using Mars.World;
    using UnityEngine;
    using System;
    using Input.Build;
    using UnityEngine.UI;
    using System.Collections.Generic;
    public class FieldInfoPanel : AbstractPanel
    {
        protected World World;
        protected Dictionary<ResourceType, Text> Labels = new Dictionary<ResourceType, Text>();
        protected Dictionary<ResourceType, Text> Amounts = new Dictionary<ResourceType, Text>();
        protected GameObject AmountPrefab;
        protected GameObject LabelPrefab;

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }

        public void SetInfo(Field field)
        {
            if (field == null)
            {
                foreach (Text label in Labels.Values)
                {
                    Destroy(label.gameObject);
                }

                foreach (Text amount in Amounts.Values)
                {
                    Destroy(amount.gameObject);
                }

                Labels.Clear();
                Amounts.Clear();

                return;
            }

            foreach (KeyValuePair<ResourceType, float> kv in field.ValuesPerSquare)
            {
                if (!Labels.ContainsKey(kv.Key))
                {
                    GameObject label = Instantiate(LabelPrefab, transform, false) as GameObject;
                    label.transform.localPosition = new Vector3(0, 0, 0);
                    label.transform.localScale = new Vector3(1, 1, 1);

                    GameObject amount = Instantiate(AmountPrefab, transform, false) as GameObject;
                    amount.transform.localPosition = new Vector3(0, 0, 0);
                    amount.transform.localScale = new Vector3(1, 1, 1);

                    Labels.Add(kv.Key, label.GetComponent<Text>());

                    Amounts.Add(kv.Key, amount.GetComponent<Text>());

                    Labels[kv.Key].text = kv.Key.ToString();
                }

                if (kv.Key == ResourceType.pressure)
                {
                    Amounts[kv.Key].text = kv.Value > 0 ? Math.Round(field.ValuePercent(kv.Key), 2).ToString() : "0";

                    if (kv.Value < 1 || kv.Value > 2)
                    {
                        Amounts[kv.Key].color = Color.red;
                    }
                    else
                    {
                        Amounts[kv.Key].color = Color.green;
                    }
                }
                else if (kv.Value > 0)
                {
                    Amounts[kv.Key].text = Math.Round(field.ValuePercent(kv.Key), 2).ToString() + "%";
                }

                if (kv.Key == ResourceType.oxygen)
                {
                    if (field.ValuePercent(kv.Key) < 10 || field.ValuePercent(kv.Key) > 30)
                    {
                        Amounts[kv.Key].color = Color.red;
                    }
                    else
                    {
                        Amounts[kv.Key].color = Color.green;
                    }
                }
            }
        }

        protected void Awake()
        {
            LabelPrefab = Resources.Load("Prefabs/UI/Elements/DisplayValueLabel") as GameObject;
            AmountPrefab = Resources.Load("Prefabs/UI/Elements/DisplayValue") as GameObject;
        }
    }
}