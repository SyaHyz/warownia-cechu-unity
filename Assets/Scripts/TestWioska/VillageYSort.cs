using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class VillageYSort : MonoBehaviour
    {
        public bool isDynamic = false;
        public float sortOffsetY = 0f;
        public int orderBias = 0;

        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            Apply();
        }

        private void LateUpdate()
        {
            if (isDynamic) Apply();
        }

        public void Apply()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) return;
            _sr.sortingOrder = 5000 - Mathf.RoundToInt((transform.position.y + sortOffsetY) * 100f) + orderBias;
        }
    }
}
