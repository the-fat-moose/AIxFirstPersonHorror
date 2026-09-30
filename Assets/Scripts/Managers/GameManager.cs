using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Moose
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Player")]
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private PlayerInteract playerInteract;
        [SerializeField] private InputManager inputManager;

        [Header("Death")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration = 1.5f;
        [SerializeField] private float blackScreenDuration = 1f;

        public bool GameOver { get; private set; }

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

            if (inputManager != null)
                inputManager.enabled = false;

            if (playerMotor != null)
                playerMotor.enabled = false;

            if (playerLook != null)
                playerLook.enabled = false;

            if (playerInteract != null)
                playerInteract.enabled = false;

            StartCoroutine(DeathSequence());
        }

        private IEnumerator DeathSequence()
        {
            float timer = 0f;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;

                if (fadePanel != null)
                {
                    fadePanel.alpha = Mathf.Clamp01(timer / fadeDuration);
                }

                yield return null;
            }

            if (fadePanel != null)
                fadePanel.alpha = 1f;

            yield return new WaitForSeconds(blackScreenDuration);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}