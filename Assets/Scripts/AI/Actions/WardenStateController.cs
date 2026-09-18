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

            WardenMovement movement = GetComponent<WardenMovement>();

            if (movement != null)
            {
                movement.StopMovement();
            }

            currentState = newState;

            Debug.Log("Warden State -> " + currentState);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                ChangeState(WardenState.Chase);

                WardenChase chase =
                    GetComponent<WardenChase>();

                chase.StartChase();
            }
        }
    }
}