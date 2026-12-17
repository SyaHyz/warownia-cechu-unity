using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(Light2D))]
    public class WitcherLightFlicker : MonoBehaviour
    {
        public float baseIntensity = 2.2f;
        public float flickerAmplitude = 0.28f;
        public float flickerSpeed = 6.5f;
        public float baseOuterRadius = 5.5f;
        public float radiusJitter = 0.25f;

        private Light2D _light;
        private float _seed;

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _seed = Mathf.Abs(transform.position.x * 3.17f + transform.position.y * 5.23f);
            if (_light != null)
            {
                baseIntensity = _light.intensity;
                baseOuterRadius = _light.pointLightOuterRadius;
            }
        }

        private void Update()
        {
            if (_light == null) return;
            float t = Time.time * flickerSpeed + _seed;
            float n = Mathf.PerlinNoise(t, _seed) * 2f - 1f;
            float n2 = Mathf.Sin(t * 2.3f) * 0.35f;
            float wave = (n + n2) * 0.5f;
            _light.intensity = Mathf.Max(0.2f, baseIntensity + wave * flickerAmplitude);
            _light.pointLightOuterRadius = Mathf.Max(0.5f, baseOuterRadius + wave * radiusJitter);
        }
    }
}
