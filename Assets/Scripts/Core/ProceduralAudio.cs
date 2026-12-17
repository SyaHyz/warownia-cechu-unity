using UnityEngine;

namespace WarowniaCechu.Core
{
    /// <summary>
    /// Procedural dark-fantasy SFX generator + dedicated medieval overworld background music player.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class ProceduralAudio : MonoBehaviour
    {
        public static ProceduralAudio Instance { get; private set; }

        [Header("Medieval Overworld Music (Auto-assigned by WarowniaSceneBuilder)")]
        public AudioClip overworldMusic;
        [Range(0f, 1f)] public float musicVolume = 0.42f;
        public float musicFadeSpeed = 1.4f;

        private AudioSource _source;
        private AudioSource _musicSource;
        private AudioClip _stepClip;
        private AudioClip _coinClip;
        private AudioClip _parchmentClip;
        private AudioClip _questChordClip;
        private AudioClip _buildClip;
        private AudioClip _errorClip;
        private float _lastStepTime;

        public bool SoundEnabled { get; set; } = true;
        public bool MusicEnabled { get; set; } = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;

            // Dedicated 2D looping AudioSource for medieval background music
            GameObject musicGo = new GameObject("OverworldMusicSource");
            musicGo.transform.SetParent(transform, false);
            _musicSource = musicGo.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;
            _musicSource.priority = 64;
            _musicSource.volume = 0f;

            _stepClip = CreateTone("Step", 0.055f, 95f, 42f, 0.14f, WaveType.Triangle);
            _parchmentClip = CreateTone("Parchment", 0.09f, 270f, 155f, 0.18f, WaveType.Triangle);
            _errorClip = CreateTone("Error", 0.10f, 98f, 88f, 0.12f, WaveType.Square);
            _coinClip = CreateArpeggio("Coin", new[] { 1046.5f, 1318.5f, 1567.98f }, 0.045f, 0.22f, 0.16f, WaveType.Sine);
            _questChordClip = CreateArpeggio("QuestChord", new[] { 293.66f, 349.23f, 440f, 587.33f }, 0.075f, 0.55f, 0.20f, WaveType.Triangle);
            _buildClip = CreateArpeggio("Build", new[] { 196f, 293.66f, 392f }, 0.06f, 0.32f, 0.18f, WaveType.Triangle);
        }

        private void Start()
        {
            StartOverworldMusicIfReady();
        }

        private void Update()
        {
            if (_musicSource == null) return;

            bool shouldPlay = SoundEnabled && MusicEnabled && overworldMusic != null;
            if (shouldPlay && !_musicSource.isPlaying)
            {
                _musicSource.clip = overworldMusic;
                _musicSource.Play();
            }

            float targetVol = shouldPlay ? musicVolume : 0f;
            _musicSource.volume = Mathf.MoveTowards(_musicSource.volume, targetVol, musicFadeSpeed * Time.unscaledDeltaTime);

            if (!shouldPlay && _musicSource.isPlaying && _musicSource.volume <= 0.002f)
            {
                _musicSource.Pause();
            }
        }

        public void StartOverworldMusicIfReady()
        {
            if (_musicSource == null || overworldMusic == null) return;
            if (_musicSource.clip != overworldMusic)
            {
                _musicSource.clip = overworldMusic;
            }
            if (SoundEnabled && MusicEnabled && !_musicSource.isPlaying)
            {
                _musicSource.volume = 0f;
                _musicSource.Play();
            }
        }

        public void PlayStep()
        {
            if (!SoundEnabled || Time.unscaledTime - _lastStepTime < 0.30f) return;
            _lastStepTime = Time.unscaledTime;
            _source.pitch = Random.Range(0.92f, 1.08f);
            _source.PlayOneShot(_stepClip, 0.65f);
        }

        public void PlayCoin() => PlayClip(_coinClip, 0.85f);
        public void PlayParchment() => PlayClip(_parchmentClip, 0.85f);
        public void PlayQuestChord() => PlayClip(_questChordClip, 0.9f);
        public void PlayBuild() => PlayClip(_buildClip, 0.9f);
        public void PlayError() => PlayClip(_errorClip, 0.7f);

        private void PlayClip(AudioClip clip, float volume)
        {
            if (!SoundEnabled || clip == null || _source == null) return;
            _source.pitch = 1f;
            _source.PlayOneShot(clip, volume);
        }

        private enum WaveType { Sine, Triangle, Square }

        private static float SampleWave(WaveType type, float phase)
        {
            float p = phase % 1f;
            switch (type)
            {
                case WaveType.Triangle:
                    return 4f * Mathf.Abs(p - 0.5f) - 1f;
                case WaveType.Square:
                    return p < 0.5f ? 0.6f : -0.6f;
                default:
                    return Mathf.Sin(p * Mathf.PI * 2f);
            }
        }

        private static AudioClip CreateTone(string name, float duration, float startFreq, float endFreq, float volume, WaveType wave)
        {
            const int sampleRate = 22050;
            int length = Mathf.Max(1, Mathf.RoundToInt(duration * sampleRate));
            float[] data = new float[length];
            float phase = 0f;

            for (int i = 0; i < length; i++)
            {
                float t = i / (float)length;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += freq / sampleRate;
                float env = Mathf.Pow(1f - t, 1.8f);
                data[i] = SampleWave(wave, phase) * env * volume;
            }

            AudioClip clip = AudioClip.Create(name, length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateArpeggio(string name, float[] freqs, float noteDelay, float noteLen, float volume, WaveType wave)
        {
            const int sampleRate = 22050;
            float totalDur = noteDelay * (freqs.Length - 1) + noteLen;
            int length = Mathf.Max(1, Mathf.RoundToInt(totalDur * sampleRate));
            float[] data = new float[length];

            for (int n = 0; n < freqs.Length; n++)
            {
                int startSample = Mathf.RoundToInt(n * noteDelay * sampleRate);
                int noteSamples = Mathf.RoundToInt(noteLen * sampleRate);
                float phase = 0f;
                float freq = freqs[n];

                for (int i = 0; i < noteSamples && startSample + i < length; i++)
                {
                    float t = i / (float)noteSamples;
                    phase += freq / sampleRate;
                    float env = Mathf.Min(1f, i / 120f) * Mathf.Pow(1f - t, 2f);
                    data[startSample + i] += SampleWave(wave, phase) * env * volume;
                }
            }

            AudioClip clip = AudioClip.Create(name, length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
