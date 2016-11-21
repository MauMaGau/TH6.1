namespace Mars.UI
{
    using UnityEngine;
    using System.Collections;

    public class Placeholder : MonoBehaviour
    {

        public bool IsBlocked;

        private SpriteRenderer SpriteRenderer;
        private Sprite Texture;
        private Sprite TextureBlocked;

        protected void Awake()
        {
            SpriteRenderer = GetComponent<SpriteRenderer>() as SpriteRenderer;
            Texture = Resources.Load<Sprite>("Sprites/placeholder");
            TextureBlocked = Resources.Load<Sprite>("Sprites/placeholderBlocked");
        }

        public void Block()
        {
            SpriteRenderer.sprite = TextureBlocked;
        }

        public void UnBlock()
        {
            SpriteRenderer.sprite = Texture;
        }
    }
}
