using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.World
{
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform target;
        public float followSpeed = 6.0f;
        public float minOrthoSize = 3.5f;
        public float maxOrthoSize = 12.0f;
        public float zoomStep = 1.15f;

        private Camera _cam;
        private bool _manualPan;
        private Vector3 _lastMouseWorld;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            _cam.orthographic = true;
            _cam.orthographicSize = 6.2f;
            _cam.backgroundColor = new Color(0.08f, 0.07f, 0.05f, 1f);
        }

        public void FocusOnTarget()
        {
            _manualPan = false;
        }

        private void LateUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsModalOpen) return;

            // Mouse wheel zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * zoomStep * 4f, minOrthoSize, maxOrthoSize);
            }

            // Right-click drag pan
            if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                _manualPan = true;
                _lastMouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
            }
            else if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
            {
                Vector3 currentWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
                Vector3 diff = _lastMouseWorld - currentWorld;
                transform.position += new Vector3(diff.x, diff.y, 0f);
                _lastMouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
            }
            else if (Input.GetMouseButtonDown(0) || Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.05f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.05f)
            {
                _manualPan = false;
            }

            if (!_manualPan && target != null)
            {
                Vector3 desired = new Vector3(target.position.x, target.position.y, -10f);
                transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));
            }

            ClampToMapBounds();
        }

        private void ClampToMapBounds()
        {
            float halfH = _cam.orthographicSize;
            float halfW = halfH * _cam.aspect;
            float mapHalfW = GameManager.WorldUnitsWidth * 0.5f;
            float mapHalfH = GameManager.WorldUnitsHeight * 0.5f;

            // Never zoom out wider than the map
            float maxAllowedH = Mathf.Min(mapHalfH, mapHalfW / Mathf.Max(0.2f, _cam.aspect));
            if (halfH > maxAllowedH)
            {
                _cam.orthographicSize = maxAllowedH;
                halfH = maxAllowedH;
                halfW = halfH * _cam.aspect;
            }

            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, -mapHalfW + halfW, mapHalfW - halfW);
            p.y = Mathf.Clamp(p.y, -mapHalfH + halfH, mapHalfH - halfH);
            p.z = -10f;
            transform.position = p;
        }
    }
}
