#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Creates the 4 HeroClassData ScriptableObjects (Witcher, Sorceress, Scout, Knight),
    /// imports & slices all portraits, crests, equipment icons, banners, faction houses & 4 realistic character sets,
    /// builds the dark-parchment Witcher/Gwent Class Selection uGUI screen in TestWioska.unity,
    /// and mounts dynamic faction banners on StorageBuilding.
    /// </summary>
    public static class TestWioskaClassSelectionBuilder
    {
        private const string DataDir   = "Assets/ArtWarownia/Data/Classes";
        private const string UiDir     = "Assets/ArtWarownia/UI/ClassSelect";
        private const string HouseDir  = "Assets/ArtWarownia/Buildings/Factions";
        private const string CharDir   = "Assets/ArtWarownia/Characters/Factions";
        private const string MatDir    = "Assets/ArtWarownia/Materials";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";
        private const float PPU = 64f;

        [MenuItem("Warownia Cechu/TestWioska — Ekran Wyboru 4 Klas Postaci")]
        public static void BuildMenu()
        {
            BuildClassSelectionSystem(true);
        }

        public static void BuildClassSelectionSystem(bool showDialog = false)
        {
            if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir);

            // 1. Import UI textures & icons
            Sprite parchmentSp = ConfigureUiSprite($"{UiDir}/ui_parchment_card.png", false);
            Sprite diamFilled  = ConfigureUiSprite($"{UiDir}/ui_diamond_filled.png", false);
            Sprite diamEmpty   = ConfigureUiSprite($"{UiDir}/ui_diamond_empty.png", false);

            // 2. Build / update the 4 ScriptableObject class definitions
            HeroClassData witcher = CreateOrUpdateClassAsset(
                $"{DataDir}/ClassData_Witcher.asset",
                HeroClassId.Witcher, "Wiedźmin", "Szkoła Wilka",
                Hex("#8B1E1E"), Hex("#D64538"), new Color(1.0f, 0.56f, 0.24f, 1f),
                new[] { Stat("Walka wręcz", 5), Stat("Znaki", 4), Stat("Alchemia", 4), Stat("Przetrwanie", 3) },
                "Pogromca Potworów",
                "+Obrażenia przeciw potworom, eliksiry i premie do walki w nocy",
                "Kieruj wiedźmińskim rzemiosłem. Zwiększa skuteczność walki w nocy, pozwala warzyć eliksiry, regenerować zdrowie oraz odpierać najazdy potworów na osadę.",
                "Warsztat Cechu", "Czerwone dachy, sztandary z wilkiem i warzelnia",
                new[] {
                    Eq("Srebrny\nmiecz",    $"{UiDir}/Equipment/eq_silver_sword.png"),
                    Eq("Eliksir\nJaskółka", $"{UiDir}/Equipment/eq_swallow.png"),
                    Eq("Petardy",           $"{UiDir}/Equipment/eq_petard.png"),
                    Eq("Znak\nIgni",        $"{UiDir}/Equipment/eq_igni.png")
                },
                1.05f, 1.15f, 0.15f,
                $"{UiDir}/Portraits/portrait_witcher.png",
                $"{UiDir}/Crests/crest_witcher.png",
                $"{UiDir}/Banners/banner_witcher.png",
                $"{HouseDir}/house_faction_witcher.png",
                $"{CharDir}/Witcher", "faction_witcher"
            );

            HeroClassData sorceress = CreateOrUpdateClassAsset(
                $"{DataDir}/ClassData_Sorceress.asset",
                HeroClassId.Sorceress, "Czarodziejka", "Loża Czarodziejek",
                Hex("#4A154B"), Hex("#A84AC4"), new Color(0.76f, 0.42f, 1.0f, 1f),
                new[] { Stat("Magia", 5), Stat("Badania", 5), Stat("Alchemia", 4), Stat("Obrona", 2) },
                "Arkanum Magii",
                "Leczenie, portale, szybsze badania i zaklęcia obszarowe",
                "Opanuj tajemne arkanum Loży. Zapewnia szybsze badania technologiczne, magiczne kapliczki, zaklęcia ochronne oraz potężną moc wsparcia osady.",
                "Wieża & Pracownia", "Fioletowe dachy, kapliczki i kryształy",
                new[] {
                    Eq("Kostur\nAmulet",   $"{UiDir}/Equipment/eq_staff.png"),
                    Eq("Eliksir\nmany",    $"{UiDir}/Equipment/eq_mana_potion.png"),
                    Eq("Magiczny\nzwój",   $"{UiDir}/Equipment/eq_scroll.png"),
                    Eq("Kamień\nruniczny", $"{UiDir}/Equipment/eq_runestone.png")
                },
                1.00f, 1.00f, 0.50f,
                $"{UiDir}/Portraits/portrait_sorceress.png",
                $"{UiDir}/Crests/crest_sorceress.png",
                $"{UiDir}/Banners/banner_sorceress.png",
                $"{HouseDir}/house_faction_sorceress.png",
                $"{CharDir}/Sorceress", "faction_sorceress"
            );

            HeroClassData scout = CreateOrUpdateClassAsset(
                $"{DataDir}/ClassData_Scout.asset",
                HeroClassId.Scout, "Zwiadowca", "Scoia'tael",
                Hex("#1E4620"), Hex("#4B9C4D"), new Color(0.60f, 0.94f, 0.50f, 1f),
                new[] { Stat("Łucznictwo", 5), Stat("Mobilność", 5), Stat("Przetrwanie", 4), Stat("Pułapki", 4) },
                "Leśny Kamuflaż",
                "+Zbiory drewna i ziół, skradanie oraz szybkie pułapki",
                "Mistrz leśnych szlaków i zasadzek. Przyspiesza poruszanie się po puszczy, zwiększa wydajność zbiorów drewna i ziół oraz maskuje osadę w gęstwinie.",
                "Obóz Zwiadowców", "Zielone dachy z mchu, pnącza i trofea",
                new[] {
                    Eq("Łuk\nrefleksyjny", $"{UiDir}/Equipment/eq_bow.png"),
                    Eq("Strzały\nmyśliw.", $"{UiDir}/Equipment/eq_arrows.png"),
                    Eq("Sidła /\nPułapka", $"{UiDir}/Equipment/eq_trap.png"),
                    Eq("Zioła\nlecznicze", $"{UiDir}/Equipment/eq_herbs.png")
                },
                1.16f, 1.15f, 0.25f,
                $"{UiDir}/Portraits/portrait_scout.png",
                $"{UiDir}/Crests/crest_scout.png",
                $"{UiDir}/Banners/banner_scout.png",
                $"{HouseDir}/house_faction_scout.png",
                $"{CharDir}/Scout", "faction_scout"
            );

            HeroClassData knight = CreateOrUpdateClassAsset(
                $"{DataDir}/ClassData_Knight.asset",
                HeroClassId.Knight, "Rycerz / Strażnik", "Wojska Północy",
                Hex("#1A365D"), Hex("#3E74BA"), new Color(0.54f, 0.78f, 1.0f, 1f),
                new[] { Stat("Pancerz", 5), Stat("Budownictwo", 5), Stat("Dowodzenie", 4), Stat("Walka wręcz", 4) },
                "Fortyfikacje",
                "+Wytrzymałość budynków, szybsza budowa murów i obrona",
                "Weteran temerskich garnizonów. Wzmacnia fortyfikacje osady, przyspiesza wznoszenie umocnień oraz zapewnia niezłomną obronę przed nocnym oblężeniem.",
                "Garnizon / Wartownia", "Niebieskie dachy, wieżyczki i tarcze",
                new[] {
                    Eq("Stalowy\nmiecz",    $"{UiDir}/Equipment/eq_steel_sword.png"),
                    Eq("Tarcza\nherbowa",   $"{UiDir}/Equipment/eq_shield.png"),
                    Eq("Racje\npolowe",     $"{UiDir}/Equipment/eq_rations.png"),
                    Eq("Zestaw\nnaprawczy", $"{UiDir}/Equipment/eq_repair_kit.png")
                },
                0.98f, 1.05f, 0.20f,
                $"{UiDir}/Portraits/portrait_knight.png",
                $"{UiDir}/Crests/crest_knight.png",
                $"{UiDir}/Banners/banner_knight.png",
                $"{HouseDir}/house_faction_knight.png",
                $"{CharDir}/Knight", "faction_knight"
            );

            HeroClassData[] allClasses = { witcher, sorceress, scout, knight };

            // 3. Open TestWioska.unity and mount settlement banners + build full Class Selection uGUI
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_Warownia_SpriteLit.mat");

            // Mount 2 Faction Banners on StorageBuilding walls flanking the ruined gate!
            SpriteRenderer[] banners = MountStorageFactionBanners(witcher.settlementBannerSprite, spriteLitMat);

            // Configure CanvasScaler neatly for 1920x1080 responsive layout
            Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("[Warownia Cechu] Brak Canvas w scenie TestWioska!");
                return;
            }
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            // Clean old GuildClassBadge & previous ClassSelectionOverlay
            DestroyChildIfFound(canvas.transform, "GuildClassBadge");
            DestroyChildIfFound(canvas.transform, "ClassSelectHudButton");
            DestroyChildIfFound(canvas.transform, "ClassSelectionOverlay");

            // Build top-right compact HUD pill to re-open Class Selection anytime ([K])
            Text hudLabel;
            Button hudBtn = BuildCompactHudButton(canvas.transform, out hudLabel);

            // Build the full Gwent/Witcher Parchment Class Selection Screen!
            HeroClassSelectionController ctrl = EnsureSelectionController();
            ctrl.availableClasses = allClasses;
            ctrl.defaultClass = HeroClassId.Witcher;
            ctrl.openOnStart = true;
            ctrl.hero = UnityEngine.Object.FindAnyObjectByType<VillageHeroController>();
            ctrl.constructionSite = UnityEngine.Object.FindAnyObjectByType<ConstructionSite>();
            if (ctrl.constructionSite != null)
            {
                Transform hut = ctrl.constructionSite.transform.Find("Stage3_Complete/HutComplete");
                if (hut != null) ctrl.completedHouseRenderer = hut.GetComponent<SpriteRenderer>();
                Transform sl = ctrl.constructionSite.transform.Find("SiteLight_Warm");
                if (sl != null) ctrl.siteWarmLight = sl.GetComponent<Light2D>();
            }
            ctrl.settlementBannerRenderers = banners;
            ctrl.filledDiamondSprite = diamFilled;
            ctrl.emptyDiamondSprite = diamEmpty;
            ctrl.hudClassLabel = hudLabel;
            ctrl.hudOpenButton = hudBtn;

            BuildClassSelectionOverlayUI(canvas.transform, ctrl, allClasses, parchmentSp, diamFilled, diamEmpty);

            // Apply default Witcher visuals in-scene right away so Edit Mode & initial backdrop look sharp
            ctrl.ApplyClassToWorld(witcher);
            ctrl.SelectPreview(witcher);
            ctrl.selectionOverlayRoot.SetActive(true);

            // Disable legacy 3-guild controller so there is zero conflict
            VillageGuildClassController legacy = ctrl.GetComponent<VillageGuildClassController>();
            if (legacy != null) legacy.enabled = false;

            // Record prefab modifications on HeroPawn so Play Mode starts with Witcher cleanly
            if (ctrl.hero != null)
            {
                EditorUtility.SetDirty(ctrl.hero);
                if (PrefabUtility.IsPartOfPrefabInstance(ctrl.hero))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(ctrl.hero);
                SpriteRenderer hsr = ctrl.hero.GetComponent<SpriteRenderer>();
                if (hsr != null)
                {
                    EditorUtility.SetDirty(hsr);
                    if (PrefabUtility.IsPartOfPrefabInstance(hsr))
                        PrefabUtility.RecordPrefabInstancePropertyModifications(hsr);
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zbudowano pełny ekran wyboru 4 klas postaci (Wiedźmin, Czarodziejka, Zwiadowca, Rycerz) + 4 ScriptableObjects + wygląd osady!");
            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "Ekran Wyboru Klas Gotowy!",
                    "Utworzono 4 klasy (ScriptableObjects), ekran wyboru w stylu mrocznego fantasy oraz warianty bohaterów i osady.",
                    "OK"
                );
            }
        }

        private static HeroClassSelectionController EnsureSelectionController()
        {
            GameObject gm = GameObject.Find("VillageGameManager");
            if (gm == null) gm = new GameObject("VillageGameManager");
            HeroClassSelectionController c = gm.GetComponent<HeroClassSelectionController>();
            if (c == null) c = gm.AddComponent<HeroClassSelectionController>();
            return c;
        }

        private static SpriteRenderer[] MountStorageFactionBanners(Sprite defaultBanner, Material mat)
        {
            GameObject storage = GameObject.Find("StorageBuilding");
            if (storage == null) return Array.Empty<SpriteRenderer>();

            DestroyChildIfFound(storage.transform, "FactionBanner_L");
            DestroyChildIfFound(storage.transform, "FactionBanner_R");

            SpriteRenderer storageSr = storage.GetComponent<SpriteRenderer>();
            int order = storageSr != null ? storageSr.sortingOrder + 2 : 500;

            SpriteRenderer bL = SpawnBanner(storage.transform, "FactionBanner_L", new Vector3(-0.46f, -0.82f, 0f), defaultBanner, mat, order);
            SpriteRenderer bR = SpawnBanner(storage.transform, "FactionBanner_R", new Vector3( 0.46f, -0.82f, 0f), defaultBanner, mat, order);
            return new[] { bL, bR };
        }

        private static SpriteRenderer SpawnBanner(Transform parent, string name, Vector3 localPos, Sprite sp, Material mat, int order)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sharedMaterial = mat;
            sr.color = new Color(0.95f, 0.92f, 0.88f, 1f);
            sr.sortingOrder = order;
            return sr;
        }

        private static Button BuildCompactHudButton(Transform canvasRoot, out Text label)
        {
            GameObject go = new GameObject("ClassSelectHudButton");
            go.transform.SetParent(canvasRoot, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-24f, -20f);
            rt.sizeDelta = new Vector2(270f, 48f);

            Image bg = go.AddComponent<Image>();
            bg.color = new Color(0.14f, 0.11f, 0.09f, 0.88f);
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = new Color(0.54f, 0.41f, 0.24f, 0.95f);
            ol.effectDistance = new Vector2(2f, -2f);

            Button btn = go.AddComponent<Button>();
            label = CreateText(go.transform, "Label", "Wiedźmin  [K]", 20, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.96f, 0.86f, 0.68f, 1f));
            StretchFull(label.rectTransform, 8f, 4f, 8f, 4f);
            return btn;
        }

        private static void BuildClassSelectionOverlayUI(
            Transform canvasRoot, HeroClassSelectionController ctrl, HeroClassData[] classes,
            Sprite parchmentSp, Sprite diamFilled, Sprite diamEmpty)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Full-screen dark vignette backdrop over live village (last sibling so HUD counters dim behind it!)
            GameObject root = new GameObject("ClassSelectionOverlay");
            root.transform.SetParent(canvasRoot, false);
            root.transform.SetAsLastSibling();
            RectTransform rootRt = root.AddComponent<RectTransform>();
            StretchFull(rootRt, 0f, 0f, 0f, 0f);
            Image dim = root.AddComponent<Image>();
            dim.color = new Color(0.05f, 0.06f, 0.07f, 0.76f);
            ctrl.selectionOverlayRoot = root;

            // =========================================================================
            // 1. TOP WOOD & PARCHMENT HEADER BANNER ("WYBÓR KLASY POSTACI")
            // =========================================================================
            GameObject headerWood = CreatePanel(root.transform, "HeaderBannerWood", new Color(0.32f, 0.22f, 0.14f, 0.98f), new Color(0.12f, 0.08f, 0.06f, 1f), 3f);
            RectTransform hrt = headerWood.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.5f, 1f);
            hrt.anchorMax = new Vector2(0.5f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.anchoredPosition = new Vector2(0f, -24f);
            hrt.sizeDelta = new Vector2(960f, 102f);

            GameObject headerInner = CreatePanel(headerWood.transform, "HeaderParchment", new Color(0.89f, 0.82f, 0.68f, 1f), new Color(0.24f, 0.16f, 0.10f, 1f), 2f);
            StretchFull(headerInner.GetComponent<RectTransform>(), 90f, 10f, 90f, 10f);

            Text titleTxt = CreateText(headerInner.transform, "Title", "WYBÓR KLASY POSTACI", 36, FontStyle.Bold, TextAnchor.UpperCenter, new Color(0.14f, 0.09f, 0.06f, 1f), font);
            RectTransform trt = titleTxt.rectTransform;
            trt.anchorMin = new Vector2(0f, 0.42f); trt.anchorMax = new Vector2(1f, 0.96f); trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

            Text subTxt = CreateText(headerInner.transform, "Subtitle", "Wybierz pochodzenie bohatera, unikalne cechy oraz styl osady", 18, FontStyle.Normal, TextAnchor.LowerCenter, new Color(0.28f, 0.20f, 0.14f, 1f), font);
            RectTransform srt = subTxt.rectTransform;
            srt.anchorMin = new Vector2(0f, 0.08f); srt.anchorMax = new Vector2(1f, 0.46f); srt.offsetMin = Vector2.zero; srt.offsetMax = Vector2.zero;

            // =========================================================================
            // 2. FOUR PARCHMENT CLASS CARDS ROW
            // =========================================================================
            GameObject cardsRow = new GameObject("CardsRow");
            cardsRow.transform.SetParent(root.transform, false);
            RectTransform crt = cardsRow.AddComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.pivot = new Vector2(0.5f, 0.5f);
            crt.anchoredPosition = new Vector2(0f, 52f);
            crt.sizeDelta = new Vector2(1600f, 620f);

            HorizontalLayoutGroup hlg = cardsRow.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 28f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            HeroClassCardView[] views = new HeroClassCardView[classes.Length];
            for (int i = 0; i < classes.Length; i++)
            {
                views[i] = BuildSingleClassCard(cardsRow.transform, classes[i], parchmentSp, diamFilled, diamEmpty, font);
            }
            ctrl.cardViews = views;

            // =========================================================================
            // 3. BOTTOM DETAILS, EQUIPMENT & CONFIRMATION PANEL
            // =========================================================================
            GameObject bottomBox = CreatePanel(root.transform, "BottomDetailsPanel", new Color(0.88f, 0.81f, 0.67f, 0.98f), new Color(0.18f, 0.12f, 0.08f, 1f), 3f);
            RectTransform brt = bottomBox.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0f);
            brt.anchorMax = new Vector2(0.5f, 0f);
            brt.pivot = new Vector2(0.5f, 0f);
            brt.anchoredPosition = new Vector2(0f, 34f);
            brt.sizeDelta = new Vector2(1240f, 204f);

            // Top selected title plaque overlapping top border of bottom bar
            GameObject selTag = CreatePanel(bottomBox.transform, "SelectedHeaderTag", new Color(0.92f, 0.86f, 0.72f, 1f), new Color(0.22f, 0.14f, 0.09f, 1f), 2f);
            RectTransform strt = selTag.GetComponent<RectTransform>();
            strt.anchorMin = new Vector2(0.5f, 1f); strt.anchorMax = new Vector2(0.5f, 1f); strt.pivot = new Vector2(0.5f, 0.5f);
            strt.anchoredPosition = new Vector2(0f, 2f);
            strt.sizeDelta = new Vector2(560f, 40f);
            ctrl.selectedHeaderText = CreateText(selTag.transform, "HeaderText", "WYBRANO: WIEDŹMIN (Szkoła Wilka)", 20, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.16f, 0.10f, 0.06f, 1f), font);
            StretchFull(ctrl.selectedHeaderText.rectTransform, 8f, 2f, 8f, 2f);

            // Left: Mini Settlement House + Hero Character Sprite Preview
            GameObject prevHouseGo = new GameObject("HousePreview");
            prevHouseGo.transform.SetParent(bottomBox.transform, false);
            RectTransform phrt = prevHouseGo.AddComponent<RectTransform>();
            phrt.anchorMin = new Vector2(0f, 0.5f); phrt.anchorMax = new Vector2(0f, 0.5f);
            phrt.anchoredPosition = new Vector2(100f, 8f);
            phrt.sizeDelta = new Vector2(126f, 140f);
            ctrl.selectedHousePreview = prevHouseGo.AddComponent<Image>();

            ctrl.selectedHouseCaption = CreateText(bottomBox.transform, "HouseCaption", "Warsztat Cechu", 16, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.18f, 0.12f, 0.08f, 1f), font);
            RectTransform hcrt = ctrl.selectedHouseCaption.rectTransform;
            hcrt.anchorMin = new Vector2(0f, 0f); hcrt.anchorMax = new Vector2(0f, 0f);
            hcrt.anchoredPosition = new Vector2(118f, 22f);
            hcrt.sizeDelta = new Vector2(200f, 28f);

            GameObject prevHeroGo = new GameObject("HeroPreview");
            prevHeroGo.transform.SetParent(bottomBox.transform, false);
            RectTransform hprt = prevHeroGo.AddComponent<RectTransform>();
            hprt.anchorMin = new Vector2(0f, 0.5f); hprt.anchorMax = new Vector2(0f, 0.5f);
            hprt.anchoredPosition = new Vector2(206f, 4f);
            hprt.sizeDelta = new Vector2(150f, 150f);
            ctrl.selectedHeroPreview = prevHeroGo.AddComponent<Image>();

            // Center: Flavor & mechanics description
            ctrl.selectedDescriptionText = CreateText(bottomBox.transform, "DescriptionText", "", 19, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.17f, 0.12f, 0.08f, 1f), font);
            RectTransform drt = ctrl.selectedDescriptionText.rectTransform;
            drt.anchorMin = new Vector2(0.24f, 0.24f); drt.anchorMax = new Vector2(0.65f, 0.86f);
            drt.offsetMin = Vector2.zero; drt.offsetMax = Vector2.zero;

            // Right: Starting Equipment (4 icons + labels)
            Text eqHead = CreateText(bottomBox.transform, "EquipHeader", "Wyposażenie startowe:", 17, FontStyle.Bold, TextAnchor.UpperCenter, new Color(0.18f, 0.12f, 0.08f, 1f), font);
            RectTransform ehrt = eqHead.rectTransform;
            ehrt.anchorMin = new Vector2(0.67f, 0.74f); ehrt.anchorMax = new Vector2(0.98f, 0.90f);
            ehrt.offsetMin = Vector2.zero; ehrt.offsetMax = Vector2.zero;

            ctrl.equipmentIconSlots = new Image[4];
            ctrl.equipmentLabelSlots = new Text[4];
            for (int i = 0; i < 4; i++)
            {
                float xPos = 865f + i * 92f;
                GameObject slotBg = CreatePanel(bottomBox.transform, $"EquipSlot_{i}", new Color(0.80f, 0.72f, 0.58f, 1f), new Color(0.32f, 0.24f, 0.16f, 1f), 1.5f);
                RectTransform slotRt = slotBg.GetComponent<RectTransform>();
                slotRt.anchorMin = new Vector2(0f, 0.5f); slotRt.anchorMax = new Vector2(0f, 0.5f);
                slotRt.anchoredPosition = new Vector2(xPos, 4f);
                slotRt.sizeDelta = new Vector2(68f, 68f);

                GameObject icGo = new GameObject("Icon");
                icGo.transform.SetParent(slotBg.transform, false);
                StretchFull(icGo.AddComponent<RectTransform>(), 6f, 6f, 6f, 6f);
                ctrl.equipmentIconSlots[i] = icGo.AddComponent<Image>();

                Text eqLbl = CreateText(bottomBox.transform, $"EquipLbl_{i}", "", 13, FontStyle.Bold, TextAnchor.UpperCenter, new Color(0.18f, 0.12f, 0.08f, 1f), font);
                RectTransform lrt = eqLbl.rectTransform;
                lrt.anchorMin = new Vector2(0f, 0.5f); lrt.anchorMax = new Vector2(0f, 0.5f);
                lrt.anchoredPosition = new Vector2(xPos, -54f);
                lrt.sizeDelta = new Vector2(88f, 40f);
                ctrl.equipmentLabelSlots[i] = eqLbl;
            }

            // Bottom Action Buttons overlapping bottom border ("ZATWIERDŹ WYBÓR" & "POWRÓT")
            ctrl.confirmButton = CreateWoodButton(bottomBox.transform, "ConfirmButton", "ZATWIERDŹ WYBÓR", new Vector2(-42f, -4f), new Vector2(290f, 48f), new Color(0.50f, 0.34f, 0.18f, 1f), font);
            ctrl.backButton    = CreateWoodButton(bottomBox.transform, "BackButton",    "POWRÓT",          new Vector2(180f, -4f), new Vector2(130f, 44f), new Color(0.34f, 0.26f, 0.20f, 1f), font);
        }

        private static HeroClassCardView BuildSingleClassCard(
            Transform parent, HeroClassData data, Sprite parchmentSp, Sprite diamFilled, Sprite diamEmpty, Font font)
        {
            GameObject cardGo = new GameObject($"Card_{data.classId}");
            cardGo.transform.SetParent(parent, false);
            RectTransform rt = cardGo.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(368f, 616f);

            // Outer glowing selection border (only enabled on selected card!)
            GameObject glowGo = new GameObject("SelectionGlowBorder");
            glowGo.transform.SetParent(cardGo.transform, false);
            StretchFull(glowGo.AddComponent<RectTransform>(), -7f, -7f, -7f, -7f);
            Image glowImg = glowGo.AddComponent<Image>();
            glowImg.color = new Color(0.95f, 0.65f, 0.32f, 0.95f);
            glowImg.enabled = false;

            // Main Parchment Body
            GameObject bodyGo = new GameObject("ParchmentBody");
            bodyGo.transform.SetParent(cardGo.transform, false);
            StretchFull(bodyGo.AddComponent<RectTransform>(), 0f, 0f, 0f, 0f);
            Image bodyImg = bodyGo.AddComponent<Image>();
            if (parchmentSp != null) bodyImg.sprite = parchmentSp;
            else bodyImg.color = new Color(0.89f, 0.82f, 0.68f, 1f);

            Button cardBtn = cardGo.AddComponent<Button>();
            cardBtn.targetGraphic = bodyImg;

            // 1. Top Faction Colored Banner Ribbon
            GameObject bannerGo = CreatePanel(bodyGo.transform, "FactionBanner", data.primaryColor, new Color(0.14f, 0.09f, 0.07f, 1f), 2f);
            RectTransform brt = bannerGo.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.06f, 0.86f); brt.anchorMax = new Vector2(0.94f, 0.975f);
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;

            GameObject crestGo = new GameObject("Crest");
            crestGo.transform.SetParent(bannerGo.transform, false);
            RectTransform crRt = crestGo.AddComponent<RectTransform>();
            crRt.anchorMin = new Vector2(0.5f, 0.5f); crRt.anchorMax = new Vector2(0.5f, 0.5f);
            crRt.sizeDelta = new Vector2(64f, 64f);
            Image crestImg = crestGo.AddComponent<Image>();

            // 2. Hand-Drawn Character Portrait Frame (clean 162:132 ratio matching cropped portraits!)
            GameObject portFrame = CreatePanel(bodyGo.transform, "PortraitFrame", new Color(0.12f, 0.10f, 0.09f, 1f), new Color(0.16f, 0.11f, 0.08f, 1f), 2f);
            RectTransform pfrt = portFrame.GetComponent<RectTransform>();
            pfrt.anchorMin = new Vector2(0.06f, 0.505f); pfrt.anchorMax = new Vector2(0.94f, 0.872f);
            pfrt.offsetMin = Vector2.zero; pfrt.offsetMax = Vector2.zero;

            GameObject portGo = new GameObject("Portrait");
            portGo.transform.SetParent(portFrame.transform, false);
            StretchFull(portGo.AddComponent<RectTransform>(), 3f, 3f, 3f, 3f);
            Image portImg = portGo.AddComponent<Image>();

            // 3. Class Name & Faction Subtitle
            Text titleTxt = CreateText(bodyGo.transform, "ClassName", data.displayName.ToUpperInvariant(), 25, FontStyle.Bold, TextAnchor.UpperCenter, data.primaryColor, font);
            RectTransform tRt = titleTxt.rectTransform;
            tRt.anchorMin = new Vector2(0.05f, 0.445f); tRt.anchorMax = new Vector2(0.95f, 0.508f);
            tRt.offsetMin = Vector2.zero; tRt.offsetMax = Vector2.zero;

            Text facTxt = CreateText(bodyGo.transform, "FactionName", data.factionName, 16, FontStyle.Italic, TextAnchor.UpperCenter, new Color(0.30f, 0.22f, 0.15f, 1f), font);
            RectTransform fRt = facTxt.rectTransform;
            fRt.anchorMin = new Vector2(0.05f, 0.408f); fRt.anchorMax = new Vector2(0.95f, 0.452f);
            fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;

            // 4. Four Stat Rows with Diamond Pips (5 per row)
            Text[] statLbls = new Text[4];
            Image[] statDiams = new Image[20];
            for (int r = 0; r < 4; r++)
            {
                float yTop = 0.398f - r * 0.044f;
                float yBot = yTop - 0.040f;
                Text sl = CreateText(bodyGo.transform, $"StatLbl_{r}", "Stat:", 16, FontStyle.Bold, TextAnchor.MiddleLeft, new Color(0.18f, 0.13f, 0.09f, 1f), font);
                RectTransform slRt = sl.rectTransform;
                slRt.anchorMin = new Vector2(0.08f, yBot); slRt.anchorMax = new Vector2(0.55f, yTop);
                slRt.offsetMin = Vector2.zero; slRt.offsetMax = Vector2.zero;
                statLbls[r] = sl;

                for (int c = 0; c < 5; c++)
                {
                    GameObject dGo = new GameObject($"Diam_{r}_{c}");
                    dGo.transform.SetParent(bodyGo.transform, false);
                    RectTransform dRt = dGo.AddComponent<RectTransform>();
                    float cx = 0.60f + c * 0.070f;
                    float cy = (yTop + yBot) * 0.5f;
                    dRt.anchorMin = new Vector2(cx, cy); dRt.anchorMax = new Vector2(cx, cy);
                    dRt.sizeDelta = new Vector2(20f, 20f);
                    Image dImg = dGo.AddComponent<Image>();
                    dImg.sprite = diamFilled;
                    statDiams[r * 5 + c] = dImg;
                }
            }

            // 5. Special Trait Section
            Text trHead = CreateText(bodyGo.transform, "TraitHeader", "Cecha:", 15, FontStyle.Bold, TextAnchor.UpperLeft, new Color(0.16f, 0.10f, 0.06f, 1f), font);
            trHead.rectTransform.anchorMin = new Vector2(0.07f, 0.178f); trHead.rectTransform.anchorMax = new Vector2(0.93f, 0.214f);
            trHead.rectTransform.offsetMin = Vector2.zero; trHead.rectTransform.offsetMax = Vector2.zero;

            Text trBody = CreateText(bodyGo.transform, "TraitBody", "", 13, FontStyle.Normal, TextAnchor.UpperLeft, new Color(0.24f, 0.18f, 0.12f, 1f), font);
            trBody.rectTransform.anchorMin = new Vector2(0.07f, 0.122f); trBody.rectTransform.anchorMax = new Vector2(0.93f, 0.182f);
            trBody.rectTransform.offsetMin = Vector2.zero; trBody.rectTransform.offsetMax = Vector2.zero;

            // 6. Settlement Style Section + Mini House Preview on Right!
            Text stHead = CreateText(bodyGo.transform, "SettlementHeader", "Styl osady:", 14, FontStyle.Bold, TextAnchor.UpperLeft, new Color(0.16f, 0.10f, 0.06f, 1f), font);
            stHead.rectTransform.anchorMin = new Vector2(0.07f, 0.078f); stHead.rectTransform.anchorMax = new Vector2(0.70f, 0.116f);
            stHead.rectTransform.offsetMin = Vector2.zero; stHead.rectTransform.offsetMax = Vector2.zero;

            Text stBody = CreateText(bodyGo.transform, "SettlementBody", "", 13, FontStyle.Normal, TextAnchor.UpperLeft, new Color(0.26f, 0.20f, 0.14f, 1f), font);
            stBody.rectTransform.anchorMin = new Vector2(0.07f, 0.025f); stBody.rectTransform.anchorMax = new Vector2(0.70f, 0.080f);
            stBody.rectTransform.offsetMin = Vector2.zero; stBody.rectTransform.offsetMax = Vector2.zero;

            GameObject miniHouse = new GameObject("MiniHousePreview");
            miniHouse.transform.SetParent(bodyGo.transform, false);
            RectTransform mhrt = miniHouse.AddComponent<RectTransform>();
            mhrt.anchorMin = new Vector2(0.71f, 0.022f); mhrt.anchorMax = new Vector2(0.95f, 0.135f);
            mhrt.offsetMin = Vector2.zero; mhrt.offsetMax = Vector2.zero;
            Image mhImg = miniHouse.AddComponent<Image>();

            HeroClassCardView view = cardGo.AddComponent<HeroClassCardView>();
            view.classData = data;
            view.cardButton = cardBtn;
            view.selectionGlowBorder = glowImg;
            view.bannerImage = bannerGo.GetComponent<Image>();
            view.crestImage = crestImg;
            view.portraitImage = portImg;
            view.titleText = titleTxt;
            view.factionText = facTxt;
            view.statLabels = statLbls;
            view.statDiamonds = statDiams;
            view.traitTitleText = trHead;
            view.traitBodyText = trBody;
            view.settlementTitleText = stHead;
            view.settlementBodyText = stBody;
            view.settlementPreviewImage = mhImg;
            view.Bind(data, diamFilled, diamEmpty, null);
            return view;
        }

        private static HeroClassData CreateOrUpdateClassAsset(
            string assetPath, HeroClassId id, string displayName, string factionName,
            Color primary, Color highlight, Color lightCol,
            HeroStatRating[] stats, string traitTitle, string traitSummary, string desc,
            string settName, string settSub, StartingEquipmentItem[] gear,
            float moveMul, float chopMul, float reachBonus,
            string portraitPath, string crestPath, string bannerPath, string housePath,
            string charDir, string charPrefix)
        {
            HeroClassData asset = AssetDatabase.LoadAssetAtPath<HeroClassData>(assetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<HeroClassData>();
                AssetDatabase.CreateAsset(asset, assetPath);
            }

            asset.classId = id;
            asset.displayName = displayName;
            asset.factionName = factionName;
            asset.primaryColor = primary;
            asset.highlightColor = highlight;
            asset.settlementLightColor = lightCol;
            asset.stats = stats;
            asset.traitTitle = traitTitle;
            asset.traitSummary = traitSummary;
            asset.description = desc;
            asset.settlementStyleName = settName;
            asset.settlementStyleSubtitle = settSub;
            asset.startingEquipment = gear;
            asset.moveSpeedMultiplier = moveMul;
            asset.chopSpeedMultiplier = chopMul;
            asset.interactRadiusBonus = reachBonus;

            asset.portraitSprite = ConfigureUiSprite(portraitPath, false);
            asset.crestSprite = ConfigureUiSprite(crestPath, false);
            asset.settlementBannerSprite = ConfigurePixelSprite(bannerPath);
            asset.completedHouseSprite = ConfigurePixelSprite(housePath);

            asset.idleAxeFrames  = SliceGrid($"{charDir}/{charPrefix}_idle_axe.png", 192, 192);
            asset.runAxeFrames   = SliceGrid($"{charDir}/{charPrefix}_run_axe.png", 192, 192);
            asset.chopAxeFrames  = SliceGrid($"{charDir}/{charPrefix}_chop_axe.png", 192, 192);
            asset.hammerFrames   = SliceGrid($"{charDir}/{charPrefix}_hammer.png", 192, 192);
            asset.idleWoodFrames = SliceGrid($"{charDir}/{charPrefix}_idle_wood.png", 192, 192);
            asset.runWoodFrames  = SliceGrid($"{charDir}/{charPrefix}_run_wood.png", 192, 192);

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static HeroStatRating Stat(string name, int val) => new HeroStatRating { statName = name, value = val };

        private static StartingEquipmentItem Eq(string name, string iconPath) =>
            new StartingEquipmentItem { itemName = name, icon = ConfigurePixelSprite(iconPath) };

        private static Color Hex(string hex)
        {
            Color c;
            return ColorUtility.TryParseHtmlString(hex, out c) ? c : Color.white;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color fill, Color border, float borderPx)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            Image img = go.AddComponent<Image>();
            img.color = fill;
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = border;
            ol.effectDistance = new Vector2(borderPx, -borderPx);
            return go;
        }

        private static Button CreateWoodButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Color bgCol, Font font)
        {
            GameObject go = CreatePanel(parent, name, bgCol, new Color(0.12f, 0.08f, 0.05f, 1f), 2.5f);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f); rt.anchorMax = new Vector2(0.5f, 0f); rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Button btn = go.AddComponent<Button>();
            Text txt = CreateText(go.transform, "Label", label, 20, FontStyle.Bold, TextAnchor.MiddleCenter, new Color(0.96f, 0.90f, 0.76f, 1f), font);
            StretchFull(txt.rectTransform, 6f, 2f, 6f, 2f);
            Shadow sh = txt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.85f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
            return btn;
        }

        private static Text CreateText(Transform parent, string name, string text, int size, FontStyle style, TextAnchor align, Color color, Font font = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            Text t = go.AddComponent<Text>();
            t.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = align;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        private static void StretchFull(RectTransform rt, float l, float b, float r, float t)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        private static void DestroyChildIfFound(Transform parent, string name)
        {
            Transform t = parent.Find(name);
            if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject);
        }

        private static Sprite ConfigureUiSprite(string assetPath, bool pointFilter)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return null;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100f;
            imp.filterMode = pointFilter ? FilterMode.Point : FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Sprite ConfigurePixelSprite(string assetPath)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return null;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = PPU;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Sprite[] SliceGrid(string assetPath, int cellW, int cellH)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return Array.Empty<Sprite>();

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.spritePixelsPerUnit = PPU;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            int cols = tex.width / cellW;
            int rows = tex.height / cellH;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(imp);
            dataProvider.InitSpriteEditorDataProvider();

            List<SpriteRect> rects = new List<SpriteRect>(cols * rows);
            int idx = 0;
            for (int r = rows - 1; r >= 0; r--)
            {
                for (int c = 0; c < cols; c++)
                {
                    rects.Add(new SpriteRect
                    {
                        name = $"{Path.GetFileNameWithoutExtension(assetPath)}_{idx:D2}",
                        rect = new Rect(c * cellW, r * cellH, cellW, cellH),
                        alignment = SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        spriteID = GUID.Generate()
                    });
                    idx++;
                }
            }

            dataProvider.SetSpriteRects(rects.ToArray());
            dataProvider.Apply();
            imp.SaveAndReimport();

            return AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>()
                .OrderBy(s => s.name, StringComparer.Ordinal)
                .ToArray();
        }
    }
}
#endif
