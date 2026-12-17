using UnityEngine;

namespace WarowniaCechu.World
{
    /// <summary>
    /// Deterministic 2.5D Y-axis depth sorter.
    /// Lower Y (further south / closer to camera) renders in front of higher Y (further north).
    /// Map ground sits at sortingOrder = 0; Y-sorted world objects use 1000..9000.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class YSortRenderer : MonoBehaviour
    {
        public bool isDynamic = false;
        public float ySortOffset = 0f;
        public int orderBias = 0;

        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            ApplySortOrder();
        }

        private void LateUpdate()
        {
            if (isDynamic)
            {
                ApplySortOrder();
            }
        }

        public void ApplySortOrder()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) return;
            float sortY = transform.position.y + ySortOffset;
            _sr.sortingOrder = 5000 - Mathf.RoundToInt(sortY * 100f) + orderBias;
        }
    }
}
