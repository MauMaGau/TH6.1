namespace Mars.Items
{
    using Building;
    using UI;
    using World;
    using System;
    using UnityEngine;
    using System.Collections.Generic;

    public abstract class Item : UI.Selectable, Infoable
    {
        public GameObject GO;

        protected Dictionary<string, string> Info = new Dictionary<string, string>();

        public abstract string GetSpriteSheet();

        public abstract byte GetSpriteSheetValue();

        public abstract string GetName();

        public virtual string GetPrefab()
        {
            return "Prefabs/Items/Item";
        }

        public Item(int posX, int posY)
        {
            GO = Utility.BuildFromPrefab(GetPrefab(), World.Instance.Reference.Items.transform);
            GO.transform.position = new Vector3(posX + 0.5f, posY + 0.5f, -0.004f);

            SpriteRenderer renderer = GO.GetComponent<SpriteRenderer>();
            renderer.sprite = Resources.Load<Sprite>(GetSpriteSheet());

            Info.Add("Name", GetName());

            AddToSelectables();
        }

        public void Dropped()
        {
            GO.transform.SetParent(World.Instance.Reference.Items.transform);
        }

        // Selectable
        public void AddToSelectables()
        {
            World.Instance.Reference.AddSelectable(GO.transform.position, this);
        }

        public Building GetBuilding()
        {
            return null;
        }

        public void Select()
        {
            World.Instance.Reference.SelectItem.SelectItem(this);
        }

        // Infoable
        public Dictionary<string, string> GetInfo()
        {
            return Info;
        }
    }
}
