using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Moose
{
    public class PauseMenu : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Slider volumeSlider;

        private bool isPaused;

        private void Start()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            isPaused = false;
            pausePanel.SetActive(false);

            float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);

            AudioListener.volume = savedVolume;
            volumeSlider.SetValueWithoutNotify(savedVolume);
        }

        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                TogglePause();
            }
        }

        public void TogglePause()
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        public void PauseGame()
        {
            isPaused = true;

            Time.timeScale = 0f;
            AudioListener.pause = true;

            pausePanel.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ResumeGame()
        {
            isPaused = false;

            Time.timeScale = 1f;
            AudioListener.pause = false;

            pausePanel.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void SetVolume(float volume)
        {
            AudioListener.volume = volume;

            PlayerPrefs.SetFloat("MasterVolume", volume);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            PlayerPrefs.Save();

            SceneManager.LoadScene("Scene_MainMenu");
        }

        private void OnDestroy()
        {
            if (isPaused)
            {
                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
        }
    }
}