using UnityEngine;
using UnityEngine.UI;

namespace WarowniaCechu.World
{
    /// <summary>
    /// Reusable world-space "[E] Akcja" parchment prompt hovering cleanly above the nearest interactive object.
    /// </summary>
    public class WorldInteractPrompt : MonoBehaviour
    {
        public static WorldInteractPrompt Instance { get; private set; }

        private Canvas _canvas;
        private GameObject _panel;
        private Text _label;
        private Transform _followTarget;
        private Vector3 _worldOffset;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BuildVisual();
            Hide();
        }

        private void BuildVisual()
        {
            _canvas = gameObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.WorldSpace;
            _canvas.sortingOrder = 9500;

            RectTransform crt = GetComponent<RectTransform>();
            crt.sizeDelta = new Vector2(260f, 52f);
            crt.localScale = Vector3.one * 0.011f;

            _panel = new GameObject("PromptBg", typeof(RectTransform), typeof(Image), typeof(Outline));
            _panel.transform.SetParent(transform, false);
            RectTransform prt = _panel.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;
            _panel.GetComponent<Image>().color = new Color(0.93f, 0.87f, 0.73f, 0.96f);

            Outline ol = _panel.GetComponent<Outline>();
            ol.effectColor = new Color(0.16f, 0.11f, 0.07f, 1f);
            ol.effectDistance = new Vector2(3f, -3f);

            GameObject txtGo = new GameObject("PromptText", typeof(RectTransform), typeof(Text));
            txtGo.transform.SetParent(_panel.transform, false);
            RectTransform trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(8f, 4f);
            trt.offsetMax = new Vector2(-8f, -4f);

            _label = txtGo.GetComponent<Text>();
            _label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _label.fontSize = 26;
            _label.fontStyle = FontStyle.Bold;
            _label.alignment = TextAnchor.MiddleCenter;
            _label.color = new Color(0.12f, 0.08f, 0.05f, 1f);
            _label.text = "[E] UŻYJ";
        }

        public void Show(Transform target, string text, float yOffset = 1.15f)
        {
            _followTarget = target;
            _worldOffset = new Vector3(0f, yOffset, 0f);
            if (_label != null) _label.text = text;
            if (_panel != null) _panel.SetActive(true);
            UpdatePosition();
        }

        public void Hide()
        {
            _followTarget = null;
            if (_panel != null) _panel.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_followTarget != null && _panel != null && _panel.activeSelf)
            {
                UpdatePosition();
            }
        }

        private void UpdatePosition()
        {
            if (_followTarget == null) return;
            float bob = Mathf.Sin(Time.time * 4f) * 0.06f;
            transform.position = _followTarget.position + _worldOffset + new Vector3(0f, bob, 0f);
        }
    }
}
