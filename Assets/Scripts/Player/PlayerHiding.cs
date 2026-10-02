using UnityEngine;

namespace Moose
{
    public class PlayerHiding : MonoBehaviour
    {
        private CharacterController controller;
        private PlayerMotor motor;

        public bool IsHiding { get; private set; }

        private HidingSpot currentHidingSpot;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            motor = GetComponent<PlayerMotor>();
        }

        public void EnterHiding(HidingSpot hidingSpot, Transform hidePosition)
        {
            if (IsHiding || hidePosition == null)
                return;

            currentHidingSpot = hidingSpot;

            MovePlayerTo(hidePosition);

            IsHiding = true;

            if (motor != null)
                motor.SetMovementEnabled(false);
        }

        public void ExitHiding()
        {
            if (!IsHiding || currentHidingSpot == null)
                return;

            MovePlayerTo(currentHidingSpot.ReturnPosition);

            IsHiding = false;

            if (motor != null)
                motor.SetMovementEnabled(true);

            currentHidingSpot = null;
        }

        private void MovePlayerTo(Transform target)
        {
            if (controller != null)
                controller.enabled = false;

            transform.position = target.position;
            transform.rotation = target.rotation;

            if (controller != null)
                controller.enabled = true;
        }
    }
}