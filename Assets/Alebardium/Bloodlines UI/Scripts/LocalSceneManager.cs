using UnityEngine;

namespace BloodlinesUI
{
    public class LocalSceneManager : MonoBehaviour
    {
        [Header("Scene Objects")]
        [SerializeField] private GameObject[] scenes;
        
        [Header("Loading Scene")]
        [SerializeField] private GameObject loadingScene;
        
        private int currentSceneIndex = -1;
        
        public void LoadScene(int sceneId)
        {
            if (sceneId < 0 || sceneId >= scenes.Length)
            {
                return;
            }
            
            if (loadingScene != null)
            {
                loadingScene.SetActive(true);
            }
            
            if (currentSceneIndex >= 0 && currentSceneIndex < scenes.Length)
            {
                scenes[currentSceneIndex].SetActive(false);
            }
            
            scenes[sceneId].SetActive(true);
            currentSceneIndex = sceneId;
            
            if (loadingScene != null)
            {
                loadingScene.SetActive(false);
            }
        }
        
        public void ReloadCurrentScene()
        {
            if (currentSceneIndex >= 0 && currentSceneIndex < scenes.Length)
            {
                LoadScene(currentSceneIndex);
            }
        }
        
        public int GetCurrentSceneIndex()
        {
            return currentSceneIndex;
        }
        
        public int GetScenesCount()
        {
            return scenes.Length;
        }
    }
}
