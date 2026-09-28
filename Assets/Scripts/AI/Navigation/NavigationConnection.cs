using UnityEngine;

namespace Moose
{
    public class NavigationConnection : MonoBehaviour
    {
        [Header("Connected Floors")]
        [SerializeField] private NavigationGrid gridA;
        [SerializeField] private NavigationGrid gridB;

        [Header("Connection Points")]
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;

        [Header("Traversal")]
        [SerializeField] private Transform[] traversalPoints;

        public Transform[] TraversalPoints => traversalPoints;

        [Header("Settings")]
        [SerializeField] private bool connectionEnabled = true;

        public NavigationGrid GridA => gridA;
        public NavigationGrid GridB => gridB;

        public Vector3 PointA => pointA.position;
        public Vector3 PointB => pointB.position;

        public bool ConnectionEnabled => connectionEnabled;

        public bool ConnectsGrid(NavigationGrid grid)
        {
            return grid == gridA || grid == gridB;
        }

        public NavigationGrid GetOtherGrid(NavigationGrid currentGrid)
        {
            if (currentGrid == gridA)
                return gridB;

            if (currentGrid == gridB)
                return gridA;

            return null;
        }

        public Vector3 GetPointForGrid(NavigationGrid grid)
        {
            if (grid == gridA)
                return pointA.position;

            if (grid == gridB)
                return pointB.position;

            return transform.position;
        }

        public Vector3[] GetTraversalPath(NavigationGrid fromGrid)
        {
            if (traversalPoints == null)
                return new Vector3[0];

            Vector3[] path = new Vector3[traversalPoints.Length + 1];

            if (fromGrid == gridA)
            {
                // Interior points A → B
                for (int i = 0; i < traversalPoints.Length; i++)
                {
                    path[i] = traversalPoints[i].position;
                }

                // Finish at B.
                path[path.Length - 1] = pointB.position;
            }
            else if (fromGrid == gridB)
            {
                // Interior points B → A
                for (int i = 0; i < traversalPoints.Length; i++)
                {
                    path[i] = traversalPoints[traversalPoints.Length - 1 - i].position;
                }

                // Finish at A.
                path[path.Length - 1] = pointA.position;
            }
            else
            {
                return new Vector3[0];
            }

            return path;
        }

        private void OnDrawGizmos()
        {
            if (pointA == null || pointB == null)
                return;

            Gizmos.DrawWireSphere(pointA.position, 0.3f);

            Gizmos.DrawWireSphere(pointB.position, 0.3f);

            Gizmos.DrawLine(pointA.position, pointB.position);
        }
    }
}