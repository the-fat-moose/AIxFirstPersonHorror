using UnityEngine;

namespace Moose {
    // A position or cell in the NavigationGrid.cs grid
    // A* uses these nodes to determine where the Warden can move
    public class GridNode
    {
        // Whether the warden is allowed to move through this node
        public bool walkable;
        
        // World Position: the actual world-space position represented by this node
        public Vector3 worldPosition;

        // Grid Position: the node's coordinates in the navigation grid
        public int gridX;
        public int gridY;

        // A* Variables:
        // gCost = cost of reaching this node from the starting node
        // hCost = estimated cost of reaching the target from this node
        // parent = previous node in the current best path
        public int gCost;
        public int hCost;
        public GridNode parent;

        // Total estimated cost of a node
        // A* uses this to determine which node to search next
        public int fCost
        {
            get
            {
                return gCost + hCost;
            }
        }
    
        public GridNode(bool walkable, Vector3 worldPosition, int gridX, int gridY)
        {
            this.walkable = walkable;
            this.worldPosition = worldPosition;
            this.gridX = gridX;
            this.gridY = gridY;

            // A* starts every node at infinite cost
            // A* replaces this value when it finds a path to the node
            gCost = int.MaxValue;
            hCost = 0;
            parent = null;
        }
    }
}