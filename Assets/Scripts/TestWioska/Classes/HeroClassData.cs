using System;
using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    public enum HeroClassId
    {
        Witcher   = 0, // Wiedźmin (Szkoła Wilka)
        Sorceress = 1, // Czarodziejka (Loża Czarodziejek)
        Scout     = 2, // Zwiadowca (Scoia'tael)
        Knight    = 3  // Rycerz / Strażnik (Wojska Północy / Temeria)
    }

    [Serializable]
    public struct HeroStatRating
    {
        public string statName;
        [Range(1, 5)] public int value;
    }

    [Serializable]
    public struct StartingEquipmentItem
    {
        public string itemName;
        public Sprite icon;
    }

    /// <summary>
    /// Data-driven ScriptableObject defining a playable hero class, its stats, special trait,
    /// starting gear, character sprite animations, and settlement visual style.
    /// </summary>
    [CreateAssetMenu(fileName = "ClassData_", menuName = "Warownia Cechu/Klasa Bohatera", order = 1)]
    public class HeroClassData : ScriptableObject
    {
        [Header("Tożsamość i Frakcja")]
        public HeroClassId classId;
        public string displayName;
        public string factionName;
        public Color primaryColor = new Color(0.545f, 0.118f, 0.118f, 1f);
        public Color highlightColor = new Color(0.86f, 0.34f, 0.28f, 1f);
        public Color settlementLightColor = new Color(1.0f, 0.62f, 0.28f, 1f);

        [Header("Statystyki (1-5 diamentów)")]
        public HeroStatRating[] stats = new HeroStatRating[4];

        [Header("Cecha Specjalna i Opis")]
        public string traitTitle;
        public string traitSummary;
        [TextArea(2, 4)] public string description;

        [Header("Styl Osady")]
        public string settlementStyleName;
        public string settlementStyleSubtitle;

        [Header("Wyposażenie Startowe (4 przedmioty)")]
        public StartingEquipmentItem[] startingEquipment = new StartingEquipmentItem[4];

        [Header("Modyfikatory Rozgrywki (subtelne, bez łamania mechanik)")]
        public float moveSpeedMultiplier = 1.0f;
        public float chopSpeedMultiplier = 1.0f;
        public float interactRadiusBonus = 0.0f;

        [Header("Grafiki UI")]
        public Sprite portraitSprite;
        public Sprite crestSprite;
        public Sprite settlementBannerSprite;

        [Header("Grafiki Osady (Domek i Warownia)")]
        public Sprite completedHouseSprite;

        [Header("Realistyczne Animacje Bohatera (192x192)")]
        public Sprite[] idleAxeFrames;
        public Sprite[] runAxeFrames;
        public Sprite[] chopAxeFrames;
        public Sprite[] hammerFrames;
        public Sprite[] idleWoodFrames;
        public Sprite[] runWoodFrames;
    }
}
