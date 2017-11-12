namespace Mars.Input.Global
{
    using UnityEngine;
    using System.Collections.Generic;
    using Mars.World;
    using Mars.UI.Elements;
    using Mars.UI.Elements.DisplayValues;

    public class HighlightField : MonoBehaviour
    {
        protected bool Enabled = false;

        protected Field Field;
        protected Mars.UI.Helper.HighlightArea Area;
        protected KeyValueTable FieldInfoTable;
        protected List<PercentageDisplayValue> FieldInfoValues;

        public void On()
        {
            Enabled = true;
        }

        public void Off()
        {
            Enabled = false;
        }

        void Start()
        {
            World.Instance.Reference.HighlightField = this;
        }

        void Update()
        {
            if (!Enabled)
            {
                return;
            }

            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity);

            if (hit.collider != null)
            {
                if (hit.collider.transform.gameObject.layer == World.TerrainLayer)
                {
                    Field field = World.Instance.GetField((int)hit.point.x, (int)hit.point.y);

                    if (field != null && (Area == null || (Area != null && field != Field)))
                    {
                        Destroy();

                        Field = field;

                        Area = new Mars.UI.Helper.HighlightArea(field.Members, field.Boundary);

                        FieldInfoTable = CreateFieldInfo(field);
                    }
                    else if (Area != null && field != Field)
                    {
                        Destroy();
                    }
                }
            } else
            {
                if (Area != null)
                {
                    Area.Destroy();
                }

                Destroy();
            }

            if (FieldInfoTable != null)
            {
                foreach (PercentageDisplayValue displayValue in FieldInfoValues)
                {
                    displayValue.UpdateValue();
                }
            }
        }

        public void Enable()
        {
            Enabled = true;
        }

        public void Disable()
        {
            Enabled = false;
        }

        protected KeyValueTable CreateFieldInfo(Field field)
        {
            FieldInfoValues = new List<PercentageDisplayValue>();

            KeyValueTable fieldInfoTable = new KeyValueTable();

            fieldInfoTable.AddDisplayValue(new DisplayValue(Field.ID.ToString(), fieldInfoTable.GO.transform));

            foreach (KeyValuePair<ResourceType, float> kv in field.ValuesPerSquare)
            {
                PercentageDisplayValue displayValue = new PercentageDisplayValue(kv.Key.ToString(), fieldInfoTable.GO.transform, () => field.ValuePercent(kv.Key));

                FieldInfoValues.Add(displayValue);

                fieldInfoTable.AddDisplayValue(displayValue);

                //if (kv.Key == ResourceType.pressure)
                //{
                //    Amounts[kv.Key].text = kv.Value > 0 ? Math.Round(field.ValuePercent(kv.Key), 2).ToString() : "0";

                //    if (kv.Value < 1 || kv.Value > 2)
                //    {
                //        Amounts[kv.Key].color = Color.red;
                //    }
                //    else
                //    {
                //        Amounts[kv.Key].color = Color.green;
                //    }
                //}
                //else if (kv.Value > 0)
                //{
                //    Amounts[kv.Key].text = Math.Round(field.ValuePercent(kv.Key), 2).ToString() + "%";
                //}

                //if (kv.Key == ResourceType.oxygen)
                //{
                //    if (field.ValuePercent(kv.Key) < 10 || field.ValuePercent(kv.Key) > 30)
                //    {
                //        Amounts[kv.Key].color = Color.red;
                //    }
                //    else
                //    {
                //        Amounts[kv.Key].color = Color.green;
                //    }
                //}
            }

            return fieldInfoTable;
        }

        protected void Destroy()
        {
            if (FieldInfoTable != null)
            {
                FieldInfoTable.Destroy();
            }

            if (Area != null)
            {
                Area.Destroy();
            }

            Field = null;
            FieldInfoTable = null;
            FieldInfoValues = null;
        }
    }
}
