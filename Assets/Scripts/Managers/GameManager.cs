using UnityEngine;

namespace Moose
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public bool GameOver { get; private set; }

        [Header("Player")]
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private PlayerInteract playerInteract;
        [SerializeField] private InputManager inputManager;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void PlayerDied()
        {
            if (GameOver)
                return;

            GameOver = true;

            if (playerMotor != null)
                playerMotor.enabled = false;

            if (playerLook != null)
                playerLook.enabled = false;

            if (playerInteract != null)
                playerInteract.enabled = false;
            
            if (inputManager != null)
                inputManager.enabled = false;

            Debug.Log("GAME OVER");
        }
    }
}