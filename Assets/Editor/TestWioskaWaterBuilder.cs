#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Point 1 (Woda):
    /// - Animated slow Slavic waves + campfire water shimmer via Warownia/URP2D/SlavicWater shader
    /// - Dark wavy reflections of shoreline trees + warm flickering campfire water reflection streaks
    /// - Wide, wispy low-lying shoreline mist hugging water edges
    /// - Irregular organic coastline with mossy-mud bank overhangs (hiding cyan grid rims) & swaying reeds (Trzcina)
    /// All assets saved under Assets/ArtWarownia/. Tiny Swords originals & gameplay mechanics untouched.
    /// </summary>
    public static class TestWioskaWaterBuilder
    {
        private const string MatDir = "Assets/ArtWarownia/Materials";
        private const string WaterDir = "Assets/ArtWarownia/Water";
        private const string VfxDir = "Assets/ArtWarownia/VFX";
        private const string TileDir = "Assets/Tiles/TestWioska";
        private const string PackRoot = "Assets/Tiny Swords (Free Pack)/Tiny Swords (Free Pack)";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";

        [MenuItem("Warownia Cechu/TestWioska — Punkt 1: Woda, Odbicia i Trzcina")]
        public static void ApplyWaterMenu()
        {
            ApplyPoint1Water(true);
        }

        public static void ApplyPoint1Water(bool showDialog = false)
        {
            // 1. Configure pixel-art sprites & wide wispy fog texture under Assets/ArtWarownia/Water/
            Sprite[] reedSprites = {
                ConfigurePixelSprite($"{WaterDir}/reed_1.png"),
                ConfigurePixelSprite($"{WaterDir}/reed_2.png"),
                ConfigurePixelSprite($"{WaterDir}/reed_3.png")
            };
            Sprite bankEdgeSp = ConfigurePixelSprite($"{WaterDir}/shore_bank_edge.png");
            Sprite bankCornerSp = ConfigurePixelSprite($"{WaterDir}/shore_bank_corner.png");
            Texture2D shoreFogTex = ConfigureSoftTexture($"{WaterDir}/tex_shore_fog.png");

            // 2. Create / update materials under Assets/ArtWarownia/Materials/
            Material waterMat = EnsureWaterMaterial();
            Material reflectionMat = EnsureReflectionMaterial("Mat_Warownia_WaterReflection.mat", new Color(0.02f, 0.05f, 0.08f, 0.68f), 1.35f, 11.5f, 0.011f, 0.0f);
            Material fireReflMat = EnsureReflectionMaterial("Mat_Warownia_FireReflection.mat", new Color(0.95f, 0.42f, 0.10f, 0.44f), 2.1f, 13.5f, 0.032f, 1.0f);
            Material shoreMistMat = EnsureShoreMistMaterial(shoreFogTex);
            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_Warownia_SpriteLit.mat");

            // 3. Open TestWioska.unity
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // 4. Carve organic irregular shoreline (keeping all 10 trees, buildings, rocks, campfire & hero safely on land!)
            Tilemap groundTm = GameObject.Find("GroundTilemap")?.GetComponent<Tilemap>();
            Tilemap waterTm = GameObject.Find("WaterTilemap")?.GetComponent<Tilemap>();
            if (groundTm != null && waterTm != null)
            {
                BuildIrregularCoastline(groundTm, waterTm);

                TilemapRenderer wtr = waterTm.GetComponent<TilemapRenderer>();
                if (wtr != null) wtr.sharedMaterial = waterMat;
                waterTm.color = Color.white;
            }

            // 5. Rebuild WaterDecor cleanly
            GameObject waterDecor = GameObject.Find("WaterDecor");
            if (waterDecor == null) waterDecor = new GameObject("WaterDecor");

            for (int i = waterDecor.transform.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.DestroyImmediate(waterDecor.transform.GetChild(i).gameObject);
            }

            if (groundTm != null)
            {
                BuildShoreBanksShadowsAndReeds(waterDecor.transform, groundTm, reedSprites, bankEdgeSp, bankCornerSp, spriteLitMat);
                BuildWaterRocks(waterDecor.transform, spriteLitMat);
                BuildTreeAndFireReflections(waterDecor.transform, groundTm, reflectionMat, fireReflMat);
                BuildShorelineMist(waterDecor.transform, shoreMistMat);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Punkt 1 (fale, ciemne odbicia drzew, refleksy ogniska, smugi mgly przy brzegu, organiczny brzeg z trzcina)!");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska — Punkt 1 (Woda) Gotowy!",
                    "Dodano animowane fale, ciemne odbicia drzew i ogniska, mgłę przy brzegu oraz nieregularną linię brzegową z trzciną.",
                    "OK"
                );
            }
        }

        private static void BuildIrregularCoastline(Tilemap groundTm, Tilemap waterTm)
        {
            Tile waterTile = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/WaterTile.asset");
            Tile grassTL = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_TL.asset");
            Tile grassT  = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_T.asset");
            Tile grassTR = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_TR.asset");
            Tile grassL  = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_L.asset");
            Tile grassC  = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_C.asset");
            Tile grassR  = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_R.asset");
            Tile grassBL = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_BL.asset");
            Tile grassB  = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_B.asset");
            Tile grassBR = AssetDatabase.LoadAssetAtPath<Tile>($"{TileDir}/Grass_BR.asset");

            Func<int, int, bool> isLand = (x, y) =>
            {
                if (x < -12 || x > 11 || y < -6 || y > 5) return false;

                // Irregular NW inlet
                if (x == -12 && y >= 4) return false;
                if (x <= -11 && y == 5) return false;
                if (x == -12 && y == -1) return false;

                // Irregular SW cove
                if (x == -12 && y <= -5) return false;
                if (x <= -10 && y == -6) return false;

                // Northern coves
                if (y == 5 && (x >= -5 && x <= -3)) return false;
                if (y == 5 && (x >= 4 && x <= 6)) return false;
                if (y == 5 && x >= 10) return false;

                // Eastern shoreline & scenic SE bay
                if (x == 11 && y >= 4) return false;
                if (x == 11 && y == 0) return false;
                if (x >= 7 && y <= -3) return false;
                if (x >= 6 && y <= -5) return false;
                if (x == 5 && y == -6) return false;

                // Southern inlet directly south of campfire!
                if (y == -6 && (x >= -1 && x <= 0)) return false;

                return true;
            };

            groundTm.ClearAllTiles();
            waterTm.ClearAllTiles();

            for (int y = -10; y <= 9; y++)
            {
                for (int x = -17; x <= 16; x++)
                {
                    Vector3Int cell = new Vector3Int(x, y, 0);
                    if (!isLand(x, y))
                    {
                        waterTm.SetTile(cell, waterTile);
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

                        groundTm.SetTile(cell, chosen);
                    }
                }
            }
        }

        private static void BuildShoreBanksShadowsAndReeds(Transform parent, Tilemap groundTm, Sprite[] reedSprites, Sprite bankEdgeSp, Sprite bankCornerSp, Material spriteLitMat)
        {
            Sprite shadowSp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PackRoot}/Terrain/Tileset/Shadow.png");
            GameObject shadowRoot = new GameObject("ShoreShadows");
            shadowRoot.transform.SetParent(parent, false);
            GameObject banksRoot = new GameObject("ShoreBanks");
            banksRoot.transform.SetParent(parent, false);
            GameObject reedsRoot = new GameObject("ShoreReeds");
            reedsRoot.transform.SetParent(parent, false);

            System.Random rng = new System.Random(4217);
            BoundsInt bounds = groundTm.cellBounds;

            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                for (int x = bounds.xMin; x < bounds.xMax; x++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    if (!groundTm.HasTile(pos)) continue;

                    bool nWater = !groundTm.HasTile(new Vector3Int(x, y + 1, 0));
                    bool sWater = !groundTm.HasTile(new Vector3Int(x, y - 1, 0));
                    bool eWater = !groundTm.HasTile(new Vector3Int(x + 1, y, 0));
                    bool wWater = !groundTm.HasTile(new Vector3Int(x - 1, y, 0));

                    bool neWater = !groundTm.HasTile(new Vector3Int(x + 1, y + 1, 0));
                    bool nwWater = !groundTm.HasTile(new Vector3Int(x - 1, y + 1, 0));
                    bool seWater = !groundTm.HasTile(new Vector3Int(x + 1, y - 1, 0));
                    bool swWater = !groundTm.HasTile(new Vector3Int(x - 1, y - 1, 0));

                    bool isInnerCorner = (!nWater && !eWater && neWater) || (!nWater && !wWater && nwWater) ||
                                         (!sWater && !eWater && seWater) || (!sWater && !wWater && swWater);

                    if (!nWater && !sWater && !eWater && !wWater && !isInnerCorner) continue;

                    // 1. Dark shoreline shadow tucked directly beneath the grass bank over the water
                    if (shadowSp != null && (sWater || eWater || wWater || nWater))
                    {
                        GameObject sGo = new GameObject($"ShoreShadow_{x}_{y}");
                        sGo.transform.SetParent(shadowRoot.transform, false);
                        float ox = eWater ? 0.34f : (wWater ? -0.34f : 0f);
                        float oy = sWater ? -0.36f : (nWater ? 0.30f : 0f);
                        sGo.transform.position = new Vector3(x + 0.5f + ox, y + 0.5f + oy, 0f);
                        sGo.transform.localScale = new Vector3(0.95f, 0.58f, 1f);
                        SpriteRenderer ssr = sGo.AddComponent<SpriteRenderer>();
                        ssr.sprite = shadowSp;
                        ssr.sharedMaterial = spriteLitMat;
                        ssr.color = new Color(0.03f, 0.06f, 0.09f, 0.65f);
                        ssr.sortingOrder = -15;
                    }

                    // 2. Mossy-mud bank overhangs masking the pale cyan Tiny Swords tile borders & softening 90-degree cuts!
                    if (bankEdgeSp != null)
                    {
                        Color bankTint = new Color(0.84f, 0.86f, 0.74f, 0.96f);
                        if (sWater) SpawnBankPatch(banksRoot.transform, $"BankS_{x}_{y}", bankEdgeSp, new Vector3(x + 0.5f, y + 0.04f, 0f), 0f, new Vector3(1.18f, 0.92f, 1f), bankTint, spriteLitMat, -9);
                        if (nWater) SpawnBankPatch(banksRoot.transform, $"BankN_{x}_{y}", bankEdgeSp, new Vector3(x + 0.5f, y + 0.96f, 0f), 180f, new Vector3(1.18f, 0.85f, 1f), bankTint, spriteLitMat, -9);
                        if (eWater) SpawnBankPatch(banksRoot.transform, $"BankE_{x}_{y}", bankEdgeSp, new Vector3(x + 0.96f, y + 0.5f, 0f), 90f, new Vector3(1.18f, 0.90f, 1f), bankTint, spriteLitMat, -9);
                        if (wWater) SpawnBankPatch(banksRoot.transform, $"BankW_{x}_{y}", bankEdgeSp, new Vector3(x + 0.04f, y + 0.5f, 0f), -90f, new Vector3(1.18f, 0.90f, 1f), bankTint, spriteLitMat, -9);
                    }

                    // Rounded mossy-mud corner caps on inner & outer corners to visually dissolve grid staircases
                    if (bankCornerSp != null)
                    {
                        Color cTint = new Color(0.84f, 0.86f, 0.74f, 0.98f);
                        if (!sWater && !eWater && seWater) SpawnBankPatch(banksRoot.transform, $"BankIC_SE_{x}_{y}", bankCornerSp, new Vector3(x + 1.02f, y - 0.02f, 0f), 0f, new Vector3(0.86f, 0.78f, 1f), cTint, spriteLitMat, -8);
                        if (!sWater && !wWater && swWater) SpawnBankPatch(banksRoot.transform, $"BankIC_SW_{x}_{y}", bankCornerSp, new Vector3(x - 0.02f, y - 0.02f, 0f), 0f, new Vector3(0.86f, 0.78f, 1f), cTint, spriteLitMat, -8);
                        if (!nWater && !eWater && neWater) SpawnBankPatch(banksRoot.transform, $"BankIC_NE_{x}_{y}", bankCornerSp, new Vector3(x + 1.02f, y + 1.02f, 0f), 0f, new Vector3(0.86f, 0.78f, 1f), cTint, spriteLitMat, -8);
                        if (!nWater && !wWater && nwWater) SpawnBankPatch(banksRoot.transform, $"BankIC_NW_{x}_{y}", bankCornerSp, new Vector3(x - 0.02f, y + 1.02f, 0f), 0f, new Vector3(0.86f, 0.78f, 1f), cTint, spriteLitMat, -8);

                        if ((sWater && eWater) || (sWater && wWater) || (nWater && eWater) || (nWater && wWater))
                        {
                            float cx = x + (eWater ? 0.85f : 0.15f);
                            float cy = y + (nWater ? 0.85f : 0.15f);
                            SpawnBankPatch(banksRoot.transform, $"BankOC_{x}_{y}", bankCornerSp, new Vector3(cx, cy, 0f), 0f, new Vector3(0.75f, 0.68f, 1f), cTint, spriteLitMat, -8);
                        }
                    }

                    // 3. Lush swaying Slavic reeds & cattails hugging edges & hiding inner corners!
                    bool isCorner = isInnerCorner || ((nWater || sWater) && (eWater || wWater));
                    double chance = isCorner ? 0.92 : 0.58;
                    if ((x >= 5 && y <= -2) || (y == -6 && x >= -3 && x <= 4)) chance = Math.Max(chance, 0.82);
                    if (rng.NextDouble() >= chance || reedSprites == null || reedSprites.Length == 0) continue;

                    int clumpCount = isCorner ? 2 : 1;
                    for (int k = 0; k < clumpCount; k++)
                    {
                        float rx = x + 0.5f + (float)(rng.NextDouble() - 0.5) * 0.45f;
                        float ry = y + 0.5f + (float)(rng.NextDouble() - 0.5) * 0.35f;
                        if (sWater) ry = y + 0.04f + (float)rng.NextDouble() * 0.24f;
                        else if (nWater) ry = y + 0.80f + (float)rng.NextDouble() * 0.18f;
                        if (eWater) rx = x + 0.82f + (float)rng.NextDouble() * 0.22f;
                        else if (wWater) rx = x - 0.02f + (float)rng.NextDouble() * 0.22f;

                        if (isInnerCorner && !sWater && !nWater && !eWater && !wWater)
                        {
                            rx = x + (seWater || neWater ? 0.95f : 0.05f) + (float)(rng.NextDouble() - 0.5) * 0.25f;
                            ry = y + (seWater || swWater ? 0.05f : 0.95f) + (float)(rng.NextDouble() - 0.5) * 0.25f;
                        }

                        Sprite chosenReed = reedSprites[rng.Next(reedSprites.Length)];
                        if (chosenReed == null) continue;

                        GameObject rGo = new GameObject($"Reed_{x}_{y}_{k}");
                        rGo.transform.SetParent(reedsRoot.transform, false);
                        rGo.transform.position = new Vector3(rx, ry, 0f);
                        float sc = (isCorner ? 1.00f : 0.88f) + (float)rng.NextDouble() * 0.36f;
                        rGo.transform.localScale = new Vector3(rng.Next(2) == 0 ? sc : -sc, sc, 1f);

                        SpriteRenderer rsr = rGo.AddComponent<SpriteRenderer>();
                        rsr.sprite = chosenReed;
                        rsr.sharedMaterial = spriteLitMat;
                        rsr.color = new Color(0.86f, 0.84f, 0.74f, 0.98f);

                        VillageYSort ys = rGo.AddComponent<VillageYSort>();
                        ys.isDynamic = false;
                        ys.sortOffsetY = -0.38f;
                        ys.Apply();

                        ShoreReedSway sway = rGo.AddComponent<ShoreReedSway>();
                        sway.swayAngle = 2.8f + (float)rng.NextDouble() * 2.2f;
                        sway.swaySpeed = 1.05f + (float)rng.NextDouble() * 0.60f;
                    }
                }
            }
        }

        private static void SpawnBankPatch(Transform parent, string name, Sprite sp, Vector3 pos, float rotZ, Vector3 scale, Color col, Material mat, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, 0f, rotZ);
            go.transform.localScale = scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sharedMaterial = mat;
            sr.color = col;
            sr.sortingOrder = sortingOrder;
        }

        private static void BuildWaterRocks(Transform parent, Material spriteLitMat)
        {
            GameObject waterRockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TestWioska/WaterRock1.prefab");
            if (waterRockPrefab == null) return;

            GameObject wrRoot = new GameObject("WaterRocks");
            wrRoot.transform.SetParent(parent, false);
            Vector3[] positions = {
                new Vector3( 8.8f, -4.4f, 0f),
                new Vector3(11.1f, -5.3f, 0f),
                new Vector3( 7.2f, -6.5f, 0f),
                new Vector3(-13.6f, 2.1f, 0f),
                new Vector3(-12.8f, -5.6f, 0f)
            };
            foreach (Vector3 p in positions)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(waterRockPrefab);
                inst.transform.SetParent(wrRoot.transform);
                inst.transform.position = p;
                SpriteRenderer sr = inst.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sharedMaterial = spriteLitMat;
                    sr.color = new Color(0.52f, 0.60f, 0.66f, 0.92f);
                    sr.sortingOrder = -14;
                }
            }
        }

        private static void BuildTreeAndFireReflections(Transform parent, Tilemap groundTm, Material reflectionMat, Material fireReflMat)
        {
            GameObject reflRoot = new GameObject("WaterReflections");
            reflRoot.transform.SetParent(parent, false);

            // 1. Deep dark wavy reflections of shoreline trees (sortingOrder = -16, rendered ONLY over water, clipped cleanly beneath GroundTilemap -10!)
            ChoppableTree[] trees = UnityEngine.Object.FindObjectsByType<ChoppableTree>(FindObjectsSortMode.None);
            foreach (ChoppableTree t in trees)
            {
                Sprite treeSp = (t.grownFrames != null && t.grownFrames.Length > 0) ? t.grownFrames[0] : t.GetComponent<SpriteRenderer>()?.sprite;
                if (treeSp == null) continue;

                Vector3 trunkBase = t.transform.position + new Vector3(0f, -1.35f, 0f);
                bool nearWater = false;
                for (int dy = -5; dy <= 1 && !nearWater; dy++)
                {
                    for (int dx = -2; dx <= 2 && !nearWater; dx++)
                    {
                        Vector3Int c = groundTm.WorldToCell(trunkBase + new Vector3(dx, dy, 0f));
                        if (!groundTm.HasTile(c)) nearWater = true;
                    }
                }
                if (!nearWater) continue;

                GameObject rGo = new GameObject($"TreeRefl_{t.name}");
                rGo.transform.SetParent(reflRoot.transform, false);
                // Slightly elongated oblique water reflection so pines near SE bay & south shore cast clear rippling silhouettes!
                rGo.transform.position = trunkBase + new Vector3(0f, -1.65f, 0f);
                rGo.transform.localScale = new Vector3(1.02f, -1.08f, 1f);

                SpriteRenderer sr = rGo.AddComponent<SpriteRenderer>();
                sr.sprite = treeSp;
                sr.sharedMaterial = reflectionMat;
                sr.color = Color.white;
                sr.sortingOrder = -16;
            }

            // 2. Warm shimmering Campfire reflections dancing across southern inlet & SE bay water!
            Sprite softGlow = AssetDatabase.LoadAssetAtPath<Sprite>($"{VfxDir}/tex_soft_ember.png");
            if (softGlow != null)
            {
                AddFireWaterStreak(reflRoot.transform, "FireRefl_SouthInlet_Core", new Vector3(0.0f, -6.45f, 0f), new Vector3(3.6f, 1.4f, 1f), new Color(1.0f, 0.56f, 0.16f, 0.58f), softGlow, fireReflMat);
                AddFireWaterStreak(reflRoot.transform, "FireRefl_SouthInlet_Tail", new Vector3(0.1f, -7.25f, 0f), new Vector3(2.4f, 1.1f, 1f), new Color(0.95f, 0.44f, 0.12f, 0.38f), softGlow, fireReflMat);

                AddFireWaterStreak(reflRoot.transform, "FireRefl_SEBay_Near", new Vector3(7.65f, -3.55f, 0f), new Vector3(3.8f, 1.5f, 1f), new Color(1.0f, 0.52f, 0.15f, 0.54f), softGlow, fireReflMat);
                AddFireWaterStreak(reflRoot.transform, "FireRefl_SEBay_Mid",  new Vector3(9.10f, -4.55f, 0f), new Vector3(3.1f, 1.2f, 1f), new Color(0.95f, 0.44f, 0.12f, 0.36f), softGlow, fireReflMat);

                AddFireWaterStreak(reflRoot.transform, "FireRefl_NorthInlet", new Vector3(-4.0f, 5.50f, 0f), new Vector3(2.8f, 1.0f, 1f), new Color(0.96f, 0.54f, 0.18f, 0.34f), softGlow, fireReflMat);
            }
        }

        private static void AddFireWaterStreak(Transform parent, string name, Vector3 pos, Vector3 scale, Color col, Sprite sp, Material mat)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sharedMaterial = mat;
            sr.color = col;
            sr.sortingOrder = -16;
        }

        private static void BuildShorelineMist(Transform parent, Material shoreMistMat)
        {
            if (shoreMistMat == null) return;
            GameObject mistRoot = new GameObject("ShorelineMist");
            mistRoot.transform.SetParent(parent, false);

            // Wide wispy ethereal coastal fog banks hugging the water edges (zero dot artifacts!)
            CreateShoreMistEmitter(mistRoot.transform, "Mist_SEBay",      new Vector3(9.4f, -4.4f, 0f),  new Vector3(5.5f, 3.6f, 0.1f), 1.6f, 7.2f, 3.2f, shoreMistMat);
            CreateShoreMistEmitter(mistRoot.transform, "Mist_SouthShore", new Vector3(-1.5f, -6.4f, 0f), new Vector3(17.0f, 1.8f, 0.1f), 2.2f, 7.6f, 3.0f, shoreMistMat);
            CreateShoreMistEmitter(mistRoot.transform, "Mist_WestShore",  new Vector3(-12.6f, 0.0f, 0f), new Vector3(2.2f, 10.5f, 0.1f), 1.6f, 6.2f, 3.4f, shoreMistMat);
            CreateShoreMistEmitter(mistRoot.transform, "Mist_NorthShore", new Vector3(0.0f, 5.6f, 0f),   new Vector3(18.0f, 1.8f, 0.1f), 1.8f, 7.4f, 2.8f, shoreMistMat);
        }

        private static void CreateShoreMistEmitter(Transform parent, string name, Vector3 pos, Vector3 boxScale, float rate, float sizeX, float sizeY, Material shoreMistMat)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(9f, 15f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(sizeX * 0.80f, sizeX * 1.25f);
            main.startSizeY = new ParticleSystem.MinMaxCurve(sizeY * 0.80f, sizeY * 1.25f);
            main.startSizeZ = new ParticleSystem.MinMaxCurve(1f, 1f);
            main.startColor = new Color(0.62f, 0.74f, 0.80f, 0.22f);
            main.maxParticles = 18;
            main.prewarm = true;

            var em = ps.emission;
            em.rateOverTime = rate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = boxScale;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(0.14f, 0.34f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.04f, 0.05f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(new Color(0.60f, 0.72f, 0.78f), 0f), new GradientColorKey(new Color(0.60f, 0.72f, 0.78f), 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.18f, 0.28f), new GradientAlphaKey(0.16f, 0.72f), new GradientAlphaKey(0f, 1f) }
            );
            col.color = g;

            var psr = ps.GetComponent<ParticleSystemRenderer>();
            psr.sharedMaterial = shoreMistMat;
            psr.sortingOrder = 7600;
        }

        private static Material EnsureWaterMaterial()
        {
            string path = $"{MatDir}/Mat_Warownia_SlavicWater.mat";
            Shader sh = Shader.Find("Warownia/URP2D/SlavicWater");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;

            mat.SetColor("_DeepColor", new Color(0.06f, 0.11f, 0.16f, 1f));
            mat.SetColor("_ShallowColor", new Color(0.18f, 0.28f, 0.35f, 1f));
            mat.SetColor("_HighlightColor", new Color(0.38f, 0.50f, 0.58f, 1f));
            mat.SetFloat("_WaveSpeed", 0.48f);
            mat.SetFloat("_WaveScale", 1.75f);
            mat.SetVector("_CampfirePos", new Vector4(0.4f, 0.55f, 0f, 0f));
            mat.SetColor("_CampfireColor", new Color(1.0f, 0.52f, 0.16f, 1f));
            mat.SetFloat("_CampfireStrength", 0.72f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material EnsureReflectionMaterial(string fileName, Color tint, float speed, float freq, float amp, float isFire)
        {
            string path = $"{MatDir}/{fileName}";
            Shader sh = Shader.Find("Warownia/URP2D/WaterReflection");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;

            mat.SetColor("_Color", tint);
            mat.SetFloat("_WaveSpeed", speed);
            mat.SetFloat("_WaveFreq", freq);
            mat.SetFloat("_WaveAmp", amp);
            mat.SetFloat("_IsFire", isFire);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material EnsureShoreMistMaterial(Texture2D fogTex)
        {
            string path = $"{MatDir}/Mat_Warownia_ShoreMist.mat";
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;

            mat.SetTexture("_BaseMap", fogTex);
            mat.SetTexture("_MainTex", fogTex);
            mat.SetFloat("_Surface", 1f); // Transparent
            mat.SetFloat("_Blend", 0f);   // Alpha
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Sprite ConfigurePixelSprite(string assetPath)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return null;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 64f;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Texture2D ConfigureSoftTexture(string assetPath)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Default;
                imp.alphaIsTransparency = true;
                imp.filterMode = FilterMode.Bilinear;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }
    }
}
#endif
