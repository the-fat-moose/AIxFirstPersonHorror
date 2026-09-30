using UnityEngine;

namespace Moose
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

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

            Debug.Log("GAME OVER");
        }
    }
}