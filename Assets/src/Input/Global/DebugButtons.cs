namespace Mars.Input.Global
{
    using UnityEngine;
    using Mars.World;

    public class DebugButtons : MonoBehaviour
    {
        protected bool FieldEnabled = false;
        protected bool RoomEnabled = false;
        protected bool StorageEnabled = false;

        public void toggleField()
        {
            Debug.Log("Show fields");
            if (FieldEnabled)
            {
                World.Instance.Reference.HighlightField.Off();
                FieldEnabled = false;
            } else
            {
                World.Instance.Reference.HighlightRoom.Off();
                World.Instance.Reference.HighlightField.On();
                RoomEnabled = false;
                FieldEnabled = true;
            }
        }

        public void toggleRoom()
        {
            if (RoomEnabled)
            {
                World.Instance.Reference.HighlightRoom.Off();
                RoomEnabled = false;
            }
            else
            {
                World.Instance.Reference.HighlightField.Off();
                World.Instance.Reference.HighlightRoom.On();
                FieldEnabled = false;
                RoomEnabled = true;
            }
        }

        public void toggleStorage()
        {
            if (StorageEnabled)
            {
                World.Instance.Reference.HighlighStorage.Off();
                StorageEnabled = false;
            } else
            {
                World.Instance.Reference.HighlighStorage.On();
                StorageEnabled = true;
            }
        }
    }
}
