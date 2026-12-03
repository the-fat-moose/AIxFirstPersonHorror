using UnityEngine;

namespace Moose
{
    public class ItemPickup : Interactable
    {
        [Header("Item")]
        [SerializeField] private string itemID;
        [SerializeField] private string itemName;

        [Header("Objective")]
        [SerializeField] private bool completesObjective;
        [SerializeField] private string objectiveID;

        [Header("Audio")]
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] [Range(0f, 1f)] private float pickupVolume = 0.5f;

        [Header("Noise Loudness")]
        [SerializeField] private float pickupLoudness = 0.1f;

        private void Start()
        {
            promptMessage = "Pick up " + itemName;
        }

        protected override void Interact()
        {
            PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();

            if (inventory == null)
            {
                Debug.LogWarning("No PlayerInventory found.");
                return;
            }

            // Add the collected item to the player's inventory.
            inventory.AddItem(itemID);

            // Play the pickup sound independently of the item being destroyed.
            if (pickupClip != null)
                AudioSource.PlayClipAtPoint(pickupClip, transform.position, pickupVolume);

            // Generate a small noise event for the Warden.
            if (NoiseManager.Instance != null)
                NoiseManager.Instance.CreateNoise(transform.position, pickupLoudness);

            // Mark the objective associated with this item as completed.
            if (completesObjective && ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.CompleteObjective(objectiveID);
            }

            // Remove the collected item from the facility.
            Destroy(gameObject);
        }
    }
}