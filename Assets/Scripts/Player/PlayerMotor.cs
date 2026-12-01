using UnityEngine;

namespace Moose {
    public class PlayerMotor : MonoBehaviour
    {
        private CharacterController controller;
        private Vector3 playerVelocity;
        
        [Header("Movement")]
        public float walkSpeed = 5f;
        public float speed = 5f;

        [Header("Gravity")]
        public float gravity = -9.8f;
        private bool isGrounded;

        [Header("Jumping")]
        public float jumpHeight = 1.5f;

        [Header("Crouching")]
        private bool crouching = false;
        private bool lerpCrouch;
        private float crouchTimer = 0f;

        [Header("Sprinting")]
        public float sprintSpeed = 8f;
        private bool sprinting = false;

        private bool movementEnabled = true;

        public bool IsCrouching => crouching;
        public bool IsSprinting => sprinting;
        public bool MovementEnabled => movementEnabled;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            isGrounded = controller.isGrounded;

            HandleCrouchTransition();
        }

        // receive inputs from InputManager.cs and apply them to the character controller
        public void ProcessMove(Vector2 input)
        {
            if (!movementEnabled)
                return;

            // Calculate horizontal movement based on player input.
            Vector3 moveDirection = Vector3.zero;
            moveDirection.x = input.x;
            moveDirection.z = input.y;

            // Convert local movement into world-space movement.
            Vector3 horizontalMovement = transform.TransformDirection(moveDirection) * speed;

            // Apply gravity to the player's vertical velocity.
            playerVelocity.y += gravity * Time.deltaTime;

            // Maintain contact with the ground while grounded.
            if (isGrounded && playerVelocity.y < 0)
                playerVelocity.y = -2f;

            // Combine horizontal and vertical movement into a single movement vector.
            Vector3 finalMovement = horizontalMovement + playerVelocity;

            // Apply movement once to preserve both horizontal and vertical velocity.
            controller.Move(finalMovement * Time.deltaTime);
        }

        public void Jump()
        {
            if (isGrounded)
            {
                playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
            }
        }

        public void Crouch()
        {
            crouching = !crouching; // crouch input is a toggle, not a hold
            crouchTimer = 0f;
            lerpCrouch = true;
        }

        // handles the lerp from standing to crouching
        private void HandleCrouchTransition()
        {
            if (lerpCrouch)
            {
                crouchTimer += Time.deltaTime;
                float p = crouchTimer / 1;
                p *= p;
                if (crouching)
                    controller.height = Mathf.Lerp(controller.height, 1, p); // crouching
                else
                    controller.height = Mathf.Lerp(controller.height, 2, p); // standing
                
                if (p > 1)
                {
                    lerpCrouch = false;
                    crouchTimer = 0f;
                }
            }
        }
    
        public void Sprint()
        {
            sprinting = !sprinting; // sprint input is a toggle, not a hold

            if (sprinting)
                speed = sprintSpeed;
            else
                speed = walkSpeed;
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
        }
    }
}