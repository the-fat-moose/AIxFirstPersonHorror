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

        [Header("Warden")]
        [SerializeField] private WardenStateController wardenStateController;

        [Header("Death")]
        [SerializeField] private CanvasGroup fadePanel;
        [SerializeField] private float fadeDuration = 1.5f;
        [SerializeField] private float blackScreenDuration = 1f;

        [Header("Capture Audio")]
        [SerializeField] private AudioSource captureAudioSource;
        [SerializeField] private AudioClip captureClip;
        [SerializeField] private float captureVolume = 0.8f;

        [Header("Win")]
        [SerializeField] private GameObject winText;

        public bool GameOver { get; private set; }
        public bool GameWon { get; private set; }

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

            DisablePlayerControls();

            // Stop all Warden movement and AI behavior.
            if (wardenStateController != null)
                wardenStateController.Shutdown();

            // Play the capture sound after stopping pursuit audio.
            if (captureAudioSource != null && captureClip != null)
                captureAudioSource.PlayOneShot(captureClip, captureVolume);

            StartCoroutine(DeathSequence());
        }

        public void PlayerWon()
        {
            if (GameOver)
                return;

            GameOver = true;
            GameWon = true;

            DisablePlayerControls();

            // Stop all Warden movement and AI behavior.
            if (wardenStateController != null)
                wardenStateController.Shutdown();

            StartCoroutine(WinSequence());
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

        private IEnumerator WinSequence()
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

            if (winText != null)
                winText.SetActive(true);
        }

        private void DisablePlayerControls()
        {
            if (inputManager != null)
                inputManager.enabled = false;

            if (playerMotor != null)
            {
                // Prevent further movement and footstep generation.
                playerMotor.SetMovementEnabled(false);
                playerMotor.enabled = false;
            }

            if (playerLook != null)
                playerLook.enabled = false;

            if (playerInteract != null)
                playerInteract.enabled = false;
        }
    }
}