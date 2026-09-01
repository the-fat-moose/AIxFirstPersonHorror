using UnityEngine;

namespace Moose {
    public class Keypad : Interactable
    {
        protected override void Interact()
        {
            Debug.Log("Interacted with: " + gameObject.name);
        }
    }
}