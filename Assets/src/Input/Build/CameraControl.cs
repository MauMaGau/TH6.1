namespace Mars.Input.Build
{
    using UnityEngine;
    using Mars.Camera.Build;

    public class CameraControl : MonoBehaviour
    {
        protected Control CameraController;
        protected float DragSensitivity = 0.05f;


        void Start()
        {
            CameraController = GameObject.Find("BuildCamera").GetComponent<Control>();
        }

        void Update()
        {
            if (Input.GetAxis("KeyboardHorizontal") > 0)
            {
                CameraController.Right();
            }
            if (Input.GetAxis("KeyboardHorizontal") < 0)
            {
                CameraController.Left();
            }
            if (Input.GetAxis("KeyboardVertical") > 0)
            {
                CameraController.Forward();
            }
            if (Input.GetAxis("KeyboardVertical") < 0)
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

            if (Input.GetButton("Mouse2"))
            {
                float vertical = Input.GetAxis("Vertical") * DragSensitivity;
                float horizontal = Input.GetAxis("Horizontal") * DragSensitivity;
                
                CameraController.Forward(vertical);
                CameraController.Left(horizontal);
            }
        }
        
    }
}
