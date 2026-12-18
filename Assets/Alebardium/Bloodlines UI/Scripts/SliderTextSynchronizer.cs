using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace BloodlinesUI
{
    public class SliderTextSynchronizer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider slider;
        [SerializeField] private TextMeshProUGUI textComponent;
        
        [Header("Settings")]
        [SerializeField] private bool updateOnStart = true;
        [SerializeField] private string textFormat = "{0}%";
        
        private float lastSliderValue;
        
        private void Start()
        {
            if (slider == null)
                slider = GetComponent<Slider>();
                
            if (updateOnStart)
                UpdateText();
                
            lastSliderValue = slider.value;
        }
        
        private void Update()
        {
            if (slider != null && textComponent != null)
            {
                if (Mathf.Abs(slider.value - lastSliderValue) > 0.001f)
                {
                    UpdateText();
                    lastSliderValue = slider.value;
                }
            }
        }
        
        private void UpdateText()
        {
            if (slider == null || textComponent == null)
                return;
                
            float percentage = Mathf.Round(slider.value * 100f);
            textComponent.text = string.Format(textFormat, percentage);
        }
        
        public void SetSlider(Slider newSlider)
        {
            slider = newSlider;
            if (slider != null)
                lastSliderValue = slider.value;
        }
        
        public void SetTextComponent(TextMeshProUGUI newText)
        {
            textComponent = newText;
        }
        
        public void SetTextFormat(string format)
        {
            textFormat = format;
            UpdateText();
        }
        
        public void ForceUpdateText()
        {
            UpdateText();
        }
    }
}
