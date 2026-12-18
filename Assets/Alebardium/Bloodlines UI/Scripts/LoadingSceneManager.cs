using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace BloodlinesUI
{
    public class LoadingSceneManager : MonoBehaviour
    {
        [Header("Loading Components")]
        [SerializeField] private Slider loadingSlider;
        [SerializeField] private TextMeshProUGUI loadingText;
        [SerializeField] private GameObject[] objectsToHide;
        
        [Header("Animation Settings")]
        [SerializeField] private float loadingDuration = 3f;
        [SerializeField] private float hideDelay = 1f;
        
        [Header("Text Settings")]
        [SerializeField] private string loadingTextFormat = "{0}%";
        
        private Coroutine loadingCoroutine;
        private Coroutine hideCoroutine;
        
        private void Start()
        {
            StartLoading();
        }
        
        public void StartLoading()
        {
            if (loadingCoroutine != null)
            {
                StopCoroutine(loadingCoroutine);
            }
            
            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
            }
            
            loadingCoroutine = StartCoroutine(LoadingAnimation());
            hideCoroutine = StartCoroutine(HideObjectsAfterDelay());
        }
        
        public void StopLoading()
        {
            if (loadingCoroutine != null)
            {
                StopCoroutine(loadingCoroutine);
                loadingCoroutine = null;
            }
            
            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
                hideCoroutine = null;
            }
        }
        
        private IEnumerator LoadingAnimation()
        {
            float elapsedTime = 0f;
            
            while (elapsedTime < loadingDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / loadingDuration;
                
                UpdateSlider(progress);
                UpdateText(progress);
                
                yield return null;
            }
            
            UpdateSlider(1f);
            UpdateText(1f);
        }
        
        private IEnumerator HideObjectsAfterDelay()
        {
            yield return new WaitForSeconds(loadingDuration + hideDelay);
            
            HideObjects();
        }
        
        private void UpdateSlider(float progress)
        {
            if (loadingSlider != null)
            {
                loadingSlider.value = progress;
            }
        }
        
        private void UpdateText(float progress)
        {
            if (loadingText != null)
            {
                int percentage = Mathf.RoundToInt(progress * 100);
                loadingText.text = string.Format(loadingTextFormat, percentage);
            }
        }
        
        private void HideObjects()
        {
            if (objectsToHide != null)
            {
                foreach (GameObject obj in objectsToHide)
                {
                    if (obj != null)
                    {
                        obj.SetActive(false);
                    }
                }
            }
        }
        
        public void ShowObjects()
        {
            if (objectsToHide != null)
            {
                foreach (GameObject obj in objectsToHide)
                {
                    if (obj != null)
                    {
                        obj.SetActive(true);
                    }
                }
            }
        }
        
        public void SetLoadingDuration(float duration)
        {
            loadingDuration = Mathf.Max(0.1f, duration);
        }
        
        public void SetHideDelay(float delay)
        {
            hideDelay = Mathf.Max(0f, delay);
        }
        
        private void OnDestroy()
        {
            StopLoading();
        }
    }
}
