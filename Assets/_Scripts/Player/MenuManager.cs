using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.Player
{
    public enum GameState
    {
        Menu,
        Game,
        Paused,
        End
    }
    
    
    public class MenuManager : MonoBehaviour
    {
        public static MenuManager Instance;
        
        public GameState CurrentGameState { get; private set; } = GameState.Menu;

        public List<GameObject> characters;
        
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject victoryScreen;
        [SerializeField] private GameObject pauseMenu;

        [SerializeField] private Transform CameraMenuAnchor;
        [SerializeField] private Transform CameraGameAnchor;

        private bool _gameStarted;

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else
            {
                Instance = this;
            }
            CameraLogic.CameraManager.SetCamera(CameraMenuAnchor);
        }

        private void Update()
        {
            Time.timeScale = CurrentGameState == GameState.Menu ? 0 : 1;
        }

        public void StartGame()
        {
            _gameStarted = true;
            CurrentGameState = GameState.Game;
            inputManager.EnableJoining();
            mainMenu.SetActive(false);
            CameraLogic.CameraManager.CameraTransition(CameraGameAnchor);
        }

        public void WinGame()
        {
            CurrentGameState = GameState.End;
        }

        public void LoseGame()
        {
            CurrentGameState = GameState.End;
            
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
        }

        public void QuitVictoryScreen()
        {
            victoryScreen.SetActive(false);
            mainMenu.SetActive(true);
            CurrentGameState = GameState.Menu;
        }
        
        public void QuitGame()
        {
            Application.Quit();
        }

        public void Pause()
        {
            if (!_gameStarted) return;
            
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            CurrentGameState = pauseMenu.activeSelf ? GameState.Paused : GameState.Game;
            Time.timeScale = pauseMenu.activeSelf ? 0 : 1;
        }

        public void QuitToMenu()
        {
            Pause();
            EndGame();
        }
    }
}
