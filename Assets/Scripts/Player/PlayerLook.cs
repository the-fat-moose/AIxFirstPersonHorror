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

        // receive inputs from InputManager.cs and apply them to the camera rotation
        public void ProcessLook(Vector2 input)
        {
            float mouseX = input.x;
            float mouseY = input.y;

            // calculate camera rotation
            xRotation -= (mouseY * Time.deltaTime) * ySensitivity;
            xRotation = Mathf.Clamp(xRotation, -80, 80);

            // apply this to the camera transform
            cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            // rotate the player to look left and right
            transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * xSensitivity);
        }
    }
}