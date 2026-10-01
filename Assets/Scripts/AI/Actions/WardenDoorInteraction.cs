using UnityEngine;

namespace Moose
{
    public class WardenDoorInteraction : MonoBehaviour
    {
        [Header("Door Detection")]
        [SerializeField] private float detectionDistance = 2f;
        [SerializeField] private LayerMask doorLayer;

        [Header("Door Closing")]
        [SerializeField] private float closeDistance = 2.5f;

        private Door lastOpenedDoor;

        private void Update()
        {
            CheckForDoor();
            CheckForDoorClosing();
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

                    lastOpenedDoor = door;
                }
            }
        }

        private void CheckForDoorClosing()
        {
            if (lastOpenedDoor == null)
                return;

            if (!lastOpenedDoor.IsOpen)
            {
                lastOpenedDoor = null;
                return;
            }

            if (lastOpenedDoor.IsMoving)
                return;

            float distance = Vector3.Distance(transform.position, lastOpenedDoor.transform.position);

            if (distance >= closeDistance)
            {
                lastOpenedDoor.Close();
                lastOpenedDoor = null;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * detectionDistance);
        }
    }
}