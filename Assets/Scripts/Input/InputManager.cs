using UnityEngine;
using UnityEngine.InputSystem;

namespace Moose {
    public class InputManager : MonoBehaviour
    {
        private PlayerInput playerInput;
        private PlayerInput.GameplayActions gameplayActions;

        private PlayerMotor motor;

        private void Awake()
        {
            playerInput = new PlayerInput();
            gameplayActions = playerInput.Gameplay;

            motor = GetComponent<PlayerMotor>();

            // subscribe to the jump action
            gameplayActions.Jump.performed += ctx => motor.Jump();
        }

        private void OnEnable()
        {
            gameplayActions.Enable();
        }

        private void OnDisable()
        {
            gameplayActions.Disable();
        }

        private void FixedUpdate()
        {
            // tell the playerMotor to move using the value from the movement action
            motor.ProcessMove(gameplayActions.Movement.ReadValue<Vector2>());
        }
    }
}