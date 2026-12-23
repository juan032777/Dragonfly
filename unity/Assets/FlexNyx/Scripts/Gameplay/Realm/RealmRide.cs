using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Fast rides along a winding track, far away from the map: the mushroom slide out of the caves, the flight out of the breaking moth ship, the
    /// chase away from the Elder pike, and surfing the giant wave. One set of rules for all four: the stick moves you across the track, FIRE shoots what
    /// is in the way, JUMP jumps (slide) or gives a push (the others). Bumping costs a heart; with none left you go back to the last third, never further.
    /// </summary>
    public partial class RealmLevel
    {
        enum RideKind { Slide, Wreck, Pike, Wave }
        enum Bit_ { Gap, Spike, Shrooms, Boulder, Moth, BeamFlat, BeamTall, Junk, Bubble, Foam, Heart }
        class RideBit { public Bit_ kind; public float s, x, y, r, hp, spin; public Transform view; public bool done; }
        class Ride
        {
            public RideKind kind; public Vector3[] at; public Vector3[] dir; public float length, s, speed, x, y, vx, vy, t, slow, air, hurt, last, back, foe = 24f; public bool ground = true, over; public Transform root; public readonly List<RideBit> bits = new List<RideBit>(); public readonly Dictionary<int, Transform> pieces = new Dictionary<int, Transform>(); public readonly HashSet<int> holes = new HashSet<int>(); public int moths, bumps; public System.Action end; public Transform foeView, foeJaw; public Lamp lamp; public Transform[] friends; public string word;
        }
        Ride ride; static readonly Vector3 RideO = new Vector3(0f, 1500f, -1500f); const float RideMetre = 2f;
        float PieceLong => ride.kind == RideKind.Slide ? 6f : ride.kind == RideKind.Pike ? 12f : 10f; string PieceName => ride.kind == RideKind.Slide ? "SlidePiece" : ride.kind == RideKind.Wreck ? "WreckRib" : ride.kind == RideKind.Pike ? "SeaPiece" : "WaveWall";

        /// <summary>Starts a ride (call it while the screen is black). end runs, also in black, when it is over.</summary>
        void StartRide(RideKind kind, System.Action end)
        {
            float secs = kind == RideKind.Slide ? 38f : kind == RideKind.Wreck ? 21f : kind == RideKind.Pike ? 30f : 45f, v = (kind == RideKind.Slide ? 17f : kind == RideKind.Wreck ? 24f : kind == RideKind.Pike ? 15f : 20f) * Mathf.Lerp(1f, Difficulty.FlySpeed, 0.7f); var o = new Ride { kind = kind, end = end, speed = v, length = secs * v, root = new GameObject("Ride " + kind).transform }; ride = o; o.root.SetParent(transform, false);
            int n = Mathf.CeilToInt((o.length + 200f) / RideMetre); o.at = new Vector3[n + 1]; o.dir = new Vector3[n + 1]; Vector3 p = RideO; float wild = kind == RideKind.Wave ? 0.35f : kind == RideKind.Wreck ? 0.55f : 1f;
            for (int i = 0; i <= n; i++) { float s = i * RideMetre, yaw = (Mathf.Sin(s * 0.021f) * 38f + Mathf.Sin(s * 0.0087f + 1f) * 45f) * wild, pitch = kind == RideKind.Slide ? 13f + 8f * Mathf.Sin(s * 0.033f) : kind == RideKind.Wreck ? 5f * Mathf.Sin(s * 0.03f) : kind == RideKind.Pike ? 4f * Mathf.Sin(s * 0.04f) - (s > o.length - 60f ? 16f : 0f) : 0f; o.at[i] = p; o.dir[i] = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward; p += o.dir[i] * RideMetre; }
            Fill(o); if (place == Place.Out) { place = Place.Cave; } RideLook(); walk.Reset(o.at[0], 0f); mode = Mode.Walk; job = Job.None; bool rides = kind == RideKind.Wreck || kind == RideKind.Wave; rider?.SetVisible(rides); flexView.gameObject.SetActive(!rides); flexRig?.SetVisible(true); o.lamp = AddLamp(o.at[0], 34f, kind == RideKind.Wreck ? new Color(1f, 0.75f, 0.7f) : Color.white, 1f); hearts = Mathf.Max(hearts, 1); safeT = 0f; big_(kind); camPos = o.at[0] - o.dir[0] * 8f + Vector3.up * 4f; Pieces(); DropLoad(); aimDir = Vector3.forward;
            if (kind == RideKind.Pike) { o.foeView = new GameObject("Elder pike").transform; o.foeView.SetParent(o.root, false); Part("Pike", o.foeView, Vector3.zero, 1.15f); o.foeJaw = new GameObject("jaw").transform; o.foeJaw.SetParent(o.foeView, false); o.foeJaw.localPosition = new Vector3(0f, -0.3f, 1.8f) * 1.15f; Part("PikeJaw", o.foeJaw, Vector3.zero, 1.15f); }
            if (kind == RideKind.Slide) { o.friends = new Transform[4]; for (int i = 0; i < 4; i++) { var b = BeastLook(Critter.GlowBat); o.friends[i] = b.root; b.root.SetParent(o.root, true); } }
            void big_(RideKind k) { Big(k == RideKind.Slide ? "Whoa!" : k == RideKind.Wreck ? "Fly, Nyx!" : k == RideKind.Pike ? "Swim!" : "Hold on!"); tip = k == RideKind.Slide ? "Steer round the stone teeth, JUMP the gaps, FIRE at the mushroom walls" : k == RideKind.Wave ? "Follow the moths. Stay out of the falling foam" : k == RideKind.Pike ? "He's right behind you! Round the weeds, through the bubbles" : "Steer with your thumb. Mind the falling pieces"; tipT = 5f; fx.PlayMusic(k == RideKind.Wave ? "Infinite" : "LightDrop", 0.5f); }
        }
        void RideLook()
        {
            sky.gameObject.SetActive(ride.kind == RideKind.Wave); cam.farClipPlane = ride.kind == RideKind.Wave ? 1700f : 190f; mood = 0f; still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.15f);
            if (ride.kind == RideKind.Slide) RealmLight.Inside(cam, new Color(0.46f, 0.42f, 0.66f), new Color(0.30f, 0.26f, 0.46f), new Color(0.05f, 0.04f, 0.12f), 30f, 130f, 0.55f); else if (ride.kind == RideKind.Wreck) RealmLight.Inside(cam, new Color(0.60f, 0.62f, 0.72f), new Color(0.42f, 0.42f, 0.52f), new Color(0.40f, 0.62f, 0.80f), 40f, 165f, 0.85f); else if (ride.kind == RideKind.Pike) RealmLight.Inside(cam, new Color(0.42f, 0.66f, 0.62f), new Color(0.24f, 0.46f, 0.46f), new Color(0.05f, 0.24f, 0.27f), 16f, 95f, 0.6f); else RealmLight.Inside(cam, new Color(0.95f, 0.97f, 1f), new Color(0.72f, 0.80f, 0.86f), new Color(0.62f, 0.86f, 0.95f), 90f, 380f, 1.05f);
        }

        /// <summary>Puts things on the track. The gaps between them get shorter toward the end; one side always stays open.</summary>
        void Fill(Ride o)
        {
            var r = new System.Random(11 + (int)o.kind); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); float room = Difficulty.Room, s = 55f; int turn = 0; void Add(Bit_ k, float at, float x, float y, float rad, float hp = 1f) => o.bits.Add(new RideBit { kind = k, s = at, x = x, y = y, r = rad, hp = hp, spin = R(-90f, 90f) }); void Line(float at, float x, float y, float dx) { for (int i = 0; i < 5; i++) Add(Bit_.Moth, at + i * 2.6f, x + dx * i, y, 1.3f); }
            while (s < o.length - 40f)
            {
                float u = s / o.length, gap = Mathf.Lerp(31f, 20f, u) * room * (o.speed / 17f); int k = turn++ % 5; float side = r.Next(2) == 0 ? -1f : 1f;
                if (o.kind == RideKind.Slide)
                {
                    if (k == 0 || k == 3) { int i = Mathf.RoundToInt(s / 6f); o.holes.Add(i); if (u > 0.55f && Difficulty.Level > 0 && k == 3) o.holes.Add(i + 1); Add(Bit_.Gap, i * 6f, 0f, 0f, 0f); for (int q = 0; q < 4; q++) Add(Bit_.Moth, i * 6f - 1f + q * 2.4f, 0f, 1.5f + Mathf.Sin(q / 3f * 3.14f) * 1.3f, 1.4f); }
                    else if (k == 1) { Add(Bit_.Spike, s, side * R(0.4f, 1.6f), 0f, 1.25f); if (u > 0.35f) Add(Bit_.Spike, s + 7f, -side * R(1.4f, 2.4f), 0f, 1.1f); Line(s - 4f, -side * 1.6f, 0.9f, side * 0.4f); } else if (k == 2) Add(Bit_.Shrooms, s, 0f, 0f, 2.6f, u > 0.5f ? 5f : 3f); else { Add(Bit_.Boulder, s, -side * 1.3f, 0.8f, 1.1f); Add(Bit_.Boulder, s + 1f, side * (u > 0.5f ? 0.4f : 2.8f), 0.8f, 1.1f); Line(s + 8f, side, 0.9f, -side * 0.5f); }
                }
                else if (o.kind == RideKind.Wreck) { if (k == 0) Add(Bit_.BeamFlat, s, 0f, R(-1.5f, 2.2f), 0.9f); else if (k == 1) Add(Bit_.BeamTall, s, R(-2.4f, 2.4f), 0f, 0.9f); else if (k == 2) { for (int i = 0; i < 3; i++) Add(Bit_.Junk, s + i * 3f, R(-4.6f, 4.6f), R(-2f, 3f), 1.0f); } else if (k == 3) { Add(Bit_.BeamFlat, s, 0f, side > 0f ? 2.6f : -2.2f, 0.9f); Add(Bit_.Junk, s + 1f, R(-3f, 3f), side > 0f ? -1.4f : 1.8f, 1f); } else { Line(s, R(-3f, 3f), R(-1f, 2f), side * 0.6f); Add(Bit_.Junk, s + 4f, side * 4f, 0f, 1f); } }
                else if (o.kind == RideKind.Pike) { if (k % 2 == 0) { float x = R(-3f, 3f); Add(Bit_.BeamTall, s, x, -4.4f, 0.75f); if (u > 0.3f) Add(Bit_.BeamTall, s + 2f, x > 0f ? x - 4.4f : x + 4.4f, -4.4f, 0.75f); } else if (k == 1) for (int i = 0; i < 3; i++) Add(Bit_.Bubble, s + i * 5f, side * (2f - i), R(-1.5f, 1.5f), 1.7f); else { Add(Bit_.Boulder, s, side * 1.6f, -2.8f, 1.7f); Line(s, -side * 2f, -0.6f, 0f); } }
                else { float x = R(-2.4f, 4.6f), y = R(1.8f, 6.8f); for (int i = 0; i < 7; i++) Add(Bit_.Moth, s + i * 3f, Mathf.Lerp(x, 1.2f + 3f * Mathf.Sin(s), i / 7f), y + Mathf.Sin(i * 0.8f) * 1.2f, 1.5f); if (k == 1 || k == 3) for (int i = 0; i < 2; i++) Add(Bit_.Foam, s + 9f + i * 7f, R(-1.5f, 5f), 9.4f, 1.6f); if (k == 2) Add(Bit_.Junk, s + 12f, R(-1f, 6f), 1.4f, 1.2f); }
                s += gap;
            }
            if (o.kind == RideKind.Slide || o.kind == RideKind.Pike) Add(Bit_.Heart, o.length * 0.52f, 0f, o.kind == RideKind.Slide ? 1f : 0f, 1.6f);
        }

        void Frame(Ride o, float s, out Vector3 p, out Quaternion q) { float f = Mathf.Clamp(s / RideMetre, 0f, o.at.Length - 1.01f); int i = (int)f; p = Vector3.Lerp(o.at[i], o.at[i + 1], f - i); q = Quaternion.LookRotation(Vector3.Lerp(o.dir[i], o.dir[i + 1], f - i)); }
        static float Gutter(float x) { x = Mathf.Clamp(x, -3.6f, 3.6f); return 3.8f - Mathf.Sqrt(3.8f * 3.8f - x * x); }
        Vector3 RideAt(Ride o, float s, float x, float y) { Frame(o, s, out var p, out var q); return p + q * new Vector3(x, y, 0f); }

        /// <summary>Only the stretch in the picture exists.</summary>
        void Pieces()
        {
            float L = PieceLong; int a = Mathf.FloorToInt((ride.s - 14f) / L), b = Mathf.FloorToInt((ride.s + 135f) / L); foreach (var k in new List<int>(ride.pieces.Keys)) if (k < a) { Destroy(ride.pieces[k].gameObject); ride.pieces.Remove(k); }
            for (int i = Mathf.Max(a, -1); i <= b; i++) { if (ride.pieces.ContainsKey(i) || ride.holes.Contains(i)) continue; Vector3 p, e; Quaternion q; if (i < 0) { Frame(ride, 0f, out p, out q); p -= q * Vector3.forward * L; } else { Frame(ride, i * L, out p, out _); Frame(ride, (i + 1) * L, out e, out _); q = Quaternion.LookRotation(e - p); } var g = Spawn(PieceName, p, q, 1f); if (g == null) return; g.transform.SetParent(ride.root, true); ride.pieces[i] = g.transform; }
            foreach (var t in ride.bits)
            {
                if (t.done || t.kind == Bit_.Gap) continue; bool near = t.s < ride.s + 130f && t.s > ride.s - 8f; if (near && t.view == null) { string m = t.kind == Bit_.Spike ? "Stalactite" : t.kind == Bit_.Shrooms ? "ShroomWall" : t.kind == Bit_.Boulder ? "CaveBoulder" : t.kind == Bit_.Moth ? "Moth" : t.kind == Bit_.BeamFlat ? "WreckBeam" : t.kind == Bit_.BeamTall ? ride.kind == RideKind.Pike ? "Kelp" : "WreckBeam" : t.kind == Bit_.Bubble ? "TankGlass" : t.kind == Bit_.Foam ? "Boulder" : t.kind == Bit_.Heart ? "HeartGem" : ride.kind == RideKind.Wave ? "RottenLog" : "Crate"; Frame(ride, t.s, out _, out var q); var v = new GameObject(m).transform; v.SetParent(ride.root, false); v.rotation = q; t.view = v; if (t.kind == Bit_.Bubble) { var g = fx.Glow(v, new Color(0.6f, 1f, 1f) * 0.6f, 3f); g.transform.localPosition = Vector3.zero; } else Part(m, v, Vector3.zero, t.kind == Bit_.Moth ? 1.5f : t.kind == Bit_.Boulder ? t.r * 1.2f : t.kind == Bit_.BeamTall && ride.kind == RideKind.Pike ? 1.35f : t.kind == Bit_.Junk ? 1.5f : t.kind == Bit_.Heart ? 1.6f : 1f, t.kind == Bit_.Moth || t.kind == Bit_.Heart ? glowMat : null); PlaceBit(t); }
                if (!near && t.view != null && t.s < ride.s) { Destroy(t.view.gameObject); t.view = null; t.done = true; }
            }
        }
        void PlaceBit(RideBit t)
        {
            float y = t.y, x = t.x; float ahead = t.s - ride.s; if (t.kind == Bit_.Spike) y = 7.1f + Gutter(t.x); if (t.kind == Bit_.Boulder && ride.kind == RideKind.Slide) y = Gutter(t.x) + 0.7f; if (t.kind == Bit_.Junk && ride.kind == RideKind.Wreck) y = t.y + Mathf.Max(0f, ahead - 14f) * 0.22f; if (t.kind == Bit_.Foam) y = Mathf.Lerp(3f, 10.4f, Mathf.Clamp01(ahead / 55f)); t.view.position = RideAt(ride, t.s, x, y); if (t.kind == Bit_.BeamTall && ride.kind != RideKind.Pike) { Frame(ride, t.s, out _, out var q); t.view.rotation = q * Quaternion.Euler(0f, 0f, 90f); t.view.position = RideAt(ride, t.s, x, 1f); }
            if (t.kind == Bit_.Junk || t.kind == Bit_.Foam) t.view.Rotate(t.spin * Time.deltaTime, t.spin * 0.7f * Time.deltaTime, 0f); if (t.kind == Bit_.Moth || t.kind == Bit_.Heart) t.view.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World); t.r = t.kind == Bit_.Foam ? 1.6f : t.r;
        }

        void StepRide(float dt)
        {
            var o = ride; o.t += dt; modeT += dt; playT += dt; save.runTime += dt; if (safeT > 0f) safeT -= dt; if (shake > 0f) shake -= dt; if (bigT > 0f) bigT -= dt; if (toastT > 0f) toastT -= dt; if (nameT > 0f) nameT -= dt; if (mothFlash > 0f) mothFlash -= dt; if (o.slow > 0f) o.slow -= dt; bool slide = o.kind == RideKind.Slide, wave = o.kind == RideKind.Wave; float v = o.speed * (o.slow > 0f ? 0.6f : 1f) * Mathf.Clamp01(0.4f + o.t * 0.4f) * (!slide && input.Main ? 1.12f : 1f); if (bot || rideAuto) RideBot(o); o.s += v * dt; Vector2 st = input.Steer;
            if (slide)
            {
                o.vx += (st.x * 30f - o.x * 5.5f - o.vx * 2.6f) * dt; o.x = Mathf.Clamp(o.x + o.vx * dt, -3.3f, 3.3f); bool hole = o.holes.Contains(Mathf.FloorToInt(o.s / 6f)); float floor = Gutter(o.x);
                if (o.ground) { o.y = floor; if (input.MainPressed) { o.vy = 8.6f; o.ground = false; fx.Play("Flap", 0.7f, 0.05f); flexRig?.Restart("Jump"); } else if (hole) { o.ground = false; o.vy = 0f; } } else { o.vy -= 19f * dt; o.y += o.vy * dt; if (o.y <= floor && !hole && o.y > floor - 1.2f) { o.ground = true; o.y = floor; fx.Play("Pop", 0.4f); } else if (o.y < -2.6f) { RideHurt("Nyx gives you a lift"); o.vy = 12f; o.y = 0.2f; fx.Burst(RideAt(o, o.s, o.x, 0f), new Color(0.8f, 0.7f, 1f), 24, 4f, 0.3f, 0.6f); } }
            }
            else { Vector2 lo = wave ? new Vector2(-2.6f, 1.2f) : new Vector2(-5.2f, -2.8f), hi = wave ? new Vector2(6.4f, 7.6f) : new Vector2(5.2f, 3.6f); o.vx = Mathf.Lerp(o.vx, st.x * 10.5f, 1f - Mathf.Exp(-7f * dt)); o.vy = Mathf.Lerp(o.vy, st.y * 8.5f, 1f - Mathf.Exp(-7f * dt)); o.x = Mathf.Clamp(o.x + o.vx * dt, lo.x, hi.x); o.y = Mathf.Clamp(o.y + o.vy * dt, lo.y, hi.y); }
            Pieces(); Frame(o, o.s, out _, out var turn); Vector3 me = RideAt(o, o.s, o.x, o.y), body = me + (slide ? Vector3.up * 0.8f : Vector3.zero); walk.Position = me;
            foreach (var b in o.bits)
            {
                if (b.done || b.view == null) continue; PlaceBit(b); float ds = b.s - o.s; if (ds > 2.5f || ds < -1.5f) continue; float by = b.kind == Bit_.Foam ? Mathf.Lerp(3f, 10.4f, Mathf.Clamp01(ds / 55f)) : b.y, dx = Mathf.Abs(b.x - o.x), dy = Mathf.Abs((slide ? b.kind == Bit_.Moth || b.kind == Bit_.Heart ? o.y + 0.8f : o.y : o.y) - by);
                switch (b.kind)
                {
                    case Bit_.Moth: if (dx < b.r && dy < b.r + 0.4f) { o.moths++; Moths(1, b.view.position); Gone(b); } break;
                    case Bit_.Heart: if (dx < b.r + 0.6f && dy < b.r + 1f) { if (hearts < maxHearts) Heal("A heart!"); Gone(b); } break;
                    case Bit_.Bubble: if (dx < b.r && dy < b.r) { o.foe = Mathf.Min(o.foe + 7f, 26f); o.slow = -0.1f; fx.Play("Pop", 0.7f, 0.2f); fx.Burst(b.view.position, new Color(0.7f, 1f, 1f), 16, 3f, 0.3f, 0.5f); Gone(b); } break;
                    case Bit_.Shrooms: if (Mathf.Abs(ds) < 1.2f && o.y < 5f) { Smash(b); RideHurt("Shoot them open!"); } break;
                    case Bit_.Spike: if (Mathf.Abs(ds) < 0.9f && dx < b.r) { RideHurt(null); Smash(b); } break;
                    case Bit_.BeamFlat: if (Mathf.Abs(ds) < 1.2f && dy < b.r + 0.35f) { RideHurt(null); b.done = true; } break;
                    case Bit_.BeamTall: if (Mathf.Abs(ds) < 1.1f && dx < b.r + 0.4f) { RideHurt(null); b.done = true; if (b.view != null) Destroy(b.view.gameObject); } break;
                    default: if (Mathf.Abs(ds) < 1.2f && dx < b.r + 0.2f && (slide ? o.y - Gutter(b.x) < 1.5f : dy < b.r + 0.4f)) { RideHurt(null); Smash(b); } break;
                }
            }
            RideFire(o, dt, body); RideShow(o, dt, me, turn, st, v); if (o.kind == RideKind.Pike) RidePike(o, dt, me); if (Mathf.Repeat(o.t, wave ? 1.4f : 2.6f) < dt) { fx.Play("Whoosh", 0.35f, 0.2f); if (o.kind == RideKind.Wreck) { fx.Play("Boom", 0.5f, 0.2f); shake = 0.6f; } }
            if (o.s < o.length || o.over) return; o.over = true; Through(() => EndRide(o));
        }
        void Gone(RideBit b) { b.done = true; if (b.view != null) Destroy(b.view.gameObject); b.view = null; }
        void Smash(RideBit b) { if (b.view != null) { fx.Burst(b.view.position + Vector3.up * (b.kind == Bit_.Spike ? -5f : 0.8f), b.kind == Bit_.Shrooms ? new Color(0.9f, 0.5f, 1f) : new Color(0.7f, 0.65f, 0.6f), 46, 7f, 0.45f, 0.8f); fx.Play(b.kind == Bit_.Shrooms ? "Pop" : "Crack", 0.9f, 0.1f); } Gone(b); }
        void RideHurt(string why)
        {
            var o = ride; if (safeT > 0f || o.over) return; o.bumps++; hearts--; save.heartsLost++; safeT = 1.4f * Difficulty.Safe; heartShake = 0.5f; o.slow = 0.7f; o.foe -= 8f; shake = 0.7f; fx.Play("Hurt", 0.8f); if (why != null) Toast(why); if (hearts > 0 || UseGolden()) return;
            float back = Mathf.Floor(o.s / o.length * 3f) / 3f * o.length; o.over = true; Difficulty.Lost("ride" + o.kind); Through(() => { hearts = maxHearts; safeT = 2.5f; o.s = back; o.x = o.vx = o.vy = 0f; o.y = 0f; o.ground = true; o.foe = 24f; o.over = false; foreach (var b in o.bits) if (b.s >= back - 1f && b.kind != Bit_.Heart) { b.done = false; if (b.kind == Bit_.Shrooms) b.hp = 3f; } foreach (var g in o.pieces.Values) Destroy(g.gameObject); o.pieces.Clear(); Pieces(); Frame(o, back, out var p, out var q); camPos = p - q * Vector3.forward * 8f + Vector3.up * 3f; });
        }

        void RideFire(Ride o, float dt, Vector3 body)
        {
            sinceShot += dt; if (tapT > 0f) tapT -= dt; if (input.FirePressed) tapT = 0.15f; if (kick > 0f) kick -= dt * 5f; if ((input.Fire || tapT > 0f) && sinceShot > 0.17f && !(o.kind == RideKind.Pike || o.kind == RideKind.Wave))
            {
                sinceShot = 0f; tapT = 0f; RideBit hit = null; foreach (var b in o.bits) if (!b.done && b.view != null && (b.kind == Bit_.Shrooms || b.kind == Bit_.Junk || b.kind == Bit_.Boulder) && b.s > o.s + 2f && b.s < o.s + 60f && (hit == null || b.s < hit.s) && (b.kind == Bit_.Shrooms || Mathf.Abs(b.x - o.x) < 2.6f)) hit = b; Vector3 to = hit != null ? hit.view.position + Vector3.up : RideAt(o, o.s + 45f, o.x, o.y + 0.6f); fx.Play("Comet", 0.45f, 0.08f, 0.05f); kick = 1f; Bolt q = null; foreach (var z in bolts) if (!z.on) { q = z; break; } if (q != null) { q.on = true; q.pos = body + (to - body).normalized; q.dir = (to - body).normalized * 85f; q.left = Vector3.Distance(to, body) / 85f; q.look.sharedMaterial = boltBlue; q.view.localScale = new Vector3(0.3f, 0.3f, 1.3f); q.view.gameObject.SetActive(true); } if (hit != null) { hit.hp -= 1f; fx.Burst(to, new Color(0.5f, 0.95f, 1f), 8, 3f, 0.3f, 0.3f); if (hit.hp <= 0f) { Smash(hit); Moths(2, to); } }
            }
            foreach (var b in bolts) { if (!b.on) continue; b.left -= dt; b.pos += b.dir * dt; if (b.left <= 0f) { b.on = false; b.view.gameObject.SetActive(false); } else Turn(b); }
        }

        void RideShow(Ride o, float dt, Vector3 me, Quaternion turn, Vector2 st, float v)
        {
            bool slide = o.kind == RideKind.Slide, flies = o.kind == RideKind.Wreck || o.kind == RideKind.Wave, blink = safeT <= 0f || Mathf.Repeat(safeT * 7f, 1f) < 0.6f; bodyYaw = turn.eulerAngles.y;
            if (flies) { nyxView.SetPositionAndRotation(me, turn * Quaternion.Euler(-o.vy * 2.4f, o.vx * 2.2f, -o.vx * 3.6f + (o.kind == RideKind.Wave ? 14f : 0f))); nyxRig?.Play(o.vy > 1f || input.Main ? "Fly" : "Glide", 0.2f, 1.4f); rider?.Play("Ride", 0.1f); }
            else
            {
                flexView.SetPositionAndRotation(me + (slide ? Vector3.up * 0.02f : Vector3.down * 0.7f), turn * Quaternion.Euler(slide ? -8f : 62f - o.vy * 4f, o.vx * (slide ? 4f : 5f), slide ? -o.x * 13f - o.vx * 2f : -o.vx * 4f)); flexRig?.SetVisible(blink); flexRig?.Play(!slide ? "Glide" : o.ground ? "Ride" : o.vy < -2f ? "Fall" : "Jump", 0.15f); nyxView.position = Vector3.Lerp(nyxView.position, RideAt(o, o.s + 9f, slide ? 1.8f * Mathf.Sin(o.t) : 0f, slide ? 4.9f : 6.8f), 1f - Mathf.Exp(-6f * dt)); nyxView.rotation = turn; nyxRig?.Play(slide ? "Fly" : "Glide", 0.2f, 1.5f); if (slide && o.ground && Mathf.Repeat(o.t, 0.07f) < dt) fx.Mote(me + turn * Vector3.back * 0.6f, turn * new Vector3(-o.vx * 0.3f, 1.5f, -3f), new Color(0.6f, 1f, 0.95f), 0.3f, 0.5f); if (!slide && Mathf.Repeat(o.t, 0.3f) < dt) fx.Mote(me, Vector3.up * 2f, new Color(0.8f, 1f, 1f), 0.25f, 1f);
            }
            flexShown = blink; if (o.friends != null) for (int i = 0; i < o.friends.Length; i++) { float a = o.t * (1.1f + i * 0.23f) + i * 1.7f; o.friends[i].SetPositionAndRotation(RideAt(o, o.s + 5f + 6f * Mathf.Sin(a * 0.6f) + i * 2f, (i % 2 == 0 ? -1f : 1f) * (4.2f + Mathf.Sin(a)), 3.2f + Mathf.Sin(a * 1.7f)), turn); foreach (Transform c in o.friends[i]) if (c.name.Contains("ing")) c.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(o.t * 16f + i) * 40f); }
            o.lamp.pos = me + turn * new Vector3(0f, 3.5f, 7f); PutRideShadow(o, me); Frame(o, o.s - (flies ? 9.5f : 6.6f), out var cp, out var cq); Frame(o, o.s + 9f, out var lp, out _); Vector3 want = cp + cq * (slide ? new Vector3(o.x * 0.45f, 3.5f + Mathf.Max(0f, o.y) * 0.4f, 0f) : o.kind == RideKind.Wave ? new Vector3(o.x * 0.55f + 2.2f, o.y * 0.6f + 2.9f, 0f) : new Vector3(o.x * 0.6f, o.y * 0.6f + 1.7f, 0f)), look = lp + turn * new Vector3(o.x * 0.35f, slide ? 1f : o.y * 0.4f + (o.kind == RideKind.Wave ? 2.2f : 0f), 0f); camPos = Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-14f * dt)); cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f + 1f), 0f) * 0.13f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos)); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 9f, 3f * dt); camYaw = turn.eulerAngles.y;
        }
        void PutRideShadow(Ride o, Vector3 me) { bool on = o.kind == RideKind.Slide && !o.holes.Contains(Mathf.FloorToInt(o.s / 6f)); shadow.gameObject.SetActive(on); if (!on) return; shadow.position = RideAt(o, o.s, o.x, Gutter(o.x) + 0.08f); shadow.localScale = Vector3.one * 1.3f; Frame(o, o.s, out _, out var q); shadow.rotation = q * Quaternion.Euler(0f, 0f, -o.x * 15f) * Quaternion.identity; }

        void RidePike(Ride o, float dt, Vector3 me)
        {
            if (o.slow <= 0f) o.foe = Mathf.MoveTowards(o.foe, 15f, 0.9f * dt); float want = Mathf.Max(5.5f, o.foe); float beside = o.x > 0f ? -1f : 1f; Vector3 p = RideAt(o, o.s + 1.5f - want * 0.32f, o.x * 0.5f + beside * (2.6f + Mathf.Sin(o.t * 1.3f) * 0.6f), o.y * 0.6f - 1.9f); if (want < 9f && safeT <= 0f) { RideHurt("Snap!"); o.foe = 19f; fx.Play("Crack", 0.9f); }
            Frame(o, o.s - want * 0.5f, out _, out var q); o.foeView.position = Vector3.Lerp(o.foeView.position == Vector3.zero ? p : o.foeView.position, p, 1f - Mathf.Exp(-12f * dt)); o.foeView.rotation = q * Quaternion.Euler(0f, Mathf.Sin(o.t * 7f) * 7f, Mathf.Sin(o.t * 3f) * 6f); o.foeJaw.localRotation = Quaternion.Euler(14f + 16f * Mathf.Sin(o.t * 6f), 0f, 0f);
        }

        void RideHud(float w, float h)
        {
            var r = new Rect(w * 0.5f - 110f, HeartsY + 60f, 220f, 10f); Box(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f), new Color(0.05f, 0.1f, 0.18f, 0.65f), 8f); Box(new Rect(r.x, r.y, Mathf.Max(6f, r.width * Mathf.Clamp01(ride.s / ride.length)), r.height), ride.kind == RideKind.Slide ? new Color(0.45f, 1f, 0.85f) : new Color(1f, 0.8f, 0.35f), 5f); if (ride.moths > 0) { button.fontSize = 14; Label(new Rect(0f, r.yMax + 4f, w, 20f), ride.moths + " moths", button, new Color(0.92f, 0.86f, 1f)); }
            if (bigT > 0f) { big.fontSize = 32; Label(new Rect(0f, h * 0.235f, w, 44f), bigText, big, new Color(0.75f, 1f, 0.85f), Mathf.Clamp01(bigT * 2f)); } if (tipT > 0f) { tipT -= Time.unscaledDeltaTime * 0.5f; Label(new Rect(20f, h * 0.60f, w - 40f, 50f), tip, mid, new Color(1f, 1f, 0.85f), Mathf.Clamp01(tipT * 2f)); }
        }

        void EndRide(Ride o)
        {
            if (ride != o) return; ride = null; if (o.friends != null) foreach (var b in o.friends) b.SetParent(null, false); foreach (var b in bolts) { b.on = false; b.view.gameObject.SetActive(false); } if (o.friends != null) foreach (var b in o.friends) Destroy(b.gameObject); lamps.Remove(o.lamp); Destroy(o.root.gameObject); flexRig?.SetVisible(true); sky.gameObject.SetActive(true); tipT = 0f; rideMoths = o.moths; rideBumps = o.bumps; o.end?.Invoke();
        }
        int rideMoths, rideBumps; bool rideAuto;
        /// <summary>Back on the map, in the air on Nyx.</summary>
        void OutFlying(Vector3 at, float yaw) { if (place != Place.Out) LeaveInside(); else InsideLook(false); flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(at, yaw); Set(Mode.Fly); camPos = at - HubFly(yaw) * 9f + Vector3.up * 4f; land.Update(at, true); safeT = 2f; }

        /// <summary>The mushroom slide out of Glowshroom Caves.</summary>
        void CaveSlide() => Through(() =>
        {
            Hush(); LeaveInside(); StartRide(RideKind.Slide, () =>
            {
                Vector3 at = new Vector3(-262f, 34f, -96f); at.y = Mathf.Max(34f, solids.Ground(at.x, at.z) + 16f); OutFlying(at, Bearing(at, Vector3.zero)); sim.Pitch = 12f; fx.PlayMusic(RealmMusic, 1f); fx.Play("LevelClear", 0.9f); fx.Burst(at + Vector3.forward * 3f, Gold, 60, 8f, 0.4f, 1.2f); Big("Got you!"); if ((save.bigs & 1 << (int)Big_.Slide) == 0) { save.bigs |= 1 << (int)Big_.Slide; Say("Flex", "Again! Can we go again?"); Say("Nyx", "Your stomach may want a word first."); } GameState.Save();
            });
        });

        /// <summary>The test player on a ride: steers for the free side, jumps gaps, shoots walls.</summary>
        void RideBot(Ride o)
        {
            Vector2 go = Vector2.zero; bool jump = false, fire = false; float want = 0f, wy = o.kind == RideKind.Wave ? 4f : 0f; bool found = false; foreach (var b in o.bits)
            {
                if (b.done || b.s < o.s + 0.5f || b.s > o.s + o.speed * 1.1f) continue; if (b.kind == Bit_.Shrooms || b.kind == Bit_.Junk || b.kind == Bit_.Boulder) fire = true; if (found) continue; if (b.kind == Bit_.Gap) { if (b.s - o.s < 3.6f && o.ground) jump = true; continue; }
                if (b.kind == Bit_.Spike || b.kind == Bit_.Boulder || b.kind == Bit_.BeamTall) { want = b.x > 0f ? b.x - 2.4f : b.x + 2.4f; found = true; } else if (b.kind == Bit_.BeamFlat) { wy = b.y > 0f ? b.y - 2.4f : b.y + 2.4f; want = o.x; found = true; } else if (b.kind == Bit_.Junk || b.kind == Bit_.Foam) { want = b.x > 0.5f ? b.x - 2.8f : b.x + 2.8f; found = true; } else if (b.kind == Bit_.Moth || b.kind == Bit_.Bubble) { want = b.x; wy = b.y; found = true; }
            }
            go.x = Mathf.Clamp((want - o.x) * 1.2f - o.vx * 0.1f, -1f, 1f); go.y = Mathf.Clamp((wy - o.y) * 1.2f, -1f, 1f); input.Drive(go, Vector2.zero, fire, jump, jump, false, false);
        }
    }
}
