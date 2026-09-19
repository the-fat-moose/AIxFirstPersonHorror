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

        private WardenChase chase;
        private WardenSearch search;

        private void Start()
        {
            chase = GetComponent<WardenChase>();
            search = GetComponent<WardenSearch>();
        }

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

                chase.StartChase();
            }

            if (currentState == WardenState.Chase)
            {
                if (chase.HasReachedLastSeenPosition())
                {
                    ChangeState(WardenState.Search);
                    search.StartSearch();
                }
            }
        }
    }
}