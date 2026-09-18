using UnityEngine;

namespace Moose
{
    public class PlayerHiding : MonoBehaviour
    {
        public bool IsHiding { get; private set; }

        // Called by a hiding spot when the player enters it.
        public void EnterHiding()
        {
            IsHiding = true;
        }

        // Called by a hiding spot when the player leaves it.
        public void ExitHiding()
        {
            IsHiding = false;
        }
    }
}