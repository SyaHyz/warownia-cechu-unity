using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    /// <summary>
    /// Soft dynamic ground shadow oriented radially away from VillageCampfire,
    /// flickering gently with firelight and scaling with tree/construction state.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(SpriteRenderer))]
    public class CampfireDynamicShadow : MonoBehaviour
    {
        public Transform campfireTarget;
        public Vector3 fallbackCampfirePos = new Vector3(0.40f, 0.55f, 0f);

        [Header("Shadow Geometry")]
        public float baseLength = 2.6f;
        public float baseWidth = 1.45f;
        public float baseAlpha = 0.58f;
        public float maxDistanceScale = 1.38f;
        public float flickerAmount = 0.045f;

        [Header("Optional State Coupling")]
        public ChoppableTree linkedTree;
        public ConstructionSite linkedSite;

        private SpriteRenderer _sr;
        private float _phase;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _phase = (transform.position.x * 1.7f + transform.position.y * 2.3f);
            ResolveCampfire();
            UpdateShadow(0f);
        }

        private void OnEnable()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            ResolveCampfire();
            UpdateShadow(0f);
        }

        private void LateUpdate()
        {
            float t = Application.isPlaying ? Time.time : 0f;
            UpdateShadow(t);
        }

        private void ResolveCampfire()
        {
            if (campfireTarget == null)
            {
                GameObject fire = GameObject.Find("VillageCampfire");
                if (fire != null) campfireTarget = fire.transform;
            }
        }

        public void UpdateShadow(float time)
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) return;

            Vector3 firePos = campfireTarget != null ? campfireTarget.position : fallbackCampfirePos;
            Vector3 anchorPos = transform.position;
            Vector2 delta = new Vector2(anchorPos.x - firePos.x, anchorPos.y - firePos.y);
            float dist = delta.magnitude;
            Vector2 dir = dist > 0.05f ? (delta / dist) : new Vector2(0.7f, 0.7f);

            // Angle pointing radially away from campfire; compress Y subtly for 2D top-down perspective
            float angleDeg = Mathf.Atan2(dir.y * 0.82f, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);

            // Slightly longer shadows further from the fire, softened in opacity at very far edges
            float distFactor = Mathf.Lerp(0.85f, maxDistanceScale, Mathf.Clamp01(dist / 10.5f));
            float fireProximityAlpha = Mathf.Lerp(1.12f, 0.78f, Mathf.Clamp01(dist / 13.0f));

            // Dynamic state multipliers (stump vs grown tree, ruin vs complete cottage)
            float stateLen = 1f;
            float stateWid = 1f;
            float stateAlpha = 1f;

            if (linkedTree != null && Application.isPlaying && !linkedTree.IsGrown)
            {
                stateLen = 0.28f;
                stateWid = 0.55f;
                stateAlpha = 0.65f;
            }
            else if (linkedSite != null)
            {
                int stage = Mathf.Clamp(linkedSite.woodDeposited, 0, 3);
                if (stage == 0) { stateLen = 0.55f; stateWid = 0.85f; stateAlpha = 0.75f; }
                else if (stage == 1) { stateLen = 0.82f; stateWid = 0.94f; stateAlpha = 0.90f; }
                else if (stage == 2) { stateLen = 0.92f; stateWid = 0.98f; stateAlpha = 0.96f; }
                else { stateLen = 1.05f; stateWid = 1.04f; stateAlpha = 1.0f; }
            }

            // Gentle organic flicker matching the campfire flame
            float flicker = 1f + flickerAmount * (Mathf.Sin(time * 5.4f + _phase) * 0.65f + Mathf.Cos(time * 8.7f - _phase) * 0.35f);

            transform.localScale = new Vector3(
                baseLength * distFactor * stateLen * flicker,
                baseWidth * stateWid * (0.98f + 0.02f * flicker),
                1f
            );

            // Prevent parent flipX on Hero/Worker from inverting world-space campfire shadow
            if (transform.parent != null && transform.parent.lossyScale.x < 0f)
            {
                Vector3 ls = transform.localScale;
                ls.x = -Mathf.Abs(ls.x);
                transform.localScale = ls;
            }

            float finalAlpha = Mathf.Clamp01(baseAlpha * fireProximityAlpha * stateAlpha * (0.94f + 0.06f * flicker));
            _sr.color = new Color(1f, 1f, 1f, finalAlpha);
        }
    }
}
