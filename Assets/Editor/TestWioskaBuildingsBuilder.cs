#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Point 3 (Dom / Ruiny):
    /// - Replaces bright Blue/Yellow buildings with dark Slavic weathered & ruined variants built from Black Buildings
    ///   saved strictly under Assets/ArtWarownia/Buildings/ (Tiny Swords originals untouched)
    /// - Eliminates all green/mint/teal trim & outlines ("zielone obwodki")
    /// - Turns StorageBuilding into a weathered ruined stone stronghold with broken battlements, cracked walls & roof breaches
    /// - Adds collapsed cottage ruins to ConstructionSite Stage 0 and dark ruined->restored progression across Stages 1..3
    /// - Aligns StorageBuilding window torch glows cleanly inside the window openings
    /// </summary>
    public static class TestWioskaBuildingsBuilder
    {
        private const string MatDir = "Assets/ArtWarownia/Materials";
        private const string BuildDir = "Assets/ArtWarownia/Buildings";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";

        [MenuItem("Warownia Cechu/TestWioska — Punkt 3: Ruiny Budynkow bez Zielonych Obwodek")]
        public static void ApplyBuildingsMenu()
        {
            ApplyPoint3Buildings(true);
        }

        public static void ApplyPoint3Buildings(bool showDialog = false)
        {
            Sprite storageRuinSp = ConfigurePixelSprite($"{BuildDir}/ruined_storage_stronghold.png");
            Sprite houseStage0Sp = ConfigurePixelSprite($"{BuildDir}/house_stage0_ruin.png");
            Sprite houseStage1Sp = ConfigurePixelSprite($"{BuildDir}/house_stage1_ruin.png");
            Sprite houseStage2Sp = ConfigurePixelSprite($"{BuildDir}/house_stage2_rebuilt.png");
            Sprite houseStage3Sp = ConfigurePixelSprite($"{BuildDir}/house_stage3_complete.png");

            Material spriteLitMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_Warownia_SpriteLit.mat");

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // 1. StorageBuilding -> Ruined dark Slavic stone stronghold (zero green trim/outlines!)
            GameObject storage = GameObject.Find("StorageBuilding");
            if (storage != null)
            {
                SpriteRenderer sr = storage.GetComponent<SpriteRenderer>();
                if (sr != null && storageRuinSp != null)
                {
                    sr.sprite = storageRuinSp;
                    sr.sharedMaterial = spriteLitMat;
                    sr.color = new Color(0.95f, 0.92f, 0.87f, 1f);
                }

                // Move warm amber window lights & glows cleanly inside the two dark window openings (y = -0.97)
                AlignWindowLight(storage.transform, "WindowLight_Left",  new Vector3(-0.84f, -0.97f, 0f), false);
                AlignWindowLight(storage.transform, "WindowLight_Right", new Vector3( 0.84f, -0.97f, 0f), false);
                AlignWindowLight(storage.transform, "WindowLight_GlowL", new Vector3(-0.84f, -0.97f, 0f), true);
                AlignWindowLight(storage.transform, "WindowLight_GlowR", new Vector3( 0.84f, -0.97f, 0f), true);
            }

            // 2. ConstructionSite -> Dark ruined cottage foundation (Stage 0) progressing through dark Slavic rebuilt stages (1..3)
            GameObject site = GameObject.Find("ConstructionSite");
            if (site != null)
            {
                Transform stage0 = site.transform.Find("Stage0_Plot");
                if (stage0 != null && houseStage0Sp != null)
                {
                    Transform existingRuin = stage0.Find("RuinedFoundation");
                    GameObject ruinGo = existingRuin != null ? existingRuin.gameObject : new GameObject("RuinedFoundation");
                    ruinGo.transform.SetParent(stage0, false);
                    ruinGo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                    ruinGo.transform.localScale = Vector3.one;

                    SpriteRenderer rsr = ruinGo.GetComponent<SpriteRenderer>();
                    if (rsr == null) rsr = ruinGo.AddComponent<SpriteRenderer>();
                    rsr.sprite = houseStage0Sp;
                    rsr.sharedMaterial = spriteLitMat;
                    rsr.color = new Color(0.94f, 0.91f, 0.86f, 1f);

                    VillageYSort ys = ruinGo.GetComponent<VillageYSort>();
                    if (ys == null) ys = ruinGo.AddComponent<VillageYSort>();
                    ys.isDynamic = false;
                    ys.sortOffsetY = -1.25f;
                    ys.Apply();

                    // Nudge starter logs & mallet slightly forward so they rest cleanly in front of the ruined cottage wall
                    SetLocalPosIfFound(stage0, "StarterLog",    new Vector3(-0.28f, -1.08f, 0f));
                    SetLocalPosIfFound(stage0, "BuilderMallet", new Vector3( 0.36f, -1.04f, 0f));
                    SetLocalPosIfFound(stage0, "CornerRockL",   new Vector3(-0.98f, -0.98f, 0f));
                    SetLocalPosIfFound(stage0, "CornerRockR",   new Vector3( 0.96f, -0.98f, 0f));
                }

                AssignStageSprite(site.transform, "Stage1_Frame/HutStage1", houseStage1Sp, spriteLitMat);
                AssignStageSprite(site.transform, "Stage2_Roof/HutStage2",  houseStage2Sp, spriteLitMat);
                AssignStageSprite(site.transform, "Stage3_Complete/HutComplete", houseStage3Sp, spriteLitMat);

                // Ensure Stage 0 stays active by default (woodDeposited == 0)
                ConstructionSite cs = site.GetComponent<ConstructionSite>();
                if (cs != null) cs.RefreshStageVisuals();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Punkt 3 (ciemne ruiny warowni i chaty bez zielonych obwodek)!");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska — Punkt 3 (Dom / Ruiny) Gotowy!",
                    "Zastosowano ciemne, zniszczone warianty budynków (ruiny warowni i chaty) i wyczyszczono zielone obwódki.",
                    "OK"
                );
            }
        }

        private static void AlignWindowLight(Transform parent, string childName, Vector3 localPos, bool isGlowSprite)
        {
            Transform t = parent.Find(childName);
            if (t == null) return;
            t.localPosition = localPos;
            if (isGlowSprite)
            {
                t.localScale = new Vector3(0.32f, 0.56f, 1f);
                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.color = new Color(1.05f, 0.54f, 0.14f, 0.58f);
                }
            }
        }

        private static void SetLocalPosIfFound(Transform parent, string childName, Vector3 localPos)
        {
            Transform t = parent.Find(childName);
            if (t != null) t.localPosition = localPos;
        }

        private static void AssignStageSprite(Transform siteRoot, string relPath, Sprite sp, Material mat)
        {
            if (sp == null) return;
            Transform t = siteRoot.Find(relPath);
            if (t == null) return;
            SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = sp;
                sr.sharedMaterial = mat;
                sr.color = new Color(0.95f, 0.92f, 0.87f, 1f);
            }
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
