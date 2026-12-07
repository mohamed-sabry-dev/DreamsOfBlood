using System;
using DreamsOfBlood.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DreamsOfBlood.UI
{
    /// <summary>
    /// Identifies which UI scene layout a UIManager instance controls.
    /// </summary>
    public enum UIScreenMode
    {
        AutoDetect = 0,
        StartMenu = 1,
        LevelsMenu = 2,
        PauseMenu = 3,
        LevelWon = 4,
        LevelLost = 5
    }

    /// <summary>
    /// Connects Bloodlines UI buttons and text elements to SceneFlowManager transitions across all 5 UI scenes.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public const string SelectedFloorPrefKey = "DreamsOfBlood_SelectedFloor";
        public const string LastScorePrefKey = "DreamsOfBlood_LastScore";
        public const string LastTimeSecondsPrefKey = "DreamsOfBlood_LastTimeSeconds";

        [Header("Scene Configuration")]
        [SerializeField] private UIScreenMode screenMode = UIScreenMode.AutoDetect;
        [SerializeField] private GameScene nextLevelTargetScene = GameScene.LevelsScene;

        [Header("StartScene Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button levelsButton;
        [SerializeField] private Button quitButton;

        [Header("LevelsScene Buttons")]
        [SerializeField] private Button floor1Button;
        [SerializeField] private Button floor2Button;
        [SerializeField] private Button floor3Button;
        [SerializeField] private Button floor4Button;
        [SerializeField] private Button backButton;

        [Header("PauseScene Buttons")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;

        [Header("LevelWonScene UI")]
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private Button nextLevelButton;

        [Header("LevelLostScene Buttons")]
        [SerializeField] private Button retryButton;

        [Header("Shared Navigation")]
        [SerializeField] private Button mainMenuButton;

        private UIScreenMode _resolvedMode;

        /// <summary>Floor number (1-4) most recently selected in LevelsScene.</summary>
        public static int SelectedStartingFloor { get; private set; } = 1;

        private void Awake()
        {
            _resolvedMode = ResolveScreenMode();
            EnsureSceneFlowManager();
            HandleAdditivePauseSceneComponents();
            RegisterButtonListeners();
            PopulateDynamicText();
        }

        private void OnDestroy()
        {
            UnregisterButtonListeners();
        }

        public void OnPlayClicked()
        {
            SelectFloor(1);
            EnsureSceneFlowManager().LoadMainScene();
        }

        public void OnLevelsClicked()
        {
            EnsureSceneFlowManager().LoadLevelsScene();
        }

        public void OnQuitClicked()
        {
            EnsureSceneFlowManager().QuitGame();
        }

        public void OnFloorSelected(int floorNumber)
        {
            SelectFloor(floorNumber);
            EnsureSceneFlowManager().LoadMainScene();
        }

        public void OnBackClicked()
        {
            EnsureSceneFlowManager().LoadStartScene();
        }

        public void OnResumeClicked()
        {
            EnsureSceneFlowManager().ResumeGame();
        }

        public void OnRestartClicked()
        {
            EnsureSceneFlowManager().RestartCurrentScene();
        }

        public void OnMainMenuClicked()
        {
            EnsureSceneFlowManager().LoadStartScene();
        }

        public void OnNextLevelClicked()
        {
            EnsureSceneFlowManager().LoadScene(nextLevelTargetScene);
        }

        public void OnRetryClicked()
        {
            EnsureSceneFlowManager().LoadMainScene();
        }

        /// <summary>Updates the win summary text with score and completion time.</summary>
        public void SetVictorySummary(int score, float elapsedSeconds)
        {
            if (summaryText == null)
            {
                return;
            }

            int totalSeconds = Mathf.Max(0, Mathf.RoundToInt(elapsedSeconds));
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            summaryText.text = $"Score: {score:N0}   |   Time: {minutes:00}:{seconds:00}";
        }

        private static void SelectFloor(int floorNumber)
        {
            SelectedStartingFloor = Mathf.Clamp(floorNumber, 1, 4);
            PlayerPrefs.SetInt(SelectedFloorPrefKey, SelectedStartingFloor);
            PlayerPrefs.Save();
        }

        private static SceneFlowManager EnsureSceneFlowManager()
        {
            if (SceneFlowManager.Instance != null)
            {
                return SceneFlowManager.Instance;
            }

            SceneFlowManager existing = FindFirstObjectByType<SceneFlowManager>();
            if (existing != null)
            {
                return existing;
            }

            GameObject managerObject = new GameObject(nameof(SceneFlowManager));
            return managerObject.AddComponent<SceneFlowManager>();
        }

        private UIScreenMode ResolveScreenMode()
        {
            if (screenMode != UIScreenMode.AutoDetect)
            {
                return screenMode;
            }

            string sceneName = gameObject.scene.name;
            if (string.Equals(sceneName, SceneFlowManager.StartSceneName, StringComparison.Ordinal))
            {
                return UIScreenMode.StartMenu;
            }
            if (string.Equals(sceneName, SceneFlowManager.LevelsSceneName, StringComparison.Ordinal))
            {
                return UIScreenMode.LevelsMenu;
            }
            if (string.Equals(sceneName, SceneFlowManager.PauseSceneName, StringComparison.Ordinal))
            {
                return UIScreenMode.PauseMenu;
            }
            if (string.Equals(sceneName, SceneFlowManager.LevelWonSceneName, StringComparison.Ordinal))
            {
                return UIScreenMode.LevelWon;
            }
            if (string.Equals(sceneName, SceneFlowManager.LevelLostSceneName, StringComparison.Ordinal))
            {
                return UIScreenMode.LevelLost;
            }

            return UIScreenMode.StartMenu;
        }

        /// <summary>
        /// When PauseScene is loaded additively over MainScene, suppress duplicate cameras,
        /// AudioListeners, and EventSystems belonging only to the PauseScene overlay.
        /// </summary>
        private void HandleAdditivePauseSceneComponents()
        {
            if (_resolvedMode != UIScreenMode.PauseMenu || SceneManager.sceneCount <= 1)
            {
                return;
            }

            Scene pauseScene = gameObject.scene;
            GameObject[] rootObjects = pauseScene.GetRootGameObjects();
            for (int i = 0; i < rootObjects.Length; i++)
            {
                Camera[] cameras = rootObjects[i].GetComponentsInChildren<Camera>(true);
                for (int c = 0; c < cameras.Length; c++)
                {
                    cameras[c].enabled = false;
                }

                AudioListener[] listeners = rootObjects[i].GetComponentsInChildren<AudioListener>(true);
                for (int l = 0; l < listeners.Length; l++)
                {
                    listeners[l].enabled = false;
                }

                if (EventSystem.current != null && EventSystem.current.gameObject.scene != pauseScene)
                {
                    EventSystem[] pauseEventSystems = rootObjects[i].GetComponentsInChildren<EventSystem>(true);
                    for (int e = 0; e < pauseEventSystems.Length; e++)
                    {
                        pauseEventSystems[e].gameObject.SetActive(false);
                    }
                }
            }
        }

        private void PopulateDynamicText()
        {
            if (_resolvedMode != UIScreenMode.LevelWon || summaryText == null)
            {
                return;
            }

            if (PlayerPrefs.HasKey(LastScorePrefKey) || PlayerPrefs.HasKey(LastTimeSecondsPrefKey))
            {
                int score = PlayerPrefs.GetInt(LastScorePrefKey, 1000);
                float elapsed = PlayerPrefs.GetFloat(LastTimeSecondsPrefKey, 0f);
                SetVictorySummary(score, elapsed);
            }
        }

        private void RegisterButtonListeners()
        {
            if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
            if (levelsButton != null) levelsButton.onClick.AddListener(OnLevelsClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);

            if (floor1Button != null) floor1Button.onClick.AddListener(OnFloor1Clicked);
            if (floor2Button != null) floor2Button.onClick.AddListener(OnFloor2Clicked);
            if (floor3Button != null) floor3Button.onClick.AddListener(OnFloor3Clicked);
            if (floor4Button != null) floor4Button.onClick.AddListener(OnFloor4Clicked);
            if (backButton != null) backButton.onClick.AddListener(OnBackClicked);

            if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);

            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (retryButton != null) retryButton.onClick.AddListener(OnRetryClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void UnregisterButtonListeners()
        {
            if (playButton != null) playButton.onClick.RemoveListener(OnPlayClicked);
            if (levelsButton != null) levelsButton.onClick.RemoveListener(OnLevelsClicked);
            if (quitButton != null) quitButton.onClick.RemoveListener(OnQuitClicked);

            if (floor1Button != null) floor1Button.onClick.RemoveListener(OnFloor1Clicked);
            if (floor2Button != null) floor2Button.onClick.RemoveListener(OnFloor2Clicked);
            if (floor3Button != null) floor3Button.onClick.RemoveListener(OnFloor3Clicked);
            if (floor4Button != null) floor4Button.onClick.RemoveListener(OnFloor4Clicked);
            if (backButton != null) backButton.onClick.RemoveListener(OnBackClicked);

            if (resumeButton != null) resumeButton.onClick.RemoveListener(OnResumeClicked);
            if (restartButton != null) restartButton.onClick.RemoveListener(OnRestartClicked);

            if (nextLevelButton != null) nextLevelButton.onClick.RemoveListener(OnNextLevelClicked);
            if (retryButton != null) retryButton.onClick.RemoveListener(OnRetryClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }

        private void OnFloor1Clicked() => OnFloorSelected(1);
        private void OnFloor2Clicked() => OnFloorSelected(2);
        private void OnFloor3Clicked() => OnFloorSelected(3);
        private void OnFloor4Clicked() => OnFloorSelected(4);
    }
}
