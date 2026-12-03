using UnityEngine;

namespace Moose
{
    public class EvacuationTerminal : Interactable
    {
        [Header("Repair")]
        [SerializeField] private string requiredItemID = "EvacuationComponent";

        [Header("Authorization")]
        [SerializeField] private string requiredFlashDriveID = "AuthorizationFlashDrive";

        [Header("Objective")]
        [SerializeField] private bool completesObjective;
        [SerializeField] private string objectiveID;
        [SerializeField] private string authorizationObjectiveID = "AuthorizeEvacuation";

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip repairClip;
        [SerializeField] private AudioClip activationClip;
        [SerializeField] private AudioClip failedClip;

        [Header("Noise Loudness")]
        [SerializeField] private float activationLoudness = 0.8f;

        private bool systemRepaired;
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
                PlayFailedSound();
                return;
            }

            PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();

            if (inventory == null)
                return;

            // Stage 1: Repair the evacuation terminal.
            if (!systemRepaired)
            {
                if (!inventory.HasItem(requiredItemID))
                {
                    promptMessage = "Evacuation System Requires Repair";
                    PlayFailedSound();
                    return;
                }

                inventory.RemoveItem(requiredItemID);

                systemRepaired = true;

                // Play the repair sound and generate a noise event.
                PlayTerminalSound(repairClip);

                // Complete the terminal repair objective.
                if (completesObjective && ObjectiveManager.Instance != null)
                {
                    ObjectiveManager.Instance.CompleteObjective(objectiveID);
                }

                UpdatePrompt();
                return;
            }

            // Stage 2: Authorize evacuation using the flash drive.
            if (!inventory.HasItem(requiredFlashDriveID))
            {
                promptMessage = "Authorization Flash Drive Required";
                PlayFailedSound();
                return;
            }

            inventory.RemoveItem(requiredFlashDriveID);

            systemActivated = true;

            // Play the activation sound and generate a noise event.
            PlayTerminalSound(activationClip);

            // Complete the evacuation authorization objective.
            if (ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.CompleteObjective(authorizationObjectiveID);
            }

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (systemActivated)
            {
                promptMessage = "Evacuation System Online";
            }
            else if (systemRepaired)
            {
                promptMessage = "Authorize Evacuation";
            }
            else
            {
                promptMessage = "Repair Evacuation System";
            }
        }

        // Play a successful interaction sound and alert the Warden.
        private void PlayTerminalSound(AudioClip clip)
        {
            if (NoiseManager.Instance != null)
                NoiseManager.Instance.CreateNoise(transform.position, activationLoudness);

            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);
        }

        // Play the failed interaction sound without generating AI noise.
        private void PlayFailedSound()
        {
            if (audioSource != null && failedClip != null)
                audioSource.PlayOneShot(failedClip);
        }
    }
}