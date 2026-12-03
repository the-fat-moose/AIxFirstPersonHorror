using UnityEngine;

namespace Moose
{
    [RequireComponent(typeof(WardenStateController))]
    public class WardenStateAudio : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource cueSource;
        [SerializeField] private AudioSource ambienceSource;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip detectionClip;
        [SerializeField] private AudioClip chaseClip;
        [SerializeField] private AudioClip searchClip;

        [Header("Volume")]
        [SerializeField] private float detectionVolume = 0.7f;
        [SerializeField] private float chaseVolume = 0.35f;
        [SerializeField] private float searchVolume = 0.15f;

        private WardenStateController stateController;

        private void Start()
        {
            stateController = GetComponent<WardenStateController>();

            // Subscribe to the Warden's state transition event.
            stateController.OnStateChanged += HandleStateChanged;

            // Apply audio appropriate for the initial state.
            HandleStateChanged(stateController.CurrentState);
        }

        // Update the player's audio feedback whenever the Warden changes states.
        private void HandleStateChanged(WardenState newState)
        {
            switch (newState)
            {
                case WardenState.Chase:

                    // Play a detection sting when the Warden begins chasing.
                    if (cueSource != null && detectionClip != null)
                        cueSource.PlayOneShot(detectionClip, detectionVolume);

                    // Begin looping the chase ambience.
                    PlayAmbience(chaseClip, chaseVolume);
                    break;

                case WardenState.Search:

                    // Replace chase audio with quieter search ambience.
                    PlayAmbience(searchClip, searchVolume);
                    break;

                case WardenState.Patrol:
                case WardenState.Investigate:

                    // Stop tension audio when the player is no longer being pursued.
                    StopAmbience();
                    break;
            }
        }

        // Plays a continuous ambient sound for the current state.
        private void PlayAmbience(AudioClip clip, float volume)
        {
            if (ambienceSource == null)
                return;

            ambienceSource.Stop();

            if (clip == null)
                return;

            ambienceSource.clip = clip;
            ambienceSource.volume = volume;
            ambienceSource.loop = true;
            ambienceSource.Play();
        }

        // Stop the current tension ambience.
        private void StopAmbience()
        {
            if (ambienceSource != null)
                ambienceSource.Stop();
        }

        // Stop all state-related audio when the game ends.
        public void Shutdown()
        {
            if (stateController != null)
                stateController.OnStateChanged -= HandleStateChanged;

            if (cueSource != null)
                cueSource.Stop();

            StopAmbience();

            enabled = false;
        }

        private void OnDestroy()
        {
            // Unsubscribe from the state transition event.
            if (stateController != null)
                stateController.OnStateChanged -= HandleStateChanged;
        }
    }
}