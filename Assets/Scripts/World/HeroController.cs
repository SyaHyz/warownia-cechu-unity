using UnityEngine;
using UnityEngine.EventSystems;
using WarowniaCechu.Core;

namespace WarowniaCechu.World
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class HeroController : MonoBehaviour
    {
        public float moveSpeed = 3.8f;
        public float sprintMultiplier = 1.45f;
        public float interactDistance = 2.4f;
        public float collisionRadius = 0.35f;

        private SpriteRenderer _sr;
        private Vector3? _targetPos;
        private LandmarkDef _pendingLandmark;
        private float _walkTimer;
        private string _lastGuildApplied = "";

        public LandmarkDef NearestLandmark { get; private set; }

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _sr.sortingOrder = 20;
        }

        private void Start()
        {
            SyncPositionFromState();
            RefreshHeroVisual();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += RefreshHeroVisual;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= RefreshHeroVisual;
            }
        }

        public void SyncPositionFromState()
        {
            if (GameManager.Instance?.State == null) return;
            transform.position = GameManager.NormToWorld(
                GameManager.Instance.State.heroNormX,
                GameManager.Instance.State.heroNormY
            );
            _targetPos = null;
            _pendingLandmark = null;
        }

        public void WalkToLandmark(LandmarkDef lm)
        {
            if (lm == null) return;
            Vector3 dest = GameManager.NormToWorld(lm.x, Mathf.Min(0.96f, lm.y + 0.015f));
            _targetPos = dest;
            _pendingLandmark = lm;
        }

        public void WalkToNorm(float nx, float ny)
        {
            _pendingLandmark = null;
            _targetPos = GameManager.NormToWorld(Mathf.Clamp(nx, 0.02f, 0.98f), Mathf.Clamp(ny, 0.03f, 0.97f));
            CameraFollow2D cam = FindAnyObjectByType<CameraFollow2D>();
            if (cam != null) cam.FocusOnTarget();
        }

        private void RefreshHeroVisual()
        {
            if (GameManager.Instance?.State == null) return;
            string g = GameManager.Instance.State.startingGuild;
            if (g == _lastGuildApplied && _sr.sprite != null) return;
            _lastGuildApplied = g;

            Color cloak = g switch
            {
                "smithy" => new Color(0.37f, 0.17f, 0.14f, 1f),
                "faith" => new Color(0.14f, 0.24f, 0.34f, 1f),
                _ => new Color(0.17f, 0.31f, 0.22f, 1f)
            };
            Color trim = g == "faith"
                ? new Color(0.56f, 0.80f, 0.94f, 1f)
                : new Color(0.86f, 0.69f, 0.34f, 1f);

            _sr.sprite = ProceduralSprites.CreateWitcherSprite(cloak, trim);
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.State == null || !gm.State.started) return;

            if (gm.IsModalOpen)
            {
                _targetPos = null;
                return;
            }

            // 1. Handle click-to-walk on the map
            if (Input.GetMouseButtonDown(0))
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUi && Camera.main != null)
                {
                    Vector3 worldClick = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    worldClick.z = 0f;

                    LandmarkDef clickedLm = FindLandmarkNearPoint(worldClick, 1.35f);
                    if (clickedLm != null)
                    {
                        float dist = Vector2.Distance(transform.position, GameManager.NormToWorld(clickedLm.x, clickedLm.y));
                        if (dist <= interactDistance)
                        {
                            gm.RequestOpenLandmark(clickedLm);
                        }
                        else
                        {
                            WalkToLandmark(clickedLm);
                        }
                    }
                    else
                    {
                        _pendingLandmark = null;
                        Vector2 norm = GameManager.WorldToNorm(worldClick);
                        _targetPos = GameManager.NormToWorld(norm.x, norm.y);
                    }
                }
            }

            // 2. WASD / Arrow movement (hold Shift to sprint)
            float ix = Input.GetAxisRaw("Horizontal");
            float iy = Input.GetAxisRaw("Vertical");
            bool sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float currentSpeed = sprinting ? moveSpeed * sprintMultiplier : moveSpeed;
            bool moving = false;

            if (Mathf.Abs(ix) > 0.05f || Mathf.Abs(iy) > 0.05f)
            {
                _targetPos = null;
                _pendingLandmark = null;
                Vector3 dir = new Vector3(ix, iy, 0f).normalized;
                MoveClamped(dir * currentSpeed * Time.deltaTime);
                if (ix < -0.05f) _sr.flipX = true;
                else if (ix > 0.05f) _sr.flipX = false;
                moving = true;
            }
            else if (_targetPos.HasValue)
            {
                Vector3 delta = _targetPos.Value - transform.position;
                delta.z = 0f;
                float dist = delta.magnitude;
                if (dist <= 0.14f)
                {
                    transform.position = _targetPos.Value;
                    _targetPos = null;
                }
                else
                {
                    Vector3 step = delta.normalized * Mathf.Min(dist, currentSpeed * Time.deltaTime);
                    MoveClamped(step);
                    if (delta.x < -0.05f) _sr.flipX = true;
                    else if (delta.x > 0.05f) _sr.flipX = false;
                    moving = true;
                }
            }

            // Walking bob & footsteps SFX
            if (moving)
            {
                _walkTimer += Time.deltaTime * (sprinting ? 15f : 11f);
                float bob = Mathf.Abs(Mathf.Sin(_walkTimer)) * 0.08f;
                transform.localScale = new Vector3(1f, 1f + bob * 0.45f, 1f);
                ProceduralAudio.Instance?.PlayStep();

                Vector2 norm = GameManager.WorldToNorm(transform.position);
                gm.State.heroNormX = norm.x;
                gm.State.heroNormY = norm.y;
                gm.CheckRegionDiscovery(norm.x, norm.y);
            }
            else
            {
                transform.localScale = Vector3.one;
            }

            // 3. Nearest landmark check & E hotkey
            NearestLandmark = FindLandmarkNearPoint(transform.position, interactDistance);
            if (_pendingLandmark != null && NearestLandmark != null && NearestLandmark.id == _pendingLandmark.id)
            {
                LandmarkDef toOpen = _pendingLandmark;
                _pendingLandmark = null;
                _targetPos = null;
                gm.RequestOpenLandmark(toOpen);
            }
            else if (NearestLandmark != null && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return)))
            {
                gm.RequestOpenLandmark(NearestLandmark);
            }
        }

        private void MoveClamped(Vector3 delta)
        {
            float halfW = GameManager.WorldUnitsWidth * 0.488f;
            float halfH = GameManager.WorldUnitsHeight * 0.480f;

            Vector3 cur = transform.position;
            Vector3 tryFull = cur + delta;
            tryFull.x = Mathf.Clamp(tryFull.x, -halfW, halfW);
            tryFull.y = Mathf.Clamp(tryFull.y, -halfH, halfH);
            tryFull.z = 0f;

            if (!IsBlocked(tryFull))
            {
                transform.position = tryFull;
                return;
            }

            // Smooth axis sliding along water/cliff edges
            Vector3 tryX = new Vector3(tryFull.x, cur.y, 0f);
            if (!IsBlocked(tryX))
            {
                transform.position = tryX;
                return;
            }

            Vector3 tryY = new Vector3(cur.x, tryFull.y, 0f);
            if (!IsBlocked(tryY))
            {
                transform.position = tryY;
            }
        }

        private bool IsBlocked(Vector3 worldPos)
        {
            Collider2D hit = Physics2D.OverlapCircle(worldPos, collisionRadius);
            return hit != null && !hit.isTrigger;
        }

        private LandmarkDef FindLandmarkNearPoint(Vector3 pos, float maxRadius)
        {
            GameManager gm = GameManager.Instance;
            if (gm?.Data == null) return null;
            LandmarkDef best = null;
            float bestDist = maxRadius;
            foreach (LandmarkDef lm in gm.Data.landmarks)
            {
                float d = Vector2.Distance(pos, GameManager.NormToWorld(lm.x, lm.y));
                if (d < bestDist)
                {
                    bestDist = d;
                    best = lm;
                }
            }
            return best;
        }
    }
}
