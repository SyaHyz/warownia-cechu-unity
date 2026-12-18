using UnityEngine;

namespace WarowniaCechu.Systems
{
    /// <summary>Overlay-free floating "+2 Deski" popup spawned by machines (world-space TextMesh).</summary>
    public class FloatingWorldText : MonoBehaviour
    {
        private float _life;
        private float _duration = 1.6f;
        private TextMesh _tm;
        private Color _color;

        public static void Spawn(Vector3 worldPos, string text, Color color)
        {
            GameObject go = new GameObject("FloatingText");
            go.transform.position = worldPos;
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontSize = 64;
            tm.characterSize = 0.065f;
            tm.fontStyle = FontStyle.Bold;
            tm.color = color;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.sortingOrder = 9400;
            FloatingWorldText f = go.AddComponent<FloatingWorldText>();
            f._tm = tm;
            f._color = color;
        }

        private void Update()
        {
            _life += Time.deltaTime;
            transform.position += new Vector3(0f, 0.55f * Time.deltaTime, 0f);
            float a = Mathf.Clamp01(1f - Mathf.Max(0f, _life - _duration * 0.55f) / (_duration * 0.45f));
            Color c = _color;
            c.a = a;
            if (_tm != null) _tm.color = c;
            if (_life >= _duration) Destroy(gameObject);
        }
    }
}
