using UnityEngine;

namespace Moose {
    public class PlayerInteract : MonoBehaviour
    {
        private Camera cam;

        [Header("Raycast Variables")]
        [SerializeField] private float distance = 3f;
        [SerializeField] private LayerMask mask;

        private PlayerUI playerUI;
        private InputManager inputManager;

        private void Start()
        {
            cam = GetComponent<PlayerLook>().cam;
            playerUI = GetComponent<PlayerUI>();
            inputManager = GetComponent<InputManager>();
        }

        private void Update()
        {
            playerUI.UpdateText(string.Empty);

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);

            RaycastHit hitInfo; // variable to store collision information

            // if the raycast hits something
            if (Physics.Raycast(ray, out hitInfo, distance, mask))
            {
                // if that "something" has an Interactable or child Interactable script on it
                if (hitInfo.collider.GetComponent<Interactable>() != null)
                {
                    Interactable interactable = hitInfo.collider.GetComponent<Interactable>();

                    // show the prompt text for that interactable
                    playerUI.UpdateText(interactable.promptMessage);

                    // if the player uses the Interact input while looking at the interactable
                    if (inputManager.gameplayActions.Interact.triggered)
                    {
                        interactable.BaseInteract(); // interact with the object
                    }
                }
            }
        }
    }
}