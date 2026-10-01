using UnityEngine;

namespace Moose
{
    public class EscapeTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerWon();
            }
        }
    }
}