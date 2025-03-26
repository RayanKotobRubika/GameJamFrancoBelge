using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.Player
{
    public class MenuManager : MonoBehaviour
    {
        public static MenuManager Instance;

        public List<GameObject> characters;
        
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject pauseMenu;

        private bool _gameStarted;

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else
            {
                Instance = this;
            }
        }

        public void StartGame()
        {
            _gameStarted = true;
            inputManager.EnableJoining();
            mainMenu.SetActive(false);
        }

        public void EndGame()
        {
            _gameStarted = false;
            inputManager.DisableJoining();
            foreach (var character in characters)
            {
                Destroy(character);
            }
            characters.Clear();
            mainMenu.SetActive(true);
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void Pause()
        {
            if (!_gameStarted) return;
            
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            Time.timeScale = pauseMenu.activeSelf ? 0 : 1;
        }

        public void QuitToMenu()
        {
            Pause();
            EndGame();
        }
    }
}
