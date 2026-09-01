using UnityEngine;
using UnityEngine.InputSystem;

namespace Moose {
    public class InputManager : MonoBehaviour
    {
        private PlayerInput playerInput;
        private PlayerInput.GameplayActions gameplayActions;

        private PlayerMotor motor;
        private PlayerLook look;

        private void Awake()
        {
            playerInput = new PlayerInput();
            gameplayActions = playerInput.Gameplay;

            motor = GetComponent<PlayerMotor>();
            look = GetComponent<PlayerLook>();

            // subscribe to the jump action
            gameplayActions.Jump.performed += ctx => motor.Jump();
            // subscribe to the crouch action
            gameplayActions.Crouch.performed += ctx => motor.Crouch();
            // subscribe to the sprint action
            gameplayActions.Sprint.performed += ctx => motor.Sprint();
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

        private void LateUpdate()
        {
            // tell the playerLook to rotate using the value from the look action
            look.ProcessLook(gameplayActions.Look.ReadValue<Vector2>());
        }
    }
}