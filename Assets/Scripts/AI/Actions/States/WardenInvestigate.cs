using UnityEngine;

namespace Moose
{
    public class WardenInvestigate : MonoBehaviour
    {
        [Header("Investigation")]
        [SerializeField] private float investigateWaitTime = 3f;

        private WardenMovement movement;
        private WardenStateController stateController;

        private Vector3 investigationPosition;

        private float waitTimer;
        private bool investigating;

        private void Start()
        {
            movement = GetComponent<WardenMovement>();
            stateController = GetComponent<WardenStateController>();
        }

        private void Update()
        {
            if (stateController.CurrentState != WardenState.Investigate)
                return;

            if (!investigating)
                return;

            if (!movement.HasReachedDestination())
                return;

            waitTimer += Time.deltaTime;

            if (waitTimer >= investigateWaitTime)
            {
                investigating = false;
                stateController.ChangeState(WardenState.Patrol);
                stateController.patrol.StartPatrol();
            }
        }

        public void InvestigatePosition(Vector3 position)
        {
            investigationPosition = position;

            waitTimer = 0f;
            investigating = true;

            movement.MoveToMultiFloor(position);
        }
    }
}