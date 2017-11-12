namespace Mars.Input.Global
{
    using UnityEngine;
    using Mars.World;

    public class DebugButtons : MonoBehaviour
    {
        protected bool FieldEnabled = false;
        protected bool RoomEnabled = false;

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
    }
}
