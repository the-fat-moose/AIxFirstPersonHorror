using UnityEngine;

namespace Moose
{
    public class WardenChase : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private Transform player;

        [Header("Chase Settings")]
        [SerializeField] private float pathUpdateInterval = 0.5f;
        [SerializeField] private float minimumTargetMovement = 1f;
        [SerializeField] private float directChaseDistance = 5f;
        [SerializeField] private float lostSightTrackingDuration = 5f;

        private WardenMovement movement;
        private WardenPerception perception;
        private WardenStateController stateController;

        private float pathUpdateTimer;
        private Vector3 lastTargetPosition;
        private Vector3 lastSeenPosition;
        private bool hasLastSeenPosition;
        private bool isPursuingLastSeenPosition;
        private bool hasRequestedLastSeenPath;
        private bool wasPlayerVisible;
        private bool wasUsingFloorConnection;
        private float lostSightTimer;

        private void Start()
        {
            perception = GetComponent<WardenPerception>();
            movement = GetComponent<WardenMovement>();
            stateController = GetComponent<WardenStateController>();
        }

        private void Update()
        {
            if (stateController.CurrentState != WardenState.Chase || player == null)
                return;

            UpdateChase();
        }

        private void UpdateChase()
        {
            bool usingFloorConnection = movement.HasActiveMultiFloorRoute || movement.IsMovingToConnection || movement.IsTraversingConnection;
            bool justFinishedConnection = wasUsingFloorConnection && !usingFloorConnection;
            wasUsingFloorConnection = usingFloorConnection;

            bool playerVisible = perception.PlayerVisible;

            // Reset the tracking timer whenever the player is visible.
            if (playerVisible)
            {
                lostSightTimer = 0f;
                isPursuingLastSeenPosition = false;
                hasRequestedLastSeenPath = false;
            }
            else
            {
                // Stop direct movement when line of sight is broken.
                if (wasPlayerVisible)
                {
                    movement.StopDirectChase();
                    pathUpdateTimer = pathUpdateInterval;

                    Debug.Log("CHASE: Player lost. Beginning timed pursuit.");
                }

                lostSightTimer += Time.deltaTime;
            }

            bool justLostVisibility = wasPlayerVisible && !playerVisible;
            wasPlayerVisible = playerVisible;

            // Track the player while visible or during the tracking window.
            bool canTrackPlayer = playerVisible || (lostSightTimer < lostSightTrackingDuration && !perception.PlayerIsHiding && !isPursuingLastSeenPosition);

            if (canTrackPlayer)
            {
                lastSeenPosition = player.position;
                hasLastSeenPosition = true;
            }
            else
            {
                // Tracking has expired or the player has successfully hidden.
                if (!isPursuingLastSeenPosition)
                {
                    movement.StopDirectChase();

                    isPursuingLastSeenPosition = true;
                    hasRequestedLastSeenPath = false;

                    Debug.Log("CHASE: Tracking ended. Pursuing final position: " + lastSeenPosition);
                }

                // Finish any active floor connection before requesting the final path.
                if (hasLastSeenPosition && !hasRequestedLastSeenPath && !usingFloorConnection)
                {
                    movement.MoveToMultiFloor(lastSeenPosition);
                    hasRequestedLastSeenPath = true;
                }

                return;
            }

            bool sameFloor = !movement.IsTargetOnDifferentFloor(lastSeenPosition);
            float distanceToPlayer = Vector3.Distance(transform.position, lastSeenPosition);

            // Finish the current floor connection before updating the path.
            if (usingFloorConnection)
            {
                movement.StopDirectChase();
                return;
            }

            // Direct chase requires visibility and a shared floor.
            if (playerVisible && sameFloor && distanceToPlayer <= directChaseDistance)
            {
                movement.MoveDirectlyTo(lastSeenPosition);
                return;
            }

            movement.StopDirectChase();

            pathUpdateTimer += Time.deltaTime;

            float targetMovement = Vector3.Distance(lastSeenPosition, lastTargetPosition);

            // Update the path periodically or immediately after losing visibility.
            if (justLostVisibility || justFinishedConnection || (pathUpdateTimer >= pathUpdateInterval && (targetMovement >= minimumTargetMovement || movement.HasReachedDestination())))
            {
                pathUpdateTimer = 0f;
                lastTargetPosition = lastSeenPosition;

                if (!sameFloor)
                {
                    movement.MoveToMultiFloor(lastSeenPosition);
                }
                else
                {
                    movement.MoveTo(lastSeenPosition, justFinishedConnection || justLostVisibility);
                }
            }
        }

        public void StartChase()
        {
            if (player == null)
                return;

            // Reset chase timers.
            pathUpdateTimer = 0f;
            lostSightTimer = 0f;

            // Reset tracked positions.
            lastTargetPosition = player.position;
            lastSeenPosition = player.position;
            hasLastSeenPosition = true;

            // Reset pursuit flags.
            isPursuingLastSeenPosition = false;
            hasRequestedLastSeenPath = false;
            wasPlayerVisible = perception.PlayerVisible;

            wasUsingFloorConnection = movement.HasActiveMultiFloorRoute || movement.IsMovingToConnection || movement.IsTraversingConnection;

            // Select the appropriate navigation system for the player's floor.
            if (movement.IsTargetOnDifferentFloor(player.position))
                movement.MoveToMultiFloor(player.position);
            else
                movement.MoveTo(player.position);
        }

        public bool HasLastSeenPosition()
        {
            return hasLastSeenPosition;
        }

        public Vector3 GetLastSeenPosition()
        {
            return lastSeenPosition;
        }

        public bool HasReachedLastSeenPosition()
        {
            // Only begin searching after tracking has ended and the final destination has been reached.
            bool reached = !perception.PlayerVisible && isPursuingLastSeenPosition && hasRequestedLastSeenPath && movement.HasReachedDestination();

            if (reached)
                Debug.Log("CHASE: Reached final tracked position.");

            return reached;
        }
    }
}