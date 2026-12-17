using UnityEngine;
using UnityEngine.UI;

namespace WarowniaCechu.TestWioska
{
    /// <summary>
    /// Minimal Polish UI for TestWioska built strictly with Tiny Swords sprites:
    /// ONLY the Wood counter (Drewno) and the floating world-space [E] prompt!
    /// </summary>
    public class VillageHudController : MonoBehaviour
    {
        public static VillageHudController Instance { get; private set; }

        [Header("Tiny Swords UI Sprites (Assigned by TestWioskaBuilder)")]
        public Sprite woodIconSprite;
        public Sprite panelWoodSprite;
        public Sprite promptParchmentSprite;

        private Font _font;
        private Text _woodCounterText;
        private GameObject _worldPromptRoot;
        private Text _worldPromptText;
        private Vector3 _promptWorldPos;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 24);
        }

        private void Start()
        {
            BuildWoodCounter();
            BuildWorldPrompt();

            if (VillageGameManager.Instance != null)
            {
                VillageGameManager.Instance.OnWoodChanged += RefreshWood;
                RefreshWood();
            }
        }

        private void OnDestroy()
        {
            if (VillageGameManager.Instance != null)
            {
                VillageGameManager.Instance.OnWoodChanged -= RefreshWood;
            }
        }

        private void RefreshWood()
        {
            if (_woodCounterText == null || VillageGameManager.Instance == null) return;
            int stored = VillageGameManager.Instance.storedWood;
            int carried = VillageGameManager.Instance.heroCarriedWood;
            _woodCounterText.text = carried > 0
                ? $"Drewno: {stored}  (+{carried})"
                : $"Drewno: {stored}";
        }

        public void ShowPrompt(Vector3 worldPos, string message)
        {
            if (_worldPromptRoot == null || _worldPromptText == null) return;
            _promptWorldPos = worldPos;
            _worldPromptText.text = message;
            _worldPromptRoot.SetActive(true);
            UpdatePromptPosition();
        }

        public void HidePrompt()
        {
            if (_worldPromptRoot != null) _worldPromptRoot.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_worldPromptRoot != null && _worldPromptRoot.activeSelf)
            {
                UpdatePromptPosition();
            }
        }

        private void UpdatePromptPosition()
        {
            float bob = Mathf.Sin(Time.time * 4f) * 0.06f;
            _worldPromptRoot.transform.position = _promptWorldPos + new Vector3(0f, bob, 0f);
        }

        private void BuildWoodCounter()
        {
            RectTransform root = GetComponent<RectTransform>();
            GameObject box = new GameObject("WoodCounterPanel", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            box.transform.SetParent(root, false);
            RectTransform rt = box.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.offsetMin = new Vector2(20f, -92f);
            rt.offsetMax = new Vector2(420f, -18f);

            Image bg = box.GetComponent<Image>();
            bg.sprite = panelWoodSprite;
            bg.type = Image.Type.Simple;
            bg.color = Color.white;

            HorizontalLayoutGroup hlg = box.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 10, 10);
            hlg.spacing = 12;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            GameObject iconGo = new GameObject("WoodIcon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            iconGo.transform.SetParent(box.transform, false);
            Image iconImg = iconGo.GetComponent<Image>();
            iconImg.sprite = woodIconSprite;
            iconImg.preserveAspect = true;
            LayoutElement iconLe = iconGo.GetComponent<LayoutElement>();
            iconLe.preferredWidth = 48f;
            iconLe.preferredHeight = 48f;

            GameObject txtGo = new GameObject("WoodText", typeof(RectTransform), typeof(Text), typeof(LayoutElement), typeof(Outline));
            txtGo.transform.SetParent(box.transform, false);
            _woodCounterText = txtGo.GetComponent<Text>();
            _woodCounterText.font = _font;
            _woodCounterText.fontSize = 26;
            _woodCounterText.fontStyle = FontStyle.Bold;
            _woodCounterText.color = new Color(0.98f, 0.94f, 0.84f, 1f);
            _woodCounterText.alignment = TextAnchor.MiddleLeft;
            _woodCounterText.horizontalOverflow = HorizontalWrapMode.Overflow;
            _woodCounterText.text = "Drewno: 0";
            Outline ol = txtGo.GetComponent<Outline>();
            ol.effectColor = new Color(0.10f, 0.06f, 0.03f, 1f);
            ol.effectDistance = new Vector2(2f, -2f);
            LayoutElement txtLe = txtGo.GetComponent<LayoutElement>();
            txtLe.preferredWidth = 300f;
            txtLe.preferredHeight = 48f;
        }

        private void BuildWorldPrompt()
        {
            _worldPromptRoot = new GameObject("WorldPromptE", typeof(RectTransform), typeof(Canvas));
            Canvas wc = _worldPromptRoot.GetComponent<Canvas>();
            wc.renderMode = RenderMode.WorldSpace;
            wc.worldCamera = Camera.main;
            wc.sortingOrder = 9500;

            RectTransform crt = _worldPromptRoot.GetComponent<RectTransform>();
            crt.sizeDelta = new Vector2(310f, 56f);
            crt.localScale = Vector3.one * 0.0115f;

            GameObject bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(_worldPromptRoot.transform, false);
            RectTransform brt = bgGo.GetComponent<RectTransform>();
            brt.anchorMin = Vector2.zero;
            brt.anchorMax = Vector2.one;
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            Image bgImg = bgGo.GetComponent<Image>();
            bgImg.sprite = promptParchmentSprite;
            bgImg.color = Color.white;

            GameObject txtGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            txtGo.transform.SetParent(bgGo.transform, false);
            RectTransform trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(10f, 4f);
            trt.offsetMax = new Vector2(-10f, -4f);
            _worldPromptText = txtGo.GetComponent<Text>();
            _worldPromptText.font = _font;
            _worldPromptText.fontSize = 26;
            _worldPromptText.fontStyle = FontStyle.Bold;
            _worldPromptText.alignment = TextAnchor.MiddleCenter;
            _worldPromptText.color = new Color(0.14f, 0.09f, 0.05f, 1f);
            _worldPromptText.text = "[E]";

            _worldPromptRoot.SetActive(false);
        }
    }
}
