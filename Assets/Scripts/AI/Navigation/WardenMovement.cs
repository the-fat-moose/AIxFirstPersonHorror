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

        // traveling between grids
        private bool traversingConnection;
        private Vector3[] connectionPath;
        private int connectionWaypoint;
        private float connectionHeightOffset;

        private NavigationConnection pendingConnection;
        private NavigationGrid pendingConnectionFromGrid;
        private bool movingToConnection;

        [Header("Connection Traversal")]
        [SerializeField] private float connectionStartDistance = 1.5f;

        [Header("DEBUG - Connection Test")]
        [SerializeField] private NavigationConnection testConnection;
        [SerializeField] private NavigationGrid testFloor1;
        [SerializeField] private NavigationGrid testFloor2;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha8))
            {
                MoveToConnection(
                    testConnection,
                    testFloor1
                );
            }

            if (Input.GetKeyDown(KeyCode.Alpha9))
            {
                MoveToConnection(
                    testConnection,
                    testFloor2
                );
            }

            if (traversingConnection)
            {
                MoveAlongConnection();
                return;
            }

            if (movingToConnection && HasReachedDestination())
            {
                StartPendingConnectionTraversal();
                return;
            }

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

        public void MoveToConnection(NavigationConnection connection, NavigationGrid fromGrid)
        {
            if (connection == null || fromGrid == null)
                return;

            Vector3 entrance = connection.GetPointForGrid(fromGrid);

            pendingConnection = connection;
            pendingConnectionFromGrid = fromGrid;
            movingToConnection = true;

            // Use our normal A* system to reach the entrance.
            MoveTo(entrance);
        }

        private void UpdatePendingPath()
        {
            if (!hasPendingTarget)
                return;

            path = pathfinder.FindPath(transform.position, pendingTarget);

            currentWaypoint = 0;

            hasPendingTarget = false;
        }

#region Connection Movement (Stairs and Elevators)

        public void TraverseConnection(NavigationConnection connection, NavigationGrid fromGrid)
        {
            if (connection == null)
                return;

            Vector3 startPoint = connection.GetPointForGrid(fromGrid);

            // Ignore Y here because the Warden's pivot is naturally
            // above the connection point.
            Vector2 wardenXZ = new Vector2(transform.position.x, transform.position.z);

            Vector2 startXZ = new Vector2(startPoint.x, startPoint.z);

            float distanceToEntrance = Vector2.Distance(wardenXZ, startXZ);

            // The Warden must actually be at this side
            // of the connection before traversing it.
            if (distanceToEntrance > connectionStartDistance)
            {
                Debug.Log("Cannot traverse connection: Warden is not at " + fromGrid.FloorName + " entrance.");

                return;
            }

            connectionPath = connection.GetTraversalPath(fromGrid);

            if (connectionPath == null ||
                connectionPath.Length == 0)
                return;

            connectionHeightOffset = transform.position.y - startPoint.y;

            traversingConnection = true;
            connectionWaypoint = 0;

            path = null;
            currentWaypoint = 0;
            hasPendingTarget = false;
            directChase = false;
        }

        private void StartPendingConnectionTraversal()
        {
            if (pendingConnection == null || pendingConnectionFromGrid == null)
            {
                movingToConnection = false;
                return;
            }

            NavigationConnection connection = pendingConnection;

            NavigationGrid fromGrid = pendingConnectionFromGrid;

            movingToConnection = false;
            pendingConnection = null;
            pendingConnectionFromGrid = null;

            TraverseConnection(connection, fromGrid);
        }

        private void MoveAlongConnection()
        {
            if (connectionPath == null || connectionWaypoint >= connectionPath.Length)
            {
                FinishConnectionTraversal();
                return;
            }

            Vector3 targetPosition = connectionPath[connectionWaypoint];

            targetPosition.y += connectionHeightOffset;

            Vector3 direction = targetPosition - transform.position;

            if (direction.magnitude <= waypointDistance)
            {
                connectionWaypoint++;
                return;
            }

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        private void FinishConnectionTraversal()
        {
            traversingConnection = false;
            connectionPath = null;
            connectionWaypoint = 0;
        }

#endregion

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