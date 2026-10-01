using UnityEngine;

namespace Moose
{
    public class WardenDoorInteraction : MonoBehaviour
    {
        [Header("Door Detection")]
        [SerializeField] private float detectionDistance = 2f;
        [SerializeField] private LayerMask doorLayer;

        private void Update()
        {
            CheckForDoor();
        }

        private void CheckForDoor()
        {
            Ray ray = new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, detectionDistance, doorLayer))
            {
                Door door = hit.collider.GetComponentInParent<Door>();

                if (door != null && !door.IsOpen)
                {
                    door.Open();
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * detectionDistance);
        }
    }
}