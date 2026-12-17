using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WarowniaCechu.Core;
using WarowniaCechu.World;

namespace WarowniaCechu.UI
{
    /// <summary>
    /// Builds and drives the complete Thronebreaker-style HUD, Start Modal, Story Events,
    /// Illustrated Interactive Guild Camp, Chronicle, Save/Options, and Offline Report in Unity uGUI.
    /// </summary>
    public class WarowniaUiController : MonoBehaviour
    {
        [Header("Illustrated Artwork (Auto-assigned by WarowniaSceneBuilder)")]
        public Sprite guildCampSprite;
        public Sprite eventSceneSprite;
        public Sprite mapTileNW;
        public Sprite mapTileNE;
        public Sprite mapTileSW;
        public Sprite mapTileSE;
        public HeroController heroController;

        private Font _font;
        private RectTransform _root;

        // HUD elements
        private GameObject _hudGroup;
        private Image _shieldImage;
        private Text _questTitleText;
        private Text _questObjText;
        private Text _moraleStripText;
        private Text _regionStripText;
        private Text _goldText;
        private Text _suppliesText;
        private Text _recruitsText;
        private Text _musicBtnText;
        private GameObject _newsBanner;
        private Text _newsBannerText;
        private GameObject _interactBtnObj;
        private Text _interactBtnText;
        private GameObject _toastBox;
        private Text _toastText;
        private float _toastTimer;

        // Interactive 2x2 Minimap
        private GameObject _minimapPanel;
        private RectTransform _minimapCanvasRect;
        private RectTransform _minimapHeroDot;
        private readonly Dictionary<string, Image> _minimapLandmarkDots = new Dictionary<string, Image>();
        private readonly List<RectTransform> _minimapEncounterDots = new List<RectTransform>();
        private bool _minimapVisible = true;
        private float _minimapRefreshTimer;

        // Modal container
        private GameObject _modalBackdrop;
        private Transform _modalHost;

        private LandmarkDef _activeLandmark;
        private StoryChoice _resolvedChoice;
        private string _selectedGuildStart = "alchemy";
        private string _selectedCampId = "commander_tent";
        private string _openModalKind = "none"; // none, start, event, camp, chronicle, options, offline
        private OfflineReport? _pendingOffline;

        // Palette matching Thronebreaker CSS theme
        private static readonly Color ColDarkPanel = new Color(0.09f, 0.075f, 0.06f, 0.96f);
        private static readonly Color ColMidPanel = new Color(0.15f, 0.12f, 0.09f, 0.96f);
        private static readonly Color ColBorderGold = new Color(0.76f, 0.59f, 0.30f, 1f);
        private static readonly Color ColGoldBtn = new Color(0.58f, 0.40f, 0.14f, 1f);
        private static readonly Color ColParchment = new Color(0.93f, 0.88f, 0.76f, 1f);
        private static readonly Color ColInk = new Color(0.11f, 0.08f, 0.05f, 1f);
        private static readonly Color ColIvory = new Color(0.95f, 0.91f, 0.82f, 1f);
        private static readonly Color ColMuted = new Color(0.74f, 0.67f, 0.56f, 1f);
        private static readonly Color ColGoldBright = new Color(1.0f, 0.85f, 0.49f, 1f);
        private static readonly Color ColEmerald = new Color(0.42f, 0.78f, 0.51f, 1f);
        private static readonly Color ColDanger = new Color(0.84f, 0.38f, 0.33f, 1f);

        private void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            _root = GetComponent<RectTransform>();
        }

        private void Start()
        {
            if (heroController == null) heroController = FindFirstObjectByType<HeroController>();
            BuildPersistentHud();
            BuildModalShell();

            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnStateChanged += RefreshAll;
                gm.OnToast += ShowToast;
                gm.OnRequestOpenLandmark += OpenEventModal;
                gm.OnOfflineReportReady += report =>
                {
                    _pendingOffline = report;
                    OpenModal("offline");
                };

                if (!gm.State.started)
                {
                    OpenModal("start");
                }
                else
                {
                    RefreshAll();
                }
            }
        }

        private void OnDestroy()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnStateChanged -= RefreshAll;
                gm.OnToast -= ShowToast;
                gm.OnRequestOpenLandmark -= OpenEventModal;
            }
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.State == null) return;

            // Toast timeout
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && _toastBox != null) _toastBox.SetActive(false);
            }

            // Live nearby landmark button
            if (gm.State.started && _openModalKind == "none" && heroController != null)
            {
                LandmarkDef near = heroController.NearestLandmark;
                if (near != null)
                {
                    _interactBtnObj.SetActive(true);
                    bool resolved = gm.State.resolvedLandmarks.Contains(near.id);
                    _interactBtnText.text = resolved
                        ? $"[E] ODWIEDŹ: {near.name.ToUpper()}"
                        : $"[E] {near.interactLabel}";
                }
                else
                {
                    _interactBtnObj.SetActive(false);
                }

                // Hotkeys
                if (Input.GetKeyDown(KeyCode.C))
                {
                    ProceduralAudio.Instance?.PlayParchment();
                    OpenModal("camp");
                }
                else if (Input.GetKeyDown(KeyCode.J))
                {
                    ProceduralAudio.Instance?.PlayParchment();
                    OpenModal("chronicle");
                }
                else if (Input.GetKeyDown(KeyCode.M))
                {
                    ToggleMinimap();
                }
            }
            else if (_interactBtnObj != null)
            {
                _interactBtnObj.SetActive(false);
            }

            if (gm.State.started && _minimapVisible && _minimapPanel != null)
            {
                _minimapRefreshTimer -= Time.unscaledDeltaTime;
                if (_minimapRefreshTimer <= 0f)
                {
                    _minimapRefreshTimer = 0.12f;
                    UpdateMinimapMarkers();
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape) && _openModalKind != "none" && _openModalKind != "start")
            {
                CloseModal();
            }

            // Active news countdown
            TrailNewsDef news = gm.GetActiveNews();
            if (news != null && gm.State.started)
            {
                _newsBanner.SetActive(true);
                _newsBannerText.text = $"Wieści ze Szlaku: {news.title} ({Mathf.CeilToInt(gm.State.activeNewsRemainingSec)}s) — {news.description}";
            }
            else if (_newsBanner != null)
            {
                _newsBanner.SetActive(false);
            }
        }

        private void ShowToast(string msg)
        {
            if (_toastBox == null || _toastText == null) return;
            _toastText.text = msg;
            _toastBox.SetActive(true);
            _toastTimer = 3.5f;
        }

        private void OpenEventModal(LandmarkDef lm)
        {
            _activeLandmark = lm;
            _resolvedChoice = null;
            OpenModal("event");
        }

        private void OpenModal(string kind)
        {
            _openModalKind = kind;
            if (GameManager.Instance != null) GameManager.Instance.IsModalOpen = true;
            _modalBackdrop.SetActive(true);
            RebuildModalContent();
            RefreshHud();
        }

        private void CloseModal()
        {
            _openModalKind = "none";
            _activeLandmark = null;
            _resolvedChoice = null;
            _pendingOffline = null;
            if (GameManager.Instance != null) GameManager.Instance.IsModalOpen = false;
            _modalBackdrop.SetActive(false);
            RefreshHud();
        }

        private void RefreshAll()
        {
            RefreshHud();
            if (_openModalKind != "none") RebuildModalContent();
        }

        private void RefreshHud()
        {
            GameManager gm = GameManager.Instance;
            if (gm?.State == null || _hudGroup == null) return;
            _hudGroup.SetActive(gm.State.started);
            if (!gm.State.started) return;

            GuildDef g = gm.FindGuild(gm.State.startingGuild);
            if (g != null && ColorUtility.TryParseHtmlString(g.crestColor, out Color crestCol))
            {
                _shieldImage.color = crestCol;
            }

            QuestBannerInfo quest = gm.GetCurrentQuestBanner();
            _questTitleText.text = quest.title;
            _questObjText.text = $"— {quest.objective}";

            var morale = gm.GetMoraleTier();
            _moraleStripText.text = $"Morale: {gm.State.morale}% ({morale.label})  •  Placówki: {gm.State.claimedOutposts.Count}/{quest.totalLandmarks}  •  Ścieżki: {gm.State.unlockedGuilds.Count}/3";

            if (_regionStripText != null)
            {
                RegionDef reg = gm.GetRegionAt(gm.State.heroNormX, gm.State.heroNormY);
                string regName = reg != null ? reg.name : "Dolina Jastrzębiej Woli";
                int disc = gm.State.discoveredRegions != null ? gm.State.discoveredRegions.Count : 1;
                int totalReg = gm.Data.regions != null && gm.Data.regions.Count > 0 ? gm.Data.regions.Count : 4;
                _regionStripText.text = $"Region: {regName}  •  Krainy: {disc}/{totalReg}  •  Zdarzenia: {gm.State.encountersCompleted}";
            }

            if (_musicBtnText != null)
            {
                bool musOn = gm.State.soundEnabled && gm.State.musicEnabled;
                _musicBtnText.text = musOn ? "♪ MUZ" : "♪ OFF";
            }

            var rates = gm.GetPassiveRates();
            _goldText.text = $"{gm.State.gold} Or.\n+{rates.goldPerMin}/min";
            _suppliesText.text = $"{gm.State.supplies} Zas.\n+{rates.suppliesPerMin}/min";
            _recruitsText.text = $"×{gm.State.recruits} Rekr.\nlimit {gm.GetRecruitCap()}";

            UpdateMinimapMarkers();
        }

        private void ToggleMinimap()
        {
            _minimapVisible = !_minimapVisible;
            if (_minimapPanel != null) _minimapPanel.SetActive(_minimapVisible);
            ProceduralAudio.Instance?.PlayParchment();
        }

        // === BUILD PERSISTENT THRONEBREAKER HUD ===
        private void BuildPersistentHud()
        {
            _hudGroup = CreatePanel("HUD", _root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.clear);

            // Top-Left Shield + Quest Ribbon
            RectTransform questBox = CreatePanel("QuestRibbon", _hudGroup.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(68, -18), new Vector2(540, -96), ColDarkPanel).GetComponent<RectTransform>();
            AddBorder(questBox.gameObject, ColBorderGold);

            RectTransform shield = CreatePanel("GuildShield", _hudGroup.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -14), new Vector2(82, -100), new Color(0.24f, 0.45f, 0.30f)).GetComponent<RectTransform>();
            AddBorder(shield.gameObject, ColGoldBright);
            _shieldImage = shield.GetComponent<Image>();
            CreateText("ShieldIcon", shield, "⚔", 30, TextAnchor.MiddleCenter, ColGoldBright, FontStyle.Bold);

            _questTitleText = CreateText("QuestTitle", questBox, "CISZA PRZED BURZĄ", 19, TextAnchor.UpperLeft, ColIvory, FontStyle.Bold);
            SetPadding(_questTitleText.rectTransform, 24, 10, 14, 42);
            _questObjText = CreateText("QuestObj", questBox, "— Zbadaj Rozdroże Traktów", 15, TextAnchor.LowerLeft, ColMuted, FontStyle.Normal);
            SetPadding(_questObjText.rectTransform, 24, 40, 14, 10);

            RectTransform moraleBox = CreatePanel("MoraleStrip", _hudGroup.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -108), new Vector2(540, -138), new Color(0.08f, 0.07f, 0.05f, 0.9f)).GetComponent<RectTransform>();
            AddBorder(moraleBox.gameObject, new Color(0.6f, 0.48f, 0.28f, 0.6f));
            _moraleStripText = CreateText("MoraleTxt", moraleBox, "Morale: 58%", 13, TextAnchor.MiddleLeft, ColMuted, FontStyle.Bold);
            SetPadding(_moraleStripText.rectTransform, 12, 2, 10, 2);

            RectTransform regionBox = CreatePanel("RegionStrip", _hudGroup.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -144), new Vector2(540, -172), new Color(0.11f, 0.09f, 0.06f, 0.92f)).GetComponent<RectTransform>();
            AddBorder(regionBox.gameObject, new Color(0.76f, 0.59f, 0.30f, 0.7f));
            _regionStripText = CreateText("RegionTxt", regionBox, "Region: Dolina Jastrzębiej Woli", 13, TextAnchor.MiddleLeft, ColGoldBright, FontStyle.Bold);
            SetPadding(_regionStripText.rectTransform, 12, 2, 10, 2);

            // Top-Right Resource Bar + Camp / Chronicle / Minimap / Music / Options buttons
            RectTransform resBar = CreatePanel("ResourceBar", _hudGroup.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-930, -18), new Vector2(-18, -82), Color.clear).GetComponent<RectTransform>();
            HorizontalLayoutGroup hlg = resBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandHeight = true;

            _goldText = CreateStatBox(resBar, "180 Or.\n+0/min", ColGoldBright);
            _suppliesText = CreateStatBox(resBar, "75 Zas.\n+0/min", ColEmerald);
            _recruitsText = CreateStatBox(resBar, "×18 Rekr.\nlimit 60", new Color(0.60f, 0.83f, 0.98f));

            CreateTopButton(resBar, "OBÓZ [C]", ColGoldBtn, () => { ProceduralAudio.Instance?.PlayParchment(); OpenModal("camp"); });
            CreateTopButton(resBar, "KRONIKA [J]", ColMidPanel, () => { ProceduralAudio.Instance?.PlayParchment(); OpenModal("chronicle"); });
            CreateTopButton(resBar, "MAPA [M]", ColMidPanel, ToggleMinimap);
            _musicBtnText = CreateTopButtonWithText(resBar, "♪ MUZ", ColMidPanel, () => { GameManager.Instance?.ToggleMusic(); });
            CreateTopButton(resBar, "OPCJE", ColMidPanel, () => OpenModal("options"));

            // Trail News Banner
            _newsBanner = CreatePanel("NewsBanner", _hudGroup.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-360, -94), new Vector2(360, -138), new Color(0.22f, 0.13f, 0.07f, 0.96f));
            AddBorder(_newsBanner, ColBorderGold);
            _newsBannerText = CreateText("NewsTxt", _newsBanner.transform, "", 14, TextAnchor.MiddleCenter, ColGoldBright, FontStyle.Bold);
            SetPadding(_newsBannerText.rectTransform, 12, 4, 12, 4);
            _newsBanner.SetActive(false);

            // Bottom-Left Controls Hint
            RectTransform hint = CreatePanel("ControlsHint", _hudGroup.transform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(18, 18), new Vector2(780, 56), new Color(0.08f, 0.07f, 0.05f, 0.9f)).GetComponent<RectTransform>();
            AddBorder(hint.gameObject, new Color(0.6f, 0.48f, 0.28f, 0.55f));
            Text ht = CreateText("HintTxt", hint, "LPM / WASD: Ruch  •  Shift: Sprint  •  E: Interakcja  •  C: Obóz  •  J: Kronika  •  M: Minimapa  •  Kółko: Zoom", 13, TextAnchor.MiddleLeft, ColMuted, FontStyle.Normal);
            SetPadding(ht.rectTransform, 14, 4, 14, 4);

            // Bottom-Right Interactive 2x2 Minimap
            BuildMinimap();

            // Bottom-Right Thronebreaker Parchment Interact CTA
            _interactBtnObj = CreatePanel("InteractCTA", _hudGroup.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-380, 18), new Vector2(-18, 68), ColParchment);
            AddBorder(_interactBtnObj, ColInk);
            Button ctaBtn = _interactBtnObj.AddComponent<Button>();
            ctaBtn.onClick.AddListener(() =>
            {
                if (heroController != null && heroController.NearestLandmark != null)
                {
                    GameManager.Instance?.RequestOpenLandmark(heroController.NearestLandmark);
                }
            });
            _interactBtnText = CreateText("InteractTxt", _interactBtnObj.transform, "[E] ZBADAJ", 16, TextAnchor.MiddleCenter, ColInk, FontStyle.Bold);
            _interactBtnObj.SetActive(false);

            // Toast notification banner
            _toastBox = CreatePanel("ToastBox", _root, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-300, -146), new Vector2(300, -190), ColDarkPanel);
            AddBorder(_toastBox, ColGoldBright);
            _toastText = CreateText("ToastTxt", _toastBox.transform, "", 15, TextAnchor.MiddleCenter, ColIvory, FontStyle.Bold);
            SetPadding(_toastText.rectTransform, 14, 4, 14, 4);
            _toastBox.SetActive(false);
        }

        private void BuildModalShell()
        {
            _modalBackdrop = CreatePanel("ModalBackdrop", _root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.03f, 0.025f, 0.02f, 0.82f));
            _modalHost = _modalBackdrop.transform;
            _modalBackdrop.SetActive(false);
        }

        private void ClearModalHost()
        {
            for (int i = _modalHost.childCount - 1; i >= 0; i--)
            {
                Destroy(_modalHost.GetChild(i).gameObject);
            }
        }

        private void RebuildModalContent()
        {
            ClearModalHost();
            switch (_openModalKind)
            {
                case "start": BuildStartModal(); break;
                case "event": BuildEventModal(); break;
                case "camp": BuildCampModal(); break;
                case "chronicle": BuildChronicleModal(); break;
                case "options": BuildOptionsModal(); break;
                case "offline": BuildOfflineModal(); break;
            }
        }

        // === START MODAL ===
        private void BuildStartModal()
        {
            GameManager gm = GameManager.Instance;
            RectTransform card = CreateModalCard(1040, 680);

            if (eventSceneSprite != null)
            {
                GameObject imgObj = CreatePanel("Banner", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -180), Vector2.zero, Color.white);
                Image img = imgObj.GetComponent<Image>();
                img.sprite = eventSceneSprite;
                img.preserveAspect = false;
                CreatePanel("Shade", imgObj.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.06f, 0.05f, 0.04f, 0.52f));
                Text title = CreateText("Title", imgObj.transform, "WAROWNIA CECHU — OPOWIEŚCI ZE SZLAKU", 28, TextAnchor.LowerLeft, ColGoldBright, FontStyle.Bold);
                SetPadding(title.rectTransform, 28, 12, 28, 18);
            }

            RectTransform body = CreatePanel("Body", card, new Vector2(0, 0), new Vector2(1, 1), new Vector2(24, 24), new Vector2(-24, -195), Color.clear).GetComponent<RectTransform>();
            Text intro = CreateText("Intro", body, "Wybierz pierwszą ścieżkę szkolenia swojego Cechu (pozostałe dwie odblokujesz później w Obozie Cechu):", 16, TextAnchor.UpperLeft, ColMuted, FontStyle.Normal);
            SetPadding(intro.rectTransform, 4, 4, 4, 420);

            RectTransform grid = CreatePanel("GuildGrid", body, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 74), new Vector2(0, -48), Color.clear).GetComponent<RectTransform>();
            HorizontalLayoutGroup hlg = grid.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;

            foreach (GuildDef g in gm.Data.guilds)
            {
                bool selected = _selectedGuildStart == g.id;
                GameObject gCard = CreatePanel($"Guild_{g.id}", grid, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, selected ? new Color(0.26f, 0.19f, 0.10f, 0.98f) : ColMidPanel);
                AddBorder(gCard, selected ? ColGoldBright : ColBorderGold);
                string gid = g.id;
                Button btn = gCard.AddComponent<Button>();
                btn.onClick.AddListener(() => { _selectedGuildStart = gid; RebuildModalContent(); });

                Text txt = CreateText("Info", gCard.transform, $"{g.name.ToUpper()}\n({g.subtitle})\n\n{g.description}\n\n★ {g.bonusText}", 14, TextAnchor.UpperLeft, ColIvory, FontStyle.Normal);
                SetPadding(txt.rectTransform, 14, 14, 14, 14);
            }

            GameObject startBtnObj = CreatePanel("StartBtn", body, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-290, 0), new Vector2(0, 54), ColGoldBtn);
            AddBorder(startBtnObj, ColGoldBright);
            Button startBtn = startBtnObj.AddComponent<Button>();
            startBtn.onClick.AddListener(() =>
            {
                gm.StartNewGame(_selectedGuildStart);
                if (heroController != null) heroController.SyncPositionFromState();
                CloseModal();
            });
            CreateText("Lbl", startBtnObj.transform, "WYRUSZ NA SZLAK", 17, TextAnchor.MiddleCenter, ColIvory, FontStyle.Bold);
        }

        // === STORY EVENT & ALLIED OUTPOST MODAL ===
        private void BuildEventModal()
        {
            GameManager gm = GameManager.Instance;
            if (_activeLandmark == null) { CloseModal(); return; }
            LandmarkDef lm = _activeLandmark;
            bool alreadyResolved = gm.State.resolvedLandmarks.Contains(lm.id) && _resolvedChoice == null;

            RectTransform card = CreateModalCard(920, 670);

            // Header illustration
            GameObject hero = CreatePanel("EventArt", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -180), Vector2.zero, ColMidPanel);
            if (eventSceneSprite != null)
            {
                Image img = hero.GetComponent<Image>();
                img.sprite = eventSceneSprite;
                img.color = Color.white;
            }
            CreatePanel("Shade", hero.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.06f, 0.05f, 0.04f, 0.58f));
            string heading = _resolvedChoice != null ? _resolvedChoice.outcomeTitle : (alreadyResolved ? lm.repeatableTitle : lm.eventTitle);
            Text hText = CreateText("Title", hero.transform, $"{lm.name.ToUpper()} • {lm.subtitle}\n{heading}", 22, TextAnchor.LowerLeft, ColGoldBright, FontStyle.Bold);
            SetPadding(hText.rectTransform, 24, 14, 80, 16);

            CreateCloseButton(hero.transform);

            RectTransform body = CreatePanel("Body", card, new Vector2(0, 0), new Vector2(1, 1), new Vector2(24, 24), new Vector2(-24, -196), Color.clear).GetComponent<RectTransform>();
            VerticalLayoutGroup vlg = body.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            if (_resolvedChoice != null)
            {
                AddLayoutText(body, _resolvedChoice.outcomeText, 16, ColIvory, 120);
                ChoiceEffect eff = _resolvedChoice.effect;
                List<string> tags = new List<string>();
                if (eff.gold != 0) tags.Add($"{(eff.gold > 0 ? "+" : "")}{eff.gold} Orenów");
                if (eff.supplies != 0) tags.Add($"{(eff.supplies > 0 ? "+" : "")}{eff.supplies} Zasobów");
                if (eff.recruits != 0) tags.Add($"{(eff.recruits > 0 ? "+" : "")}{eff.recruits} Rekrutów");
                if (eff.morale != 0) tags.Add($"{(eff.morale > 0 ? "+" : "")}{eff.morale} Morale");
                if (eff.claimOutpost) tags.Add($"Placówka (+{lm.outpostGoldPerMin} Or./min, +{lm.outpostSuppliesPerMin} Zas./min)");
                AddLayoutText(body, string.Join("   •   ", tags), 15, ColGoldBright, 42);
                AddLayoutButton(body, "WRÓĆ NA TRAKT", ColGoldBtn, true, CloseModal);
            }
            else if (!alreadyResolved)
            {
                AddLayoutText(body, lm.eventText, 15, ColIvory, 118);
                foreach (StoryChoice choice in lm.choices)
                {
                    var check = gm.CanPickChoice(choice);
                    string label = $"{choice.label}\n<size=13><color=#C5B79C>{choice.sublabel}{(check.ok ? "" : $"  [ZABLOKOWANE: {check.reason}]")}</color></size>";
                    Color bg = !string.IsNullOrEmpty(choice.requiredGuild) ? new Color(0.28f, 0.20f, 0.10f, 0.96f) : ColMidPanel;
                    StoryChoice c = choice;
                    AddLayoutButton(body, label, bg, check.ok, () =>
                    {
                        if (gm.ApplyStoryChoice(lm, c))
                        {
                            _resolvedChoice = c;
                            RebuildModalContent();
                        }
                    }, 76);
                }
            }
            else
            {
                AddLayoutText(body, $"✓ Placówka Sojusznicza (+{lm.outpostGoldPerMin} Orenów/min, +{lm.outpostSuppliesPerMin} Zasobów/min)", 15, ColEmerald, 34);
                AddLayoutText(body, lm.repeatableText, 16, ColIvory, 84);
                float cd = Mathf.Max(0f, gm.State.GetCooldown(lm.id) - gm.State.gameTimeSec);
                string btnLabel = cd > 0f ? $"Dostępne za {Mathf.CeilToInt(cd)}s" : "REALIZUJ KONTRAKT PLACÓWKI";
                AddLayoutButton(body, btnLabel, ColGoldBtn, cd <= 0f, () =>
                {
                    if (gm.ExecuteRepeatableAction(lm)) RebuildModalContent();
                }, 54);
            }
        }

        // === ILLUSTRATED INTERACTIVE GUILD CAMP MODAL ===
        private void BuildCampModal()
        {
            GameManager gm = GameManager.Instance;
            RectTransform card = CreateModalCard(1240, 720);

            GameObject head = CreatePanel("Head", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -68), Vector2.zero, ColMidPanel);
            AddBorder(head, ColBorderGold);
            var rates = gm.GetPassiveRates();
            Text ht = CreateText("Title", head.transform, $"OBÓZ CECHU   •   {gm.State.gold} Or. (+{rates.goldPerMin}/min)   •   {gm.State.supplies} Zas. (+{rates.suppliesPerMin}/min)", 20, TextAnchor.MiddleLeft, ColGoldBright, FontStyle.Bold);
            SetPadding(ht.rectTransform, 22, 4, 80, 4);
            CreateCloseButton(head.transform);

            // Left: Illustrated Camp Diorama with 6 clickable pins
            RectTransform stage = CreatePanel("CampStage", card, new Vector2(0, 0), new Vector2(0.64f, 1), new Vector2(16, 16), new Vector2(-8, -82), Color.black).GetComponent<RectTransform>();
            if (guildCampSprite != null)
            {
                Image img = stage.GetComponent<Image>();
                img.sprite = guildCampSprite;
                img.color = Color.white;
            }
            AddBorder(stage.gameObject, ColBorderGold);

            foreach (CampBuildingDef b in gm.Data.campBuildings)
            {
                int lvl = gm.State.GetCampLevel(b.id);
                bool active = _selectedCampId == b.id;
                float ay = 1f - b.y; // flip top-origin normalized Y to Unity UI bottom-origin anchor
                GameObject pin = CreatePanel($"Pin_{b.id}", stage, new Vector2(b.x, ay), new Vector2(b.x, ay), new Vector2(-86, -24), new Vector2(86, 24), active ? new Color(0.32f, 0.22f, 0.09f, 0.96f) : ColDarkPanel);
                AddBorder(pin, active ? ColGoldBright : ColBorderGold);
                string bid = b.id;
                Button pBtn = pin.AddComponent<Button>();
                pBtn.onClick.AddListener(() => { _selectedCampId = bid; RebuildModalContent(); });
                CreateText("Lbl", pin.transform, $"{b.name}\n{(lvl > 0 ? $"Poz. {lvl}/{b.maxLevel}" : "+ Zbuduj")}", 12, TextAnchor.MiddleCenter, active ? ColGoldBright : ColIvory, FontStyle.Bold);
            }

            // Right: Workshop Inspector
            CampBuildingDef sel = gm.FindCampBuilding(_selectedCampId) ?? gm.Data.campBuildings[0];
            int selLvl = gm.State.GetCampLevel(sel.id);
            var cost = gm.GetCampUpgradeCost(sel.id);

            RectTransform insp = CreatePanel("CampInspector", card, new Vector2(0.64f, 0), new Vector2(1, 1), new Vector2(8, 16), new Vector2(-16, -82), ColDarkPanel).GetComponent<RectTransform>();
            AddBorder(insp.gameObject, ColBorderGold);
            VerticalLayoutGroup vlg = insp.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(18, 18, 18, 18);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            AddLayoutText(insp, $"{sel.subtitle.ToUpper()}\n{sel.name}", 21, ColGoldBright, 60);
            AddLayoutText(insp, $"Aktualny poziom: {selLvl} / {sel.maxLevel}", 15, ColIvory, 28);
            AddLayoutText(insp, sel.description, 14, ColMuted, 108);
            AddLayoutText(insp, $"★ {sel.effectNote}", 14, ColEmerald, 56);

            if (sel.id == "campfire")
            {
                AddLayoutButton(insp, "WERBUNEK: +6 Rekrutów (55 Or., 15 Zas.)", ColMidPanel, gm.State.recruits < gm.GetRecruitCap() && gm.State.gold >= 55 && gm.State.supplies >= 15, () => gm.RecruitApprentices(), 48);
                AddLayoutButton(insp, "UCZTA PRZY OGNISKU: +16 Morale (30 Zas.)", ColMidPanel, gm.State.morale < 100 && gm.State.supplies >= 30, () => gm.HoldCampFeast(), 48);
            }
            else if (sel.id == "supply_wagons" && selLvl > 0)
            {
                AddLayoutButton(insp, $"WYŚLIJ KARAWANĘ: 40 Zas. → +{85 + selLvl * 20} Or.", ColMidPanel, gm.State.supplies >= 40, () => gm.TradeSuppliesForGold(), 48);
            }

            if (cost.maxed)
            {
                AddLayoutText(insp, "✓ Osiągnięto maksymalny poziom mistrzowski!", 15, ColEmerald, 42);
            }
            else
            {
                bool canAfford = gm.State.gold >= cost.gold && gm.State.supplies >= cost.supplies;
                AddLayoutText(insp, $"Koszt poziomu {cost.nextLevel}:  {cost.gold} Orenów   •   {cost.supplies} Zasobów", 15, canAfford ? ColGoldBright : ColDanger, 34);
                string upgLbl = selLvl == 0 ? $"ZBUDUJ: {sel.name.ToUpper()}" : $"ROZBUDUJ DO POZ. {cost.nextLevel}";
                AddLayoutButton(insp, upgLbl, ColGoldBtn, canAfford, () => gm.UpgradeCampBuilding(sel.id), 54);
            }
        }

        // === CHRONICLE & FAST-TRAVEL LANDMARKS MODAL ===
        private void BuildChronicleModal()
        {
            GameManager gm = GameManager.Instance;
            RectTransform card = CreateModalCard(1020, 660);
            GameObject head = CreatePanel("Head", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -64), Vector2.zero, ColMidPanel);
            AddBorder(head, ColBorderGold);
            Text ht = CreateText("Title", head.transform, "KRONIKA I LOKACJE DOLINY", 20, TextAnchor.MiddleLeft, ColGoldBright, FontStyle.Bold);
            SetPadding(ht.rectTransform, 22, 4, 80, 4);
            CreateCloseButton(head.transform);

            // Left: Scrollable Clickable Landmarks (21 locations across 4 regions)
            GameObject scrollObj = CreatePanel("LandmarksScroll", card, new Vector2(0, 0), new Vector2(0.52f, 1), new Vector2(18, 18), new Vector2(-8, -78), new Color(0.06f, 0.05f, 0.04f, 0.7f));
            AddBorder(scrollObj, ColBorderGold);
            ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 28f;
            scrollObj.AddComponent<RectMask2D>();

            GameObject contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(scrollObj.transform, false);
            RectTransform contentRt = contentGo.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.offsetMin = Vector2.zero;
            contentRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup lv = contentGo.GetComponent<VerticalLayoutGroup>();
            lv.padding = new RectOffset(8, 8, 8, 8);
            lv.spacing = 6;
            lv.childControlWidth = true;
            lv.childControlHeight = false;
            lv.childForceExpandHeight = false;

            ContentSizeFitter csf = contentGo.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = scrollObj.GetComponent<RectTransform>();
            sr.content = contentRt;

            foreach (LandmarkDef lm in gm.Data.landmarks)
            {
                bool done = gm.State.resolvedLandmarks.Contains(lm.id);
                LandmarkDef targetLm = lm;
                AddLayoutButton(contentRt, $"{(done ? "✓ " : "★ ")}{lm.name}  —  {(done ? "Sojusznik" : "Idź tam →")}\n<size=11><color=#B8A98E>{lm.subtitle}</color></size>", ColMidPanel, true, () =>
                {
                    if (heroController != null) heroController.WalkToLandmark(targetLm);
                    CloseModal();
                }, 52);
            }

            // Right: Chronicle entries
            RectTransform right = CreatePanel("ChronicleCol", card, new Vector2(0.52f, 0), new Vector2(1, 1), new Vector2(8, 18), new Vector2(-18, -78), ColDarkPanel).GetComponent<RectTransform>();
            AddBorder(right.gameObject, ColBorderGold);
            VerticalLayoutGroup rv = right.gameObject.AddComponent<VerticalLayoutGroup>();
            rv.padding = new RectOffset(14, 14, 14, 14);
            rv.spacing = 8;
            rv.childControlWidth = true;
            rv.childControlHeight = false;

            int shown = Mathf.Min(6, gm.State.chronicle.Count);
            for (int i = 0; i < shown; i++)
            {
                ChronicleEntry entry = gm.State.chronicle[i];
                AddLayoutText(right, $"<color=#FFD97D><b>{entry.title}</b></color>\n{entry.summary}", 13, ColMuted, 76);
            }
        }

        // === OPTIONS / SAVE MODAL ===
        private void BuildOptionsModal()
        {
            GameManager gm = GameManager.Instance;
            RectTransform card = CreateModalCard(580, 460);
            GameObject head = CreatePanel("Head", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -60), Vector2.zero, ColMidPanel);
            AddBorder(head, ColBorderGold);
            Text ht = CreateText("Title", head.transform, "ZAPIS GRY I OPCJE", 19, TextAnchor.MiddleLeft, ColGoldBright, FontStyle.Bold);
            SetPadding(ht.rectTransform, 20, 4, 70, 4);
            CreateCloseButton(head.transform);

            RectTransform body = CreatePanel("Body", card, new Vector2(0, 0), new Vector2(1, 1), new Vector2(22, 22), new Vector2(-22, -78), Color.clear).GetComponent<RectTransform>();
            VerticalLayoutGroup vlg = body.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            AddLayoutText(body, $"Plik zapisu JSON:\n{Application.persistentDataPath}", 13, ColMuted, 52);
            AddLayoutButton(body, "ZAPISZ STAN GRY TERAZ", ColGoldBtn, true, () => { gm.SaveGame(); ShowToast("Zapisano stan Warowni!"); }, 48);
            AddLayoutButton(body, gm.State.musicEnabled ? "MUZYKA MEDIEVAL: WŁĄCZONA (Kliknij, aby wyciszyć)" : "MUZYKA MEDIEVAL: WYCISZONA (Kliknij, aby włączyć)", ColMidPanel, true, () => gm.ToggleMusic(), 46);
            AddLayoutButton(body, gm.State.soundEnabled ? "DŹWIĘK OGÓLNY (SFX + MUZ): WŁĄCZONY" : "DŹWIĘK OGÓLNY (SFX + MUZ): WYCISZONY", ColMidPanel, true, () => gm.ToggleSound(), 46);
            AddLayoutButton(body, "NOWA GRA (RESET I WYBÓR ŚCIEŻKI)", new Color(0.45f, 0.14f, 0.12f, 0.96f), true, () =>
            {
                gm.ResetToStartScreen();
                OpenModal("start");
            }, 46);
        }

        // === OFFLINE REPORT MODAL ===
        private void BuildOfflineModal()
        {
            if (!_pendingOffline.HasValue) { CloseModal(); return; }
            OfflineReport r = _pendingOffline.Value;
            RectTransform card = CreateModalCard(580, 340);
            GameObject head = CreatePanel("Head", card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -60), Vector2.zero, ColMidPanel);
            AddBorder(head, ColBorderGold);
            Text ht = CreateText("Title", head.transform, "RAPORT OBOZU PO POWROCIE", 19, TextAnchor.MiddleLeft, ColGoldBright, FontStyle.Bold);
            SetPadding(ht.rectTransform, 20, 4, 20, 4);

            RectTransform body = CreatePanel("Body", card, new Vector2(0, 0), new Vector2(1, 1), new Vector2(24, 24), new Vector2(-24, -78), Color.clear).GetComponent<RectTransform>();
            VerticalLayoutGroup vlg = body.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            AddLayoutText(body, $"Pod Twoją nieobecność ({r.elapsedSec / 60} min) Obóz Cechu i placówki zgromadziły zapasy (50% tempa offline):", 15, ColMuted, 60);
            AddLayoutText(body, $"+{r.goldEarned} Orenów    •    +{r.suppliesEarned} Zasobów", 24, ColGoldBright, 50);
            AddLayoutButton(body, "ODBIERZ I WRÓĆ NA SZLAK", ColGoldBtn, true, CloseModal, 52);
        }

        // === UI FACTORY HELPERS ===
        private RectTransform CreateModalCard(float w, float h)
        {
            GameObject card = CreatePanel("Card", _modalHost, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-w * 0.5f, -h * 0.5f), new Vector2(w * 0.5f, h * 0.5f), ColDarkPanel);
            AddBorder(card, ColBorderGold);
            return card.GetComponent<RectTransform>();
        }

        private void CreateCloseButton(Transform parent)
        {
            GameObject btnObj = CreatePanel("CloseBtn", parent, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-54, -50), new Vector2(-12, -12), ColDarkPanel);
            AddBorder(btnObj, ColBorderGold);
            Button btn = btnObj.AddComponent<Button>();
            btn.onClick.AddListener(CloseModal);
            CreateText("X", btnObj.transform, "✕", 18, TextAnchor.MiddleCenter, ColIvory, FontStyle.Bold);
        }

        private Text CreateStatBox(Transform parent, string text, Color textColor)
        {
            GameObject box = CreatePanel("Stat", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, ColDarkPanel);
            AddBorder(box, ColBorderGold);
            Text t = CreateText("Val", box.transform, text, 15, TextAnchor.MiddleCenter, textColor, FontStyle.Bold);
            return t;
        }

        // === INTERACTIVE 2x2 MINIMAP ===
        private void BuildMinimap()
        {
            _minimapPanel = CreatePanel("MinimapPanel", _hudGroup.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-316, 82), new Vector2(-18, 272), ColDarkPanel);
            AddBorder(_minimapPanel, ColBorderGold);

            Text header = CreateText("MinimapHdr", _minimapPanel.transform, "MAPA CZTERECH KRAIN [M] — Kliknij, aby iść", 11, TextAnchor.UpperCenter, ColGoldBright, FontStyle.Bold);
            SetPadding(header.rectTransform, 4, 4, 4, 166);

            GameObject mapArea = CreatePanel("MapArea", _minimapPanel.transform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(6, 6), new Vector2(-6, -24), new Color(0.08f, 0.07f, 0.05f, 1f));
            _minimapCanvasRect = mapArea.GetComponent<RectTransform>();

            // 2x2 painted region thumbnails
            AddMinimapTile(mapArea.transform, "NW", mapTileNW, new Vector2(0f, 0.5f), new Vector2(0.5f, 1f));
            AddMinimapTile(mapArea.transform, "NE", mapTileNE, new Vector2(0.5f, 0.5f), new Vector2(1f, 1f));
            AddMinimapTile(mapArea.transform, "SW", mapTileSW, new Vector2(0f, 0f), new Vector2(0.5f, 0.5f));
            AddMinimapTile(mapArea.transform, "SE", mapTileSE, new Vector2(0.5f, 0f), new Vector2(1f, 0.5f));

            // Click-to-walk handler on minimap
            MinimapClickCatcher clicker = mapArea.AddComponent<MinimapClickCatcher>();
            clicker.onClickNorm = (nx, ny) =>
            {
                if (heroController != null)
                {
                    heroController.WalkToNorm(nx, ny);
                }
            };

            // Landmark dots
            _minimapLandmarkDots.Clear();
            GameManager gm = GameManager.Instance;
            if (gm?.Data?.landmarks != null)
            {
                foreach (LandmarkDef lm in gm.Data.landmarks)
                {
                    float ay = 1f - lm.y;
                    GameObject dot = CreatePanel($"LmDot_{lm.id}", mapArea.transform, new Vector2(lm.x, ay), new Vector2(lm.x, ay), new Vector2(-4, -4), new Vector2(4, 4), ColGoldBright);
                    dot.GetComponent<Image>().raycastTarget = false;
                    AddBorder(dot, ColInk);
                    _minimapLandmarkDots[lm.id] = dot.GetComponent<Image>();
                }
            }

            // Pool of encounter dots
            _minimapEncounterDots.Clear();
            for (int i = 0; i < 8; i++)
            {
                GameObject edot = CreatePanel($"EncDot_{i}", mapArea.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-3.5f, -3.5f), new Vector2(3.5f, 3.5f), new Color(0.85f, 0.40f, 0.95f, 1f));
                edot.GetComponent<Image>().raycastTarget = false;
                edot.SetActive(false);
                _minimapEncounterDots.Add(edot.GetComponent<RectTransform>());
            }

            // Hero dot
            GameObject heroDot = CreatePanel("HeroDot", mapArea.transform, new Vector2(0.234f, 0.6925f), new Vector2(0.234f, 0.6925f), new Vector2(-5, -5), new Vector2(5, 5), Color.white);
            heroDot.GetComponent<Image>().raycastTarget = false;
            AddBorder(heroDot, new Color(0.95f, 0.25f, 0.2f, 1f));
            _minimapHeroDot = heroDot.GetComponent<RectTransform>();
        }

        private void AddMinimapTile(Transform parent, string name, Sprite sprite, Vector2 aMin, Vector2 aMax)
        {
            GameObject tile = CreatePanel($"Tile_{name}", parent, aMin, aMax, Vector2.zero, Vector2.zero, sprite != null ? Color.white : ColMidPanel);
            Image img = tile.GetComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
        }

        private void UpdateMinimapMarkers()
        {
            GameManager gm = GameManager.Instance;
            if (gm?.State == null || _minimapHeroDot == null) return;

            float hy = 1f - gm.State.heroNormY;
            _minimapHeroDot.anchorMin = new Vector2(gm.State.heroNormX, hy);
            _minimapHeroDot.anchorMax = new Vector2(gm.State.heroNormX, hy);

            foreach (var kv in _minimapLandmarkDots)
            {
                if (kv.Value == null) continue;
                bool done = gm.State.resolvedLandmarks.Contains(kv.Key);
                kv.Value.color = done ? ColEmerald : ColGoldBright;
            }

            if (TrailEncounterManager.Instance != null)
            {
                var encs = TrailEncounterManager.Instance.GetActiveEncounters();
                for (int i = 0; i < _minimapEncounterDots.Count; i++)
                {
                    if (i < encs.Count)
                    {
                        float ey = 1f - encs[i].normY;
                        _minimapEncounterDots[i].anchorMin = new Vector2(encs[i].normX, ey);
                        _minimapEncounterDots[i].anchorMax = new Vector2(encs[i].normX, ey);
                        _minimapEncounterDots[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        _minimapEncounterDots[i].gameObject.SetActive(false);
                    }
                }
            }
        }

        private Text CreateTopButtonWithText(Transform parent, string label, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            GameObject box = CreatePanel("TopBtn", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, bg);
            AddBorder(box, ColGoldBright);
            Button btn = box.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            return CreateText("Lbl", box.transform, label, 13, TextAnchor.MiddleCenter, ColIvory, FontStyle.Bold);
        }

        private void CreateTopButton(Transform parent, string label, Color bg, UnityEngine.Events.UnityAction onClick)
        {
            CreateTopButtonWithText(parent, label, bg, onClick);
        }

        private void AddLayoutText(Transform parent, string content, int size, Color color, float height)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = height;
            Text t = go.AddComponent<Text>();
            t.font = _font;
            t.text = content;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAnchor.UpperLeft;
            t.supportRichText = true;
        }

        private void AddLayoutButton(Transform parent, string label, Color bg, bool interactable, UnityEngine.Events.UnityAction onClick, float height = 52f)
        {
            GameObject go = new GameObject("Btn", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredHeight = height;
            Image img = go.GetComponent<Image>();
            img.color = interactable ? bg : new Color(bg.r * 0.5f, bg.g * 0.5f, bg.b * 0.5f, 0.55f);
            AddBorder(go, interactable ? ColBorderGold : new Color(0.4f, 0.35f, 0.25f, 0.5f));
            Button btn = go.GetComponent<Button>();
            btn.interactable = interactable;
            btn.onClick.AddListener(onClick);

            Text t = CreateText("Lbl", go.transform, label, 15, TextAnchor.MiddleLeft, interactable ? ColIvory : ColMuted, FontStyle.Bold);
            SetPadding(t.rectTransform, 14, 6, 14, 6);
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
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Text t = go.AddComponent<Text>();
            t.font = _font;
            t.text = content;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.fontStyle = style;
            t.supportRichText = true;
            return t;
        }

        private static void SetPadding(RectTransform rt, float left, float top, float right, float bottom)
        {
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void AddBorder(GameObject go, Color color)
        {
            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(2f, -2f);
        }
    }

    public class MinimapClickCatcher : MonoBehaviour, IPointerClickHandler
    {
        public System.Action<float, float> onClickNorm;

        public void OnPointerClick(PointerEventData eventData)
        {
            RectTransform rt = GetComponent<RectTransform>();
            if (rt == null || onClickNorm == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, eventData.position, eventData.pressEventCamera, out Vector2 local))
            {
                Rect r = rt.rect;
                float nx = Mathf.Clamp01((local.x - r.xMin) / r.width);
                float nyBottomUp = Mathf.Clamp01((local.y - r.yMin) / r.height);
                float ny = 1f - nyBottomUp; // convert UI bottom-origin to world top-origin
                onClickNorm.Invoke(nx, ny);
            }
        }
    }
}
