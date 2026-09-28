using UnityEngine;

namespace Moose
{
    public class NavigationManager : MonoBehaviour
    {
        [Header("Floor Grids")]
        [SerializeField] private NavigationGrid[] navigationGrids;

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

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                WardenMovement warden =
                    FindAnyObjectByType<WardenMovement>();

                if (warden == null)
                    return;

                NavigationGrid grid =
                    GetGridFromPosition(
                        warden.transform.position
                    );

                if (grid != null)
                {
                    Debug.Log(
                        "Warden is on: " +
                        grid.FloorName
                    );
                }
            }
        }
    }
}