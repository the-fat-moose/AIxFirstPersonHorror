using UnityEngine;

namespace Moose
{
    public class WardenPerception : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private Transform player;

        private PlayerHiding playerHiding;

        [Header("Vision")]
        [SerializeField] private float viewDistance = 15f;
        [SerializeField] private float viewAngle = 90f;

        [Header("Layers")]
        [SerializeField] private LayerMask obstacleLayer;

        private bool playerVisible;

        private void Update()
        {
            CheckPlayerVisibility();
        }

        private void CheckPlayerVisibility()
        {
            if (player == null)
            {
                playerVisible = false;
                return;
            }

            if (playerHiding == null)
            {
                playerHiding = player.GetComponent<PlayerHiding>();
            }

            if (playerHiding != null && playerHiding.IsHiding)
            {
                playerVisible = false;
                return;
            }

            // Points on the player that the Warden can potentially see.
            Vector3[] visibilityPoints =
            {
                player.position + Vector3.up * 1.6f, // Head
                player.position + Vector3.up * 1.0f, // Chest
                player.position + Vector3.up * 0.4f  // Lower body
            };

            playerVisible = false;

            foreach (Vector3 point in visibilityPoints)
            {
                Vector3 directionToPoint =
                    point - transform.position;

                // Check whether the point is within detection range.
                if (directionToPoint.magnitude > viewDistance)
                    continue;

                // Check whether the point is inside the field of view.
                float angleToPoint =
                    Vector3.Angle(
                        transform.forward,
                        directionToPoint
                    );

                if (angleToPoint > viewAngle / 2f)
                    continue;

                // Check whether a wall or obstacle blocks the view.
                bool blocked = Physics.Raycast(
                    transform.position,
                    directionToPoint.normalized,
                    directionToPoint.magnitude,
                    obstacleLayer
                );

                if (!blocked)
                {
                    playerVisible = true;
                    return;
                }
            }
        }

        public bool CanSeePlayer()
        {
            return playerVisible;
        }

        // DEBUG
        private void OnDrawGizmos()
        {
            Gizmos.color = playerVisible
                ? Color.green
                : Color.yellow;

            Gizmos.DrawWireSphere(
                transform.position,
                viewDistance
            );

            Vector3 leftBoundary =
                Quaternion.Euler(0f, -viewAngle / 2f, 0f)
                * transform.forward;

            Vector3 rightBoundary =
                Quaternion.Euler(0f, viewAngle / 2f, 0f)
                * transform.forward;

            Gizmos.DrawRay(
                transform.position,
                leftBoundary * viewDistance
            );

            Gizmos.DrawRay(
                transform.position,
                rightBoundary * viewDistance
            );
        }
    }
}