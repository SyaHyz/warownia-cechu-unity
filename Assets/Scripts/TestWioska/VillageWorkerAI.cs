using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    /// <summary>
    /// Autonomous Yellow Pawn worker spawned after completing the hut:
    /// finds a grown tree -> walks there -> chops it (with axe animation) -> carries wood overhead -> deposits at WoodStorage -> repeats!
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(VillageYSort))]
    [RequireComponent(typeof(SpriteFrameAnimator))]
    public class VillageWorkerAI : MonoBehaviour
    {
        public enum WorkerState { Searching, MovingToTree, Chopping, ReturningToStorage, Depositing }

        public float moveSpeed = 2.8f;
        public float chopDuration = 1.2f;

        [Header("Tiny Swords Yellow Pawn Animations")]
        public Sprite[] idleAxeFrames;
        public Sprite[] runAxeFrames;
        public Sprite[] chopAxeFrames;
        public Sprite[] idleWoodFrames;
        public Sprite[] runWoodFrames;

        public WorkerState CurrentState => _state;
        public int DeliveredCount => _deliveredCount;

        private SpriteRenderer _sr;
        private Rigidbody2D _rb;
        private SpriteFrameAnimator _anim;
        private VillageYSort _ySort;

        private WorkerState _state = WorkerState.Searching;
        private ChoppableTree _targetTree;
        private WoodStorage _storage;
        private float _stateTimer;
        private int _deliveredCount;
        private float _stuckTimer;
        private Vector2 _lastPos;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<SpriteFrameAnimator>();
            _ySort = GetComponent<VillageYSort>();

            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            _ySort.isDynamic = true;
            _ySort.sortOffsetY = -0.35f;
        }

        private void Start()
        {
            _storage = FindAnyObjectByType<WoodStorage>();
            _lastPos = _rb.position;
            _anim.Play(idleAxeFrames, true, 8f);
        }

        private void OnDestroy()
        {
            if (_targetTree != null) _targetTree.ReleaseReservation(gameObject);
        }

        private void Update()
        {
            switch (_state)
            {
                case WorkerState.Searching:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        FindNearestTree();
                        if (_targetTree != null)
                        {
                            _state = WorkerState.MovingToTree;
                            _anim.Play(runAxeFrames, true, 10f);
                        }
                        else
                        {
                            _stateTimer = 1.0f;
                            _anim.Play(idleAxeFrames, true, 8f);
                        }
                    }
                    break;

                case WorkerState.Chopping:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        if (_targetTree != null && _targetTree.ChopDown())
                        {
                            _targetTree = null;
                            _state = WorkerState.ReturningToStorage;
                            _anim.Play(runWoodFrames, true, 10f);
                        }
                        else
                        {
                            _targetTree = null;
                            _state = WorkerState.Searching;
                        }
                    }
                    break;

                case WorkerState.Depositing:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _state = WorkerState.Searching;
                        _stateTimer = 0.2f;
                    }
                    break;
            }
        }

        private void FixedUpdate()
        {
            if (_state == WorkerState.MovingToTree)
            {
                if (_targetTree == null || !_targetTree.IsGrown)
                {
                    _targetTree = null;
                    _state = WorkerState.Searching;
                    _rb.linearVelocity = Vector2.zero;
                    return;
                }

                Vector2 targetPos = (Vector2)_targetTree.transform.position + new Vector2(0f, -0.8f);
                Vector2 delta = targetPos - _rb.position;
                if (delta.magnitude <= 1.25f)
                {
                    _rb.linearVelocity = Vector2.zero;
                    _sr.flipX = targetPos.x < _rb.position.x;
                    _state = WorkerState.Chopping;
                    _stateTimer = chopDuration;
                    _anim.Play(chopAxeFrames, true, 9f);
                }
                else
                {
                    SteerTowards(delta);
                }
            }
            else if (_state == WorkerState.ReturningToStorage)
            {
                if (_storage == null) _storage = FindAnyObjectByType<WoodStorage>();
                if (_storage == null)
                {
                    _rb.linearVelocity = Vector2.zero;
                    return;
                }

                Vector2 targetPos = _storage.DropWorldPosition;
                Vector2 delta = targetPos - _rb.position;
                if (delta.magnitude <= 1.05f)
                {
                    _rb.linearVelocity = Vector2.zero;
                    _storage.DepositFromWorker(1);
                    _deliveredCount++;
                    _state = WorkerState.Depositing;
                    _stateTimer = 0.45f;
                    _anim.Play(idleAxeFrames, true, 8f);
                }
                else
                {
                    SteerTowards(delta);
                }
            }
            else
            {
                _rb.linearVelocity = Vector2.zero;
            }
        }

        private void SteerTowards(Vector2 delta)
        {
            Vector2 dir = delta.normalized;
            // Gentle perpendicular sidestep if momentarily blocked by a rock/stump/building corner
            if (Vector2.Distance(_rb.position, _lastPos) < 0.01f)
            {
                _stuckTimer += Time.fixedDeltaTime;
                if (_stuckTimer > 0.25f)
                {
                    Vector2 perp = new Vector2(-dir.y, dir.x);
                    dir = (dir * 0.45f + perp * 0.85f).normalized;
                }
            }
            else
            {
                _stuckTimer = 0f;
            }
            _lastPos = _rb.position;

            _rb.linearVelocity = dir * moveSpeed;
            if (dir.x < -0.05f) _sr.flipX = true;
            else if (dir.x > 0.05f) _sr.flipX = false;
        }

        private void FindNearestTree()
        {
            ChoppableTree[] all = FindObjectsByType<ChoppableTree>(FindObjectsSortMode.None);
            ChoppableTree best = null;
            float bestDist = float.MaxValue;
            foreach (ChoppableTree t in all)
            {
                if (!t.IsGrown || t.IsReserved) continue;
                float d = Vector2.Distance(transform.position, t.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = t;
                }
            }
            if (best != null && best.TryReserve(gameObject))
            {
                _targetTree = best;
            }
        }
    }
}
