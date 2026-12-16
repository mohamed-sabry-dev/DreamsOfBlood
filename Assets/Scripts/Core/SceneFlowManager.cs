using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DreamsOfBlood.Core
{
    /// <summary>
    /// Build Settings scene indices matching Assets/Docs/Scene_Flow.md.
    /// </summary>
    public enum GameScene
    {
        StartScene = 0,
        LevelsScene = 1,
        MainScene = 2,
        PauseScene = 3,
        LevelWonScene = 4,
        LevelLostScene = 5
    }

    /// <summary>
    /// Persistent singleton responsible for scene transitions and additive PauseScene loading.
    /// </summary>
    public class SceneFlowManager : MonoBehaviour
    {
        public const string StartSceneName = "StartScene";
        public const string LevelsSceneName = "LevelsScene";
        public const string MainSceneName = "MainScene";
        public const string PauseSceneName = "PauseScene";
        public const string LevelWonSceneName = "LevelWonScene";
        public const string LevelLostSceneName = "LevelLostScene";

        public static SceneFlowManager Instance { get; private set; }

        [Header("Pause Settings")]
        [SerializeField] private bool allowEscapeToggle = true;
        [SerializeField] private bool allowLevelsOverlayKey = true;
        [SerializeField] private bool manageCursorOnPause = true;
        [SerializeField] private string[] pausableSceneNames = { MainSceneName };

        private bool _isPauseOperationInProgress;
        private bool _isLevelsOperationInProgress;
        private CursorLockMode _previousCursorLockMode = CursorLockMode.None;
        private bool _previousCursorVisible = true;

        /// <summary>True while PauseScene is loaded additively and gameplay is paused.</summary>
        public bool IsPaused { get; private set; }

        /// <summary>True while LevelsScene is loaded additively over gameplay.</summary>
        public bool IsLevelsOverlayOpen { get; private set; }

        /// <summary>True while a single-scene transition is in progress.</summary>
        public bool IsTransitioning { get; private set; }

        /// <summary>Raised whenever the game enters (true) or exits (false) the paused state.</summary>
        public event Action<bool> OnPauseStateChanged;

        /// <summary>Raised whenever the additive LevelsScene overlay opens (true) or closes (false).</summary>
        public event Action<bool> OnLevelsOverlayStateChanged;

        /// <summary>Raised before a single-scene transition begins, passing the target scene name.</summary>
        public event Action<string> OnSceneLoadStarted;

        /// <summary>Raised after a single-scene transition finishes, passing the loaded scene name.</summary>
        public event Action<string> OnSceneLoadCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (transform.parent != null)
            {
                transform.SetParent(null);
            }

            DontDestroyOnLoad(gameObject);
            SyncPauseStateWithLoadedScenes();
        }

        private void Update()
        {
            if (IsTransitioning || _isPauseOperationInProgress || _isLevelsOperationInProgress)
            {
                return;
            }

            if (allowEscapeToggle && WasPauseKeyPressedThisFrame())
            {
                if (DreamsOfBlood.UI.GameHUDController.HasModalOpen ||
                    DreamsOfBlood.UI.GameHUDController.LastModalCloseFrame == Time.frameCount)
                {
                    return;
                }

                if (IsLevelsOverlayOpen)
                {
                    CloseLevelsOverlay();
                    return;
                }

                if (IsPaused || IsActiveScenePausable())
                {
                    TogglePause();
                    return;
                }
            }

            if (allowLevelsOverlayKey && WasLevelsKeyPressedThisFrame() && !IsPaused && (IsLevelsOverlayOpen || IsActiveScenePausable()))
            {
                ToggleLevelsOverlay();
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                if (IsPaused || IsLevelsOverlayOpen)
                {
                    Time.timeScale = 1f;
                }

                Instance = null;
            }
        }

        /// <summary>Loads StartScene (Build Index 0).</summary>
        public void LoadStartScene() => LoadScene(StartSceneName);

        /// <summary>Loads LevelsScene (Build Index 1).</summary>
        public void LoadLevelsScene() => LoadScene(LevelsSceneName);

        /// <summary>Loads MainScene (Build Index 2).</summary>
        public void LoadMainScene() => LoadScene(MainSceneName);

        /// <summary>Loads LevelWonScene (Build Index 4).</summary>
        public void LoadLevelWonScene() => LoadScene(LevelWonSceneName);

        /// <summary>Loads LevelLostScene (Build Index 5).</summary>
        public void LoadLevelLostScene() => LoadScene(LevelLostSceneName);

        /// <summary>Reloads the currently active non-pause scene.</summary>
        public void RestartCurrentScene()
        {
            string activeSceneName = SceneManager.GetActiveScene().name;
            if (string.Equals(activeSceneName, PauseSceneName, StringComparison.Ordinal))
            {
                activeSceneName = MainSceneName;
            }

            LoadScene(activeSceneName);
        }

        /// <summary>Loads a scene by enum value. PauseScene always routes through additive PauseGame().</summary>
        public void LoadScene(GameScene scene)
        {
            if (scene == GameScene.PauseScene)
            {
                Debug.LogWarning("[SceneFlowManager] PauseScene must be loaded additively. Routing to PauseGame().");
                PauseGame();
                return;
            }

            LoadScene(scene.ToString());
        }

        /// <summary>Loads a scene by build index. PauseScene index routes through additive PauseGame().</summary>
        public void LoadScene(int buildIndex)
        {
            if (buildIndex == (int)GameScene.PauseScene)
            {
                Debug.LogWarning("[SceneFlowManager] PauseScene must be loaded additively. Routing to PauseGame().");
                PauseGame();
                return;
            }

            if (buildIndex < 0 || buildIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError($"[SceneFlowManager] Invalid scene build index: {buildIndex}.");
                return;
            }

            if (IsTransitioning)
            {
                return;
            }

            string scenePath = SceneUtility.GetScenePathByBuildIndex(buildIndex);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            StartCoroutine(LoadSceneCoroutine(sceneName));
        }

        /// <summary>Loads a scene by name using LoadSceneMode.Single. PauseScene routes through PauseGame().</summary>
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("[SceneFlowManager] Cannot load a null or empty scene name.");
                return;
            }

            if (string.Equals(sceneName, PauseSceneName, StringComparison.Ordinal))
            {
                Debug.LogWarning("[SceneFlowManager] PauseScene must never be loaded via Single mode. Routing to PauseGame().");
                PauseGame();
                return;
            }

            if (IsTransitioning)
            {
                return;
            }

            StartCoroutine(LoadSceneCoroutine(sceneName));
        }

        /// <summary>Toggles additive PauseScene overlay.</summary>
        public void TogglePause()
        {
            if (IsPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }

        /// <summary>Loads PauseScene additively over the current scene and pauses Time.timeScale.</summary>
        public void PauseGame()
        {
            if (IsPaused || IsLevelsOverlayOpen || _isPauseOperationInProgress || _isLevelsOperationInProgress || IsTransitioning)
            {
                return;
            }

            if (!IsActiveScenePausable())
            {
                return;
            }

            StartCoroutine(PauseCoroutine());
        }

        /// <summary>Unloads PauseScene additively and restores Time.timeScale to 1.</summary>
        public void ResumeGame()
        {
            if ((!IsPaused && !IsPauseSceneLoaded()) || _isPauseOperationInProgress || IsTransitioning)
            {
                return;
            }

            StartCoroutine(ResumeCoroutine());
        }

        /// <summary>Toggles additive LevelsScene location overlay.</summary>
        public void ToggleLevelsOverlay()
        {
            if (IsLevelsOverlayOpen || IsLevelsSceneLoaded())
            {
                CloseLevelsOverlay();
            }
            else
            {
                OpenLevelsOverlay();
            }
        }

        /// <summary>Loads LevelsScene additively over MainScene for in-place teleportation.</summary>
        public void OpenLevelsOverlay()
        {
            if (IsLevelsOverlayOpen || IsLevelsSceneLoaded() || IsPaused || _isLevelsOperationInProgress || _isPauseOperationInProgress || IsTransitioning)
            {
                return;
            }

            if (!IsActiveScenePausable())
            {
                return;
            }

            StartCoroutine(OpenLevelsOverlayCoroutine());
        }

        /// <summary>Unloads additive LevelsScene overlay without reloading MainScene.</summary>
        public void CloseLevelsOverlay()
        {
            if ((!IsLevelsOverlayOpen && !IsLevelsSceneLoaded()) || _isLevelsOperationInProgress || IsTransitioning)
            {
                return;
            }

            StartCoroutine(CloseLevelsOverlayCoroutine());
        }

        /// <summary>Exits the application (or stops Play Mode inside the Unity Editor).</summary>
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private IEnumerator LoadSceneCoroutine(string sceneName)
        {
            IsTransitioning = true;
            OnSceneLoadStarted?.Invoke(sceneName);

            if (IsPauseSceneLoaded())
            {
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(PauseSceneName);
                if (unloadOp != null)
                {
                    while (!unloadOp.isDone)
                    {
                        yield return null;
                    }
                }
            }

            if (IsLevelsSceneLoaded())
            {
                AsyncOperation unloadLevelsOp = SceneManager.UnloadSceneAsync(LevelsSceneName);
                if (unloadLevelsOp != null)
                {
                    while (!unloadLevelsOp.isDone)
                    {
                        yield return null;
                    }
                }
            }

            IsPaused = false;
            IsLevelsOverlayOpen = false;
            Time.timeScale = 1f;

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (loadOp == null)
            {
                Debug.LogError($"[SceneFlowManager] Failed to start loading scene '{sceneName}'. Ensure it is registered in Build Settings.");
                IsTransitioning = false;
                yield break;
            }

            while (!loadOp.isDone)
            {
                yield return null;
            }

            IsTransitioning = false;
            OnSceneLoadCompleted?.Invoke(sceneName);
        }

        private IEnumerator PauseCoroutine()
        {
            _isPauseOperationInProgress = true;

            if (manageCursorOnPause)
            {
                _previousCursorLockMode = Cursor.lockState;
                _previousCursorVisible = Cursor.visible;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            Time.timeScale = 0f;

            if (!IsPauseSceneLoaded())
            {
                AsyncOperation loadOp = SceneManager.LoadSceneAsync(PauseSceneName, LoadSceneMode.Additive);
                if (loadOp == null)
                {
                    Debug.LogError($"[SceneFlowManager] Failed to load '{PauseSceneName}' additively. Ensure it is in Build Settings.");
                    Time.timeScale = 1f;
                    RestoreCursorIfManaged();
                    _isPauseOperationInProgress = false;
                    yield break;
                }

                while (!loadOp.isDone)
                {
                    yield return null;
                }
            }

            IsPaused = true;
            _isPauseOperationInProgress = false;
            OnPauseStateChanged?.Invoke(true);
        }

        private IEnumerator ResumeCoroutine()
        {
            _isPauseOperationInProgress = true;

            if (IsPauseSceneLoaded())
            {
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(PauseSceneName);
                if (unloadOp != null)
                {
                    while (!unloadOp.isDone)
                    {
                        yield return null;
                    }
                }
            }

            Time.timeScale = 1f;
            RestoreCursorIfManaged();

            IsPaused = false;
            _isPauseOperationInProgress = false;
            OnPauseStateChanged?.Invoke(false);
        }

        private IEnumerator OpenLevelsOverlayCoroutine()
        {
            _isLevelsOperationInProgress = true;

            if (manageCursorOnPause)
            {
                _previousCursorLockMode = Cursor.lockState;
                _previousCursorVisible = Cursor.visible;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            Time.timeScale = 0f;

            if (!IsLevelsSceneLoaded())
            {
                AsyncOperation loadOp = SceneManager.LoadSceneAsync(LevelsSceneName, LoadSceneMode.Additive);
                if (loadOp == null)
                {
                    Debug.LogError($"[SceneFlowManager] Failed to load '{LevelsSceneName}' additively. Ensure it is in Build Settings.");
                    Time.timeScale = 1f;
                    RestoreCursorIfManaged();
                    _isLevelsOperationInProgress = false;
                    yield break;
                }

                while (!loadOp.isDone)
                {
                    yield return null;
                }
            }

            IsLevelsOverlayOpen = true;
            _isLevelsOperationInProgress = false;
            OnLevelsOverlayStateChanged?.Invoke(true);
        }

        private IEnumerator CloseLevelsOverlayCoroutine()
        {
            _isLevelsOperationInProgress = true;

            if (IsLevelsSceneLoaded())
            {
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(LevelsSceneName);
                if (unloadOp != null)
                {
                    while (!unloadOp.isDone)
                    {
                        yield return null;
                    }
                }
            }

            if (!IsPaused)
            {
                Time.timeScale = 1f;
                RestoreCursorIfManaged();
            }

            IsLevelsOverlayOpen = false;
            _isLevelsOperationInProgress = false;
            OnLevelsOverlayStateChanged?.Invoke(false);
        }

        private void RestoreCursorIfManaged()
        {
            if (!manageCursorOnPause)
            {
                return;
            }

            Cursor.lockState = _previousCursorLockMode;
            Cursor.visible = _previousCursorVisible;
        }

        private bool IsActiveScenePausable()
        {
            string activeScene = SceneManager.GetActiveScene().name;
            if (pausableSceneNames == null || pausableSceneNames.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < pausableSceneNames.Length; i++)
            {
                if (string.Equals(activeScene, pausableSceneNames[i], StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsPauseSceneLoaded()
        {
            Scene pauseScene = SceneManager.GetSceneByName(PauseSceneName);
            return pauseScene.IsValid() && pauseScene.isLoaded;
        }

        private static bool IsLevelsSceneLoaded()
        {
            Scene levelsScene = SceneManager.GetSceneByName(LevelsSceneName);
            return levelsScene.IsValid() && levelsScene.isLoaded && SceneManager.sceneCount > 1;
        }

        private void SyncPauseStateWithLoadedScenes()
        {
            IsPaused = IsPauseSceneLoaded();
            IsLevelsOverlayOpen = IsLevelsSceneLoaded();
            if (!IsPaused && !IsLevelsOverlayOpen)
            {
                Time.timeScale = 1f;
            }
        }

        private static bool WasPauseKeyPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Escape);
#else
            return false;
#endif
        }

        private static bool WasLevelsKeyPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.M);
#else
            return false;
#endif
        }
    }
}
