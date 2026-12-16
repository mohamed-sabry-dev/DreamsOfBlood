using DreamsOfBlood.Player;
using UnityEngine;

namespace DreamsOfBlood.Core
{
    public class AudioAtmosphere : MonoBehaviour
    {
        public static AudioAtmosphere Instance { get; private set; }

        private AudioSource _ambientSource;
        private AudioSource _sfxSource;
        private AudioClip _clueClip;
        private AudioClip _alertClip;
        private AudioClip _unlockClip;
        private AudioClip _stepClip;
        private AudioClip _heartbeatClip;

        private PlayerController _player;
        private float _stepTimer;
        private float _heartbeatTimer;

        private int _lastClueCount;
        private int _lastSuspicion;
        private int _lastAggro;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _ambientSource = gameObject.AddComponent<AudioSource>();
            _ambientSource.loop = true;
            _ambientSource.volume = 0.16f;
            _ambientSource.clip = CreateDroneClip(4f, 55f, 110f);
            _ambientSource.Play();

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = 0.35f;

            _clueClip = CreateToneClip(0.28f, 520f, 780f);
            _alertClip = CreateToneClip(0.35f, 190f, 110f);
            _unlockClip = CreateToneClip(0.18f, 320f, 460f);
            _stepClip = CreateToneClip(0.06f, 110f, 65f);
            _heartbeatClip = CreateToneClip(0.16f, 75f, 48f);
        }

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerController>();
            if (GameStateManager.Instance != null)
            {
                _lastClueCount = GameStateManager.Instance.CollectedClueIds.Count;
                _lastSuspicion = GameStateManager.Instance.Suspicion;
                _lastAggro = GameStateManager.Instance.KillerAggro;
                GameStateManager.Instance.OnStateChanged += OnStateChanged;
                GameStateManager.Instance.OnStatusMessage += OnStatusMessage;
            }
        }

        private void Update()
        {
            if (_player != null && _player.IsMoving)
            {
                float interval = _player.IsCrouching ? 0.62f : (_player.IsSprinting ? 0.30f : 0.44f);
                _stepTimer -= Time.deltaTime;
                if (_stepTimer <= 0f)
                {
                    _stepTimer = interval;
                    _sfxSource.PlayOneShot(_stepClip, _player.IsCrouching ? 0.14f : 0.32f);
                }
            }
            else
            {
                _stepTimer = 0.08f;
            }

            GameStateManager gsm = GameStateManager.Instance;
            if (gsm != null && (gsm.KillerAggro >= 70 || gsm.Suspicion >= 75))
            {
                _heartbeatTimer -= Time.deltaTime;
                if (_heartbeatTimer <= 0f)
                {
                    _heartbeatTimer = 0.75f;
                    _sfxSource.PlayOneShot(_heartbeatClip, 0.45f);
                }
            }
        }

        private void OnDestroy()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnStateChanged -= OnStateChanged;
                GameStateManager.Instance.OnStatusMessage -= OnStatusMessage;
            }
            if (Instance == this) Instance = null;
        }

        private void OnStatusMessage(string msg)
        {
            if (!string.IsNullOrEmpty(msg) && msg.StartsWith("Unlocked"))
            {
                _sfxSource.PlayOneShot(_unlockClip);
            }
        }

        private void OnStateChanged()
        {
            GameStateManager gsm = GameStateManager.Instance;
            if (gsm == null) return;

            if (gsm.CollectedClueIds.Count > _lastClueCount)
            {
                _sfxSource.PlayOneShot(_clueClip);
            }
            else if (gsm.Suspicion > _lastSuspicion + 10 || gsm.KillerAggro > _lastAggro + 10)
            {
                _sfxSource.PlayOneShot(_alertClip);
            }

            _lastClueCount = gsm.CollectedClueIds.Count;
            _lastSuspicion = gsm.Suspicion;
            _lastAggro = gsm.KillerAggro;
        }

        private static AudioClip CreateDroneClip(float duration, float freqA, float freqB)
        {
            int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Sin(Mathf.PI * t / duration);
                float wave = Mathf.Sin(2f * Mathf.PI * freqA * t) * 0.55f +
                             Mathf.Sin(2f * Mathf.PI * freqB * t) * 0.25f +
                             (Mathf.PerlinNoise(t * 12f, 0f) - 0.5f) * 0.08f;
                data[i] = wave * (0.6f + 0.4f * env);
            }
            AudioClip clip = AudioClip.Create("AmbientDrone", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateToneClip(float duration, float startFreq, float endFreq)
        {
            int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float progress = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, progress);
                phase += 2f * Mathf.PI * freq / sampleRate;
                float env = (1f - progress) * Mathf.Min(1f, progress * 10f);
                data[i] = Mathf.Sin(phase) * env * 0.6f;
            }
            AudioClip clip = AudioClip.Create("SfxTone", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
