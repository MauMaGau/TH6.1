namespace Mars.Input.Global
{
    using Mars.Building.Storage;
    using Mars.World;
    using UnityEngine;

    public class HighlightStorage : MonoBehaviour
    {
        protected bool Enabled = false;

        public void On()
        {
            Enabled = true;
        }

        public void Off()
        {
            Enabled = false;

            foreach (Storage storage in World.Instance.Storages)
            {
                storage.DestroyUIOVerlay();
            }
        }

        void Start()
        {
            World.Instance.Reference.HighlighStorage = this;
        }

        public void Update()
        {
            if (!Enabled)
            {
                return;
            }
            
            foreach (Storage storage in World.Instance.Storages)
            {
                storage.UpdateUIOverlay();
            }
        }
    }
}
