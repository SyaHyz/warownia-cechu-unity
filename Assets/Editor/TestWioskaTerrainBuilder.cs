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
    /// Point 2 (Teren):
    /// - 3 distinct Slavic grass shades (dark forest moss, muted meadow olive, dry ochre glade) + organic transition patches
    /// - Winding beaten dirt footpaths connecting Campfire <-> Storage Building & Campfire <-> House / Construction Site
    /// - Wet dark Slavic mud patches & shallow puddles along worn paths and damp shores
    /// - Wind-swaying tall wild grass tufts (Y-sorted) & scattered pebble clusters
    /// All assets under Assets/ArtWarownia/Terrain/. Tiny Swords originals, Point 1 water & gameplay mechanics untouched.
    /// </summary>
    public static class TestWioskaTerrainBuilder
    {
        private const string MatDir = "Assets/ArtWarownia/Materials";
        private const string TerrainDir = "Assets/ArtWarownia/Terrain";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";

        [MenuItem("Warownia Cechu/TestWioska — Punkt 2: Teren, Sciezki, Bloto i Trawa")]
        public static void ApplyTerrainMenu()
        {
            ApplyPoint2Terrain(true);
        }

        public static void ApplyPoint2Terrain(bool showDialog = false)
        {
            // 1. Configure Point-filtered Uncompressed 64 PPU sprites under Assets/ArtWarownia/Terrain/
            Sprite mossPatchSp  = ConfigurePixelSprite($"{TerrainDir}/grass_patch_moss.png");
            Sprite ochrePatchSp = ConfigurePixelSprite($"{TerrainDir}/grass_patch_ochre.png");
            Sprite[] dirtSprites = {
                ConfigurePixelSprite($"{TerrainDir}/path_dirt_1.png"),
                ConfigurePixelSprite($"{TerrainDir}/path_dirt_2.png"),
                ConfigurePixelSprite($"{TerrainDir}/path_dirt_3.png")
            };
            Sprite[] mudSprites = {
                ConfigurePixelSprite($"{TerrainDir}/mud_puddle_1.png"),
                ConfigurePixelSprite($"{TerrainDir}/mud_puddle_2.png")
            };
            Sprite[] tallGrassSprites = {
                ConfigurePixelSprite($"{TerrainDir}/tall_grass_1.png"),
                ConfigurePixelSprite($"{TerrainDir}/tall_grass_2.png"),
                ConfigurePixelSprite($"{TerrainDir}/tall_grass_3.png")
            };
            Sprite[] pebbleSprites = {
                ConfigurePixelSprite($"{TerrainDir}/pebbles_1.png"),
                ConfigurePixelSprite($"{TerrainDir}/pebbles_2.png"),
                ConfigurePixelSprite($"{TerrainDir}/pebbles_3.png"),
                ConfigurePixelSprite($"{TerrainDir}/pebbles_4.png")
            };

            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_Warownia_SpriteLit.mat");

            // 2. Open TestWioska.unity
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Tilemap groundTm = GameObject.Find("GroundTilemap")?.GetComponent<Tilemap>();
            if (groundTm == null)
            {
                Debug.LogError("[Warownia Cechu] Nie znaleziono GroundTilemap w TestWioska!");
                return;
            }

            // 3. Apply 3 organic Slavic grass shades on GroundTilemap (preserving dark mossy woods, meadow olive, dry ochre center)
            ApplyThreeShadeGrass(groundTm);

            // 4. Rebuild TerrainDecor cleanly (idempotent)
            GameObject terrainDecor = GameObject.Find("TerrainDecor");
            if (terrainDecor == null) terrainDecor = new GameObject("TerrainDecor");
            for (int i = terrainDecor.transform.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.DestroyImmediate(terrainDecor.transform.GetChild(i).gameObject);
            }

            // Collect key landmark positions so paths, grass & pebbles respect trees/buildings/rocks!
            List<Vector2> pathSamples = new List<Vector2>();
            BuildGrassShadePatches(terrainDecor.transform, groundTm, mossPatchSp, ochrePatchSp, spriteLitMat);
            BuildPaths(terrainDecor.transform, dirtSprites, spriteLitMat, pathSamples);
            BuildMudPatches(terrainDecor.transform, mudSprites, spriteLitMat);
            BuildPebbles(terrainDecor.transform, groundTm, pebbleSprites, spriteLitMat, pathSamples);
            BuildTallGrass(terrainDecor.transform, groundTm, tallGrassSprites, spriteLitMat, pathSamples);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Punkt 2 (3 odcienie trawy, sciezki od ogniska do domu i magazynu, bloto, kepy wysokiej trawy i kamyki)!");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska — Punkt 2 (Teren) Gotowy!",
                    "Dodano 3 odcienie trawy, ścieżki od ogniska do magazynu i domu, błoto, kępy wysokiej trawy oraz kamyki.",
                    "OK"
                );
            }
        }

        private static void ApplyThreeShadeGrass(Tilemap groundTm)
        {
            // Keep overall GroundTilemap base color neutral-warm so per-cell 3-shade palette pops clearly!
            groundTm.color = new Color(0.84f, 0.85f, 0.72f, 1f);

            // 3 distinct Slavic grass shades:
            Color shadeDarkMoss = new Color(0.68f, 0.78f, 0.64f, 1f); // deep damp forest moss under trees & near shores
            Color shadeMeadow   = new Color(0.86f, 0.90f, 0.76f, 1f); // base muted Slavic meadow green
            Color shadeDryOchre = new Color(1.00f, 0.92f, 0.68f, 1f); // dry sun-bleached ochre grass in central clearing

            ChoppableTree[] trees = UnityEngine.Object.FindObjectsByType<ChoppableTree>();
            BoundsInt bounds = groundTm.cellBounds;

            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                for (int x = bounds.xMin; x < bounds.xMax; x++)
                {
                    Vector3Int cell = new Vector3Int(x, y, 0);
                    if (!groundTm.HasTile(cell)) continue;

                    Vector2 wp = new Vector2(x + 0.5f, y + 0.5f);

                    // Check proximity to trees or water shoreline (damp mossy shade)
                    float minTreeDist = 99f;
                    foreach (ChoppableTree t in trees)
                    {
                        float d = Vector2.Distance(wp, new Vector2(t.transform.position.x, t.transform.position.y - 0.8f));
                        if (d < minTreeDist) minTreeDist = d;
                    }

                    bool nearWater = !groundTm.HasTile(new Vector3Int(x + 1, y, 0)) ||
                                     !groundTm.HasTile(new Vector3Int(x - 1, y, 0)) ||
                                     !groundTm.HasTile(new Vector3Int(x, y + 1, 0)) ||
                                     !groundTm.HasTile(new Vector3Int(x, y - 1, 0));

                    // Organic wave noise across the clearing
                    float n = Mathf.Sin(x * 0.42f + 0.7f) * Mathf.Cos(y * 0.48f - 0.5f) * 0.5f +
                              Mathf.Sin((x - y) * 0.31f) * 0.5f;

                    float distToCenter = Vector2.Distance(wp, new Vector2(0.3f, 0.4f));

                    Color chosen;
                    if (minTreeDist < 2.25f || nearWater || n < -0.35f)
                    {
                        chosen = shadeDarkMoss;
                    }
                    else if ((distToCenter < 4.8f && n > -0.15f) || n > 0.32f)
                    {
                        chosen = shadeDryOchre;
                    }
                    else
                    {
                        chosen = shadeMeadow;
                    }

                    groundTm.SetTileFlags(cell, TileFlags.None);
                    groundTm.SetColor(cell, chosen);
                }
            }
        }

        private static void BuildGrassShadePatches(Transform parent, Tilemap groundTm, Sprite mossSp, Sprite ochreSp, Material mat)
        {
            GameObject root = new GameObject("GrassShadePatches");
            root.transform.SetParent(parent, false);
            System.Random rng = new System.Random(7103);

            // Organic mossy patches tucked beneath pines & damp borders to feather transitions between grass shades
            ChoppableTree[] trees = UnityEngine.Object.FindObjectsByType<ChoppableTree>();
            if (mossSp != null)
            {
                foreach (ChoppableTree t in trees)
                {
                    Vector3 basePos = t.transform.position + new Vector3((float)(rng.NextDouble() - 0.5) * 0.6f, -1.25f, 0f);
                    SpawnDecal(root.transform, $"MossUnder_{t.name}", mossSp, basePos,
                        (float)(rng.NextDouble() - 0.5) * 24f,
                        new Vector3(1.55f + (float)rng.NextDouble() * 0.5f, 1.35f + (float)rng.NextDouble() * 0.4f, 1f),
                        new Color(0.86f, 0.90f, 0.80f, 0.76f), mat, -9);
                }

                Vector2[] extraMoss = {
                    new Vector2(-7.8f, -1.8f), new Vector2(-4.8f, -3.5f), new Vector2(3.6f, -3.8f),
                    new Vector2(7.0f, 0.5f),   new Vector2(-2.2f, 3.6f),  new Vector2(2.0f, 3.8f),
                    new Vector2(-8.8f, 1.6f),  new Vector2(6.0f, 3.2f)
                };
                for (int i = 0; i < extraMoss.Length; i++)
                {
                    SpawnDecal(root.transform, $"MossGlade_{i}", mossSp, extraMoss[i],
                        (float)(rng.NextDouble() - 0.5) * 35f,
                        new Vector3(1.6f + (float)rng.NextDouble() * 0.6f, 1.3f + (float)rng.NextDouble() * 0.5f, 1f),
                        new Color(0.84f, 0.88f, 0.78f, 0.68f), mat, -9);
                }
            }

            // Dry sun-worn ochre grass patches in central clearing & along path verges
            if (ochreSp != null)
            {
                Vector2[] ochreSpots = {
                    new Vector2(-1.8f, -0.4f), new Vector2(2.6f, -0.8f), new Vector2(-0.5f, -2.5f),
                    new Vector2(1.4f, 2.1f),   new Vector2(-5.8f, -0.6f), new Vector2(6.2f, 1.8f),
                    new Vector2(-3.2f, -2.2f), new Vector2(3.8f, -2.1f), new Vector2(0.8f, -3.9f),
                    new Vector2(-2.4f, 1.9f)
                };
                for (int i = 0; i < ochreSpots.Length; i++)
                {
                    SpawnDecal(root.transform, $"OchreGlade_{i}", ochreSp, ochreSpots[i],
                        (float)(rng.NextDouble() - 0.5) * 30f,
                        new Vector3(1.55f + (float)rng.NextDouble() * 0.65f, 1.25f + (float)rng.NextDouble() * 0.45f, 1f),
                        new Color(0.96f, 0.90f, 0.72f, 0.68f), mat, -9);
                }
            }
        }

        private static void BuildPaths(Transform parent, Sprite[] dirtSprites, Material mat, List<Vector2> outSamples)
        {
            if (dirtSprites == null || dirtSprites.Length == 0) return;

            GameObject root = new GameObject("DirtPaths");
            root.transform.SetParent(parent, false);
            System.Random rng = new System.Random(2026);

            // 1. Beaten-earth hearth clearing ring around VillageCampfire (0.40, 0.55)
            Vector2 campfire = new Vector2(0.40f, 0.55f);
            SpawnDecal(root.transform, "Hearth_Center", dirtSprites[1], campfire, 0f, new Vector3(1.95f, 1.55f, 1f), new Color(0.86f, 0.80f, 0.68f, 0.94f), mat, -8);
            SpawnDecal(root.transform, "Hearth_RingA",  dirtSprites[0], campfire + new Vector2(-0.65f, -0.15f), 12f, new Vector3(1.35f, 1.15f, 1f), new Color(0.84f, 0.78f, 0.66f, 0.88f), mat, -8);
            SpawnDecal(root.transform, "Hearth_RingB",  dirtSprites[2], campfire + new Vector2(0.68f, -0.10f), -10f, new Vector3(1.35f, 1.15f, 1f), new Color(0.84f, 0.78f, 0.66f, 0.88f), mat, -8);
            outSamples.Add(campfire);

            // 2. Winding footpath: Campfire (0.40, 0.55) -> Storage Building front doorway (-4.20, 0.82)
            Vector2[] toStorage = {
                new Vector2( 0.25f,  0.45f),
                new Vector2(-0.85f,  0.22f),
                new Vector2(-2.15f,  0.18f),
                new Vector2(-3.35f,  0.35f),
                new Vector2(-4.20f,  0.78f)
            };
            StampPathCurve(root.transform, "Path_ToStorage", toStorage, 18, 1.12f, dirtSprites, mat, rng, outSamples);

            // Small beaten apron right in front of Storage door
            SpawnDecal(root.transform, "Storage_Apron", dirtSprites[0], new Vector2(-4.20f, 0.82f), 4f, new Vector3(1.55f, 1.15f, 1f), new Color(0.85f, 0.78f, 0.66f, 0.94f), mat, -7);

            // 3. Winding footpath: Campfire (0.40, 0.55) -> Construction Site / House (4.50, 1.05)
            Vector2[] toHouse = {
                new Vector2( 0.65f,  0.50f),
                new Vector2( 1.75f,  0.35f),
                new Vector2( 2.95f,  0.38f),
                new Vector2( 3.95f,  0.62f),
                new Vector2( 4.55f,  1.05f)
            };
            StampPathCurve(root.transform, "Path_ToHouse", toHouse, 18, 1.10f, dirtSprites, mat, rng, outSamples);

            // Beaten work yard around Construction Site / House
            SpawnDecal(root.transform, "House_YardA", dirtSprites[1], new Vector2(4.55f, 1.15f), -6f, new Vector3(1.85f, 1.35f, 1f), new Color(0.84f, 0.77f, 0.65f, 0.92f), mat, -8);
            SpawnDecal(root.transform, "House_YardB", dirtSprites[2], new Vector2(5.15f, 0.95f),  8f, new Vector3(1.25f, 1.00f, 1f), new Color(0.82f, 0.75f, 0.63f, 0.85f), mat, -8);

            // 4. Subtle trodden footpath heading south from Campfire past Hero start toward south clearing
            Vector2[] toSouth = {
                new Vector2( 0.40f,  0.20f),
                new Vector2( 0.55f, -0.75f),
                new Vector2( 0.35f, -1.85f),
                new Vector2(-0.15f, -3.15f),
                new Vector2(-0.35f, -4.35f)
            };
            StampPathCurve(root.transform, "Path_ToSouth", toSouth, 15, 0.88f, dirtSprites, mat, rng, outSamples);
        }

        private static void StampPathCurve(Transform parent, string prefix, Vector2[] pts, int segments, float widthScale, Sprite[] dirtSprites, Material mat, System.Random rng, List<Vector2> outSamples)
        {
            for (int i = 0; i <= segments; i++)
            {
                float u = i / (float)segments;
                Vector2 pos = EvalPolyline(pts, u);
                Vector2 next = EvalPolyline(pts, Mathf.Min(1f, u + 0.04f));
                Vector2 dir = (next - pos).normalized;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + (float)(rng.NextDouble() - 0.5) * 24f;

                // Slight organic jitter so path never looks mechanically straight
                Vector2 jitter = new Vector2((float)(rng.NextDouble() - 0.5) * 0.14f, (float)(rng.NextDouble() - 0.5) * 0.12f);
                Vector2 p = pos + jitter;
                outSamples.Add(p);

                Sprite sp = dirtSprites[rng.Next(dirtSprites.Length)];
                float sx = widthScale * (0.88f + (float)rng.NextDouble() * 0.30f);
                float sy = widthScale * (0.76f + (float)rng.NextDouble() * 0.28f);
                float shade = 0.82f + (float)rng.NextDouble() * 0.14f;
                Color col = new Color(shade, shade * 0.94f, shade * 0.80f, 0.92f);

                SpawnDecal(parent, $"{prefix}_{i}", sp, p, angle, new Vector3(sx, sy, 1f), col, mat, -7);
            }
        }

        private static Vector2 EvalPolyline(Vector2[] pts, float u)
        {
            if (pts.Length == 1) return pts[0];
            float scaled = Mathf.Clamp01(u) * (pts.Length - 1);
            int idx = Mathf.Min(pts.Length - 2, Mathf.FloorToInt(scaled));
            float t = scaled - idx;
            // Smoothstep interpolation between waypoints for gentle organic bends
            float st = t * t * (3f - 2f * t);
            return Vector2.Lerp(pts[idx], pts[idx + 1], st);
        }

        private static void BuildMudPatches(Transform parent, Sprite[] mudSprites, Material mat)
        {
            if (mudSprites == null || mudSprites.Length == 0) return;

            GameObject root = new GameObject("MudPatches");
            root.transform.SetParent(parent, false);

            // (pos, scaleX, scaleY, rotZ, spriteIdx) — placed naturally along worn paths, work yard & wet shoreline banks!
            var placements = new (Vector2 pos, float sx, float sy, float rot, int idx)[]
            {
                (new Vector2(-2.95f,  0.05f), 1.05f, 0.82f,  -6f, 0), // muddy puddle along storage footpath
                (new Vector2(-4.85f,  0.50f), 0.92f, 0.78f,  12f, 1), // trampled mud beside storage gate
                (new Vector2( 2.45f,  0.22f), 1.00f, 0.80f,   5f, 0), // wheel-rut mud puddle on way to house
                (new Vector2( 4.95f,  0.30f), 1.08f, 0.84f, -10f, 1), // muddy work-site edge
                (new Vector2( 0.10f, -2.50f), 0.90f, 0.76f,   8f, 0), // puddle along southern path
                (new Vector2( 6.25f, -2.55f), 1.22f, 0.90f, -14f, 0), // damp boggy bank by SE bay
                (new Vector2( 4.85f, -4.85f), 1.05f, 0.82f,   6f, 1), // damp mud near SE shore
                (new Vector2(-0.55f, -4.95f), 1.15f, 0.85f,  -4f, 0)  // wet shoreline mud near southern inlet
            };

            for (int i = 0; i < placements.Length; i++)
            {
                var m = placements[i];
                Sprite sp = mudSprites[m.idx % mudSprites.Length];
                SpawnDecal(root.transform, $"Mud_{i}", sp, m.pos, m.rot, new Vector3(m.sx, m.sy, 1f), new Color(0.92f, 0.90f, 0.86f, 0.92f), mat, -6);
            }
        }

        private static void BuildPebbles(Transform parent, Tilemap groundTm, Sprite[] pebbleSprites, Material mat, List<Vector2> pathSamples)
        {
            if (pebbleSprites == null || pebbleSprites.Length == 0) return;

            GameObject root = new GameObject("Pebbles");
            root.transform.SetParent(parent, false);
            System.Random rng = new System.Random(8841);

            // Curated pebbles lining the dirt footpaths, hearth, building corners & boulders
            Vector2[] curated = {
                // Around campfire hearth & paths
                new Vector2(-0.35f,  0.95f), new Vector2( 1.25f,  0.88f), new Vector2(-1.45f, -0.22f),
                new Vector2(-2.65f,  0.65f), new Vector2(-3.65f, -0.08f), new Vector2(-4.85f,  0.95f),
                new Vector2( 1.45f, -0.15f), new Vector2( 2.85f,  0.82f), new Vector2( 3.75f,  0.08f),
                new Vector2( 5.35f,  0.65f), new Vector2( 3.85f,  1.65f),
                // Along southern spur & clearing
                new Vector2( 0.95f, -1.15f), new Vector2(-0.25f, -1.75f), new Vector2( 0.55f, -3.25f),
                new Vector2(-0.95f, -4.15f),
                // Near boulders & outer glades
                new Vector2(-6.15f,  0.05f), new Vector2(-2.05f,  1.25f), new Vector2( 5.95f, -1.15f),
                new Vector2( 5.05f, -3.65f), new Vector2(-3.15f, -4.10f), new Vector2(-9.65f, -3.85f),
                new Vector2( 5.15f,  4.15f), new Vector2( 9.45f, -1.65f), new Vector2(-6.45f,  3.10f),
                new Vector2( 0.65f,  3.25f), new Vector2( 7.25f,  2.45f), new Vector2(-8.20f, -0.55f),
                new Vector2( 2.95f, -2.75f)
            };

            for (int i = 0; i < curated.Length; i++)
            {
                Vector2 p = curated[i];
                if (!groundTm.HasTile(groundTm.WorldToCell(p))) continue;

                Sprite sp = pebbleSprites[rng.Next(pebbleSprites.Length)];
                float sc = 0.72f + (float)rng.NextDouble() * 0.42f;
                bool flip = rng.Next(2) == 0;
                float shade = 0.78f + (float)rng.NextDouble() * 0.20f;

                SpawnDecal(root.transform, $"Pebbles_{i}", sp, p,
                    (float)(rng.NextDouble() - 0.5) * 18f,
                    new Vector3(flip ? -sc : sc, sc, 1f),
                    new Color(shade, shade, shade * 0.96f, 0.96f),
                    mat, -5);
            }
        }

        private static void BuildTallGrass(Transform parent, Tilemap groundTm, Sprite[] tallGrassSprites, Material mat, List<Vector2> pathSamples)
        {
            if (tallGrassSprites == null || tallGrassSprites.Length == 0) return;

            GameObject root = new GameObject("TallGrass");
            root.transform.SetParent(parent, false);
            System.Random rng = new System.Random(5519);

            // Obstacles to avoid clipping directly inside (buildings, campfire, hero start)
            Vector2[] avoidCenters = {
                new Vector2( 0.40f,  0.55f), // Campfire
                new Vector2(-4.20f,  2.00f), // Storage building body
                new Vector2( 4.50f,  1.40f), // Construction site body
                new Vector2( 0.50f, -1.20f)  // Hero start
            };
            float[] avoidRadii = { 1.35f, 2.05f, 1.75f, 0.95f };

            int placed = 0;
            int attempts = 0;
            while (placed < 52 && attempts < 500)
            {
                attempts++;
                float x = -11.2f + (float)rng.NextDouble() * 21.4f;
                float y = -5.2f + (float)rng.NextDouble() * 9.6f;
                Vector2 p = new Vector2(x, y);

                // Must be solidly on land (not right on top of shoreline reed border)
                Vector3Int c = groundTm.WorldToCell(p);
                if (!groundTm.HasTile(c)) continue;
                if (!groundTm.HasTile(new Vector3Int(c.x + 1, c.y, 0)) ||
                    !groundTm.HasTile(new Vector3Int(c.x - 1, c.y, 0)) ||
                    !groundTm.HasTile(new Vector3Int(c.x, c.y + 1, 0)) ||
                    !groundTm.HasTile(new Vector3Int(c.x, c.y - 1, 0))) continue;

                // Keep the beaten dirt footpaths mostly clear (allow tufts just beside the path!)
                bool onPath = false;
                for (int i = 0; i < pathSamples.Count; i++)
                {
                    if (Vector2.Distance(p, pathSamples[i]) < 0.72f) { onPath = true; break; }
                }
                if (onPath) continue;

                // Keep buildings, campfire, hero clear
                bool blocked = false;
                for (int i = 0; i < avoidCenters.Length; i++)
                {
                    if (Vector2.Distance(p, avoidCenters[i]) < avoidRadii[i]) { blocked = true; break; }
                }
                if (blocked) continue;

                Sprite sp = tallGrassSprites[rng.Next(tallGrassSprites.Length)];
                GameObject go = new GameObject($"TallGrass_{placed}");
                go.transform.SetParent(root.transform, false);
                go.transform.position = new Vector3(p.x, p.y, 0f);

                float sc = 0.78f + (float)rng.NextDouble() * 0.36f;
                go.transform.localScale = new Vector3(rng.Next(2) == 0 ? sc : -sc, sc, 1f);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sp;
                sr.sharedMaterial = mat;
                // Subtle shade variation between olive-moss and warm ochre tufts
                float warm = (float)rng.NextDouble();
                sr.color = Color.Lerp(new Color(0.76f, 0.84f, 0.68f, 0.96f), new Color(0.94f, 0.88f, 0.68f, 0.96f), warm);

                VillageYSort ys = go.AddComponent<VillageYSort>();
                ys.isDynamic = false;
                ys.sortOffsetY = -0.26f;
                ys.Apply();

                ShoreReedSway sway = go.AddComponent<ShoreReedSway>();
                sway.swayAngle = 2.0f + (float)rng.NextDouble() * 1.8f;
                sway.swaySpeed = 1.2f + (float)rng.NextDouble() * 0.7f;

                placed++;
            }
        }

        private static void SpawnDecal(Transform parent, string name, Sprite sp, Vector3 pos, float rotZ, Vector3 scale, Color col, Material mat, int sortingOrder)
        {
            if (sp == null) return;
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
    }
}
#endif
