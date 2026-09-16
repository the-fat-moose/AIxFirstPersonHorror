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

            testPath = SmoothPath(testPath);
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

            // The open set contains nodes that A* has discovered but has not finished evaluating
            List<GridNode> openSet = new List<GridNode>();

            // The closed set contains nodes that A* has already evaluated
            HashSet<GridNode> closedSet = new HashSet<GridNode>();

            openSet.Add(startNode);

            // continue searching while there are still nodes to search
            while (openSet.Count > 0)
            {   
                // Find the node with the lowest estimated total cost
                // A* prioritizes nodes with the lowest F cost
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
                    // once the target is reached, follow each node's parent backward to reconstruct the path A* discovered
                    List<GridNode> rawPath = RetracePath(startNode, targetNode);
                    return SmoothPath(rawPath);
                }

                foreach (GridNode neighbor in grid.GetNeighbors(currentNode))
                {
                    if (!neighbor.walkable || closedSet.Contains(neighbor))
                        continue;
                    
                    // calculate the cost of reaching this neighboring node by traveling through the current node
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

        private List<GridNode> SmoothPath(List<GridNode> rawPath)
        {
            // If the path is too short to simplify, return it as-is.
            if (rawPath.Count <= 2)
                return rawPath;

            List<GridNode> smoothedPath = new List<GridNode>();

            // Always keep the starting node.
            int currentIndex = 0;
            smoothedPath.Add(rawPath[currentIndex]);

            // Continue until we reach the final node.
            while (currentIndex < rawPath.Count - 1)
            {
                // Start by assuming the next node is the next waypoint.
                int furthestIndex = currentIndex + 1;

                // Look ahead through the remaining path.
                for (int i = currentIndex + 2; i < rawPath.Count; i++)
                {
                    GridNode currentNode = rawPath[currentIndex];
                    GridNode candidateNode = rawPath[i];

                    // Check whether the Warden can safely travel directly
                    // from the current waypoint to this farther node.
                    if (grid.CanMoveBetweenNodes(currentNode, candidateNode))
                    {
                        // If it can, we can skip the nodes in between.
                        furthestIndex = i;
                    }
                    else
                    {
                        // Once we hit an obstacle, don't look any farther
                        // from this starting point.
                        break;
                    }
                }

                currentIndex = furthestIndex;
                smoothedPath.Add(rawPath[currentIndex]);
            }

            return smoothedPath;
        }

        private List<GridNode> RetracePath(GridNode startNode, GridNode endNode)
        {
            List<GridNode> path = new List<GridNode>();

            // Start at the destination and work backwards through each node's parent until we reach the starting node
            GridNode currentNode = endNode;

            while (currentNode != startNode)
            {
                // Add the current node to the path
                path.Add(currentNode);

                // Each node stores the previous node that A* determined was the best way to reach it
                currentNode = currentNode.parent;
            }

            // Add the starting node since the loop stops before adding it
            path.Add(startNode);

            // The path was built backwards, so reverse it to get the correct order
            path.Reverse();

            return path;
        }

        private int GetDistance(GridNode nodeA, GridNode nodeB)
        {
            // Calculate the horizontal and vertical distance
            // between the two nodes.
            int distanceX =
                Mathf.Abs(nodeA.gridX - nodeB.gridX);

            int distanceY =
                Mathf.Abs(nodeA.gridY - nodeB.gridY);

            // Diagonal movement is slightly more expensive than
            // straight movement because the diagonal distance is
            // approximately 1.414 times the straight-line distance.
            //
            // 10 = straight movement
            // 14 = diagonal movement
            //
            // This encourages A* to use diagonals when appropriate
            // while still calculating the shortest path.
            if (distanceX > distanceY)
            {
                return 14 * distanceY + 10 * (distanceX - distanceY);
            }

            return 14 * distanceX + 10 * (distanceY - distanceX);
        }
    }
}