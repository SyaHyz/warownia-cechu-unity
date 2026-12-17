using System;
using System.IO;
using UnityEngine;

namespace WarowniaCechu.Core
{
    /// <summary>
    /// Core economy (Oreny, Drewno, Zboze), coordinate mapping for the Harbor map (26.88 x 15.12),
    /// audio sync, and JSON save/load persistence.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const float WorldUnitsWidth = 26.88f;
        public const float WorldUnitsHeight = 15.12f;

        public GameStateData State { get; private set; }
        public bool IsModalOpen { get; set; }

        public event Action OnStateChanged;

        private float _autoSaveTimer;
        private string SaveFilePath => Path.Combine(Application.persistentDataPath, "warownia_harbor_save_v4.json");

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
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
            NotifyChanged();
        }

        private void Update()
        {
            if (State == null) return;
            _autoSaveTimer += Time.deltaTime;
            if (_autoSaveTimer >= 12f)
            {
                _autoSaveTimer = 0f;
                SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            if (State != null) SaveGame();
        }

        // Maps normalized (0..1, top-left origin matching harbor_grid.png) to Unity 2D world space centered at (0,0)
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
            return new Vector2(Mathf.Clamp01(nx), Mathf.Clamp01(ny));
        }

        public void AddResources(int goldDelta, int woodDelta, int wheatDelta)
        {
            State.gold = Mathf.Max(0, State.gold + goldDelta);
            State.wood = Mathf.Max(0, State.wood + woodDelta);
            State.wheat = Mathf.Max(0, State.wheat + wheatDelta);
            NotifyChanged();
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

        public void ResetGame()
        {
            try { if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath); } catch { }
            State = CreateFreshState();
            SaveGame();
            NotifyChanged();
        }

        public void SaveGame()
        {
            try
            {
                string json = JsonUtility.ToJson(State, true);
                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Warownia Cechu] Błąd zapisu: {ex.Message}");
            }
        }

        private void LoadOrCreateState()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    string json = File.ReadAllText(SaveFilePath);
                    GameStateData loaded = JsonUtility.FromJson<GameStateData>(json);
                    if (loaded != null && loaded.version == 4)
                    {
                        State = loaded;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Warownia Cechu] Nie udało się odczytać zapisu: {ex.Message}");
            }
            State = CreateFreshState();
        }

        private static GameStateData CreateFreshState()
        {
            // Spawn right on the main harbor road south of the Tavern (norm 0.52, 0.50)
            Vector3 spawn = NormToWorld(0.52f, 0.50f);
            return new GameStateData
            {
                version = 4,
                gold = 120,
                wood = 0,
                wheat = 0,
                heroWorldX = spawn.x,
                heroWorldY = spawn.y,
                soundEnabled = true,
                musicEnabled = true
            };
        }

        public void NotifyChanged() => OnStateChanged?.Invoke();
    }
}
