using System;
using DreamsOfBlood.Core;
using DreamsOfBlood.World;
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
        [SerializeField] private Button mallButton;
        [SerializeField] private Button victimApartmentButton;
        [SerializeField] private Button killerApartmentButton;
        [SerializeField] private Button policeStationButton;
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
            HandleAdditiveOverlayComponents();
            RegisterButtonListeners();
            PopulateDynamicText();
        }

        private void OnDestroy()
        {
            UnregisterButtonListeners();
        }

        public void OnPlayClicked()
        {
            GameStateManager.Instance?.InitializeNewGame();
            SelectLocation(ZoneId.Mall);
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
            OnLocationSelected((ZoneId)Mathf.Clamp(floorNumber - 1, 0, 3));
        }

        public void OnLocationSelected(ZoneId zone)
        {
            SelectLocation(zone);
            Scene mainScene = SceneManager.GetSceneByName(SceneFlowManager.MainSceneName);
            if (mainScene.IsValid() && mainScene.isLoaded)
            {
                ZoneRegistry.TeleportActivePlayer(zone);
                EnsureSceneFlowManager().CloseLevelsOverlay();
            }
            else
            {
                EnsureSceneFlowManager().LoadMainScene();
            }
        }

        public void OnBackClicked()
        {
            Scene mainScene = SceneManager.GetSceneByName(SceneFlowManager.MainSceneName);
            if (SceneManager.sceneCount > 1 && mainScene.IsValid() && mainScene.isLoaded)
            {
                EnsureSceneFlowManager().CloseLevelsOverlay();
            }
            else
            {
                EnsureSceneFlowManager().LoadStartScene();
            }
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
            GameStateManager.Instance?.InitializeNewGame();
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
            string reasonPrefix = !string.IsNullOrEmpty(GameStateManager.LastEndSummary)
                ? $"{GameStateManager.LastEndSummary}\n"
                : string.Empty;
            summaryText.text = $"{reasonPrefix}Score: {score:N0}   |   Time: {minutes:00}:{seconds:00}";
        }

        private static void SelectLocation(ZoneId zone)
        {
            SelectedStartingFloor = (int)zone + 1;
            ZoneRegistry.SetPendingZone(zone);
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
        /// When PauseScene or LevelsScene is loaded additively over MainScene, suppress duplicate
        /// cameras, AudioListeners, and EventSystems belonging only to the overlay scene.
        /// </summary>
        private void HandleAdditiveOverlayComponents()
        {
            if ((_resolvedMode != UIScreenMode.PauseMenu && _resolvedMode != UIScreenMode.LevelsMenu) || SceneManager.sceneCount <= 1)
            {
                return;
            }

            Scene overlayScene = gameObject.scene;
            GameObject[] rootObjects = overlayScene.GetRootGameObjects();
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

                if (EventSystem.current != null && EventSystem.current.gameObject.scene != overlayScene)
                {
                    EventSystem[] overlayEventSystems = rootObjects[i].GetComponentsInChildren<EventSystem>(true);
                    for (int e = 0; e < overlayEventSystems.Length; e++)
                    {
                        overlayEventSystems[e].gameObject.SetActive(false);
                    }
                }
            }
        }

        private void PopulateDynamicText()
        {
            if ((_resolvedMode != UIScreenMode.LevelWon && _resolvedMode != UIScreenMode.LevelLost) || summaryText == null)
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

            if (mallButton != null) mallButton.onClick.AddListener(OnMallClicked);
            if (victimApartmentButton != null) victimApartmentButton.onClick.AddListener(OnVictimApartmentClicked);
            if (killerApartmentButton != null) killerApartmentButton.onClick.AddListener(OnKillerApartmentClicked);
            if (policeStationButton != null) policeStationButton.onClick.AddListener(OnPoliceStationClicked);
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

            if (mallButton != null) mallButton.onClick.RemoveListener(OnMallClicked);
            if (victimApartmentButton != null) victimApartmentButton.onClick.RemoveListener(OnVictimApartmentClicked);
            if (killerApartmentButton != null) killerApartmentButton.onClick.RemoveListener(OnKillerApartmentClicked);
            if (policeStationButton != null) policeStationButton.onClick.RemoveListener(OnPoliceStationClicked);
            if (backButton != null) backButton.onClick.RemoveListener(OnBackClicked);

            if (resumeButton != null) resumeButton.onClick.RemoveListener(OnResumeClicked);
            if (restartButton != null) restartButton.onClick.RemoveListener(OnRestartClicked);

            if (nextLevelButton != null) nextLevelButton.onClick.RemoveListener(OnNextLevelClicked);
            if (retryButton != null) retryButton.onClick.RemoveListener(OnRetryClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }

        private void OnMallClicked() => OnLocationSelected(ZoneId.Mall);
        private void OnVictimApartmentClicked() => OnLocationSelected(ZoneId.VictimApartment);
        private void OnKillerApartmentClicked() => OnLocationSelected(ZoneId.KillerApartment);
        private void OnPoliceStationClicked() => OnLocationSelected(ZoneId.PoliceStation);
    }
}
