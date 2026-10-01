using UnityEngine;

namespace Moose
{
    public class EvacuationTerminal : Interactable
    {
        private bool systemActivated;

        private void Start()
        {
            UpdatePrompt();
        }

        protected override void Interact()
        {
            if (systemActivated)
                return;

            if (FacilityPower.Instance == null || !FacilityPower.Instance.HasPower)
            {
                promptMessage = "No Power";
                return;
            }

            systemActivated = true;

            Debug.Log("EVACUATION SYSTEM ACTIVATED");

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