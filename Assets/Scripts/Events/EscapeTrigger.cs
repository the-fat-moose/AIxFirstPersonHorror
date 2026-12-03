using UnityEngine;

namespace Moose
{
    public class EscapeTrigger : MonoBehaviour
    {
        [SerializeField] private EvacuationTerminal evacuationTerminal;

        [Header("Objective")]
        [SerializeField] private string objectiveID = "EscapeFacility";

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
                // Complete the final objective before triggering the win screen.
                if (ObjectiveManager.Instance != null)
                {
                    ObjectiveManager.Instance.CompleteObjective(objectiveID);
                }

                GameManager.Instance.PlayerWon();
            }
        }
    }
}