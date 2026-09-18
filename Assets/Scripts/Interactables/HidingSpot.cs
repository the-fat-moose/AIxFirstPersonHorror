using UnityEngine;

namespace Moose
{
    public class HidingSpot : Interactable
    {
        private PlayerHiding playerHiding;

        private void Start()
        {
            playerHiding = FindAnyObjectByType<PlayerHiding>();
        }

        protected override void Interact()
        {
            if (playerHiding == null)
                return;

            if (playerHiding.IsHiding)
            {
                playerHiding.ExitHiding();
            }
            else
            {
                playerHiding.EnterHiding();
            }
        }
    }
}