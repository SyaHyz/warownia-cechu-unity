#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WarowniaCechu.TestWioska;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Point 4 (Cienie):
    /// - Soft directional ground shadows under all trees, buildings (Storage & ConstructionSite), rocks & hero,
    ///   dynamically oriented radially away from VillageCampfire and gently flickering with the flame.
    /// - Plus soft contact AO ovals grounding trunks & walls cleanly onto the soil.
    /// </summary>
    public static class TestWioskaShadowsBuilder
    {
        private const string MatDir = "Assets/ArtWarownia/Materials";
        private const string VfxDir = "Assets/ArtWarownia/VFX";
        private const string ScenePath = "Assets/Scenes/TestWioska.unity";

        [MenuItem("Warownia Cechu/TestWioska — Punkt 4: Miekkie Cienie od Ogniska")]
        public static void ApplyShadowsMenu()
        {
            ApplyPoint4Shadows(true);
        }

        public static void ApplyPoint4Shadows(bool showDialog = false)
        {
            Sprite dirShadowSp = ConfigureSoftSprite($"{VfxDir}/tex_soft_ground_shadow.png", new Vector2(0.22f, 0.50f), 100f);
            Sprite contactAoSp = ConfigureSoftSprite($"{VfxDir}/tex_soft_contact_ao.png", new Vector2(0.50f, 0.50f), 100f);
            Material shadowMat = EnsureShadowMaterial();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Transform campfire = GameObject.Find("VillageCampfire")?.transform;

            // 1. All 10 ChoppableTrees -> long soft pine shadows cast radially away from campfire + contact AO
            ChoppableTree[] trees = UnityEngine.Object.FindObjectsByType<ChoppableTree>();
            foreach (ChoppableTree t in trees)
            {
                AttachShadowPair(t.transform, campfire, dirShadowSp, contactAoSp, shadowMat,
                    localAnchor: new Vector3(0f, -1.28f, 0f),
                    dirLen: 1.55f, dirWid: 1.15f, dirAlpha: 0.62f,
                    aoScale: new Vector3(1.45f, 0.92f, 1f), aoAlpha: 0.52f,
                    tree: t, site: null);
            }

            // 2. StorageBuilding (Ruined Stronghold) -> dramatic soft shadow cast WNW away from campfire!
            GameObject storage = GameObject.Find("StorageBuilding");
            if (storage != null)
            {
                AttachShadowPair(storage.transform, campfire, dirShadowSp, contactAoSp, shadowMat,
                    localAnchor: new Vector3(0f, -1.35f, 0f),
                    dirLen: 2.25f, dirWid: 2.35f, dirAlpha: 0.66f,
                    aoScale: new Vector3(2.95f, 1.55f, 1f), aoAlpha: 0.56f,
                    tree: null, site: null);
            }

            // 3. ConstructionSite (Ruins -> Built Cottage) -> dynamic shadow scaling across Stages 0..3 cast ENE away from campfire!
            GameObject siteGo = GameObject.Find("ConstructionSite");
            if (siteGo != null)
            {
                ConstructionSite cs = siteGo.GetComponent<ConstructionSite>();
                AttachShadowPair(siteGo.transform, campfire, dirShadowSp, contactAoSp, shadowMat,
                    localAnchor: new Vector3(0f, -0.78f, 0f),
                    dirLen: 1.75f, dirWid: 1.75f, dirAlpha: 0.62f,
                    aoScale: new Vector3(2.05f, 1.15f, 1f), aoAlpha: 0.48f,
                    tree: null, site: cs);
            }

            // 4. Boulders (Rocks) -> subtle directional shadows away from campfire
            GameObject rocksRoot = GameObject.Find("Rocks");
            if (rocksRoot != null)
            {
                for (int i = 0; i < rocksRoot.transform.childCount; i++)
                {
                    Transform r = rocksRoot.transform.GetChild(i);
                    AttachShadowPair(r, campfire, dirShadowSp, contactAoSp, shadowMat,
                        localAnchor: new Vector3(0f, -0.18f, 0f),
                        dirLen: 0.62f, dirWid: 0.55f, dirAlpha: 0.50f,
                        aoScale: new Vector3(0.85f, 0.58f, 1f), aoAlpha: 0.44f,
                        tree: null, site: null);
                }
            }

            // 5. HeroPawn -> real-time dynamic campfire shadow that rotates as you walk around the fire!
            GameObject hero = GameObject.Find("HeroPawn");
            if (hero != null)
            {
                AttachShadowPair(hero.transform, campfire, dirShadowSp, contactAoSp, shadowMat,
                    localAnchor: new Vector3(0f, -0.44f, 0f),
                    dirLen: 0.65f, dirWid: 0.52f, dirAlpha: 0.54f,
                    aoScale: new Vector3(0.72f, 0.48f, 1f), aoAlpha: 0.46f,
                    tree: null, site: null);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Warownia Cechu] Zastosowano Punkt 4 (miekkie cienie pod drzewami, budynkami, skalami i bohaterem zalezne od ogniska)!");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "TestWioska — Punkt 4 (Cienie) Gotowy!",
                    "Dodano miękkie cienie pod drzewami, budynkami, skałami i bohaterem zależne od ogniska.",
                    "OK"
                );
            }
        }

        private static void AttachShadowPair(
            Transform parent, Transform campfire, Sprite dirSp, Sprite aoSp, Material mat,
            Vector3 localAnchor, float dirLen, float dirWid, float dirAlpha,
            Vector3 aoScale, float aoAlpha, ChoppableTree tree, ConstructionSite site)
        {
            // Clean previous shadow children if re-running
            Transform oldDir = parent.Find("CampfireShadow");
            if (oldDir != null) UnityEngine.Object.DestroyImmediate(oldDir.gameObject);
            Transform oldAo = parent.Find("ContactShadow");
            if (oldAo != null) UnityEngine.Object.DestroyImmediate(oldAo.gameObject);

            if (aoSp != null)
            {
                GameObject aoGo = new GameObject("ContactShadow");
                aoGo.transform.SetParent(parent, false);
                aoGo.transform.localPosition = localAnchor;
                aoGo.transform.localScale = aoScale;
                SpriteRenderer sr = aoGo.AddComponent<SpriteRenderer>();
                sr.sprite = aoSp;
                sr.sharedMaterial = mat;
                sr.color = new Color(1f, 1f, 1f, aoAlpha);
                sr.sortingOrder = -4;
            }

            if (dirSp != null)
            {
                GameObject dGo = new GameObject("CampfireShadow");
                dGo.transform.SetParent(parent, false);
                dGo.transform.localPosition = localAnchor;
                SpriteRenderer sr = dGo.AddComponent<SpriteRenderer>();
                sr.sprite = dirSp;
                sr.sharedMaterial = mat;
                sr.sortingOrder = -4;

                CampfireDynamicShadow dyn = dGo.AddComponent<CampfireDynamicShadow>();
                dyn.campfireTarget = campfire;
                dyn.baseLength = dirLen;
                dyn.baseWidth = dirWid;
                dyn.baseAlpha = dirAlpha;
                dyn.linkedTree = tree;
                dyn.linkedSite = site;
                dyn.UpdateShadow(0f);
            }
        }

        private static Material EnsureShadowMaterial()
        {
            string path = $"{MatDir}/Mat_Warownia_GroundShadow.mat";
            Shader sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (sh != null) mat.shader = sh;

            mat.SetColor("_Color", Color.white);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Sprite ConfigureSoftSprite(string assetPath, Vector2 pivot, float ppu)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return null;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = ppu;
            imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            TextureImporterSettings settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }
    }
}
#endif
