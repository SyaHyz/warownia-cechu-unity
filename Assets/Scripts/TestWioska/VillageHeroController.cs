using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(VillageYSort))]
    [RequireComponent(typeof(SpriteFrameAnimator))]
    public class VillageHeroController : MonoBehaviour
    {
        public float moveSpeed = 4.2f;
        public float treeInteractRadius = 1.9f;

        [Header("Tiny Swords Blue Pawn Animations")]
        public Sprite[] idleAxeFrames;
        public Sprite[] runAxeFrames;
        public Sprite[] chopAxeFrames;
        public Sprite[] hammerFrames;
        public Sprite[] idleWoodFrames;
        public Sprite[] runWoodFrames;

        private SpriteRenderer _sr;
        private Rigidbody2D _rb;
        private SpriteFrameAnimator _anim;
        private VillageYSort _ySort;

        private Vector2 _moveInput;
        private bool _isBusy;
        private ChoppableTree _nearestTree;
        private WoodStorage _nearestStorage;
        private ConstructionSite _nearestSite;

        public bool IsBusy => _isBusy;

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
            UpdateMovementAnimation(false);
        }

        private void Update()
        {
            if (_isBusy)
            {
                _moveInput = Vector2.zero;
                return;
            }

            float ix = Input.GetAxisRaw("Horizontal");
            float iy = Input.GetAxisRaw("Vertical");
            _moveInput = new Vector2(ix, iy);
            if (_moveInput.sqrMagnitude > 1f) _moveInput.Normalize();

            bool moving = _moveInput.sqrMagnitude > 0.01f;
            if (moving)
            {
                if (_moveInput.x < -0.05f) _sr.flipX = true;
                else if (_moveInput.x > 0.05f) _sr.flipX = false;
                ProceduralAudio.Instance?.PlayStep();
            }

            UpdateMovementAnimation(moving);
            ScanNearbyInteractables();

            if (Input.GetKeyDown(KeyCode.E))
            {
                TryInteract();
            }
        }

        private void FixedUpdate()
        {
            if (_rb == null) return;
            _rb.linearVelocity = _isBusy ? Vector2.zero : _moveInput * moveSpeed;
        }

        public bool TryInteract()
        {
            if (_isBusy) return false;
            ScanNearbyInteractables();

            int carried = VillageGameManager.Instance != null ? VillageGameManager.Instance.heroCarriedWood : 0;

            // Priority 1: Deposit carried wood into Storage
            if (_nearestStorage != null && carried > 0)
            {
                _nearestStorage.DepositFromHero();
                UpdateMovementAnimation(false);
                return true;
            }

            // Priority 2: Build at Construction Site (uses carried wood or stored wood)
            if (_nearestSite != null && !_nearestSite.IsComplete)
            {
                int totalAvail = VillageGameManager.Instance != null
                    ? VillageGameManager.Instance.heroCarriedWood + VillageGameManager.Instance.storedWood
                    : 0;
                if (totalAvail > 0)
                {
                    StartBuildAction(_nearestSite);
                    return true;
                }
            }

            // Priority 3: Chop nearest grown tree
            if (_nearestTree != null && _nearestTree.IsGrown)
            {
                StartChopAction(_nearestTree);
                return true;
            }

            return false;
        }

        private void StartChopAction(ChoppableTree tree)
        {
            _isBusy = true;
            _rb.linearVelocity = Vector2.zero;
            _sr.flipX = tree.transform.position.x < transform.position.x;
            VillageHudController.Instance?.HidePrompt();

            _anim.Play(chopAxeFrames, false, 10f, () =>
            {
                if (tree != null && tree.ChopDown())
                {
                    VillageGameManager.Instance?.AddHeroCarriedWood(1);
                    ProceduralAudio.Instance?.PlayBuild();
                }
                _isBusy = false;
                UpdateMovementAnimation(false);
            });
        }

        private void StartBuildAction(ConstructionSite site)
        {
            _isBusy = true;
            _rb.linearVelocity = Vector2.zero;
            _sr.flipX = site.transform.position.x < transform.position.x;
            VillageHudController.Instance?.HidePrompt();

            _anim.Play(hammerFrames, false, 7f, () =>
            {
                if (site != null) site.TryDepositWood();
                _isBusy = false;
                UpdateMovementAnimation(false);
            });
        }

        private void UpdateMovementAnimation(bool moving)
        {
            bool carryingWood = VillageGameManager.Instance != null && VillageGameManager.Instance.heroCarriedWood > 0;
            if (carryingWood)
            {
                _anim.Play(moving ? runWoodFrames : idleWoodFrames, true, moving ? 10f : 8f);
            }
            else
            {
                _anim.Play(moving ? runAxeFrames : idleAxeFrames, true, moving ? 10f : 8f);
            }
        }

        private void ScanNearbyInteractables()
        {
            _nearestTree = null;
            _nearestStorage = null;
            _nearestSite = null;

            int carried = VillageGameManager.Instance != null ? VillageGameManager.Instance.heroCarriedWood : 0;

            // Check storage
            WoodStorage[] storages = FindObjectsByType<WoodStorage>(FindObjectsSortMode.None);
            float bestStorage = float.MaxValue;
            foreach (WoodStorage st in storages)
            {
                float d = Vector2.Distance(transform.position, st.DropWorldPosition);
                if (d <= st.interactRadius && d < bestStorage)
                {
                    bestStorage = d;
                    _nearestStorage = st;
                }
            }

            // Check construction site
            ConstructionSite[] sites = FindObjectsByType<ConstructionSite>(FindObjectsSortMode.None);
            float bestSite = float.MaxValue;
            foreach (ConstructionSite s in sites)
            {
                if (s.IsComplete) continue;
                float d = Vector2.Distance(transform.position, s.transform.position);
                if (d <= s.interactRadius && d < bestSite)
                {
                    bestSite = d;
                    _nearestSite = s;
                }
            }

            // Check grown trees
            ChoppableTree[] trees = FindObjectsByType<ChoppableTree>(FindObjectsSortMode.None);
            float bestTree = treeInteractRadius;
            foreach (ChoppableTree t in trees)
            {
                if (!t.IsGrown) continue;
                float d = Vector2.Distance(transform.position, t.transform.position + new Vector3(0f, -0.8f, 0f));
                if (d < bestTree)
                {
                    bestTree = d;
                    _nearestTree = t;
                }
            }

            // Update world-space [E] prompt
            VillageHudController hud = VillageHudController.Instance;
            if (hud == null) return;

            if (_nearestStorage != null && carried > 0)
            {
                hud.ShowPrompt(_nearestStorage.transform.position + new Vector3(0f, 1.9f, 0f), $"[E] Odłóż drewno (+{carried})");
            }
            else if (_nearestSite != null && !_nearestSite.IsComplete)
            {
                hud.ShowPrompt(_nearestSite.transform.position + new Vector3(0f, 1.5f, 0f), _nearestSite.GetPromptLabel());
            }
            else if (_nearestTree != null)
            {
                hud.ShowPrompt(_nearestTree.transform.position + new Vector3(0f, 1.2f, 0f), "[E] Ścinaj drzewo");
            }
            else
            {
                hud.HidePrompt();
            }
        }
    }
}
