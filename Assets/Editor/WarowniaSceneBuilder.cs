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
    /// Configures art TextureImporters as Sprites and builds Assets/Scenes/MainWorld.unity ready to Play.
    /// </summary>
    public static class WarowniaSceneBuilder
    {
        [MenuItem("Warownia Cechu/Zbuduj Scenę Gry (1 Klik)")]
        public static void BuildMainScene()
        {
            ConfigureSpriteImporter("Assets/Art/overworld_map.jpg", 50f);
            ConfigureSpriteImporter("Assets/Art/guild_camp.jpg", 100f);
            ConfigureSpriteImporter("Assets/Art/event_scene.jpg", 100f);
            AssetDatabase.Refresh();

            Sprite mapSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/overworld_map.jpg");
            Sprite campSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/guild_camp.jpg");
            Sprite eventSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/event_scene.jpg");

            if (mapSprite == null)
            {
                EditorUtility.DisplayDialog(
                    "Brak grafik",
                    "Nie znaleziono Assets/Art/overworld_map.jpg. Upewnij się, że plik znajduje się w folderze Assets/Art.",
                    "OK"
                );
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldDataContainer data = WorldDataLoader.Load();

            // 1. Core Systems (GameManager + ProceduralAudio)
            GameObject systemsGo = new GameObject("GameSystems");
            systemsGo.AddComponent<GameManager>();
            systemsGo.AddComponent<ProceduralAudio>();

            // 2. Painted Thronebreaker Overworld Map (26.88 x 15.12 world units)
            GameObject mapGo = new GameObject("OverworldMap");
            SpriteRenderer mapSr = mapGo.AddComponent<SpriteRenderer>();
            mapSr.sprite = mapSprite;
            mapSr.sortingOrder = 0;

            // 3. Witcher Hero
            GameObject heroGo = new GameObject("WitcherHero");
            heroGo.transform.position = GameManager.NormToWorld(0.468f, 0.615f);
            HeroController heroCtrl = heroGo.AddComponent<HeroController>();

            // 4. Main Camera with CameraFollow2D
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(heroGo.transform.position.x, heroGo.transform.position.y, -10f);
            camGo.AddComponent<AudioListener>();
            CameraFollow2D camFollow = camGo.AddComponent<CameraFollow2D>();
            camFollow.target = heroGo.transform;

            // 5. Landmarks (9 calibrated Thronebreaker locations)
            GameObject landmarksRoot = new GameObject("Landmarks");
            foreach (LandmarkDef lm in data.landmarks)
            {
                GameObject lmGo = new GameObject($"Landmark_{lm.id}");
                lmGo.transform.SetParent(landmarksRoot.transform);
                lmGo.transform.position = GameManager.NormToWorld(lm.x, lm.y);
                LandmarkNode node = lmGo.AddComponent<LandmarkNode>();
                node.landmarkId = lm.id;
            }

            // 6. Pickups (9 world treasures)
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

            // 7. Ambient Unity Particle Systems (Chimney smoke + Emerald Glade Fireflies)
            GameObject fxRoot = new GameObject("AtmosphereFX");
            CreateAmbientParticles(fxRoot.transform, "ForgeChimneySmoke", GameManager.NormToWorld(0.903f, 0.755f), new Color(0.86f, 0.83f, 0.77f, 0.35f), 0.35f, 0.8f, 2.2f, 4f);
            CreateAmbientParticles(fxRoot.transform, "VillageChimneySmoke", GameManager.NormToWorld(0.422f, 0.398f), new Color(0.88f, 0.85f, 0.80f, 0.28f), 0.28f, 0.6f, 2.0f, 3f);
            CreateAmbientParticles(fxRoot.transform, "HerbGladeFireflies", GameManager.NormToWorld(0.838f, 0.175f), new Color(0.65f, 1.0f, 0.62f, 0.85f), 0.12f, 0.3f, 1.8f, 6f, 0.9f);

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
            uiCtrl.heroController = heroCtrl;

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // 9. Save Scene & Register in Build Settings
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
            const string scenePath = "Assets/Scenes/MainWorld.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            EditorUtility.DisplayDialog(
                "Warownia Cechu — Scena Gotowa!",
                "Zbudowano kompletną scenę Assets/Scenes/MainWorld.unity z mapą, bohaterem, 9 lokacjami, 9 skarbami, cząsteczkami i interfejsem Thronebreaker.\n\nNaciśnij przycisk PLAY u góry edytora, aby zagrać!",
                "Super, gramy!"
            );
        }

        private static void ConfigureSpriteImporter(string assetPath, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.maxTextureSize = 2048;
            importer.mipmapEnabled = false;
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
