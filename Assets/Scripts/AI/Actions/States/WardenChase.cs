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

            if (!perception.PlayerVisible)
            {
                if (wasPlayerVisible && hasLastSeenPosition)
                {
                    movement.StopDirectChase();
                    isPursuingLastSeenPosition = true;
                    hasRequestedLastSeenPath = false;
                    Debug.Log("CHASE LOST PLAYER. Last seen position: " + lastSeenPosition);
                }

                wasPlayerVisible = false;

                // If the player was lost on the stairs, wait for the connection to finish.
                // Then issue the last-seen route once instead of abandoning the chase.
                if (isPursuingLastSeenPosition && !hasRequestedLastSeenPath && !usingFloorConnection)
                {
                    movement.MoveToMultiFloor(lastSeenPosition);
                    hasRequestedLastSeenPath = true;
                }
                return;
            }

            wasPlayerVisible = true;
            isPursuingLastSeenPosition = false;
            hasRequestedLastSeenPath = false;

            // Player is visible, so remember their current position.
            lastSeenPosition = player.position;
            hasLastSeenPosition = true;

            bool sameFloor = !movement.IsTargetOnDifferentFloor(player.position);
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            // Finish the current connection before switching to direct chase or A*.
            if (usingFloorConnection)
            {
                movement.StopDirectChase();
                return;
            }

            // Direct chasing is only allowed on the same floor.
            if (sameFloor && distanceToPlayer <= directChaseDistance)
            {
                movement.MoveDirectlyTo(player.position);
                return;
            }

            movement.StopDirectChase();
            pathUpdateTimer += Time.deltaTime;
            float targetMovement = Vector3.Distance(player.position, lastTargetPosition);

            // Always request a fresh path after a floor connection, even if the player stood still.
            if (justFinishedConnection || (pathUpdateTimer >= pathUpdateInterval && targetMovement >= minimumTargetMovement))
            {
                pathUpdateTimer = 0f;
                lastTargetPosition = player.position;

                if (!sameFloor)
                {
                    Debug.Log("CHASE: Visible player is on another floor.");
                    movement.MoveToMultiFloor(player.position);
                }
                else
                {
                    // After a connection, start a new path; otherwise retain normal chase repathing.
                    movement.MoveTo(player.position, justFinishedConnection);
                }
            }
        }

        public void StartChase()
        {
            if (player == null)
                return;

            pathUpdateTimer = 0f;
            lastTargetPosition = player.position;
            isPursuingLastSeenPosition = false;
            hasRequestedLastSeenPath = false;
            wasUsingFloorConnection = movement.HasActiveMultiFloorRoute || movement.IsMovingToConnection || movement.IsTraversingConnection;

            if (perception.PlayerVisible)
            {
                wasPlayerVisible = true;
                lastSeenPosition = player.position;
                hasLastSeenPosition = true;
            }
            else
            {
                wasPlayerVisible = false;
            }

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
            // Do not enter Search until the last-seen path was actually requested.
            bool reached = isPursuingLastSeenPosition && hasRequestedLastSeenPath && movement.HasReachedDestination();

            if (reached)
                Debug.Log("CHASE: Reached last seen position.");

            return reached;
        }
    }
}