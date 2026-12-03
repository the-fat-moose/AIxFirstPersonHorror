using UnityEngine;

namespace Moose
{
    public class PlayerFlashlight : MonoBehaviour
    {
        [Header("Flashlight")]
        [SerializeField] private Light flashlight;
        [SerializeField] private bool startsEnabled = false;

        private void Awake()
        {
            // Set the initial flashlight state.
            if (flashlight != null)
                flashlight.enabled = startsEnabled;
        }

        public void ToggleFlashlight()
        {
            // Prevent flashlight interaction while paused or after game over.
            if (Time.timeScale == 0f || (GameManager.Instance != null && GameManager.Instance.GameOver))
                return;

            // Toggle the flashlight between on and off.
            if (flashlight != null)
                flashlight.enabled = !flashlight.enabled;
        }
    }
}