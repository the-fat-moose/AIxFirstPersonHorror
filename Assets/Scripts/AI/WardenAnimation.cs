
using UnityEngine;

namespace Moose
{
    public class WardenAnimation : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private WardenStateController stateController;

        [Header("Animation Settings")]
        [SerializeField] private float animationSmoothTime = 0.15f;
        [SerializeField] private float movementThreshold = 0.05f;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        private Vector3 previousPosition;

        private void Start()
        {
            previousPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (animator == null || stateController == null)
                return;

            // Calculate how far the Warden moved this frame.
            Vector3 movement = transform.position - previousPosition;
            float distance = movement.magnitude;

            previousPosition = transform.position;

            float targetSpeed = 0f;

            if (distance > movementThreshold * Time.deltaTime)
            {
                if (stateController.CurrentState == WardenState.Chase)
                {
                    targetSpeed = 1f;
                }
                else
                {
                    targetSpeed = 0.5f;
                }
            }

            animator.SetFloat(SpeedHash, targetSpeed, animationSmoothTime, Time.deltaTime);
        }
    }
}
