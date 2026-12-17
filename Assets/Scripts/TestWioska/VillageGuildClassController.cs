using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace WarowniaCechu.TestWioska
{
    public enum GuildClassType
    {
        Alchemy = 0, // Zielarstwo & Alchemia
        Smithy  = 1, // Huta & Kuźnia
        Faith   = 2  // Wiara & Runy
    }

    [Serializable]
    public class GuildClassVisualPack
    {
        public GuildClassType classType;
        public string displayName;
        public string houseTitle;
        public Color accentColor = Color.white;
        public Color siteLightColor = new Color(1f, 0.72f, 0.35f, 1f);

        [Header("Realistic Witcher Hero Animations")]
        public Sprite[] idleAxeFrames;
        public Sprite[] runAxeFrames;
        public Sprite[] chopAxeFrames;
        public Sprite[] hammerFrames;
        public Sprite[] idleWoodFrames;
        public Sprite[] runWoodFrames;

        [Header("Class-Specific Completed House (Stage 3)")]
        public Sprite completedHouseSprite;
    }

    /// <summary>
    /// Manages the active Guild Class in TestWioska (Alchemy / Smithy / Faith):
    /// switches the realistic Witcher Hero's cloak & armor accents AND the rebuilt house appearance + light mood.
    /// Zero changes to chopping, carrying, storage, building, or worker AI mechanics.
    /// </summary>
    public class VillageGuildClassController : MonoBehaviour
    {
        public GuildClassType activeClass = GuildClassType.Alchemy;
        public GuildClassVisualPack[] classPacks;

        public VillageHeroController hero;
        public ConstructionSite constructionSite;
        public SpriteRenderer completedHouseRenderer;
        public Light2D siteWarmLight;
        public Text hudClassLabel;

        private void Start()
        {
            if (hero == null) hero = FindAnyObjectByType<VillageHeroController>();
            if (constructionSite == null) constructionSite = FindAnyObjectByType<ConstructionSite>();
            ApplyGuildClass(activeClass);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) ApplyGuildClass(GuildClassType.Alchemy);
            else if (Input.GetKeyDown(KeyCode.Alpha2)) ApplyGuildClass(GuildClassType.Smithy);
            else if (Input.GetKeyDown(KeyCode.Alpha3)) ApplyGuildClass(GuildClassType.Faith);
        }

        public void CycleGuildClass()
        {
            int next = ((int)activeClass + 1) % 3;
            ApplyGuildClass((GuildClassType)next);
        }

        public void ApplyGuildClass(GuildClassType target)
        {
            activeClass = target;
            GuildClassVisualPack pack = FindPack(target);
            if (pack == null) return;

            // 1. Update HeroPawn realistic Witcher animations cleanly without interrupting movement/state
            if (hero != null)
            {
                hero.idleAxeFrames  = pack.idleAxeFrames;
                hero.runAxeFrames   = pack.runAxeFrames;
                hero.chopAxeFrames  = pack.chopAxeFrames;
                hero.hammerFrames   = pack.hammerFrames;
                hero.idleWoodFrames = pack.idleWoodFrames;
                hero.runWoodFrames  = pack.runWoodFrames;

                SpriteRenderer hsr = hero.GetComponent<SpriteRenderer>();
                if (hsr != null && pack.idleAxeFrames != null && pack.idleAxeFrames.Length > 0)
                {
                    hsr.sprite = pack.idleAxeFrames[0];
                }

                // Refresh active idle/run clip smoothly when hero isn't mid-swing
                if (!hero.IsBusy)
                {
                    SpriteFrameAnimator anim = hero.GetComponent<SpriteFrameAnimator>();
                    bool carrying = VillageGameManager.Instance != null && VillageGameManager.Instance.heroCarriedWood > 0;
                    if (anim != null)
                    {
                        anim.Play(carrying ? pack.idleWoodFrames : pack.idleAxeFrames, true, 8f);
                    }
                }
            }

            // 2. Update Class-Specific House visual (Stage 3) & warm window light mood
            if (completedHouseRenderer == null && constructionSite != null)
            {
                Transform hut = constructionSite.transform.Find("Stage3_Complete/HutComplete");
                if (hut != null) completedHouseRenderer = hut.GetComponent<SpriteRenderer>();
            }
            if (completedHouseRenderer != null && pack.completedHouseSprite != null)
            {
                completedHouseRenderer.sprite = pack.completedHouseSprite;
            }
            if (siteWarmLight != null)
            {
                siteWarmLight.color = pack.siteLightColor;
            }

            // 3. Update compact Polish HUD class indicator
            if (hudClassLabel != null)
            {
                hudClassLabel.text = $"Cech: {pack.displayName}  [1/2/3]";
                hudClassLabel.color = pack.accentColor;
            }
        }

        private GuildClassVisualPack FindPack(GuildClassType type)
        {
            if (classPacks == null) return null;
            for (int i = 0; i < classPacks.Length; i++)
            {
                if (classPacks[i] != null && classPacks[i].classType == type) return classPacks[i];
            }
            return classPacks.Length > 0 ? classPacks[0] : null;
        }
    }
}
