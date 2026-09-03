using UnityEngine;

namespace Moose {
    public class GridNode
    {
        public bool walkable;
        
        // World Position
        public Vector3 worldPosition;

        // Grid Position
        public int gridX;
        public int gridY;

        // A* Variables
        public int gCost;
        public int hCost;
        public GridNode parent;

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
            gCost = int.MaxValue;
            hCost = 0;
            parent = null;
        }
    }
}