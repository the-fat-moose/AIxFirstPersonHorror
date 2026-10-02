using UnityEngine;

namespace Moose
{
    public class ItemPickup : Interactable
    {
        [Header("Item")]
        [SerializeField] private string itemID;
        [SerializeField] private string itemName;

        [Header("Objective")]
        [SerializeField] private bool advancesObjective;
        [SerializeField] private string nextObjective;

        private void Start()
        {
            promptMessage = "Pick up " + itemName;
        }

        protected override void Interact()
        {
            PlayerInventory inventory = FindFirstObjectByType<PlayerInventory>();

            if (inventory == null)
            {
                Debug.LogWarning("No PlayerInventory found.");
                return;
            }

            inventory.AddItem(itemID);

            if (advancesObjective && ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.SetObjective(nextObjective);
            }

            Destroy(gameObject);
        }
    }
}