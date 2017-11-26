namespace Mars.UI
{
    using UnityEngine;

    public interface Notifiable
    {
        Vector2 GetPos();

        string GetName();

        void Select();
    }
}
