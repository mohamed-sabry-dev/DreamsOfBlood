using DreamsOfBlood.Interaction;
using DreamsOfBlood.Investigation;
using DreamsOfBlood.Mall;
using DreamsOfBlood.UI;
using DreamsOfBlood.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamsOfBlood.Core
{
    public static class MainSceneBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnAfterSceneLoad()
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.name != SceneFlowManager.MainSceneName)
            {
                return;
            }

            if (GameStateManager.Instance == null && Object.FindAnyObjectByType<GameStateManager>() == null)
            {
                new GameObject(nameof(GameStateManager)).AddComponent<GameStateManager>();
            }
            else if (GameStateManager.Instance != null && GameStateManager.Instance.IsGameEnded)
            {
                GameStateManager.Instance.InitializeNewGame();
            }

            if (GameHUDController.Instance == null && Object.FindAnyObjectByType<GameHUDController>() == null)
            {
                new GameObject(nameof(GameHUDController)).AddComponent<GameHUDController>();
            }

            if (AudioAtmosphere.Instance == null && Object.FindAnyObjectByType<AudioAtmosphere>() == null)
            {
                new GameObject(nameof(AudioAtmosphere)).AddComponent<AudioAtmosphere>();
            }

            MainSceneBuilder.EnsureBuiltAtRuntime();
        }
    }
}
