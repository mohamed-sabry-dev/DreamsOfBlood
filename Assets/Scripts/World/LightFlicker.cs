using UnityEngine;

namespace DreamsOfBlood.World
{
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] private float minIntensity = 4.5f;
        [SerializeField] private float maxIntensity = 9.5f;
        [SerializeField] private float speed = 7.5f;

        private Light _light;
        private float _seed;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _seed = Random.Range(0f, 100f);
        }

        private void Update()
        {
            if (_light == null) return;
            float n = Mathf.PerlinNoise(_seed, Time.time * speed);
            _light.intensity = Mathf.Lerp(minIntensity, maxIntensity, n);
        }
    }
}
