using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace BloodlinesUI
{
    public class ToggleSFX : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
    {
        [Header("Sound Effects")]
        [SerializeField] private AudioClip hoverSound;
        [SerializeField] private AudioClip clickSound;
        
        [Header("Settings")]
        [SerializeField] private bool playHoverSound = true;
        [SerializeField] private bool playClickSound = true;
        
        private Toggle toggle;
        
        private void Start()
        {
            toggle = GetComponent<Toggle>();
        }
        
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (playHoverSound && hoverSound != null && toggle != null && toggle.interactable)
            {
                if (SoundManager.Instance != null && SoundManager.Instance.IsSoundEnabled())
                {
                    SoundManager.Instance.PlayHoverSound(hoverSound);
                }
            }
        }
        
        public void OnPointerDown(PointerEventData eventData)
        {
            if (playClickSound && clickSound != null && toggle != null && toggle.interactable)
            {
                if (SoundManager.Instance != null && SoundManager.Instance.IsSoundEnabled())
                {
                    SoundManager.Instance.PlayClickSound(clickSound);
                }
            }
        }
        
        public void SetHoverSound(AudioClip clip)
        {
            hoverSound = clip;
        }
        
        public void SetClickSound(AudioClip clip)
        {
            clickSound = clip;
        }
        
        public void SetHoverSoundEnabled(bool enabled)
        {
            playHoverSound = enabled;
        }
        
        public void SetClickSoundEnabled(bool enabled)
        {
            playClickSound = enabled;
        }
        
        public void PlayHoverSound()
        {
            if (playHoverSound && hoverSound != null)
            {
                if (SoundManager.Instance != null && SoundManager.Instance.IsSoundEnabled())
                {
                    SoundManager.Instance.PlayHoverSound(hoverSound);
                }
            }
        }
        
        public void PlayClickSound()
        {
            if (playClickSound && clickSound != null)
            {
                if (SoundManager.Instance != null && SoundManager.Instance.IsSoundEnabled())
                {
                    SoundManager.Instance.PlayClickSound(clickSound);
                }
            }
        }
    }
}
