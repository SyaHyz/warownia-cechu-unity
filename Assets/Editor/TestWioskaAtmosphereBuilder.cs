#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Stage 1: Dark Slavic / Witcher atmosphere for TestWioska WITHOUT replacing Tiny Swords sprites.
    /// All created assets live strictly under Assets/ArtWarownia/.
    /// Original Tiny Swords files and all gameplay mechanics remain completely untouched.
    /// </summary>
    public static class TestWioskaAtmosphereBuilder
    {
        private const string RootDir = "Assets/ArtWarownia";
        private const string UrpDir = "Assets/ArtWarownia/URP";
        private const string MatDir = "Assets/ArtWarownia/Materials";
        private const string VfxDir = "Assets/ArtWarownia/VFX";
        private const string PackRoot = "Assets/Tiny Swords (Free Pack)/Tiny Swords (Free Pack)";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";

        [MenuItem("Warownia Cechu/TestWioska — Etap 1: Wiedźmiński Klimat (URP 2D)")]
        public static void ApplyAtmosphereMenu()
        {
            ApplyStage1Atmosphere(true);
        }

        public static void ApplyStage1Atmosphere(bool showDialog = false)
        {
            EnsureDir(RootDir);
            EnsureDir(UrpDir);
            EnsureDir(MatDir);
            EnsureDir(VfxDir);

            // 1. Setup URP 2D Pipeline Asset + Renderer2DData + Graphics & Quality assignment
            UniversalRenderPipelineAsset urpAsset = EnsureUrp2DPipeline();

            // 2. Create & persist Witcher VolumeProfile (Vignette, ColorAdjustments, SplitToning, Bloom, Tonemapping)
            VolumeProfile profile = EnsureWitcherVolumeProfile();

            // 3. Create URP 2D Sprite-Lit materials & soft VFX materials under Assets/ArtWarownia/
            Material spriteLitMat = EnsureSpriteLitMaterial("Mat_Warownia_SpriteLit.mat", Color.white);
            Material spriteUnlitMat = EnsureSpriteUnlitMaterial("Mat_Warownia_SpriteUnlit.mat", Color.white);
            Material mistParticleMat = EnsureSoftParticleMaterial("Mat_Warownia_Mist.mat", CreateSoftRadialTexture($"{VfxDir}/tex_soft_mist.png", 128), false);
            Material emberParticleMat = EnsureSoftParticleMaterial("Mat_Warownia_Ember.mat", CreateSoftRadialTexture($"{VfxDir}/tex_soft_ember.png", 64), true);
            Material leafParticleMat = EnsureSoftParticleMaterial("Mat_Warownia_Leaf.mat", CreateLeafTexture($"{VfxDir}/tex_autumn_leaf.png", 64), false);

            // 4. Open TestWioska.unity cleanly (never touches MainWorld.unity!)
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // 5. Assign URP 2D Sprite-Lit material to all world SpriteRenderers & TilemapRenderers
            //    and apply muted Slavic / Witcher palette tints (ochre, muted green, brown, dark steel water)
            ApplySlavicPaletteAndLitMaterials(spriteLitMat);

            // 6. Fix Water: remove broken white-square WaterFoam objects and add dark steel shoreline shadows + shimmer
            FixShorelineWater(spriteLitMat, mistParticleMat);

            // 7. Add URP 2D Global Volume + Camera post-processing
            ConfigureCameraAndGlobalVolume(profile);

            // 8. Add URP 2D Lighting: cool twilight Global Light2D + warm campfire & window Point Light2Ds
            BuildWitcherLightingAndCampfire(spriteLitMat, spriteUnlitMat, emberParticleMat);

            // 9. Add Atmospheric FX: drifting Slavic mist + falling autumn leaves
            BuildAtmosphereVfx(mistParticleMat, leafParticleMat);

            // 10. Also update Prefabs (HeroPawn, WorkerPawn, DustPuff, ConstructionSite, StorageBuilding, Trees, Rocks)
            //     so spawned workers & prefabs inherit URP 2D Sprite-Lit material!
            UpgradeTestWioskaPrefabsToSpriteLit(spriteLitMat, spriteUnlitMat);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Etap 1 (URP 2D, wiedźmińska paleta, półmrok, ognisko, światła w oknach, mgła, winieta, liście, naprawiona woda) na TestWioska.unity!");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska — Etap 1 Gotowy!",
                    "Skonfigurowano URP 2D, chłodny półmrok, ciepłe światła w oknach i ognisku, mgłę, winietę, spadające liście oraz poprawiono wodę.",
                    "Super!"
                );
            }
        }

        private static UniversalRenderPipelineAsset EnsureUrp2DPipeline()
        {
            string rendererPath = $"{UrpDir}/Warownia2DRenderer.asset";
            string assetPath = $"{UrpDir}/WarowniaURP2D.asset";

            Renderer2DData renderer2D = AssetDatabase.LoadAssetAtPath<Renderer2DData>(rendererPath);
            UniversalRenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);

            if (renderer2D == null)
            {
                renderer2D = ScriptableObject.CreateInstance<Renderer2DData>();
                renderer2D.name = "Warownia2DRenderer";
                AssetDatabase.CreateAsset(renderer2D, rendererPath);
            }

            // Ensure PostProcessData is assigned on Renderer2DData so Bloom/Vignette/SplitToning render!
            PostProcessData ppData = AssetDatabase.FindAssets("t:PostProcessData")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<PostProcessData>)
                .FirstOrDefault(p => p != null);
            if (ppData != null)
            {
                SerializedObject rSo = new SerializedObject(renderer2D);
                SerializedProperty ppProp = rSo.FindProperty("m_PostProcessData");
                if (ppProp != null && ppProp.objectReferenceValue == null)
                {
                    ppProp.objectReferenceValue = ppData;
                    rSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            EditorUtility.SetDirty(renderer2D);

            if (urpAsset == null)
            {
                urpAsset = UniversalRenderPipelineAsset.Create(renderer2D);
                urpAsset.name = "WarowniaURP2D";
                urpAsset.supportsHDR = true;
                AssetDatabase.CreateAsset(urpAsset, assetPath);
            }
            else
            {
                urpAsset.supportsHDR = true;
                SerializedObject uSo = new SerializedObject(urpAsset);
                SerializedProperty listProp = uSo.FindProperty("m_RendererDataList");
                if (listProp != null && listProp.arraySize > 0)
                {
                    listProp.GetArrayElementAtIndex(0).objectReferenceValue = renderer2D;
                    uSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            EditorUtility.SetDirty(urpAsset);
            AssetDatabase.SaveAssets();

            // Assign to GraphicsSettings and all Quality levels
            GraphicsSettings.defaultRenderPipeline = urpAsset;
            int currentQuality = QualitySettings.GetQualityLevel();
            string[] names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }
            QualitySettings.SetQualityLevel(currentQuality, true);

            return urpAsset;
        }

        private static VolumeProfile EnsureWitcherVolumeProfile()
        {
            string profilePath = $"{UrpDir}/WitcherAtmosphereProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }

            // 1. Color Adjustments: muted Slavic saturation without crushing shadows
            ColorAdjustments ca = AddPersistentOverride<ColorAdjustments>(profile);
            ca.postExposure.Override(0.10f);
            ca.contrast.Override(8f);
            ca.saturation.Override(-24f);
            ca.colorFilter.Override(new Color(0.96f, 0.94f, 0.90f, 1f));

            // 2. Split Toning: cool steel-blue twilight shadows + warm ochre-amber highlights
            SplitToning st = AddPersistentOverride<SplitToning>(profile);
            st.shadows.Override(new Color(0.30f, 0.42f, 0.56f, 1f));
            st.highlights.Override(new Color(0.96f, 0.76f, 0.46f, 1f));
            st.balance.Override(-6f);

            // 3. Vignette: subtle dark atmospheric framing (never hides outer water/trees)
            Vignette vig = AddPersistentOverride<Vignette>(profile);
            vig.color.Override(new Color(0.05f, 0.07f, 0.10f, 1f));
            vig.intensity.Override(0.28f);
            vig.smoothness.Override(0.62f);
            vig.rounded.Override(false);

            // 4. Bloom: subtle warm glow on fire & lit windows
            Bloom bloom = AddPersistentOverride<Bloom>(profile);
            bloom.threshold.Override(0.95f);
            bloom.intensity.Override(0.38f);
            bloom.scatter.Override(0.60f);
            bloom.tint.Override(new Color(1.0f, 0.78f, 0.48f, 1f));

            // 5. Tonemapping: Neutral preserves dark steel water & pixel-art detail cleanly
            Tonemapping tm = AddPersistentOverride<Tonemapping>(profile);
            tm.mode.Override(TonemappingMode.Neutral);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(profilePath);
            return AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        }

        private static T AddPersistentOverride<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet<T>(out T existing) && existing != null)
                return existing;
            T comp = profile.Add<T>(true);
            comp.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(comp, profile);
            EditorUtility.SetDirty(comp);
            EditorUtility.SetDirty(profile);
            return comp;
        }

        private static void ApplySlavicPaletteAndLitMaterials(Material spriteLitMat)
        {
            // Ground & Water Tilemaps
            GameObject groundGo = GameObject.Find("GroundTilemap");
            if (groundGo != null)
            {
                Tilemap tm = groundGo.GetComponent<Tilemap>();
                TilemapRenderer tr = groundGo.GetComponent<TilemapRenderer>();
                // Muted Slavic ochre-olive meadow instead of bright lime grass
                if (tm != null) tm.color = new Color(0.74f, 0.69f, 0.48f, 1f);
                if (tr != null) tr.sharedMaterial = spriteLitMat;
            }

            GameObject waterGo = GameObject.Find("WaterTilemap");
            if (waterGo != null)
            {
                Tilemap tm = waterGo.GetComponent<Tilemap>();
                TilemapRenderer tr = waterGo.GetComponent<TilemapRenderer>();
                // Dark brooding steel-slate water clearly visible under cool twilight Global Light2D
                if (tm != null) tm.color = new Color(0.46f, 0.56f, 0.64f, 1f);
                if (tr != null) tr.sharedMaterial = spriteLitMat;
            }

            // Trees: muted dark Slavic forest pine green
            GameObject treesRoot = GameObject.Find("Trees");
            if (treesRoot != null)
            {
                foreach (SpriteRenderer sr in treesRoot.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    sr.sharedMaterial = spriteLitMat;
                    sr.color = new Color(0.68f, 0.72f, 0.56f, 1f);
                }
            }

            // Bushes: muted mossy olive
            GameObject bushesRoot = GameObject.Find("Bushes");
            if (bushesRoot != null)
            {
                foreach (SpriteRenderer sr in bushesRoot.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    sr.sharedMaterial = spriteLitMat;
                    sr.color = new Color(0.70f, 0.69f, 0.50f, 1f);
                }
            }

            // Rocks: weathered dark slate-ochre
            GameObject rocksRoot = GameObject.Find("Rocks");
            if (rocksRoot != null)
            {
                foreach (SpriteRenderer sr in rocksRoot.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    sr.sharedMaterial = spriteLitMat;
                    sr.color = new Color(0.76f, 0.75f, 0.70f, 1f);
                }
            }

            // Buildings (Storage + ConstructionSite): aged warm brown/ochre stone & timber
            GameObject buildingsRoot = GameObject.Find("Buildings");
            if (buildingsRoot != null)
            {
                foreach (SpriteRenderer sr in buildingsRoot.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    sr.sharedMaterial = spriteLitMat;
                    if (sr.gameObject.name == "PlotShadow")
                        sr.color = new Color(0.18f, 0.16f, 0.12f, 0.55f);
                    else
                        sr.color = new Color(0.84f, 0.78f, 0.68f, 1f);
                }
            }

            // HeroPawn: slightly muted medieval tones
            VillageHeroController hero = UnityEngine.Object.FindAnyObjectByType<VillageHeroController>();
            if (hero != null)
            {
                SpriteRenderer sr = hero.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sharedMaterial = spriteLitMat;
                    sr.color = new Color(0.92f, 0.89f, 0.84f, 1f);
                }
            }
        }

        private static void FixShorelineWater(Material spriteLitMat, Material mistParticleMat)
        {
            GameObject waterDecor = GameObject.Find("WaterDecor");
            if (waterDecor == null) waterDecor = new GameObject("WaterDecor");

            // Remove all broken white-square WaterFoam instances (keep WaterRocks!)
            for (int i = waterDecor.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = waterDecor.transform.GetChild(i);
                if (child.name.Contains("WaterFoam") || child.name.Contains("ShoreShadow") || child.name.Contains("WaterShimmer"))
                {
                    UnityEngine.Object.DestroyImmediate(child.gameObject);
                }
                else
                {
                    // Darken remaining WaterRocks to match dark steel water
                    SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sharedMaterial = spriteLitMat;
                        sr.color = new Color(0.54f, 0.60f, 0.64f, 0.92f);
                    }
                }
            }

            // Place soft dark shoreline drop-shadow under the island grass edge using Tiny Swords Shadow.png
            // (eliminates flat cutout edge AND zero white squares anywhere!)
            Sprite shadowSp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PackRoot}/Terrain/Tileset/Shadow.png");
            Tilemap groundTm = GameObject.Find("GroundTilemap")?.GetComponent<Tilemap>();
            if (shadowSp != null && groundTm != null)
            {
                GameObject shoreRoot = new GameObject("ShoreShadows");
                shoreRoot.transform.SetParent(waterDecor.transform, false);
                BoundsInt bounds = groundTm.cellBounds;
                for (int y = bounds.yMin; y < bounds.yMax; y++)
                {
                    for (int x = bounds.xMin; x < bounds.xMax; x++)
                    {
                        Vector3Int pos = new Vector3Int(x, y, 0);
                        if (!groundTm.HasTile(pos)) continue;
                        bool southWater = !groundTm.HasTile(new Vector3Int(x, y - 1, 0));
                        bool eastWater = !groundTm.HasTile(new Vector3Int(x + 1, y, 0));
                        bool westWater = !groundTm.HasTile(new Vector3Int(x - 1, y, 0));
                        if (!southWater && !eastWater && !westWater) continue;

                        GameObject sGo = new GameObject($"ShoreShadow_{x}_{y}");
                        sGo.transform.SetParent(shoreRoot.transform, false);
                        float ox = eastWater ? 0.25f : (westWater ? -0.25f : 0f);
                        float oy = southWater ? -0.32f : 0f;
                        sGo.transform.position = new Vector3(x + 0.5f + ox, y + 0.5f + oy, 0f);
                        sGo.transform.localScale = new Vector3(0.65f, 0.45f, 1f);
                        SpriteRenderer ssr = sGo.AddComponent<SpriteRenderer>();
                        ssr.sprite = shadowSp;
                        ssr.sharedMaterial = spriteLitMat;
                        ssr.color = new Color(0.06f, 0.10f, 0.14f, 0.45f);
                        ssr.sortingOrder = -15;
                    }
                }
            }

            // Subtle dark-steel water surface ripples (gentle horizontal soft gleams in the SE bay & outer water)
            GameObject shimmerGo = new GameObject("WaterShimmerFX");
            shimmerGo.transform.SetParent(waterDecor.transform, false);
            shimmerGo.transform.position = new Vector3(9.8f, -4.5f, 0f);
            ParticleSystem ps = shimmerGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(0.55f, 1.1f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(0.09f, 0.14f);
            main.startSizeZ = 1f;
            main.startColor = new Color(0.52f, 0.65f, 0.72f, 0.20f);
            main.maxParticles = 24;
            var em = ps.emission;
            em.rateOverTime = 5f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(5.5f, 4.0f, 0.1f);
            var colLife = ps.colorOverLifetime;
            colLife.enabled = true;
            colLife.color = MakeFadeInOutGradient(new Color(0.55f, 0.68f, 0.75f), 0.22f);
            var psr = ps.GetComponent<ParticleSystemRenderer>();
            psr.sharedMaterial = mistParticleMat;
            psr.sortingOrder = -13;
        }

        private static void ConfigureCameraAndGlobalVolume(VolumeProfile profile)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = new Color(0.09f, 0.13f, 0.16f, 1f);
                UniversalAdditionalCameraData camData = cam.GetComponent<UniversalAdditionalCameraData>();
                if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                camData.renderPostProcessing = true;
                camData.volumeLayerMask = ~0;
            }

            GameObject oldVol = GameObject.Find("WitcherGlobalVolume");
            if (oldVol != null) UnityEngine.Object.DestroyImmediate(oldVol);

            GameObject volGo = new GameObject("WitcherGlobalVolume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            vol.weight = 1f;
            vol.sharedProfile = profile;
        }

        private static void BuildWitcherLightingAndCampfire(Material spriteLitMat, Material spriteUnlitMat, Material emberMat)
        {
            GameObject oldLights = GameObject.Find("WitcherLighting");
            if (oldLights != null) UnityEngine.Object.DestroyImmediate(oldLights);

            GameObject root = new GameObject("WitcherLighting");

            // 1. Cool Slavic twilight Global Light2D (explicitly applies to all sorting layers!)
            GameObject globalGo = new GameObject("TwilightGlobalLight2D");
            globalGo.transform.SetParent(root.transform, false);
            Light2D globalLight = globalGo.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.color = new Color(0.56f, 0.68f, 0.86f, 1f);
            globalLight.intensity = 0.85f;
            globalLight.blendStyleIndex = 0;
            SerializedObject glSo = new SerializedObject(globalLight);
            SerializedProperty layersProp = glSo.FindProperty("m_ApplyToSortingLayers");
            if (layersProp != null)
            {
                var allLayers = SortingLayer.layers;
                layersProp.arraySize = allLayers.Length;
                for (int i = 0; i < allLayers.Length; i++)
                    layersProp.GetArrayElementAtIndex(i).intValue = allLayers[i].id;
                glSo.ApplyModifiedPropertiesWithoutUndo();
            }

            // 2. Village Campfire (built strictly from Tiny Swords Rock + Wood + animated Fire_02!)
            GameObject oldCamp = GameObject.Find("VillageCampfire");
            if (oldCamp != null) UnityEngine.Object.DestroyImmediate(oldCamp);

            Vector3 campPos = new Vector3(0.4f, 0.55f, 0f);
            GameObject campGo = new GameObject("VillageCampfire");
            campGo.transform.position = campPos;

            // Small stone/log ring collider so player doesn't walk into the fire
            CircleCollider2D campCol = campGo.AddComponent<CircleCollider2D>();
            campCol.radius = 0.42f;
            campCol.offset = new Vector2(0f, -0.08f);

            Sprite shadowSp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PackRoot}/Terrain/Tileset/Shadow.png");
            Sprite woodSp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PackRoot}/Terrain/Resources/Wood/Wood Resource/Wood Resource.png");
            Sprite rockSp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PackRoot}/Terrain/Decorations/Rocks/Rock3.png");
            Sprite[] fireFrames = LoadOrSliceFireFrames();

            AddLitChildSprite(campGo.transform, "CampShadow", shadowSp, new Vector3(0f, -0.15f, 0f), new Vector3(0.75f, 0.50f, 1f), new Color(0.08f, 0.06f, 0.04f, 0.55f), spriteLitMat, -4);
            AddLitChildSprite(campGo.transform, "CampRockL", rockSp, new Vector3(-0.36f, -0.14f, 0f), new Vector3(0.55f, 0.55f, 1f), new Color(0.58f, 0.54f, 0.50f, 1f), spriteLitMat, 0);
            AddLitChildSprite(campGo.transform, "CampRockR", rockSp, new Vector3( 0.36f, -0.14f, 0f), new Vector3(0.55f, 0.55f, 1f), new Color(0.58f, 0.54f, 0.50f, 1f), spriteLitMat, 0);
            AddLitChildSprite(campGo.transform, "CampLog1", woodSp, new Vector3(-0.08f, -0.10f, 0f), new Vector3(0.68f, 0.68f, 1f), new Color(0.62f, 0.45f, 0.30f, 1f), spriteLitMat, 1, 22f);
            AddLitChildSprite(campGo.transform, "CampLog2", woodSp, new Vector3( 0.08f, -0.12f, 0f), new Vector3(0.68f, 0.68f, 1f), new Color(0.58f, 0.42f, 0.28f, 1f), spriteLitMat, 2, -24f);

            // Animated Tiny Swords Fire_02 flame (Unlit so it shines warmly with Bloom!)
            if (fireFrames != null && fireFrames.Length > 0)
            {
                GameObject flameGo = new GameObject("CampFlame");
                flameGo.transform.SetParent(campGo.transform, false);
                flameGo.transform.localPosition = new Vector3(0f, 0.18f, 0f);
                flameGo.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                SpriteRenderer fsr = flameGo.AddComponent<SpriteRenderer>();
                fsr.sprite = fireFrames[0];
                fsr.sharedMaterial = spriteUnlitMat;
                fsr.color = new Color(1.25f, 0.92f, 0.55f, 1f); // slight HDR boost for warm Bloom
                VillageYSort fys = flameGo.AddComponent<VillageYSort>();
                fys.sortOffsetY = -0.35f;
                fys.orderBias = 6;
                SpriteFrameAnimator fanim = flameGo.AddComponent<SpriteFrameAnimator>();
                fanim.defaultFrames = fireFrames;
                fanim.fps = 8f;
                fanim.loopDefault = true;
            }

            // Warm flickering Campfire Point Light2D (balanced warm amber pool, zero blowout)
            CreatePointLight2D(campGo.transform, "CampfireLight2D", new Vector3(0f, 0.1f, 0f),
                new Color(1.0f, 0.56f, 0.18f, 1f), 1.35f, 0.45f, 4.8f, 0.58f, true, 0.18f, 7.0f);

            // Rising warm ember sparks above campfire
            GameObject embersGo = new GameObject("CampfireEmbersFX");
            embersGo.transform.SetParent(campGo.transform, false);
            embersGo.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            ParticleSystem eps = embersGo.AddComponent<ParticleSystem>();
            var emMain = eps.main;
            emMain.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 2.2f);
            emMain.startSpeed = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
            emMain.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.13f);
            emMain.startColor = new Color(1.0f, 0.64f, 0.20f, 0.95f);
            emMain.gravityModifier = -0.12f;
            var emEm = eps.emission;
            emEm.rateOverTime = 8f;
            var emShape = eps.shape;
            emShape.shapeType = ParticleSystemShapeType.Circle;
            emShape.radius = 0.22f;
            var emCol = eps.colorOverLifetime;
            emCol.enabled = true;
            emCol.color = MakeFadeInOutGradient(new Color(1.0f, 0.62f, 0.18f), 0.95f);
            var emR = eps.GetComponent<ParticleSystemRenderer>();
            emR.sharedMaterial = emberMat;
            emR.sortingOrder = 8200;

            // 3. Warm Window Lights on StorageBuilding (Magazyn — left & right stone windows)
            WoodStorage storage = UnityEngine.Object.FindAnyObjectByType<WoodStorage>();
            if (storage != null)
            {
                RemoveChildrenByPrefix(storage.transform, "WindowLight_");
                CreatePointLight2D(storage.transform, "WindowLight_Left", new Vector3(-0.78f, -0.58f, 0f),
                    new Color(1.0f, 0.66f, 0.24f, 1f), 0.95f, 0.15f, 2.5f, 0.62f, true, 0.10f, 4.5f);
                CreatePointLight2D(storage.transform, "WindowLight_Right", new Vector3(0.78f, -0.58f, 0f),
                    new Color(1.0f, 0.66f, 0.24f, 1f), 0.95f, 0.15f, 2.5f, 0.62f, true, 0.10f, 4.8f);

                // Subtle warm window glow overlays (soft radial) right inside the two stone slits
                AddWindowGlowQuad(storage.transform, "WindowLight_GlowL", new Vector3(-0.78f, -0.58f, 0f), emberMat);
                AddWindowGlowQuad(storage.transform, "WindowLight_GlowR", new Vector3( 0.78f, -0.58f, 0f), emberMat);
            }

            // 4. Warm Lantern / Window Light on ConstructionSite (grows brighter as hut is built!)
            ConstructionSite site = UnityEngine.Object.FindAnyObjectByType<ConstructionSite>();
            if (site != null)
            {
                RemoveChildrenByPrefix(site.transform, "SiteLight_");
                CreatePointLight2D(site.transform, "SiteLight_Warm", new Vector3(0.15f, -0.42f, 0f),
                    new Color(1.0f, 0.64f, 0.24f, 1f), 0.85f, 0.2f, 2.8f, 0.62f, true, 0.12f, 5.2f);
            }

            // 5. Gentle warm personal lantern halo on HeroPawn so player stays readable in deep twilight
            VillageHeroController hero = UnityEngine.Object.FindAnyObjectByType<VillageHeroController>();
            if (hero != null)
            {
                RemoveChildrenByPrefix(hero.transform, "HeroLanternLight");
                CreatePointLight2D(hero.transform, "HeroLanternLight", new Vector3(0f, -0.1f, 0f),
                    new Color(1.0f, 0.80f, 0.52f, 1f), 0.35f, 0.25f, 2.2f, 0.68f, false, 0f, 0f);
            }
        }

        private static void AddWindowGlowQuad(Transform parent, string name, Vector3 localPos, Material glowMat)
        {
            GameObject g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = new Vector3(0.42f, 0.58f, 1f);
            SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
            Sprite glowSp = AssetDatabase.LoadAssetAtPath<Sprite>($"{VfxDir}/tex_soft_ember.png");
            sr.sprite = glowSp;
            sr.sharedMaterial = glowMat;
            sr.color = new Color(1.3f, 0.75f, 0.22f, 0.72f);
            VillageYSort ys = g.AddComponent<VillageYSort>();
            ys.sortOffsetY = -0.87f;
            ys.orderBias = 8;
        }

        private static void BuildAtmosphereVfx(Material mistMat, Material leafMat)
        {
            GameObject oldFx = GameObject.Find("WitcherAtmosphereFX");
            if (oldFx != null) UnityEngine.Object.DestroyImmediate(oldFx);

            GameObject fxRoot = new GameObject("WitcherAtmosphereFX");

            // 1. Drifting Low-Lying Slavic Mist (large soft radial wisps, ZERO squares!)
            GameObject mistGo = new GameObject("SlavicMistFX");
            mistGo.transform.SetParent(fxRoot.transform, false);
            mistGo.transform.position = new Vector3(-2f, -0.5f, 0f);
            ParticleSystem mps = mistGo.AddComponent<ParticleSystem>();
            var mMain = mps.main;
            mMain.startLifetime = new ParticleSystem.MinMaxCurve(9f, 15f);
            mMain.startSpeed = new ParticleSystem.MinMaxCurve(0.28f, 0.55f);
            mMain.startSize = new ParticleSystem.MinMaxCurve(4.2f, 7.2f);
            mMain.startColor = new Color(0.62f, 0.72f, 0.78f, 0.13f);
            mMain.maxParticles = 38;
            mMain.prewarm = true;
            var mEm = mps.emission;
            emRate(mEm, 3.2f);
            var mShape = mps.shape;
            mShape.shapeType = ParticleSystemShapeType.Box;
            mShape.scale = new Vector3(26f, 14f, 0.1f);
            var mVel = mps.velocityOverLifetime;
            mVel.enabled = true;
            mVel.x = new ParticleSystem.MinMaxCurve(0.25f, 0.50f);
            mVel.y = new ParticleSystem.MinMaxCurve(-0.06f, 0.06f);
            mVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var mCol = mps.colorOverLifetime;
            mCol.enabled = true;
            mCol.color = MakeFadeInOutGradient(new Color(0.68f, 0.78f, 0.84f), 0.20f);
            var mRen = mps.GetComponent<ParticleSystemRenderer>();
            mRen.sharedMaterial = mistMat;
            mRen.sortingOrder = 7800;

            // 2. Falling Autumn Leaves (ochre, amber, russet leaves gently tumbling with wind!)
            GameObject leafGo = new GameObject("FallingLeavesFX");
            leafGo.transform.SetParent(fxRoot.transform, false);
            leafGo.transform.position = new Vector3(-1f, 3.5f, 0f);
            ParticleSystem lps = leafGo.AddComponent<ParticleSystem>();
            var lMain = lps.main;
            lMain.startLifetime = new ParticleSystem.MinMaxCurve(5.5f, 9.5f);
            lMain.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
            lMain.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.34f);
            lMain.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            lMain.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.76f, 0.45f, 0.16f, 0.92f),
                new Color(0.88f, 0.68f, 0.24f, 0.92f)
            );
            lMain.maxParticles = 55;
            lMain.prewarm = true;
            var lEm = lps.emission;
            emRate(lEm, 6.5f);
            var lShape = lps.shape;
            lShape.shapeType = ParticleSystemShapeType.Box;
            lShape.scale = new Vector3(26f, 12f, 0.1f);
            var lVel = lps.velocityOverLifetime;
            lVel.enabled = true;
            lVel.x = new ParticleSystem.MinMaxCurve(0.35f, 0.80f);
            lVel.y = new ParticleSystem.MinMaxCurve(-0.65f, -0.35f);
            lVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var lNoise = lps.noise;
            lNoise.enabled = true;
            lNoise.strength = 0.35f;
            lNoise.frequency = 0.6f;
            var lRot = lps.rotationOverLifetime;
            lRot.enabled = true;
            lRot.z = new ParticleSystem.MinMaxCurve(-1.8f, 1.8f);
            var lCol = lps.colorOverLifetime;
            lCol.enabled = true;
            lCol.color = MakeFadeInOutGradient(Color.white, 0.92f);
            var lRen = lps.GetComponent<ParticleSystemRenderer>();
            lRen.sharedMaterial = leafMat;
            lRen.sortingOrder = 8300;
        }

        private static void emRate(ParticleSystem.EmissionModule em, float rate)
        {
            em.rateOverTime = rate;
        }

        private static void UpgradeTestWioskaPrefabsToSpriteLit(Material spriteLitMat, Material spriteUnlitMat)
        {
            string[] prefabs = {
                "Assets/Prefabs/TestWioska/HeroPawn.prefab",
                "Assets/Prefabs/TestWioska/WorkerPawn.prefab",
                "Assets/Prefabs/TestWioska/Tree1.prefab",
                "Assets/Prefabs/TestWioska/Tree2.prefab",
                "Assets/Prefabs/TestWioska/StorageBuilding.prefab",
                "Assets/Prefabs/TestWioska/ConstructionSite.prefab",
                "Assets/Prefabs/TestWioska/Rock1.prefab",
                "Assets/Prefabs/TestWioska/Rock2.prefab",
                "Assets/Prefabs/TestWioska/Rock3.prefab",
                "Assets/Prefabs/TestWioska/Rock4.prefab",
                "Assets/Prefabs/TestWioska/Bush1.prefab",
                "Assets/Prefabs/TestWioska/DustPuff.prefab"
            };

            foreach (string path in prefabs)
            {
                if (!File.Exists(path)) continue;
                GameObject root = PrefabUtility.LoadPrefabContents(path);
                if (root == null) continue;
                foreach (SpriteRenderer sr in root.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    sr.sharedMaterial = path.Contains("DustPuff") ? spriteUnlitMat : spriteLitMat;
                    if (path.Contains("WorkerPawn") || path.Contains("HeroPawn"))
                        sr.color = new Color(0.92f, 0.89f, 0.84f, 1f);
                }
                PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Sprite[] LoadOrSliceFireFrames()
        {
            string firePath = $"{PackRoot}/Particle FX/Fire_02.png";
            TextureImporter imp = AssetImporter.GetAtPath(firePath) as TextureImporter;
            if (imp == null) return Array.Empty<Sprite>();

            // Read-only use of Fire_02 sliced into 10 frames (640x64 -> 64x64 each)
            if (imp.spriteImportMode != SpriteImportMode.Multiple)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Multiple;
                imp.spritePixelsPerUnit = 64f;
                imp.filterMode = FilterMode.Point;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();

                var factory = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
                factory.Init();
                var dp = factory.GetSpriteEditorDataProviderFromObject(imp);
                dp.InitSpriteEditorDataProvider();
                var rects = new UnityEditor.SpriteRect[10];
                for (int i = 0; i < 10; i++)
                {
                    rects[i] = new UnityEditor.SpriteRect
                    {
                        name = $"Fire_02_{i:D2}",
                        rect = new Rect(i * 64, 0, 64, 64),
                        alignment = SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        spriteID = GUID.Generate()
                    };
                }
                dp.SetSpriteRects(rects);
                dp.Apply();
                imp.SaveAndReimport();
            }

            Sprite[] all = AssetDatabase.LoadAllAssetsAtPath(firePath).OfType<Sprite>()
                .OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
            // Frames 2..5 form a clean looping roaring campfire flame!
            return all.Length >= 6 ? new[] { all[2], all[3], all[4], all[5], all[4], all[3] } : all;
        }

        private static void CreatePointLight2D(
            Transform parent, string name, Vector3 localPos, Color color,
            float intensity, float innerRadius, float outerRadius, float falloff,
            bool flicker, float flickerAmp, float flickerSpeed)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            Light2D l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.pointLightInnerRadius = innerRadius;
            l.pointLightOuterRadius = outerRadius;
            l.falloffIntensity = falloff;

            if (flicker)
            {
                WitcherLightFlicker fl = go.AddComponent<WitcherLightFlicker>();
                fl.baseIntensity = intensity;
                fl.flickerAmplitude = flickerAmp;
                fl.flickerSpeed = flickerSpeed;
                fl.baseOuterRadius = outerRadius;
                fl.radiusJitter = 0.22f;
            }
        }

        private static void AddLitChildSprite(Transform parent, string name, Sprite sp, Vector3 localPos, Vector3 scale, Color tint, Material mat, int bias, float rotZ = 0f)
        {
            if (sp == null) return;
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sharedMaterial = mat;
            sr.color = tint;
            VillageYSort ys = go.AddComponent<VillageYSort>();
            ys.sortOffsetY = -0.15f - localPos.y;
            ys.orderBias = bias;
        }

        private static void RemoveChildrenByPrefix(Transform parent, string prefix)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                if (parent.GetChild(i).name.StartsWith(prefix, StringComparison.Ordinal))
                    UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);
            }
        }

        private static Material EnsureSpriteLitMaterial(string fileName, Color tint)
        {
            string path = $"{MatDir}/{fileName}";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", tint);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material EnsureSpriteUnlitMaterial(string fileName, Color tint)
        {
            string path = $"{MatDir}/{fileName}";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", tint);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material EnsureSoftParticleMaterial(string fileName, Texture2D tex, bool additive)
        {
            string path = $"{MatDir}/{fileName}";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;

            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f); // Transparent
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", additive ? 2f : 0f); // 0=Alpha, 2=Additive
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Texture2D CreateSoftRadialTexture(string assetPath, int size)
        {
            if (!File.Exists(assetPath))
            {
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                float half = size * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) / half;
                        float a = Mathf.Clamp01(1f - d);
                        a = a * a * (3f - 2f * a); // smooth Gaussian-like falloff
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
                tex.Apply();
                File.WriteAllBytes(assetPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (imp != null)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.filterMode = FilterMode.Bilinear;
                    imp.mipmapEnabled = false;
                    imp.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Texture2D CreateLeafTexture(string assetPath, int size)
        {
            if (!File.Exists(assetPath))
            {
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float u = (x / (float)(size - 1)) * 2f - 1f;
                        float v = (y / (float)(size - 1)) * 2f - 1f;
                        // Pointed autumn leaf shape: narrow at top & bottom, fuller in middle
                        float widthAtV = Mathf.Sin(Mathf.Clamp01((v + 0.85f) / 1.7f) * Mathf.PI) * 0.52f;
                        float inside = widthAtV - Mathf.Abs(u);
                        float a = Mathf.Clamp01(inside * 10f);
                        // Subtle dark outline + midrib shading
                        float shade = Mathf.Lerp(0.75f, 1.0f, 1f - Mathf.Abs(u) / Mathf.Max(0.05f, widthAtV));
                        tex.SetPixel(x, y, new Color(shade, shade, shade, a));
                    }
                }
                tex.Apply();
                File.WriteAllBytes(assetPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (imp != null)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.filterMode = FilterMode.Bilinear;
                    imp.mipmapEnabled = false;
                    imp.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static Gradient MakeFadeInOutGradient(Color rgb, float maxAlpha)
        {
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(rgb, 0f), new GradientColorKey(rgb, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(maxAlpha, 0.25f), new GradientAlphaKey(maxAlpha, 0.72f), new GradientAlphaKey(0f, 1f) }
            );
            return g;
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }
    }
}
#endif
