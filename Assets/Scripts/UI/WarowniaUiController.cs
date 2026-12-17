using UnityEngine;
using UnityEngine.UI;
using WarowniaCechu.Core;
using WarowniaCechu.World;

namespace WarowniaCechu.UI
{
    /// <summary>
    /// Minimal medieval HUD (parchment, wood & iron, large legible Polish font):
    /// - Top bar: ONLY Oreny, Drewno, Zboże with icons.
    /// - Bottom-right: ONLY 3 buttons: Budowa, Ekwipunek, Opcje.
    /// No overlapping banners, no morale/recruits/events clutter.
    /// </summary>
    public class WarowniaUiController : MonoBehaviour
    {
        public HeroController heroController;

        private Font _font;
        private RectTransform _root;

        private Text _goldValueText;
        private Text _woodValueText;
        private Text _wheatValueText;

        private GameObject _modalBackdrop;
        private Transform _modalHost;
        private string _openModal = "none"; // none, build, inventory, options

        // Medieval parchment / dark oak / iron palette
        private static readonly Color ColWoodDark = new Color(0.13f, 0.095f, 0.068f, 0.96f);
        private static readonly Color ColWoodMid = new Color(0.21f, 0.155f, 0.105f, 0.96f);
        private static readonly Color ColIronBorder = new Color(0.68f, 0.54f, 0.30f, 1f);
        private static readonly Color ColParchment = new Color(0.92f, 0.86f, 0.72f, 0.98f);
        private static readonly Color ColInk = new Color(0.12f, 0.08f, 0.05f, 1f);
        private static readonly Color ColIvory = new Color(0.96f, 0.92f, 0.83f, 1f);
        private static readonly Color ColGold = new Color(1.0f, 0.84f, 0.42f, 1f);
        private static readonly Color ColWoodText = new Color(0.86f, 0.69f, 0.45f, 1f);
        private static readonly Color ColWheatText = new Color(0.97f, 0.85f, 0.46f, 1f);

        private void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 22);
            _root = GetComponent<RectTransform>();
        }

        private void Start()
        {
            if (heroController == null) heroController = FindAnyObjectByType<HeroController>();
            BuildCleanHud();
            BuildModalShell();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += RefreshAll;
                RefreshAll();
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= RefreshAll;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && _openModal != "none")
            {
                CloseModal();
            }
        }

        private void RefreshAll()
        {
            GameManager gm = GameManager.Instance;
            if (gm?.State == null) return;

            if (_goldValueText != null) _goldValueText.text = $"Oreny: {gm.State.gold}";
            if (_woodValueText != null) _woodValueText.text = $"Drewno: {gm.State.wood}";
            if (_wheatValueText != null) _wheatValueText.text = $"Zboże: {gm.State.wheat}";

            if (_openModal != "none") RebuildModalContent();
        }

        private void BuildCleanHud()
        {
            // === TOP BAR: ONLY Oreny, Drewno, Zboże with icons ===
            GameObject topBar = CreatePanel(
                "TopResourceBar", _root,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-460f, -86f), new Vector2(460f, -16f),
                ColWoodDark
            );
            AddBorder(topBar, ColIronBorder, 3f);

            HorizontalLayoutGroup topHlg = topBar.AddComponent<HorizontalLayoutGroup>();
            topHlg.padding = new RectOffset(16, 16, 8, 8);
            topHlg.spacing = 18;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = true;
            topHlg.childForceExpandHeight = true;

            _goldValueText = CreateResourceSlot(topBar.transform, "OrenySlot", ProceduralSprites.CreateCoinIcon(), "Oreny: 120", ColGold);
            _woodValueText = CreateResourceSlot(topBar.transform, "DrewnoSlot", ProceduralSprites.CreateWoodIcon(), "Drewno: 0", ColWoodText);
            _wheatValueText = CreateResourceSlot(topBar.transform, "ZbozeSlot", ProceduralSprites.CreateWheatIcon(), "Zboże: 0", ColWheatText);

            // === BOTTOM-RIGHT: ONLY 3 buttons: Budowa, Ekwipunek, Opcje ===
            GameObject btnBar = CreatePanel(
                "BottomRightActions", _root,
                new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-600f, 18f), new Vector2(-20f, 84f),
                Color.clear
            );
            HorizontalLayoutGroup bHlg = btnBar.AddComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 12;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = true;
            bHlg.childForceExpandHeight = true;

            CreateActionButton(btnBar.transform, "BUDOWA", ColParchment, ColInk, () => ToggleModal("build"));
            CreateActionButton(btnBar.transform, "EKWIPUNEK", ColParchment, ColInk, () => ToggleModal("inventory"));
            CreateActionButton(btnBar.transform, "OPCJE", ColWoodMid, ColIvory, () => ToggleModal("options"));
        }

        private Text CreateResourceSlot(Transform parent, string name, Sprite iconSprite, string initialText, Color textColor)
        {
            GameObject slot = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            slot.transform.SetParent(parent, false);
            slot.GetComponent<Image>().color = new Color(0.08f, 0.06f, 0.04f, 0.72f);
            AddBorder(slot, new Color(0.55f, 0.43f, 0.24f, 0.85f), 2f);

            HorizontalLayoutGroup hlg = slot.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 4, 4);
            hlg.spacing = 10;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            iconGo.transform.SetParent(slot.transform, false);
            Image iconImg = iconGo.GetComponent<Image>();
            iconImg.sprite = iconSprite;
            iconImg.preserveAspect = true;
            LayoutElement iconLe = iconGo.GetComponent<LayoutElement>();
            iconLe.preferredWidth = 38f;
            iconLe.preferredHeight = 38f;

            GameObject txtGo = new GameObject("Value", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            txtGo.transform.SetParent(slot.transform, false);
            Text t = txtGo.GetComponent<Text>();
            t.font = _font;
            t.text = initialText;
            t.fontSize = 25;
            t.fontStyle = FontStyle.Bold;
            t.color = textColor;
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            LayoutElement txtLe = txtGo.GetComponent<LayoutElement>();
            txtLe.preferredWidth = 195f;
            txtLe.preferredHeight = 44f;
            return t;
        }

        private void CreateActionButton(Transform parent, string label, Color bg, Color textColor, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject($"Btn_{label}", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            btnGo.GetComponent<Image>().color = bg;
            AddBorder(btnGo, ColIronBorder, 3f);

            Button btn = btnGo.GetComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                ProceduralAudio.Instance?.PlayParchment();
                onClick.Invoke();
            });

            CreateText("Label", btnGo.transform, label, 22, TextAnchor.MiddleCenter, textColor, FontStyle.Bold);
        }

        private void BuildModalShell()
        {
            _modalBackdrop = CreatePanel("ModalBackdrop", _root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.03f, 0.02f, 0.015f, 0.72f));
            _modalHost = _modalBackdrop.transform;
            _modalBackdrop.SetActive(false);
        }

        private void ToggleModal(string kind)
        {
            if (_openModal == kind)
            {
                CloseModal();
                return;
            }
            _openModal = kind;
            if (GameManager.Instance != null) GameManager.Instance.IsModalOpen = true;
            _modalBackdrop.SetActive(true);
            RebuildModalContent();
        }

        private void CloseModal()
        {
            _openModal = "none";
            if (GameManager.Instance != null) GameManager.Instance.IsModalOpen = false;
            _modalBackdrop.SetActive(false);
        }

        private void RebuildModalContent()
        {
            for (int i = _modalHost.childCount - 1; i >= 0; i--)
                Destroy(_modalHost.GetChild(i).gameObject);

            GameManager gm = GameManager.Instance;
            if (gm?.State == null) return;

            GameObject card = CreatePanel("Card", _modalHost, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-310f, -230f), new Vector2(310f, 230f), ColWoodDark);
            AddBorder(card, ColIronBorder, 3f);

            GameObject head = CreatePanel("Head", card.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -68f), Vector2.zero, ColWoodMid);
            AddBorder(head, ColIronBorder, 2f);

            string title = _openModal switch
            {
                "build" => "BUDOWA WAROWNI",
                "inventory" => "EKWIPUNEK",
                _ => "OPCJE"
            };
            Text ht = CreateText("Title", head.transform, title, 25, TextAnchor.MiddleLeft, ColGold, FontStyle.Bold);
            ht.rectTransform.offsetMin = new Vector2(24f, 4f);
            ht.rectTransform.offsetMax = new Vector2(-74f, -4f);

            GameObject closeBtnGo = CreatePanel("CloseBtn", head.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-58f, -56f), new Vector2(-10f, -10f), ColWoodDark);
            AddBorder(closeBtnGo, ColIronBorder, 2f);
            closeBtnGo.AddComponent<Button>().onClick.AddListener(CloseModal);
            CreateText("X", closeBtnGo.transform, "✕", 24, TextAnchor.MiddleCenter, ColIvory, FontStyle.Bold);

            GameObject body = CreatePanel("Body", card.transform, Vector2.zero, Vector2.one, new Vector2(26f, 24f), new Vector2(-26f, -86f), Color.clear);
            VerticalLayoutGroup vlg = body.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            if (_openModal == "build")
            {
                AddModalText(body.transform, "Place budowy (Tartak, Młyn, Chaty) pojawią się w Etapie 4.\nNajpierw przetestuj kolizje i poruszanie się po Przystani!", 20, ColIvory, 130f);
                AddModalButton(body.transform, "ZAMKNIJ", ColParchment, ColInk, CloseModal, 56f);
            }
            else if (_openModal == "inventory")
            {
                AddModalText(body.transform, $"Oreny:   {gm.State.gold}", 24, ColGold, 44f);
                AddModalText(body.transform, $"Drewno:  {gm.State.wood}", 24, ColWoodText, 44f);
                AddModalText(body.transform, $"Zboże:   {gm.State.wheat}", 24, ColWheatText, 44f);
                AddModalButton(body.transform, "ZAMKNIJ", ColParchment, ColInk, CloseModal, 56f);
            }
            else if (_openModal == "options")
            {
                AddModalButton(body.transform, gm.State.musicEnabled ? "MUZYKA MEDIEVAL: WŁĄCZONA" : "MUZYKA MEDIEVAL: WYCISZONA", ColWoodMid, ColIvory, () => gm.ToggleMusic(), 56f);
                AddModalButton(body.transform, gm.State.soundEnabled ? "DŹWIĘKI I KROKI: WŁĄCZONE" : "DŹWIĘKI I KROKI: WYCISZONE", ColWoodMid, ColIvory, () => gm.ToggleSound(), 56f);
                AddModalButton(body.transform, "ZAPISZ GRĘ", ColParchment, ColInk, () => { gm.SaveGame(); CloseModal(); }, 56f);
                AddModalButton(body.transform, "RESET POZYCJI I ZAPISU", new Color(0.46f, 0.16f, 0.12f, 0.96f), ColIvory, () =>
                {
                    gm.ResetGame();
                    if (heroController != null) heroController.SyncPositionFromState();
                    CloseModal();
                }, 56f);
            }
        }

        private void AddModalText(Transform parent, string text, int size, Color col, float height)
        {
            GameObject go = new GameObject("Txt", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = height;
            Text t = go.GetComponent<Text>();
            t.font = _font;
            t.text = text;
            t.fontSize = size;
            t.color = col;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleLeft;
        }

        private void AddModalButton(Transform parent, string label, Color bg, Color textColor, UnityEngine.Events.UnityAction onClick, float height)
        {
            GameObject go = new GameObject("Btn", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = height;
            go.GetComponent<Image>().color = bg;
            AddBorder(go, ColIronBorder, 2f);
            go.GetComponent<Button>().onClick.AddListener(onClick);
            CreateText("Lbl", go.transform, label, 21, TextAnchor.MiddleCenter, textColor, FontStyle.Bold);
        }

        private GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            if (Mathf.Approximately(anchorMin.x, anchorMax.x) && offsetMin.x > offsetMax.x)
            {
                float tmp = offsetMin.x; offsetMin.x = offsetMax.x; offsetMax.x = tmp;
            }
            if (Mathf.Approximately(anchorMin.y, anchorMax.y) && offsetMin.y > offsetMax.y)
            {
                float tmp = offsetMin.y; offsetMin.y = offsetMax.y; offsetMax.y = tmp;
            }
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private Text CreateText(string name, Transform parent, string content, int size, TextAnchor align, Color color, FontStyle style)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Text t = go.GetComponent<Text>();
            t.font = _font;
            t.text = content;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.fontStyle = style;
            return t;
        }

        private static void AddBorder(GameObject go, Color color, float thickness)
        {
            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(thickness, -thickness);
        }
    }
}
