using UnityEngine;
using TMPro;

namespace Moose {
    public class PlayerUI : MonoBehaviour
    {
        [Header("Interactable UI")]
        [SerializeField] private TextMeshProUGUI interactablePromptText;

        public void UpdateText(string promptMessage)
        {
            interactablePromptText.text = promptMessage;
        }
    }
}