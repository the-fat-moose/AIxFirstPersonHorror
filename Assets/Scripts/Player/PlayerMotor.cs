using UnityEngine;

namespace Moose {
    public class PlayerMotor : MonoBehaviour
    {
        private CharacterController controller;
        private Vector3 playerVelocity;
        
        [Header("Movement")]
        public float speed = 5f;

        [Header("Gravity")]
        private bool isGrounded;
        public float gravity = -9.8f;

        [Header("Jumping")]
        public float jumpHeight = 1.5f;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            isGrounded = controller.isGrounded;
        }

        // receive inputs from InputManager.cs and apply them to the character controller
        public void ProcessMove(Vector2 input)
        {   
            // Apply Movement
            Vector3 moveDirection = Vector3.zero;
            moveDirection.x = input.x;
            moveDirection.z = input.y;

            controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);

            // Apply Gravity
            playerVelocity.y += gravity * Time.deltaTime;

            if (isGrounded && playerVelocity.y < 0)
                playerVelocity.y = -2f;
            
            controller.Move(playerVelocity * Time.deltaTime);
        }

        public void Jump()
        {
            if (isGrounded)
            {
                playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
            }
        }
    }
}