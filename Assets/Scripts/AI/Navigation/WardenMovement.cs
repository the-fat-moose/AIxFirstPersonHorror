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

        [Header("Close Chase")]
        [SerializeField] private float directChaseDistance = 3f;

        private bool directChase;
        private Vector3 directTarget;

        private List<GridNode> path;
        private int currentWaypoint;

        private Vector3 pendingTarget;
        private bool hasPendingTarget;

        private void Update()
        {
            if (directChase)
            {
                MoveDirectly();
                return;
            }

            if (path == null || path.Count == 0)
                return;

            MoveAlongPath();
        }

        public void MoveTo(Vector3 targetPosition, bool resetPath = true)
        {
            if (resetPath)
            {
                path = pathfinder.FindPath(transform.position, targetPosition);

                currentWaypoint = 0;
                hasPendingTarget = false;

                return;
            }

            // When updating an existing path,
            // remember the new target instead of replacing
            // the path immediately.
            pendingTarget = targetPosition;
            hasPendingTarget = true;
        }

        public bool HasReachedDestination()
        {
            return path != null && currentWaypoint >= path.Count;
        }

        private void MoveAlongPath()
        {
            if (currentWaypoint >= path.Count)
            {
                UpdatePendingPath();
                return;
            }

            Vector3 targetPosition = path[currentWaypoint].worldPosition;

            targetPosition.y = transform.position.y;

            Vector3 direction = targetPosition - transform.position;

            if (direction.magnitude <= waypointDistance)
            {
                currentWaypoint++;

                UpdatePendingPath();

                return;
            }

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        public void MoveDirectlyTo(Vector3 targetPosition)
        {
            directChase = true;
            directTarget = targetPosition;
        }

        private void MoveDirectly()
        {
            Vector3 targetPosition = directTarget;
            targetPosition.y = transform.position.y;

            Vector3 direction = targetPosition - transform.position;

            if (direction.magnitude <= waypointDistance)
                return;

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        private void UpdatePendingPath()
        {
            if (!hasPendingTarget)
                return;

            path = pathfinder.FindPath(transform.position, pendingTarget);

            currentWaypoint = 0;

            hasPendingTarget = false;
        }

        public void StopMovement()
        {
            path = null;
            currentWaypoint = 0;
            hasPendingTarget = false;
            directChase = false;
        }

        public void StopDirectChase()
        {
            directChase = false;
        }
    }
}