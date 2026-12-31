using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// What happens inside the giant wave at the very end of level 2 (claude/level-2-remake.md, part 5): Nyx tells him about her new trick, waterfalls crash through the roof, sharks leap out of the walls,
    /// the dolphins and the way over the top are the calm part (RealmWavePod.cs), then the second half, and out into the sunset over the beach.
    /// Everything is seen before it comes, and only one thing comes at a time.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Metres along the way where the flight ends and she breaks out of the wave.</summary>
        const float RideEnd = 1240f;
        /// <summary>How near something has to be for the Spin to break it or send it off.</summary>
        const float SpinHits = 3.1f;
        /// <summary>The waterfalls: metres along, side of the middle of the gap (minus = towards the beach, right). Half of the gap on easy, normal, hard.</summary>
        static readonly float[][] FallsAt = { new[] { 235f, -4.6f }, new[] { 300f, 2.4f }, new[] { 365f, -2.2f }, new[] { 860f, 2.6f }, new[] { 925f, -5.2f }, new[] { 1090f, -0.6f } }; static float FallGap => Difficulty.Of(3.3f, 2.7f, 2.3f);
        /// <summary>Metres ahead when a waterfall breaks through, how long it pushes her down (seconds), how fast.</summary>
        static float FallWarn => Difficulty.Of(105f, 84f, 74f); const float FallPush = 0.5f, FallFast = 13f;
        /// <summary>The sharks: metres along, which side they come from (1 = the wall, -1 = the open sea). Two close together come as a pair.</summary>
        static readonly float[] SharksAt = { 445f, 1f, 520f, -1f, 1006f, 1f, 1012f, -1f, 1170f, -1f, 1176f, 1f };
        /// <summary>Seconds you see one before it reaches her, how many of them it leaps, how near its teeth get her, how many shots scare it off, how big it is.</summary>
        static float SharkWarn => Difficulty.Of(3.4f, 2.7f, 2.3f); const float SharkLeap = 1.05f, SharkHits = 1.9f, SharkSize = 1.7f; const int SharkShots = 3;
        /// <summary>How fast it still follows her in the first half of its leap (metres per second).</summary>
        static float SharkTurns => Difficulty.Of(0f, 4f, 7f);

        // ----------------------------------------------------------------

        class Falls_ { public float x, gap, t = -1f; public bool hit, gone; public Transform root; public readonly List<Transform> sheets = new List<Transform>(); } readonly List<Falls_> rideFalls = new List<Falls_>();
        class Shark_ { public float x, side, t = -1f, near; public bool leapt, bit, gone; public int shots; public Transform view, jaw, tail; public Renderer glow; public Mark mark; public Vector3 at, from; public Vector2 aim; } readonly List<Shark_> sharks = new List<Shark_>();
        Material rideFallMat, sharkMat; float downT; bool dusk; const int WaveBit = 1 << 30;

        void BuildRide()
        {
            rideFallMat = new Material(Resources.Load<Shader>("Realm/RealmFall")); rideFallMat.SetTexture("_Noise", noise); rideFallMat.SetFloat("_Glow", 0.55f); sharkMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); sharkMat.SetTexture("_BaseMap", Raw("TunnelPalette", 64, 2, TextureFormat.RGBA32)); sharkMat.SetFloat("_Lift", 0.22f); sharkMat.SetFloat("_Shine", 0.5f);
            foreach (var a in FallsAt) { var f = new Falls_ { x = a[0], gap = a[1], root = new GameObject("Water through the roof").transform }; f.root.SetParent(waveRoot, false); f.root.position = WP(f.x, 0f, 0f); for (int i = 0; i < 8; i++) { var s = Piece("Water through the roof", Sheet(3.0f, 14.5f, 8, i), rideFallMat); s.SetParent(f.root, false); s.localRotation = Quaternion.Euler(0f, 90f, 0f); f.sheets.Add(s); } f.root.gameObject.SetActive(false); rideFalls.Add(f); AddGlint(WP(f.x, 5.6f, f.gap)); }
            for (int i = 0; i + 1 < SharksAt.Length; i += 2)
            {
                var s = new Shark_ { x = SharksAt[i], side = SharksAt[i + 1], view = new GameObject("Shark").transform }; s.view.SetParent(waveRoot, false); s.view.localScale = Vector3.one * SharkSize;
                Transform Part_(string n, Vector3 at) { var hinge = new GameObject(n).transform; hinge.SetParent(s.view, false); hinge.localPosition = at; var t = Spawn(n, Vector3.zero, Quaternion.identity, 1f, sharkMat).transform; Quaternion q = t.localRotation; Vector3 z = t.localScale; t.SetParent(hinge, false); t.localPosition = Vector3.zero; t.localRotation = q; t.localScale = z; return hinge; }
                Part_("SharkBody", Vector3.zero); s.tail = Part_("SharkTail", new Vector3(0f, 0.02f, 0.80f)); s.jaw = Part_("SharkJaw", new Vector3(0f, -0.13f, -1.02f)); s.glow = fx.Glow(waveRoot, Color.black, 7f); s.glow.enabled = false; s.view.gameObject.SetActive(false); sharks.Add(s);
            }
        }
        void ClearRide()
        {
            downT = 0f; foreach (var f in rideFalls) { f.t = -1f; f.hit = f.gone = false; f.root.gameObject.SetActive(false); } foreach (var s in sharks) { if (s.mark != null) marks.Remove(s.mark); s.mark = null; s.t = -1f; s.leapt = s.bit = s.gone = false; s.shots = 0; s.view.gameObject.SetActive(false); s.glow.enabled = false; }
        }
        /// <summary>From waveX on everything is there again.</summary>
        void ReadyRide()
        {
            ClearRide(); foreach (var f in rideFalls) { f.gone = f.x < waveX; int n = 0; float g = FallGap; foreach (var s in f.sheets) s.gameObject.SetActive(false); for (float z = f.gap - g - 1.35f; z > -10.5f && n < f.sheets.Count; z -= 2.45f) Put(z); for (float z = f.gap + g + 1.35f; z < 8.5f && n < f.sheets.Count; z += 2.45f) Put(z); void Put(float z) { var s = f.sheets[n++]; s.gameObject.SetActive(true); s.localPosition = new Vector3(0.25f * (n % 3), 14.2f, z); } }
            foreach (var s in sharks) { if (s.x < waveX) { s.gone = true; continue; } var k = s; s.mark = new Mark { r = 2.0f, inside = true, foe = true, pos = WP(s.x, 4f, 0f), live = () => waveS == Wave_.Fly && k.t >= 0f && !k.gone, hit = (p, d) => ShotShark(k, k.at) }; marks.Add(s.mark); }
        }

        // ---------------------------------------------------------------- the waterfalls

        void StepRideFalls(float dt, Vector3 me)
        {
            foreach (var f in rideFalls)
            {
                if (f.gone) continue; float d = f.x - waveX; if (d > FallWarn) continue; if (f.t < 0f) { f.t = 0f; f.root.gameObject.SetActive(true); fx.Play("Boom", 0.7f, 0.12f); fx.Play("Surf", 1f, 0.1f); shake = Mathf.Max(shake, 0.4f); if (TellOnce(58)) Say("Flex", "Water! Find the gap!"); }
                f.t += dt; f.root.localScale = Vector3.one; float u = Mathf.Clamp01(f.t / 0.55f), fall = u * u; int n = 0; foreach (var s in f.sheets) if (s.gameObject.activeSelf) { n++; s.localScale = new Vector3(1f, Mathf.Max(0.02f, fall), 1f); if (Mathf.Repeat(f.t + n * 0.037f, 0.11f) < dt && d < 70f) fx.Mote(WP(f.x - 0.6f, u < 1f ? 14f * (1f - fall) : Random.Range(0.1f, 1.2f), s.localPosition.z + Random.Range(-1.4f, 1.4f)), new Vector3(-Random.Range(0.5f, 3f), Random.Range(1f, 4.5f), 0f), Color.white, 0.75f, 0.55f); }
                if (d < -2.6f) { f.gone = true; f.root.gameObject.SetActive(false); foreach (var s in f.sheets) if (s.gameObject.activeSelf && Mathf.Abs(s.localPosition.z - waveP.y) > 2f) fx.Burst(WP(f.x + 1f, 4f, s.localPosition.z), Color.white, 14, 6f, 0.5f, 0.45f); continue; }
                if (f.hit || Mathf.Abs(d) > 0.9f || u < 0.7f || Mathf.Abs(waveP.y - f.gap) < FallGap - 0.2f) continue; f.hit = true; fx.Play("Surf", 1f, 0.1f); fx.Play("Pop", 0.8f); fx.Burst(me, Color.white, 44, 7f, 0.55f, 0.8f); shake = 0.7f; if (Spinning || Golden) continue; downT = FallPush; nyxRig?.Face("Sad", 0.8f); SideNip(); if (waveS != Wave_.Fly || inBlack != null) return;
            }
        }

        // ---------------------------------------------------------------- the sharks

        void ShotShark(Shark_ s, Vector3 p) { if (s.gone) return; fx.Burst(p, Color.white, 10, 4f, 0.3f, 0.4f); fx.Play("Ting", 0.6f, 0.15f, 0.04f); if (++s.shots >= SharkShots) Flee(s); }
        /// <summary>It has had enough and dives away. Nobody gets hurt.</summary>
        void Flee(Shark_ s) { if (s.gone) return; s.gone = true; if (s.mark != null) marks.Remove(s.mark); s.mark = null; s.glow.enabled = false; s.view.gameObject.SetActive(false); fx.Play("Pop", 0.9f, 0.12f); fx.Play("Surf", 0.6f, 0.15f); fx.Burst(s.at, Color.white, 40, 7f, 0.55f, 0.8f); Fill(Charge.Soul, null, s.at); }
        void StepSharks(float dt, Vector3 me)
        {
            float T = Time.time; foreach (var s in sharks)
            {
                if (s.gone) continue; float left = (s.x - waveX) / WaveSpeed; if (left > SharkWarn) continue; Vector3 was = s.at;
                if (s.t < 0f) { s.t = 0f; s.view.gameObject.SetActive(true); s.glow.enabled = true; fx.Play("Snap", 0.8f, 0.1f); fx.Play("Whoosh", 0.6f); s.at = was = Swim(s, 0f) + Vector3.left * 4f; s.view.rotation = Quaternion.LookRotation(Vector3.left); if (TellOnce(59)) Say("Nyx", "Shark! Spin!"); }
                s.t += dt; if (left > SharkLeap) { s.at = Vector3.Lerp(s.at + Vector3.right * WaveSpeed * dt, Swim(s, s.t), 1f - Mathf.Exp(-4f * dt)); if (Mathf.Repeat(s.t, 0.05f) < dt) fx.Mote(s.at + new Vector3(Random.Range(-1.5f, 1.5f), s.side < 0f ? 0.5f : 0f, s.side < 0f ? 0f : -1.2f), new Vector3(-6f, 1.5f, -s.side), Color.white, 0.55f, 0.5f); }
                else
                {
                    if (!s.leapt) { s.leapt = true; s.from = s.at; s.aim = waveP; fx.Play("Surf", 0.9f, 0.1f); fx.Play("Snap", 1f); fx.Burst(s.at, Color.white, 40, 8f, 0.6f, 0.8f); shake = Mathf.Max(shake, 0.25f); }
                    float u = 1f - left / SharkLeap; if (u < 0.5f) s.aim = Vector2.MoveTowards(s.aim, waveP, SharkTurns * dt); Vector3 to = WP(s.x, s.aim.x, s.aim.y); if (u <= 1f) s.at = Vector3.Lerp(s.from, to, u) + Vector3.up * 1.6f * Mathf.Sin(u * Mathf.PI); else { float o = u - 1f; s.at = to + (to - s.from) * o + Vector3.down * (1.6f * Mathf.PI * o + 9f * o * o); }
                    if (Mathf.Repeat(s.t, 0.04f) < dt) fx.Mote(s.at + Random.insideUnitSphere * 0.9f, Vector3.right * 2f, Color.white, 0.5f, 0.5f);
                }
                Vector3 go = dt > 0f ? (s.at - was) / dt : Vector3.right; if (go.sqrMagnitude > 1f) s.view.rotation = Quaternion.Slerp(s.view.rotation, Quaternion.LookRotation(-go.normalized), 1f - Mathf.Exp(-(s.leapt ? 11f : 8f) * dt)); s.view.position = s.at; s.tail.localRotation = Quaternion.Euler(0f, 25f * Mathf.Sin(T * (s.leapt ? 17f : 11f) + s.x), 0f); float open = s.leapt ? S(0.15f, 0.55f, 1f - left / SharkLeap) * (1f - S(1f, 1.15f, 1f - left / SharkLeap)) : 0f; s.jaw.localRotation = Quaternion.Euler(-38f * open, 0f, 0f); if (s.mark != null) s.mark.pos = s.at;
                float d = s.at.x - me.x; s.glow.enabled = d > 2f; if (s.glow.enabled) { s.glow.transform.SetPositionAndRotation(s.at + Vector3.left * 0.5f, cam.transform.rotation); LevelFx.SetGlow(s.glow, new Color(1f, 0.50f, 0.24f) * (0.42f + 0.28f * Mathf.Sin(T * (s.leapt ? 30f : 16f)))); }
                if (d < -13f || s.t > 6f) { s.gone = true; s.view.gameObject.SetActive(false); s.glow.enabled = false; if (s.mark != null) marks.Remove(s.mark); s.mark = null; continue; }
                if (s.bit || Mathf.Abs(d) > 2.2f) continue; float side = new Vector2(s.at.y - me.y, s.at.z - me.z).magnitude; if ((Spinning || Golden) && side < SpinHits) { s.bit = true; fx.Play("Ting", 0.8f); fx.Burst((s.at + me) * 0.5f, Gold, 26, 6f, 0.4f, 0.6f); continue; } if (side < SharkHits && safeT <= 0f && !noHurt) { s.bit = true; shake = 0.7f; fx.Burst(me, Color.white, 30, 6f, 0.5f, 0.7f); Hurt("Press SPIN when it leaps!"); if (waveS != Wave_.Fly || inBlack != null) return; }
            }
        }
        /// <summary>Where it swims before it leaps: ahead of her, half in the wall, or with its fin out of the sea on the open side.</summary>
        Vector3 Swim(Shark_ s, float t) { float x = waveX + 27f + 2.5f * Mathf.Sin(t * 1.7f); return s.side > 0f ? WP(x, 5.6f + 1.3f * Mathf.Sin(t * 2.1f), 5.7f) : WP(x, 0.55f + 0.25f * Mathf.Sin(t * 3f), -7.2f + 0.8f * Mathf.Sin(t * 1.9f)); }

        // ---------------------------------------------------------------- into the wave, and out of it

        /// <summary>Her new trick, told while nothing else happens.</summary>
        void SpinTalk() { Say("Nyx", "I learned a trick while I was out getting a snack."); Say("Flex", "You were getting a SNACK?"); Say("Nyx", "Press SPIN! Nothing can touch me."); }

        /// <summary>Out of the wave into the sunset, over the beach where it all started.</summary>
        void FilmSunset()
        {
            EndJar(); waveS = Wave_.End; ClearRide(); Hush(); const float In_ = 1.15f, Long = 10.2f; float x0 = waveX, y0 = waveP.x, z0 = waveP.y; bool out_ = false, boom = false; int say = 0; glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); fx.Play("Whoosh", 1f); Vector3 eye0 = camPos;
            film = new Film { time = Long, end = () => { filmFlash = 0f; waveFront.gameObject.SetActive(false); FinishBeach(); }, step = (t, dt) =>
            {
                if (t < In_)
                {
                    float k = t / In_; Vector3 p = WP(x0 + WaveSpeed * 1.25f * t, Mathf.Lerp(y0, 10.5f, k * k), Mathf.Lerp(z0, -9f, k * k)); PoseRide(p, 90f + 40f * k, 42f * k, -20f * k, "Fly", 2f); Shot(eye0 + Vector3.right * WaveSpeed * t, p + Vector3.right * 6f * (1f - k), 58f); if (dt > 0f && Mathf.Repeat(t, 0.03f) < dt) fx.Mote(p + Random.insideUnitSphere * 1.5f, Vector3.left * 8f, Color.white, 0.6f, 0.5f); filmFlash = S(0.7f, In_ - 0.05f, t); return;
                }
                if (!out_) { out_ = true; waveRoot.gameObject.SetActive(false); PlaceSea(0f); fx.StopMusic(1.5f); }
                float s = t - In_, L = Long - In_; filmFlash = 1f - S(0f, 0.55f, s); PlaceFront(Mathf.Lerp(600f, 540f, S(0f, 5f, s)), Mathf.Lerp(0.95f, 0.08f, S(0.7f, 6.5f, s))); if (dt > 0f && !boom && s > 0.15f) { boom = true; fx.Play("Boom", 1f); fx.Play("Surf", 1f); fx.Play("LevelStart", 0.8f); shake = 0.8f; }
                // Up out of the top of it, then down over the castle and the beach, the sun in front of them.
                Vector3 a = BP(new Vector3(34f, 26f, 596f)), top = BP(new Vector3(28f, 62f, 545f)), b = BP(new Vector3(-6f, 27f, 300f)); float up = Mathf.Clamp01(s / 1.7f), on = Mathf.Clamp01((s - 1.7f) / (L - 1.7f)), rise = 1f - (1f - up) * (1f - up); Vector3 Way(float q, float r) => q < 1f ? Vector3.Lerp(a, top, 1f - (1f - q) * (1f - q)) : Vector3.Lerp(top, b, 0.25f * r + 0.75f * S(0f, 1f, r)) + Vector3.up * 3f * Mathf.Sin(r * 5f) * r; Vector3 at = Way(up, on), go = up < 1f ? Vector3.Lerp(new Vector3(-0.1f, 1f, -0.7f), new Vector3(-0.1f, 0.1f, -1f), rise) : Way(1f, Mathf.Min(1f, on + 0.02f)) - Way(1f, Mathf.Max(0f, on - 0.02f)); go.Normalize();
                PoseRide(at, Mathf.Atan2(go.x, go.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(go.y, -1f, 1f)) * Mathf.Rad2Deg, 16f * Mathf.Sin(on * 6f), up < 1f ? "Fly" : "Glide", up < 1f ? 2f : 1f); if (dt > 0f && s < 1.6f) for (int i = 0; i < 2; i++) fx.Mote(at + Random.insideUnitSphere * 2.5f, new Vector3(0f, -9f, 3f), Color.white, 0.9f, 1.1f);
                if (dt > 0f && say == 0 && s > 3.4f) { say++; nyxRig?.Face("Happy", 3f); Say("Nyx", "So... snack?"); } if (dt > 0f && say == 1 && s > 5.8f) { say++; Say("Flex", "Snack."); }
                if (s < 2.5f) Shot(BP(new Vector3(18f, 17f, 486f)), Vector3.Lerp(BP(new Vector3(30f, 30f, 590f)), at, S(0f, 0.7f, s)), 50f); else { Vector3 e_ = Vector3.Lerp(new Vector3(9f, 2.6f, 9f), new Vector3(6.5f, 3f, 11.5f), S(2.5f, L, s)); Shot(at + e_, at + new Vector3(-e_.x, 0.2f, -e_.z), 48f); }
            } }; film.step(0f, 0f);
        }
    }
}
