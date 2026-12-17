using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(VillageYSort))]
    public class ChoppableTree : MonoBehaviour
    {
        public Sprite[] grownFrames;
        public Sprite stumpSprite;
        public float regrowSeconds = 18f;
        public float animFps = 8f;

        public bool IsGrown => _isGrown;
        public bool IsReserved => _reservedBy != null;

        private SpriteRenderer _sr;
        private CircleCollider2D _col;
        private VillageYSort _ySort;
        private bool _isGrown = true;
        private float _regrowTimer;
        private float _animTimer;
        private int _frameIndex;
        private GameObject _reservedBy;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _col = GetComponent<CircleCollider2D>();
            _ySort = GetComponent<VillageYSort>();
            _frameIndex = Mathf.Abs(Mathf.RoundToInt(transform.position.x * 13f + transform.position.y * 7f)) % Mathf.Max(1, grownFrames != null ? grownFrames.Length : 1);
            ApplyVisualState();
        }

        private void Update()
        {
            if (_isGrown)
            {
                if (grownFrames != null && grownFrames.Length > 1)
                {
                    _animTimer += Time.deltaTime;
                    if (_animTimer >= 1f / animFps)
                    {
                        _animTimer -= 1f / animFps;
                        _frameIndex = (_frameIndex + 1) % grownFrames.Length;
                        _sr.sprite = grownFrames[_frameIndex];
                    }
                }
            }
            else
            {
                _regrowTimer -= Time.deltaTime;
                if (_regrowTimer <= 0f)
                {
                    Regrow();
                }
            }
        }

        public bool TryReserve(GameObject worker)
        {
            if (!_isGrown || (_reservedBy != null && _reservedBy != worker)) return false;
            _reservedBy = worker;
            return true;
        }

        public void ReleaseReservation(GameObject worker)
        {
            if (_reservedBy == worker) _reservedBy = null;
        }

        public bool ChopDown()
        {
            if (!_isGrown) return false;
            _isGrown = false;
            _reservedBy = null;
            _regrowTimer = regrowSeconds;
            ApplyVisualState();
            VillageGameManager.Instance?.SpawnDust(transform.position + new Vector3(0f, -0.8f, 0f));
            return true;
        }

        private void Regrow()
        {
            _isGrown = true;
            _reservedBy = null;
            ApplyVisualState();
            VillageGameManager.Instance?.SpawnDust(transform.position + new Vector3(0f, -0.7f, 0f));
        }

        private void ApplyVisualState()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_col == null) _col = GetComponent<CircleCollider2D>();

            if (_isGrown)
            {
                if (grownFrames != null && grownFrames.Length > 0)
                    _sr.sprite = grownFrames[_frameIndex % grownFrames.Length];
                if (_col != null)
                {
                    _col.enabled = true;
                    _col.radius = 0.36f;
                }
            }
            else
            {
                if (stumpSprite != null) _sr.sprite = stumpSprite;
                if (_col != null)
                {
                    _col.enabled = true;
                    _col.radius = 0.24f;
                }
            }
            _ySort?.Apply();
        }
    }
}
