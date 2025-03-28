using System;
using System.Collections;
using System.Collections.Generic;
using _Scripts.Audio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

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
        public string GameLevelName;

        public List<GameObject> characters;
        
        [SerializeField] private PlayerInputManager inputManager;
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject victoryScreen;
        [SerializeField] private GameObject looseScreen;
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private GameObject creditMenu;

        //[SerializeField] private Transform CameraMenuAnchor;
        //[SerializeField] private Transform CameraGameAnchor;

        [SerializeField] private Button StartButton;
        [SerializeField] private Button PauseButton;
        [SerializeField] private Button VictoryButton;
        [SerializeField] private Button LooseButton;
        [SerializeField] private Button CreditButton;


        private bool _gameStarted;

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else
            {
                Instance = this;
            }
            //CameraLogic.CameraManager.SetCamera(CameraMenuAnchor);
            StartButton.Select();
            DontDestroyOnLoad(this.gameObject);
        }

        private void Update()
        {
            Time.timeScale = CurrentGameState == GameState.Paused ? 0 : 1;
        }

        public void StartGame()
        {
            _gameStarted = true;
            CurrentGameState = GameState.Game;
            inputManager.EnableJoining();
            mainMenu.SetActive(false);
            //CameraLogic.CameraManager.CameraTransition(CameraGameAnchor);
            SceneManager.LoadScene(GameLevelName, LoadSceneMode.Single);

            var audioList = AudioList.Instance;
            audioList.PlayOneShot(audioList.treeLevelUp,audioList.treeLevelUpVolume);
            audioList.StartMusic(AudioList.Music.Main,true);
        }

        public void Credit()
        {
            creditMenu.SetActive(true);
            mainMenu.SetActive(false);
            CreditButton.Select();
        }

        public void ReturnToMenuFromCredit()
        {
            creditMenu.SetActive(false);
            mainMenu.SetActive(true);
            StartButton.Select();
        }

        public void WinGame()
        {
            CurrentGameState = GameState.End;

            // WIN VISUAL IN GAME
            victoryScreen.SetActive(true);
            VictoryButton.Select();
            Debug.Log("Win");
        }

        public void LoseGame()
        {
            CurrentGameState = GameState.End;

            // LOSE VISUAL IN GAME
            looseScreen.SetActive(true);
            LooseButton.Select();
            Debug.Log("Lose");
            
        }

        public void EndGame()
        {
            AudioList.Instance.StopMusic();
            _gameStarted = false;
            inputManager.DisableJoining();
            foreach (var character in characters)
            {
                Destroy(character);
            }
            characters.Clear();
            //CameraLogic.CameraManager.CameraTransition(CameraGameAnchor);
            victoryScreen.SetActive(true);
            VictoryButton.Select();
            
            // CLEAR THINGS
        }

        public void QuitEndScreen()
        {
            AudioList.Instance.StopMusic();
            
            victoryScreen.SetActive(false);
            looseScreen.SetActive(false);

            mainMenu.SetActive(true);
            CurrentGameState = GameState.Menu;
            StartButton.Select();
            
            PlayUISound();

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
        }
        
        public void QuitGame()
        {
            PlayUISound();
            Application.Quit();
        }

        public void Pause()
        {
            if (!_gameStarted) return;
            
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            AudioList.Instance.PauseMusic(!pauseMenu.activeSelf);
            CurrentGameState = pauseMenu.activeSelf ? GameState.Paused : GameState.Game;
            Time.timeScale = pauseMenu.activeSelf ? 0 : 1;
            PauseButton.Select();
            
            PlayUISound();
        }

        public void QuitToMenu()
        {
            Pause();
            QuitEndScreen();
            StartCoroutine(DelaySelect());
        }

        private IEnumerator DelaySelect()
        {
            yield return new WaitForSeconds(0.2f);
            StartButton.Select();
        }

        private void PlayUISound()
        {
            var audioList = AudioList.Instance;
            audioList.PlayOneShot(audioList.menuClick,audioList.menuClickVolume);
        }
    }
}
