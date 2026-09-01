using UnityEngine;

namespace Moose {
    public class Keypad : Interactable
    {
        [Header("Impacted Object")]
        [SerializeField] private GameObject door;
        
        private bool doorOpen;

        protected override void Interact()
        {
            doorOpen = !doorOpen; // door state is toggled

            door.GetComponent<Animator>().SetBool("IsOpen", doorOpen);
        }
    }
}