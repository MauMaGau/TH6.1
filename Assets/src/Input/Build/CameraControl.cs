namespace Mars.Input.Build
{
    using UnityEngine;
    using Mars.Camera.Build;

    public class CameraControl : MonoBehaviour
    {
        protected Control CameraController;

        void Start()
        {
            CameraController = GameObject.Find("BuildCamera").GetComponent<Control>();
        }

        void Update()
        {
            if (Input.GetAxis("Horizontal") > 0)
            {
                CameraController.Right();
            }
            if (Input.GetAxis("Horizontal") < 0)
            {
                CameraController.Left();
            }
            if (Input.GetAxis("Vertical") > 0)
            {
                CameraController.Forward();
            }
            if (Input.GetAxis("Vertical") < 0)
            {
                CameraController.Backward();
            }
            if (Input.GetAxis("Zoom") > 0)
            {
                CameraController.ZoomIn();
            }
            if (Input.GetAxis("Zoom") < 0)
            {
                CameraController.ZoomOut();
            }
        }
        
    }
}
