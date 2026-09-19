using UnityEngine;

namespace Moose
{
    public class WardenSearch : MonoBehaviour
    {
        [Header("Search")]
        [SerializeField] private float searchTime = 5f;
        [SerializeField] private float rotationSpeed = 90f;

        private WardenStateController stateController;
        private WardenPerception perception;

        private float searchTimer;

        private void Start()
        {
            stateController = GetComponent<WardenStateController>();
            perception = GetComponent<WardenPerception>();
        }

        private void Update()
        {
            if (stateController.CurrentState != WardenState.Search)
                return;

            Search();
        }

        public void StartSearch()
        {
            searchTimer = 0f;
        }

        private void Search()
        {
            searchTimer += Time.deltaTime;

            // Rotate while searching.
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

            // Player found.
            if (perception.PlayerVisible)
            {
                stateController.ChangeState(WardenState.Chase);

                WardenChase chase = GetComponent<WardenChase>();

                chase.StartChase();

                return;
            }

            // Search finished.
            if (searchTimer >= searchTime)
            {
                stateController.ChangeState(WardenState.Patrol);

                WardenPatrol patrol = GetComponent<WardenPatrol>();

                patrol.StartPatrol();
            }
        }
    }
}