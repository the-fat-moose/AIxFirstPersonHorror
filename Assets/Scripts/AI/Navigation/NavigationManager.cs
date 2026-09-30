using UnityEngine;
using System.Collections.Generic;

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

        public List<NavigationConnection> FindConnectionRoute(NavigationGrid startGrid, NavigationGrid targetGrid)
        {
            List<NavigationConnection> emptyRoute = new List<NavigationConnection>();

            if (startGrid == null || targetGrid == null)
                return emptyRoute;

            if (startGrid == targetGrid)
                return emptyRoute;

            Queue<NavigationGrid> frontier = new Queue<NavigationGrid>();

            HashSet<NavigationGrid> visited = new HashSet<NavigationGrid>();

            Dictionary<NavigationGrid, NavigationGrid> previousGrid = new Dictionary<NavigationGrid, NavigationGrid>();

            Dictionary<NavigationGrid, NavigationConnection> previousConnection = new Dictionary<NavigationGrid, NavigationConnection>();

            frontier.Enqueue(startGrid);
            visited.Add(startGrid);

            while (frontier.Count > 0)
            {
                NavigationGrid currentGrid = frontier.Dequeue();

                foreach (NavigationConnection connection in navigationConnections)
                {
                    if (connection == null || !connection.ConnectionEnabled)
                        continue;

                    if (!connection.ConnectsGrid(currentGrid))
                        continue;

                    NavigationGrid nextGrid = connection.GetOtherGrid(currentGrid);

                    if (nextGrid == null || visited.Contains(nextGrid))
                        continue;

                    visited.Add(nextGrid);

                    previousGrid[nextGrid] = currentGrid;

                    previousConnection[nextGrid] = connection;

                    if (nextGrid == targetGrid)
                        return BuildConnectionRoute(startGrid, targetGrid, previousGrid, previousConnection);

                    frontier.Enqueue(nextGrid);
                }
            }

            return emptyRoute;
        }
    
        private List<NavigationConnection> BuildConnectionRoute(NavigationGrid startGrid, NavigationGrid targetGrid, Dictionary<NavigationGrid, NavigationGrid> previousGrid, Dictionary<NavigationGrid, NavigationConnection> previousConnection)
        {
            List<NavigationConnection> route = new List<NavigationConnection>();

            NavigationGrid currentGrid = targetGrid;

            while (currentGrid != startGrid)
            {
                if (!previousConnection.ContainsKey(currentGrid) || !previousGrid.ContainsKey(currentGrid))
                    return new List<NavigationConnection>();

                route.Add(previousConnection[currentGrid]);

                currentGrid = previousGrid[currentGrid];
            }

            route.Reverse();

            return route;
        }
    }
}