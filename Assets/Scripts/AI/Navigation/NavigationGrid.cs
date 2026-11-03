using System.Collections.Generic;
using UnityEngine;

namespace Moose {
    public class NavigationGrid : MonoBehaviour
    {
        [Header("Grid Size")]
        [SerializeField] private Vector2 gridWorldSize = new Vector2(30f, 30f);
        [SerializeField] private float nodeRadius = 0.5f;

        [Header("Warden Size")]
        [SerializeField] private float wardenRadius = 0.4f;
        [SerializeField] private float wardenHeight = 2f;

        [Header("Layers")]
        [SerializeField] private LayerMask walkableLayer;
        [SerializeField] private LayerMask obstacleLayer;

        [Header("Floor")]
        [SerializeField] private string floorName = "Floor 1";
        [SerializeField] private float floorDetectionDistance = 2f;

        public string FloorName => floorName;
        public float FloorHeight => transform.position.y;

        private GridNode[,] grid;

        private float nodeDiameter;
        private int gridSizeX;
        private int gridSizeY;

        // creates the navigation grid when the scene starts
        private void Awake()
        {
            CreateGrid();
        }

        private void CreateGrid()
        {
            // converts the physical size of the grid into the number of individual nodes needed based on the node diameter
            nodeDiameter = nodeRadius * 2f;

            gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
            gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);

            grid = new GridNode[gridSizeX, gridSizeY];

            Vector3 worldBottomLeft = transform.position 
                - Vector3.right * gridWorldSize.x / 2f 
                - Vector3.forward * gridWorldSize.y / 2f;

            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    Vector3 nodePosition = worldBottomLeft 
                        + Vector3.right * (x * nodeDiameter + nodeRadius) 
                        + Vector3.forward * (y * nodeDiameter + nodeRadius);

                    bool walkable = IsWalkable(nodePosition);

                    grid[x, y] = new GridNode(walkable, nodePosition, x, y);
                }
            }            
        }

        // Determine whether the Warden can actually stand in this position
        //
        // Check that there is a floor underneath the node
        // Use a capsule matching the warden's approximate size-
        // to make sure the node isn't inside a wall or obstacle
        private bool IsWalkable(Vector3 position)
        {
            // check if there is a floor underneath this position
            Vector3 rayOrigin = position + Vector3.up * floorDetectionDistance;

            bool floor = Physics.Raycast(rayOrigin, Vector3.down, floorDetectionDistance * 2f, walkableLayer);

            if (!floor)
                return false;
            
            // Check if the Warden can collide with an obstacle here
            Vector3 capsuleBottom = position + Vector3.up * wardenRadius;

            Vector3 capsuleTop = position + Vector3.up * (wardenHeight - wardenRadius);

            bool blocked = Physics.CheckCapsule(capsuleBottom, capsuleTop, wardenRadius, obstacleLayer, QueryTriggerInteraction.Collide);

            return !blocked;
        }

        // Checks whether the Warden can physically move from one node to another
        // without its body colliding with an obstacle.
        public bool CanMoveBetweenNodes(GridNode from, GridNode to)
        {
            Vector3 direction = to.worldPosition - from.worldPosition;

            float distance = direction.magnitude;

            // If both nodes are in the same position, there is no movement to check.
            if (distance <= 0f)
                return true;

            direction.Normalize();

            // Create a capsule representing the Warden at the starting position.
            Vector3 capsuleBottom =
                from.worldPosition + Vector3.up * wardenRadius;

            Vector3 capsuleTop =
                from.worldPosition + Vector3.up * (wardenHeight - wardenRadius);

            // Sweep the Warden's capsule toward the destination.
            // This checks for obstacles anywhere along the path,
            // rather than only checking the starting and ending nodes.
            bool blocked = Physics.CapsuleCast(
                capsuleBottom,
                capsuleTop,
                wardenRadius,
                direction,
                distance,
                obstacleLayer,
                QueryTriggerInteraction.Collide
            );

            return !blocked;
        }

        // Gets the closest node in the 2D array from a world-space position
        public GridNode GetNodeFromWorldPoint(Vector3 worldPosition)
        {
            // Find the bottom-left corner of the navigation grid
            Vector3 worldBottomLeft = transform.position
                - Vector3.right * gridWorldSize.x / 2f
                - Vector3.forward * gridWorldSize.y / 2f;

            // Convert the world X position into a percentage of the grid's total width
            float percentX = (worldPosition.x - worldBottomLeft.x) / gridWorldSize.x;

            // Convert the world Z position into a percentage of the grid's total height
            float percentY = (worldPosition.z - worldBottomLeft.z) / gridWorldSize.y;

            // Keep the percentages between 0 and 1 so positions outside the grid cannot produce invalid indices
            percentX = Mathf.Clamp01(percentX);
            percentY = Mathf.Clamp01(percentY);

            // Convert the percentages into actual grid coordinates
            // FloorToInt determines which grid cell contains the given world position
            int x = Mathf.FloorToInt(percentX * gridSizeX);
            int y = Mathf.FloorToInt(percentY * gridSizeY);

            // Make sure the calculated coordinates stay within the valid range of the grid array
            x = Mathf.Clamp(x, 0, gridSizeX - 1);
            y = Mathf.Clamp(y, 0, gridSizeY - 1);

            return grid[x, y];
        }

        // returns up to 4 surrounding neighbor nodes of a current node in the grid
        public List<GridNode> GetNeighbors(GridNode node)
        {
            List<GridNode> neighbors = new List<GridNode>();

            // Check the four cardinal directions.
            GridNode left = null;
            GridNode right = null;
            GridNode down = null;
            GridNode up = null;

            if (node.gridX - 1 >= 0)
            {
                left = grid[node.gridX - 1, node.gridY];

                if (left.walkable && CanMoveBetweenNodes(node, left))
                    neighbors.Add(left);
            }

            if (node.gridX + 1 < gridSizeX)
            {
                right = grid[node.gridX + 1, node.gridY];

                if (right.walkable && CanMoveBetweenNodes(node, right))
                    neighbors.Add(right);
            }

            if (node.gridY - 1 >= 0)
            {
                down = grid[node.gridX, node.gridY - 1];

                if (down.walkable && CanMoveBetweenNodes(node, down))
                    neighbors.Add(down);
            }

            if (node.gridY + 1 < gridSizeY)
            {
                up = grid[node.gridX, node.gridY + 1];

                if (up.walkable && CanMoveBetweenNodes(node, up))
                    neighbors.Add(up);
            }

            // Diagonal movement is only allowed when both adjacent
            // cardinal nodes are walkable. This prevents the Warden
            // from cutting through the corner of an obstacle.

            // Up + Right
            if (up != null && right != null &&
                up.walkable && right.walkable &&
                node.gridX + 1 < gridSizeX &&
                node.gridY + 1 < gridSizeY)
            {
                GridNode upRight = grid[node.gridX + 1, node.gridY + 1];

                if (upRight.walkable && CanMoveBetweenNodes(node, upRight))
                    neighbors.Add(upRight);
            }

            // Up + Left
            if (up != null && left != null &&
                up.walkable && left.walkable &&
                node.gridX - 1 >= 0 &&
                node.gridY + 1 < gridSizeY)
            {
                GridNode upLeft = grid[node.gridX - 1, node.gridY + 1];

                if (upLeft.walkable && CanMoveBetweenNodes(node, upLeft))
                    neighbors.Add(upLeft);
            }

            // Down + Right
            if (down != null && right != null &&
                down.walkable && right.walkable &&
                node.gridX + 1 < gridSizeX &&
                node.gridY - 1 >= 0)
            {
                GridNode downRight = grid[node.gridX + 1, node.gridY - 1];

                if (downRight.walkable && CanMoveBetweenNodes(node, downRight))
                    neighbors.Add(downRight);
            }

            // Down + Left
            if (down != null && left != null &&
                down.walkable && left.walkable &&
                node.gridX - 1 >= 0 &&
                node.gridY - 1 >= 0)
            {
                GridNode downLeft = grid[node.gridX - 1, node.gridY - 1];

                if (downLeft.walkable && CanMoveBetweenNodes(node, downLeft))
                    neighbors.Add(downLeft);
            }

            return neighbors;
        }

        // DEBUG
        private void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, 0.1f, gridWorldSize.y));

            if (grid == null)
                return;
            
            foreach (GridNode node in grid)
            {
                Color white = Color.white;
                white.a = 0.25f;
                Color red = Color.red;
                red.a = 0.25f;

                Gizmos.color = node.walkable ? white : red;

                Gizmos.DrawCube(node.worldPosition, Vector3.one * (nodeDiameter * 0.8f));
            }
        }
    }
}