using UnityEngine;

namespace Moose
{
    public enum WardenState
    {
        Patrol,
        Investigate,
        Chase,
        Search
    }

    public class WardenStateController : MonoBehaviour
    {
        [Header("Debug")]
        [SerializeField] private WardenState currentState = WardenState.Patrol;

        public WardenState CurrentState => currentState;

        public void ChangeState(WardenState newState)
        {
            if (currentState == newState)
                return;

            currentState = newState;

            Debug.Log("Warden State → " + currentState);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                ChangeState(WardenState.Patrol);
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                ChangeState(WardenState.Investigate);

                WardenInvestigate investigate = GetComponent<WardenInvestigate>();

                investigate.InvestigatePosition(transform.position + transform.forward * 10f);
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                ChangeState(WardenState.Chase);
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                ChangeState(WardenState.Search);
            }
        }
    }
}