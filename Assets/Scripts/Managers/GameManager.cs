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

        [Header("Scene Introduction")]
        [SerializeField] private float fadeInDuration = 1.5f;

        private Coroutine fadeInCoroutine;

        [Header("Capture Audio")]
        [SerializeField] private AudioSource captureAudioSource;
        [SerializeField] private AudioClip captureClip;
        [SerializeField] private float captureVolume = 0.8f;

        [Header("Win")]
        [SerializeField] private GameObject winText;
        [SerializeField] private float winScreenDuration = 5f;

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

        private void Start()
        {
            // Begin gameplay with a fade from black.
            if (fadePanel != null && !GameOver)
                fadeInCoroutine = StartCoroutine(FadeInSequence());
        }

        public void PlayerDied()
        {
            if (GameOver)
                return;

            GameOver = true;

            StopFadeIn();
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

            StopFadeIn();
            DisablePlayerControls();

            // Stop all Warden movement and AI behavior.
            if (wardenStateController != null)
                wardenStateController.Shutdown();

            StartCoroutine(WinSequence());
        }

        private IEnumerator FadeInSequence()
        {
            // Begin with a completely black screen.
            fadePanel.alpha = 1f;

            float timer = 0f;

            while (timer < fadeInDuration)
            {
                timer += Time.deltaTime;

                // Gradually reveal the gameplay scene.
                fadePanel.alpha = 1f - Mathf.Clamp01(timer / fadeInDuration);

                yield return null;
            }

            // Ensure the fade panel is completely transparent.
            fadePanel.alpha = 0f;
            fadeInCoroutine = null;
        }

        private void StopFadeIn()
        {
            // Prevent the introductory fade from conflicting with game over sequences.
            if (fadeInCoroutine != null)
            {
                StopCoroutine(fadeInCoroutine);
                fadeInCoroutine = null;
            }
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

            // Allow the player to read the escape message.
            yield return new WaitForSecondsRealtime(winScreenDuration);

            // Return to the main menu after a successful escape.
            SceneManager.LoadScene("Scene_MainMenu");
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