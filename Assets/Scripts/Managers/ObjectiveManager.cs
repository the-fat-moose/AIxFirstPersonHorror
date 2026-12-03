using System;
using TMPro;
using UnityEngine;

namespace Moose
{
    public class ObjectiveManager : MonoBehaviour
    {
        public static ObjectiveManager Instance { get; private set; }

        [Serializable]
        public class Objective
        {
            public string objectiveID;
            public string objectiveText;

            [HideInInspector] public bool completed;
        }

        [Header("UI")]
        [SerializeField] private TMP_Text objectiveText;

        [Header("Objectives")]
        [SerializeField] private Objective[] objectives;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            // Reset all objectives at the beginning of the game.
            foreach (Objective objective in objectives)
            {
                objective.completed = false;
            }

            UpdateObjective();
        }

        // Mark a specific objective as completed.
        public void CompleteObjective(string objectiveID)
        {
            foreach (Objective objective in objectives)
            {
                if (objective.objectiveID == objectiveID)
                {
                    if (objective.completed)
                        return;

                    objective.completed = true;

                    Debug.Log("Objective Completed: " + objectiveID);

                    UpdateObjective();
                    return;
                }
            }

            Debug.LogWarning("Objective not found: " + objectiveID);
        }

        // Display the first incomplete objective in the sequence.
        private void UpdateObjective()
        {
            if (objectiveText == null)
                return;

            foreach (Objective objective in objectives)
            {
                if (!objective.completed)
                {
                    objectiveText.text = "OBJECTIVE:\n" + objective.objectiveText;
                    return;
                }
            }

            // All objectives have been completed.
            objectiveText.text = "OBJECTIVES COMPLETE";
        }
    }
}