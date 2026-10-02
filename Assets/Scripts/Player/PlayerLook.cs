using UnityEngine;

namespace Moose {
    public class PlayerLook : MonoBehaviour
    {
        [Header("Camera Reference")]
        public Camera cam;

        private float xRotation = 0f;

        [Header("Camera Sensitivity")]
        public float xSensitivity = 30f;
        public float ySensitivity = 30f;

        private float yRotation = 0f;

        // hiding spot clamping
        private bool lookClamped = false;
        private float minClampX;
        private float maxClampX;
        private float minClampY;
        private float maxClampY;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // receive inputs from InputManager.cs and apply them to the camera rotation
        public void ProcessLook(Vector2 input)
        {
            float mouseX = input.x;
            float mouseY = input.y;

            // calculate camera rotation
            xRotation -= mouseY * ySensitivity * Time.deltaTime;
            yRotation += mouseX * xSensitivity * Time.deltaTime;

            if (lookClamped)
            {
                xRotation = Mathf.Clamp(xRotation, minClampX, maxClampX);

                yRotation = Mathf.Clamp(yRotation, minClampY, maxClampY);
            }
            else
            {
                xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            }

            // apply this to the camera transform
            cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            // rotate the player to look left and right
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
        }

        public void ClampLook(float horizontalLimit, float verticalLimit)
        {
            // Start the clamp from the player's current hiding orientation.
            yRotation = transform.eulerAngles.y;

            if (yRotation > 180f)
                yRotation -= 360f;

            xRotation = 0f;

            minClampY = yRotation - horizontalLimit;
            maxClampY = yRotation + horizontalLimit;

            minClampX = -verticalLimit;
            maxClampX = verticalLimit;

            lookClamped = true;
        }

        public void RemoveLookClamp()
        {
            lookClamped = false;

            // Synchronize our stored rotation with the player's actual rotation.
            yRotation = transform.eulerAngles.y;

            if (yRotation > 180f)
                yRotation -= 360f;
        }
    }
}