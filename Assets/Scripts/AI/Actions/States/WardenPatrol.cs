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
            waitTimer = 0f;
            waiting = false;

            MoveToNextPatrolPoint();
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

            if (patrolPoints == null || patrolPoints.Length == 0)
                return;

            float closestDistance = Mathf.Infinity;
            int closestPoint = 0;

            for (int i = 0; i < patrolPoints.Length; i++)
            {
                float distance =
                    Vector3.Distance(transform.position, patrolPoints[i].position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPoint = i;
                }
            }

            currentPatrolPoint = closestPoint;

            MoveToNextPatrolPoint();
        }

        private void MoveToNextPatrolPoint()
        {
            if (patrolPoints.Length == 0)
                return;

            movement.MoveToMultiFloor(patrolPoints[currentPatrolPoint].position);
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