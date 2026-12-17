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
    /// Point 5 (Realistyczne proporcje postaci) & Point 6 (Wiedzminski bohater + Klasy Cechu + Domki klasowe):
    /// - Slices realistic-proportion 192x192 pixel-art character sprite sheets (Point, Uncompressed, 64 PPU)
    /// - Updates WorkerPawn.prefab & HeroPawn (keeping 100% of animation frame counts, colliders & gameplay mechanics intact)
    /// - Wires 3 Guild Classes (Alchemia / Kuznia / Wiara & Runy) with class-specific Witcher Hero sheets,
    ///   class-specific rebuilt houses (Chata Alchemika, Kuznia, Kaplica Run) & subtle Polish HUD selector [1/2/3]
    /// </summary>
    public static class TestWioskaCharactersAndClassesBuilder
    {
        private const string CharRoot = "Assets/ArtWarownia/Characters";
        private const string ClassHouseDir = "Assets/ArtWarownia/Buildings/Classes";
        private const string MatDir = "Assets/ArtWarownia/Materials";
        private const string WorkerPrefabPath = "Assets/Prefabs/TestWioska/WorkerPawn.prefab";
        private const string HeroPrefabPath = "Assets/Prefabs/TestWioska/HeroPawn.prefab";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";
        private const float PPU = 64f;

        [MenuItem("Warownia Cechu/TestWioska — Punkt 5: Realistyczne Proporcje Postaci")]
        public static void ApplyPoint5Menu()
        {
            ApplyPoint5Proportions(true);
        }

        [MenuItem("Warownia Cechu/TestWioska — Punkt 6: Wiedzmin i Domki Klas Cechu")]
        public static void ApplyPoint6Menu()
        {
            ApplyPoint6WitcherAndClasses(true);
        }

        public static void ApplyPoint5Proportions(bool showDialog = false)
        {
            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_Warownia_SpriteLit.mat");

            // 1. Slice realistic Slavic Woodsman (Worker) sheets
            Sprite[] wIdleAxe  = SliceGrid($"{CharRoot}/Worker/worker_idle_axe.png", 192, 192);
            Sprite[] wRunAxe   = SliceGrid($"{CharRoot}/Worker/worker_run_axe.png", 192, 192);
            Sprite[] wChopAxe  = SliceGrid($"{CharRoot}/Worker/worker_chop_axe.png", 192, 192);
            Sprite[] wIdleWood = SliceGrid($"{CharRoot}/Worker/worker_idle_wood.png", 192, 192);
            Sprite[] wRunWood  = SliceGrid($"{CharRoot}/Worker/worker_run_wood.png", 192, 192);
            Sprite[] wHammer   = SliceGrid($"{CharRoot}/Worker/worker_hammer.png", 192, 192);

            // 2. Update WorkerPawn.prefab cleanly with realistic proportions + contact/campfire shadow
            GameObject workerPrefab = PrefabUtility.LoadPrefabContents(WorkerPrefabPath);
            if (workerPrefab != null)
            {
                VillageWorkerAI wai = workerPrefab.GetComponent<VillageWorkerAI>();
                if (wai != null)
                {
                    wai.idleAxeFrames  = wIdleAxe;
                    wai.runAxeFrames   = wRunAxe;
                    wai.chopAxeFrames  = wChopAxe;
                    wai.idleWoodFrames = wIdleWood;
                    wai.runWoodFrames  = wRunWood;
                }
                SpriteRenderer wsr = workerPrefab.GetComponent<SpriteRenderer>();
                if (wsr != null)
                {
                    if (wIdleAxe.Length > 0) wsr.sprite = wIdleAxe[0];
                    if (spriteLitMat != null) wsr.sharedMaterial = spriteLitMat;
                    wsr.color = new Color(0.95f, 0.93f, 0.88f, 1f);
                }
                workerPrefab.transform.localScale = Vector3.one;
                PrefabUtility.SaveAsPrefabAsset(workerPrefab, WorkerPrefabPath);
                PrefabUtility.UnloadPrefabContents(workerPrefab);
            }

            // 2b. Also update HeroPawn.prefab cleanly so Prefab Asset & Scene Instance stay 100% in sync!
            GameObject heroPrefab = PrefabUtility.LoadPrefabContents(HeroPrefabPath);
            if (heroPrefab != null)
            {
                ApplyHeroVisuals(heroPrefab, wIdleAxe, wRunAxe, wChopAxe, wHammer, wIdleWood, wRunWood, spriteLitMat);
                PrefabUtility.SaveAsPrefabAsset(heroPrefab, HeroPrefabPath);
                PrefabUtility.UnloadPrefabContents(heroPrefab);
            }

            // 3. Apply realistic human proportions to HeroPawn in scene (Point 5 realistic woodsman/ranger before Point 6 Witcher upgrade!)
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject heroGo = GameObject.Find("HeroPawn");
            if (heroGo != null)
            {
                ApplyHeroVisuals(heroGo, wIdleAxe, wRunAxe, wChopAxe, wHammer, wIdleWood, wRunWood, spriteLitMat);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Punkt 5 (realistyczne proporcje postaci dla bohatera i pracownika, wszystkie 6 animacji zachowane)!");
            if (showDialog)
            {
                EditorUtility.DisplayDialog("TestWioska — Punkt 5 Gotowy!", "Zaktualizowano proporcje postaci (HeroPawn i WorkerPawn) przy zachowaniu wszystkich animacji.", "OK");
            }
        }

        public static void ApplyPoint6WitcherAndClasses(bool showDialog = false)
        {
            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_Warownia_SpriteLit.mat");

            // 1. Slice all 3 Witcher Guild Class sprite sheet sets
            GuildClassVisualPack alchemyPack = LoadWitcherPack(
                GuildClassType.Alchemy, "Alchemia", "Chata Alchemika",
                new Color(0.60f, 0.92f, 0.64f, 1f), new Color(0.68f, 1.0f, 0.56f, 1f),
                $"{CharRoot}/Witcher_Alchemy", "witcher_alchemy",
                $"{ClassHouseDir}/house_class_alchemy.png");

            GuildClassVisualPack smithyPack = LoadWitcherPack(
                GuildClassType.Smithy, "Kuźnia", "Kuźnia Cechu",
                new Color(1.0f, 0.72f, 0.44f, 1f), new Color(1.0f, 0.54f, 0.20f, 1f),
                $"{CharRoot}/Witcher_Smithy", "witcher_smithy",
                $"{ClassHouseDir}/house_class_smithy.png");

            GuildClassVisualPack faithPack = LoadWitcherPack(
                GuildClassType.Faith, "Wiara i Runy", "Kaplica Run",
                new Color(0.64f, 0.86f, 1.0f, 1f), new Color(0.46f, 0.78f, 1.0f, 1f),
                $"{CharRoot}/Witcher_Faith", "witcher_faith",
                $"{ClassHouseDir}/house_class_faith.png");

            // 2. Also update HeroPawn.prefab with default Witcher (Alchemy) visuals
            GameObject heroPrefab = PrefabUtility.LoadPrefabContents(HeroPrefabPath);
            if (heroPrefab != null)
            {
                ApplyHeroVisuals(heroPrefab, alchemyPack.idleAxeFrames, alchemyPack.runAxeFrames, alchemyPack.chopAxeFrames,
                    alchemyPack.hammerFrames, alchemyPack.idleWoodFrames, alchemyPack.runWoodFrames, spriteLitMat);
                PrefabUtility.SaveAsPrefabAsset(heroPrefab, HeroPrefabPath);
                PrefabUtility.UnloadPrefabContents(heroPrefab);
            }

            // 3. Open TestWioska.unity & wire Witcher Hero + Class Houses + compact Polish Class Switcher
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject heroGo = GameObject.Find("HeroPawn");
            VillageHeroController heroCtrl = heroGo != null ? heroGo.GetComponent<VillageHeroController>() : null;
            if (heroGo != null)
            {
                ApplyHeroVisuals(heroGo, alchemyPack.idleAxeFrames, alchemyPack.runAxeFrames, alchemyPack.chopAxeFrames,
                    alchemyPack.hammerFrames, alchemyPack.idleWoodFrames, alchemyPack.runWoodFrames, spriteLitMat);
            }

            GameObject siteGo = GameObject.Find("ConstructionSite");
            ConstructionSite siteCtrl = siteGo != null ? siteGo.GetComponent<ConstructionSite>() : null;
            SpriteRenderer hutCompleteSr = null;
            Light2D siteLight = null;
            if (siteGo != null)
            {
                Transform hut = siteGo.transform.Find("Stage3_Complete/HutComplete");
                if (hut != null) hutCompleteSr = hut.GetComponent<SpriteRenderer>();
                Transform lightT = siteGo.transform.Find("SiteLight_Warm");
                if (lightT != null) siteLight = lightT.GetComponent<Light2D>();
            }

            // 4. Add compact Polish Guild Class badge/button in top-right corner of VillageCanvas (non-intrusive!)
            Text classLabel = EnsureClassHudBadge(out Button classButton);

            // 5. Configure VillageGuildClassController on VillageGameManager
            GameObject gmGo = GameObject.Find("VillageGameManager");
            if (gmGo == null) gmGo = new GameObject("VillageGameManager");
            VillageGuildClassController guildCtrl = gmGo.GetComponent<VillageGuildClassController>();
            if (guildCtrl == null) guildCtrl = gmGo.AddComponent<VillageGuildClassController>();

            guildCtrl.activeClass = GuildClassType.Alchemy;
            guildCtrl.classPacks = new[] { alchemyPack, smithyPack, faithPack };
            guildCtrl.hero = heroCtrl;
            guildCtrl.constructionSite = siteCtrl;
            guildCtrl.completedHouseRenderer = hutCompleteSr;
            guildCtrl.siteWarmLight = siteLight;
            guildCtrl.hudClassLabel = classLabel;

            if (classButton != null)
            {
                // Clean persistent onClick binding via UnityEventTools
                int existing = classButton.onClick.GetPersistentEventCount();
                for (int i = existing - 1; i >= 0; i--)
                {
                    UnityEditor.Events.UnityEventTools.RemovePersistentListener(classButton.onClick, i);
                }
                UnityEditor.Events.UnityEventTools.AddPersistentListener(classButton.onClick, guildCtrl.CycleGuildClass);
            }

            // Apply default Alchemy visuals immediately in scene
            guildCtrl.ApplyGuildClass(GuildClassType.Alchemy);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Punkt 6 (Wiedzminski bohater w 3 klasach Cechu + 3 warianty domkow klasowych)!");
            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska — Punkt 6 Gotowy!",
                    "Wiedźmiński bohater oraz 3 warianty domków klasowych (Alchemia, Kuźnia, Wiara i Runy) gotowe! Przełączaj klawiszami 1/2/3 lub przyciskiem w rogu.",
                    "OK"
                );
            }
        }

        private static Text EnsureClassHudBadge(out Button btn)
        {
            btn = null;
            Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
            if (canvas == null) return null;

            Transform old = canvas.transform.Find("GuildClassBadge");
            if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);

            GameObject badge = new GameObject("GuildClassBadge");
            badge.transform.SetParent(canvas.transform, false);
            RectTransform rt = badge.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-22f, -18f);
            rt.sizeDelta = new Vector2(290f, 44f);

            Image bg = badge.AddComponent<Image>();
            bg.color = new Color(0.11f, 0.10f, 0.09f, 0.82f);

            Outline border = badge.AddComponent<Outline>();
            border.effectColor = new Color(0.38f, 0.31f, 0.22f, 0.92f);
            border.effectDistance = new Vector2(2f, -2f);

            btn = badge.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.15f, 1.12f, 1.05f, 1f);
            cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            btn.colors = cb;

            GameObject txtGo = new GameObject("Label");
            txtGo.transform.SetParent(badge.transform, false);
            RectTransform trt = txtGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(10f, 4f);
            trt.offsetMax = new Vector2(-10f, -4f);

            Text txt = txtGo.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 18;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = "Cech: Alchemia  [1/2/3]";
            txt.color = new Color(0.60f, 0.92f, 0.64f, 1f);

            Shadow sh = txtGo.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.9f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);

            return txt;
        }

        private static GuildClassVisualPack LoadWitcherPack(
            GuildClassType type, string displayName, string houseTitle, Color accent, Color lightCol,
            string dir, string prefix, string houseSpritePath)
        {
            return new GuildClassVisualPack
            {
                classType = type,
                displayName = displayName,
                houseTitle = houseTitle,
                accentColor = accent,
                siteLightColor = lightCol,
                idleAxeFrames  = SliceGrid($"{dir}/{prefix}_idle_axe.png", 192, 192),
                runAxeFrames   = SliceGrid($"{dir}/{prefix}_run_axe.png", 192, 192),
                chopAxeFrames  = SliceGrid($"{dir}/{prefix}_chop_axe.png", 192, 192),
                hammerFrames   = SliceGrid($"{dir}/{prefix}_hammer.png", 192, 192),
                idleWoodFrames = SliceGrid($"{dir}/{prefix}_idle_wood.png", 192, 192),
                runWoodFrames  = SliceGrid($"{dir}/{prefix}_run_wood.png", 192, 192),
                completedHouseSprite = ConfigureSingleSprite(houseSpritePath)
            };
        }

        private static void ApplyHeroVisuals(
            GameObject heroGo, Sprite[] idleAxe, Sprite[] runAxe, Sprite[] chopAxe,
            Sprite[] hammer, Sprite[] idleWood, Sprite[] runWood, Material mat)
        {
            VillageHeroController ctrl = heroGo.GetComponent<VillageHeroController>();
            if (ctrl != null)
            {
                ctrl.idleAxeFrames  = idleAxe;
                ctrl.runAxeFrames   = runAxe;
                ctrl.chopAxeFrames  = chopAxe;
                ctrl.hammerFrames   = hammer;
                ctrl.idleWoodFrames = idleWood;
                ctrl.runWoodFrames  = runWood;
                EditorUtility.SetDirty(ctrl);
                if (PrefabUtility.IsPartOfPrefabInstance(ctrl))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(ctrl);
            }
            SpriteRenderer sr = heroGo.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (idleAxe != null && idleAxe.Length > 0) sr.sprite = idleAxe[0];
                if (mat != null) sr.sharedMaterial = mat;
                sr.color = new Color(0.96f, 0.94f, 0.90f, 1f);
                EditorUtility.SetDirty(sr);
                if (PrefabUtility.IsPartOfPrefabInstance(sr))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
            }
            heroGo.transform.localScale = Vector3.one;
        }

        private static Sprite ConfigureSingleSprite(string assetPath)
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
            if (imp == null)
            {
                Debug.LogWarning($"[Warownia Cechu] Brak arkusza postaci: {assetPath}");
                return Array.Empty<Sprite>();
            }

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
