using UnityEngine;
using UnityEngine.SceneManagement;

namespace Moose
{
    public class MainMenu : MonoBehaviour
    {
        [Header("Instructions")]
        [SerializeField] private GameObject instructionsPanel;

        private void Start()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 1f);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Keep the instructions hidden initially.
            CloseInstructions();
        }

        public void StartGame()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            SceneManager.LoadScene("Scene_World");
        }

        public void OpenInstructions()
        {
            // Display the instructions panel.
            if (instructionsPanel != null)
                instructionsPanel.SetActive(true);
        }

        public void CloseInstructions()
        {
            // Hide the instructions panel.
            if (instructionsPanel != null)
                instructionsPanel.SetActive(false);
        }

        public void QuitGame()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}