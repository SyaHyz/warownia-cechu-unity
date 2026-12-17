using System.Collections.Generic;
using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.World
{
    public struct ActiveEncounterInfo
    {
        public string title;
        public string kind;
        public float normX;
        public float normY;
    }

    /// <summary>
    /// Spawns periodic dynamic medieval trail encounters (monster hunts, wandering merchants,
    /// lost caravans, bards, rare herbs) across all 4 regions so the expanded map stays alive.
    /// </summary>
    public class TrailEncounterManager : MonoBehaviour
    {
        public static TrailEncounterManager Instance { get; private set; }

        [SerializeField] private int maxActiveEncounters = 6;
        [SerializeField] private float spawnIntervalSec = 24f;

        private readonly List<TrailEncounterNode> _active = new List<TrailEncounterNode>();
        private Transform _container;
        private float _spawnTimer = 2f;

        private struct EncounterTemplate
        {
            public string title;
            public string kind; // monster, merchant, bard, herb
            public int gold;
            public int supplies;
            public int recruits;
            public int morale;
        }

        private static readonly EncounterTemplate[] Templates =
        {
            new EncounterTemplate { title = "Wataha Utopców na Szlaku", kind = "monster", gold = 75, supplies = 20, recruits = 0, morale = 4 },
            new EncounterTemplate { title = "Wędrowny Kupiec z Novigradu", kind = "merchant", gold = 95, supplies = 35, recruits = 0, morale = 2 },
            new EncounterTemplate { title = "Gniazdo Ghuli przy Trakcie", kind = "monster", gold = 85, supplies = 30, recruits = 0, morale = 5 },
            new EncounterTemplate { title = "Błędny Bajarz i Lutnista", kind = "bard", gold = 30, supplies = 0, recruits = 4, morale = 10 },
            new EncounterTemplate { title = "Kępa Rzadkiego Jaskółczego Ziela", kind = "herb", gold = 25, supplies = 65, recruits = 0, morale = 2 },
            new EncounterTemplate { title = "Rozbita Karawana Kupiecka", kind = "merchant", gold = 115, supplies = 45, recruits = 2, morale = 0 },
            new EncounterTemplate { title = "Zaginieni Ochotnicy Cechu", kind = "bard", gold = 20, supplies = 25, recruits = 7, morale = 5 },
            new EncounterTemplate { title = "Polowanie na Bazyliszka", kind = "monster", gold = 135, supplies = 35, recruits = 0, morale = 7 }
        };

        // Scenic spawn points distributed across all 4 regions (NW, NE, SW, SE)
        private static readonly Vector2[] SpawnPoints =
        {
            // NW
            new Vector2(0.14f, 0.16f), new Vector2(0.30f, 0.16f), new Vector2(0.22f, 0.36f), new Vector2(0.34f, 0.28f),
            // NE
            new Vector2(0.58f, 0.19f), new Vector2(0.64f, 0.36f), new Vector2(0.81f, 0.22f), new Vector2(0.90f, 0.36f),
            // SW
            new Vector2(0.14f, 0.58f), new Vector2(0.28f, 0.62f), new Vector2(0.24f, 0.82f), new Vector2(0.42f, 0.66f),
            // SE
            new Vector2(0.56f, 0.74f), new Vector2(0.75f, 0.58f), new Vector2(0.76f, 0.76f), new Vector2(0.88f, 0.72f)
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            GameObject go = new GameObject("TrailEncounters");
            _container = go.transform;
        }

        private void Start()
        {
            for (int i = 0; i < 4; i++) SpawnOne();
            _spawnTimer = spawnIntervalSec;
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.State == null || !gm.State.started) return;

            // Prune resolved/destroyed nodes
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] == null) _active.RemoveAt(i);
            }

            if (_active.Count < maxActiveEncounters)
            {
                _spawnTimer -= Time.deltaTime;
                if (_spawnTimer <= 0f)
                {
                    SpawnOne();
                    _spawnTimer = _active.Count < 4 ? 1.5f : spawnIntervalSec;
                }
            }
        }

        public List<ActiveEncounterInfo> GetActiveEncounters()
        {
            List<ActiveEncounterInfo> list = new List<ActiveEncounterInfo>(_active.Count);
            for (int i = 0; i < _active.Count; i++)
            {
                TrailEncounterNode n = _active[i];
                if (n == null) continue;
                list.Add(new ActiveEncounterInfo
                {
                    title = n.title,
                    kind = n.kind,
                    normX = n.normX,
                    normY = n.normY
                });
            }
            return list;
        }

        private void SpawnOne()
        {
            // Pick a spawn point not currently occupied
            Vector2? chosen = null;
            for (int attempt = 0; attempt < 20; attempt++)
            {
                Vector2 pt = SpawnPoints[Random.Range(0, SpawnPoints.Length)];
                pt.x += Random.Range(-0.018f, 0.018f);
                pt.y += Random.Range(-0.018f, 0.018f);

                bool tooClose = false;
                for (int i = 0; i < _active.Count; i++)
                {
                    if (_active[i] == null) continue;
                    if (Vector2.Distance(pt, new Vector2(_active[i].normX, _active[i].normY)) < 0.09f)
                    {
                        tooClose = true;
                        break;
                    }
                }
                if (!tooClose)
                {
                    chosen = pt;
                    break;
                }
            }
            if (!chosen.HasValue) return;

            EncounterTemplate tpl = Templates[Random.Range(0, Templates.Length)];
            GameObject go = new GameObject($"Encounter_{tpl.kind}");
            go.transform.SetParent(_container, false);
            go.transform.position = GameManager.NormToWorld(chosen.Value.x, chosen.Value.y);

            TrailEncounterNode node = go.AddComponent<TrailEncounterNode>();
            node.Init(tpl.title, tpl.kind, chosen.Value.x, chosen.Value.y, tpl.gold, tpl.supplies, tpl.recruits, tpl.morale);
            _active.Add(node);
        }
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class TrailEncounterNode : MonoBehaviour
    {
        public string title;
        public string kind;
        public float normX;
        public float normY;
        public int rewardGold;
        public int rewardSupplies;
        public int rewardRecruits;
        public int rewardMorale;
        public float triggerRadius = 1.45f;

        private SpriteRenderer _sr;
        private Vector3 _basePos;
        private Transform _hero;
        private bool _resolved;

        public void Init(string t, string k, float nx, float ny, int g, int s, int r, int m)
        {
            title = t;
            kind = k;
            normX = nx;
            normY = ny;
            rewardGold = g;
            rewardSupplies = s;
            rewardRecruits = r;
            rewardMorale = m;

            _sr = GetComponent<SpriteRenderer>();
            _sr.sortingOrder = 16;
            _sr.sprite = ProceduralSprites.CreateEncounterSprite(kind);
            _basePos = transform.position;

            HeroController hc = FindAnyObjectByType<HeroController>();
            if (hc != null) _hero = hc.transform;
        }

        private void Update()
        {
            if (_resolved || GameManager.Instance?.State == null || !GameManager.Instance.State.started) return;

            float pulse = 1f + Mathf.Sin(Time.time * 4f + _basePos.x) * 0.08f;
            float bob = Mathf.Sin(Time.time * 2.8f + _basePos.y) * 0.11f;
            transform.position = _basePos + new Vector3(0f, bob, 0f);
            transform.localScale = new Vector3(pulse, pulse, 1f);

            if (_hero == null)
            {
                HeroController hc = FindAnyObjectByType<HeroController>();
                if (hc != null) _hero = hc.transform;
            }

            if (_hero != null && Vector2.Distance(_hero.position, _basePos) <= triggerRadius)
            {
                _resolved = true;
                GameManager.Instance.CompleteTrailEncounter(title, rewardGold, rewardSupplies, rewardRecruits, rewardMorale);
                Destroy(gameObject);
            }
        }
    }
}
