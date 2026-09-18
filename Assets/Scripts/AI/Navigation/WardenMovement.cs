using System.Collections.Generic;
using UnityEngine;

namespace Moose
{
    public class WardenMovement : MonoBehaviour
    {
        [Header("Pathfinding")]
        [SerializeField] private AStarPathfinder pathfinder;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float rotationSpeed = 5f;
        [SerializeField] private float waypointDistance = 0.1f;

        private List<GridNode> path;
        private int currentWaypoint;

        private Vector3 directTarget;
        private bool hasDirectTarget;

        private void Update()
        {
            if (hasDirectTarget)
            {
                MoveDirectlyToTarget();
                return;
            }

            if (path == null || path.Count == 0)
                return;

            MoveAlongPath();
        }

        public void MoveTo(Vector3 targetPosition, bool resetPath = true)
        {
            path = pathfinder.FindPath(transform.position, targetPosition);

            if (resetPath)
                currentWaypoint = 0;

            hasDirectTarget = false;
        }

        public bool HasReachedDestination()
        {
            return path != null && currentWaypoint >= path.Count;
        }

        private void MoveAlongPath()
        {
            if (currentWaypoint >= path.Count)
                return;

            Vector3 targetPosition = path[currentWaypoint].worldPosition;

            targetPosition.y = transform.position.y;

            Vector3 direction = targetPosition - transform.position;

            if (direction.magnitude <= waypointDistance)
            {
                currentWaypoint++;
                return;
            }

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        private void MoveDirectlyToTarget()
        {
            Vector3 targetPosition = directTarget;
            targetPosition.y = transform.position.y;

            Vector3 direction = targetPosition - transform.position;

            if (direction.magnitude <= waypointDistance)
            {
                hasDirectTarget = false;
                return;
            }

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        public void StopMovement()
        {
            path = null;
            currentWaypoint = 0;
            hasDirectTarget = false;
        }
    }
}