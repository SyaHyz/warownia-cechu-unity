using System;
using System.IO;
using UnityEngine;

namespace WarowniaCechu.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const float WorldUnitsWidth = 53.76f;
        public const float WorldUnitsHeight = 30.24f;
        private const int MaxOfflineSec = 8 * 3600;
        private const float OfflineEfficiency = 0.5f;
        private const int MinOfflineSec = 30;

        public WorldDataContainer Data { get; private set; }
        public GameStateData State { get; private set; }
        public bool IsModalOpen { get; set; }

        public event Action OnStateChanged;
        public event Action<string> OnToast;
        public event Action<OfflineReport> OnOfflineReportReady;
        public event Action<LandmarkDef> OnRequestOpenLandmark;
        public event Action<WorldPickupDef> OnPickupCollected;

        private float _passiveGoldFract;
        private float _passiveSupplyFract;
        private float _autoSaveTimer;

        private string SaveFilePath => Path.Combine(Application.persistentDataPath, "warownia_cechu_save_v2.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Data = WorldDataLoader.Load();
            LoadOrCreateState();
        }

        private void Start()
        {
            if (ProceduralAudio.Instance != null)
            {
                ProceduralAudio.Instance.SoundEnabled = State.soundEnabled;
                ProceduralAudio.Instance.MusicEnabled = State.musicEnabled;
                ProceduralAudio.Instance.StartOverworldMusicIfReady();
            }

            if (State.started)
            {
                OfflineReport? report = ComputeOfflineEarnings();
                if (report.HasValue)
                {
                    OnOfflineReportReady?.Invoke(report.Value);
                }
            }
            NotifyChanged();
        }

        private void Update()
        {
            if (State == null || !State.started) return;

            float dt = Mathf.Min(Time.deltaTime, 0.08f);
            State.gameTimeSec += dt;

            // Passive camp + outpost economy
            (int goldPerMin, int suppliesPerMin) = GetPassiveRates();
            _passiveGoldFract += (goldPerMin / 60f) * dt;
            _passiveSupplyFract += (suppliesPerMin / 60f) * dt;

            bool dirty = false;
            if (_passiveGoldFract >= 1f)
            {
                int whole = Mathf.FloorToInt(_passiveGoldFract);
                _passiveGoldFract -= whole;
                State.gold += whole;
                State.totalGoldEarned += whole;
                dirty = true;
            }
            if (_passiveSupplyFract >= 1f)
            {
                int whole = Mathf.FloorToInt(_passiveSupplyFract);
                _passiveSupplyFract -= whole;
                State.supplies += whole;
                dirty = true;
            }

            // Trail News random events
            if (!string.IsNullOrEmpty(State.activeNewsId))
            {
                State.activeNewsRemainingSec -= dt;
                if (State.activeNewsRemainingSec <= 0f)
                {
                    State.activeNewsId = "";
                    State.nextNewsTimerSec = 85f + (Mathf.FloorToInt(State.gameTimeSec * 3f) % 30);
                    dirty = true;
                }
            }
            else if (Data.trailNews.Count > 0)
            {
                State.nextNewsTimerSec -= dt;
                if (State.nextNewsTimerSec <= 0f)
                {
                    int idx = Mathf.FloorToInt(State.gameTimeSec) % Data.trailNews.Count;
                    TrailNewsDef news = Data.trailNews[idx];
                    State.activeNewsId = news.id;
                    State.activeNewsRemainingSec = news.durationSec;
                    ProceduralAudio.Instance?.PlayQuestChord();
                    OnToast?.Invoke($"Wieści ze Szlaku: {news.title}");
                    dirty = true;
                }
            }

            _autoSaveTimer += dt;
            if (_autoSaveTimer >= 10f)
            {
                _autoSaveTimer = 0f;
                SaveGame();
            }

            if (dirty) NotifyChanged();
        }

        private void OnApplicationQuit()
        {
            if (State != null && State.started) SaveGame();
        }

        // === COORDINATE HELPERS ===
        // Maps normalized (0..1, top-left origin from web data) to Unity 2D world space centered at (0,0)
        public static Vector3 NormToWorld(float nx, float ny)
        {
            float wx = (nx - 0.5f) * WorldUnitsWidth;
            float wy = (0.5f - ny) * WorldUnitsHeight;
            return new Vector3(wx, wy, 0f);
        }

        public static Vector2 WorldToNorm(Vector3 worldPos)
        {
            float nx = (worldPos.x / WorldUnitsWidth) + 0.5f;
            float ny = 0.5f - (worldPos.y / WorldUnitsHeight);
            return new Vector2(Mathf.Clamp(nx, 0.02f, 0.98f), Mathf.Clamp(ny, 0.03f, 0.97f));
        }

        public RegionDef GetRegionAt(float nx, float ny)
        {
            if (Data?.regions == null || Data.regions.Count == 0) return null;
            foreach (RegionDef r in Data.regions)
            {
                if (nx >= r.minX && nx <= r.maxX && ny >= r.minY && ny <= r.maxY)
                    return r;
            }
            return Data.regions[0];
        }

        public void CheckRegionDiscovery(float nx, float ny)
        {
            if (State == null || !State.started) return;
            RegionDef r = GetRegionAt(nx, ny);
            if (r == null) return;
            if (State.discoveredRegions == null) State.discoveredRegions = new System.Collections.Generic.List<string>();
            if (State.discoveredRegions.Contains(r.id)) return;

            State.discoveredRegions.Add(r.id);
            if (r.discoveryGold > 0)
            {
                State.gold += r.discoveryGold;
                State.totalGoldEarned += r.discoveryGold;
            }
            if (r.discoverySupplies > 0)
            {
                State.supplies += r.discoverySupplies;
            }

            State.chronicle.Insert(0, new ChronicleEntry
            {
                id = $"reg_{r.id}",
                title = $"Odkryto krainę: {r.name}",
                summary = $"Twoi zwiadowcy wkroczyli na nowe ziemie ({r.subtitle}). Zdobyto +{r.discoveryGold} Orenów i +{r.discoverySupplies} Zasobów.",
                timeSec = State.gameTimeSec
            });

            ProceduralAudio.Instance?.PlayQuestChord();
            string rewardStr = (r.discoveryGold > 0 || r.discoverySupplies > 0)
                ? $" (+{r.discoveryGold} Or., +{r.discoverySupplies} Zas.)"
                : "";
            OnToast?.Invoke($"Odkryto region: {r.name}{rewardStr}");
            SaveGame();
            NotifyChanged();
        }

        public void CompleteTrailEncounter(string title, int gold, int supplies, int recruits, int morale)
        {
            if (State == null || !State.started) return;
            if (gold > 0)
            {
                State.gold += gold;
                State.totalGoldEarned += gold;
            }
            if (supplies > 0) State.supplies += supplies;
            if (recruits > 0) State.recruits = Mathf.Min(GetRecruitCap(), State.recruits + recruits);
            if (morale != 0) State.morale = Mathf.Clamp(State.morale + morale, 0, 100);
            State.encountersCompleted++;

            ProceduralAudio.Instance?.PlayQuestChord();
            System.Collections.Generic.List<string> parts = new System.Collections.Generic.List<string>();
            if (gold > 0) parts.Add($"+{gold} Or.");
            if (supplies > 0) parts.Add($"+{supplies} Zas.");
            if (recruits > 0) parts.Add($"+{recruits} Rekr.");
            if (morale > 0) parts.Add($"+{morale} Mor.");
            OnToast?.Invoke($"Zdarzenie: {title} ({string.Join(", ", parts)})");
            SaveGame();
            NotifyChanged();
        }

        // === GAME LIFECYCLE ===
        public void StartNewGame(string guildId)
        {
            State = CreateFreshState(guildId, true);
            SaveGame();
            ProceduralAudio.Instance?.PlayQuestChord();
            GuildDef guild = FindGuild(guildId);
            OnToast?.Invoke($"Wyruszasz na szlak pod sztandarem: {(guild != null ? guild.name : guildId)}!");
            NotifyChanged();
        }

        public void ResetToStartScreen()
        {
            ClearSaveFile();
            State = CreateFreshState("alchemy", false);
            NotifyChanged();
        }

        private GameStateData CreateFreshState(string startingGuild, bool started)
        {
            var s = new GameStateData
            {
                version = 3,
                started = started,
                startingGuild = startingGuild,
                gold = 180,
                supplies = 75,
                recruits = 18,
                morale = startingGuild == "faith" ? 72 : 58,
                lastSavedUnixSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                heroNormX = 0.234f,
                heroNormY = 0.3075f,
                nextNewsTimerSec = 60f,
                soundEnabled = true,
                musicEnabled = true
            };
            s.unlockedGuilds.Add(startingGuild);
            s.discoveredRegions.Add("nw_valley");
            s.SetCampLevel("commander_tent", 1);
            s.SetCampLevel("campfire", 1);
            s.SetCampLevel("alchemy_tent", startingGuild == "alchemy" ? 1 : 0);
            s.SetCampLevel("smithy_forge", startingGuild == "smithy" ? 1 : 0);
            s.SetCampLevel("rune_altar", startingGuild == "faith" ? 1 : 0);
            s.SetCampLevel("supply_wagons", 0);

            GuildDef g = FindGuild(startingGuild);
            s.chronicle.Add(new ChronicleEntry
            {
                id = "start",
                title = "Początek Odbudowy",
                summary = $"Założyłeś Obóz Cechu pod sztandarem: {(g != null ? g.name : startingGuild)}.",
                timeSec = 0f
            });
            return s;
        }

        // === LOOKUPS ===
        public GuildDef FindGuild(string id) => Data.guilds.Find(g => g.id == id);
        public LandmarkDef FindLandmark(string id) => Data.landmarks.Find(l => l.id == id);
        public CampBuildingDef FindCampBuilding(string id) => Data.campBuildings.Find(b => b.id == id);
        public TrailNewsDef GetActiveNews() => string.IsNullOrEmpty(State.activeNewsId) ? null : Data.trailNews.Find(n => n.id == State.activeNewsId);

        public void RequestOpenLandmark(LandmarkDef lm)
        {
            if (lm == null) return;
            ProceduralAudio.Instance?.PlayParchment();
            OnRequestOpenLandmark?.Invoke(lm);
        }

        // === ECONOMY & MORALE ===
        public int GetRecruitCap()
        {
            int cap = 20;
            foreach (CampBuildingDef b in Data.campBuildings)
            {
                cap += State.GetCampLevel(b.id) * b.recruitsCapBonus;
            }
            return cap;
        }

        public (string label, float mult, Color color) GetMoraleTier()
        {
            if (State.morale >= 70) return ("Wysokie (+25%)", 1.25f, new Color(0.47f, 0.83f, 0.55f));
            if (State.morale < 35) return ("Niskie (-15%)", 0.85f, new Color(0.88f, 0.48f, 0.41f));
            return ("Stabilne", 1.0f, new Color(0.89f, 0.76f, 0.48f));
        }

        public (int goldPerMin, int suppliesPerMin) GetPassiveRates()
        {
            float gold = 0f;
            float supplies = 0f;

            foreach (CampBuildingDef b in Data.campBuildings)
            {
                int lvl = State.GetCampLevel(b.id);
                gold += lvl * b.goldPerMinPerLevel;
                supplies += lvl * b.suppliesPerMinPerLevel;
            }

            foreach (string lmId in State.claimedOutposts)
            {
                LandmarkDef lm = FindLandmark(lmId);
                if (lm != null)
                {
                    gold += lm.outpostGoldPerMin;
                    supplies += lm.outpostSuppliesPerMin;
                }
            }

            float workforceMult = 1f + Mathf.Min(120, State.recruits) * 0.015f;
            float moraleMult = GetMoraleTier().mult;
            float gMult = workforceMult * moraleMult * (State.startingGuild == "smithy" ? 1.2f : 1f);
            float sMult = workforceMult * moraleMult * (State.startingGuild == "alchemy" ? 1.2f : 1f);

            TrailNewsDef news = GetActiveNews();
            if (news != null)
            {
                gMult *= news.goldMultiplier;
                sMult *= news.suppliesMultiplier;
            }

            return (Mathf.RoundToInt(gold * gMult), Mathf.RoundToInt(supplies * sMult));
        }

        public QuestBannerInfo GetCurrentQuestBanner()
        {
            int count = State.resolvedLandmarks.Count;
            int total = Data.landmarks.Count;
            int regCount = State.discoveredRegions != null ? State.discoveredRegions.Count : 1;

            if (!State.resolvedLandmarks.Contains("signpost") && !State.resolvedLandmarks.Contains("village"))
                return new QuestBannerInfo { title = "CISZA PRZED BURZĄ", objective = "Zbadaj Rozdroże Traktów lub udaj się do Jastrzębiej Woli", completedCount = count, totalLandmarks = total };
            if (count < 4)
                return new QuestBannerInfo { title = "GŁOSY Z DOLINY", objective = $"Rozwiąż sprawy doliny ({count}/4) i rozbuduj Obóz Cechu [C]", completedCount = count, totalLandmarks = total };
            if (State.unlockedGuilds.Count < 2)
                return new QuestBannerInfo { title = "SOJUSZ CECHÓW", objective = "Otwórz Obóz [C] i odblokuj drugą ścieżkę szkolenia", completedCount = count, totalLandmarks = total };
            if (regCount < 3)
                return new QuestBannerInfo { title = "ZA GRANICĄ DOLINY", objective = $"Odkryj nowe krainy na wschodzie i południu (odkryto {regCount}/4, użyj Minimapy [M])", completedCount = count, totalLandmarks = total };
            if (!State.resolvedLandmarks.Contains("ravenrock_castle") || !State.resolvedLandmarks.Contains("kings_barrow"))
                return new QuestBannerInfo { title = "TWIERDZE I KURHANY", objective = "Zdobądź Zamek Kruczej Skały (płn.-wsch.) oraz Kurhan Królów (płd.-wsch.)", completedCount = count, totalLandmarks = total };
            if (count < total)
                return new QuestBannerInfo { title = "WŁADCA CZTERECH KRAIN", objective = $"Zjednocz pozostałe placówki królestwa ({count}/{total})", completedCount = count, totalLandmarks = total };

            return new QuestBannerInfo { title = "LEGENDA SZLAKU", objective = "Wszystkie cztery krainy zjednoczone pod sztandarem Warowni Cechu!", completedCount = count, totalLandmarks = total };
        }

        // === PICKUPS & STORY CHOICES ===
        public void CollectPickup(WorldPickupDef pk)
        {
            if (pk == null || State.collectedPickups.Contains(pk.id)) return;
            State.collectedPickups.Add(pk.id);
            if (pk.rewardGold != 0)
            {
                State.gold += pk.rewardGold;
                State.totalGoldEarned += pk.rewardGold;
            }
            State.supplies += pk.rewardSupplies;
            if (pk.rewardRecruits != 0) State.recruits = Mathf.Min(GetRecruitCap(), State.recruits + pk.rewardRecruits);
            if (pk.rewardMorale != 0) State.morale = Mathf.Clamp(State.morale + pk.rewardMorale, 0, 100);

            ProceduralAudio.Instance?.PlayCoin();
            OnPickupCollected?.Invoke(pk);
            OnToast?.Invoke($"Znaleziono: {pk.name}!");
            SaveGame();
            NotifyChanged();
        }

        public (bool ok, string reason) CanPickChoice(StoryChoice choice)
        {
            if (!string.IsNullOrEmpty(choice.requiredGuild) && !State.unlockedGuilds.Contains(choice.requiredGuild))
            {
                GuildDef g = FindGuild(choice.requiredGuild);
                return (false, $"Wymaga ścieżki: {(g != null ? g.name : choice.requiredGuild)} (zbuduj w Obozie)");
            }
            if (choice.requiredMinGold > 0 && State.gold < choice.requiredMinGold)
                return (false, $"Za mało Orenów (wymagane {choice.requiredMinGold})");
            if (choice.requiredMinSupplies > 0 && State.supplies < choice.requiredMinSupplies)
                return (false, $"Za mało Zasobów (wymagane {choice.requiredMinSupplies})");
            if (choice.requiredMinRecruits > 0 && State.recruits < choice.requiredMinRecruits)
                return (false, $"Za mało Rekrutów (wymagane {choice.requiredMinRecruits})");
            return (true, "");
        }

        public bool ApplyStoryChoice(LandmarkDef lm, StoryChoice choice)
        {
            var check = CanPickChoice(choice);
            if (!check.ok)
            {
                ProceduralAudio.Instance?.PlayError();
                OnToast?.Invoke(check.reason);
                return false;
            }

            ChoiceEffect eff = choice.effect;
            State.gold = Mathf.Max(0, State.gold + eff.gold);
            if (eff.gold > 0) State.totalGoldEarned += eff.gold;
            State.supplies = Mathf.Max(0, State.supplies + eff.supplies);
            State.recruits = Mathf.Clamp(State.recruits + eff.recruits, 0, GetRecruitCap());
            State.morale = Mathf.Clamp(State.morale + eff.morale, 0, 100);

            if (!State.resolvedLandmarks.Contains(lm.id)) State.resolvedLandmarks.Add(lm.id);
            if (eff.claimOutpost && !State.claimedOutposts.Contains(lm.id)) State.claimedOutposts.Add(lm.id);

            State.chronicle.Insert(0, new ChronicleEntry
            {
                id = $"{lm.id}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
                title = $"{lm.name}: {choice.outcomeTitle}",
                summary = choice.outcomeText,
                timeSec = State.gameTimeSec
            });

            ProceduralAudio.Instance?.PlayQuestChord();
            SaveGame();
            NotifyChanged();
            return true;
        }

        public bool ExecuteRepeatableAction(LandmarkDef lm)
        {
            float readyAt = State.GetCooldown(lm.id);
            if (State.gameTimeSec < readyAt)
            {
                OnToast?.Invoke($"Dostępne za {Mathf.CeilToInt(readyAt - State.gameTimeSec)}s");
                return false;
            }
            if (lm.repeatableCostGold > 0 && State.gold < lm.repeatableCostGold)
            {
                ProceduralAudio.Instance?.PlayError();
                OnToast?.Invoke($"Potrzebujesz {lm.repeatableCostGold} Orenów");
                return false;
            }
            if (lm.repeatableCostSupplies > 0 && State.supplies < lm.repeatableCostSupplies)
            {
                ProceduralAudio.Instance?.PlayError();
                OnToast?.Invoke($"Potrzebujesz {lm.repeatableCostSupplies} Zasobów");
                return false;
            }

            State.gold -= lm.repeatableCostGold;
            State.supplies -= lm.repeatableCostSupplies;
            State.gold += lm.repeatableRewardGold;
            State.totalGoldEarned += lm.repeatableRewardGold;
            State.supplies += lm.repeatableRewardSupplies;
            State.recruits = Mathf.Min(GetRecruitCap(), State.recruits + lm.repeatableRewardRecruits);
            State.SetCooldown(lm.id, State.gameTimeSec + 45f);

            ProceduralAudio.Instance?.PlayCoin();
            OnToast?.Invoke($"Zrealizowano kontrakt placówki: {lm.name}!");
            SaveGame();
            NotifyChanged();
            return true;
        }

        // === CAMP UPGRADES & ACTIONS ===
        public (int gold, int supplies, int nextLevel, bool maxed) GetCampUpgradeCost(string id)
        {
            CampBuildingDef def = FindCampBuilding(id);
            int cur = State.GetCampLevel(id);
            if (def == null || cur >= def.maxLevel) return (0, 0, cur, true);
            float scale = Mathf.Pow(1.65f, cur);
            return (Mathf.RoundToInt(def.baseCostGold * scale), Mathf.RoundToInt(def.baseCostSupplies * scale), cur + 1, false);
        }

        public bool UpgradeCampBuilding(string id)
        {
            CampBuildingDef def = FindCampBuilding(id);
            var cost = GetCampUpgradeCost(id);
            if (def == null || cost.maxed) return false;
            if (State.gold < cost.gold || State.supplies < cost.supplies)
            {
                ProceduralAudio.Instance?.PlayError();
                OnToast?.Invoke($"Wymagane: {cost.gold} Or., {cost.supplies} Zas.");
                return false;
            }

            State.gold -= cost.gold;
            State.supplies -= cost.supplies;
            State.SetCampLevel(id, cost.nextLevel);
            if (id == "rune_altar") State.morale = Mathf.Min(100, State.morale + 8);

            if (!string.IsNullOrEmpty(def.guild) && !State.unlockedGuilds.Contains(def.guild))
            {
                State.unlockedGuilds.Add(def.guild);
                GuildDef g = FindGuild(def.guild);
                OnToast?.Invoke($"Odblokowano nową ścieżkę: {(g != null ? g.name : def.guild)}!");
            }
            else
            {
                OnToast?.Invoke($"Rozbudowano: {def.name} (Poz. {cost.nextLevel})!");
            }

            ProceduralAudio.Instance?.PlayBuild();
            SaveGame();
            NotifyChanged();
            return true;
        }

        public bool RecruitApprentices()
        {
            int cap = GetRecruitCap();
            if (State.recruits >= cap || State.gold < 55 || State.supplies < 15)
            {
                ProceduralAudio.Instance?.PlayError();
                return false;
            }
            State.gold -= 55;
            State.supplies -= 15;
            State.recruits = Mathf.Min(cap, State.recruits + 6);
            ProceduralAudio.Instance?.PlayQuestChord();
            OnToast?.Invoke("Zwerbowano +6 Rekrutów!");
            SaveGame();
            NotifyChanged();
            return true;
        }

        public bool HoldCampFeast()
        {
            if (State.morale >= 100 || State.supplies < 30)
            {
                ProceduralAudio.Instance?.PlayError();
                return false;
            }
            State.supplies -= 30;
            State.morale = Mathf.Min(100, State.morale + 16);
            ProceduralAudio.Instance?.PlayQuestChord();
            OnToast?.Invoke("Uczta przy ognisku podniosła Morale (+16)!");
            SaveGame();
            NotifyChanged();
            return true;
        }

        public bool TradeSuppliesForGold()
        {
            int lvl = State.GetCampLevel("supply_wagons");
            if (lvl <= 0 || State.supplies < 40)
            {
                ProceduralAudio.Instance?.PlayError();
                return false;
            }
            int earned = 85 + lvl * 20;
            State.supplies -= 40;
            State.gold += earned;
            State.totalGoldEarned += earned;
            ProceduralAudio.Instance?.PlayCoin();
            OnToast?.Invoke($"Karawana wróciła ze złotem (+{earned} Orenów)!");
            SaveGame();
            NotifyChanged();
            return true;
        }

        public void ToggleSound()
        {
            State.soundEnabled = !State.soundEnabled;
            if (ProceduralAudio.Instance != null) ProceduralAudio.Instance.SoundEnabled = State.soundEnabled;
            SaveGame();
            NotifyChanged();
        }

        public void ToggleMusic()
        {
            State.musicEnabled = !State.musicEnabled;
            if (ProceduralAudio.Instance != null) ProceduralAudio.Instance.MusicEnabled = State.musicEnabled;
            SaveGame();
            NotifyChanged();
        }

        // === PERSISTENCE ===
        public void SaveGame()
        {
            try
            {
                State.lastSavedUnixSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string json = JsonUtility.ToJson(State, true);
                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Warownia Cechu] Błąd zapisu: {ex.Message}");
            }
        }

        private void ClearSaveFile()
        {
            try
            {
                if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath);
            }
            catch { }
        }

        private void LoadOrCreateState()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    string json = File.ReadAllText(SaveFilePath);
                    GameStateData loaded = JsonUtility.FromJson<GameStateData>(json);
                    if (loaded != null && (loaded.version == 2 || loaded.version == 3) && loaded.started)
                    {
                        if (loaded.version == 2)
                        {
                            // Migrate coordinates from single-quadrant v2 map to 2x2 v3 map (NW quadrant)
                            loaded.heroNormX *= 0.5f;
                            loaded.heroNormY *= 0.5f;
                            loaded.version = 3;
                            loaded.musicEnabled = true;
                        }
                        if (loaded.discoveredRegions == null)
                            loaded.discoveredRegions = new System.Collections.Generic.List<string>();
                        if (!loaded.discoveredRegions.Contains("nw_valley"))
                            loaded.discoveredRegions.Add("nw_valley");
                        State = loaded;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Warownia Cechu] Nie udało się odczytać zapisu: {ex.Message}");
            }
            State = CreateFreshState("alchemy", false);
        }

        private OfflineReport? ComputeOfflineEarnings()
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int elapsed = (int)Mathf.Max(0, now - State.lastSavedUnixSec);
            if (elapsed < MinOfflineSec) return null;

            (int gRate, int sRate) = GetPassiveRates();
            int capped = Mathf.Min(elapsed, MaxOfflineSec);
            int gEarn = Mathf.FloorToInt((gRate / 60f) * capped * OfflineEfficiency);
            int sEarn = Mathf.FloorToInt((sRate / 60f) * capped * OfflineEfficiency);
            if (gEarn <= 0 && sEarn <= 0) return null;

            State.gold += gEarn;
            State.totalGoldEarned += gEarn;
            State.supplies += sEarn;
            State.lastSavedUnixSec = now;
            SaveGame();

            return new OfflineReport
            {
                elapsedSec = capped,
                goldEarned = gEarn,
                suppliesEarned = sEarn,
                goldPerMin = gRate,
                suppliesPerMin = sRate
            };
        }

        public void NotifyChanged() => OnStateChanged?.Invoke();
    }
}
