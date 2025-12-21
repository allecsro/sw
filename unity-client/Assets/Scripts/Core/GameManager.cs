using UnityEngine;
using StealAKendama.Firebase;

namespace StealAKendama.Core
{
    /// <summary>
    /// Main game manager - handles game state and initialization
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        public GameState CurrentState = GameState.Initializing;

        public enum GameState
        {
            Initializing,
            MainMenu,
            ServerLobby,
            InGame,
            Paused
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            Debug.Log("GameManager: Initializing game...");

            // Wait for Firebase to initialize
            if (FirebaseManager.Instance.IsInitialized)
            {
                OnFirebaseReady();
            }
            else
            {
                FirebaseManager.Instance.OnFirebaseInitialized += OnFirebaseReady;
            }
        }

        private void OnFirebaseReady()
        {
            Debug.Log("GameManager: Firebase ready");

            // Check if user is already signed in
            if (AuthManager.Instance.IsSignedIn)
            {
                OnUserSignedIn();
            }
            else
            {
                // Show main menu / login screen
                SetGameState(GameState.MainMenu);
            }

            // Subscribe to auth events
            AuthManager.Instance.OnUserSignedIn += (user) => OnUserSignedIn();
            AuthManager.Instance.OnUserSignedOut += OnUserSignedOut;
        }

        private void OnUserSignedIn()
        {
            Debug.Log($"GameManager: User signed in - {AuthManager.Instance.UserId}");
            // Load user data and transition to appropriate scene
            SetGameState(GameState.ServerLobby);
        }

        private void OnUserSignedOut()
        {
            Debug.Log("GameManager: User signed out");
            SetGameState(GameState.MainMenu);
        }

        public void SetGameState(GameState newState)
        {
            Debug.Log($"GameManager: State change {CurrentState} -> {newState}");
            CurrentState = newState;

            // Handle state-specific logic
            switch (newState)
            {
                case GameState.MainMenu:
                    // Load main menu scene
                    SceneController.Instance?.LoadMainMenu();
                    break;

                case GameState.ServerLobby:
                    // Load server lobby scene
                    SceneController.Instance?.LoadServerLobby();
                    break;

                case GameState.InGame:
                    // Load game world scene
                    SceneController.Instance?.LoadGameWorld();
                    break;

                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;

                default:
                    Time.timeScale = 1f;
                    break;
            }
        }

        public void PauseGame()
        {
            if (CurrentState == GameState.InGame)
            {
                SetGameState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                SetGameState(GameState.InGame);
                Time.timeScale = 1f;
            }
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnApplicationQuit()
        {
            // Clean up
            if (AuthManager.Instance != null && AuthManager.Instance.IsSignedIn)
            {
                // Update online status to false
                var userId = AuthManager.Instance.UserId;
                // TODO: Set player online status to false in current server
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                // App going to background
                Debug.Log("GameManager: App paused");
            }
            else
            {
                // App coming back to foreground
                Debug.Log("GameManager: App resumed");
            }
        }
    }
}
