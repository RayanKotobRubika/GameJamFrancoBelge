using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Scripts.Player
{
    public class MenuManager : MonoBehaviour
    {
        public static MenuManager Instance;

        public List<GameObject> characters;
        
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject victoryScreen;
        [SerializeField] private GameObject pauseMenu;

        [SerializeField] private Transform CameraMenuAnchor;
        [SerializeField] private Transform CameraGameAnchor;

        [SerializeField] private Button StartButton;
        [SerializeField] private Button PauseButton;
        [SerializeField] private Button VictoryButton;

        private bool _gameStarted;

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else
            {
                Instance = this;
            }
            CameraLogic.CameraManager.SetCamera(CameraMenuAnchor);
            StartButton.Select();
        }

        public void StartGame()
        {
            _gameStarted = true;
            inputManager.EnableJoining();
            mainMenu.SetActive(false);
            CameraLogic.CameraManager.CameraTransition(CameraGameAnchor);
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
            CameraLogic.CameraManager.CameraTransition(CameraGameAnchor);
            victoryScreen.SetActive(true);
            VictoryButton.Select();
        }

        public void QuitVictoryScreen()
        {
            victoryScreen.SetActive(false);
            mainMenu.SetActive(true);
            StartButton.Select();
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
            PauseButton.Select();
        }

        public void QuitToMenu()
        {
            Pause();
            EndGame();
        }

    }
}
