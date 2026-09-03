using System.Collections.Generic;
using UnityEngine;

namespace Moose {
    public class AStarPathfinder : MonoBehaviour
    {
        [SerializeField] private NavigationGrid grid;

        private GridNode startNode;
        private GridNode targetNode;

        // DEBUG ---------------------------------------------------------------
        [Header("DEBUG")]
        [SerializeField] private Transform testStart;
        [SerializeField] private Transform testTarget;

        private List<GridNode> testPath;

        private void Start()
        {
            testPath = FindPath(testStart.position, testTarget.position);

            Debug.Log($"Path Count: {testPath.Count}");

            foreach (GridNode node in testPath)
            {
                Debug.Log(
                    $"Node: {node}, " +
                    $"Position: {node.worldPosition}, " +
                    $"Grid: ({node.gridX}, {node.gridY})"
                );
            }
        }

        private void OnDrawGizmos()
        {
            if (testPath == null)
                return;

            foreach (GridNode node in testPath)
            {
                Gizmos.color = Color.green;

                Gizmos.DrawCube(
                    node.worldPosition,
                    Vector3.one * 0.3f
                );
            }

            // Show the node A* considers the start
            if (startNode != null)
            {
                Gizmos.color = Color.blue;

                Gizmos.DrawCube(
                    startNode.worldPosition,
                    Vector3.one * 0.4f
                );
            }

            // Show the node A* considers the target
            if (targetNode != null)
            {
                Gizmos.color = Color.yellow;

                Gizmos.DrawCube(
                    targetNode.worldPosition,
                    Vector3.one * 0.4f
                );
            }
        }

        // END DEBUG -----------------------------------------------------------

        public List<GridNode> FindPath(Vector3 startPosition, Vector3 targetPosition)
        {
            startNode = grid.GetNodeFromWorldPoint(startPosition);
            targetNode = grid.GetNodeFromWorldPoint(targetPosition);

            // if the start position is non walkable or the end position are not walkable, then function should return an empty list
            if (!startNode.walkable || !targetNode.walkable)
                return new List<GridNode>();

            List<GridNode> openSet = new List<GridNode>();
            HashSet<GridNode> closedSet = new HashSet<GridNode>();

            openSet.Add(startNode);

            while (openSet.Count > 0)
            {
                GridNode currentNode = openSet[0];

                // Find the node with the lowest F cost
                for (int i = 1; i < openSet.Count; i++)
                {
                    if (openSet[i].fCost < currentNode.fCost ||
                        (openSet[i].fCost == currentNode.fCost &&
                         openSet[i].hCost < currentNode.hCost))
                    {
                        currentNode = openSet[i];
                    }
                }

                openSet.Remove(currentNode);
                closedSet.Add(currentNode);

                // we have reached the destination
                if (currentNode == targetNode)
                {
                    Debug.Log($"A* reached target! Start: {startNode.worldPosition}, " + $"Target: {targetNode.worldPosition}");

                    return RetracePath(startNode, targetNode);
                }

                foreach (GridNode neighbor in grid.GetNeighbors(currentNode))
                {
                    if (!neighbor.walkable || closedSet.Contains(neighbor))
                        continue;
                    
                    int newMovementCost = currentNode.gCost + GetDistance(currentNode, neighbor);

                    if (newMovementCost < neighbor.gCost || !openSet.Contains(neighbor))
                    {
                        neighbor.gCost = newMovementCost;
                        neighbor.hCost = GetDistance(neighbor, targetNode);
                        neighbor.parent = currentNode;

                        if (!openSet.Contains(neighbor))
                            openSet.Add(neighbor);
                    }
                }
            }

            // no path exists
            return new List<GridNode>();
        }

        private List<GridNode> RetracePath(GridNode startNode, GridNode endNode)
        {
            List<GridNode> path = new List<GridNode>();

            GridNode currentNode = endNode;

            while (currentNode != startNode)
            {
                if (currentNode == null)
                {
                    Debug.LogError("A* path broke! Current node has no parent.");
                    return new List<GridNode>();
                }

                path.Add(currentNode);
                currentNode = currentNode.parent;
            }

            path.Add(startNode);

            path.Reverse();

            Debug.Log($"Path Length: {path.Count}");

            return path;
        }

        private int GetDistance(GridNode nodeA, GridNode nodeB)
        {
            int distanceX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
            int distanceY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

            return distanceX + distanceY;
        }
    }
}