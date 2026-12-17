using System;
using UnityEngine;

namespace WarowniaCechu.TestWioska
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFrameAnimator : MonoBehaviour
    {
        public Sprite[] defaultFrames;
        public float fps = 10f;
        public bool loopDefault = true;
        public bool destroyOnFinish = false;

        private SpriteRenderer _sr;
        private Sprite[] _currentFrames;
        private bool _loop;
        private float _timer;
        private int _index;
        private Action _onComplete;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (defaultFrames != null && defaultFrames.Length > 0)
            {
                Play(defaultFrames, loopDefault, fps);
            }
        }

        public void Play(Sprite[] frames, bool loop = true, float customFps = -1f, Action onComplete = null)
        {
            if (frames == null || frames.Length == 0) return;
            if (_currentFrames == frames && _loop == loop && onComplete == null) return;

            _currentFrames = frames;
            _loop = loop;
            if (customFps > 0f) fps = customFps;
            _onComplete = onComplete;
            _index = 0;
            _timer = 0f;

            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _sr.sprite = _currentFrames[0];
        }

        private void Update()
        {
            if (_currentFrames == null || _currentFrames.Length == 0) return;

            _timer += Time.deltaTime;
            float frameDur = 1f / Mathf.Max(1f, fps);
            if (_timer < frameDur) return;

            _timer -= frameDur;
            _index++;

            if (_index >= _currentFrames.Length)
            {
                if (_loop)
                {
                    _index = 0;
                }
                else
                {
                    _index = _currentFrames.Length - 1;
                    Action cb = _onComplete;
                    _onComplete = null;
                    cb?.Invoke();
                    if (destroyOnFinish)
                    {
                        Destroy(gameObject);
                        return;
                    }
                    return;
                }
            }

            if (_sr != null) _sr.sprite = _currentFrames[_index];
        }
    }
}
