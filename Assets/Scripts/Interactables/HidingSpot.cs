using UnityEngine;

namespace Moose
{
    public class HidingSpot : Interactable
    {
        [Header("Hiding")]
        [SerializeField] private Transform hidePosition;
        [SerializeField] private Transform returnPosition;

        public Transform ReturnPosition => returnPosition;

        private PlayerHiding playerHiding;

        private void Start()
        {
            playerHiding = FindAnyObjectByType<PlayerHiding>();
        }

        protected override void Interact()
        {
            if (playerHiding == null)
                return;

            if (!playerHiding.IsHiding)
            {
                playerHiding.EnterHiding(this, hidePosition);
            }
        }
    }
}