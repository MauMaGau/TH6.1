namespace Mars.Building.Test
{
    using UnityEngine;
    using Item.Wearable;

    public class Character : Building
    {
        public static new string DisplayText = "Character";
        public static new bool IsMultiPlaceable { get { return false; } }

        // Use this for initialization
        public Character(int x, int y) : base(x, y, DisplayText)
        {
            RequireBuilding = false;
        }

        public override void SetTileValues()
        {
            ValueMap = new byte[1, 1] {
                {0}
            };

            SpriteValueMap = new byte[1, 1] {
                {0}
            };
        }

        public override void Built()
        {
            GameObject prefab = Resources.Load("Prefabs/Character/Character") as GameObject;
            GameObject.Instantiate(prefab, new Vector3(PosX, PosY, 0), Quaternion.identity);

            Airtank airtank = new Airtank();
            airtank.PosX = PosX;
            airtank.PosY = PosY;

            airtank.Doff(PosX, PosY);

            base.Built();
        }
    }
}