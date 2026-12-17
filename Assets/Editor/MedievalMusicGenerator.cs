#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace WarowniaCechu.Editor
{
    /// <summary>
    /// Synthesizes a seamlessly-looping stereo medieval D-Dorian overworld music track
    /// (lute, celtic harp, wooden flute, hurdy-gurdy/cello drone, bodhran frame drum, hall reverb)
    /// and writes it to Assets/Audio/medieval_overworld.wav with proper Unity AudioImporter settings.
    /// </summary>
    public static class MedievalMusicGenerator
    {
        public const string OutputAssetPath = "Assets/Audio/medieval_overworld.wav";
        private const int SampleRate = 44100;
        private const float Bpm = 104f; // 6/8 medieval ballad pulse (eighth note = 60 / (104 * 2) = 0.28846s)

        [MenuItem("Warownia Cechu/Wygeneruj Muzykę Medieval (WAV)")]
        public static void GenerateAndImportMenu()
        {
            GenerateAndImport(true);
        }

        public static AudioClip GenerateAndImport(bool showDialog = false)
        {
            string fullDir = Path.Combine(Application.dataPath, "Audio");
            if (!Directory.Exists(fullDir)) Directory.CreateDirectory(fullDir);
            string fullPath = Path.Combine(fullDir, "medieval_overworld.wav");

            float eighthDur = 60f / (Bpm * 2f); // ~0.28846 s
            float barDur = eighthDur * 6f;      // 6/8 bar ~1.73077 s
            const int totalBars = 32;           // ~55.38 s seamless loop
            float loopDur = totalBars * barDur;
            int loopSamples = Mathf.RoundToInt(loopDur * SampleRate);
            int tailSamples = Mathf.RoundToInt(2.8f * SampleRate);
            int renderSamples = loopSamples + tailSamples;

            float[] left = new float[renderSamples];
            float[] right = new float[renderSamples];

            // D Dorian chord progression across 32 bars (root MIDI + chord intervals)
            // Section A (0..15): Intimate Slavic road ballad
            // Section B (16..31): Fuller heroic Witcher/Thronebreaker overworld theme
            int[][] chords = new int[][]
            {
                // A1 (bars 0..7): Dm - C - Dm - Am | F - C - G - Dm
                new[] { 50, 57, 62, 65 }, // 0  Dm
                new[] { 48, 55, 60, 64 }, // 1  C
                new[] { 50, 57, 62, 65 }, // 2  Dm
                new[] { 45, 52, 57, 60 }, // 3  Am
                new[] { 53, 57, 60, 65 }, // 4  F
                new[] { 48, 55, 60, 64 }, // 5  C
                new[] { 43, 50, 55, 59 }, // 6  G
                new[] { 50, 57, 62, 65 }, // 7  Dm

                // A2 (bars 8..15): Dm - C - F - C | Dm - G - Am - Dm
                new[] { 50, 57, 62, 65 }, // 8  Dm
                new[] { 48, 55, 60, 64 }, // 9  C
                new[] { 53, 57, 60, 65 }, // 10 F
                new[] { 48, 55, 60, 64 }, // 11 C
                new[] { 50, 57, 62, 65 }, // 12 Dm
                new[] { 43, 50, 55, 59 }, // 13 G
                new[] { 45, 52, 57, 60 }, // 14 Am
                new[] { 50, 57, 62, 65 }, // 15 Dm

                // B1 (bars 16..23): Dm - F - C - G | Dm - F - Am - Dm
                new[] { 50, 57, 62, 65 }, // 16 Dm
                new[] { 53, 57, 60, 65 }, // 17 F
                new[] { 48, 55, 60, 64 }, // 18 C
                new[] { 43, 50, 55, 59 }, // 19 G
                new[] { 50, 57, 62, 65 }, // 20 Dm
                new[] { 53, 57, 60, 65 }, // 21 F
                new[] { 45, 52, 57, 60 }, // 22 Am
                new[] { 50, 57, 62, 65 }, // 23 Dm

                // B2 (bars 24..31): G - Dm - C - Am | F - C - Am - Dm
                new[] { 43, 50, 55, 59 }, // 24 G
                new[] { 50, 57, 62, 65 }, // 25 Dm
                new[] { 48, 55, 60, 64 }, // 26 C
                new[] { 45, 52, 57, 60 }, // 27 Am
                new[] { 53, 57, 60, 65 }, // 28 F
                new[] { 48, 55, 60, 64 }, // 29 C
                new[] { 45, 52, 57, 60 }, // 30 Am
                new[] { 50, 57, 62, 65 }, // 31 Dm
            };

            System.Random rng = new System.Random(1386);

            // 1. Warm Hurdy-Gurdy / Bowed Cello Open-Fifth Drone (D2 + A2)
            RenderDrone(left, right, loopSamples, barDur, totalBars);

            // 2. Medieval Lute (Karplus-Strong plucked strings across all 32 bars)
            int[] arpeggioA = { 0, 1, 2, 3, 2, 1 };
            int[] arpeggioB = { 0, 2, 3, 1, 3, 2 };

            for (int bar = 0; bar < totalBars; bar++)
            {
                int[] ch = chords[bar];
                bool isB = bar >= 16 && bar < 30;
                int[] pat = isB ? arpeggioB : arpeggioA;
                float barTime = bar * barDur;

                // Soft bass strum on beat 1
                AddPluck(left, right, MidiToFreq(ch[0] - 12), barTime, barDur * 1.15f, isB ? 0.24f : 0.19f, -0.18f, 0.9978f, false, rng);

                if (isB)
                {
                    // Gentle lute chord roll on beat 1 and beat 4
                    for (int k = 0; k < ch.Length; k++)
                    {
                        float roll = k * 0.016f;
                        AddPluck(left, right, MidiToFreq(ch[k]), barTime + roll, barDur * 0.72f, 0.11f, -0.24f + k * 0.05f, 0.9968f, false, rng);
                    }
                }

                for (int step = 0; step < 6; step++)
                {
                    float jitter = (float)(rng.NextDouble() - 0.5) * 0.008f;
                    float t = barTime + step * eighthDur + jitter;
                    if (t < 0f) t = 0f;
                    int noteMidi = ch[pat[step]];
                    float vel = (step == 0 || step == 3) ? 0.19f : 0.135f;
                    if (bar >= 30) vel *= 0.85f;
                    AddPluck(left, right, MidiToFreq(noteMidi), t, eighthDur * 3.8f, vel, -0.22f, 0.9969f, false, rng);
                }

                // 3. Celtic Harp sparkles in Section B & A2 turnaround
                if ((bar >= 16 && bar < 30) || bar == 11 || bar == 15)
                {
                    int[] harpNotes = { ch[1] + 12, ch[2] + 12, ch[3] + 12 };
                    for (int h = 0; h < 3; h++)
                    {
                        float ht = barTime + (h * 2 + 1) * eighthDur;
                        AddPluck(left, right, MidiToFreq(harpNotes[h]), ht, eighthDur * 5.2f, 0.085f, 0.28f, 0.9983f, true, rng);
                    }
                }

                // 4. Soft Bodhran Frame Drum pulse in Section B (bars 16..29)
                if (bar >= 16 && bar < 30)
                {
                    float dyn = (bar == 16 || bar == 29) ? 0.65f : 1.0f;
                    AddBodhran(left, right, barTime + 0f * eighthDur, 0.24f * dyn, true, rng);
                    AddBodhran(left, right, barTime + 2f * eighthDur, 0.10f * dyn, false, rng);
                    AddBodhran(left, right, barTime + 3f * eighthDur, 0.17f * dyn, true, rng);
                    AddBodhran(left, right, barTime + 5f * eighthDur, 0.11f * dyn, false, rng);
                }
            }

            // 5. Expressive Wooden Medieval Flute Melody (D Dorian)
            // Format: (startEighth, durationEighths, midiNote, gain)
            var melody = new (float start, float dur, int midi, float gain)[]
            {
                // Intro silence bars 0..3 -> Flute enters smoothly at bar 4 (eighth 24)
                // Phrase A1 (bars 4..7): F - C - G - Dm
                (24, 3f, 69, 0.18f), (27, 2f, 72, 0.17f), (29, 1f, 74, 0.16f), // bar 4: A4 - C5 - D5
                (30, 3f, 72, 0.18f), (33, 2f, 69, 0.16f), (35, 1f, 67, 0.15f), // bar 5: C5 - A4 - G4
                (36, 3f, 71, 0.18f), (39, 2f, 69, 0.16f), (41, 1f, 67, 0.15f), // bar 6: B4(Dorian!) - A4 - G4
                (42, 5.5f, 62, 0.17f),                                          // bar 7: D4 rest

                // Phrase A2 (bars 8..15): lyrical theme
                (48, 2f, 62, 0.18f), (50, 1f, 65, 0.17f), (51, 2f, 69, 0.19f), (53, 1f, 67, 0.17f), // bar 8: D4 F4 A4 G4
                (54, 3f, 67, 0.18f), (57, 2f, 64, 0.16f), (59, 1f, 67, 0.16f),                       // bar 9: G4 E4 G4
                (60, 3f, 69, 0.19f), (63, 1.5f, 72, 0.18f), (64.5f, 1.5f, 74, 0.18f),                // bar 10: A4 C5 D5
                (66, 4.5f, 72, 0.18f), (70.5f, 1.5f, 69, 0.16f),                                      // bar 11: C5 A4
                (72, 2f, 74, 0.20f), (74, 1f, 72, 0.18f), (75, 2f, 69, 0.18f), (77, 1f, 65, 0.16f),  // bar 12: D5 C5 A4 F4
                (78, 3f, 71, 0.19f), (81, 2f, 69, 0.17f), (83, 1f, 67, 0.16f),                        // bar 13: B4 A4 G4
                (84, 3f, 64, 0.17f), (87, 2f, 67, 0.17f), (89, 1f, 69, 0.17f),                        // bar 14: E4 G4 A4
                (90, 5.2f, 62, 0.17f),                                                                 // bar 15: D4

                // Phrase B1 (bars 16..23): Heroic soaring Dorian refrain
                (96, 2f, 74, 0.22f), (98, 1f, 76, 0.21f), (99, 2f, 77, 0.23f), (101, 1f, 76, 0.20f),  // bar 16: D5 E5 F5 E5
                (102, 3f, 74, 0.21f), (105, 2f, 72, 0.20f), (107, 1f, 69, 0.18f),                      // bar 17: D5 C5 A4
                (108, 2f, 72, 0.21f), (110, 1f, 74, 0.21f), (111, 2f, 76, 0.22f), (113, 1f, 74, 0.20f),// bar 18: C5 D5 E5 D5
                (114, 3f, 71, 0.21f), (117, 2f, 69, 0.19f), (119, 1f, 67, 0.18f),                      // bar 19: B4 A4 G4
                (120, 2f, 69, 0.21f), (122, 1f, 72, 0.21f), (123, 3f, 74, 0.23f),                      // bar 20: A4 C5 D5
                (126, 2f, 77, 0.23f), (128, 1f, 76, 0.21f), (129, 2f, 74, 0.21f), (131, 1f, 72, 0.20f),// bar 21: F5 E5 D5 C5
                (132, 3f, 76, 0.21f), (135, 2f, 72, 0.19f), (137, 1f, 69, 0.18f),                      // bar 22: E5 C5 A4
                (138, 5.2f, 74, 0.21f),                                                                 // bar 23: D5

                // Phrase B2 (bars 24..30): Noble descent back to peaceful road
                (144, 3f, 79, 0.22f), (147, 2f, 76, 0.20f), (149, 1f, 74, 0.19f),                      // bar 24: G5 E5 D5
                (150, 3f, 77, 0.21f), (153, 2f, 74, 0.20f), (155, 1f, 72, 0.19f),                      // bar 25: F5 D5 C5
                (156, 3f, 76, 0.20f), (159, 2f, 72, 0.19f), (161, 1f, 69, 0.18f),                      // bar 26: E5 C5 A4
                (162, 3f, 72, 0.19f), (165, 2f, 69, 0.18f), (167, 1f, 67, 0.17f),                      // bar 27: C5 A4 G4
                (168, 3f, 69, 0.19f), (171, 2f, 72, 0.18f), (173, 1f, 69, 0.17f),                      // bar 28: A4 C5 A4
                (174, 3f, 67, 0.18f), (177, 2f, 64, 0.16f), (179, 1f, 62, 0.15f),                      // bar 29: G4 E4 D4
                (180, 4.5f, 64, 0.15f), (184.5f, 1.5f, 62, 0.14f),                                      // bar 30: E4 D4
                (186, 5.0f, 62, 0.14f)                                                                  // bar 31: D4 gentle resolve
            };

            foreach (var n in melody)
            {
                AddWoodenFlute(left, right, MidiToFreq(n.midi), n.start * eighthDur, n.dur * eighthDur, n.gain, 0.08f, rng);
            }

            // 6. Apply warm stereo Medieval Hall Reverb
            ApplyStereoHallReverb(left, right, 0.30f);

            // 7. Seamless loop wrap-around: fold reverb tail after loopSamples back onto start
            float[] finalL = new float[loopSamples];
            float[] finalR = new float[loopSamples];
            for (int i = 0; i < loopSamples; i++)
            {
                finalL[i] = left[i];
                finalR[i] = right[i];
            }
            for (int i = 0; i < tailSamples && i < loopSamples; i++)
            {
                float fadeOut = 1f - (i / (float)tailSamples);
                finalL[i] += left[loopSamples + i] * fadeOut;
                finalR[i] += right[loopSamples + i] * fadeOut;
            }

            // 8. Soft-warm saturation & normalize to -2.2 dBFS
            float peak = 0.001f;
            for (int i = 0; i < loopSamples; i++)
            {
                finalL[i] = (float)Math.Tanh(finalL[i] * 1.15f);
                finalR[i] = (float)Math.Tanh(finalR[i] * 1.15f);
                peak = Mathf.Max(peak, Mathf.Abs(finalL[i]), Mathf.Abs(finalR[i]));
            }
            float norm = 0.78f / peak;
            for (int i = 0; i < loopSamples; i++)
            {
                finalL[i] *= norm;
                finalR[i] *= norm;
            }

            WriteStereoWav16(fullPath, finalL, finalR, SampleRate);
            AssetDatabase.ImportAsset(OutputAssetPath, ImportAssetOptions.ForceUpdate);

            // Configure Unity AudioImporter properly for looping 2D stereo BGM
            AudioImporter importer = AssetImporter.GetAtPath(OutputAssetPath) as AudioImporter;
            if (importer != null)
            {
                importer.forceToMono = false;
                importer.loadInBackground = true;
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.Streaming;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.75f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }

            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(OutputAssetPath);
            Debug.Log($"[Warownia Cechu] Wygenerowano muzykę medieval: {OutputAssetPath} ({loopDur:F1}s, 44.1kHz stereo).");

            if (showDialog)
            {
                EditorUtility.DisplayDialog(
                    "Muzyka Medieval Gotowa!",
                    $"Wygenerowano pętlę muzyczną ({loopDur:F1}s, D-Dorian: lutnia, harfa, flet, burdon, bodhrán) w {OutputAssetPath}.",
                    "Super!"
                );
            }
            return clip;
        }

        private static float MidiToFreq(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

        private static void RenderDrone(float[] left, float[] right, int loopSamples, float barDur, int totalBars)
        {
            float fD2 = MidiToFreq(38); // D2 = 73.42 Hz
            float fA2 = MidiToFreq(45); // A2 = 110.00 Hz
            float fD3 = MidiToFreq(50); // D3 = 146.83 Hz
            float twoPi = Mathf.PI * 2f;
            float lpL = 0f, lpR = 0f;
            float alpha = 0.048f; // warm lowpass around ~350 Hz

            for (int i = 0; i < loopSamples; i++)
            {
                float t = i / (float)SampleRate;
                float loopPhase = i / (float)loopSamples; // 0..1 exact periodic envelope for zero-click loop
                float breath = 0.72f + 0.28f * Mathf.Sin(loopPhase * twoPi * 4f);
                // Slightly fuller in Section B
                float sectionBoost = (loopPhase >= 0.48f && loopPhase <= 0.92f) ? 1.25f : 0.92f;
                float env = 0.085f * breath * sectionBoost;

                // Harmonic-rich bowed tones (fundamental + 2nd + 3rd + 4th)
                float d2 = Mathf.Sin(twoPi * fD2 * t)
                         + 0.48f * Mathf.Sin(twoPi * fD2 * 2f * t)
                         + 0.22f * Mathf.Sin(twoPi * fD2 * 3f * t)
                         + 0.10f * Mathf.Sin(twoPi * fD2 * 4f * t);

                float a2 = Mathf.Sin(twoPi * (fA2 * 1.0008f) * t)
                         + 0.36f * Mathf.Sin(twoPi * (fA2 * 2.0016f) * t)
                         + 0.14f * Mathf.Sin(twoPi * (fA2 * 3.0024f) * t);

                float d3 = Mathf.Sin(twoPi * (fD3 * 0.9994f) * t) * 0.35f;

                float rawL = (d2 * 0.62f + a2 * 0.42f + d3 * 0.25f) * env;
                float rawR = (d2 * 0.58f + a2 * 0.46f + d3 * 0.30f) * env;

                lpL += alpha * (rawL - lpL);
                lpR += alpha * (rawR - lpR);
                left[i] += lpL;
                right[i] += lpR;
            }
        }

        private static void AddPluck(
            float[] left, float[] right, float freq, float startTime, float dur,
            float gain, float pan, float damping, bool brightHarp, System.Random rng)
        {
            int startIdx = Mathf.RoundToInt(startTime * SampleRate);
            int length = Mathf.RoundToInt(dur * SampleRate);
            int delayLen = Mathf.Max(8, Mathf.RoundToInt(SampleRate / freq));
            float[] ring = new float[delayLen];

            // Warm plucked gut-string excitation (smoothed noise + fundamental)
            float prev = 0f;
            float smooth = brightHarp ? 0.55f : 0.34f;
            for (int k = 0; k < delayLen; k++)
            {
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                prev = prev + smooth * (white - prev);
                float fund = Mathf.Sin(2f * Mathf.PI * k / delayLen) * (brightHarp ? 0.25f : 0.42f);
                ring[k] = prev * 0.72f + fund;
            }

            float panL = Mathf.Sqrt(0.5f * (1f - pan));
            float panR = Mathf.Sqrt(0.5f * (1f + pan));
            int ptr = 0;

            for (int i = 0; i < length; i++)
            {
                int idx = startIdx + i;
                if (idx >= left.Length) break;

                float s = ring[ptr];
                int next = (ptr + 1) % delayLen;
                // Karplus-Strong lowpass averaging filter
                ring[ptr] = 0.5f * (s + ring[next]) * damping;
                ptr = next;

                float env = 1f;
                if (i < 90) env = i / 90f; // avoid click
                else if (i > length - 1200) env = (length - i) / 1200f;

                float outS = s * gain * env;
                left[idx] += outS * panL;
                right[idx] += outS * panR;
            }
        }

        private static void AddWoodenFlute(
            float[] left, float[] right, float freq, float startTime, float dur,
            float gain, float pan, System.Random rng)
        {
            int startIdx = Mathf.RoundToInt(startTime * SampleRate);
            int length = Mathf.RoundToInt(dur * SampleRate);
            float panL = Mathf.Sqrt(0.5f * (1f - pan));
            float panR = Mathf.Sqrt(0.5f * (1f + pan));

            float phase = 0f;
            float breathLp = 0f;
            float twoPi = Mathf.PI * 2f;

            for (int i = 0; i < length; i++)
            {
                int idx = startIdx + i;
                if (idx >= left.Length) break;

                float t = i / (float)SampleRate;
                float normT = i / (float)length;

                // Expressive flute envelope (smooth 65ms attack, gentle decay, 110ms release)
                float attack = Mathf.Clamp01(t / 0.065f);
                float release = Mathf.Clamp01((dur - t) / 0.11f);
                float arch = 0.86f + 0.14f * Mathf.Sin(normT * Mathf.PI);
                float env = attack * release * arch;

                // Delayed natural vibrato (enters after 160ms)
                float vibDepth = Mathf.Clamp01((t - 0.16f) / 0.25f) * 0.0055f;
                float instFreq = freq * (1f + vibDepth * Mathf.Sin(twoPi * 4.8f * t));
                phase += (twoPi * instFreq) / SampleRate;

                // Warm wooden recorder harmonic spectrum
                float tone = Mathf.Sin(phase)
                           + 0.25f * Mathf.Sin(phase * 2f)
                           + 0.08f * Mathf.Sin(phase * 3f)
                           + 0.025f * Mathf.Sin(phase * 4f);

                // Gentle chiff / air breath noise on attack + soft continuous air
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                breathLp += 0.14f * (white - breathLp);
                float chiff = Mathf.Exp(-t * 28f) * 0.28f + 0.032f;

                float sample = (tone * 0.78f + breathLp * chiff) * env * gain;
                left[idx] += sample * panL;
                right[idx] += sample * panR;
            }
        }

        private static void AddBodhran(float[] left, float[] right, float startTime, float gain, bool accent, System.Random rng)
        {
            int startIdx = Mathf.RoundToInt(startTime * SampleRate);
            int length = Mathf.RoundToInt(0.32f * SampleRate);
            float phase = 0f;
            float noiseLp = 0f;
            float baseF = accent ? 78f : 96f;
            float endF = accent ? 48f : 62f;

            for (int i = 0; i < length; i++)
            {
                int idx = startIdx + i;
                if (idx >= left.Length) break;

                float t = i / (float)SampleRate;
                float freq = Mathf.Lerp(baseF, endF, Mathf.Clamp01(t * 7f));
                phase += (2f * Mathf.PI * freq) / SampleRate;

                float skin = Mathf.Sin(phase) + 0.22f * Mathf.Sin(phase * 1.54f);
                float skinEnv = Mathf.Clamp01(t / 0.006f) * Mathf.Exp(-t * (accent ? 9.5f : 14f));

                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                noiseLp += 0.18f * (white - noiseLp);
                float brush = noiseLp * Mathf.Exp(-t * 42f) * 0.28f;

                float s = (skin * skinEnv + brush) * gain;
                left[idx] += s * 0.72f;
                right[idx] += s * 0.69f;
            }
        }

        private static void ApplyStereoHallReverb(float[] left, float[] right, float wetMix)
        {
            int n = left.Length;
            int[] combDelaysL = { 1307, 1621, 1901, 2269 };
            int[] combDelaysR = { 1361, 1667, 1951, 2333 };
            float[] combGains = { 0.74f, 0.72f, 0.70f, 0.68f };

            float[] wetL = new float[n];
            float[] wetR = new float[n];

            for (int c = 0; c < combDelaysL.Length; c++)
            {
                RunDampedComb(left, wetL, combDelaysL[c], combGains[c], 0.35f);
                RunDampedComb(right, wetR, combDelaysR[c], combGains[c], 0.35f);
            }

            // Simple cross-feed for natural room width
            for (int i = 0; i < n; i++)
            {
                float wl = wetL[i] * 0.25f;
                float wr = wetR[i] * 0.25f;
                left[i] = left[i] * (1f - wetMix * 0.35f) + (wl * 0.80f + wr * 0.20f) * wetMix;
                right[i] = right[i] * (1f - wetMix * 0.35f) + (wr * 0.80f + wl * 0.20f) * wetMix;
            }
        }

        private static void RunDampedComb(float[] input, float[] output, int delay, float feedback, float damp)
        {
            float[] buf = new float[delay];
            int idx = 0;
            float filterStore = 0f;
            for (int i = 0; i < input.Length; i++)
            {
                float delayed = buf[idx];
                filterStore = delayed * (1f - damp) + filterStore * damp;
                buf[idx] = input[i] + filterStore * feedback;
                output[i] += delayed;
                if (++idx >= delay) idx = 0;
            }
        }

        private static void WriteStereoWav16(string path, float[] left, float[] right, int sampleRate)
        {
            int sampleCount = left.Length;
            int byteCount = sampleCount * 2 * 2; // stereo 16-bit
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + byteCount);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);           // PCM chunk size
                bw.Write((short)1);     // PCM format
                bw.Write((short)2);     // channels = stereo
                bw.Write(sampleRate);
                bw.Write(sampleRate * 4); // byte rate
                bw.Write((short)4);     // block align
                bw.Write((short)16);    // bits per sample
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(byteCount);

                for (int i = 0; i < sampleCount; i++)
                {
                    short sl = (short)Mathf.Clamp(Mathf.RoundToInt(left[i] * 32767f), -32768, 32767);
                    short sr = (short)Mathf.Clamp(Mathf.RoundToInt(right[i] * 32767f), -32768, 32767);
                    bw.Write(sl);
                    bw.Write(sr);
                }
            }
        }
    }
}
#endif
