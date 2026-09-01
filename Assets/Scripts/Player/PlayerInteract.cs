using UnityEngine;

namespace Moose {
    public class PlayerInteract : MonoBehaviour
    {
        private Camera cam;

        [Header("Raycast Variables")]
        [SerializeField] private float distance = 3f;
        [SerializeField] private LayerMask mask;

        private PlayerUI playerUI;

        private void Start()
        {
            cam = GetComponent<PlayerLook>().cam;
            playerUI = GetComponent<PlayerUI>();
        }

        private void Update()
        {
            playerUI.UpdateText(string.Empty);

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);

            RaycastHit hitInfo; // variable to store collision information
            
            if (Physics.Raycast(ray, out hitInfo, distance, mask))
            {
                if (hitInfo.collider.GetComponent<Interactable>() != null)
                {
                    playerUI.UpdateText(hitInfo.collider.GetComponent<Interactable>().promptMessage);
                }
            }
        }
    }
}