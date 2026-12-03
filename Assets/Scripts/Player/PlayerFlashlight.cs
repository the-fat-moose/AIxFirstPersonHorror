using UnityEngine;

namespace Moose
{
    public class PlayerFlashlight : MonoBehaviour
    {
        [Header("Flashlight")]
        [SerializeField] private Light flashlight;
        [SerializeField] private bool startsEnabled = false;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip toggleClip;
        [SerializeField] private float toggleVolume = 0.5f;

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

            if (flashlight == null)
                return;

            // Toggle the flashlight between on and off.
            flashlight.enabled = !flashlight.enabled;

            // Play the mechanical switch sound.
            if (audioSource != null && toggleClip != null)
                audioSource.PlayOneShot(toggleClip, toggleVolume);
        }
    }
}