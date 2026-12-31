using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, part 4 (claude/level-3-final-plan.md): the big fall. The river just ends, Pink jumps on purpose, and Nyx dives after him, straight down a gorge. Stick down = the Dive: wings folded, much faster.
    /// It has its own place far behind the river. She stays at the same height; the gorge moves up past her.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Metres per second: braking (stick up), falling, the Dive; how quickly that changes; sideways; how far from the middle.</summary>
        const float FallBrake = 25f, FallSpeed = 33f, FallDive = 48f, FallChange = 34f, FallSide = 12.5f, FallRoom = 7.8f;
        /// <summary>How deep it is; the first thing in the way; the heron comes from here to here; from here on she can catch Pink; from here on he waits for her.</summary>
        const float FallDeep = 1560f, FallFirst = 115f, FallHeronA = 640f, FallHeronB = 1000f, FallCatch = 1290f, FallLate = 1430f;
        /// <summary>Metres from one thing to the next.</summary>
        static float FallStep(float s) => Mathf.Lerp(54f, 44f, s / FallDeep) * Difficulty.Of(1.2f, 1f, 0.92f);
        const float PinkAhead = 90f, PinkNearest = 16f;

        // ----------------------------------------------------------------

        const float RdFall = RdEnd + 100f; static readonly Vector3 FallO = RiverO + new Vector3(0f, 0f, -7500f); static Vector3 FV(float x, float y, float out_) => FallO + new Vector3(-x, y, -out_);
        class FallThing { public float s, x, r; public int side; public bool done, ring; public Transform view; } readonly List<FallThing> fallThings = new List<FallThing>(); GameObject fallRoot; bool fallOn, fhHit; float fallAt, fallV, fdT, pinkGap, fhT = -1f, fhX, fhSide; int fhBonk;

        void BuildFall()
        {
            fallRoot = new GameObject("Level 3: the big fall"); fallRoot.transform.SetParent(transform, false); fallRoot.transform.position = FallO; var rnd = new System.Random(33); float Rnd(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
            // The gorge: rough walls all round; the side to the sea is open at the bottom.
            float[] wx = { -13f, -14.5f, -12.6f, -13.8f, -12f, -5f, 5f, 12f, 13.8f, 12.6f, 14.5f, 13f, 6f, -6f }, wz = { 35f, 22f, 10f, -2f, -12f, -15f, -15f, -12f, -2f, 10f, 22f, 35f, 38f, 38f }; int N = wx.Length; const float H = 11f; int rows = Mathf.CeilToInt((FallDeep + 40f) / H); var off = new float[N, rows + 1]; for (int i = 0; i < N; i++) for (int j = 0; j <= rows; j++) off[i, j] = Rnd(0f, 2.6f);
            Vector3 P(int i, int j) { i %= N; float k = 1f + off[i, j] / 16f; return new Vector3(-wx[i] * k, 40f - j * H, -wz[i] * k); }
            for (int part = 0; part < rows; part += 12) { var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = part; j < Mathf.Min(rows, part + 12); j++) for (int i = 0; i < N; i++) { if (i >= 11 && 40f - j * H < -FallDeep + 95f) continue; Vector3 a = P(i, j), b = P(i + 1, j), c = P(i, j + 1), d = P(i + 1, j + 1); int colour = rnd.NextDouble() < 0.13 ? (rnd.NextDouble() < 0.5 ? 0 : 7) : 13 + rnd.Next(3); void Tri(Vector3 p, Vector3 q, Vector3 r) { Vector3 m = Vector3.Cross(q - p, r - p).normalized; Vector3 to = new Vector3(0f, (p.y + q.y + r.y) / 3f, 0f) - p; if (Vector3.Dot(m, to) < 0f) { m = -m; (q, r) = (r, q); } int k = v.Count; v.Add(p); v.Add(q); v.Add(r); for (int e = 0; e < 3; e++) { n.Add((m + Vector3.up * 0.35f).normalized); uv.Add(RvUv(colour)); } t.Add(k); t.Add(k + 1); t.Add(k + 2); } Tri(a, b, c); Tri(b, d, c); } Mesh_("Gorge", v, n, uv, t, part * H - 40f, 12 * H); }
            // The river falls with her, at her back; two thin ones at the sides.
            Water(-5.2f, 5.2f, -12.4f, -30f, FallDeep); Water(-3.4f, 3.6f, -12.1f, -30f, FallDeep); Water(8.6f, 10.6f, -9.5f, 210f, 560f); Water(-10.8f, -8.9f, -9f, 760f, 1180f);
            void Water(float x0, float x1, float out_, float s0, float s1) { for (float s = s0; s < s1; s += 130f) { float e = Mathf.Min(s1, s + 130f); var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); void Q(float a, float b, float y0, float y1, float o, int c) { int k = v.Count; v.Add(new Vector3(-a, -y0, -o)); v.Add(new Vector3(-b, -y0, -o)); v.Add(new Vector3(-a, -y1, -o)); v.Add(new Vector3(-b, -y1, -o)); for (int i = 0; i < 4; i++) { n.Add(new Vector3(0f, 0.5f, -0.86f)); uv.Add(RvUv(c)); } t.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2, k, k + 2, k + 1, k + 1, k + 2, k + 3 }); } Q(x0, x1, s, e, out_, 3); Q(x0 - 0.5f, x0 + 0.3f, s, e, out_ + 0.05f, 2); Q(x1 - 0.3f, x1 + 0.5f, s, e, out_ + 0.05f, 2); int lines = Mathf.CeilToInt((x1 - x0) * 5f); for (int i = 0; i < lines; i++) { float x = Rnd(x0 + 0.3f, x1 - 0.3f), y = Rnd(s, e - 14f); Q(x, x + Rnd(0.12f, 0.45f), y, y + Rnd(6f, 16f), out_ + 0.1f, i % 3 == 0 ? 2 : 5); } Mesh_("Falling water", v, n, uv, t, s, e - s); } }
            void Mesh_(string name, List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t, float s, float long_) { if (v.Count == 0) return; var m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece(name, m, riverFlat); p.SetParent(fallRoot.transform, false); p.localPosition = Vector3.zero; fallParts.Add((s, long_, p)); }
            // The pool and the sea at the bottom, and the cliff the fall comes out of.
            { var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); void Flat(float x0, float x1, float z0, float z1, float y, int c) { int k = v.Count; v.Add(new Vector3(-x0, y, -z0)); v.Add(new Vector3(-x1, y, -z0)); v.Add(new Vector3(-x0, y, -z1)); v.Add(new Vector3(-x1, y, -z1)); for (int i = 0; i < 4; i++) { n.Add(Vector3.up); uv.Add(RvUv(c)); } t.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2, k, k + 2, k + 1, k + 1, k + 2, k + 3 }); } float y_ = -FallDeep; Flat(-900f, 900f, -40f, 1400f, y_, 4); Flat(-24f, 24f, -40f, 58f, y_ + 0.05f, 3); Flat(-9f, 9f, -20f, -6f, y_ + 0.12f, 2); Flat(-6f, 6f, -8f, -3f, y_ + 0.14f, 2); for (int i = 0; i < 240; i++) { float x = Rnd(-140f, 140f), z = Rnd(40f, 420f), l = Rnd(3f, 11f); Flat(x, x + l, z, z + 0.35f, y_ + 0.16f, 5); } Mesh_("Pool and sea", v, n, uv, t, FallDeep, 400f); }
            { var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int side = -1; side < 2; side += 2) for (int i = 0; i < 16; i++) for (int j = 0; j < 9; j++) { Vector3 C(int a, int b) => new Vector3(-side * (13f + a * 17f), -FallDeep - 2f + b * 17f, -(38f - 10f * Mathf.PerlinNoise(a * 0.7f + side * 5f, b * 0.6f) - a * 1.6f)); int k = v.Count; v.Add(C(i, j)); v.Add(C(i + 1, j)); v.Add(C(i, j + 1)); v.Add(C(i + 1, j + 1)); int c = j == 8 ? 0 : 13 + rnd.Next(3); for (int e = 0; e < 4; e++) { n.Add(new Vector3(0f, 0.4f, -0.9f)); uv.Add(RvUv(c)); } t.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2, k, k + 2, k + 1, k + 1, k + 2, k + 3 }); } Mesh_("Cliff", v, n, uv, t, FallDeep - 160f, 400f); }
            // What is in the way: ledges from the walls, roots across half of it, a boulder in the middle. The ring shows the safe way.
            int i_ = 0; for (float s = FallFirst; s < FallDeep - 130f; s += FallStep(s)) { if (s > FallHeronA - 25f && s < FallHeronB) continue; i_++; int side = rnd.NextDouble() < 0.5 ? -1 : 1; if (i_ < 3) side = i_ == 1 ? -1 : 1; int kind = i_ % 4 == 0 ? 2 : i_ % 2; float reach = Rnd(-1.5f, 2.2f) + (i_ < 3 ? -1.5f : 0f), safe; var q = new FallThing { s = s, side = side, x = reach };
                if (kind == 2) { q.side = 0; q.x = Rnd(-1.5f, 1.5f); q.r = 2.5f; q.view = Put("RiverRock", q.x, s + 2f, 0f, Quaternion.Euler(Rnd(0f, 360f), 0f, Rnd(0f, 360f)), Vector3.one); safe = q.x + (q.x > 0f ? -5.2f : 5.2f); }
                else { q.x = side < 0 ? reach : -reach; Vector3 inwards = new Vector3(side < 0 ? -1f : 1f, -0.12f, 0f); if (kind == 0) { float len = reach + 15f; q.view = Put("RiverRock2", side * 15f, s, 0f, Quaternion.FromToRotation(Vector3.up, inwards), new Vector3(1.7f, len / 6.5f, 1.7f)); } else { q.view = Put("RiverLog", side * (13.5f - reach), s, 0f, Quaternion.Euler(0f, Rnd(-12f, 12f), side * 6f), Vector3.one); } safe = side < 0 ? (reach + 8f) * 0.5f + 0.6f : -((reach + 8f) * 0.5f + 0.6f); }
                fallThings.Add(q); var g = Piece("Thin ring", rvHoop, riverFlat); g.SetParent(fallRoot.transform, false); g.localPosition = new Vector3(-safe, -s, 0f); g.localRotation = Quaternion.Euler(90f, 0f, 0f); fallThings.Add(new FallThing { s = s, x = safe, ring = true, view = g }); }
            for (float s = 30f; s < FallDeep - 60f; s += 23f) { int side = rnd.NextDouble() < 0.5 ? -1 : 1; var g = Put(rnd.NextDouble() < 0.5 ? "Bush" : "Fern", side * 12.6f, s, Rnd(-6f, 20f), Quaternion.Euler(0f, Rnd(0f, 360f), side * 50f), Vector3.one * Rnd(1.2f, 2f), still); fallThings.Add(new FallThing { s = s, done = true, ring = true, r = -1f, view = g }); }
            Transform Put(string name, float x, float s, float out_, Quaternion turn, Vector3 size, Material m = null) { var g = Spawn(name, Vector3.zero, turn, 1f, m ?? DryMat); if (g == null) return null; g.transform.SetParent(fallRoot.transform, false); g.transform.localPosition = new Vector3(-x, -s, -out_); g.transform.localScale = Vector3.Scale(g.transform.localScale, size); return g.transform; } fallRoot.SetActive(false);
        }
        /// <summary>The river's colours without the white foam at the foot of rocks and logs: moss instead.</summary>
        Material dryMat; Material DryMat { get { if (dryMat != null) return dryMat; dryMat = new Material(riverMat); var from = (Texture2D)riverMat.GetTexture("_BaseMap"); var pic = new Texture2D(from.width, from.height, TextureFormat.RGBA32, false) { filterMode = from.filterMode, wrapMode = from.wrapMode, name = "Dry colours" }; var c = from.GetPixels(); for (int i = 0; i < c.Length; i++) if (Mathf.Min(c[i].r, Mathf.Min(c[i].g, c[i].b)) > 0.80f) c[i] = new Color(0.36f, 0.55f, 0.28f, c[i].a); pic.SetPixels(c); pic.Apply(false); dryMat.SetTexture("_BaseMap", pic); return dryMat; } }
        readonly List<(float s, float l, Transform t)> fallParts = new List<(float, float, Transform)>();

        void Unseat(int who) { var b = babies_[who]; if (b == null) return; babyMask &= ~(1 << who); b.seat = -1; b.once = 0f; }
        void StartFall()
        {
            if (fallRoot == null) BuildFall(); riverRoot.SetActive(false); fallRoot.SetActive(true); fallOn = true; rvFrom = RdFall; fallAt = 0f; fallV = FallSpeed; fdT = 0f; pinkGap = PinkAhead; fhT = -1f; fhHit = false; fhBonk = 0; rvP = new Vector2(0f, 0f); rvV = Vector2.zero; spinT = 9f; rdK = 0f; foreach (var q in fallThings) { if (q.r < 0f) continue; q.done = false; if (q.ring) q.view.localScale = Vector3.one; }
            heron.SetParent(transform, true); heron.gameObject.SetActive(false); Unseat(Pink_); var b = BabyOf(Pink_); b.root.SetParent(fallRoot.transform, false); b.root.localScale = Vector3.one * 2.2f; b.root.gameObject.SetActive(true); b.rig?.Play("Cheer", 0f); fx.PlayMusic("HollowEscape", 0.4f); camPos = FV(0f, 10.8f, -4f); tip = "Stick down: DIVE!"; tipT = 6f; if (RvOnce(28)) Toast("You start from here now"); PlaceFall(0.02f); FallCamera(99f);
        }
        void LeaveFall() { fallOn = false; if (fallRoot != null) fallRoot.SetActive(false); if (heron != null && riverRoot != null) { heron.gameObject.SetActive(false); heron.SetParent(riverRoot.transform, true); } var b = babies_[Pink_]; if (b != null && b.seat < 0) { b.root.SetParent(transform, false); b.root.gameObject.SetActive(false); } }

        Vector2 FallPilot() { float want = rvP.x; foreach (var q in fallThings) if (q.ring && q.r >= 0f && q.s > fallAt + 1f) { want = q.x; break; } if (fhT > 3.0f && fhT < 5f) want = fhSide * -7f; return new Vector2(Mathf.Clamp((want - rvP.x) * 1.4f, -1f, 1f), fallAt > 150f && fhT < 0f ? -1f : 0f); }
        bool FallMoves(float dt)
        {
            RiverLook(); RealmLight.Fog(60f, 330f); rvT += dt; fdT += dt; if (calmT > 0f) calmT -= dt; if (shake > 0f) shake -= dt; Vector2 st = rvAuto ? FallPilot() : input.Steer; StepSpin(dt, st.x, input.MainPressed); float go = st.y < -0.3f ? FallDive : st.y > 0.4f ? FallBrake : FallSpeed; bool was = fallV > 40f; fallV = Mathf.MoveTowards(fallV, go, FallChange * dt); if (!was && fallV > 40f) { fx.Play("Whoosh", 1f, 0.06f); shake = 0.15f; } fallAt += fallV * dt; rvV.x = Mathf.MoveTowards(rvV.x, st.x * FallSide, 62f * dt); rvP.x = Mathf.Clamp(rvP.x + rvV.x * dt + SpinPush * dt, -FallRoom, FallRoom); if (Spinning) safeT = Mathf.Max(safeT, 0.05f);
            if ((rvSound -= dt) <= 0f) { rvSound = 0.85f; fx.Play("Wind", 0.35f, 0.12f, 0f); } PlaceFall(dt); if (Mathf.Repeat(fdT, 0.03f) < dt) fx.Mote(FV(Random.Range(-9f, 9f), -26f, Random.Range(-6f, 12f)), Vector3.up * (fallV * 1.5f), Color.white, fallV > 40f ? 0.42f : 0.26f, 0.7f); if (fallV > 40f && Mathf.Repeat(fdT, 0.04f) < dt) for (int s = -1; s < 2; s += 2) fx.Mote(nyxView.position + new Vector3(s * 1.1f, 0.6f, 0f), Vector3.up * 20f, new Color(0.7f, 0.95f, 1f), 0.4f, 0.35f);
            StepFallThings(dt); if (!riverOn || inBlack != null) return true; StepFallHeron(dt); if (!riverOn || inBlack != null) return true; StepFallPink(dt); float danger = 0f; StepBabies(dt, st.x, danger, fallV > 44f && Mathf.Repeat(fdT, 5f) < 1.2f); if (fallAt > FallDeep - 46f) { FilmPullUp(); return true; } FallCamera(dt); return true;
        }
        void PlaceFall(float dt)
        {
            fallRoot.transform.position = FallO + Vector3.up * fallAt; float k = Mathf.InverseLerp(FallSpeed, FallDive, fallV); Vector3 me = FV(rvP.x, -2.6f * k, 0f); sim.Position = me; sim.Yaw = 180f; sim.Speed = fallV; nyxView.SetPositionAndRotation(me + Vector3.up * 0.35f * hicBump, Quaternion.Euler(Mathf.Lerp(52f, 80f, k), 180f + rvV.x * 1.6f, -rvV.x * 2.4f + SpinAngle)); nyxRig?.Play(Spinning ? "Fly" : k > 0.35f ? "Dive" : "Glide", 0.18f, Spinning ? 2f : 1.2f); rider?.Play("Ride", 0.12f);
            foreach (var p in fallParts) { bool on = p.s < fallAt + 420f && p.s + p.l > fallAt - 60f; if (p.t.gameObject.activeSelf != on) p.t.gameObject.SetActive(on); } foreach (var q in fallThings) { float d = q.s - fallAt; bool on = d > -26f && d < 300f; if (q.view != null && q.view.gameObject.activeSelf != on) q.view.gameObject.SetActive(on); }
        }
        void FallCamera(float dt)
        {
            float k = Mathf.InverseLerp(FallSpeed, FallDive, fallV); Vector3 eye = FV(rvP.x * 0.86f, 10.8f + 1.2f * k, -4.0f), look = FV(rvP.x * 0.66f, -12f, 0f); float u = 1f - Mathf.Exp(-9f * dt); camPos = new Vector3(Mathf.Lerp(camPos.x, eye.x, u), Mathf.Lerp(camPos.y, eye.y, u), eye.z); camYaw = 180f; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 2f + 13f * k, 4f * dt); cam.transform.SetPositionAndRotation(camPos + (shake > 0f || k > 0.5f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * (0.12f * Mathf.Max(0f, shake) + 0.03f * k) : Vector3.zero), Quaternion.LookRotation(look - camPos));
        }
        void StepFallThings(float dt)
        {
            foreach (var q in fallThings)
            {
                if (q.r < 0f) continue; float d = q.s - fallAt; if (q.ring) { if (q.done) { q.view.localScale = Vector3.MoveTowards(q.view.localScale, Vector3.zero, dt * 3f); continue; } if (d < 1f && d > -3f && Mathf.Abs(q.x - rvP.x) < 2.4f) { q.done = true; fx.Play("Chime", 0.45f, 0.08f); fx.Burst(FV(q.x, -3f, 0f), Gold, 16, 5f, 0.3f, 0.5f); } continue; }
                if (q.done || d > 0.5f) continue; q.done = true; bool hit = q.side == 0 ? Mathf.Abs(rvP.x - q.x) < q.r + 0.5f : q.side < 0 ? rvP.x < q.x + 0.5f : rvP.x > q.x - 0.5f; if (!hit) { if (Mathf.Abs(rvP.x - q.x) < 2.6f) { fx.Play("Whoosh", 0.7f, 0.1f); shake = 0.2f; } continue; }
                if (Spinning || Golden) { fx.Play("Ting", 0.7f); fx.Burst(sim.Position, Gold, 24, 6f, 0.4f, 0.6f); continue; } if (safeT > 0f || noHurt) continue; RvNip(sim.Position); if (!riverOn || inBlack != null) return; rvV.x = (q.side == 0 ? Mathf.Sign(rvP.x - q.x) : -q.side) * 11f; fallV = FallBrake;
            }
        }
        /// <summary>Pink falls in front of her and loves it. Only the Dive catches up.</summary>
        void StepFallPink(float dt)
        {
            if (OnBack(Pink_) != null) return; float near = fallAt > FallCatch ? 0f : PinkNearest; pinkGap = Mathf.Max(near, pinkGap - (fallV - FallSpeed) * 0.75f * dt); if (fallAt > FallLate) pinkGap = Mathf.Max(0f, pinkGap - 60f * dt); pinkGap = Mathf.Min(pinkGap, 120f); float px = 4.6f * Mathf.Sin(fallAt * 0.012f) * Mathf.InverseLerp(FallDeep - 80f, FallCatch, fallAt); if (fallAt > FallLate) px = Mathf.Lerp(px, rvP.x, Mathf.InverseLerp(FallLate, FallLate + 60f, fallAt)); var b = BabyOf(Pink_); Vector3 at = FV(px, -5f - pinkGap, 1.5f); b.root.SetPositionAndRotation(at, Quaternion.Euler(-50f + 12f * Mathf.Sin(fdT * 3f), 180f + 40f * Mathf.Sin(fdT * 1.3f), 20f * Mathf.Sin(fdT * 2.1f))); BabyBeam(at, dt);
            if (Mathf.Repeat(fdT, 4.5f) < dt) { fx.Sing("Croak", 0.8f, 1.6f); Once(b, "Croak", 0.5f); } if (pinkGap > 2.5f || fallAt < FallCatch || Mathf.Abs(px - rvP.x) > 3.8f) return; b.root.SetParent(transform, false); SeatBaby(Pink_); Say("Nyx", "GOT you!"); fx.Play("Star", 0.8f);
        }
        /// <summary>Halfway down the heron falls beside them. They look at each other. He snaps, she turns away: bonk, bonk, bonk.</summary>
        void StepFallHeron(float dt)
        {
            if (fhT < 0f) { if (fhBonk > 0 || fallAt < FallHeronA) return; fhT = 0f; fhSide = rvP.x > 0f ? -1f : 1f; fhX = fhSide * 8.5f; heron.gameObject.SetActive(true); heronRig?.Play("Dive", 0f); fx.Play("Screech", 0.9f); fx.StopMusic(1f); }
            float was = fhT; fhT += dt; float y = Mathf.Lerp(34f, 0f, Mathf.SmoothStep(0f, 1f, fhT / 1.5f)), roll = 0f; Quaternion face = Quaternion.LookRotation(new Vector3(0f, -0.95f, -0.30f), Vector3.back);
            if (fhT < 3.0f) { fhX = Mathf.Lerp(fhX, fhSide * 6.6f, 2f * dt); roll = 26f * fhSide * S(1.6f, 2.2f, fhT); if (was < 2.0f && fhT >= 2.0f) { nyxRig?.Face("Surprised", 1.2f); foreach (var q in babies_) if (q != null && q.seat >= 0) Once(q, q.who == Blue_ ? "Hide" : "Peek", 1.2f); } }
            else if (fhT < 4.0f) { if (was < 3.0f) { fx.Play("Hiss", 0.8f); tip = "Turn away, or SPIN!"; tipT = 2.5f; } fhX = Mathf.Lerp(fhX, fhSide * 9.5f, 5f * dt); for (int i = 0; i < 2; i++) { float a = Time.time * 7f + i * 3.14f; fx.Mote(FV(rvP.x + 2.2f * Mathf.Cos(a), -2f, 2.2f * Mathf.Sin(a)), Vector3.zero, new Color(1f, 0.35f, 0.2f), 0.5f, 0.2f); } if (was < 3.95f && fhT >= 3.95f) { stabAt.x = rvP.x; fx.Play("Whoosh", 1f); heronRig?.Restart("Stab", 0.05f); } }
            else if (fhT < 5.0f) { float u = Mathf.Clamp01((fhT - 4.35f) / 0.4f); fhX = Mathf.Lerp(fhSide * 9.5f, stabAt.x - fhSide * 0.5f, u * u); if (!fhHit && u >= 1f) { fhHit = true; if (Mathf.Abs(rvP.x - stabAt.x) < 2.7f && !Spinning && safeT <= 0f && !noHurt) { RvHurt(sim.Position, "He got you! Turn away"); if (!riverOn || inBlack != null) return; } else { fx.Play("Snap", 0.9f); shake = 0.3f; } } }
            else
            {
                // He never saw the branches.
                fhX = Mathf.Lerp(fhX, -fhSide * 1.5f, 1.4f * dt); for (int i = 0; i < 3; i++) { float at = 5.35f + 0.48f * i; if (was < at && fhT >= at) { fhBonk = i + 1; fx.Sing("Pop", 1f, 0.55f - 0.06f * i); fx.Play("Crack", 0.7f, 0.1f); fx.Play("Boing", 0.7f, 0.1f); shake = 0.35f; heronRig?.Restart("Hit", 0.03f); fx.Burst(FV(fhX, y, 0f), new Color(0.75f, 0.5f, 0.3f), 34, 9f, 0.45f, 0.7f); fx.Burst(FV(fhX, y + 2f, 0f), Gold, 12, 5f, 0.4f, 0.7f); var g = Spawn("RiverLog", FV(fhX, y - 1f, 0f), Quaternion.Euler(20f * i, 60f * i, 30f), 0.22f, DryMat); if (g != null) flying3.Add((g.transform, new Vector3(6f * (i - 1), 24f, 3f), new Vector3(200f, 90f, 160f))); } }
                if (fhT > 6.5f) { float u = fhT - 6.5f; y = 26f * u * u; roll = 300f * u; if (was < 6.5f) { heronRig?.Play("Knot", 0.1f); Say("Flex", "Ouch. Ouch. ...Ouch."); fx.PlayMusic("HollowEscape", 0.6f); } } if (fhT > 8.4f) { fhT = -1f; heron.gameObject.SetActive(false); return; }
            }
            heron.localScale = Vector3.one * 0.62f; heron.SetPositionAndRotation(FV(fhX, y - 1f, 1.5f), Quaternion.AngleAxis(roll, Vector3.down) * face); for (int i = flying3.Count - 1; i >= 0; i--) { var f = flying3[i]; f.t.position += f.v * dt; f.t.Rotate(f.spin * dt); if (f.t.position.y > FallO.y + 40f) { Destroy(f.t.gameObject); flying3.RemoveAt(i); } }
        }

        // ---------------------------------------------------------------- the two little films: over the edge, and out of the dive

        void FilmFall()
        {
            EndJar(); Hush(); const float Long = 9.2f; float z0 = rvZ, y0 = rvP.y, edge = RdEnd + 34f; int say = 0; bool jump = false; Vector3 eye0 = camPos; glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; fx.StopMusic(1.5f); var pink = BabyOf(Pink_); Vector3 from = Vector3.zero; film = new Film { time = Long, end = () => { filmFlash = 0f; glance = 0f; film = null; if (!riverOn) return; rvFrom = RdFall; EnterRiverAt(RdFall, false); }, step = (t, dt) =>
            {
                RiverLook(); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } float k = S(0f, 2.4f, t), z = Mathf.Lerp(z0, edge - 1.5f, k), y = Mathf.Lerp(y0, 5f, k) + 0.25f * Mathf.Sin(t * 2.4f); Vector3 p = RV(0f, y, z); float nose = 0f; if (t > 7.4f) { float u = t - 7.4f; p = RV(0f, y + 1.6f * Mathf.Sin(Mathf.Min(1f, u * 1.4f) * 3.14f) - 15f * u * u, z + 9f * u); nose = -80f * S(0.1f, 0.8f, u); }
                PoseRide(p, 180f, nose + (t > 3.2f && t < 7.4f ? -14f : 0f), 0f, t < 2f ? "Fly" : t < 7.4f ? "Hover" : "Dive", 1.2f); foreach (var w in rvViews) { float d = w.z - z; bool on = d > -60f && d < 120f; if (w.t.gameObject.activeSelf != on) w.t.gameObject.SetActive(on); }
                if (dt > 0f && Mathf.Repeat(t, 0.04f) < dt) fx.Mote(RV(Random.Range(-30f, 30f), Random.Range(-3f, 1f), edge + Random.Range(0f, 3f)), new Vector3(0f, Random.Range(1f, 4f), -2f), Color.white, 1.1f, 1.3f); Line(0, 2.3f, "Flex", "Where's the river?"); Line(1, 4.1f, "Nyx", "...Down.");
                if (dt > 0f && !jump && t > 5.4f) { jump = true; if (OnBack(Pink_) != null) Unseat(Pink_); from = pink.root.position; pink.root.SetParent(transform, true); pink.root.gameObject.SetActive(true); pink.root.localScale = Vector3.one * 1.5f; pink.rig?.Play("Cheer", 0.1f); fx.Sing("Croak", 1f, 1.6f); fx.Play("Boing", 0.6f); } if (jump) { float u = t - 5.4f; pink.root.SetPositionAndRotation(from + new Vector3(-1.5f * u, 6.5f * u - 7f * u * u, -6.5f * u), Quaternion.Euler(-30f * u, 180f + 120f * u, 0f)); } Line(2, 6.1f, "Nyx", "WHY?!");
                if (t < 3.4f) Shot(Vector3.Lerp(eye0 + Vector3.back * 6f * t, RV(2.2f, 8.5f, z - 12f), S(0f, 1.6f, t)), RV(0f, 4f, z + 8f), 50f); else if (t < 5.2f) Shot(RV(2.4f, 15f - 0.6f * (t - 3.4f), edge - 6.5f), RV(0f, -14f, edge + 11f), 52f); else Shot(RV(7.5f, 7.6f, edge + 9f), RV(0f, 4.6f - 3f * S(7.4f, 8.6f, t), edge), 50f); filmFlash = S(Long - 0.55f, Long - 0.05f, t);
            } }; film.step(0f, 0f);
        }
        void FilmPullUp()
        {
            EndJar(); Hush(); const float Long = 8.6f; float x0 = rvP.x; fallAt = FallDeep - 34f; fallRoot.transform.position = FallO + Vector3.up * fallAt; heron.gameObject.SetActive(false); if (OnBack(Pink_) == null) { BabyOf(Pink_).root.SetParent(transform, false); SeatBaby(Pink_, true); } int say = 0; bool splash = false; glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; fx.StopMusic(0.5f); fx.Play("Wind", 1f); film = new Film { time = Long, end = () => { filmFlash = 0f; glance = 0f; film = null; AfterFall(); }, step = (t, dt) =>
            {
                RiverLook(); RealmLight.Fog(90f, 460f); foreach (var p_ in fallParts) if (p_.s + p_.l > fallAt - 160f && !p_.t.gameObject.activeSelf) p_.t.gameObject.SetActive(true); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } }
                // Straight down, then a hand above the water, then very quiet.
                const float Pool = -34f; float u = Mathf.Clamp01(t / 1.05f), out_ = u < 1f ? 22f * u * u * u : 22f + 26f * (1f - Mathf.Exp(-(t - 1.05f) * 1.1f)) + 1.6f * (t - 1.05f), y = Mathf.Lerp(0f, Pool + 1.7f, 1f - Mathf.Pow(1f - u, 1.7f)) + 2.2f * S(1.6f, 4f, t), nose = u < 1f ? -80f * (1f - u * u * u) : 10f * Mathf.Exp(-(t - 1.05f) * 2f); PoseRide(FV(Mathf.Lerp(x0, 0f, u), y + 0.15f * Mathf.Sin(t * 2f), out_), 180f, nose, 0f, t < 0.9f ? "Dive" : t < 2.4f ? "Glide" : "Hover", 1f); StepBabies(dt, 0f, 9f, t < 1.4f);
                if (!splash && t > 0.95f) { splash = true; if (dt > 0f) { shake = 1f; fx.Play("Boom", 0.8f); fx.Play("Surf", 1f, 0.05f, 0f); for (int i = 0; i < 7; i++) for (int s = -1; s < 2; s += 2) fx.Burst(FV(s * (2.5f + 0.5f * i), Pool + 0.5f, 16f + 3f * i), Color.white, 40, 11f, 1.0f, 1.4f); } } if (dt > 0f && t > 0.9f && t < 2.2f && Mathf.Repeat(t, 0.03f) < dt) for (int s = -1; s < 2; s += 2) fx.Mote(FV(s * 2.4f, Pool + 0.3f, out_ - 1f), new Vector3(-s * 5f, 9f, 2f), Color.white, 1.0f, 0.9f);
                if (dt > 0f && t - dt < 4.2f && t >= 4.2f) { var b = OnBack(Pink_); if (b != null) Once(b, "Cheer", 2.5f); fx.Sing("Croak", 1f, 1.6f); Say("Baby frog", "Croak!"); say = 1; } Line(1, 5.6f, "Nyx", "No. NOT again.");
                if (t < 2.0f) Shot(FV(9f, Pool + 3.4f, 44f), FV(Mathf.Lerp(x0, 0f, u) * 0.5f, Mathf.Max(Pool + 2.5f, y), out_ * 0.8f), 58f); else Shot(FV(4.4f - 0.2f * (t - 2f), y + 2.6f, out_ + 6.6f), FV(0f, y + 0.6f, out_ - 1.4f), 44f); filmFlash = S(Long - 0.6f, Long - 0.05f, t);
            } }; film.step(0f, 0f);
        }
        /// <summary>The cove comes next (part 5).</summary>
        void AfterFall() { fx.Play("LevelClear", 0.8f); Through(StepOutOfRiver); }
    }
}
