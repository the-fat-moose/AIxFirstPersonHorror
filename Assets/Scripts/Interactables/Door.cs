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
        [SerializeField] private bool advancesObjectiveOnUnlock;
        [SerializeField] private string nextObjective;

        private bool isLocked;

        private bool isOpen;
        private bool isMoving;

        public bool IsOpen => isOpen;
        public bool IsMoving => isMoving;

        private Quaternion closedRotation;
        private Quaternion openRotation;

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

                if (inventory == null || !inventory.HasItem(requiredItemID))
                {
                    promptMessage = lockedMessage;
                    return;
                }

                isLocked = false;

                Debug.Log("Unlocked door with: " + requiredItemID);

                if (advancesObjectiveOnUnlock && ObjectiveManager.Instance != null)
                {
                    ObjectiveManager.Instance.SetObjective(nextObjective);
                }
            }

            isOpen = !isOpen;

            StopAllCoroutines();
            StartCoroutine(RotateDoor());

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

        private IEnumerator RotateDoor()
        {
            isMoving = true;

            Quaternion startRotation = doorPivot.localRotation;
            Quaternion targetRotation = isOpen ? openRotation : closedRotation;

            float timer = 0f;

            while (timer < 1f)
            {
                timer += Time.deltaTime * openSpeed;

                doorPivot.localRotation = Quaternion.Slerp(startRotation, targetRotation, timer);

                yield return null;
            }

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
    }
}