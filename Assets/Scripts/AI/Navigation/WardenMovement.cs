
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

        // Traveling between grids.
        private bool traversingConnection;
        private Vector3[] connectionPath;
        private int connectionWaypoint;
        private float connectionHeightOffset;
        private NavigationGrid connectionExitGrid;
        private bool stopAfterConnection;
        private bool hasDeferredDestination;
        private Vector3 deferredDestination;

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
        public bool HasActiveMultiFloorRoute => hasMultiFloorDestination;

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

        // During a stair traversal, use the known floor rather than guessing from height.
        private NavigationGrid GetCurrentGrid()
        {
            if (traversingConnection && connectionExitGrid != null)
                return connectionExitGrid;
            return navigationManager.GetGridFromPosition(transform.position);
        }

        public void MoveTo(Vector3 targetPosition, bool resetPath = true)
        {
            // Finish the current stairs before planning a new route.
            if (traversingConnection)
            {
                deferredDestination = targetPosition;
                hasDeferredDestination = true;
                return;
            }

            if (resetPath)
            {
                NavigationGrid currentGrid = GetCurrentGrid();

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

            // Remember the new target instead of replacing the path immediately.
            pendingTarget = targetPosition;
            hasPendingTarget = true;
        }

        public bool HasReachedDestination()
        {
            // A building-wide route or connection is still in progress.
            if (hasMultiFloorDestination || movingToConnection || traversingConnection)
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

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        public void MoveDirectlyTo(Vector3 targetPosition)
        {
            // Do not use direct chasing while completing a floor transition.
            if (hasMultiFloorDestination || movingToConnection || traversingConnection)
                return;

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

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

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

            // Prevent a second connection from interrupting the current one.
            if (movingToConnection || traversingConnection)
                return;

            Vector3 entrance = connection.GetPointForGrid(fromGrid);

            pendingConnection = connection;
            pendingConnectionFromGrid = fromGrid;
            movingToConnection = true;

            // Use normal A* to reach the connection entrance.
            MoveTo(entrance);
        }

        #region Multifloor functions

        public void MoveToMultiFloor(Vector3 targetPosition)
        {
            if (navigationManager == null)
                return;

            // A new AI state may request a destination while the Warden is on stairs.
            if (traversingConnection)
            {
                deferredDestination = targetPosition;
                hasDeferredDestination = true;
                return;
            }

            // Do not restart an active multi-floor route.
            if (hasMultiFloorDestination || movingToConnection)
                return;

            NavigationGrid currentGrid = GetCurrentGrid();
            NavigationGrid targetGrid = navigationManager.GetGridFromPosition(targetPosition);

            Debug.Log("MULTI FLOOR REQUEST: Current = " + (currentGrid != null ? currentGrid.FloorName : "NULL") + " | Target = " + (targetGrid != null ? targetGrid.FloorName : "NULL") + " | Target Position = " + targetPosition);

            if (currentGrid == null || targetGrid == null)
                return;

            // Same floor: normal A* is enough.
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
                Debug.LogWarning("No navigation route found between " + currentGrid.FloorName + " and " + targetGrid.FloorName);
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

            NavigationGrid currentGrid = GetCurrentGrid();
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

            NavigationGrid currentGrid = GetCurrentGrid();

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

            NavigationGrid currentGrid = GetCurrentGrid();

            if (currentGrid == null)
                return;

            path = pathfinder.FindPath(currentGrid, transform.position, pendingTarget);
            currentWaypoint = 0;
            hasPendingTarget = false;
        }

        #region Connection Movement (Stairs and Elevators)

        public void TraverseConnection(NavigationConnection connection, NavigationGrid fromGrid)
        {
            if (connection == null || fromGrid == null)
                return;

            // Do not start a second traversal while one is active.
            if (traversingConnection)
                return;

            Vector3 startPoint = connection.GetPointForGrid(fromGrid);

            // Compare horizontal distance because the Warden's pivot may be above the entrance.
            Vector2 wardenXZ = new Vector2(transform.position.x, transform.position.z);
            Vector2 startXZ = new Vector2(startPoint.x, startPoint.z);
            float distanceToEntrance = Vector2.Distance(wardenXZ, startXZ);

            if (distanceToEntrance > connectionStartDistance)
            {
                Debug.Log("Cannot traverse connection: Warden is not at " + fromGrid.FloorName + " entrance.");
                return;
            }

            connectionPath = connection.GetTraversalPath(fromGrid);

            if (connectionPath == null || connectionPath.Length == 0)
                return;

            // Preserve the Warden's pivot height relative to the connection points.
            connectionHeightOffset = transform.position.y - startPoint.y;

            // Diagnostic: check for an unexpected height offset.
            Debug.Log($"WARDEN CONNECTION: From {fromGrid.FloorName}, Warden Y = {transform.position.y:F2}, Entrance Y = {startPoint.y:F2}, Height Offset = {connectionHeightOffset:F2}");

            traversingConnection = true;
            connectionWaypoint = 0;
            connectionExitGrid = connection.GetOtherGrid(fromGrid);
            stopAfterConnection = false;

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

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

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
            connectionHeightOffset = 0f;
            connectionExitGrid = null;

            // A state change may have canceled the old route while on the stairs.
            if (stopAfterConnection)
            {
                stopAfterConnection = false;
                hasMultiFloorDestination = false;
                multiFloorRoute = null;
                multiFloorRouteIndex = 0;
                movingToConnection = false;
                path = null;
                currentWaypoint = 0;

                if (hasDeferredDestination)
                {
                    Vector3 target = deferredDestination;
                    hasDeferredDestination = false;
                    MoveToMultiFloor(target);
                }
                return;
            }

            if (hasDeferredDestination)
            {
                Vector3 target = deferredDestination;
                hasDeferredDestination = false;
                hasMultiFloorDestination = false;
                multiFloorRoute = null;
                multiFloorRouteIndex = 0;
                MoveToMultiFloor(target);
                return;
            }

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
            // A state transition cannot strand the Warden halfway up a staircase.
            if (traversingConnection)
            {
                stopAfterConnection = true;
                hasDeferredDestination = false;
                directChase = false;
                hasPendingTarget = false;
                return;
            }

            stopAfterConnection = false;
            hasDeferredDestination = false;

            // Normal A* movement.
            path = null;
            currentWaypoint = 0;

            // Pending path update.
            hasPendingTarget = false;
            pendingTarget = Vector3.zero;

            // Direct chase.
            directChase = false;

            // Approaching a floor connection.
            movingToConnection = false;
            pendingConnection = null;
            pendingConnectionFromGrid = null;

            // Currently traversing a floor connection.
            traversingConnection = false;
            connectionPath = null;
            connectionWaypoint = 0;
            connectionHeightOffset = 0f;

            // Entire multi-floor route.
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