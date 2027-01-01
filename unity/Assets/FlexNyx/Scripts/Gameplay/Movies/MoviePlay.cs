using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>The player's tune in the story, three taps to skip, and the small moments the player plays: singing the egg out, staying awake, the heartbeat, and the second half of the song. Nobody can fail them.</summary>
    public partial class MoviePlayer
    {
        // ---------------------------------------------------------------- the tune

        [System.Serializable] class Tune { public float t, beat, secs, gain; public int first, count; public string voice; public bool far; }
        struct Ring_ { public float at, len, midi, gain; public bool sing, far; }
        readonly List<Ring_> rings = new List<Ring_>(); int ringAt; AudioSource[] voices; int voiceAt; readonly float[] voiceEnd = new float[12], voiceVol = new float[12]; AudioClip box, low, high; Dictionary<string, List<Tune>> tunes; LevelFx sfx;
        void SongStart()
        {
            sfx = gameObject.GetComponent<LevelFx>(); if (sfx == null) sfx = gameObject.AddComponent<LevelFx>(); box = Resources.Load<AudioClip>(Dir + "NoteBox"); low = Resources.Load<AudioClip>(Dir + "NoteSing62"); high = Resources.Load<AudioClip>(Dir + "NoteSing69"); voices = new AudioSource[12]; for (int i = 0; i < 12; i++) { voices[i] = gameObject.AddComponent<AudioSource>(); voices[i].playOnAwake = false; }
            tunes = new Dictionary<string, List<Tune>>(); var raw = Resources.Load<TextAsset>(Dir + "tunes"); if (raw == null) return; string s = raw.text; int p = 0; while ((p = s.IndexOf("\": [", p, System.StringComparison.Ordinal)) > 0) { int q = s.LastIndexOf('"', p - 1) + 1, e = s.IndexOf(']', p); string n = s.Substring(q, p - q), body = s.Substring(p + 4, e - p - 4); var l = new List<Tune>(); int o = 0; while ((o = body.IndexOf('{', o)) >= 0) { int c = body.IndexOf('}', o); l.Add(JsonUtility.FromJson<Tune>(body.Substring(o, c - o + 1))); o = c; } tunes[n] = l; p = e; }
        }
        void SongOpen(string n)
        {
            rings.Clear(); ringAt = 0; taps.Clear(); tapAt = 0; missed = 0; waited = 0f; warmer = 0f; eyesUp = 0f; lift = 1f; rockK = 0f; good = 0; moment = Moment.None; if (tunes != null && tunes.TryGetValue(n, out var l)) foreach (var e in l) { if (n == "02_the_lullaby" && e.t > 19f && e.t < 20.5f) continue; foreach (var q in Lullaby.Part(e.first, e.count, e.secs)) rings.Add(new Ring_ { at = e.t + q.at, len = q.len, midi = q.midi, gain = e.gain, sing = e.voice == "sing", far = e.far }); } rings.Sort((x, y) => x.at.CompareTo(y.at));
            if (n == "02_the_lullaby") { var q = Lullaby.Part(0, 7, 2.3f); foreach (var k in q) taps.Add(new Tap { at = 18.35f + k.at, midi = k.midi, len = k.len }); moment = Moment.Sing; }
            if (n == "09_half_a_song") { var q = Lullaby.Part(7, 7, 4.7f); foreach (var k in q) taps.Add(new Tap { at = 17.15f + k.at, midi = k.midi, len = k.len }); moment = Moment.Finish; }
            if (MovieNight.On) missed = 9; if (n == "07_the_spark") moment = Moment.Heart; if (n == "06_the_fall") moment = Moment.Awake;
        }
        void SongPlay()
        {
            while (ringAt < rings.Count && rings[ringAt].at <= t) { var r = rings[ringAt++]; if (r.at > t - 0.4f) Voice(r.midi, r.sing, r.gain, r.len, r.far); }
            for (int i = 0; i < voices.Length; i++) if (voices[i].isPlaying) { float left = voiceEnd[i] - Time.time; if (left < 0f) voices[i].volume = Mathf.Max(0f, voiceVol[i] * (1f + left / 0.5f)); if (left < -0.5f) voices[i].Stop(); }
        }
        /// <summary>One note: the music box rings an octave up; the voice is the nearer of two sung notes, tuned.</summary>
        void Voice(float midi, bool sing, float gain, float len, bool far = false)
        {
            var clip = sing ? midi < 65.5f ? low : high : box; if (clip == null || Loud <= 0f) return; float root = sing ? midi < 65.5f ? 62f : 69f : 74f; var v = voices[voiceAt]; voiceVol[voiceAt] = Mathf.Clamp01(gain * (sing ? 1.25f : 1.5f) * (far ? 0.6f : 1f)); voiceEnd[voiceAt] = Time.time + (sing ? Mathf.Max(0.25f, len) : 6f); v.Stop(); v.clip = clip; v.pitch = Mathf.Pow(2f, ((sing ? midi : midi + 12f) - root) / 12f); v.volume = voiceVol[voiceAt]; v.Play(); voiceAt = (voiceAt + 1) % voices.Length;
        }

        // ---------------------------------------------------------------- fingers

        readonly List<Vector2> downs = new List<Vector2>(); bool held; bool skipAll, running; Vector2 heldAt;
        void Fingers()
        {
            downs.Clear(); held = false; var ts = Touchscreen.current; if (ts != null) foreach (var q in ts.touches) { if (q.press.wasPressedThisFrame) downs.Add(q.position.ReadValue()); if (q.press.isPressed) { held = true; heldAt = q.position.ReadValue(); } }
            var m = Mouse.current; if (m != null && !held) { if (m.leftButton.wasPressedThisFrame) downs.Add(m.position.ReadValue()); if (m.leftButton.isPressed) { held = true; heldAt = m.position.ReadValue(); } } var k = Keyboard.current; if (k != null) { if (k.spaceKey.wasPressedThisFrame) downs.Add(new Vector2(-1f, -1f)); if (k.spaceKey.isPressed) held = true; } var g = Gamepad.current; if (g != null) { if (g.buttonSouth.wasPressedThisFrame) downs.Add(new Vector2(-1f, -1f)); if (g.buttonSouth.isPressed) held = true; }
        }
        const string StorySeen = "StorySeen"; bool jumped;
        /// <summary>Only after the whole opening has been seen once on this phone, and never in the scene where Nyx turns gold.</summary>
        /// <summary>Three taps skip, but only what has played to its end before on this phone.</summary>
        bool MaySkip => PlayerPrefs.GetInt(Opening ? StorySeen : "Seen:" + list[0], 0) == 1; bool Opening => list[0].StartsWith("01"); int tapN; float tapFrom, tapHint;
        static float WordSize(float W, float H) => W > H * 0.8f ? Mathf.Min(H / 760f, W / 1200f) : W / 800f;
        void Holding()
        {
            if (MovieNight.On) { downs.Clear(); held = false; return; } Fingers(); float W = Screen.width, H = Screen.height; if (!playing && !running) return; if (tapHint > 0f) tapHint -= Time.unscaledDeltaTime;
            bool plays = running || Tapping || moment == Moment.Awake && t > 0.6f && t < 7.2f || moment == Moment.Heart && t > 6.6f && t < 14.7f; if (plays) tapN = 0; else if (downs.Count > 0 && (t > 0.5f || now > 0) && MaySkip) { float at = Time.unscaledTime; if (tapN == 0 || at - tapFrom > 1.1f) { tapN = 0; tapFrom = at; } if (++tapN == 1) tapHint = 2f; if (tapN >= 3) { tapHint = 0f; SkipNow(true); return; } } if (overlay) return;
            var k = Keyboard.current; if (k != null && k.nKey.wasPressedThisFrame && (Application.isEditor || (Application.absoluteURL ?? "").Contains("?dev"))) SkipNow(k.shiftKey.isPressed);      // for testing
        }
        /// <summary>Was the last movie skipped?</summary>
        public static bool Skipped; void SkipNow(bool all) { jumped = Skipped = true; if (all) skipAll = true; leaveRun = true; playing = false; black = overlay ? 0f : 1f; if (sound != null) sound.Stop(); foreach (var v in voices) v.Stop(); }
        bool leaveRun;
void SkipGui(float W, float H, float s) { if (tapHint <= 0f || over || !playing && !running) return; say.fontSize = Mathf.RoundToInt(27f * s); Say(new Rect(0f, H * 0.90f, W, 40f * s), "Tap 3 times to skip", say, new Color(1f, 1f, 1f, 0.92f * Mathf.Clamp01(tapHint * 3f))); }

        // ---------------------------------------------------------------- the moments

        enum Moment { None, Sing, Awake, Heart, Finish } Moment moment; class Tap { public float at, midi, len, hit = -1f; public Vector2 place; } readonly List<Tap> taps = new List<Tap>(); int tapAt, missed, good; float waited, warmer, eyesUp, lift, rockK, rockT, hint; bool lifting;
        static readonly float[] Beats = { 7.3f, 8.7f, 10.0f, 11.2f, 12.2f, 13.0f, 13.6f, 14.1f, 14.4f };
        bool Tapping => (moment == Moment.Sing || moment == Moment.Finish) && taps.Count > 0 && t > taps[0].at - 0.9f && tapAt < taps.Count;
        Matrix4x4 Rocked => rockK < 0.01f ? Matrix4x4.identity : Matrix4x4.Rotate(Quaternion.Euler(rockK * 5f * Mathf.Sin(rockT * 13f), 0f, rockK * 9f * Mathf.Sin(rockT * 13f)));
        Matrix4x4 RockAbout(Matrix4x4 m) { if (rockK < 0.01f || d.eggPlace == null || !d.eggPlace.Read(t * 24f, c3)) return m; var e = Place(c3); return e * Rocked * e.inverse * m; }

        /// <summary>Returns how fast the clock runs: while a circle waits for a tap, the movie nearly stands still.</summary>
        float PlayMoment(float s)
        {
            rockT += s; rockK = Mathf.Max(0f, rockK - s * 1.4f); warmer = Mathf.Max(0f, warmer - s * 1.1f); if (moment == Moment.None) return 1f;
            if (moment == Moment.Awake)
            {
                if (t > 7f) { eyesUp = Mathf.MoveTowards(eyesUp, 0f, s * 3f); return 1f; } if (held && t > 1f) { if (!lifting) { lifting = true; lift *= t > 2.5f ? 0.72f : 0.95f; } eyesUp = Mathf.MoveTowards(eyesUp, lift * Mathf.Clamp01((7.2f - t) / 2.5f), s * 2.2f); } else { lifting = false; eyesUp = Mathf.MoveTowards(eyesUp, 0f, s * 0.9f); } return 1f;
            }
            if (moment == Moment.Heart)
            {
                if (t > 6.9f && t < 14.6f && downs.Count > 0) { float best = 9f; foreach (var b in Beats) best = Mathf.Min(best, Mathf.Abs(t - b - 0.08f)); if (best < 0.38f) { good++; warmer = 0.75f + 0.05f * good; rockK = 0.35f; rockT = 0f; sfx.Play("Crack", 0.55f, 0.08f); sfx.Play("Ting", 0.35f); Buzz(); } else warmer = Mathf.Max(warmer, 0.2f); } return 1f;
            }
            if (!Tapping) return 1f; var next = taps[tapAt]; bool auto = missed >= 2; bool press = false; foreach (var p in downs) if (p.x < 0f || NearCircles(p)) press = true;
            if (press && next.at - t < 0.9f) { Hit(next); waited = 0f; return 1f; } if (t < next.at) return 1f; if (auto) { Hit(next); return 1f; } waited += s; if (waited > 3f) { missed++; waited = 0f; Hit(next); return 1f; } return 0.05f;
        }
        void Hit(Tap k)
        {
            k.hit = Time.time; tapAt++; Voice(k.midi, false, 0.55f, k.len); if (moment == Moment.Sing) { Voice(k.midi, true, 0.36f, Mathf.Max(0.35f, k.len)); rockK = 1f; rockT = 0f; } else Voice(k.midi - 12f, true, 0.30f, Mathf.Max(0.4f, k.len)); Buzz();
        }
        static void Buzz() { }
        bool NearCircles(Vector2 p) { p.y = Screen.height - p.y; float s = Unit; foreach (var k in taps) if (Vector2.Distance(p, k.place) < 120f * s) return true; return p.y > Screen.height * 0.45f && p.y < Screen.height * 0.92f; }
        static float Unit { get { float W = Screen.width, H = Screen.height; return W > H * 0.8f ? Mathf.Min(H / 760f, W / 1200f) : W / 800f; } }

        void MomentEffects()
        {
            if (moment == Moment.Heart && warmer > 0.05f && d.eggPlace != null && d.eggPlace.Read(t * 24f, c3)) { var e = Place(c3); var p = e.MultiplyPoint3x4(new Vector3(-0.05f, 0.95f, -0.62f)); var g = Heartglow.MainLinear(0); fx.Shine(p, 1.3f, g, 0.45f * warmer, 500f, false); var rnd = new System.Random(good); float w = 1f - Mathf.Clamp01(warmer); for (int i = 0; i < 22; i++) { var v = new Vector3((float)rnd.NextDouble() * 2f - 1f, (float)rnd.NextDouble() * 1.6f - 0.3f, -(float)rnd.NextDouble()).normalized; fx.Spark(p + v * (0.25f + w * (0.6f + (float)rnd.NextDouble())), 0.022f, warmer, g, new Vector3(0.9f, 1f, 0.85f)); } }
            if (rockK > 0.4f && moment == Moment.Sing && d.eggPlace != null && d.eggPlace.Read(t * 24f, c3)) { var p = Place(c3).MultiplyPoint3x4(new Vector3(0f, 1.1f, -0.7f)); fx.Shine(p, 0.9f, Hx("#ffd9a0"), 0.3f * (rockK - 0.4f), 300f, false); }
        }

        Texture2D dot, loop; static Texture2D Round(bool rim) { const int N = 128; var x = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var c = new Color32[N * N]; for (int i = 0; i < c.Length; i++) { float q = Vector2.Distance(new Vector2(i % N + 0.5f, i / N + 0.5f), Vector2.one * 64f) / 62f; float al = Mathf.Clamp01((1f - q) * 60f); if (rim) al *= Mathf.Clamp01((q - 0.86f) * 40f); c[i] = new Color(1f, 1f, 1f, al); } x.SetPixels32(c); x.Apply(); return x; }
        void Circle_(Vector2 p, float r, Color c, bool rim) { GUI.color = c; GUI.DrawTexture(new Rect(p.x - r, p.y - r, r * 2f, r * 2f), rim ? loop : dot); GUI.color = Color.white; }
        void MomentGui(float W, float H, float s)
        {
            if (MovieNight.On) return; if (dot == null) { dot = Round(false); loop = Round(true); } if (running) { RunGui(W, H, s); return; } if (!playing || d == null) return; bool wide = W > H * 0.8f; string words = null; float k = 0f, wy = H * (wide ? 0.60f : 0.60f);
            if (moment == Moment.Awake && t > 1.2f && t < 6.4f) { words = "Hold to stay awake"; k = Mathf.Clamp01((t - 1.2f) * 2f) * Mathf.Clamp01((6.4f - t) * 2f); wy = H * (wide ? 0.70f : 0.74f); }
            if (moment == Moment.Heart && t > 6.6f && t < 14.4f)
            {
                words = "Tap with the heartbeat"; k = Mathf.Clamp01((t - 6.6f) * 2f) * Mathf.Clamp01((14.4f - t) * 3f) * (good > 3 ? 0.5f : 1f); var p = new Vector2(W * 0.5f, H * (wide ? 0.76f : 0.71f)); float near = 9f; foreach (var b in Beats) if (b > t - 0.15f) near = Mathf.Min(near, b - t); float q = Mathf.Clamp01(1f - near / 0.9f); Circle_(p, 40f * s, new Color(0.45f, 0.95f, 0.40f, 0.35f * k + 0.35f * warmer), false); Circle_(p, 42f * s, new Color(0.86f, 1f, 0.78f, 0.9f * k), true); if (near < 0.9f) Circle_(p, (42f + 80f * (1f - q)) * s, new Color(0.86f, 1f, 0.78f, 0.8f * k * q), true); wy = p.y - 130f * s;
            }
            if ((moment == Moment.Sing || moment == Moment.Finish) && taps.Count > 0)
            {
                float a0 = taps[0].at - 0.9f, end = taps[taps.Count - 1].at + 0.9f; k = Mathf.Clamp01((t - a0) * 2.5f) * Mathf.Clamp01((end - t) * 2f); if (k > 0f)
                {
                    float mid = 0f; foreach (var q in taps) mid += q.midi; mid /= taps.Count; int n = taps.Count; float room = Mathf.Min(W * 0.82f, 900f * s), y0 = H * (wide ? 0.60f : 0.66f); var warm = moment == Moment.Finish ? new Color(1f, 0.84f, 0.35f) : new Color(0.75f, 0.92f, 1f); Vector2 was = Vector2.zero;
                    for (int i = 0; i < n; i++) { var q = taps[i]; q.place = new Vector2(W * 0.5f + room * (n > 1 ? i / (n - 1f) - 0.5f : 0f), y0 - (q.midi - mid) * 13f * s); if (i > 0) for (int z = 1; z < 8; z++) Circle_(Vector2.Lerp(was, q.place, z / 8f), 2.4f * s, new Color(1f, 1f, 1f, 0.28f * k), false); was = q.place; }
                    for (int i = 0; i < n; i++)
                    {
                        var q = taps[i]; float appear = Mathf.Clamp01((t - a0 - i * 0.04f) * 4f) * k, h = q.hit > 0f ? Mathf.Clamp01(1f - (Time.time - q.hit) / 0.5f) : 0f, r = (24f + 16f * h) * s; var c = q.hit > 0f ? warm : Color.white; Circle_(q.place, r * 1.9f, new Color(c.r, c.g, c.b, (0.10f + 0.25f * h) * appear), false); Circle_(q.place, r, new Color(c.r, c.g, c.b, (q.hit > 0f ? 0.95f : 0.45f) * appear), false);
                        if (i == tapAt) { float left = Mathf.Max(0f, q.at - t), p = 0.5f + 0.5f * Mathf.Sin(Time.time * 7f); Circle_(q.place, (30f + Mathf.Min(1f, left / 0.6f) * 60f + (left <= 0f ? 8f * p : 0f)) * s, new Color(1f, 0.92f, 0.62f, 0.95f * appear), true); }
                    }
                    words = moment == Moment.Sing ? "Tap the notes and sing with her" : "Tap the rest of the song"; if (moment == Moment.Finish && Lullaby.Own) words = "Tap the rest of your song"; k *= tapAt >= 3 ? 0.35f : 1f; wy = y0 + 125f * s;
                }
            }
            if (words != null && k > 0.01f) { say.fontSize = Mathf.RoundToInt(34f * s); Say(new Rect(0f, wy - 30f * s, W, 60f * s), words, say, new Color(1f, 1f, 1f, 0.92f * k)); }
        }
    }
}
