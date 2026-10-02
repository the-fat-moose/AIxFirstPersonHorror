using UnityEngine;

namespace Moose
{
    public class Generator : Interactable
    {
        [Header("Generator")]
        [SerializeField] private string requiredItemID = "FuelCell";

        [Header("Objective")]
        [SerializeField] private bool advancesObjective;
        [SerializeField] private string nextObjective;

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

            if (!inventory.HasItem(requiredItemID))
            {
                promptMessage = "Generator requires a Fuel Cell";
                return;
            }

            // Install the Fuel Cell into the generator.
            inventory.RemoveItem(requiredItemID);

            activated = true;

            if (FacilityPower.Instance != null)
            {
                FacilityPower.Instance.TurnOnPower();
            }

            if (advancesObjective && ObjectiveManager.Instance != null)
            {
                ObjectiveManager.Instance.SetObjective(nextObjective);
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
    }
}