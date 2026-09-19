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

        private bool wasPlayerVisible;

        private void Start()
        {
            perception = GetComponent<WardenPerception>();
            movement = GetComponent<WardenMovement>();
            stateController = GetComponent<WardenStateController>();
        }

        private void Update()
        {
            if (stateController.CurrentState != WardenState.Chase)
                return;

            if (player == null)
                return;

            UpdateChase();
        }

        private void UpdateChase()
        {
            if (!perception.PlayerVisible)
            {
                if (wasPlayerVisible && hasLastSeenPosition)
                {
                    movement.StopDirectChase();
                    movement.MoveTo(lastSeenPosition);
                }

                wasPlayerVisible = false;
                return;
            }

            wasPlayerVisible = true;

            // Player is visible, so remember their current position.
            lastSeenPosition = player.position;
            hasLastSeenPosition = true;

            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            if (distanceToPlayer <= directChaseDistance)
            {
                movement.MoveDirectlyTo(player.position);
                return;
            }

            movement.StopDirectChase();

            pathUpdateTimer += Time.deltaTime;

            float targetMovement = Vector3.Distance(player.position, lastTargetPosition);

            if (pathUpdateTimer >= pathUpdateInterval &&
                targetMovement >= minimumTargetMovement)
            {
                pathUpdateTimer = 0f;
                lastTargetPosition = player.position;

                movement.MoveTo(player.position, false);
            }
        }

        public void StartChase()
        {
            pathUpdateTimer = 0f;
            lastTargetPosition = player.position;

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
            return hasLastSeenPosition && movement.HasReachedDestination();
        }
    }
}