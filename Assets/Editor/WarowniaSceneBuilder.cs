#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WarowniaCechu.Core;
using WarowniaCechu.UI;
using WarowniaCechu.World;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// One-click Unity Editor scene generator: Menu -> Warownia Cechu -> Zbuduj Scenę Gry
    /// Configures art TextureImporters as Sprites, generates Medieval BGM if needed,
    /// and builds the expanded 2x2 (4-region) Assets/Scenes/MainWorld.unity ready to Play.
    /// </summary>
    public static class WarowniaSceneBuilder
    {
        [MenuItem("Warownia Cechu/Zbuduj Scenę Gry (1 Klik)")]
        public static void BuildMainSceneMenu()
        {
            BuildMainScene(true);
        }

        public static void BuildMainScene(bool showDialog = false)
        {
            // Configure 4-quadrant overworld map sprites (each 1344x756 @ 50 PPU = 26.88 x 15.12 world units)
            ConfigureSpriteImporter("Assets/Art/overworld_map.jpg", 50f, true);
            ConfigureSpriteImporter("Assets/Art/overworld_map_ne.jpg", 50f, true);
            ConfigureSpriteImporter("Assets/Art/overworld_map_sw.jpg", 50f, true);
            ConfigureSpriteImporter("Assets/Art/overworld_map_se.jpg", 50f, true);
            ConfigureSpriteImporter("Assets/Art/guild_camp.jpg", 100f, false);
            ConfigureSpriteImporter("Assets/Art/event_scene.jpg", 100f, false);
            AssetDatabase.Refresh();

            Sprite mapNW = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/overworld_map.jpg");
            Sprite mapNE = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/overworld_map_ne.jpg");
            Sprite mapSW = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/overworld_map_sw.jpg");
            Sprite mapSE = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/overworld_map_se.jpg");
            Sprite campSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/guild_camp.jpg");
            Sprite eventSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/event_scene.jpg");

            if (mapNW == null)
            {
                Debug.LogError("[Warownia Cechu] Nie znaleziono Assets/Art/overworld_map.jpg.");
                if (showDialog)
                {
                    EditorUtility.DisplayDialog(
                        "Brak grafik",
                        "Nie znaleziono Assets/Art/overworld_map.jpg. Upewnij się, że plik znajduje się w folderze Assets/Art.",
                        "OK"
                    );
                }
                return;
            }

            // Ensure medieval overworld music WAV exists and is imported
            AudioClip medievalMusic = AssetDatabase.LoadAssetAtPath<AudioClip>(MedievalMusicGenerator.OutputAssetPath);
            if (medievalMusic == null)
            {
                medievalMusic = MedievalMusicGenerator.GenerateAndImport(false);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldDataContainer data = WorldDataLoader.Load();

            // 1. Core Systems (GameManager + ProceduralAudio with Medieval BGM + TrailEncounterManager)
            GameObject systemsGo = new GameObject("GameSystems");
            systemsGo.AddComponent<GameManager>();
            ProceduralAudio audioCtrl = systemsGo.AddComponent<ProceduralAudio>();
            audioCtrl.overworldMusic = medievalMusic;
            audioCtrl.musicVolume = 0.42f;
            systemsGo.AddComponent<TrailEncounterManager>();

            // 2. Expanded 2x2 Painted Thronebreaker Overworld Map (53.76 x 30.24 world units = 4x area)
            GameObject mapRoot = new GameObject("OverworldMap");
            const float tileHalfW = 13.44f; // 26.88 / 2
            const float tileHalfH = 7.56f;  // 15.12 / 2
            CreateMapTile(mapRoot.transform, "Region_NW_Valley", mapNW, new Vector3(-tileHalfW, tileHalfH, 0f));
            CreateMapTile(mapRoot.transform, "Region_NE_Forest", mapNE != null ? mapNE : mapNW, new Vector3(tileHalfW, tileHalfH, 0f));
            CreateMapTile(mapRoot.transform, "Region_SW_Wetlands", mapSW != null ? mapSW : mapNW, new Vector3(-tileHalfW, -tileHalfH, 0f));
            CreateMapTile(mapRoot.transform, "Region_SE_Plains", mapSE != null ? mapSE : mapNW, new Vector3(tileHalfW, -tileHalfH, 0f));

            // Soft painterly seam blend strips along X=0 and Y=0 borders
            CreateSeamMistStrip(mapRoot.transform, "SeamBlend_Vertical", Vector3.zero, new Vector3(1.8f, GameManager.WorldUnitsHeight, 1f), true);
            CreateSeamMistStrip(mapRoot.transform, "SeamBlend_Horizontal", Vector3.zero, new Vector3(GameManager.WorldUnitsWidth, 1.8f, 1f), false);

            // 3. Witcher Hero (starting in NW Dolina Jastrzebiej Woli)
            GameObject heroGo = new GameObject("WitcherHero");
            heroGo.transform.position = GameManager.NormToWorld(0.234f, 0.3075f);
            HeroController heroCtrl = heroGo.AddComponent<HeroController>();

            // 4. Main Camera with CameraFollow2D
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(heroGo.transform.position.x, heroGo.transform.position.y, -10f);
            camGo.AddComponent<AudioListener>();
            CameraFollow2D camFollow = camGo.AddComponent<CameraFollow2D>();
            camFollow.target = heroGo.transform;

            // 5. Landmarks (21 calibrated Thronebreaker locations across 4 regions)
            GameObject landmarksRoot = new GameObject("Landmarks");
            foreach (LandmarkDef lm in data.landmarks)
            {
                GameObject lmGo = new GameObject($"Landmark_{lm.id}");
                lmGo.transform.SetParent(landmarksRoot.transform);
                lmGo.transform.position = GameManager.NormToWorld(lm.x, lm.y);
                LandmarkNode node = lmGo.AddComponent<LandmarkNode>();
                node.landmarkId = lm.id;
            }

            // 6. Pickups (24 world treasures across 4 regions)
            GameObject pickupsRoot = new GameObject("Pickups");
            foreach (WorldPickupDef pk in data.pickups)
            {
                GameObject pkGo = new GameObject($"Pickup_{pk.id}");
                pkGo.transform.SetParent(pickupsRoot.transform);
                pkGo.transform.position = GameManager.NormToWorld(pk.x, pk.y);
                PickupNode node = pkGo.AddComponent<PickupNode>();
                node.pickupId = pk.id;
                node.kind = pk.kind;
            }

            // 7. Ambient Unity Particle Systems across all 4 regions
            GameObject fxRoot = new GameObject("AtmosphereFX");
            // NW Valley
            CreateAmbientParticles(fxRoot.transform, "NW_ForgeChimneySmoke", GameManager.NormToWorld(0.4515f, 0.3775f), new Color(0.86f, 0.83f, 0.77f, 0.35f), 0.35f, 0.8f, 2.2f, 4f);
            CreateAmbientParticles(fxRoot.transform, "NW_VillageChimneySmoke", GameManager.NormToWorld(0.211f, 0.199f), new Color(0.88f, 0.85f, 0.80f, 0.28f), 0.28f, 0.6f, 2.0f, 3f);
            CreateAmbientParticles(fxRoot.transform, "NW_HerbGladeFireflies", GameManager.NormToWorld(0.419f, 0.0875f), new Color(0.65f, 1.0f, 0.62f, 0.85f), 0.12f, 0.3f, 1.8f, 6f, 0.9f);
            // NE Forest & Ravenrock Castle
            CreateAmbientParticles(fxRoot.transform, "NE_LumberCampfire", GameManager.NormToWorld(0.680f, 0.095f), new Color(1.0f, 0.62f, 0.22f, 0.75f), 0.16f, 0.75f, 1.4f, 7f, 0.22f);
            CreateAmbientParticles(fxRoot.transform, "NE_DruidOakFireflies", GameManager.NormToWorld(0.820f, 0.375f), new Color(0.82f, 1.0f, 0.55f, 0.85f), 0.13f, 0.32f, 2.0f, 8f, 1.2f);
            CreateAmbientParticles(fxRoot.transform, "NE_CastleTorches", GameManager.NormToWorld(0.925f, 0.105f), new Color(1.0f, 0.58f, 0.24f, 0.65f), 0.18f, 0.55f, 1.5f, 5f, 0.45f);
            // SW Wetlands & Harbor
            CreateAmbientParticles(fxRoot.transform, "SW_LighthouseBeacon", GameManager.NormToWorld(0.063f, 0.680f), new Color(1.0f, 0.68f, 0.20f, 0.90f), 0.22f, 0.9f, 1.3f, 9f, 0.18f);
            CreateAmbientParticles(fxRoot.transform, "SW_HarborChimney", GameManager.NormToWorld(0.262f, 0.660f), new Color(0.88f, 0.86f, 0.82f, 0.30f), 0.32f, 0.7f, 2.2f, 4f);
            CreateAmbientParticles(fxRoot.transform, "SW_AbbeyMist", GameManager.NormToWorld(0.085f, 0.900f), new Color(0.75f, 0.84f, 0.88f, 0.22f), 0.95f, 0.25f, 3.6f, 3f, 1.6f);
            // SE Golden Plains & Market Town
            CreateAmbientParticles(fxRoot.transform, "SE_BanditCampSmoke", GameManager.NormToWorld(0.910f, 0.595f), new Color(0.85f, 0.78f, 0.70f, 0.36f), 0.36f, 0.85f, 2.2f, 5f);
            CreateAmbientParticles(fxRoot.transform, "SE_BarrowMist", GameManager.NormToWorld(0.670f, 0.895f), new Color(0.68f, 0.86f, 0.82f, 0.28f), 0.85f, 0.28f, 3.2f, 4f, 1.4f);
            CreateAmbientParticles(fxRoot.transform, "SE_TownLanterns", GameManager.NormToWorld(0.850f, 0.820f), new Color(1.0f, 0.82f, 0.42f, 0.60f), 0.14f, 0.35f, 1.8f, 5f, 1.1f);

            // 8. Canvas UI + EventSystem
            GameObject canvasGo = new GameObject("ThronebreakerCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            WarowniaUiController uiCtrl = canvasGo.AddComponent<WarowniaUiController>();
            uiCtrl.guildCampSprite = campSprite;
            uiCtrl.eventSceneSprite = eventSprite;
            uiCtrl.mapTileNW = mapNW;
            uiCtrl.mapTileNE = mapNE != null ? mapNE : mapNW;
            uiCtrl.mapTileSW = mapSW != null ? mapSW : mapNW;
            uiCtrl.mapTileSE = mapSE != null ? mapSE : mapNW;
            uiCtrl.heroController = heroCtrl;

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // 9. Save Scene & Register in Build Settings
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
            const string scenePath = "Assets/Scenes/MainWorld.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            Debug.Log($"[Warownia Cechu] Zbudowano rozszerzoną scenę 2x2 MainWorld.unity ({data.landmarks.Count} lokacji, {data.pickups.Count} skarbów, 4 krainy + muzyka medieval).");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "Warownia Cechu — Rozszerzona Scena Gotowa!",
                    $"Zbudowano rozszerzoną mapę 4 krain (53.76 x 30.24) z muzyką medieval, {data.landmarks.Count} lokacjami, {data.pickups.Count} skarbami, dynamicznymi zdarzeniami i interaktywną minimapą!\n\nNaciśnij PLAY u góry edytora, aby zagrać!",
                    "Super, gramy!"
                );
            }
        }

        private static void CreateMapTile(Transform parent, string name, Sprite sprite, Vector3 pos)
        {
            GameObject tileGo = new GameObject(name);
            tileGo.transform.SetParent(parent, false);
            tileGo.transform.position = pos;
            SpriteRenderer sr = tileGo.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 0;
        }

        private static void CreateSeamMistStrip(Transform parent, string name, Vector3 pos, Vector3 scale, bool vertical)
        {
            string texPath = vertical ? "Assets/Art/SeamBlendV.png" : "Assets/Art/SeamBlendH.png";
            if (!File.Exists(texPath))
            {
                int w = vertical ? 64 : 4;
                int h = vertical ? 4 : 64;
                Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        float u = vertical ? (x / (float)(w - 1)) : (y / (float)(h - 1));
                        float bell = Mathf.Sin(u * Mathf.PI); // 0 at edges, 1 at center seam
                        float alpha = bell * bell * 0.24f;
                        tex.SetPixel(x, y, new Color(0.14f, 0.13f, 0.10f, alpha));
                    }
                }
                tex.Apply();
                File.WriteAllBytes(texPath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceUpdate);
                TextureImporter imp = AssetImporter.GetAtPath(texPath) as TextureImporter;
                if (imp != null)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.spritePixelsPerUnit = vertical ? 64f : 4f;
                    imp.wrapMode = TextureWrapMode.Clamp;
                    imp.SaveAndReimport();
                }
            }

            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
            if (sp == null) return;
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.drawMode = SpriteDrawMode.Simple;
            sr.sortingOrder = 1;
            Vector2 sz = sp.bounds.size;
            go.transform.localScale = new Vector3(scale.x / Mathf.Max(0.001f, sz.x), scale.y / Mathf.Max(0.001f, sz.y), 1f);
        }

        private static void ConfigureSpriteImporter(string assetPath, float pixelsPerUnit, bool clampEdges)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.maxTextureSize = 2048;
            importer.mipmapEnabled = false;
            if (clampEdges) importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        private static void CreateAmbientParticles(
            Transform parent,
            string name,
            Vector3 pos,
            Color color,
            float size,
            float speed,
            float lifetime,
            float rate,
            float radius = 0.15f)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = color;
            main.startSize = size;
            main.startSpeed = speed;
            main.startLifetime = lifetime;
            main.gravityModifier = -0.05f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = rate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.sortingOrder = 25;
            const string matPath = "Assets/Art/ParticleMat.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                Shader sh = Shader.Find("Sprites/Default") ?? Shader.Find("Particles/Standard Unlit");
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            renderer.sharedMaterial = mat;
        }
    }
}
#endif
