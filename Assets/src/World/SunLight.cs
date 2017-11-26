namespace Mars.World
{
    using UnityEngine;

    public class SunLight : MonoBehaviour
    {
        protected Light Light;

        public void Start()
        {
            Light = gameObject.GetComponent<Light>();
        }
        
        public void FixedUpdate()
        {
            float time = (float)World.Instance.Reference.Day.GetTimePercentage();

            if (time < 15 || time > 85)
            {
                return;
            }

            if (time < 50)
            {
                Light.intensity = time / 50;
            } else
            {
                Light.intensity = (100 - time) / 50;
            }
        }
    }
}
