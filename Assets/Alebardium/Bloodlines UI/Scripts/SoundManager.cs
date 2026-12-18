using UnityEngine;
using UnityEngine.UI;

namespace BloodlinesUI
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        [Header("Audio Components")]
        [SerializeField] private AudioSource audioSource;
        
        [Header("UI Controls")]
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Slider volumeSlider;
        
        [Header("Default Values")]
        [SerializeField] private float defaultVolume = 0.8f;
        [SerializeField] private bool defaultSoundEnabled = true;
        [SerializeField] private float defaultHoverScale = 0.5f;
        [SerializeField] private float defaultClickScale = 0.7f;
        
        private bool isSoundEnabled = true;
        private float currentVolume = 0.8f;
        private float hoverScale = 0.5f;
        private float clickScale = 0.7f;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                if (transform.parent == null)
                {
                    DontDestroyOnLoad(gameObject);
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            InitializeAudio();
            SetupUIControls();
            SetupAudioSource();
        }
        
        private void InitializeAudio()
        {
            isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", defaultSoundEnabled ? 1 : 0) == 1;
            currentVolume = PlayerPrefs.GetFloat("MasterVolume", defaultVolume);
            hoverScale = PlayerPrefs.GetFloat("HoverScale", defaultHoverScale);
            clickScale = PlayerPrefs.GetFloat("ClickScale", defaultClickScale);
            
            ApplyAudioSettings();
        }
        
        private void SetupUIControls()
        {
            if (soundToggle != null)
            {
                soundToggle.isOn = isSoundEnabled;
                soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
            }
            
            if (volumeSlider != null)
            {
                volumeSlider.value = currentVolume;
                volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
            }
        }
        
        private void SetupAudioSource()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
            
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
        
        public void OnSoundToggleChanged(bool isEnabled)
        {
            isSoundEnabled = isEnabled;
            PlayerPrefs.SetInt("SoundEnabled", isEnabled ? 1 : 0);
            PlayerPrefs.Save();
            
            ApplyAudioSettings();
        }
        
        public void OnVolumeSliderChanged(float volume)
        {
            currentVolume = volume;
            PlayerPrefs.SetFloat("MasterVolume", volume);
            PlayerPrefs.Save();
            
            ApplyAudioSettings();
        }
        
        private void ApplyAudioSettings()
        {
            if (audioSource != null)
            {
                audioSource.volume = isSoundEnabled ? currentVolume : 0f;
            }
        }
        
        public void PlaySound(AudioClip clip, float volume = 1f)
        {
            if (audioSource != null && clip != null && isSoundEnabled)
            {
                audioSource.PlayOneShot(clip, volume);
            }
        }
        
        public void PlayHoverSound(AudioClip clip)
        {
            if (audioSource != null && clip != null && isSoundEnabled)
            {
                audioSource.PlayOneShot(clip, currentVolume * hoverScale);
            }
        }
        
        public void PlayClickSound(AudioClip clip)
        {
            if (audioSource != null && clip != null && isSoundEnabled)
            {
                audioSource.PlayOneShot(clip, currentVolume * clickScale);
            }
        }
        
        public void SetSoundEnabled(bool enabled)
        {
            if (soundToggle != null)
            {
                soundToggle.isOn = enabled;
            }
            else
            {
                OnSoundToggleChanged(enabled);
            }
        }
        
        public void SetVolume(float volume)
        {
            volume = Mathf.Clamp01(volume);
            
            if (volumeSlider != null)
            {
                volumeSlider.value = volume;
            }
            else
            {
                OnVolumeSliderChanged(volume);
            }
        }
        
        public void SetHoverScale(float scale)
        {
            hoverScale = Mathf.Clamp01(scale);
            PlayerPrefs.SetFloat("HoverScale", hoverScale);
            PlayerPrefs.Save();
        }
        
        public void SetClickScale(float scale)
        {
            clickScale = Mathf.Clamp01(scale);
            PlayerPrefs.SetFloat("ClickScale", clickScale);
            PlayerPrefs.Save();
        }
        
        public bool IsSoundEnabled()
        {
            return isSoundEnabled;
        }
        
        public float GetCurrentVolume()
        {
            return currentVolume;
        }
        
        public float GetHoverScale()
        {
            return hoverScale;
        }
        
        public float GetClickScale()
        {
            return clickScale;
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (soundToggle != null)
            {
                soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);
            }
            
            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.RemoveListener(OnVolumeSliderChanged);
            }
        }
    }
}
