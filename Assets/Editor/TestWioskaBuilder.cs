#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using WarowniaCechu.Core;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Slices Tiny Swords sprite sheets (Point, Uncompressed, 64 PPU), builds Tile assets & Prefabs,
    /// and creates Assets/Scenes/TestWioska.unity strictly from Tiny Swords assets (zero placeholders).
    /// Leaves MainWorld.unity completely untouched.
    /// </summary>
    public static class TestWioskaBuilder
    {
        private const string PackRoot = "Assets/Tiny Swords (Free Pack)/Tiny Swords (Free Pack)";
        private const string PrefabDir = "Assets/Prefabs/TestWioska";
        private const string TileDir = "Assets/Tiles/TestWioska";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";
        private const float PPU = 64f;

        [MenuItem("Warownia Cechu/Zbuduj TestWioska (Tiny Swords)")]
        public static void BuildMenu()
        {
            BuildAll(true);
        }

        public static void BuildAll(bool showDialog = false)
        {
            EnsureDir(PrefabDir);
            EnsureDir(TileDir);
            EnsureDir("Assets/Scenes");

            // 1. Configure & slice all used Tiny Swords textures (Point, Uncompressed, 64 PPU)
            string bluePawnDir = $"{PackRoot}/Units/Blue Units/Pawn";
            string yellowPawnDir = $"{PackRoot}/Units/Yellow Units/Pawn";
            string woodDir = $"{PackRoot}/Terrain/Resources/Wood";
            string tilesetDir = $"{PackRoot}/Terrain/Tileset";
            string decorDir = $"{PackRoot}/Terrain/Decorations";
            string uiDir = $"{PackRoot}/UI Elements/UI Elements";

            // Hero (Blue Pawn) sheets: 192x192 cells
            Sprite[] heroIdleAxe = SliceGrid($"{bluePawnDir}/Pawn_Idle Axe.png", 192, 192);
            Sprite[] heroRunAxe = SliceGrid($"{bluePawnDir}/Pawn_Run Axe.png", 192, 192);
            Sprite[] heroChopAxe = SliceGrid($"{bluePawnDir}/Pawn_Interact Axe.png", 192, 192);
            Sprite[] heroHammer = SliceGrid($"{bluePawnDir}/Pawn_Interact Hammer.png", 192, 192);
            Sprite[] heroIdleWood = SliceGrid($"{bluePawnDir}/Pawn_Idle Wood.png", 192, 192);
            Sprite[] heroRunWood = SliceGrid($"{bluePawnDir}/Pawn_Run Wood.png", 192, 192);

            // Worker (Yellow Pawn) sheets: 192x192 cells
            Sprite[] workerIdleAxe = SliceGrid($"{yellowPawnDir}/Pawn_Idle Axe.png", 192, 192);
            Sprite[] workerRunAxe = SliceGrid($"{yellowPawnDir}/Pawn_Run Axe.png", 192, 192);
            Sprite[] workerChopAxe = SliceGrid($"{yellowPawnDir}/Pawn_Interact Axe.png", 192, 192);
            Sprite[] workerIdleWood = SliceGrid($"{yellowPawnDir}/Pawn_Idle Wood.png", 192, 192);
            Sprite[] workerRunWood = SliceGrid($"{yellowPawnDir}/Pawn_Run Wood.png", 192, 192);

            // Trees (192x256, 8 frames) & Stumps (single 192x256)
            Sprite[] tree1Frames = SliceGrid($"{woodDir}/Trees/Tree1.png", 192, 256);
            Sprite[] tree2Frames = SliceGrid($"{woodDir}/Trees/Tree2.png", 192, 256);
            Sprite stump1 = ConfigureSingleSprite($"{woodDir}/Trees/Stump 1.png");
            Sprite stump2 = ConfigureSingleSprite($"{woodDir}/Trees/Stump 2.png");

            // Wood resource & Tools & FX
            Sprite woodIcon = ConfigureSingleSprite($"{woodDir}/Wood Resource/Wood Resource.png");
            Sprite malletTool = ConfigureSingleSprite($"{PackRoot}/Terrain/Resources/Tools/Tool_01.png");
            Sprite[] dustFrames = SliceGrid($"{PackRoot}/Particle FX/Dust_01.png", 64, 64);

            // Buildings (single sprites)
            Sprite storageSprite = ConfigureSingleSprite($"{PackRoot}/Buildings/Blue Buildings/Barracks.png");
            Sprite houseStage1 = ConfigureSingleSprite($"{PackRoot}/Buildings/Yellow Buildings/House3.png");
            Sprite houseStage2 = ConfigureSingleSprite($"{PackRoot}/Buildings/Yellow Buildings/House2.png");
            Sprite houseStage3 = ConfigureSingleSprite($"{PackRoot}/Buildings/Yellow Buildings/House1.png");

            // Terrain, Water, Foam, Rocks, Bushes, Shadow
            Sprite[] tilemapSprites = SliceGrid($"{tilesetDir}/Tilemap_color1.png", 64, 64);
            Sprite waterTileSprite = ConfigureSingleSprite($"{tilesetDir}/Water Background color.png");
            Sprite shadowSprite = ConfigureSingleSprite($"{tilesetDir}/Shadow.png");
            Sprite[] foamFrames = SliceGrid($"{tilesetDir}/Water Foam.png", 192, 192);
            Sprite[] bush1Frames = SliceGrid($"{decorDir}/Bushes/Bushe1.png", 128, 128);
            Sprite[] waterRock1Frames = SliceGrid($"{decorDir}/Rocks in the Water/Water Rocks_01.png", 64, 64);

            Sprite rock1 = ConfigureSingleSprite($"{decorDir}/Rocks/Rock1.png");
            Sprite rock2 = ConfigureSingleSprite($"{decorDir}/Rocks/Rock2.png");
            Sprite rock3 = ConfigureSingleSprite($"{decorDir}/Rocks/Rock3.png");
            Sprite rock4 = ConfigureSingleSprite($"{decorDir}/Rocks/Rock4.png");

            // UI Sprites from Tiny Swords
            Sprite woodPanelUi = ConfigureSingleSprite($"{uiDir}/Wood Table/WoodTable_Slots.png");
            Sprite parchmentPromptUi = ConfigureSingleSprite($"{uiDir}/Banners/Banner_Slots.png");

            AssetDatabase.Refresh();

            // 2. Build Tilemap Tile assets (9-slice flat grass from left 3x3 of Tilemap_color1: cols 0..2, rows 3..5 in bottom-up grid)
            // Grid is 9 cols x 6 rows (row 0 = bottom, row 5 = top). Helper gets tile at (col, rowFromTop).
            Tile waterTile = CreateOrUpdateTile("WaterTile", waterTileSprite, Tile.ColliderType.Grid);
            Tile grassTL = CreateOrUpdateTile("Grass_TL", GetGridSprite(tilemapSprites, 9, 6, 0, 0), Tile.ColliderType.None);
            Tile grassT  = CreateOrUpdateTile("Grass_T",  GetGridSprite(tilemapSprites, 9, 6, 1, 0), Tile.ColliderType.None);
            Tile grassTR = CreateOrUpdateTile("Grass_TR", GetGridSprite(tilemapSprites, 9, 6, 2, 0), Tile.ColliderType.None);
            Tile grassL  = CreateOrUpdateTile("Grass_L",  GetGridSprite(tilemapSprites, 9, 6, 0, 1), Tile.ColliderType.None);
            Tile grassC  = CreateOrUpdateTile("Grass_C",  GetGridSprite(tilemapSprites, 9, 6, 1, 1), Tile.ColliderType.None);
            Tile grassR  = CreateOrUpdateTile("Grass_R",  GetGridSprite(tilemapSprites, 9, 6, 2, 1), Tile.ColliderType.None);
            Tile grassBL = CreateOrUpdateTile("Grass_BL", GetGridSprite(tilemapSprites, 9, 6, 0, 2), Tile.ColliderType.None);
            Tile grassB  = CreateOrUpdateTile("Grass_B",  GetGridSprite(tilemapSprites, 9, 6, 1, 2), Tile.ColliderType.None);
            Tile grassBR = CreateOrUpdateTile("Grass_BR", GetGridSprite(tilemapSprites, 9, 6, 2, 2), Tile.ColliderType.None);

            // 3. Create Prefabs (EVERY object is a real prefab with Collider2D + VillageYSort!)
            GameObject dustPrefab = BuildDustPrefab(dustFrames);
            GameObject heroPrefab = BuildHeroPrefab(heroIdleAxe, heroRunAxe, heroChopAxe, heroHammer, heroIdleWood, heroRunWood);
            GameObject workerPrefab = BuildWorkerPrefab(workerIdleAxe, workerRunAxe, workerChopAxe, workerIdleWood, workerRunWood);
            GameObject tree1Prefab = BuildTreePrefab("Tree1", tree1Frames, stump1);
            GameObject tree2Prefab = BuildTreePrefab("Tree2", tree2Frames, stump2);
            GameObject storagePrefab = BuildStoragePrefab(storageSprite);
            GameObject sitePrefab = BuildConstructionSitePrefab(shadowSprite, woodIcon, malletTool, rock1, rock2, houseStage1, houseStage2, houseStage3, workerPrefab);
            GameObject[] rockPrefabs = {
                BuildRockPrefab("Rock1", rock1, 0.34f),
                BuildRockPrefab("Rock2", rock2, 0.32f),
                BuildRockPrefab("Rock3", rock3, 0.30f),
                BuildRockPrefab("Rock4", rock4, 0.34f)
            };
            GameObject bushPrefab = BuildAnimatedDecorPrefab("Bush1", bush1Frames, 6f, -0.35f, false);
            GameObject foamPrefab = BuildAnimatedDecorPrefab("WaterFoam", foamFrames, 10f, 0f, true);
            GameObject waterRockPrefab = BuildAnimatedDecorPrefab("WaterRock1", waterRock1Frames, 8f, 0f, true);

            // 4. Create TestWioska Scene (DO NOT touch MainWorld.unity!)
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 4a. Managers + Medieval Music
            GameObject mgrGo = new GameObject("VillageManagers");
            VillageGameManager vgm = mgrGo.AddComponent<VillageGameManager>();
            vgm.dustPuffPrefab = dustPrefab;
            ProceduralAudio audio = mgrGo.AddComponent<ProceduralAudio>();
            audio.overworldMusic = AssetDatabase.LoadAssetAtPath<AudioClip>(MedievalMusicGenerator.OutputAssetPath);
            audio.musicVolume = 0.36f;

            // 4b. Tilemap Terrain (~2 screens: 32x18 total, 24x12 walkable grass island + water cove on east)
            GameObject gridGo = new GameObject("Grid", typeof(Grid));

            GameObject waterTmGo = new GameObject("WaterTilemap", typeof(Tilemap), typeof(TilemapRenderer), typeof(TilemapCollider2D));
            waterTmGo.transform.SetParent(gridGo.transform, false);
            Tilemap waterTm = waterTmGo.GetComponent<Tilemap>();
            waterTmGo.GetComponent<TilemapRenderer>().sortingOrder = -20;

            GameObject groundTmGo = new GameObject("GroundTilemap", typeof(Tilemap), typeof(TilemapRenderer));
            groundTmGo.transform.SetParent(gridGo.transform, false);
            Tilemap groundTm = groundTmGo.GetComponent<Tilemap>();
            groundTmGo.GetComponent<TilemapRenderer>().sortingOrder = -10;

            // Fill entire 36x22 bounding rectangle with Water tiles first (only water OUTSIDE land gets collider)
            const int minX = -12, maxX = 11; // 24 tiles wide island
            const int minY = -6,  maxY = 5;  // 12 tiles tall island

            // Carve a small scenic pond notch in the south-east corner (x: 6..11, y: -6..-3)
            Func<int, int, bool> isLand = (x, y) =>
            {
                if (x < minX || x > maxX || y < minY || y > maxY) return false;
                if (x >= 7 && y <= -3) return false; // scenic water bay in SE!
                return true;
            };

            for (int y = -10; y <= 9; y++)
            {
                for (int x = -17; x <= 16; x++)
                {
                    if (!isLand(x, y))
                    {
                        waterTm.SetTile(new Vector3Int(x, y, 0), waterTile);
                    }
                    else
                    {
                        bool n = isLand(x, y + 1);
                        bool s = isLand(x, y - 1);
                        bool w = isLand(x - 1, y);
                        bool e = isLand(x + 1, y);

                        Tile chosen = grassC;
                        if (!n && !w) chosen = grassTL;
                        else if (!n && !e) chosen = grassTR;
                        else if (!s && !w) chosen = grassBL;
                        else if (!s && !e) chosen = grassBR;
                        else if (!n) chosen = grassT;
                        else if (!s) chosen = grassB;
                        else if (!w) chosen = grassL;
                        else if (!e) chosen = grassR;

                        groundTm.SetTile(new Vector3Int(x, y, 0), chosen);
                    }
                }
            }

            // Animated water foam centered on every shoreline grass tile (under GroundTilemap -10, over WaterTilemap -20)
            GameObject fxRoot = new GameObject("WaterDecor");
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (!isLand(x, y)) continue;
                    bool touchesWater = !isLand(x + 1, y) || !isLand(x - 1, y) || !isLand(x, y + 1) || !isLand(x, y - 1);
                    if (touchesWater)
                    {
                        GameObject fInst = (GameObject)PrefabUtility.InstantiatePrefab(foamPrefab);
                        fInst.transform.SetParent(fxRoot.transform);
                        fInst.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                        fInst.transform.localScale = new Vector3(0.64f, 0.64f, 1f);
                        SpriteRenderer fsr = fInst.GetComponent<SpriteRenderer>();
                        if (fsr != null) fsr.sortingOrder = -15;
                    }
                }
            }
            InstantiatePrefabAt(waterRockPrefab, fxRoot.transform, new Vector3(9.0f, -4.5f, 0f), -14);
            InstantiatePrefabAt(waterRockPrefab, fxRoot.transform, new Vector3(11.0f, -5.2f, 0f), -14);
            InstantiatePrefabAt(waterRockPrefab, fxRoot.transform, new Vector3(-13.8f, 2.0f, 0f), -14);

            // 4c. Hero prefab instance
            GameObject heroInst = (GameObject)PrefabUtility.InstantiatePrefab(heroPrefab);
            heroInst.transform.position = new Vector3(0.5f, -1.2f, 0f);

            // 4d. Storage Building (Magazyn) & Construction Site (Plac budowy)
            GameObject buildingsRoot = new GameObject("Buildings");
            GameObject storageInst = (GameObject)PrefabUtility.InstantiatePrefab(storagePrefab);
            storageInst.transform.SetParent(buildingsRoot.transform);
            storageInst.transform.position = new Vector3(-4.2f, 2.0f, 0f);

            GameObject siteInst = (GameObject)PrefabUtility.InstantiatePrefab(sitePrefab);
            siteInst.transform.SetParent(buildingsRoot.transform);
            siteInst.transform.position = new Vector3(4.5f, 1.4f, 0f);

            // 4e. 10 Trees (Tree1 & Tree2 prefabs)
            GameObject treesRoot = new GameObject("Trees");
            Vector3[] treePositions =
            {
                new Vector3(-9.5f,  4.2f, 0f),
                new Vector3(-7.4f,  4.5f, 0f),
                new Vector3(-10.2f, 1.2f, 0f),
                new Vector3(-8.5f, -2.2f, 0f),
                new Vector3(-5.8f, -3.6f, 0f),
                new Vector3(-1.2f,  4.3f, 0f),
                new Vector3( 2.2f,  4.4f, 0f),
                new Vector3( 8.2f,  4.1f, 0f),
                new Vector3( 9.6f,  1.2f, 0f),
                new Vector3( 1.8f, -3.5f, 0f)
            };
            for (int i = 0; i < treePositions.Length; i++)
            {
                GameObject tp = (i % 2 == 0) ? tree1Prefab : tree2Prefab;
                GameObject tInst = (GameObject)PrefabUtility.InstantiatePrefab(tp);
                tInst.name = $"Tree_{i + 1:D2}";
                tInst.transform.SetParent(treesRoot.transform);
                tInst.transform.position = treePositions[i];
            }

            // 4f. Rocks & Bushes (all prefabs with colliders & Y-sort)
            GameObject rocksRoot = new GameObject("Rocks");
            Vector3[] rockPositions =
            {
                new Vector3(-10.5f, -4.4f, 0f),
                new Vector3(-2.6f,  -4.6f, 0f),
                new Vector3( 5.4f,  -4.2f, 0f),
                new Vector3( 6.0f,  -1.8f, 0f),
                new Vector3(10.2f,  -1.3f, 0f),
                new Vector3( 5.8f,   4.6f, 0f),
                new Vector3(-6.8f,   0.4f, 0f),
                new Vector3(-1.5f,   1.6f, 0f)
            };
            for (int i = 0; i < rockPositions.Length; i++)
            {
                GameObject rInst = (GameObject)PrefabUtility.InstantiatePrefab(rockPrefabs[i % rockPrefabs.Length]);
                rInst.name = $"Rock_{i + 1:D2}";
                rInst.transform.SetParent(rocksRoot.transform);
                rInst.transform.position = rockPositions[i];
            }

            GameObject bushRoot = new GameObject("Bushes");
            Vector3[] bushPositions =
            {
                new Vector3(-6.2f, 3.0f, 0f),
                new Vector3( 7.2f, 2.8f, 0f),
                new Vector3(-3.8f, -3.5f, 0f),
                new Vector3( 3.8f, -2.8f, 0f)
            };
            foreach (Vector3 bp in bushPositions)
            {
                GameObject bInst = (GameObject)PrefabUtility.InstantiatePrefab(bushPrefab);
                bInst.transform.SetParent(bushRoot.transform);
                bInst.transform.position = bp;
            }

            // 4g. Main Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(heroInst.transform.position.x, heroInst.transform.position.y, -10f);
            camGo.AddComponent<AudioListener>();
            VillageCameraFollow camFollow = camGo.AddComponent<VillageCameraFollow>();
            camFollow.target = heroInst.transform;
            camFollow.minX = -15.5f;
            camFollow.maxX = 14.5f;
            camFollow.minY = -8.5f;
            camFollow.maxY = 7.5f;

            // 4h. Minimal Polish UI (ONLY Wood counter + floating [E] prompt, using Tiny Swords sprites)
            GameObject hudGo = new GameObject("VillageHUD");
            Canvas canvas = hudGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = hudGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            hudGo.AddComponent<GraphicRaycaster>();
            VillageHudController hudCtrl = hudGo.AddComponent<VillageHudController>();
            hudCtrl.woodIconSprite = woodIcon;
            hudCtrl.panelWoodSprite = woodPanelUi;
            hudCtrl.promptParchmentSprite = parchmentPromptUi;

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // 5. Save TestWioska.unity (leaving MainWorld.unity intact!)
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[TestWioska] Zbudowano scenę Assets/Scenes/TestWioska.unity wyłącznie z assetów Tiny Swords!");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska Gotowa!",
                    "Zbudowano scenę Assets/Scenes/TestWioska.unity z Tilemapą, 10 drzewami, magazynem, 3-etapowym placem budowy i pracownikiem wyłącznie z paczki Tiny Swords.",
                    "OK"
                );
            }
        }

        // === PREFAB BUILDERS ===
        private static GameObject BuildDustPrefab(Sprite[] frames)
        {
            GameObject go = new GameObject("DustPuff");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (frames != null && frames.Length > 0) sr.sprite = frames[0];
            SpriteFrameAnimator anim = go.AddComponent<SpriteFrameAnimator>();
            anim.defaultFrames = frames;
            anim.fps = 14f;
            anim.loopDefault = false;
            anim.destroyOnFinish = true;
            return SaveAsPrefab(go, $"{PrefabDir}/DustPuff.prefab");
        }

        private static GameObject BuildHeroPrefab(
            Sprite[] idleAxe, Sprite[] runAxe, Sprite[] chopAxe, Sprite[] hammer,
            Sprite[] idleWood, Sprite[] runWood)
        {
            GameObject go = new GameObject("HeroPawn");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (idleAxe != null && idleAxe.Length > 0) sr.sprite = idleAxe[0];

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.28f;
            col.offset = new Vector2(0f, -0.35f);

            VillageYSort ys = go.AddComponent<VillageYSort>();
            ys.isDynamic = true;
            ys.sortOffsetY = -0.35f;

            go.AddComponent<SpriteFrameAnimator>();
            VillageHeroController ctrl = go.AddComponent<VillageHeroController>();
            ctrl.idleAxeFrames = idleAxe;
            ctrl.runAxeFrames = runAxe;
            ctrl.chopAxeFrames = chopAxe;
            ctrl.hammerFrames = hammer;
            ctrl.idleWoodFrames = idleWood;
            ctrl.runWoodFrames = runWood;

            return SaveAsPrefab(go, $"{PrefabDir}/HeroPawn.prefab");
        }

        private static GameObject BuildWorkerPrefab(
            Sprite[] idleAxe, Sprite[] runAxe, Sprite[] chopAxe,
            Sprite[] idleWood, Sprite[] runWood)
        {
            GameObject go = new GameObject("WorkerPawn");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (idleAxe != null && idleAxe.Length > 0) sr.sprite = idleAxe[0];

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.26f;
            col.offset = new Vector2(0f, -0.35f);

            VillageYSort ys = go.AddComponent<VillageYSort>();
            ys.isDynamic = true;
            ys.sortOffsetY = -0.35f;

            go.AddComponent<SpriteFrameAnimator>();
            VillageWorkerAI ai = go.AddComponent<VillageWorkerAI>();
            ai.idleAxeFrames = idleAxe;
            ai.runAxeFrames = runAxe;
            ai.chopAxeFrames = chopAxe;
            ai.idleWoodFrames = idleWood;
            ai.runWoodFrames = runWood;

            return SaveAsPrefab(go, $"{PrefabDir}/WorkerPawn.prefab");
        }

        private static GameObject BuildTreePrefab(string name, Sprite[] grownFrames, Sprite stumpSprite)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (grownFrames != null && grownFrames.Length > 0) sr.sprite = grownFrames[0];

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.36f;
            col.offset = new Vector2(0f, -1.35f);

            VillageYSort ys = go.AddComponent<VillageYSort>();
            ys.isDynamic = false;
            ys.sortOffsetY = -1.35f;

            ChoppableTree tree = go.AddComponent<ChoppableTree>();
            tree.grownFrames = grownFrames;
            tree.stumpSprite = stumpSprite;
            tree.regrowSeconds = 18f;

            return SaveAsPrefab(go, $"{PrefabDir}/{name}.prefab");
        }

        private static GameObject BuildStoragePrefab(Sprite sprite)
        {
            GameObject go = new GameObject("StorageBuilding");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2.45f, 1.35f);
            col.offset = new Vector2(0f, -0.95f);

            VillageYSort ys = go.AddComponent<VillageYSort>();
            ys.isDynamic = false;
            ys.sortOffsetY = -1.45f;

            go.AddComponent<WoodStorage>();
            return SaveAsPrefab(go, $"{PrefabDir}/StorageBuilding.prefab");
        }

        private static GameObject BuildConstructionSitePrefab(
            Sprite shadow, Sprite woodLog, Sprite mallet, Sprite rockA, Sprite rockB,
            Sprite stage1House, Sprite stage2House, Sprite stage3House, GameObject workerPrefab)
        {
            GameObject go = new GameObject("ConstructionSite");

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.70f, 1.05f);
            col.offset = new Vector2(0f, -0.55f);

            ConstructionSite site = go.AddComponent<ConstructionSite>();
            site.woodRequired = 3;
            site.workerPrefab = workerPrefab;

            // Stage 0 (0/3): cleared plot marked with Tiny Swords shadow, rocks, mallet & log
            GameObject s0 = new GameObject("Stage0_Plot");
            s0.transform.SetParent(go.transform, false);
            AddChildSprite(s0.transform, "PlotShadow", shadow, new Vector3(0f, -0.55f, 0f), -0.55f, -5, new Vector3(1.1f, 0.7f, 1f));
            AddChildSprite(s0.transform, "CornerRockL", rockA, new Vector3(-0.72f, -0.82f, 0f), -0.82f, 0, Vector3.one);
            AddChildSprite(s0.transform, "CornerRockR", rockB, new Vector3( 0.72f, -0.82f, 0f), -0.82f, 0, Vector3.one);
            AddChildSprite(s0.transform, "StarterLog", woodLog, new Vector3(-0.22f, -0.52f, 0f), -0.52f, 2, Vector3.one);
            AddChildSprite(s0.transform, "BuilderMallet", mallet, new Vector3(0.32f, -0.45f, 0f), -0.45f, 3, Vector3.one);

            // Stage 1 (1/3): First timber hut frame (Yellow House3) + logs + mallet
            GameObject s1 = new GameObject("Stage1_Frame");
            s1.transform.SetParent(go.transform, false);
            AddChildSprite(s1.transform, "HutStage1", stage1House, Vector3.zero, -1.05f, 0, Vector3.one, new Color(0.86f, 0.84f, 0.80f, 1f));
            AddChildSprite(s1.transform, "PileLog1", woodLog, new Vector3(-0.85f, -0.95f, 0f), -1.05f, 4, Vector3.one);
            AddChildSprite(s1.transform, "PileMallet", mallet, new Vector3( 0.82f, -0.92f, 0f), -1.05f, 4, Vector3.one);
            s1.SetActive(false);

            // Stage 2 (2/3): Expanded hut (Yellow House2) + finishing log
            GameObject s2 = new GameObject("Stage2_Roof");
            s2.transform.SetParent(go.transform, false);
            AddChildSprite(s2.transform, "HutStage2", stage2House, Vector3.zero, -1.05f, 0, Vector3.one);
            AddChildSprite(s2.transform, "PileLog2", woodLog, new Vector3( 0.82f, -0.95f, 0f), -1.05f, 4, Vector3.one);
            s2.SetActive(false);

            // Stage 3 (3/3): Completed Worker Hut (Yellow House1)
            GameObject s3 = new GameObject("Stage3_Complete");
            s3.transform.SetParent(go.transform, false);
            AddChildSprite(s3.transform, "HutComplete", stage3House, Vector3.zero, -1.05f, 0, Vector3.one);
            s3.SetActive(false);

            site.stage0Visual = s0;
            site.stage1Visual = s1;
            site.stage2Visual = s2;
            site.stage3Visual = s3;

            return SaveAsPrefab(go, $"{PrefabDir}/ConstructionSite.prefab");
        }

        private static GameObject BuildRockPrefab(string name, Sprite sprite, float radius)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = radius;
            col.offset = new Vector2(0f, -0.05f);

            VillageYSort ys = go.AddComponent<VillageYSort>();
            ys.isDynamic = false;
            ys.sortOffsetY = -0.15f;

            return SaveAsPrefab(go, $"{PrefabDir}/{name}.prefab");
        }

        private static GameObject BuildAnimatedDecorPrefab(string name, Sprite[] frames, float fps, float sortOffsetY, bool fixedWaterLayer)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            if (frames != null && frames.Length > 0) sr.sprite = frames[0];
            SpriteFrameAnimator anim = go.AddComponent<SpriteFrameAnimator>();
            anim.defaultFrames = frames;
            anim.fps = fps;
            anim.loopDefault = true;

            if (!fixedWaterLayer)
            {
                VillageYSort ys = go.AddComponent<VillageYSort>();
                ys.isDynamic = false;
                ys.sortOffsetY = sortOffsetY;
            }
            return SaveAsPrefab(go, $"{PrefabDir}/{name}.prefab");
        }

        private static void AddChildSprite(Transform parent, string name, Sprite sp, Vector3 localPos, float sortOffsetY, int bias, Vector3 scale, Color? tint = null)
        {
            GameObject c = new GameObject(name);
            c.transform.SetParent(parent, false);
            c.transform.localPosition = localPos;
            c.transform.localScale = scale;
            SpriteRenderer sr = c.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            if (tint.HasValue) sr.color = tint.Value;
            VillageYSort ys = c.AddComponent<VillageYSort>();
            ys.isDynamic = false;
            ys.sortOffsetY = sortOffsetY - localPos.y;
            ys.orderBias = bias;
        }

        private static GameObject SaveAsPrefab(GameObject tempGo, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tempGo, path);
            UnityEngine.Object.DestroyImmediate(tempGo);
            return prefab;
        }

        private static void InstantiatePrefabAt(GameObject prefab, Transform parent, Vector3 pos, int fixedSortOrder)
        {
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent);
            inst.transform.position = pos;
            SpriteRenderer sr = inst.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = fixedSortOrder;
        }

        // === TILE & SPRITE SLICING HELPERS ===
        private static Tile CreateOrUpdateTile(string name, Sprite sprite, Tile.ColliderType colType)
        {
            string path = $"{TileDir}/{name}.asset";
            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, path);
            }
            tile.sprite = sprite;
            tile.color = Color.white;
            tile.colliderType = colType;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        private static Sprite ConfigureSingleSprite(string assetPath)
        {
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null)
            {
                Debug.LogWarning($"[TestWioska] Brak tekstury: {assetPath}");
                return null;
            }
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
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null)
            {
                Debug.LogWarning($"[TestWioska] Brak arkusza: {assetPath}");
                return Array.Empty<Sprite>();
            }

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.spritePixelsPerUnit = PPU;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();

            // Read actual pixel dimensions of source texture
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            int texW = tex.width;
            int texH = tex.height;
            int cols = texW / cellW;
            int rows = texH / cellH;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(imp);
            dataProvider.InitSpriteEditorDataProvider();

            List<SpriteRect> rects = new List<SpriteRect>(cols * rows);
            int idx = 0;
            // Top-to-bottom, left-to-right ordering so index 0 is top-left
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

            Sprite[] loaded = AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>()
                .OrderBy(s => s.name, StringComparer.Ordinal)
                .ToArray();
            return loaded;
        }

        private static Sprite GetGridSprite(Sprite[] orderedTopToBottom, int cols, int rows, int col, int rowFromTop)
        {
            int idx = rowFromTop * cols + col;
            if (orderedTopToBottom == null || idx < 0 || idx >= orderedTopToBottom.Length) return null;
            return orderedTopToBottom[idx];
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }
    }
}
#endif
