using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace StealAKendama.Core
{
    /// <summary>
    /// Manages scene loading and transitions
    /// </summary>
    public class SceneController : MonoBehaviour
    {
        public static SceneController Instance { get; private set; }

        [Header("Scene Names")]
        public string MainMenuScene = "MainMenu";
        public string ServerLobbyScene = "ServerLobby";
        public string GameWorldScene = "GameWorld";
        public string PlayerBaseScene = "PlayerBase";

        private bool _isLoading = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadMainMenu()
        {
            LoadScene(MainMenuScene);
        }

        public void LoadServerLobby()
        {
            LoadScene(ServerLobbyScene);
        }

        public void LoadGameWorld()
        {
            LoadScene(GameWorldScene);
        }

        public void LoadPlayerBase()
        {
            LoadScene(PlayerBaseScene);
        }

        private void LoadScene(string sceneName)
        {
            if (_isLoading)
            {
                Debug.LogWarning($"SceneController: Already loading a scene, ignoring request for {sceneName}");
                return;
            }

            StartCoroutine(LoadSceneAsync(sceneName));
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            _isLoading = true;

            // TODO: Show loading screen

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;

            // Wait until the scene is almost loaded
            while (asyncLoad.progress < 0.9f)
            {
                // Update loading progress
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                // TODO: Update loading bar
                yield return null;
            }

            // Allow the scene to activate
            asyncLoad.allowSceneActivation = true;

            // Wait for scene to fully load
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            // TODO: Hide loading screen

            _isLoading = false;
            Debug.Log($"SceneController: Loaded scene {sceneName}");
        }

        public void ReloadCurrentScene()
        {
            LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
