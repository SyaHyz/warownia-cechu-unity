using UnityEngine;
using WarowniaCechu.Core;

namespace WarowniaCechu.World
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class LandmarkNode : MonoBehaviour
    {
        public string landmarkId;

        private SpriteRenderer _sr;
        private Vector3 _basePos;
        private bool _lastResolved;
        private string _lastGuild;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _sr.sortingOrder = 15;
        }

        private void Start()
        {
            _basePos = transform.position;
            RefreshVisual();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += RefreshVisual;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= RefreshVisual;
            }
        }

        private void Update()
        {
            if (!_lastResolved)
            {
                float bob = Mathf.Sin(Time.time * 3f + _basePos.x) * 0.1f;
                transform.position = _basePos + new Vector3(0f, 0.55f + bob, 0f);
            }
            else
            {
                transform.position = _basePos + new Vector3(0f, 0.25f, 0f);
            }
        }

        private void RefreshVisual()
        {
            GameManager gm = GameManager.Instance;
            if (gm?.State == null) return;
            bool resolved = gm.State.resolvedLandmarks.Contains(landmarkId);
            string guild = gm.State.startingGuild;
            if (_sr.sprite != null && resolved == _lastResolved && guild == _lastGuild) return;

            _lastResolved = resolved;
            _lastGuild = guild;

            if (!resolved)
            {
                _sr.sprite = ProceduralSprites.CreateDiamondMarkerSprite(
                    new Color(0.11f, 0.08f, 0.06f, 0.95f),
                    new Color(0.95f, 0.80f, 0.45f, 1f)
                );
            }
            else
            {
                Color cloth = guild switch
                {
                    "smithy" => new Color(0.48f, 0.20f, 0.16f, 1f),
                    "faith" => new Color(0.18f, 0.34f, 0.48f, 1f),
                    _ => new Color(0.20f, 0.42f, 0.27f, 1f)
                };
                _sr.sprite = ProceduralSprites.CreateBannerSprite(cloth);
            }
        }
    }
}
