using UnityEngine;
using UnityEngine.InputSystem;

namespace Moose
{
    public class InputManager : MonoBehaviour
    {
        private PlayerInput playerInput;
        private PlayerInput.GameplayActions gameplayActions;

        private void Awake()
        {
            playerInput = new PlayerInput();
            gameplayActions = playerInput.Gameplay;
        }

        private void OnEnable()
        {
            gameplayActions.Enable();
        }

        private void OnDisable()
        {
            gameplayActions.Disable();
        }
    }
}