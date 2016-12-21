namespace Mars.UI.Build
{
    using Mars.World;
    using UnityEngine;
    using System.Collections;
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

            foreach (KeyValuePair<ResourceType, byte> kv in field.Values)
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

                Amounts[kv.Key].text = kv.Value.ToString();
            }
        }

        protected void Awake()
        {
            LabelPrefab = Resources.Load("Prefabs/UI/Field/ResourceLabel") as GameObject;
            AmountPrefab = Resources.Load("Prefabs/UI/Field/ResourceAmount") as GameObject;
        }
    }
}