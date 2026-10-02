using TMPro;
using UnityEngine;

namespace Moose
{
    public class ObjectiveManager : MonoBehaviour
    {
        public static ObjectiveManager Instance { get; private set; }

        [Header("UI")]
        [SerializeField] private TMP_Text objectiveText;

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
            SetObjective("Find the Generator Room Key");
        }

        public void SetObjective(string objective)
        {
            if (objectiveText == null)
                return;

            objectiveText.text =
                "OBJECTIVE:\n" + objective;
        }
    }
}