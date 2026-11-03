using System.Collections.Generic;
using UnityEngine;

namespace Moose
{
    public class WardenMovement : MonoBehaviour
    {
        [Header("Pathfinding")]
        [SerializeField] private AStarPathfinder pathfinder;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 1.5f;
        [SerializeField] private float investigateSpeed = 2f;
        [SerializeField] private float chaseSpeed = 3.5f;

        [SerializeField] private float rotationSpeed = 5f;
        [SerializeField] private float waypointDistance = 0.1f;

        private float moveSpeed;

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

        [Header("Multi-Floor Navigation")]
        [SerializeField] private NavigationManager navigationManager;

        private Vector3 multiFloorDestination;
        private NavigationGrid destinationGrid;
        private bool hasMultiFloorDestination;

        private List<NavigationConnection> multiFloorRoute;
        private int multiFloorRouteIndex;

        public bool IsTraversingConnection => traversingConnection;
        public bool IsMovingToConnection => movingToConnection;

        [Header("DEBUG - Multi Floor Test")]
        [SerializeField] private Transform multiFloorTestTarget;

        private void Awake()
        {
            moveSpeed = walkSpeed;
        }

        public void SetMovementSpeed(WardenState state)
        {
            switch (state)
            {
                case WardenState.Chase:
                    moveSpeed = chaseSpeed;
                    break;

                case WardenState.Investigate:
                    moveSpeed = investigateSpeed;
                    break;

                case WardenState.Patrol:
                case WardenState.Search:
                default:
                    moveSpeed = walkSpeed;
                    break;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha7))
            {
                if (multiFloorTestTarget != null)
                {
                    MoveToMultiFloor(multiFloorTestTarget.position);
                }
            }

            if (traversingConnection)
            {
                MoveAlongConnection();
                return;
            }

            if (movingToConnection && HasReachedCurrentPath())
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
                NavigationGrid currentGrid = navigationManager.GetGridFromPosition(transform.position);

                if (currentGrid == null)
                {
                    Debug.LogWarning("Warden is not on a navigation grid.");

                    return;
                }

                path = pathfinder.FindPath(currentGrid, transform.position, targetPosition);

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
            // We are still completing a building-wide route.
            if (hasMultiFloorDestination)
                return false;

            // We are still approaching a connection.
            if (movingToConnection)
                return false;

            // We are physically traversing stairs/elevator/etc.
            if (traversingConnection)
                return false;

            return HasReachedCurrentPath();
        }

        private bool HasReachedCurrentPath()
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

#region Multifloor functions

        public void MoveToMultiFloor(Vector3 targetPosition)
        {
            if (navigationManager == null)
                return;

            NavigationGrid currentGrid = navigationManager.GetGridFromPosition(transform.position);

            NavigationGrid targetGrid = navigationManager.GetGridFromPosition(targetPosition);

            Debug.Log(
                "MULTI FLOOR REQUEST: " +
                "Current = " +
                (currentGrid != null ? currentGrid.FloorName : "NULL") +
                " | Target = " +
                (targetGrid != null ? targetGrid.FloorName : "NULL") +
                " | Target Position = " +
                targetPosition
            );

            if (currentGrid == null || targetGrid == null)
            {
                return;
            }

            // Same floor: normal A* is enough
            if (currentGrid == targetGrid)
            {
                hasMultiFloorDestination = false;
                multiFloorRoute = null;
                multiFloorRouteIndex = 0;

                MoveTo(targetPosition);
                return;
            }

            multiFloorRoute = navigationManager.FindConnectionRoute(currentGrid, targetGrid);

            if (multiFloorRoute == null || multiFloorRoute.Count == 0)
            {
                Debug.LogWarning( "No navigation route found between " + currentGrid.FloorName + " and " + targetGrid.FloorName);

                return;
            }

            multiFloorDestination = targetPosition;

            destinationGrid = targetGrid;

            hasMultiFloorDestination = true;
            multiFloorRouteIndex = 0;

            StartNextConnectionInRoute();
        }

        public bool IsTargetOnDifferentFloor(Vector3 targetPosition)
        {
            if (navigationManager == null)
                return false;

            NavigationGrid currentGrid = navigationManager.GetGridFromPosition(transform.position);

            NavigationGrid targetGrid = navigationManager.GetGridFromPosition(targetPosition);

            if (currentGrid == null || targetGrid == null)
                return false;

            return currentGrid != targetGrid;
        }

        private void StartNextConnectionInRoute()
        {
            if (multiFloorRoute == null || multiFloorRouteIndex >= multiFloorRoute.Count)
            {
                FinishMultiFloorRoute();
                return;
            }

            NavigationGrid currentGrid = navigationManager.GetGridFromPosition(transform.position);

            if (currentGrid == null)
                return;

            NavigationConnection nextConnection = multiFloorRoute[multiFloorRouteIndex];

            MoveToConnection(nextConnection, currentGrid);
        }

        private void FinishMultiFloorRoute()
        {
            Vector3 destination = multiFloorDestination;

            hasMultiFloorDestination = false;
            multiFloorRoute = null;
            multiFloorRouteIndex = 0;
            destinationGrid = null;

            MoveTo(destination);
        }

#endregion

        private void UpdatePendingPath()
        {
            if (!hasPendingTarget)
                return;

            NavigationGrid currentGrid = navigationManager.GetGridFromPosition(transform.position);

            if (currentGrid == null)
                return;

            path = pathfinder.FindPath(currentGrid, transform.position, pendingTarget);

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

            if (!hasMultiFloorDestination)
                return;

            multiFloorRouteIndex++;

            if (multiFloorRoute != null && multiFloorRouteIndex < multiFloorRoute.Count)
            {
                StartNextConnectionInRoute();
                return;
            }

            FinishMultiFloorRoute();
        }

#endregion

        public void StopMovement()
        {
            // Normal A* movement
            path = null;
            currentWaypoint = 0;

            // Pending path update
            hasPendingTarget = false;
            pendingTarget = Vector3.zero;

            // Direct chase
            directChase = false;

            // Approaching a floor connection
            movingToConnection = false;
            pendingConnection = null;
            pendingConnectionFromGrid = null;

            // Currently traversing a floor connection
            traversingConnection = false;
            connectionPath = null;
            connectionWaypoint = 0;
            connectionHeightOffset = 0f;

            // Entire multi-floor route
            hasMultiFloorDestination = false;
            multiFloorRoute = null;
            multiFloorRouteIndex = 0;
            destinationGrid = null;
            multiFloorDestination = Vector3.zero;
        }

        public void StopDirectChase()
        {
            directChase = false;
        }
    }
}