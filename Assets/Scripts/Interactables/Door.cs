using System.Collections;
using UnityEngine;

namespace Moose
{
    public class Door : Interactable
    {
        [Header("Door")]
        [SerializeField] private Transform doorPivot;

        [Header("Rotation")]
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openSpeed = 3f;

        [Header("Lock")]
        [SerializeField] private bool startsLocked = false;
        [SerializeField] private string requiredItemID;
        [SerializeField] private string lockedMessage = "Locked";

        [Header("Objective")]
        [SerializeField] private bool completesObjectiveOnUnlock;
        [SerializeField] private string objectiveID;

        private bool isLocked;

        private bool isOpen;
        private bool isMoving;

        public bool IsOpen => isOpen;
        public bool IsMoving => isMoving;

        private Quaternion closedRotation;
        private Quaternion openRotation;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip closeClip;
        [SerializeField] private AudioClip unlockClip;
        [SerializeField] private AudioClip lockedClip;

        [Header("Noise Loudness")]
        [SerializeField] private float openLoudness = 0.4f;
        [SerializeField] private float closeLoudness = 0.5f;
        [SerializeField] private float lockedLoudness = 0.2f;
        [SerializeField] private float unlockLoudness = 0.2f;

        private void Start()
        {
            closedRotation = doorPivot.localRotation;

            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);

            isLocked = startsLocked;

            UpdatePrompt();
        }

        protected override void Interact()
        {
            if (isMoving)
                return;

            if (isLocked)
            {
                PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();

                // Play the locked door sound if the player does not have the required item.
                if (inventory == null || !inventory.HasItem(requiredItemID))
                {
                    promptMessage = lockedMessage;
                    PlayDoorSound(lockedClip, lockedLoudness, true);
                    return;
                }

                isLocked = false;

                // Play the unlocking sound.
                PlayDoorSound(unlockClip, unlockLoudness, true);

                // Complete the objective associated with unlocking this door.
                if (completesObjectiveOnUnlock && ObjectiveManager.Instance != null)
                {
                    ObjectiveManager.Instance.CompleteObjective(objectiveID);
                }
            }

            isOpen = !isOpen;

            StopAllCoroutines();

            // Player-operated doors generate noise events.
            StartCoroutine(RotateDoor(true));

            UpdatePrompt();
        }

        public void Open()
        {
            if (isOpen || isMoving)
                return;

            isOpen = true;

            StopAllCoroutines();
            StartCoroutine(RotateDoor());

            UpdatePrompt();
        }

        public void Close()
        {
            if (!isOpen || isMoving)
                return;

            isOpen = false;

            StopAllCoroutines();
            StartCoroutine(RotateDoor());

            UpdatePrompt();
        }

        private IEnumerator RotateDoor(bool generateNoise = false)
        {
            isMoving = true;

            // Play the appropriate sound based on whether the door is opening or closing.
            if (isOpen)
                PlayDoorSound(openClip, openLoudness, generateNoise);
            else
                PlayDoorSound(closeClip, closeLoudness, generateNoise);

            Quaternion startRotation = doorPivot.localRotation;
            Quaternion targetRotation = isOpen ? openRotation : closedRotation;

            float timer = 0f;

            // Gradually rotate the door toward its target rotation.
            while (timer < 1f)
            {
                timer += Time.deltaTime * openSpeed;

                doorPivot.localRotation = Quaternion.Slerp(startRotation, targetRotation, timer);

                yield return null;
            }

            // Ensure the door reaches its exact target rotation.
            doorPivot.localRotation = targetRotation;

            isMoving = false;
        }

        private void UpdatePrompt()
        {
            if (isLocked)
            {
                promptMessage = lockedMessage;
                return;
            }

            promptMessage = isOpen ? "Close Door" : "Open Door";
        }

        // Plays a door sound and optionally generates a noise event for the Warden.
        private void PlayDoorSound(AudioClip clip, float loudness, bool generateNoise)
        {
            // Play the assigned audio clip if one exists.
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);

            // Only generate AI noise events when appropriate.
            if (generateNoise && NoiseManager.Instance != null)
                NoiseManager.Instance.CreateNoise(doorPivot.position, loudness);
        }
    }
}