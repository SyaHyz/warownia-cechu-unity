using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(Camera))]
    public class VillageCameraFollow : MonoBehaviour
    {
        public Transform target;
        public float followSpeed = 6.5f;
        public float minX = -15f;
        public float maxX = 15f;
        public float minY = -9f;
        public float maxY = 9f;
        public float minOrtho = 3.5f;
        public float maxOrtho = 8.5f;

        private Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            _cam.orthographic = true;
            _cam.orthographicSize = 5.5f;
            _cam.backgroundColor = new Color(0.28f, 0.67f, 0.66f, 1f); // Tiny Swords water tone
        }

        private void LateUpdate()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * 3.0f, minOrtho, maxOrtho);
            }

            if (target != null)
            {
                Vector3 desired = new Vector3(target.position.x, target.position.y, -10f);
                transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));
            }

            float halfH = _cam.orthographicSize;
            float halfW = halfH * _cam.aspect;
            Vector3 p = transform.position;
            float clampMinX = minX + halfW;
            float clampMaxX = maxX - halfW;
            float clampMinY = minY + halfH;
            float clampMaxY = maxY - halfH;
            p.x = clampMinX < clampMaxX ? Mathf.Clamp(p.x, clampMinX, clampMaxX) : (minX + maxX) * 0.5f;
            p.y = clampMinY < clampMaxY ? Mathf.Clamp(p.y, clampMinY, clampMaxY) : (minY + maxY) * 0.5f;
            p.z = -10f;
            transform.position = p;
        }
    }
}
