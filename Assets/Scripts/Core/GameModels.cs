using System;
using System.Collections.Generic;

namespace WarowniaCechu.Core
{
    [Serializable]
    public class RegionDef
    {
        public string id;
        public string name;
        public string subtitle;
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;
        public int discoveryGold;
        public int discoverySupplies;
    }

    [Serializable]
    public class WorldDataContainer
    {
        public float worldWidth = 5376f;
        public float worldHeight = 3024f;
        public List<RegionDef> regions = new List<RegionDef>();
        public List<GuildDef> guilds = new List<GuildDef>();
        public List<CampBuildingDef> campBuildings = new List<CampBuildingDef>();
        public List<WorldPickupDef> pickups = new List<WorldPickupDef>();
        public List<LandmarkDef> landmarks = new List<LandmarkDef>();
        public List<TrailNewsDef> trailNews = new List<TrailNewsDef>();
    }

    [Serializable]
    public class GuildDef
    {
        public string id;
        public string name;
        public string subtitle;
        public string bonusText;
        public string description;
        public string crestColor;
        public string startingBuilding;
    }

    [Serializable]
    public class CampBuildingDef
    {
        public string id;
        public string name;
        public string subtitle;
        public string description;
        public string guild;
        public float x;
        public float y;
        public int maxLevel;
        public int baseCostGold;
        public int baseCostSupplies;
        public int goldPerMinPerLevel;
        public int suppliesPerMinPerLevel;
        public int recruitsCapBonus;
        public string effectNote;
    }

    [Serializable]
    public class WorldPickupDef
    {
        public string id;
        public string name;
        public string kind; // gold, supplies, recruits, relic
        public float x;
        public float y;
        public int rewardGold;
        public int rewardSupplies;
        public int rewardRecruits;
        public int rewardMorale;
    }

    [Serializable]
    public class ChoiceEffect
    {
        public int gold;
        public int supplies;
        public int recruits;
        public int morale;
        public bool claimOutpost;
    }

    [Serializable]
    public class StoryChoice
    {
        public string id;
        public string label;
        public string sublabel;
        public string requiredGuild;
        public int requiredMinGold;
        public int requiredMinSupplies;
        public int requiredMinRecruits;
        public ChoiceEffect effect = new ChoiceEffect();
        public string outcomeTitle;
        public string outcomeText;
    }

    [Serializable]
    public class LandmarkDef
    {
        public string id;
        public string name;
        public string subtitle;
        public string interactLabel;
        public float x;
        public float y;
        public string icon;
        public int outpostGoldPerMin;
        public int outpostSuppliesPerMin;
        public string eventTitle;
        public string eventText;
        public List<StoryChoice> choices = new List<StoryChoice>();
        public string repeatableTitle;
        public string repeatableText;
        public int repeatableCostSupplies;
        public int repeatableRewardGold;
        public int repeatableCostGold;
        public int repeatableRewardSupplies;
        public int repeatableRewardRecruits;
    }

    [Serializable]
    public class TrailNewsDef
    {
        public string id;
        public string title;
        public string description;
        public float goldMultiplier = 1f;
        public float suppliesMultiplier = 1f;
        public float durationSec = 65f;
    }

    [Serializable]
    public class ChronicleEntry
    {
        public string id;
        public string title;
        public string summary;
        public float timeSec;
    }

    [Serializable]
    public class KeyIntPair
    {
        public string key;
        public int value;
    }

    [Serializable]
    public class KeyFloatPair
    {
        public string key;
        public float value;
    }

    [Serializable]
    public class GameStateData
    {
        public int version = 3;
        public bool started;
        public string startingGuild = "alchemy";
        public List<string> unlockedGuilds = new List<string>();

        public int gold = 180;
        public int supplies = 75;
        public int recruits = 18;
        public int morale = 58;

        public int totalGoldEarned;
        public float gameTimeSec;
        public long lastSavedUnixSec;

        public float heroNormX = 0.234f;
        public float heroNormY = 0.3075f;

        public List<string> resolvedLandmarks = new List<string>();
        public List<string> claimedOutposts = new List<string>();
        public List<string> collectedPickups = new List<string>();
        public List<string> discoveredRegions = new List<string>();
        public List<KeyIntPair> campLevels = new List<KeyIntPair>();
        public List<KeyFloatPair> repeatableCooldowns = new List<KeyFloatPair>();

        public string activeNewsId;
        public float activeNewsRemainingSec;
        public float nextNewsTimerSec = 60f;

        public List<ChronicleEntry> chronicle = new List<ChronicleEntry>();
        public bool soundEnabled = true;
        public bool musicEnabled = true;
        public int encountersCompleted = 0;

        public int GetCampLevel(string id)
        {
            for (int i = 0; i < campLevels.Count; i++)
            {
                if (campLevels[i].key == id) return campLevels[i].value;
            }
            return 0;
        }

        public void SetCampLevel(string id, int level)
        {
            for (int i = 0; i < campLevels.Count; i++)
            {
                if (campLevels[i].key == id)
                {
                    campLevels[i].value = level;
                    return;
                }
            }
            campLevels.Add(new KeyIntPair { key = id, value = level });
        }

        public float GetCooldown(string landmarkId)
        {
            for (int i = 0; i < repeatableCooldowns.Count; i++)
            {
                if (repeatableCooldowns[i].key == landmarkId) return repeatableCooldowns[i].value;
            }
            return 0f;
        }

        public void SetCooldown(string landmarkId, float readyAt)
        {
            for (int i = 0; i < repeatableCooldowns.Count; i++)
            {
                if (repeatableCooldowns[i].key == landmarkId)
                {
                    repeatableCooldowns[i].value = readyAt;
                    return;
                }
            }
            repeatableCooldowns.Add(new KeyFloatPair { key = landmarkId, value = readyAt });
        }
    }

    public struct OfflineReport
    {
        public int elapsedSec;
        public int goldEarned;
        public int suppliesEarned;
        public int goldPerMin;
        public int suppliesPerMin;
    }

    public struct QuestBannerInfo
    {
        public string title;
        public string objective;
        public int completedCount;
        public int totalLandmarks;
    }
}
