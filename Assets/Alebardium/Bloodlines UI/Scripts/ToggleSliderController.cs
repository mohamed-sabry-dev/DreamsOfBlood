using UnityEngine;
using UnityEngine.UI;

namespace BloodlinesUI
{
    public class ToggleSliderController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Toggle toggle;
        [SerializeField] private Slider slider;
        
        [Header("Settings")]
        [SerializeField] private bool saveValueOnStart = true;
        
        private float originalSliderValue;
        private bool isInitialized = false;
        
        private void Start()
        {
            InitializeComponents();
            
            if (saveValueOnStart)
            {
                SaveOriginalValue();
            }
            
            SubscribeToToggleEvents();
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromToggleEvents();
        }
        
        private void InitializeComponents()
        {
            if (toggle == null)
            {
                toggle = GetComponent<Toggle>();
            }
            
            if (slider == null)
            {
                slider = GetComponentInChildren<Slider>();
            }
            
            if (toggle == null)
            {
                Debug.LogError("[ToggleSliderController] Toggle component not found!");
                return;
            }
            
            if (slider == null)
            {
                Debug.LogError("[ToggleSliderController] Slider component not found!");
                return;
            }
            
            isInitialized = true;
        }
        
        public void SaveOriginalValue()
        {
            if (!isInitialized) return;
            
            originalSliderValue = slider.value;
            Debug.Log($"[ToggleSliderController] Original slider value saved: {originalSliderValue}");
        }
        
        private void SubscribeToToggleEvents()
        {
            if (!isInitialized) return;
            
            toggle.onValueChanged.AddListener(OnToggleValueChanged);
            slider.onValueChanged.AddListener(OnSliderValueChanged);
        }
        
        private void UnsubscribeFromToggleEvents()
        {
            if (toggle != null)
            {
                toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
            }
            
            if (slider != null)
            {
                slider.onValueChanged.RemoveListener(OnSliderValueChanged);
            }
        }
        
        private void OnToggleValueChanged(bool isOn)
        {
            if (!isInitialized) return;
            
            if (isOn)
            {
                RestoreSliderValue();
            }
            else
            {
                SetSliderToZero();
            }
        }
        
        private void OnSliderValueChanged(float value)
        {
            if (!isInitialized) return;
            
            if (toggle.isOn)
            {
                originalSliderValue = value;
                Debug.Log($"[ToggleSliderController] Original value updated to: {originalSliderValue}");
            }
        }
        
        public void SetSliderToZero()
        {
            if (!isInitialized) return;
            
            slider.value = 0f;
            Debug.Log("[ToggleSliderController] Slider set to zero");
        }
        
        public void RestoreSliderValue()
        {
            if (!isInitialized) return;
            
            slider.value = originalSliderValue;
            Debug.Log($"[ToggleSliderController] Slider restored to original value: {originalSliderValue}");
        }
        
        public void SetOriginalValue(float value)
        {
            originalSliderValue = Mathf.Clamp(value, slider.minValue, slider.maxValue);
            Debug.Log($"[ToggleSliderController] Original value set to: {originalSliderValue}");
        }
        
        public float GetOriginalValue()
        {
            return originalSliderValue;
        }
        
        public void UpdateSliderState()
        {
            if (!isInitialized) return;
            
            if (toggle.isOn)
            {
                RestoreSliderValue();
            }
            else
            {
                SetSliderToZero();
            }
        }
    }
}
