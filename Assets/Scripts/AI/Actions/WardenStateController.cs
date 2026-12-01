using System;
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

        // Notifies subscribed components when the Warden changes states.
        public event Action<WardenState> OnStateChanged;

        public WardenChase chase { get; private set; }
        public WardenSearch search { get; private set; }
        public WardenPatrol patrol { get; private set; }

        private WardenMovement movement;

        private void Start()
        {
            chase = GetComponent<WardenChase>();
            search = GetComponent<WardenSearch>();
            patrol = GetComponent<WardenPatrol>();

            movement = GetComponent<WardenMovement>();

            if (movement != null)
            {
                movement.SetMovementSpeed(currentState);
            }
        }

        public void ChangeState(WardenState newState)
        {
            if (currentState == newState)
                return;

            // Stop movement associated with the previous state.
            if (movement != null)
            {
                movement.StopMovement();
            }

            currentState = newState;

            // Apply the movement speed associated with the new state.
            if (movement != null)
            {
                movement.SetMovementSpeed(currentState);
            }

            // Notify subscribed components of the state transition.
            OnStateChanged?.Invoke(currentState);
        }

        private void Update()
        {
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