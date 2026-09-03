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

        [Header("Floor Detection")]
        [SerializeField] private float raycastHeight = 10f;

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
            Vector3 rayOrigin = position + Vector3.up * raycastHeight;

            bool floor = Physics.Raycast(rayOrigin, Vector3.down, raycastHeight * 2f, walkableLayer);

            if (!floor)
                return false;
            
            // Check if the Warden can collide with an obstacle here
            Vector3 capsuleBottom = position + Vector3.up * wardenRadius;

            Vector3 capsuleTop = position + Vector3.up * (wardenHeight - wardenRadius);

            bool blocked = Physics.CheckCapsule(capsuleBottom, capsuleTop, wardenRadius, obstacleLayer);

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

            // Left
            if (node.gridX - 1 >= 0)
                neighbors.Add(grid[node.gridX - 1, node.gridY]);

            // Right
            if (node.gridX + 1 < gridSizeX)
                neighbors.Add(grid[node.gridX + 1, node.gridY]);

            // Down
            if (node.gridY - 1 >= 0)
                neighbors.Add(grid[node.gridX, node.gridY - 1]);
            
            // Up
            if (node.gridY + 1 < gridSizeY)
                neighbors.Add(grid[node.gridX, node.gridY + 1]);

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