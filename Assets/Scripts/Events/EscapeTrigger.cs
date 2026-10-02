using UnityEngine;

namespace Moose
{
    public class EscapeTrigger : MonoBehaviour
    {
        [SerializeField] private EvacuationTerminal evacuationTerminal;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (evacuationTerminal == null)
            {
                Debug.LogWarning("EscapeTrigger has no EvacuationTerminal assigned.");
                return;
            }

            if (!evacuationTerminal.SystemActivated)
            {
                Debug.Log("ESCAPE NOT READY");
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerWon();
            }
        }
    }
}