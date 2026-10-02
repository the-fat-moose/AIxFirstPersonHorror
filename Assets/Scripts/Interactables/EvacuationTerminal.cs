using UnityEngine;

namespace Moose
{
    public class EvacuationTerminal : Interactable
    {
        [Header("Repair")]
        [SerializeField] private string requiredItemID = "EvacuationComponent";

        [Header("Objective")]
        [SerializeField] private bool advancesObjective;
        [SerializeField] private string nextObjective;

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
                return;
            }

            PlayerInventory inventory = FindAnyObjectByType<PlayerInventory>();

            if (inventory == null)
                return;

            // Player has power, but still needs the repair component.
            if (!inventory.HasItem(requiredItemID))
            {
                promptMessage = "Evacuation System Requires Repair";
                return;
            }

            // Install the component.
            inventory.RemoveItem(requiredItemID);

            systemActivated = true;

            Debug.Log("EVACUATION SYSTEM REPAIRED");
            Debug.Log("EVACUATION SYSTEM ACTIVATED");

            if (advancesObjective && ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.SetObjective(nextObjective);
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
    }
}