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
    /// Builds the Harbor region (overworld_map_sw.jpg) MainWorld scene with:
    /// - Separate Y-sorted Building & Pine Tree cutout GameObjects (hero hides behind roofs/canopies)
    /// - Tight Physics2D colliders for Water (cross rivers ONLY via bridges), Buildings, Rocks/Cliffs, Trees, and Fences
    /// - Clean minimal HUD (Top: Oreny/Drewno/Zboże, Bottom-Right: Budowa/Ekwipunek/Opcje) + Medieval Music.
    /// </summary>
    public static class WarowniaSceneBuilder
    {
        private const string HarborMapPath = "Assets/Art/overworld_map_sw.jpg";
        private const string PropsDir = "Assets/Art/HarborProps";

        [MenuItem("Warownia Cechu/Zbuduj Scenę Przystani (1 Klik)")]
        public static void BuildMainSceneMenu()
        {
            BuildMainScene(true);
        }

        public static void BuildMainScene(bool showDialog = false)
        {
            ConfigureSpriteImporter(HarborMapPath, 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_tavern.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_warehouse_west.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_warehouse_mid.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_lighthouse.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_sunken_abbey.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_tree_road.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_tree_trio.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_tree_bridge.png", 50f);
            ConfigureSpriteImporter($"{PropsDir}/prop_tree_wheat_n.png", 50f);
            AssetDatabase.Refresh();

            Sprite harborSprite = AssetDatabase.LoadAssetAtPath<Sprite>(HarborMapPath);
            if (harborSprite == null)
            {
                Debug.LogError($"[Warownia Cechu] Brak mapy przystani: {HarborMapPath}");
                return;
            }

            AudioClip medievalMusic = AssetDatabase.LoadAssetAtPath<AudioClip>(MedievalMusicGenerator.OutputAssetPath);
            if (medievalMusic == null)
            {
                medievalMusic = MedievalMusicGenerator.GenerateAndImport(false);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Core Systems (GameManager + ProceduralAudio with Medieval BGM)
            GameObject systemsGo = new GameObject("GameSystems");
            systemsGo.AddComponent<GameManager>();
            ProceduralAudio audioCtrl = systemsGo.AddComponent<ProceduralAudio>();
            audioCtrl.overworldMusic = medievalMusic;
            audioCtrl.musicVolume = 0.40f;

            // 2. Harbor Ground Map (26.88 x 15.12 world units, sortingOrder = 0)
            GameObject mapGo = new GameObject("HarborMap");
            SpriteRenderer mapSr = mapGo.AddComponent<SpriteRenderer>();
            mapSr.sprite = harborSprite;
            mapSr.sortingOrder = 0;

            // 3. Separate Y-Sorted Buildings (with ground-footprint colliders so Hero hides behind roofs!)
            GameObject buildingsRoot = new GameObject("Buildings");

            // Harbor Tavern (walkable behind roof y=0.35..0.398; base footprint blocks y=0.402..0.458)
            CreateYSortedProp(
                buildingsRoot.transform, "Building_Tavern", $"{PropsDir}/prop_tavern.png",
                0.50632f, 0.38558f, 0.440f,
                new Vector2[] {
                    new Vector2(0.454f, 0.402f), new Vector2(0.562f, 0.402f),
                    new Vector2(0.564f, 0.442f), new Vector2(0.494f, 0.460f),
                    new Vector2(0.450f, 0.436f)
                }
            );

            // West Harbor Warehouse
            CreateYSortedProp(
                buildingsRoot.transform, "Building_WarehouseWest", $"{PropsDir}/prop_warehouse_west.png",
                0.34524f, 0.27778f, 0.324f,
                new Vector2[] {
                    new Vector2(0.305f, 0.285f), new Vector2(0.384f, 0.274f),
                    new Vector2(0.384f, 0.312f), new Vector2(0.340f, 0.336f),
                    new Vector2(0.305f, 0.318f)
                }
            );

            // Mid Harbor Warehouse
            CreateYSortedProp(
                buildingsRoot.transform, "Building_WarehouseMid", $"{PropsDir}/prop_warehouse_mid.png",
                0.43341f, 0.30026f, 0.348f,
                new Vector2[] {
                    new Vector2(0.395f, 0.304f), new Vector2(0.470f, 0.296f),
                    new Vector2(0.468f, 0.338f), new Vector2(0.432f, 0.358f),
                    new Vector2(0.395f, 0.340f)
                }
            );

            // Stone Lighthouse Tower (walkable behind tower base y=0.46..0.488)
            CreateYSortedProp(
                buildingsRoot.transform, "Building_Lighthouse", $"{PropsDir}/prop_lighthouse.png",
                0.13021f, 0.42328f, 0.518f,
                new Vector2[] {
                    new Vector2(0.110f, 0.492f), new Vector2(0.150f, 0.492f),
                    new Vector2(0.151f, 0.526f), new Vector2(0.109f, 0.526f)
                }
            );

            // Sunken Abbey Ruins
            CreateYSortedProp(
                buildingsRoot.transform, "Building_SunkenAbbey", $"{PropsDir}/prop_sunken_abbey.png",
                0.15885f, 0.79034f, 0.875f,
                new Vector2[] {
                    new Vector2(0.072f, 0.805f), new Vector2(0.115f, 0.755f),
                    new Vector2(0.195f, 0.760f), new Vector2(0.242f, 0.775f),
                    new Vector2(0.246f, 0.858f), new Vector2(0.158f, 0.910f),
                    new Vector2(0.072f, 0.852f)
                }
            );

            // 4. Separate Y-Sorted Pine Trees (canopy occludes hero + trunk colliders block hero)
            GameObject treesRoot = new GameObject("Trees");
            CreateYSortedTreeWithTrunks(treesRoot.transform, "Tree_RoadSolo", $"{PropsDir}/prop_tree_road.png",
                0.63951f, 0.51058f, 0.552f, new[] { new Vector2(0.640f, 0.550f) }, 0.22f);

            CreateYSortedTreeWithTrunks(treesRoot.transform, "Tree_EastTrio", $"{PropsDir}/prop_tree_trio.png",
                0.77158f, 0.35053f, 0.405f,
                new[] { new Vector2(0.748f, 0.408f), new Vector2(0.778f, 0.398f), new Vector2(0.798f, 0.390f) }, 0.22f);

            CreateYSortedTreeWithTrunks(treesRoot.transform, "Tree_BridgeSouth", $"{PropsDir}/prop_tree_bridge.png",
                0.50260f, 0.68915f, 0.732f, new[] { new Vector2(0.502f, 0.730f) }, 0.22f);

            CreateYSortedTreeWithTrunks(treesRoot.transform, "Tree_WheatNorth", $"{PropsDir}/prop_tree_wheat_n.png",
                0.58073f, 0.16005f, 0.205f,
                new[] { new Vector2(0.568f, 0.198f), new Vector2(0.594f, 0.212f) }, 0.22f);

            // Dense perimeter forests
            CreatePolyObstacle(treesRoot.transform, "Forest_NorthEast", new[] {
                new Vector2(0.845f, 0.000f), new Vector2(1.000f, 0.000f),
                new Vector2(1.000f, 0.160f), new Vector2(0.935f, 0.155f),
                new Vector2(0.845f, 0.115f)
            });
            CreatePolyObstacle(treesRoot.transform, "Forest_NorthCenter", new[] {
                new Vector2(0.500f, 0.000f), new Vector2(0.555f, 0.000f),
                new Vector2(0.555f, 0.080f), new Vector2(0.500f, 0.080f)
            });
            CreatePolyObstacle(treesRoot.transform, "Forest_EastEdge", new[] {
                new Vector2(0.925f, 0.440f), new Vector2(1.000f, 0.440f),
                new Vector2(1.000f, 0.610f), new Vector2(0.925f, 0.600f)
            });
            CreatePolyObstacle(treesRoot.transform, "Forest_SouthEast", new[] {
                new Vector2(0.910f, 0.740f), new Vector2(1.000f, 0.740f),
                new Vector2(1.000f, 1.000f), new Vector2(0.900f, 1.000f)
            });
            CreatePolyObstacle(treesRoot.transform, "Forest_SouthCenter", new[] {
                new Vector2(0.500f, 0.870f), new Vector2(0.625f, 0.840f),
                new Vector2(0.625f, 1.000f), new Vector2(0.490f, 1.000f)
            });

            // 5. Rocks & Steep Cliffs
            GameObject rocksRoot = new GameObject("RocksAndCliffs");
            CreatePolyObstacle(rocksRoot.transform, "Cliff_NorthWheat", new[] {
                new Vector2(0.460f, 0.195f), new Vector2(0.545f, 0.215f),
                new Vector2(0.675f, 0.255f), new Vector2(0.675f, 0.325f),
                new Vector2(0.560f, 0.315f), new Vector2(0.485f, 0.265f)
            });
            CreatePolyObstacle(rocksRoot.transform, "Cliff_EastWheat", new[] {
                new Vector2(0.805f, 0.260f), new Vector2(1.000f, 0.255f),
                new Vector2(1.000f, 0.365f), new Vector2(0.830f, 0.340f)
            });
            CreatePolyObstacle(rocksRoot.transform, "Cliff_LighthouseRocks", new[] {
                new Vector2(0.035f, 0.515f), new Vector2(0.115f, 0.525f),
                new Vector2(0.180f, 0.565f), new Vector2(0.175f, 0.620f),
                new Vector2(0.035f, 0.620f)
            });
            CreatePolyObstacle(rocksRoot.transform, "Cliff_SouthRoad", new[] {
                new Vector2(0.390f, 0.785f), new Vector2(0.515f, 0.825f),
                new Vector2(0.515f, 0.885f), new Vector2(0.380f, 0.845f)
            });
            CreatePolyObstacle(rocksRoot.transform, "Cliff_NorthWestRidge", new[] {
                new Vector2(0.370f, 0.055f), new Vector2(0.490f, 0.085f),
                new Vector2(0.485f, 0.130f), new Vector2(0.380f, 0.105f)
            });
            CreateCircleObstacle(rocksRoot.transform, "Rock_NorthRoadBoulder", 0.625f, 0.315f, 0.32f);
            CreateCircleObstacle(rocksRoot.transform, "Rock_EastMeadowBoulder", 0.880f, 0.585f, 0.36f);
            CreateCircleObstacle(rocksRoot.transform, "Rock_EastHillBoulder", 0.905f, 0.905f, 0.30f);

            // 6. Fences & Harbor Crates
            GameObject fencesRoot = new GameObject("Fences");
            CreatePolyObstacle(fencesRoot.transform, "Fence_TavernYardEast", new[] {
                new Vector2(0.565f, 0.395f), new Vector2(0.610f, 0.418f),
                new Vector2(0.605f, 0.452f), new Vector2(0.562f, 0.488f),
                new Vector2(0.556f, 0.472f), new Vector2(0.592f, 0.442f),
                new Vector2(0.594f, 0.425f), new Vector2(0.562f, 0.410f)
            });
            CreatePolyObstacle(fencesRoot.transform, "Fence_RoadBend", new[] {
                new Vector2(0.718f, 0.312f), new Vector2(0.665f, 0.352f),
                new Vector2(0.665f, 0.415f), new Vector2(0.725f, 0.442f),
                new Vector2(0.725f, 0.425f), new Vector2(0.680f, 0.402f),
                new Vector2(0.680f, 0.360f), new Vector2(0.722f, 0.326f)
            });
            CreatePolyObstacle(fencesRoot.transform, "Crates_SouthPier", new[] {
                new Vector2(0.335f, 0.565f), new Vector2(0.395f, 0.565f),
                new Vector2(0.395f, 0.625f), new Vector2(0.335f, 0.620f)
            });

            // 7. Water Colliders (strictly block water; ONLY the wooden bridges & piers allow passage!)
            GameObject waterRoot = new GameObject("Water");

            // West Bay & Northern River (hugs outside of piers and stops west of Central Bridge)
            CreatePolyObstacle(waterRoot.transform, "Water_WestBay", new[] {
                new Vector2(0.000f, 0.000f), new Vector2(0.360f, 0.000f),
                new Vector2(0.320f, 0.115f), new Vector2(0.435f, 0.165f),
                new Vector2(0.340f, 0.215f), new Vector2(0.285f, 0.260f),
                new Vector2(0.265f, 0.355f), new Vector2(0.220f, 0.375f),
                new Vector2(0.265f, 0.415f), new Vector2(0.335f, 0.455f),
                new Vector2(0.375f, 0.495f), new Vector2(0.442f, 0.545f),
                new Vector2(0.422f, 0.578f), new Vector2(0.382f, 0.525f),
                new Vector2(0.320f, 0.495f), new Vector2(0.275f, 0.515f),
                new Vector2(0.270f, 0.560f), new Vector2(0.215f, 0.520f),
                new Vector2(0.165f, 0.475f), new Vector2(0.090f, 0.485f),
                new Vector2(0.000f, 0.575f)
            });

            // Central-South River & Wrecked Barge Basin (starts immediately east of Central Bridge -> ends immediately west of East Bridge)
            CreatePolyObstacle(waterRoot.transform, "Water_CentralRiverAndBarge", new[] {
                new Vector2(0.498f, 0.562f), new Vector2(0.555f, 0.590f),
                new Vector2(0.655f, 0.580f), new Vector2(0.725f, 0.520f),
                new Vector2(0.780f, 0.505f), new Vector2(0.802f, 0.538f),
                new Vector2(0.742f, 0.590f), new Vector2(0.720f, 0.665f),
                new Vector2(0.740f, 0.790f), new Vector2(0.680f, 0.855f),
                new Vector2(0.575f, 0.830f), new Vector2(0.535f, 0.740f),
                new Vector2(0.555f, 0.670f), new Vector2(0.472f, 0.608f)
            });

            // Eastern Spring Cove & Southern Stream (starts immediately east of East Bridge -> exits south edge)
            CreatePolyObstacle(waterRoot.transform, "Water_EastSpringAndSouthStream", new[] {
                new Vector2(0.828f, 0.495f), new Vector2(0.888f, 0.450f),
                new Vector2(0.912f, 0.478f), new Vector2(0.865f, 0.525f),
                new Vector2(0.842f, 0.565f), new Vector2(0.852f, 0.642f),
                new Vector2(0.918f, 0.712f), new Vector2(0.925f, 0.805f),
                new Vector2(0.880f, 0.895f), new Vector2(0.820f, 1.000f),
                new Vector2(0.760f, 1.000f), new Vector2(0.825f, 0.885f),
                new Vector2(0.875f, 0.802f), new Vector2(0.875f, 0.732f),
                new Vector2(0.815f, 0.655f), new Vector2(0.798f, 0.580f),
                new Vector2(0.818f, 0.535f)
            });

            // Southwest Flooded Abbey Marsh (leaves Abbey Footbridge at 0.25..0.33, 0.74..0.83 walkable)
            CreatePolyObstacle(waterRoot.transform, "Water_AbbeyMarshWest", new[] {
                new Vector2(0.000f, 0.625f), new Vector2(0.145f, 0.640f),
                new Vector2(0.185f, 0.700f), new Vector2(0.062f, 0.775f),
                new Vector2(0.062f, 0.875f), new Vector2(0.158f, 0.925f),
                new Vector2(0.250f, 0.925f), new Vector2(0.250f, 1.000f),
                new Vector2(0.000f, 1.000f)
            });
            CreatePolyObstacle(waterRoot.transform, "Water_AbbeyMarshEast", new[] {
                new Vector2(0.312f, 0.790f), new Vector2(0.375f, 0.825f),
                new Vector2(0.382f, 0.905f), new Vector2(0.308f, 0.915f),
                new Vector2(0.272f, 0.862f)
            });

            // 8. Outer World Boundary Colliders
            GameObject boundsRoot = new GameObject("WorldBounds");
            CreateWorldBoundaries(boundsRoot.transform);

            // 9. Hero (spawns right on the harbor road south of the Tavern)
            GameObject heroGo = new GameObject("WitcherHero");
            heroGo.transform.position = GameManager.NormToWorld(0.52f, 0.50f);
            HeroController heroCtrl = heroGo.AddComponent<HeroController>();

            // 10. Main Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(heroGo.transform.position.x, heroGo.transform.position.y, -10f);
            camGo.AddComponent<AudioListener>();
            CameraFollow2D camFollow = camGo.AddComponent<CameraFollow2D>();
            camFollow.target = heroGo.transform;

            // 11. World-space [E] Prompt (ready for interactive stations)
            GameObject promptGo = new GameObject("WorldInteractPrompt");
            promptGo.AddComponent<WorldInteractPrompt>();

            // 12. Clean Minimal HUD + EventSystem
            GameObject canvasGo = new GameObject("HUDCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            WarowniaUiController uiCtrl = canvasGo.AddComponent<WarowniaUiController>();
            uiCtrl.heroController = heroCtrl;

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // 13. Save Scene
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
            const string scenePath = "Assets/Scenes/MainWorld.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

            Debug.Log("[Warownia Cechu] Zbudowano czystą scenę Przystani (Punkt 1: kolizje, Y-sorting budynków/drzew, czysty HUD).");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "Warownia Cechu — Przystań Gotowa (Punkt 1)",
                    "Zbudowano scenę Przystani z pełnymi kolizjami (woda, mosty, budynki, skały, drzewa, płoty), sortowaniem po osi Y i czystym HUD.",
                    "OK"
                );
            }
        }

        private static void CreateYSortedProp(
            Transform parent, string name, string assetPath,
            float centerNormX, float centerNormY, float sortLineNormY,
            Vector2[] colliderNormPts)
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Vector3 centerWorld = GameManager.NormToWorld(centerNormX, centerNormY);
            go.transform.position = centerWorld;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;

            YSortRenderer ySort = go.AddComponent<YSortRenderer>();
            ySort.isDynamic = false;
            float sortWorldY = GameManager.NormToWorld(centerNormX, sortLineNormY).y;
            ySort.ySortOffset = sortWorldY - centerWorld.y;
            ySort.ApplySortOrder();

            if (colliderNormPts != null && colliderNormPts.Length >= 3)
            {
                PolygonCollider2D poly = go.AddComponent<PolygonCollider2D>();
                Vector2[] localPts = new Vector2[colliderNormPts.Length];
                for (int i = 0; i < colliderNormPts.Length; i++)
                {
                    Vector3 wp = GameManager.NormToWorld(colliderNormPts[i].x, colliderNormPts[i].y);
                    localPts[i] = new Vector2(wp.x - centerWorld.x, wp.y - centerWorld.y);
                }
                poly.SetPath(0, localPts);
            }
        }

        private static void CreateYSortedTreeWithTrunks(
            Transform parent, string name, string assetPath,
            float centerNormX, float centerNormY, float sortLineNormY,
            Vector2[] trunkNormPts, float trunkRadius)
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Vector3 centerWorld = GameManager.NormToWorld(centerNormX, centerNormY);
            go.transform.position = centerWorld;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;

            YSortRenderer ySort = go.AddComponent<YSortRenderer>();
            ySort.isDynamic = false;
            float sortWorldY = GameManager.NormToWorld(centerNormX, sortLineNormY).y;
            ySort.ySortOffset = sortWorldY - centerWorld.y;
            ySort.ApplySortOrder();

            foreach (Vector2 tn in trunkNormPts)
            {
                CircleCollider2D cc = go.AddComponent<CircleCollider2D>();
                Vector3 wp = GameManager.NormToWorld(tn.x, tn.y);
                cc.offset = new Vector2(wp.x - centerWorld.x, wp.y - centerWorld.y);
                cc.radius = trunkRadius;
            }
        }

        private static void CreatePolyObstacle(Transform parent, string name, Vector2[] normPts)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = Vector3.zero;
            PolygonCollider2D poly = go.AddComponent<PolygonCollider2D>();
            Vector2[] pts = new Vector2[normPts.Length];
            for (int i = 0; i < normPts.Length; i++)
            {
                Vector3 wp = GameManager.NormToWorld(normPts[i].x, normPts[i].y);
                pts[i] = new Vector2(wp.x, wp.y);
            }
            poly.SetPath(0, pts);
        }

        private static void CreateCircleObstacle(Transform parent, string name, float nx, float ny, float radius)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = GameManager.NormToWorld(nx, ny);
            CircleCollider2D cc = go.AddComponent<CircleCollider2D>();
            cc.radius = radius;
        }

        private static void CreateWorldBoundaries(Transform parent)
        {
            float halfW = GameManager.WorldUnitsWidth * 0.5f;
            float halfH = GameManager.WorldUnitsHeight * 0.5f;
            const float thick = 1.2f;
            CreateBoundBox(parent, "Bound_North", new Vector2(0f, halfH + thick * 0.5f), new Vector2(GameManager.WorldUnitsWidth + thick * 2f, thick));
            CreateBoundBox(parent, "Bound_South", new Vector2(0f, -halfH - thick * 0.5f), new Vector2(GameManager.WorldUnitsWidth + thick * 2f, thick));
            CreateBoundBox(parent, "Bound_West", new Vector2(-halfW - thick * 0.5f, 0f), new Vector2(thick, GameManager.WorldUnitsHeight + thick * 2f));
            CreateBoundBox(parent, "Bound_East", new Vector2(halfW + thick * 0.5f, 0f), new Vector2(thick, GameManager.WorldUnitsHeight + thick * 2f));
        }

        private static void CreateBoundBox(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
            bc.size = size;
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
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }
    }
}
#endif
