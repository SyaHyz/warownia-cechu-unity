using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.World
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PickupNode : MonoBehaviour
    {
        public string pickupId;
        public string kind;
        public float collectRadius = 1.15f;

        private SpriteRenderer _sr;
        private Vector3 _basePos;
        private Transform _hero;
        private WorldPickupDef _def;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _sr.sortingOrder = 14;
        }

        private void Start()
        {
            _basePos = transform.position;
            _sr.sprite = ProceduralSprites.CreatePickupSprite(kind);

            GameManager gm = GameManager.Instance;
            if (gm?.Data != null)
            {
                _def = gm.Data.pickups.Find(p => p.id == pickupId);
                gm.OnStateChanged += SyncVisibility;
            }

            HeroController hc = FindFirstObjectByType<HeroController>();
            if (hc != null) _hero = hc.transform;
            SyncVisibility();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= SyncVisibility;
            }
        }

        private void SyncVisibility()
        {
            if (GameManager.Instance?.State == null) return;
            bool collected = GameManager.Instance.State.collectedPickups.Contains(pickupId);
            gameObject.SetActive(!collected);
        }

        private void Update()
        {
            if (_def == null || GameManager.Instance?.State == null || !GameManager.Instance.State.started) return;

            float bob = Mathf.Sin(Time.time * 3.5f + _basePos.x * 2f) * 0.08f;
            transform.position = _basePos + new Vector3(0f, bob, 0f);

            if (_hero != null && Vector2.Distance(_hero.position, _basePos) <= collectRadius)
            {
                GameManager.Instance.CollectPickup(_def);
                gameObject.SetActive(false);
            }
        }
    }
}
