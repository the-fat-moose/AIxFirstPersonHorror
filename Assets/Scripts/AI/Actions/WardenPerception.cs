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

        [Header("Hearing")]
        [SerializeField] private float hearingRange = 15f;

        private NoiseEvent lastHeardNoise;
        private NoiseEvent lastProcessedNoise;

        [Header("Layers")]
        [SerializeField] private LayerMask obstacleLayer;

        private bool playerVisible;
        public bool PlayerVisible => playerVisible;
        public bool PlayerIsHiding => playerHiding != null && playerHiding.IsHiding;

        private WardenStateController stateController;
        private WardenInvestigate investigate;

        private void Start()
        {
            stateController = GetComponent<WardenStateController>();
            investigate = GetComponent<WardenInvestigate>();
        }

        private void Update()
        {
            CheckPlayerVisibility();
            CheckForNoise();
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

            if (PlayerIsHiding)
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

                    if (stateController.CurrentState == WardenState.Patrol || stateController.CurrentState == WardenState.Investigate)
                    {
                        stateController.ChangeState(WardenState.Chase);

                        WardenChase chase = GetComponent<WardenChase>();

                        chase.StartChase();
                    }

                    return;
                }
            }
        }

        private void CheckForNoise()
        {
            if (NoiseManager.Instance == null)
                return;

            NoiseEvent noise = NoiseManager.Instance.GetLatestNoise();

            if (noise == null)
                return;

            // Ignore a noise that has already been processed.
            if (noise == lastProcessedNoise)
                return;

            float distance = Vector3.Distance(transform.position, noise.position);

            float effectiveRange = hearingRange * noise.loudness;

            if (distance > effectiveRange)
                return;

            // Ignore noise if the Warden is already investigating it.
            if (stateController.CurrentState != WardenState.Patrol)
                return;

            lastHeardNoise = noise;
            lastProcessedNoise = noise;

            Debug.Log("Warden heard noise at " + noise.position);

            stateController.ChangeState(WardenState.Investigate);

            investigate.InvestigatePosition(noise.position);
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