using UnityEngine;

namespace Moose {
    // used to create subclass interactables (buttons, doors, pickups, etc)
    public abstract class Interactable : MonoBehaviour
    {
        // message displayed to player when looking at an interactable
        [Header("Message")]
        public string promptMessage;

        // called from the player
        public void BaseInteract()
        {
            Interact();
        }

        protected virtual void Interact()
        {
            // no code written here
            // template function to be overridden by subclasses
        }
    }
}