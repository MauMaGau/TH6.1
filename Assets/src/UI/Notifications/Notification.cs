namespace Mars.UI
{
    using Mars.World;
    using UnityEngine;
    using UnityEngine.UI;
    using System.Linq;

    public class Notification
    {
        protected Notifiable Notifiable;
        protected string Message;
        protected GameObject GO;

        public Notification(Notifiable notifiable, string message)
        {
            Notifiable = notifiable;
            Message = message.Replace(":name:", notifiable.GetName());

            // Check a duplicate doesn't already exist
            if (World.Instance.Reference.Notifications.Where(s => s.Message == Message).Where(s => s.Notifiable == Notifiable).FirstOrDefault() != null)
            {
                return;
            }

            // Remove the oldest notification if there's too many
            if (World.Instance.Reference.Notifications.Count() > 4)
            {
                World.Instance.Reference.Notifications[0].Delete();
                World.Instance.Reference.Notifications.RemoveAt(0);
            }

            World.Instance.Reference.Notifications.Add(this);

            GO = Utility.BuildFromPrefab("Prefabs/UI/Notification/Notification", World.Instance.Reference.NotificationsGO.transform);
            
            GO.transform.Find("Text").GetComponent<Text>().text = Message;

            GO.GetComponent<Button>().onClick.AddListener(notifiable.Select);

            // Self destruct in 10s
            Delete(10f);
        }

        public void Delete(float delay = 0f)
        {
            GameObject.Destroy(GO, delay);
        }
    }
}
