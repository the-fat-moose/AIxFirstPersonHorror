using UnityEngine;

namespace Moose
{
    public class ItemPickup : Interactable
    {
        [Header("Item")]
        [SerializeField] private string itemID;
        [SerializeField] private string itemName;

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

            inventory.AddItem(itemID);

            Destroy(gameObject);
        }
    }
}