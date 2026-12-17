using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    public class ShoreReedSway : MonoBehaviour
    {
        public float swayAngle = 4.5f;
        public float swaySpeed = 1.4f;

        private float _phase;
        private Quaternion _baseRot;

        private void Awake()
        {
            _baseRot = transform.localRotation;
            _phase = transform.position.x * 0.73f + transform.position.y * 1.19f;
        }

        private void Update()
        {
            float a = Mathf.Sin(Time.time * swaySpeed + _phase) * swayAngle;
            transform.localRotation = _baseRot * Quaternion.Euler(0f, 0f, a);
        }
    }
}
