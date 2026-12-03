using UnityEngine;
using System.Collections;

namespace Moose
{
    public class Generator : Interactable
    {
        [Header("Generator")]
        [SerializeField] private string requiredItemID = "Fuel";

        [Header("Objective")]
        [SerializeField] private bool completesObjective;
        [SerializeField] private string objectiveID;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip startupClip;
        [SerializeField] private AudioClip runningClip;
        [SerializeField] private AudioClip failedClip;

        [Header("Noise Loudness")]
        [SerializeField] private float startupLoudness = 1.5f;

        private bool activated;

        private void Start()
        {
            UpdatePrompt();
        }

        protected override void Interact()
        {
            if (activated)
                return;

            PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();

            if (inventory == null)
                return;

            // Prevent activation if the player does not have fuel.
            if (!inventory.HasItem(requiredItemID))
            {
                promptMessage = "Generator requires Fuel";

                // Play the failed interaction sound.
                if (audioSource != null && failedClip != null)
                    audioSource.PlayOneShot(failedClip);

                return;
            }

            // Install the Fuel Cell into the generator.
            inventory.RemoveItem(requiredItemID);

            activated = true;

            // Begin generator audio and alert the Warden.
            StartCoroutine(PlayGeneratorAudio());

            // Restore power throughout the facility.
            if (FacilityPower.Instance != null)
            {
                FacilityPower.Instance.TurnOnPower();
            }

            // Complete the power restoration objective.
            if (completesObjective && ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.CompleteObjective(objectiveID);
            }

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (activated)
            {
                promptMessage = "Generator Online";
            }
            else
            {
                promptMessage = "Activate Generator";
            }
        }

        // Plays the generator startup sound before transitioning to continuous running audio.
        private IEnumerator PlayGeneratorAudio()
        {
            // Generate a noise event when the generator starts.
            if (NoiseManager.Instance != null)
                NoiseManager.Instance.CreateNoise(transform.position, startupLoudness);

            if (audioSource == null)
                yield break;

            // Play the generator startup sound.
            if (startupClip != null)
            {
                audioSource.PlayOneShot(startupClip);

                // Wait for the startup sound to finish.
                yield return new WaitForSeconds(startupClip.length);
            }

            // Begin looping the generator running sound.
            if (runningClip != null)
            {
                audioSource.clip = runningClip;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
    }
}