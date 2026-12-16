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

            if (GameStateManager.Instance == null && Object.FindFirstObjectByType<GameStateManager>() == null)
            {
                new GameObject(nameof(GameStateManager)).AddComponent<GameStateManager>();
            }

            if (GameHUDController.Instance == null && Object.FindFirstObjectByType<GameHUDController>() == null)
            {
                new GameObject(nameof(GameHUDController)).AddComponent<GameHUDController>();
            }

            MainSceneBuilder.EnsureBuiltAtRuntime();
        }
    }
}
