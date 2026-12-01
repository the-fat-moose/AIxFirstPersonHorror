using UnityEngine;

namespace Moose
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerMotor))]
    [RequireComponent(typeof(AudioSource))]
    public class PlayerFootsteps : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioClip[] footstepClips;

        // Time between footsteps for each movement state.
        [Header("Footstep Intervals")]
        [SerializeField] private float walkInterval = 0.5f;
        [SerializeField] private float sprintInterval = 0.3f;
        [SerializeField] private float crouchInterval = 0.75f;

        // Volume of the footsteps heard by the player.
        [Header("Footstep Volume")]
        [SerializeField] private float walkVolume = 0.5f;
        [SerializeField] private float sprintVolume = 0.8f;
        [SerializeField] private float crouchVolume = 0.2f;

        // Loudness multipliers used by the Warden's hearing system.
        // These are independent of the actual audio volume.
        [Header("Noise Loudness")]
        [SerializeField] private float walkLoudness = 0.5f;
        [SerializeField] private float sprintLoudness = 1f;
        [SerializeField] private float crouchLoudness = 0.1f;

        private CharacterController controller;
        private PlayerMotor motor;
        private AudioSource audioSource;

        // Tracks the elapsed time since the last footstep.
        private float footstepTimer;

        private void Start()
        {
            // Retrieve the required components from the player.
            controller = GetComponent<CharacterController>();
            motor = GetComponent<PlayerMotor>();
            audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            // Ignore vertical velocity so falling and jumping do not produce footsteps.
            Vector3 horizontalVelocity = controller.velocity;
            horizontalVelocity.y = 0f;

            // Prevent footsteps while stationary, airborne, or unable to move.
            if (!motor.MovementEnabled || !controller.isGrounded || horizontalVelocity.sqrMagnitude < 0.01f)
            {
                footstepTimer = 0f;
                return;
            }

            // Use walking settings by default.
            float interval = walkInterval;
            float volume = walkVolume;
            float loudness = walkLoudness;

            // Override the default settings based on the player's movement state.
            // Crouching takes priority over sprinting.
            if (motor.IsCrouching)
            {
                interval = crouchInterval;
                volume = crouchVolume;
                loudness = crouchLoudness;
            }
            else if (motor.IsSprinting)
            {
                interval = sprintInterval;
                volume = sprintVolume;
                loudness = sprintLoudness;
            }

            // Accumulate time while the player is moving.
            footstepTimer += Time.deltaTime;

            // Produce a footstep once the movement state's interval has elapsed.
            if (footstepTimer >= interval)
            {
                PlayFootstep(volume, loudness);
                footstepTimer = 0f;
            }
        }

        // Plays an audible footstep and generates a noise event for the Warden.
        private void PlayFootstep(float volume, float loudness)
        {
            // Ensure at least one footstep audio clip has been assigned.
            if (footstepClips != null && footstepClips.Length > 0)
            {
                // Randomly select a footstep clip to reduce repetition.
                AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];

                // Slightly randomize the pitch to make footsteps sound more natural.
                audioSource.pitch = Random.Range(0.9f, 1.1f);

                // Play the selected footstep at the appropriate volume.
                audioSource.PlayOneShot(clip, volume);
            }

            // Register a noise event at the player's current position.
            // The Warden uses the loudness multiplier to determine whether it can hear it.
            if (NoiseManager.Instance != null)
                NoiseManager.Instance.CreateNoise(transform.position, loudness);
        }
    }
}