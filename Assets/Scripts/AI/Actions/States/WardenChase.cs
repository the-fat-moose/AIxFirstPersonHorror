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

        private WardenMovement movement;
        private WardenStateController stateController;

        private float pathUpdateTimer;
        private Vector3 lastTargetPosition;

        private void Start()
        {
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
            pathUpdateTimer += Time.deltaTime;

            float targetMovement = Vector3.Distance(player.position, lastTargetPosition);

            if (pathUpdateTimer >= pathUpdateInterval && targetMovement >= minimumTargetMovement)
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

            movement.MoveTo(player.position, false);
        }
    }
}