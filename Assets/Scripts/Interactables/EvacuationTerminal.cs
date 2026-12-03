using UnityEngine;
using System.Collections;

namespace Moose
{
    public class EvacuationTerminal : Interactable
    {
        [Header("Repair")]
        [SerializeField] private string requiredItemID = "EvacuationComponent";

        [Header("Objective")]
        [SerializeField] private bool completesObjective;
        [SerializeField] private string objectiveID;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip repairClip;
        [SerializeField] private AudioClip activationClip;
        [SerializeField] private AudioClip failedClip;

        [Header("Noise Loudness")]
        [SerializeField] private float activationLoudness = 0.8f;

        private bool systemActivated;

        public bool SystemActivated => systemActivated;

        private void Start()
        {
            UpdatePrompt();
        }

        protected override void Interact()
        {
            if (systemActivated)
                return;

            // Facility must have power first.
            if (FacilityPower.Instance == null || !FacilityPower.Instance.HasPower)
            {
                promptMessage = "No Power";

                // Play the failed interaction sound.
                if (audioSource != null && failedClip != null)
                    audioSource.PlayOneShot(failedClip);

                return;
            }

            PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();

            if (inventory == null)
                return;

            // Player has power, but still needs the repair component.
            if (!inventory.HasItem(requiredItemID))
            {
                promptMessage = "Evacuation System Requires Repair";

                // Play the failed interaction sound.
                if (audioSource != null && failedClip != null)
                    audioSource.PlayOneShot(failedClip);

                return;
            }

            // Install the component.
            inventory.RemoveItem(requiredItemID);

            systemActivated = true;

            // Play the repair and activation sounds.
            StartCoroutine(PlayTerminalAudio());

            // Complete the evacuation terminal repair objective.
            if (completesObjective && ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.CompleteObjective(objectiveID);
            }

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (systemActivated)
            {
                promptMessage = "Evacuation System Online";
            }
            else
            {
                promptMessage = "Activate Evacuation System";
            }
        }

        // Plays the repair sound before playing the successful activation sound.
        private IEnumerator PlayTerminalAudio()
        {
            // Generate a noise event for the Warden.
            if (NoiseManager.Instance != null)
                NoiseManager.Instance.CreateNoise(transform.position, activationLoudness);

            if (audioSource == null)
                yield break;

            // Play the component installation sound.
            if (repairClip != null)
            {
                audioSource.PlayOneShot(repairClip);

                // Wait for the repair sound to finish.
                yield return new WaitForSeconds(repairClip.length);
            }

            // Play the successful system activation sound.
            if (activationClip != null)
                audioSource.PlayOneShot(activationClip);
        }
    }
}