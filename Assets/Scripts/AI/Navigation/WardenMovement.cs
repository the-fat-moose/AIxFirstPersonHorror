using System.Collections.Generic;
using UnityEngine;

namespace Moose
{
    public class WardenMovement : MonoBehaviour
    {
        [Header("Pathfinding")]
        [SerializeField] private AStarPathfinder pathfinder;
        [SerializeField] private Transform target;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float rotationSpeed = 5f;
        [SerializeField] private float waypointDistance = 0.1f;

        private List<GridNode> path;
        private int currentWaypoint;

        private void Start()
        {
            // Ask A* to find a path from the Warden
            // to the target.
            path = pathfinder.FindPath(transform.position, target.position);

            currentWaypoint = 0;
        }

        private void Update()
        {
            if (path == null || path.Count == 0)
                return;

            MoveAlongPath();
        }

        private void MoveAlongPath()
        {
            // If we have reached the final waypoint,
            // there is nothing left to follow.
            if (currentWaypoint >= path.Count)
                return;

            Vector3 targetPosition = path[currentWaypoint].worldPosition;

            // Ignore the Y position so the Warden doesn't
            // move vertically while following the path.
            targetPosition.y = transform.position.y;

            Vector3 direction = targetPosition - transform.position;

            // Check whether we have reached this waypoint.
            if (direction.magnitude <= waypointDistance)
            {
                currentWaypoint++;
                return;
            }

            // Move toward the current waypoint.
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;

            // Rotate toward the direction of movement.
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }
}