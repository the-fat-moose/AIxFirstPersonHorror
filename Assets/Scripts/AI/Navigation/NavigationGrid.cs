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

        private void Awake()
        {
            CreateGrid();
        }

        private void CreateGrid()
        {
            nodeDiameter = nodeRadius * 2f;

            gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
            gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);

            grid = new GridNode[gridSizeX, gridSizeY];

            Vector3 worldBottomLeft = transform.position - Vector3.right * gridWorldSize.x / 2f - Vector3.forward * gridWorldSize.y / 2f;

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

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, 0.1f, gridWorldSize.y));

            if (grid == null)
                return;
            
            foreach (GridNode node in grid)
            {
                Gizmos.color = node.walkable ? Color.white : Color.red;

                Gizmos.DrawCube(node.worldPosition, Vector3.one * (nodeDiameter * 0.8f));
            }
        }
    }
}