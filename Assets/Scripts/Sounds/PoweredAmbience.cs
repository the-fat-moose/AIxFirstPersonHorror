using UnityEngine;

namespace Moose
{
    [RequireComponent(typeof(AudioSource))]
    public class PoweredAmbience : MonoBehaviour
    {
        private AudioSource audioSource;
        private FacilityPower facilityPower;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            facilityPower = FacilityPower.Instance;

            // Ensure the ambient audio loops and does not play without power.
            audioSource.loop = true;
            audioSource.Stop();

            if (facilityPower == null)
                return;

            // Subscribe to the facility power restoration event.
            facilityPower.OnPowerRestored += StartAmbience;

            // Handle cases where power has already been restored.
            if (facilityPower.HasPower)
                StartAmbience();
        }

        // Begin playing the ambient audio when power is restored.
        private void StartAmbience()
        {
            if (audioSource.clip != null && !audioSource.isPlaying)
                audioSource.Play();
        }

        private void OnDestroy()
        {
            // Unsubscribe from the event when this object is destroyed.
            if (facilityPower != null)
                facilityPower.OnPowerRestored -= StartAmbience;
        }
    }
}