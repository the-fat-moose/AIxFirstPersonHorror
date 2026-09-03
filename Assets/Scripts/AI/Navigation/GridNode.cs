using UnityEngine;

namespace Moose {
    public class GridNode : MonoBehaviour
    {
        public bool walkable;
        
        [Header("World Position")]
        public Vector3 worldPosition;

        [Header("Grid Position")]
        public int gridX;
        public int gridY;

        [Header("A* Variables")]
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
        }
    }
}