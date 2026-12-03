using UnityEngine;
using UnityEngine.SceneManagement;

namespace Moose
{
    public class MainMenu : MonoBehaviour
    {
        private void Start()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 1f);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void StartGame()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            SceneManager.LoadScene("Scene_World");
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