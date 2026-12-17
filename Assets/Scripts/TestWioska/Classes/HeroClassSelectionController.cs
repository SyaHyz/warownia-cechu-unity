using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace WarowniaCechu.TestWioska
{
    /// <summary>
    /// Full Witcher/Gwent-style Hero Class & Faction Selection screen controller.
    /// Manages card selection, bottom summary bar, starting gear display, and live application
    /// of the chosen class to HeroPawn, rebuilt settlement houses, faction banners, and lighting.
    /// </summary>
    public class HeroClassSelectionController : MonoBehaviour
    {
        public static event Action<HeroClassData> OnClassConfirmed;

        [Header("Dostępne Klasy (ScriptableObjects)")]
        public HeroClassData[] availableClasses;
        public HeroClassId defaultClass = HeroClassId.Witcher;
        public bool openOnStart = true;

        [Header("Referencje Sceny TestWioska")]
        public VillageHeroController hero;
        public ConstructionSite constructionSite;
        public SpriteRenderer completedHouseRenderer;
        public SpriteRenderer[] settlementBannerRenderers;
        public Light2D siteWarmLight;

        [Header("UI — Ekran Wyboru Klasy")]
        public GameObject selectionOverlayRoot;
        public HeroClassCardView[] cardViews;
        public Sprite filledDiamondSprite;
        public Sprite emptyDiamondSprite;

        [Header("UI — Dolny Panel Szczegółów")]
        public Text selectedHeaderText;
        public Image selectedHousePreview;
        public Text selectedHouseCaption;
        public Image selectedHeroPreview;
        public Text selectedDescriptionText;
        public Image[] equipmentIconSlots;
        public Text[] equipmentLabelSlots;
        public Button confirmButton;
        public Button backButton;

        [Header("UI — Kompaktowy Przycisk na HUD")]
        public Text hudClassLabel;
        public Button hudOpenButton;

        public HeroClassData ActiveClass => _confirmedClass;
        public bool IsSelectionOpen => selectionOverlayRoot != null && selectionOverlayRoot.activeSelf;

        private HeroClassData _previewedClass;
        private HeroClassData _confirmedClass;
        private float _baseHeroMoveSpeed = 4.2f;
        private float _baseHeroInteractRadius = 1.9f;
        private bool _capturedBaseStats;

        private void Awake()
        {
            if (hero == null) hero = FindAnyObjectByType<VillageHeroController>();
            if (constructionSite == null) constructionSite = FindAnyObjectByType<ConstructionSite>();

            if (hero != null && !_capturedBaseStats)
            {
                _baseHeroMoveSpeed = hero.moveSpeed;
                _baseHeroInteractRadius = hero.treeInteractRadius;
                _capturedBaseStats = true;
            }
        }

        private void Start()
        {
            // Disable older 3-guild badge switcher if still present so there's zero duplicate HUD
            VillageGuildClassController legacy = GetComponent<VillageGuildClassController>();
            if (legacy != null) legacy.enabled = false;

            // Bind all 4 class cards
            if (cardViews != null && availableClasses != null)
            {
                for (int i = 0; i < Math.Min(cardViews.Length, availableClasses.Length); i++)
                {
                    if (cardViews[i] != null && availableClasses[i] != null)
                    {
                        cardViews[i].Bind(availableClasses[i], filledDiamondSprite, emptyDiamondSprite, SelectPreview);
                    }
                }
            }

            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveAllListeners();
                confirmButton.onClick.AddListener(ConfirmSelection);
            }
            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(CloseWithoutConfirming);
            }
            if (hudOpenButton != null)
            {
                hudOpenButton.onClick.RemoveAllListeners();
                hudOpenButton.onClick.AddListener(ToggleSelectionScreen);
            }

            HeroClassData initial = FindClass(defaultClass);
            if (initial != null)
            {
                ApplyClassToWorld(initial);
                SelectPreview(initial);
            }

            SetSelectionOpen(openOnStart);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                ToggleSelectionScreen();
                return;
            }

            if (IsSelectionOpen)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) SelectPreviewByIndex(0);
                else if (Input.GetKeyDown(KeyCode.Alpha2)) SelectPreviewByIndex(1);
                else if (Input.GetKeyDown(KeyCode.Alpha3)) SelectPreviewByIndex(2);
                else if (Input.GetKeyDown(KeyCode.Alpha4)) SelectPreviewByIndex(3);
                else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) ConfirmSelection();
                else if (Input.GetKeyDown(KeyCode.Escape)) CloseWithoutConfirming();
            }
        }

        public void ToggleSelectionScreen()
        {
            SetSelectionOpen(!IsSelectionOpen);
        }

        public void SetSelectionOpen(bool open)
        {
            if (selectionOverlayRoot != null) selectionOverlayRoot.SetActive(open);

            if (open && _confirmedClass != null)
            {
                SelectPreview(_confirmedClass);
            }

            // Pause hero WASD & interaction cleanly while choosing class without touching VillageHeroController code
            if (hero != null)
            {
                hero.enabled = !open;
                Rigidbody2D rb = hero.GetComponent<Rigidbody2D>();
                if (open && rb != null) rb.linearVelocity = Vector2.zero;
            }
        }

        public void SelectPreviewByIndex(int index)
        {
            if (availableClasses == null || index < 0 || index >= availableClasses.Length) return;
            SelectPreview(availableClasses[index]);
        }

        public void SelectPreview(HeroClassData data)
        {
            if (data == null) return;
            _previewedClass = data;

            if (cardViews != null)
            {
                for (int i = 0; i < cardViews.Length; i++)
                {
                    if (cardViews[i] != null)
                    {
                        cardViews[i].SetSelected(cardViews[i].classData == data);
                    }
                }
            }

            if (selectedHeaderText != null)
            {
                selectedHeaderText.text = $"WYBRANO: {data.displayName.ToUpperInvariant()} ({data.factionName})";
            }
            if (selectedDescriptionText != null)
            {
                selectedDescriptionText.text = data.description;
            }
            if (selectedHousePreview != null && data.completedHouseSprite != null)
            {
                selectedHousePreview.sprite = data.completedHouseSprite;
                selectedHousePreview.preserveAspect = true;
            }
            if (selectedHouseCaption != null)
            {
                selectedHouseCaption.text = data.settlementStyleName;
            }
            if (selectedHeroPreview != null && data.idleAxeFrames != null && data.idleAxeFrames.Length > 0)
            {
                selectedHeroPreview.sprite = data.idleAxeFrames[0];
                selectedHeroPreview.preserveAspect = true;
            }

            if (data.startingEquipment != null && equipmentIconSlots != null && equipmentLabelSlots != null)
            {
                for (int i = 0; i < Math.Min(4, equipmentIconSlots.Length); i++)
                {
                    bool hasItem = i < data.startingEquipment.Length;
                    if (equipmentIconSlots[i] != null)
                    {
                        equipmentIconSlots[i].enabled = hasItem && data.startingEquipment[i].icon != null;
                        if (hasItem) equipmentIconSlots[i].sprite = data.startingEquipment[i].icon;
                        equipmentIconSlots[i].preserveAspect = true;
                    }
                    if (i < equipmentLabelSlots.Length && equipmentLabelSlots[i] != null)
                    {
                        equipmentLabelSlots[i].text = hasItem ? data.startingEquipment[i].itemName : "";
                    }
                }
            }
        }

        public void ConfirmSelection()
        {
            if (_previewedClass != null)
            {
                ApplyClassToWorld(_previewedClass);
            }
            SetSelectionOpen(false);
        }

        public void CloseWithoutConfirming()
        {
            SetSelectionOpen(false);
        }

        public void ApplyClassById(HeroClassId id)
        {
            HeroClassData data = FindClass(id);
            if (data != null)
            {
                SelectPreview(data);
                ApplyClassToWorld(data);
            }
        }

        public void ApplyClassToWorld(HeroClassData data)
        {
            if (data == null) return;
            _confirmedClass = data;

            // 1. Apply Hero sprite sheets & subtle class gameplay bonuses
            if (hero != null)
            {
                hero.idleAxeFrames  = data.idleAxeFrames;
                hero.runAxeFrames   = data.runAxeFrames;
                hero.chopAxeFrames  = data.chopAxeFrames;
                hero.hammerFrames   = data.hammerFrames;
                hero.idleWoodFrames = data.idleWoodFrames;
                hero.runWoodFrames  = data.runWoodFrames;

                hero.moveSpeed = _baseHeroMoveSpeed * Mathf.Clamp(data.moveSpeedMultiplier, 0.85f, 1.30f);
                hero.treeInteractRadius = _baseHeroInteractRadius + Mathf.Clamp(data.interactRadiusBonus, 0f, 0.8f);

                SpriteRenderer hsr = hero.GetComponent<SpriteRenderer>();
                if (hsr != null && data.idleAxeFrames != null && data.idleAxeFrames.Length > 0)
                {
                    hsr.sprite = data.idleAxeFrames[0];
                }

                if (!hero.IsBusy)
                {
                    SpriteFrameAnimator anim = hero.GetComponent<SpriteFrameAnimator>();
                    bool carrying = VillageGameManager.Instance != null && VillageGameManager.Instance.heroCarriedWood > 0;
                    if (anim != null)
                    {
                        anim.Play(carrying ? data.idleWoodFrames : data.idleAxeFrames, true, 8f);
                    }
                }
            }

            // 2. Apply Settlement Style: Rebuilt House + Faction Banners on Storage Stronghold + Window Light
            if (completedHouseRenderer == null && constructionSite != null)
            {
                Transform hut = constructionSite.transform.Find("Stage3_Complete/HutComplete");
                if (hut != null) completedHouseRenderer = hut.GetComponent<SpriteRenderer>();
            }
            if (completedHouseRenderer != null && data.completedHouseSprite != null)
            {
                completedHouseRenderer.sprite = data.completedHouseSprite;
            }

            if (settlementBannerRenderers != null && data.settlementBannerSprite != null)
            {
                for (int i = 0; i < settlementBannerRenderers.Length; i++)
                {
                    if (settlementBannerRenderers[i] != null)
                    {
                        settlementBannerRenderers[i].sprite = data.settlementBannerSprite;
                        SpriteRenderer parentSr = settlementBannerRenderers[i].transform.parent != null
                            ? settlementBannerRenderers[i].transform.parent.GetComponent<SpriteRenderer>()
                            : null;
                        if (parentSr != null)
                        {
                            settlementBannerRenderers[i].sortingOrder = parentSr.sortingOrder + 5;
                        }
                    }
                }
            }

            if (siteWarmLight != null)
            {
                siteWarmLight.color = data.settlementLightColor;
            }

            // 3. Update compact HUD pill
            if (hudClassLabel != null)
            {
                hudClassLabel.text = $"{data.displayName}  [K]";
                hudClassLabel.color = Color.Lerp(data.highlightColor, Color.white, 0.35f);
            }

            OnClassConfirmed?.Invoke(data);
        }

        private HeroClassData FindClass(HeroClassId id)
        {
            if (availableClasses == null) return null;
            for (int i = 0; i < availableClasses.Length; i++)
            {
                if (availableClasses[i] != null && availableClasses[i].classId == id) return availableClasses[i];
            }
            return availableClasses.Length > 0 ? availableClasses[0] : null;
        }
    }
}
