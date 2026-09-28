using UnityEngine;

namespace Moose
{
    public class NavigationManager : MonoBehaviour
    {
        [Header("Floor Grids")]
        [SerializeField] private NavigationGrid[] navigationGrids;

        [Header("Floor Connections")]
        [SerializeField] private NavigationConnection[] navigationConnections;

        public NavigationGrid GetGridFromPosition(Vector3 worldPosition)
        {
            if (navigationGrids == null || navigationGrids.Length == 0)
                return null;

            NavigationGrid closestGrid = null;
            float closestHeightDifference = Mathf.Infinity;

            foreach (NavigationGrid grid in navigationGrids)
            {
                if (grid == null)
                    continue;

                float heightDifference =
                    Mathf.Abs(worldPosition.y - grid.FloorHeight);

                if (heightDifference < closestHeightDifference)
                {
                    closestHeightDifference = heightDifference;
                    closestGrid = grid;
                }
            }

            return closestGrid;
        }

        public NavigationConnection GetConnectionBetween(NavigationGrid fromGrid, NavigationGrid toGrid)
        {
            if (navigationConnections == null)
                return null;

            foreach (NavigationConnection connection in navigationConnections)
            {
                if (connection == null || !connection.ConnectionEnabled)
                {
                    continue;
                }

                bool connectsFrom = connection.ConnectsGrid(fromGrid);

                bool connectsTo = connection.ConnectsGrid(toGrid);

                if (connectsFrom && connectsTo)
                {
                    return connection;
                }
            }

            return null;
        }
    }
}