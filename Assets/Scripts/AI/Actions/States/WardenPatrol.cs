using UnityEngine;

namespace Moose
{
    public class WardenPatrol : MonoBehaviour
    {
        [Header("Patrol Points")]
        [SerializeField] private Transform[] patrolPoints;

        [Header("Patrol Settings")]
        [SerializeField] private float waitTime = 2f;

        private WardenMovement movement;
        private WardenStateController stateController;

        private int currentPatrolPoint;
        private float waitTimer;
        private bool waiting;

        private void Start()
        {
            movement = GetComponent<WardenMovement>();
            stateController = GetComponent<WardenStateController>();

            currentPatrolPoint = 0;
            
            StartPatrol();
        }

        private void Update()
        {
            if (stateController.CurrentState != WardenState.Patrol)
                return;

            if (patrolPoints == null || patrolPoints.Length == 0)
                return;

            if (waiting)
            {
                HandleWaiting();
                return;
            }

            if (movement.HasReachedDestination())
            {
                waiting = true;
                waitTimer = 0f;
            }
        }

        public void StartPatrol()
        {
            waiting = false;
            waitTimer = 0f;

            MoveToNextPatrolPoint();
        }

        private void MoveToNextPatrolPoint()
        {
            movement.MoveTo(patrolPoints[currentPatrolPoint].position);
        }

        private void HandleWaiting()
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                waiting = false;

                currentPatrolPoint++;

                if (currentPatrolPoint >= patrolPoints.Length)
                    currentPatrolPoint = 0;

                MoveToNextPatrolPoint();
            }
        }
    }
}