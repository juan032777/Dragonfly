using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, part 3 (claude/level-3-final-plan.md): the reeds, seen from the side and flown like the original game: tap to flap. The camera swings round while she flies through a hollow trunk.
    /// Jumping frogs, the wasps' nest, the frog band on the beat, and Pink in his bubble. It lies behind the rock arch on the same way as the river. Also here: the grown frogs along the river, who wave and never hurt.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Metres per second; how hard she falls; how much one flap lifts; the highest she can go.</summary>
        const float RdSpeed = 11f, RdGravity = 21f, RdFlap = 8.4f, RdFastDown = 13f, RdHigh = 13f;
        /// <summary>Along the way: the camera swings from here to here, the trunk, the first frog, the nest, the narrow gap, the band, Pink's bubble, the end.</summary>
        const float RdSwingA = 2086f, RdSwingB = 2126f, RdTrunk = 2100f, RdTrunkTo = 2134f, RdFrogs = 2168f, RdNest = 2440f, RdGap = 2548f, RdBand = 2596f, RdPink = 2934f, RdPinkLate = 3165f, RdEnd = 3222f;
        /// <summary>The jumping frogs: metres from one to the next, seconds they puff their cheeks, seconds from the jump to the top, how near one touches.</summary>
        const float RdStep = 24f, FrogPuff = 1.15f, FrogUp = 0.78f, FrogNear = 1.75f;
        /// <summary>The band: metres per beat (0.55 s), beats per bar; a flap this near the beat (seconds) lights the picture up.</summary>
        const float BeatLong = RdSpeed * 0.55f, BeatNear = 0.13f; const int BarBeats = 4;
        /// <summary>Pink's three layers of reeds: how high, from one gap to the next, how long a gap is.</summary>
        static readonly float[] Layers = { 7.4f, 12.8f, 18.2f }; const float LayerStep = 36f, LayerGap = 15f;
        /// <summary>The tune of the frog band: one fiddle note a beat, 0 to 7, -1 = rest. Every verse one step higher.</summary>
        static readonly int[] BandTune = { 0, 2, 4, 2, 5, 4, 2, -1, 1, 3, 5, 3, 4, 2, 0, -1 };

        // ----------------------------------------------------------------

        enum Fr { Wave, Low, High, Aside, Band } class FrogSpot { public float z, x, top, size = 0.30f; public Fr kind; public CharacterRig rig; public Transform root; public bool puffed, jumped, hit; public string does = ""; public float cheer; } readonly List<FrogSpot> spots = new List<FrogSpot>(); class FrogBody { public Transform root; public CharacterRig rig; public FrogSpot who; } readonly List<FrogBody> frogBodies = new List<FrogBody>();
        class Buzz_ { public Transform t; public int state; public float at; } readonly List<Buzz_> buzzers = new List<Buzz_>(); Transform rdNest, rdBubble; float rdVy, rdK, rdLight, nestT = -1f, bubbleH, pinkFall = -1f; int rdBeat = -1, pinkUp; bool rdStick, rdPopped; readonly float[] rdPath = new float[64]; VTarget bubbleAim;
        /// <summary>Seen from the side now: MAIN (and a tap anywhere) is FLAP.</summary>
        bool ReedsOn => riverOn && rvZ > RdSwingA + 12f && rvZ < RdEnd; float ReedK => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RdSwingA, RdSwingB, rvZ)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(RdEnd - 22f, RdEnd, rvZ));

        void BuildReeds(System.Random rnd, ViewAt view)
        {
            float Rnd(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
            // Grown frogs along the river: on lily pads at the bank; every third sits in the way and hops aside.
            { int i = 0; for (float z = 40f; z < RvArch - 30f; z += 58f) { i++; float s = i % 2 == 0 ? 1f : -1f; bool aside = i % 3 == 0; var q = new FrogSpot { z = z + 8f, x = s * (aside ? 6.2f : 9.6f), kind = aside ? Fr.Aside : Fr.Wave, size = 0.24f + 0.05f * (i % 3) }; spots.Add(q); view(i % 2 == 0 ? "BogLily" : "BogLilyFlower", q.x, 0.02f, q.z, i * 50f, 1.5f); if (aside) view("BogLily", s * 10.6f, 0.02f, q.z, i * 70f, 1.5f); } }
            // The reeds: a wide pool, everything stands on the far side so the view stays free.
            for (float z = RvArch + 14f; z < RdEnd + 60f; z += 7f) { view("ReedWall", -Rnd(8f, 13f), -0.5f, z, Rnd(-20f, 20f) + 90f, Rnd(0.8f, 1.35f)); if (rnd.NextDouble() < 0.7) view("ReedWall", -Rnd(18f, 28f), -0.5f, z + 3f, Rnd(60f, 120f), Rnd(1.3f, 1.9f)); if (rnd.NextDouble() < 0.5) view("BogTree", -Rnd(24f, 40f), -0.6f, z, Rnd(0f, 360f), Rnd(1.1f, 1.7f)); if (rnd.NextDouble() < 0.6) view(rnd.NextDouble() < 0.4 ? "BogLilyFlower" : "BogLily", Rnd(-7f, 9f), 0.02f, z + 2f, Rnd(0f, 360f), Rnd(0.8f, 1.5f)); view(rnd.NextDouble() < 0.4 ? "BogLilyFlower" : "BogLily", Rnd(7f, 19f), 0.02f, z + Rnd(-3f, 3f), Rnd(0f, 360f), Rnd(0.8f, 1.7f)); }
            RvTrunk(RdTrunk, RdTrunkTo);
            void Jump(float z, bool high, float top, Fr band = Fr.Low) { spots.Add(new FrogSpot { z = z, x = 0f, kind = band == Fr.Band ? Fr.Band : high ? Fr.High : Fr.Low, top = top }); view("BogLily", 0f, 0.02f, z, z * 7f, 1.9f); }
            // Every second one only waves, very politely.
            { int i = 0; for (float z = RdFrogs; z < RdNest - 14f; z += RdStep) { i++; if (i > 6) { Jump(z, false, 1.7f); Jump(z + 0.4f, true, 10.4f); } else Jump(z, i % 2 == 0, i % 2 == 0 ? 9.2f : 3.4f); spots.Add(new FrogSpot { z = z + RdStep * 0.5f, x = -4.4f, kind = Fr.Wave, size = 0.34f }); view("BogLilyFlower", -4.4f, 0.02f, z + RdStep * 0.5f, z * 3f, 2f); } }
            // The wasps' nest hangs from a bough; further on the narrow gap: a rock below, a root above.
            view("BogTree", -5.5f, -0.6f, RdNest, 40f, 1.3f); rdNest = view("WaspNest", 0f, 11.2f, RdNest, 0f, 1.5f); if (rdNest != null) foreach (var r in rdNest.GetComponentsInChildren<Renderer>()) r.sharedMaterial = still; Stem(new Vector3(0f, 12.4f, RdNest), new Vector3(-4f, 17f, RdNest + 1f), 0.16f, 10); view("RiverRock", 0f, -1.9f, RdGap, 30f, 1f); var root = view("RootArch", 0f, 0f, RdGap, 90f, 1f); if (root != null) root.localScale = new Vector3(root.localScale.x, root.localScale.y * 1.25f, root.localScale.z); var bug = PropSet.Load("ancientforest")?.Get("Wasp"); for (int i = 0; i < 6; i++) { var h = new GameObject("Wasp").transform; h.SetParent(riverRoot.transform, false); if (bug != null) { var g = Instantiate(bug, h); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * bug.transform.localRotation; g.transform.localScale = bug.transform.localScale * 1.7f; foreach (var r in g.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; } } h.gameObject.SetActive(false); buzzers.Add(new Buzz_ { t = h }); }
            // The frog band: one bar from one to the next; they jump exactly when she is there, if she keeps flying.
            { float bar = BeatLong * BarBeats; for (int b = 1; RdBand + b * bar < RdPink - 12f; b++) { float z = RdBand + b * bar; int v = (b - 1) / 4, k = (b - 1) % 4; if (v == 0 || k % 2 == 0 && v == 1) Jump(z, k % 2 == 1, k % 2 == 1 ? 9.2f : 3.4f, Fr.Band); else { float up = v == 2 && k % 2 == 1 ? 2.2f : 0f; Jump(z, false, 1.6f + up, Fr.Band); Jump(z + 0.4f, true, 10.2f + up, Fr.Band); } spots.Add(new FrogSpot { z = z - bar * 0.5f, x = -4.6f, kind = Fr.Wave, size = 0.36f }); view("BogLilyFlower", -4.6f, 0.02f, z - bar * 0.5f, z, 2.1f); var thing = view("FloatLog", -3.2f, 0.3f, z - bar * 0.5f + 2.6f, 90f, 0.5f); if (thing != null) foreach (var r in thing.GetComponentsInChildren<Renderer>()) r.sharedMaterial = still; } }
            // Pink's three layers of bent reeds, each with gaps.
            for (int l = 0; l < 3; l++) { StemsDone(); for (float z = RdPink - 6f; z < RdPinkLate + 30f; z += 1.1f) { if (LayerOpen(l, z)) continue; for (int k = 0; k < 2; k++) { float x = Rnd(-3.6f, 3.6f), y = Layers[l] + Rnd(-0.3f, 0.3f); Stem(new Vector3(x, y, z), new Vector3(x + Rnd(-1.6f, 1.6f), y + Rnd(-0.25f, 0.25f), z + Rnd(2.6f, 4.4f)), Rnd(0.10f, 0.19f), k == 0 ? 0 : 7); } if (rnd.NextDouble() < 0.3) { float x = Rnd(-3f, 2f); Stem(new Vector3(x, Layers[l] - 0.1f, z), new Vector3(x + 0.2f, Layers[l] - 0.9f, z + 0.5f), 0.26f, 10); } } }
            StemsDone(); rdBubble = new GameObject("Bubble").transform; rdBubble.SetParent(riverRoot.transform, false); { var s = GameObject.CreatePrimitive(PrimitiveType.Sphere); var c = s.GetComponent<Collider>(); if (c != null) Destroy(c); s.transform.SetParent(rdBubble, false); s.transform.localScale = Vector3.one * 3.1f; var r = s.GetComponent<Renderer>(); r.sharedMaterial = glass; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; var g = fx.Glow(rdBubble, new Color(0.35f, 0.75f, 0.85f) * 0.5f, 4.2f); g.transform.localPosition = Vector3.zero; } rdBubble.gameObject.SetActive(false);
            for (int i = 0; i < 9; i++) { var b = new FrogBody { root = new GameObject("Grown frog").transform }; b.root.SetParent(riverRoot.transform, false); b.rig = Big_Rig(2, b.root, "Idle"); b.root.gameObject.SetActive(false); frogBodies.Add(b); }
        }
        static bool LayerOpen(int l, float z) => Mathf.Repeat(z - RdPink - 22f - l * 13f, LayerStep) < LayerGap;

        // Thin stems, all in one mesh for each 90 m.
        List<Vector3> stV; List<Vector3> stN; List<Vector2> stU; List<int> stT; float stZ;
        void Stem(Vector3 a, Vector3 b, float w, int colour)
        {
            if (stV != null && a.z > stZ + 90f) StemsDone(); if (stV == null) { stV = new List<Vector3>(); stN = new List<Vector3>(); stU = new List<Vector2>(); stT = new List<int>(); stZ = a.z; } Vector3 f = (b - a).normalized, s = Vector3.Cross(f, Mathf.Abs(f.y) > 0.9f ? Vector3.right : Vector3.up).normalized, u = Vector3.Cross(s, f); int k = stV.Count; for (int e = 0; e < 2; e++) for (int i = 0; i < 4; i++) { float t = i * 1.5708f; Vector3 n = s * Mathf.Cos(t) + u * Mathf.Sin(t), p = (e == 0 ? a : b) + n * w * (e == 0 ? 1f : 0.55f); stV.Add(RV(p.x, p.y, p.z) - RiverO); stN.Add(new Vector3(-n.x, n.y, -n.z)); stU.Add(RvUv(colour)); } for (int i = 0; i < 4; i++) { int j = (i + 1) % 4; stT.AddRange(new[] { k + i, k + j, k + 4 + i, k + j, k + 4 + j, k + 4 + i, k + i, k + 4 + i, k + j, k + j, k + 4 + i, k + 4 + j }); }
        }
        void StemsDone() { if (stV == null || stV.Count == 0) return; var m = new Mesh { name = "Stems", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(stV); m.SetNormals(stN); m.SetUVs(0, stU); m.SetTriangles(stT, 0); m.RecalculateBounds(); var p = Piece("Stems", m, riverFlat); p.SetParent(riverRoot.transform, false); p.position = RiverO; rvStems.Add((stZ, p)); stV = null; }
        readonly List<(float z, Transform t)> rvStems = new List<(float, Transform)>();

        /// <summary>The hollow trunk: bark outside, dark inside, a lighter edge at both ends, moss on top.</summary>
        void RvTrunk(float z0, float z1)
        {
            const int N = 14, L = 12; var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); float R(int i, int j) => 5.1f + 0.35f * Mathf.Sin(i * 2.4f) + 0.22f * Mathf.Sin(j * 1.7f + i); Vector3 P(int i, int j, float r) { float a = i * 6.28318f / N; return RV(Mathf.Cos(a) * r, 5.2f + Mathf.Sin(a) * r, Mathf.Lerp(z0, z1, j / (float)L) + (j == 0 || j == L ? 0.7f * Mathf.Sin(i * 3.1f) : 0f)) - RiverO; } Vector3 D(int i) { float a = i * 6.28318f / N; return new Vector3(-Mathf.Cos(a), Mathf.Sin(a), 0f); }
            void Quad_(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, int colour) { int k = v.Count; v.AddRange(new[] { a, b, c, d }); n.AddRange(new[] { na, nb, na, nb }); for (int i = 0; i < 4; i++) uv.Add(RvUv(colour)); t.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2, k, k + 2, k + 1, k + 1, k + 2, k + 3 }); }
            for (int i = 0; i < N; i++) { bool moss = i > 1 && i < 6; for (int j = 0; j < L; j++) { Quad_(P(i, j, R(i, j)), P(i + 1, j, R((i + 1) % N, j)), P(i, j + 1, R(i, j + 1)), P(i + 1, j + 1, R((i + 1) % N, j + 1)), D(i), D(i + 1), moss && (i + j) % 3 != 0 ? 7 : i % 3 == 0 ? 11 : 10); Quad_(P(i, j, 4.5f), P(i + 1, j, 4.5f), P(i, j + 1, 4.5f), P(i + 1, j + 1, 4.5f), -D(i), -D(i + 1), 11); } for (int e = 0; e <= L; e += L) Quad_(P(i, e, 4.5f), P(i + 1, e, 4.5f), P(i, e, R(i, e)), P(i + 1, e, R((i + 1) % N, e)), new Vector3(0f, 0.3f, e == 0 ? 1f : -1f), new Vector3(0f, 0.3f, e == 0 ? 1f : -1f), 12); }
            var m = new Mesh { name = "Hollow trunk" }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Hollow trunk", m, riverFlat); p.SetParent(riverRoot.transform, false); p.position = RiverO;
        }

        void ResetReeds(float from)
        {
            foreach (var b in frogBodies) { b.who = null; b.root.gameObject.SetActive(false); } foreach (var q in spots) { q.root = null; q.rig = null; q.puffed = q.jumped = q.hit = false; q.cheer = 0f; q.does = ""; } foreach (var b in buzzers) { b.state = 0; b.t.gameObject.SetActive(false); } nestT = -1f; rdBeat = -1; rdVy = 2f; rdLight = 0f; pinkUp = 0; rdPopped = false; pinkFall = -1f; bubbleH = 5f; rdBubble.gameObject.SetActive(false); bubbleAim = Target_(PopBubble); for (int i = 0; i < rdPath.Length; i++) rdPath[i] = 6f;
        }

        // ---------------------------------------------------------------- the flight

        /// <summary>Tap to flap. Sideways she stays in the middle.</summary>
        void ReedFlight(float dt)
        {
            bool stick = input.Steer.y > 0.5f, flap = input.MainPressed || stick && !rdStick; rdStick = stick; if (rvAuto) { float want = RdSafe(); flap = rvP.y < want - 0.7f && rdVy < 1.5f; } if (inBlack != null || film != null) flap = false; rdVy = Mathf.Max(-RdFastDown, rdVy - RdGravity * dt); if (flap) { rdVy = RdFlap; fx.Play("Flap", 0.7f, 0.06f); nyxRig?.Restart("Fly", 0.05f); if (rvZ > RdBand && rvZ < RdPink) BandBeat(); }
            rvV = new Vector2(0f, rdVy); rvP.x = Mathf.MoveTowards(rvP.x, 0f, 7f * dt); rvP.y += rdVy * dt; float top = Mathf.Lerp(RdHigh, 25f, Mathf.InverseLerp(RdPink - 20f, RdPink, rvZ)); if (rvZ > RdTrunk - 6f && rvZ < RdTrunkTo + 2f) { top = 8.6f; if (rvP.y < 2.2f) { rvP.y = 2.2f; rdVy = 3f; } } if (rvP.y > top) { rvP.y = top; rdVy = Mathf.Min(rdVy, 0f); } if (rvP.y < 1.1f) { rvP.y = 1.1f; rdVy = 5.5f; fx.Play("Surf", 0.3f, 0.2f, 0.2f); fx.Burst(RV(0f, 0.2f, rvZ), Color.white, 14, 4f, 0.3f, 0.4f); }
        }
        /// <summary>For the test tour: how high is safe here.</summary>
        float RdSafe() { if (rvZ < RdTrunkTo) return 5f; if (rvZ > RdPink - 4f) { if (OnBack(Pink_) != null) return 9f; if (pinkUp >= 3) return bubbleH; float l = Layers[pinkUp]; return LayerOpen(pinkUp, rvZ + 2f) ? l + 4f : Mathf.Min(l - 1.6f, 99f); } if (rvZ > RdNest - 8f && rvZ < RdGap + 3f) return 4.4f; FrogSpot lo = null, hi = null; foreach (var q in spots) { if (q.kind == Fr.Wave || q.kind == Fr.Aside || q.z < rvZ - 1.5f || q.z > rvZ + 25f) continue; if (q.top > 6f) hi = hi ?? q; else lo = lo ?? q; } if (lo != null && hi != null) return Mathf.Abs(lo.z - hi.z) < 2f ? (lo.top + hi.top) * 0.5f + 1.1f : lo.z < hi.z ? 8f : 4.5f; return lo != null ? 8f : hi != null ? 4.5f : 6f; }

        void BandBeat() { float b = (rvZ - RdBand) / BeatLong, off = Mathf.Abs(b - Mathf.Round(b)) * 0.55f; if (off > BeatNear) return; rdLight = 1f; fx.Play("Ting", 0.4f, 0.1f); for (int i = 0; i < 4; i++) fx.Burst(RV(-3f, rvP.y + Random.Range(-5f, 6f), rvZ + Random.Range(-6f, 14f)), Color.HSVToRGB(Random.value, 0.55f, 1f), 12, 4f, 0.42f, 0.8f); var blue = OnBack(Blue_); if (blue != null) Once(blue, "Cheer", 0.45f); }

        void StepReeds(float dt, float v)
        {
            StepFrogs(dt, v); if (!riverOn || inBlack != null) return; foreach (var s in rvStems) { bool on = s.z < rvZ + 130f && s.z + 100f > rvZ - 45f; if (s.t.gameObject.activeSelf != on) s.t.gameObject.SetActive(on); } if (rvZ < RvArch - 40f) return; if (rvZ < RvArch + 30f) rvRushTo = 1f; rdPath[(int)(rvZ * 2f) % rdPath.Length] = rvP.y; if (rdLight > 0f) { rdLight -= dt * 3f; filmFlash = Mathf.Max(0f, rdLight) * 0.10f; }
            if (rvZ > RdSwingA && rvZ < RdFrogs && RvOnce(23)) { tip = input.OnPad ? "Tap A to flap" : "Tap to flap"; tipT = 6f; } FetchLate(); StepWasps(dt); if (!riverOn || inBlack != null) return; StepBand(); StepPink(dt);
        }
        /// <summary>A baby she missed on the river: the grown frogs kept him. Nobody gets left behind.</summary>
        void FetchLate() { if (rvZ < RdFrogs + 6f || rvZ > RdNest) return; if (OnBack(Orange_) == null) Late(Orange_); else if (OnBack(Blue_) == null && rvZ > RdFrogs + 30f) Late(Blue_); void Late(int who) { rvLog.gameObject.SetActive(false); SeatBaby(who); if (RvOnce(24)) Say("Nyx", "The frogs kept him for us! Got you!"); } }

        // ---------------------------------------------------------------- the grown frogs

        void StepFrogs(float dt, float v)
        {
            foreach (var q in spots)
            {
                float d = q.z - rvZ; bool see = d < (rdK > 0.3f ? 46f : 95f) && d > (rdK > 0.3f ? -22f : -10f); if (!see) { if (q.root != null) { foreach (var b in frogBodies) if (b.who == q) { b.who = null; b.root.gameObject.SetActive(false); } q.root = null; q.rig = null; } continue; }
                if (q.root == null) { foreach (var b in frogBodies) if (b.who == null) { b.who = q; q.root = b.root; q.rig = b.rig; q.does = ""; b.root.gameObject.SetActive(true); break; } if (q.root == null) continue; }
                float soon = d / Mathf.Max(4f, v), x = q.x, y = 0.05f, fat = 1f, tall = 1f, turn = q.z > RvArch ? -52f : q.x > 0f ? 25f : -25f; string does = "Idle"; if (q.cheer > 0f) { q.cheer -= dt; does = "Party"; y += 0.8f * Mathf.Abs(Mathf.Sin(q.cheer * 7f)); }
                if (q.kind == Fr.Wave) { if (d < 42f) does = "Party"; if (rvZ > RdBand - 20f && rvZ < RdPink) { float b = Mathf.Repeat((rvZ - RdBand) / BeatLong, 1f); y += 0.7f * Mathf.Sin(b * Mathf.PI); tall = 1f - 0.12f * (1f - Mathf.Sin(b * Mathf.PI)); } }
                else if (q.kind == Fr.Aside) { float u = Mathf.Clamp01((2.1f - soon) / 0.7f); x = Mathf.Lerp(q.x, Mathf.Sign(q.x) * 10.6f, u); y += 2.6f * Mathf.Sin(u * Mathf.PI); if (u > 0f && !q.jumped) { q.jumped = true; fx.Play("Croak", 0.5f, 0.2f); fx.Play("Boing", 0.3f, 0.2f); } if (u >= 1f) { does = "Party"; if (!q.hit) { q.hit = true; fx.Burst(RV(x, 0.2f, q.z), Color.white, 20, 5f, 0.35f, 0.5f); } } }
                else
                {
                    // Full cheeks first, then the jump; at the top exactly when she is there.
                    if (soon < FrogUp + FrogPuff && soon > FrogUp) { float u = 1f - (soon - FrogUp) / FrogPuff; fat = 1f + 0.30f * u; tall = 1f - 0.16f * u; if (!q.puffed) { q.puffed = true; fx.Play("Hiss", 0.18f, 0.2f); } } if (soon < 2.6f && soon > -0.1f && Mathf.Repeat(rvT, 0.09f) < dt) for (float h = 2.4f; h < q.top + 1.6f; h += 1.5f) fx.Mote(RV(0f, h, q.z), Vector3.zero, new Color(1f, 0.95f, 0.6f), h + 1.5f >= q.top + 1.6f ? 0.6f : 0.3f, 0.14f);
                    if (soon <= FrogUp) { float a = soon / FrogUp; if (!q.jumped) { q.jumped = true; fx.Play("Boing", 0.5f, 0.15f); fx.Play("Croak", 0.6f, 0.2f); fx.Burst(RV(0f, 0.2f, q.z), Color.white, 16, 4f, 0.3f, 0.5f); } if (a > -1f) { y = q.top * (1f - a * a); tall = 1.10f; fat = 0.94f; } else if (!q.hit && a > -1.4f) { fat = 1.2f; tall = 0.8f; } }
                    if (!q.hit && Mathf.Abs(d) < 1.5f && Mathf.Abs(rvP.y - (y + 1.1f)) < FrogNear) { q.hit = true; float up = rvP.y > y + 1.1f ? 1f : -1f; rdVy = 7f * up; fx.Play("Boing", 0.8f); Once_(q); if (safeT <= 0f && !noHurt) { RvNip(RV(0f, rvP.y, rvZ)); if (!riverOn || inBlack != null) return; } }
                }
                if (q.does != does) { q.does = does; q.rig?.Play(does, 0.2f); } q.root.SetPositionAndRotation(RV(x, y, q.z), Quaternion.Euler(0f, turn, 0f)); q.root.localScale = new Vector3(q.size * fat, q.size * tall, q.size * fat);
            }
            void Once_(FrogSpot s) { s.rig?.Restart("Croak", 0.05f); s.does = "Croak"; }
        }
        /// <summary>A baby is saved: every frog in sight jumps for joy.</summary>
        void FrogsCheer() { foreach (var q in spots) if (q.root != null) q.cheer = 2.6f; if (spots.Exists(q => q.root != null)) fx.Play("Croak", 0.6f, 0.3f, 0f); }

        // ---------------------------------------------------------------- the wasps: right behind her, until the narrow gap

        void StepWasps(float dt)
        {
            if (nestT < 0f) { if (rvZ < RdNest - 3f || rvZ > RdGap) return; nestT = 0f; fx.Play("Hiss", 0.8f); Say("Flex", "Wasps! WASPS!"); Say("Nyx", "Through the gap!"); shake = 0.3f; foreach (var b in buzzers) { b.state = 1; b.t.gameObject.SetActive(true); } } if (nestT > 26f) return; nestT += dt; if (rdNest != null && nestT < 2f) rdNest.rotation = Quaternion.Euler(0f, 180f, 14f * Mathf.Sin(nestT * 26f) * (1f - nestT / 2f)); if (nestT < 11f && Mathf.Repeat(nestT, 0.3f) < dt) fx.Play("Hum", 0.18f, 0.3f);
            if (Mathf.Abs(rvZ - RdGap) < 1.2f && (rvP.y < 3.1f || rvP.y > 6.6f) && safeT <= 0f && !noHurt) { rdVy = rvP.y < 3.1f ? 7f : -5f; RvNip(RV(0f, rvP.y, rvZ)); if (!riverOn || inBlack != null) return; }
            for (int i = 0; i < buzzers.Count; i++)
            {
                var b = buzzers[i]; if (b.state == 0) continue; if (b.state == 1)
                {
                    float back = Mathf.Lerp(16f, 4.2f, Mathf.SmoothStep(0f, 1f, nestT / 3f)) + 1.9f * i, z = rvZ - back; float y = rdPath[Mathf.Max(0, (int)(z * 2f)) % rdPath.Length] + 0.5f * Mathf.Sin(nestT * 6f + i * 1.7f), k = Mathf.Clamp01((nestT - 0.1f * i) / 1.1f); Vector3 at = Vector3.Lerp(RV(0f, 10.6f, RdNest), RV(0.6f * Mathf.Sin(nestT * 4f + i), y, z), k); b.t.SetPositionAndRotation(at, Quaternion.Euler(8f * Mathf.Sin(nestT * 9f + i), 180f, 0f)); if (z < RdGap - 0.6f) continue;
                    b.state = 2; b.at = nestT; fx.Sing("Pop", 1f, 0.9f + 0.13f * i); fx.Burst(RV(1.6f, 4.8f, RdGap), new Color(1f, 0.85f, 0.3f), 16, 4f, 0.3f, 0.5f); foreach (var q in babies_) if (q != null && q.seat >= 0) Once(q, "Croak", 0.3f); continue;
                }
                // Stuck, one beside the other, kicking.
                float w = nestT - b.at; b.t.SetPositionAndRotation(RV(1.7f + 0.2f * (i % 2), 3.3f + 0.62f * i, RdGap - 0.9f - 0.25f * (i % 3)), Quaternion.Euler(0f, 180f, 14f * Mathf.Sin(w * 24f + i))); b.t.localScale = Vector3.one * (1f + 0.35f * Mathf.Exp(-w * 7f)); if (rvZ > RdGap + 60f) { b.state = 0; b.t.gameObject.SetActive(false); }
            }
        }

        // ---------------------------------------------------------------- the frog band

        void StepBand()
        {
            if (rvZ < RdBand - BeatLong * 4f || rvZ > RdPink + 4f) return; if (RvOnce(25)) { fx.StopMusic(0.6f); Say("Flex", "Is that... a band?"); tip = "Flap to the beat!"; tipT = 5f; } int beat = Mathf.FloorToInt((rvZ - RdBand) / BeatLong); if (beat == rdBeat) return; rdBeat = beat; if (rvZ > RdPink - 6f) { if (RvOnce(26)) { fx.PlayMusic("HollowRun", 1f); FrogsCheer(); } return; }
            int inBar = (beat % BarBeats + BarBeats) % BarBeats, verse = Mathf.Max(0, beat / (BarBeats * 4)); if (inBar == 0) fx.Play("Croak", 0.75f, 0f, 0f); else if (inBar == 2) fx.Play("Croak", 0.5f, 0.02f, 0f); fx.Play(inBar % 2 == 0 ? "Boom" : "Pop", inBar % 2 == 0 ? 0.16f : 0.45f, 0f, 0f); if (beat < 0) return; int n = BandTune[beat % BandTune.Length]; if (n >= 0) fx.Sing("Fid" + n, 0.85f, Mathf.Pow(2f, verse * 2f / 12f)); if (rdLight < 0.3f) rdLight = 0.3f;
        }

        // ---------------------------------------------------------------- Pink, in his bubble

        void StepPink(float dt)
        {
            if (rvZ < RdPink - 30f || OnBack(Pink_) != null) return; var b = BabyOf(Pink_); if (rdPopped)
            {
                // The bubble is gone: he falls, right onto her back.
                pinkFall += dt; float u = Mathf.Clamp01(pinkFall / 0.8f); b.root.position = Vector3.Lerp(b.root.position, nyxView.position + Vector3.up * (1.2f - u), u * u); if (u < 1f) return; SeatBaby(Pink_); Once(b, "Hide", 1.4f); FrogsCheer(); Say("Nyx", "Four! ...Don't look so sad. That was MY turn to pop one."); return;
            }
            if (!rdBubble.gameObject.activeSelf) { rdBubble.gameObject.SetActive(true); Wild(Pink_, "Cheer"); bubbleH = 6f; fx.Play("Croak", 0.8f); Say("Nyx", "He's FLYING! Up there!"); tip = "Follow him up, through the gaps"; tipT = 6f; }
            bool late = rvZ > RdPinkLate; if (late) pinkUp = 3; float me = rvP.y; if (rvZ > RdPink - 6f && pinkUp < 3) { float l = Layers[pinkUp]; if (LayerOpen(pinkUp, rvZ)) { if (me > l + 0.6f) { pinkUp++; fx.Play("Whoosh", 0.7f); fx.Play("Chime", 0.6f, 0f); } } else if (me > l - 0.9f && me < l + 1f) { rvP.y = l - 0.9f; rdVy = -2.5f; fx.Play("Snap", 0.3f, 0.2f, 0.15f); fx.Burst(RV(0f, l, rvZ), new Color(0.5f, 0.8f, 0.4f), 8, 3f, 0.25f, 0.4f); } } if (pinkUp > 0 && !late) { float l = Layers[Mathf.Min(pinkUp, 3) - 1]; if (rvP.y < l + 0.9f && rvP.y > l - 1.5f) { rvP.y = l + 0.9f; rdVy = 3.5f; } }
            float goal = late ? Mathf.Clamp(me, 3f, 20f) : pinkUp < 3 ? Layers[pinkUp] + 3f : 21.6f; bubbleH = Mathf.MoveTowards(bubbleH, goal, (late ? 9f : 4.5f) * dt); Vector3 at = RV(-0.4f, bubbleH + 0.4f * Mathf.Sin(rvT * 1.9f), rvZ + 11f + 1.2f * Mathf.Sin(rvT * 0.9f)); rdBubble.position = at; rdBubble.localScale = new Vector3(1f + 0.05f * Mathf.Sin(rvT * 5f), 1f - 0.05f * Mathf.Sin(rvT * 5f), 1f); b.root.SetPositionAndRotation(at + Vector3.down * 0.5f, Quaternion.Euler(0f, -60f + 20f * Mathf.Sin(rvT), 8f * Mathf.Sin(rvT * 2f))); BabyBeam(at + Vector3.up, dt); bubbleAim.at = at; bubbleAim.on = pinkUp >= 3; if (pinkUp >= 3 && RvOnce(27)) { tip = "FIRE pops the bubble!"; tipT = 5f; } if (late && rvZ > RdEnd - 26f) PopBubble();
        }
        void PopBubble() { if (rdPopped) return; rdPopped = true; pinkFall = 0f; bubbleAim.on = false; rdBubble.gameObject.SetActive(false); fx.Play("Pop", 1f); fx.Burst(rdBubble.position, new Color(0.7f, 0.95f, 1f), 40, 6f, 0.4f, 0.6f); BabyOf(Pink_).rig?.Play("Tumble", 0.05f); }

        // ---------------------------------------------------------------- the camera from the side; upright phones see a bit more of what comes

        void ReedCamera(ref Vector3 eye, ref Vector3 look)
        {
            float half = Mathf.Tan((Fov + 3f) * 0.5f * Mathf.Deg2Rad), far = Mathf.Clamp((cam.aspect < 1f ? 9.5f : 13f) / (half * cam.aspect), 17f, 34f), a = Mathf.Lerp(0f, cam.aspect < 1f ? 62f : 78f, rdK) * Mathf.Deg2Rad, lead = (cam.aspect < 1f ? 4.8f : 6.5f) - 5.6f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RdNest + 2f, RdNest + 22f, rvZ)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(RdGap + 14f, RdGap + 34f, rvZ)), mid = rvZ > RdPink - 25f ? Mathf.Lerp(6.6f, Mathf.Max(6.6f, rvP.y), Mathf.InverseLerp(RdPink - 25f, RdPink, rvZ)) : 6.6f, low = cam.aspect < 1f ? -3.2f : -0.4f; Vector3 l = RV(0f, mid + low, rvZ + lead), e = RV(Mathf.Sin(a) * far, mid + low + 2.6f, rvZ + lead - Mathf.Cos(a) * far); eye = Vector3.Lerp(eye, e, rdK); look = Vector3.Lerp(look, l, rdK);
        }
    }
}
