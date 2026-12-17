using UnityEngine;
using UnityEngine.EventSystems;
using WarowniaCechu.Core;

namespace WarowniaCechu.World
{
    /// <summary>
    /// Physics2D-driven Hero controller with WASD + LPM click-to-walk, Sprint (Shift),
    /// smooth wall/water/building collision via Rigidbody2D + foot CircleCollider2D,
    /// and dynamic Y-axis depth sorting (YSortRenderer) so the hero hides behind buildings and trees.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(YSortRenderer))]
    public class HeroController : MonoBehaviour
    {
        public float moveSpeed = 3.2f;
        public float sprintMultiplier = 1.45f;

        private SpriteRenderer _sr;
        private Rigidbody2D _rb;
        private YSortRenderer _ySort;

        private Vector2 _moveDir;
        private Vector2? _clickTarget;
        private float _stuckTimer;
        private Vector2 _lastFixedPos;
        private float _walkTimer;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _rb = GetComponent<Rigidbody2D>();
            _ySort = GetComponent<YSortRenderer>();

            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.linearDamping = 0f;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D footCol = GetComponent<CircleCollider2D>();
            footCol.radius = 0.20f;
            footCol.offset = new Vector2(0f, -0.06f);

            _ySort.isDynamic = true;
            _ySort.ySortOffset = -0.06f;

            // Default placeholder sprite (will be replaced by custom animated character in Point 2)
            _sr.sprite = ProceduralSprites.CreateWitcherSprite(
                new Color(0.17f, 0.31f, 0.22f, 1f),
                new Color(0.86f, 0.69f, 0.34f, 1f)
            );
        }

        private void Start()
        {
            SyncPositionFromState();
            _lastFixedPos = _rb.position;
        }

        public void SyncPositionFromState()
        {
            if (GameManager.Instance?.State == null) return;
            Vector2 pos = new Vector2(GameManager.Instance.State.heroWorldX, GameManager.Instance.State.heroWorldY);
            transform.position = new Vector3(pos.x, pos.y, 0f);
            if (_rb != null) _rb.position = pos;
            _clickTarget = null;
            _ySort?.ApplySortOrder();
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.State == null) return;

            if (gm.IsModalOpen)
            {
                _moveDir = Vector2.zero;
                _clickTarget = null;
                return;
            }

            // Click-to-walk on the map
            if (Input.GetMouseButtonDown(0))
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUi && Camera.main != null)
                {
                    Vector3 worldClick = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    _clickTarget = new Vector2(worldClick.x, worldClick.y);
                    _stuckTimer = 0f;
                }
            }

            // WASD / Arrow keys override click-to-walk
            float ix = Input.GetAxisRaw("Horizontal");
            float iy = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(ix) > 0.05f || Mathf.Abs(iy) > 0.05f)
            {
                _clickTarget = null;
                _moveDir = new Vector2(ix, iy).normalized;
            }
            else if (_clickTarget.HasValue)
            {
                Vector2 delta = _clickTarget.Value - _rb.position;
                if (delta.magnitude <= 0.14f)
                {
                    _clickTarget = null;
                    _moveDir = Vector2.zero;
                }
                else
                {
                    _moveDir = delta.normalized;
                }
            }
            else
            {
                _moveDir = Vector2.zero;
            }

            // Facing & walk bob
            bool moving = _moveDir.sqrMagnitude > 0.01f;
            if (moving)
            {
                if (_moveDir.x < -0.05f) _sr.flipX = true;
                else if (_moveDir.x > 0.05f) _sr.flipX = false;

                bool sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                _walkTimer += Time.deltaTime * (sprinting ? 14f : 10f);
                float bob = Mathf.Abs(Mathf.Sin(_walkTimer)) * 0.07f;
                transform.localScale = new Vector3(1f, 1f + bob * 0.4f, 1f);
                ProceduralAudio.Instance?.PlayStep();
            }
            else
            {
                transform.localScale = Vector3.one;
            }
        }

        private void FixedUpdate()
        {
            if (_rb == null) return;

            if (GameManager.Instance != null && GameManager.Instance.IsModalOpen)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            bool sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float speed = sprinting ? moveSpeed * sprintMultiplier : moveSpeed;
            _rb.linearVelocity = _moveDir * speed;

            // Cancel click-to-walk if physically blocked by a wall/river/building
            if (_clickTarget.HasValue)
            {
                float moved = Vector2.Distance(_rb.position, _lastFixedPos);
                if (moved < 0.008f)
                {
                    _stuckTimer += Time.fixedDeltaTime;
                    if (_stuckTimer > 0.25f)
                    {
                        _clickTarget = null;
                        _moveDir = Vector2.zero;
                        _rb.linearVelocity = Vector2.zero;
                    }
                }
                else
                {
                    _stuckTimer = 0f;
                }
            }

            _lastFixedPos = _rb.position;

            if (GameManager.Instance?.State != null)
            {
                GameManager.Instance.State.heroWorldX = _rb.position.x;
                GameManager.Instance.State.heroWorldY = _rb.position.y;
            }
        }
    }
}
