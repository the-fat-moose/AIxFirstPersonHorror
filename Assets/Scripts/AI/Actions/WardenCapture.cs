using UnityEngine;

namespace Moose
{
    public class WardenCapture : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField] private Transform player;

        [Header("Capture")]
        [SerializeField] private float captureDistance = 1.5f;

        private bool playerCaptured;

        private void Update()
        {
            if (playerCaptured || player == null)
                return;

            CheckForCapture();
        }

        private void CheckForCapture()
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance <= captureDistance)
            {
                CapturePlayer();
            }
        }

        private void CapturePlayer()
        {
            playerCaptured = true;

            Debug.Log("PLAYER CAPTURED");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerDied();
            }
        }
    }
}