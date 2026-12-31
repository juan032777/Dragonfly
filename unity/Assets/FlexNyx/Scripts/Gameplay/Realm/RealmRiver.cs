using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, only the river flight so far (top of claude/level-3-plan.md): River Rapids from the original game, from the bog down to the sea, with our Flex on Nyx, in the evening light.
    /// Rocks to fly round, logs to fly over, giant roots to fly under, fish that leap across, waterfall gates with one gap. The ring shows the safe way. Playable from a test button; ends through the rock arch.
    /// Its own place: x = to the right of the river's middle, y = above the water, z = along the river. The river runs towards the setting sun.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Metres per second at the start and at the end; sideways, up and down; how quickly she answers.</summary>
        const float RiverSlow = 17f, RiverQuick = 20.8f, RiverSide = 11f, RiverUp = 9f, RiverAnswer = 55f;
        /// <summary>How far from the middle and how high she can fly.</summary>
        const float RiverRoom = 7.6f, RiverLow = 1.0f, RiverHigh = 9.6f;
        /// <summary>Along the river (metres): the first thing, logs and roots from here, the save point, fish from here, the gates, the arch at the end.</summary>
        const float RvFirst = 70f, RvLogs = 420f, RvMid = 845f, RvFish = 890f, RvGates = 1290f, RvArch = 2080f;
        /// <summary>Metres from one thing to the next: rocks, logs and roots, fish, gates. On easy a little more room.</summary>
        static float RvRoom(float z) => (z < RvLogs ? 33f : z < RvMid ? 32f : z < RvGates ? 29f : 47f) * Difficulty.Of(1.12f, 1f, 0.94f);
        /// <summary>A fish: seconds in the air before it is over the middle, how high it leaps, how near it hits; shots until it dives.</summary>
        const float RingSize = 1f, FishSoon = 1.95f, FishHigh = 5.2f, FishHits = 1.55f;

        // ----------------------------------------------------------------

        enum Rv { Rock, Log, Root, Fish, Gate } class RvThing { public Rv kind; public float z, x, r, high; public int dir; public bool done, out_; public Transform view; public Mark mark; public Vector3 at; public VTarget aim; } class RvRing { public float z, x, y; public bool got; public Transform view; } class RvView { public float z; public Transform t; }
        static readonly Vector3 RiverO = new Vector3(3000f, 900f, 0f); static Vector3 RV(float x, float y, float z) => RiverO + new Vector3(-(RvBend(z) + x), y, -z); static float RvBend(float z) => (7.5f * Mathf.Sin(z * 0.030f) * Mathf.Clamp01(z / 60f) + 5f * Mathf.Sin(z * 0.0105f)) * Mathf.SmoothStep(1f, 0f, (z - RvArch + 50f) / 60f);
        GameObject riverRoot; Mesh rvHoop; Material riverMat, riverFlat; readonly List<RvThing> rvThings = new List<RvThing>(); readonly List<RvRing> rvRings = new List<RvRing>(); readonly List<RvView> rvViews = new List<RvView>(); bool riverOn; float rvToldAt = 1f; float rvZ, rvT, rvSound; Vector2 rvP, rvV; int rvTold;
        static readonly string[] RvColours = { "6fb457", "e2c88f", "eafcff", "3fb2d6", "2f9cc9", "d6f6ff", "8fbf9c", "5da04a", "ffd2a0", "ffd75a", "8a6040", "4a3326", "c99a66", "a4614a", "bd7a58", "7f4a3c" }; static Vector2 RvUv(int c) => new Vector2((c + 0.5f) / 16f, 0.25f);

        /// <summary>A strip along the river between two edges, in one colour.</summary>
        Transform RvStrip(string name, System.Func<float, float> left, System.Func<float, float> right, float y, float z0, float z1, float step, int colour)
        {
            int n = Mathf.CeilToInt((z1 - z0) / step); var v = new Vector3[(n + 1) * 2]; var nr = new Vector3[v.Length]; var uv = new Vector2[v.Length]; var t = new int[n * 6]; for (int i = 0; i <= n; i++) { float z = Mathf.Min(z1, z0 + i * step); v[i * 2] = RV(left(z), y, z) - RiverO; v[i * 2 + 1] = RV(right(z), y, z) - RiverO; for (int k = 0; k < 2; k++) { nr[i * 2 + k] = Vector3.up; uv[i * 2 + k] = RvUv(colour); } if (i == n) break; int q = i * 6, a = i * 2; t[q] = a; t[q + 1] = a + 2; t[q + 2] = a + 1; t[q + 3] = a + 1; t[q + 4] = a + 2; t[q + 5] = a + 3; }
            var m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.vertices = v; m.normals = nr; m.uv = uv; m.triangles = t; m.RecalculateBounds(); var p = Piece(name, m, riverFlat); p.SetParent(riverRoot.transform, false); p.position = RiverO; return p;
        }

        /// <summary>The clean flat colours: for the river and for the evening sea at the end of level 2's cave.</summary>
        void RiverColours()
        {
            if (riverFlat != null) return; riverMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); riverMat.SetTexture("_BaseMap", Raw("RapidsPalette", 64, 2, TextureFormat.RGBA32)); riverMat.SetFloat("_Shine", 0.1f); riverMat.SetFloat("_Lift", 0.08f);
            var pic = new Texture2D(16, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "River colours" }; for (int i = 0; i < 16; i++) { ColorUtility.TryParseHtmlString("#" + RvColours[Mathf.Min(i, RvColours.Length - 1)], out var c); pic.SetPixel(i, 0, c); pic.SetPixel(i, 1, i == 9 ? c * 0.8f : i == 5 || i == 2 || i == 8 ? c * 0.35f : Color.black); } pic.Apply(false); riverFlat = new Material(riverMat); riverFlat.SetTexture("_BaseMap", pic); riverFlat.SetFloat("_Shine", 0f); riverFlat.SetFloat("_Lift", 0f);
        }
        /// <summary>The sea seen from above in the evening (the planning chat's note, Dec 31): one calm deep blue sheet, one lighter blue round the shore with a clean curved edge, a few thin pale lines, the sun's shine as one long strip.</summary>
        Transform CalmSea(Transform parent, Vector3 at, float shore)
        {
            RiverColours(); var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); void Disc(System.Func<float, float> r, float y, int c) { int k = v.Count; const int N = 96; v.Add(new Vector3(0f, y, 0f)); uv.Add(RvUv(c)); for (int i = 0; i <= N; i++) { float a = i * 6.28318f / N; v.Add(new Vector3(Mathf.Cos(a) * r(a), y, Mathf.Sin(a) * r(a))); uv.Add(RvUv(c)); if (i < N) t.AddRange(new[] { k, k + i + 2, k + i + 1 }); } }
            void Line(float x, float z, float l, float w, float turn, float y, int c) { int k = v.Count; Vector3 a = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)), b = new Vector3(-a.z, 0f, a.x), m = new Vector3(x, y, z); v.Add(m - a * l); v.Add(m + b * w); v.Add(m + a * l); v.Add(m - b * w); for (int i = 0; i < 4; i++) uv.Add(RvUv(c)); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            Disc(a => 1450f, 0f, 4); Disc(a => shore * (1f + 0.10f * Mathf.Sin(a * 3f + 0.6f) + 0.05f * Mathf.Sin(a * 5f)), 0.7f, 3); var r_ = new System.Random(5); for (int i = 0; i < 90; i++) { float a = 6.28318f * (float)r_.NextDouble(), d = shore * 1.25f + 420f * Mathf.Pow((float)r_.NextDouble(), 1.4f); Line(Mathf.Cos(a) * d, Mathf.Sin(a) * d, 5f + 9f * (float)r_.NextDouble(), 0.35f, 0.5f * Mathf.Sin(i), 1.2f, 5); }
            Vector3 sun = Shader.GetGlobalVector("_RealmDisc"); sun.y = 0f; if (sun.sqrMagnitude > 0.01f) { float face = Mathf.Atan2(sun.z, sun.x); for (int i = 0; i < 16; i++) { float d = shore * 1.2f + i * i * 4.2f + i * 14f; Line(Mathf.Cos(face) * d, Mathf.Sin(face) * d, 9f + 1.9f * i + 5f * Mathf.Sin(i * 2.3f), 2.2f + 0.7f * i, face + 1.5708f, 1.4f, 8); } }
            var q = new Mesh { name = "Calm sea" }; q.SetVertices(v); q.SetUVs(0, uv); var n = new Vector3[v.Count]; for (int i = 0; i < n.Length; i++) n[i] = Vector3.up; q.normals = n; q.SetTriangles(t, 0); q.RecalculateBounds(); var p = Piece("Calm sea", q, riverFlat); p.SetParent(parent, false); p.position = at; return p;
        }

        const float SeaDrop = -230f;
        void BuildRiver()
        {
            riverRoot = new GameObject("Level 3: the river"); riverRoot.transform.SetParent(transform, false); RiverColours();
            const float A = BogFrom - 260f, E = RdEnd + 34f, Far = RdEnd + 920f; float W(float z) => RvWide(z); System.Func<float, float> L(float more) => z => -W(z) - more; System.Func<float, float> R(float more) => z => W(z + 9f) + more;
            RvStrip("Grass", z => -420f, z => 420f, -0.60f, A, E, 12f, 0); RvStrip("Sand", L(3.4f), R(3.4f), -0.30f, A, E, 3f, 1); RvStrip("Foam line", L(0.7f), R(0.7f), -0.16f, A, E, 3f, 2); RvStrip("River", L(0f), R(0f), -0.06f, A, E, 3f, 3); RvStrip("Deep water", z => -W(z) * 0.62f + 0.8f * Mathf.Sin(z * 0.3f), z => W(z) * 0.55f + 0.8f * Mathf.Sin(z * 0.4f), 0f, A, E, 3f, 4);
            { var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); void Down(float x0, float x1, float y0, float y1, float o, int c) { int k = v.Count; v.Add(RV(x0, y0, E + o) - RiverO); v.Add(RV(x1, y0, E + o) - RiverO); v.Add(RV(x0, y1, E + o) - RiverO); v.Add(RV(x1, y1, E + o) - RiverO); for (int i = 0; i < 4; i++) { n.Add(new Vector3(0f, 0.5f, -0.86f)); uv.Add(RvUv(c)); } t.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2, k, k + 2, k + 1, k + 1, k + 2, k + 3 }); } Down(-420f, 420f, -0.3f, -120f, 0.05f, 13); Down(-47f, 47f, 0f, -120f, 0.4f, 3); var r_ = new System.Random(4); for (int i = 0; i < 260; i++) { float x = -46f + 92f * (float)r_.NextDouble(), y = -70f * (float)r_.NextDouble(); Down(x, x + 0.15f + 0.4f * (float)r_.NextDouble(), y, y - 5f - 9f * (float)r_.NextDouble(), 0.5f, i % 3 == 0 ? 2 : 5); } var m = new Mesh { name = "Over the edge", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Over the edge", m, riverFlat); p.SetParent(riverRoot.transform, false); p.position = RiverO; }
            RvStrip("The sea far below", z => -900f, z => 900f, SeaDrop, E + 20f, Far, 60f, 4);
            var rnd = new System.Random(8); float Rnd(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
            // Thin pale lines on the water: they show how quick it goes.
            { var v = new List<Vector3>(); var t = new List<int>(); for (float z = BogFrom - 100f; z < E; z += 5.5f) { float x = Rnd(-8.5f, 8.5f) * (z < -60f ? 2f : 1f), l = Rnd(1.5f, 4f); int k = v.Count; v.Add(RV(x - 0.09f, 0.05f, z) - RiverO); v.Add(RV(x, 0.05f, z + l * 0.5f) - RiverO); v.Add(RV(x + 0.09f, 0.05f, z) - RiverO); v.Add(RV(x, 0.05f, z - l * 0.5f) - RiverO); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); } for (int i = 0; i < 260; i++) { float z = E + 20f + 500f * (float)rnd.NextDouble(), x = Rnd(-130f, 130f), l = Rnd(4f, 12f); int k = v.Count; v.Add(new Vector3(-x - l, SeaDrop + 0.2f, -z)); v.Add(new Vector3(-x, SeaDrop + 0.2f, -z - 0.35f)); v.Add(new Vector3(-x + l, SeaDrop + 0.2f, -z)); v.Add(new Vector3(-x, SeaDrop + 0.2f, -z + 0.35f)); t.AddRange(new[] { k, k + 2, k + 1, k, k + 3, k + 2, k, k + 1, k + 2, k, k + 2, k + 3 }); } var m = new Mesh { name = "Lines on the water" }; m.SetVertices(v); var n = new Vector3[v.Count]; var uv = new Vector2[v.Count]; for (int i = 0; i < n.Length; i++) { n[i] = Vector3.up; uv[i] = RvUv(5); } m.normals = n; m.uv = uv; m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Lines on the water", m, riverFlat); p.SetParent(riverRoot.transform, false); p.position = RiverO; }
            // Soft hills far away.
            for (int i = -23; i < 44; i++) { float z = -40f + i * 80f, s = i % 2 == 0 ? 1f : -1f, x = s * Rnd(230f, 330f), r = Rnd(60f, 105f); Hill(z, x, r); } void Hill(float z, float x, float r) { const int A_ = 14, B_ = 5; var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= B_; j++) for (int i = 0; i <= A_; i++) { float a = i * 6.2832f / A_, b = j * 1.5708f / B_; var d = new Vector3(Mathf.Cos(a) * Mathf.Cos(b), Mathf.Sin(b), Mathf.Sin(a) * Mathf.Cos(b)); v.Add(new Vector3(d.x * r, d.y * r * 0.42f, d.z * r)); n.Add(d); uv.Add(RvUv(6)); if (j < B_ && i < A_) { int k = j * (A_ + 1) + i; t.AddRange(new[] { k, k + A_ + 1, k + 1, k + 1, k + A_ + 1, k + A_ + 2 }); } } var m = new Mesh { name = "Hill" }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Hill", m, riverFlat); p.SetParent(riverRoot.transform, false); p.position = RV(x - RvBend(z), -3f, z); }
            Transform View(string n, float x, float y, float z, float turn, float size) { var g = Spawn(n, RV(x, y, z), Quaternion.Euler(0f, 180f + turn, 0f), size, riverMat); if (g == null) return null; g.transform.SetParent(riverRoot.transform, true); rvViews.Add(new RvView { z = z, t = g.transform }); return g.transform; }
            int side = 1; for (float z = -20f; z < RvArch - 10f; z += 8.5f) { side = -side; View("BogTree", side * (18f + Rnd(0f, 8f)), -0.6f, z, Rnd(0f, 360f), Rnd(0.85f, 1.35f)); if (z % 17f < 8.5f) View("BogTree", -side * (34f + Rnd(0f, 22f)), -0.6f, z + 4f, Rnd(0f, 360f), Rnd(1f, 1.5f)); } for (float z = 3f; z < RvArch - 20f; z += 10f) { side = -side; View(rnd.NextDouble() < 0.66 ? "ReedWall" : "BankStone", side * 13.4f, -0.3f, z, Rnd(0f, 360f), Rnd(0.7f, 1f)); } for (float z = 12f; z < RvArch; z += 26f) { side = -side; View(rnd.NextDouble() < 0.5 ? "BogLily" : "BogLilyFlower", side * Rnd(7.4f, 9f), 0.02f, z, Rnd(0f, 360f), Rnd(0.8f, 1.15f)); }
            BuildBog(rnd, View); BuildReeds(new System.Random(21), View);
            // The ring: a thin golden hoop, so the way behind it shows.
            { const int N = 36, K = 5; const float R0 = 2.35f, T0 = 0.05f; var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int i = 0; i <= N; i++) for (int k = 0; k <= K; k++) { float a = i * 6.28318f / N, b = k * 6.28318f / K; var o = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); var d = o * Mathf.Cos(b) + Vector3.forward * Mathf.Sin(b); v.Add(o * R0 + d * T0); n.Add(d); uv.Add(RvUv(9)); if (i < N && k < K) { int q = i * (K + 1) + k; t.AddRange(new[] { q, q + 1, q + K + 1, q + 1, q + K + 2, q + K + 1 }); } } rvHoop = new Mesh { name = "Hoop" }; rvHoop.SetVertices(v); rvHoop.SetNormals(n); rvHoop.SetUVs(0, uv); rvHoop.SetTriangles(t, 0); rvHoop.RecalculateBounds(); }
            // What is in the way: the kinds of the original game, in an order that goes easy, harder, twist, test.
            void Ring(float z, float x, float y) { var g = Piece("Thin ring", rvHoop, riverFlat); g.SetParent(riverRoot.transform, false); g.SetPositionAndRotation(RV(x, y, z), Quaternion.Euler(0f, 180f, 0f)); g.localScale = Vector3.one * RingSize; rvRings.Add(new RvRing { z = z, x = x, y = y, view = g }); rvViews.Add(new RvView { z = z, t = g }); }
            RvThing Thing(Rv k, float z, float x, float r, float high, string model, float size, float turn) { var q = new RvThing { kind = k, z = z, x = x, r = r, high = high }; q.view = View(model, x, k == Rv.Fish ? -3f : 0f, z, turn, size); if (k == Rv.Fish && q.view != null) { rvViews.RemoveAt(rvViews.Count - 1); q.view.gameObject.SetActive(false); } rvThings.Add(q); return q; }
            int n_ = 0, moths = 0, gates_ = 0; blueGates.Clear();
            // The old mangroves: roots to fly under, trunks to fly round.
            for (float z = RootsFrom; z < RootsTo - 10f; z += 36f) { n_++; if (n_ % 3 == 1) { Thing(Rv.Root, z, 0f, 99f, 5.4f, "RootArch", 1f, Rnd(-7f, 7f)); Ring(z, Rnd(-2f, 2f), 2.3f); } else { float s = n_ % 2 == 0 ? 1f : -1f, off = s * Rnd(0.8f, 2.6f); Thing(Rv.Rock, z, off, 2.0f, 30f, "BogTree", 0.95f, Rnd(0f, 360f)); if (n_ % 3 == 0) Thing(Rv.Rock, z + 17f, -s * 5.6f, 2.0f, 30f, "BogTree", 0.9f, Rnd(0f, 360f)); Ring(z, off - s * 5.0f, 3.4f + 2.2f * (n_ % 2)); } } n_ = 0;
            // In front of the flood: quick, simple things.
            void Flood() { int f = 0; for (float z = RvDam + 85f; z < RvArch - 45f; z += 41f) { f++; float s = f % 2 == 0 ? 1f : -1f; if (f % 3 == 0) { Thing(Rv.Root, z, 0f, 99f, 5.4f, "RootArch", 1f, 0f); Ring(z, 0f, 3.4f); } else { float off = s * 2.2f; Thing(Rv.Rock, z, off, 2.4f, 4.5f, "RiverRock", 1f, Rnd(0f, 360f)); Ring(z, off - s * 5.4f, 4.2f); } } }
            for (float z = RvFirst; z < RvDam - 55f; z += RvRoom(z))
            {
                if (z > RvMid - 25f && z < RvFish || z > HeronOne - 12f && z < HeronOne + HeronRoom || z > HeronTwo - 12f && z < HeronTwo + HeronRoom) continue; double r = rnd.NextDouble(); n_++; float x = 0f, y = 4.2f;
                if (z >= RvGates) { x = (n_ % 2 == 0 ? 1f : -1f) * Rnd(1.2f, 4.2f); y = Rnd(2.6f, 6.4f); bool low = gates_ == 1 || gates_ == 4; gates_++; var gate_ = Thing(Rv.Gate, z, x, 3f, low ? LowGate : 15f, "FallGate", 1f, 0f); if (low && gate_.view != null) { gate_.view.localScale = new Vector3(gate_.view.localScale.x, gate_.view.localScale.y * LowGate / 15f, gate_.view.localScale.z); blueGates.Add(gate_); } Ring(z, x, low ? Mathf.Min(y, 3.6f) : y); if (moths < 15) { moths += 2; AddGlint(RV(x, y, z + 7f)); AddGlint(RV(x, y, z + 11f)); } bool last = z + RvRoom(z) >= RvDam - 55f; if (last) { Fish(z + 21f, 1); Fish(z + 29f, 1); } continue; }
                if (z < RvLogs || r < 0.24) Rocks(); else if (r < 0.60 && z < RvFish || r < 0.42) { Thing(Rv.Log, z, 0f, 99f, 2.2f, "RiverLog", 1f, Rnd(-7f, 7f)); y = 5.4f; } else if (z < RvFish || r < 0.58) { Thing(Rv.Root, z, 0f, 99f, 5.4f, "RootArch", 1f, Rnd(-7f, 7f)); y = 2.1f; } else { Fish(z, 1); if (n_ % 3 == 0) Fish(z + 9f, 1); y = 6.6f; x = 3.2f; }
                Ring(z + (z < RvLogs ? 0f : 0f), x, y); if (n_ % 6 == 0 && moths < 12) { moths++; AddGlint(RV(x, y, z + 9f)); }
                void Rocks() { float s = rnd.NextDouble() < 0.5 ? -1f : 1f, off = s * Rnd(1.8f, s > 0f ? 3.0f : 4.4f); bool big_ = rnd.NextDouble() < 0.45; Thing(Rv.Rock, z, off, big_ ? 3.0f : 2.4f, big_ ? 6.5f : 4.5f, big_ ? "RiverRock2" : "RiverRock", 1f, Rnd(0f, 360f)); if (z > 180f && s > 0f && rnd.NextDouble() < 0.8) Thing(Rv.Rock, z + 15f, -s * Mathf.Max(Mathf.Abs(off) * 1.35f + 1.6f, 5.6f - Mathf.Abs(off) + 4.4f), 2.4f, 4.5f, "RiverRock", 0.95f, Rnd(0f, 360f)); x = off - s * 5.6f; x = Mathf.Clamp(x, -6.4f, 6.4f); y = 3.6f; }
                void Fish(float at, int d) { var q = Thing(Rv.Fish, at, 0f, 0f, 0f, "RiverFish", 1.7f, 0f); q.dir = d; }
            }
            Flood(); View("SeaArch", 0f, 0f, RvArch, 0f, 1f); riverRoot.SetActive(false);
        }

        // ---------------------------------------------------------------- going in and out

        float rvFrom;
        void EnterRiver(bool half) => EnterRiverAt(half ? RvMid : 0f, false);
        /// <summary>Level 3 from this place on: BogFrom the beginning (film: Old Gulp shows his babies first), 0 the river, RvMid its save point.</summary>
        void EnterRiverAt(float from, bool withFilm)
        {
            if (place != Place.River) { EndJar(); Hush(); if (place != Place.Out) LeaveInside(); comeBack = Me; comeYaw = bodyYaw; place = Place.River; paused = false; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); lamps.Clear(); foreach (var g in greys.all) { onHold.Add(g); if (views.TryGetValue(g, out var gv)) { gv.root.gameObject.SetActive(false); gv.beam.enabled = false; if (gv.glow != null) gv.glow.enabled = false; } } greys.all.Clear(); ceilingWas = tuning.ceiling; tuning.ceiling = 1400f; SaveGuns(); }
            if (riverRoot == null) BuildRiver(); riverRoot.SetActive(true); riverOn = true; rvFrom = from; bool half = from >= RvMid; if (from >= 0f && babyMask == 0) babyMask = 1; rvZ = from; rvT = 0f; rvP = new Vector2(0f, 4.4f); rvV = Vector2.zero; spinT = 9f; if (withFilm || from == 0f && rvToldAt != 0f) rvTold = 0; rvToldAt = from; if (half) rvTold |= 255; if (from < RvArch) rvTold &= ~(31 << 23); foreach (var q in rvThings) { q.done = q.z < rvZ; q.out_ = false; if (q.mark != null) marks.Remove(q.mark); q.mark = null; if (q.kind != Rv.Fish) continue; q.view.gameObject.SetActive(false); if (q.done) continue; var k = q; q.mark = new Mark { r = 1.6f, inside = true, foe = true, pos = RV(0f, -20f, q.z), live = () => riverOn && k.out_ && !k.done, hit = (p, d) => FishGone(k) }; marks.Add(q.mark); } foreach (var g in rvRings) { g.got = g.z < rvZ; g.view.localScale = Vector3.one * RingSize; }
            if (from >= RvArch) babyMask |= from >= RdFall ? 15 : 7; LeaveFall(); LeaveCove(); RiverBabies(from); ResetBog(from); ResetReeds(from); rdK = ReedK; foreach (var q in rvThings) if (q.kind == Rv.Fish) { var k = q; q.aim = Target_(() => FishGone(k)); } foreach (var b in bits) if (b.at.x > RiverO.x - 600f) b.got = false; bitsGot = 0; flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(RV(rvP.x, rvP.y, rvZ), 180f); flyLook = 0f; camPos = RV(0f, 6f, rvZ - 9f); Set(Mode.Fly); point = new Point_ { at = sim.Position, yaw = 180f, fly = true }; checkpoint = point.at; Calm(false); shadow.gameObject.SetActive(false); RiverLook(); fx.PlayMusic("HollowRun", 0.6f); if (hearts < maxHearts) { hearts = maxHearts; halfGone = false; } if (from >= RdCove) { StartCove(Mathf.Clamp(Mathf.RoundToInt((from - RdCove) / 10f), 1, 4)); return; } if (from >= RdFall) { StartFall(); return; } if (withFilm) { FilmBog(); return; } if (from == 0f) { Big("Frog Bog"); tip = "The ring shows the safe way"; tipT = 5f; } RiverCamera(99f);
        }
        void LeaveRiver()
        {
            if (!riverOn) return; DropBabies(); ClearVolley(); foreach (var b_ in babies_) if (b_ != null) b_.root.gameObject.SetActive(false); rvLog.gameObject.SetActive(false); BabyOf(Orange_).root.gameObject.SetActive(false); EndJar(); LeaveFall(); LeaveCove(); riverOn = false; riverRoot.SetActive(false); foreach (var q in rvThings) { if (q.mark != null) marks.Remove(q.mark); q.mark = null; } foreach (var g in onHold) { greys.all.Add(g); if (views.TryGetValue(g, out var gv)) gv.root.gameObject.SetActive(true); } onHold.Clear(); tuning.ceiling = ceilingWas; rider?.SetVisible(false); sky.gameObject.SetActive(true); shadow.gameObject.SetActive(true); spinT = 9f; filmFlash = 0f;
        }
        /// <summary>No hearts left: from the start, or from the save point in the middle.</summary>
        void RiverDown() { RepOver(); halfGone = false; hearts = maxHearts; safeT = 3f; Difficulty.Lost("river"); if (Difficulty.OfferEasy) diffOpen = true; fx.Play("GameOver", 0.6f); Through(() => { EnterRiverAt(rvFrom, false); Toast("Nyx caught you. Try again from here"); }); }
        void RiverLook() { RealmLight.Clock(DuskAt); RealmLight.Mood(cam, 0f); RealmLight.Fog(110f, 430f); Shader.SetGlobalVector("_RealmDisc", new Vector3(0.10f, 0.17f, -1f).normalized); Shader.SetGlobalVector("_RealmOut", Vector4.zero); Shader.SetGlobalVector("_RealmFade", Vector4.zero); sky.gameObject.SetActive(true); cam.farClipPlane = 1500f; still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f); }

        // ---------------------------------------------------------------- the flight

        /// <summary>For the test tour: flies from ring to ring by itself.</summary>
        bool rvAuto; int rvHits; Vector2 RvPilot() { foreach (var t in targets) if (t.on && !t.locked && !t.going) { Vector3 p = t.at - RiverO; Vector2 to = new Vector2(-p.x - RvBend(-p.z), p.y); return Vector2.ClampMagnitude((to - rvP) * 1.4f, 1f); } if (heronT > 2.6f) return new Vector2(stabAt.x > 0f ? -1f : 1f, 0f); foreach (var g in rvRings) if (g.z > rvZ + 1f) return Vector2.ClampMagnitude((new Vector2(g.x, g.y) - rvP) * 1.4f, 1f); return Vector2.zero; }
        bool RvOnce(int bit) { if ((rvTold & 1 << bit) != 0) return false; rvTold |= 1 << bit; return true; }
        float RiverSpeed => Mathf.Lerp(Mathf.Lerp(RiverSlow, RiverQuick, rvZ / RvArch), RdSpeed, Mathf.InverseLerp(RdSwingA - 6f, RdSwingA + 14f, rvZ)) * (Golden ? 1.12f : 1f) * rvRush;
        bool RiverMoves(float dt)
        {
            StepRiverSave(dt); if (fallOn) return FallMoves(dt); if (coveOn) return CoveMoves(dt); RiverLook(); rvT += dt; if (calmT > 0f) calmT -= dt; if (shake > 0f) shake -= dt; Vector2 st = rvAuto ? RvPilot() : input.Steer; rdK = ReedK; bool side_ = ReedsOn; bool spun = !side_ && StepSpin(dt, st.x, input.MainPressed); if (side_) { spinT = 9f; st = Vector2.zero; } float v = RiverSpeed; rvZ += v * dt; Vector2 want = new Vector2(st.x * RiverSide, st.y * RiverUp); if (!side_) { rvV = Vector2.MoveTowards(rvV, want, RiverAnswer * dt); rvP += rvV * dt; } rvP.x += SpinPush * dt; { float room = RvRoomX(rvZ); rvP.x = Mathf.Clamp(rvP.x, -room, room); } if (side_) ReedFlight(dt); else { rvP.y = Mathf.Clamp(rvP.y, RiverLow, RiverHigh); rdVy = Mathf.Max(rvV.y, 3f); }
            float bend = (RvBend(rvZ + 1f) - RvBend(rvZ - 1f)) * 0.5f; Vector3 me = RV(rvP.x, rvP.y, rvZ); sim.Position = me; sim.Yaw = 180f + Mathf.Atan(bend) * Mathf.Rad2Deg + rvV.x * 1.5f; sim.Pitch = rvV.y * 1.9f; sim.Bank = -(rvV.x + bend * v * 0.6f) * 2.6f; sim.Speed = v; nyxView.SetPositionAndRotation(me + Vector3.up * 0.35f * hicBump, Quaternion.Euler(-sim.Pitch - 6f * hicBump, sim.Yaw, sim.Bank + SpinAngle)); nyxRig?.Play(Mathf.Abs(sim.Pitch) > 8f || Spinning ? "Fly" : "Glide", 0.2f, Spinning ? 2f : 1.2f); rider?.Play("Ride", 0.12f); if (Spinning) { safeT = Mathf.Max(safeT, 0.05f); fx.Mote(me + Random.insideUnitSphere * 1.6f, Vector3.forward * 5f, spun ? Color.white : Gold, 0.4f, 0.5f); }
            if (rvP.y < 1.7f && Mathf.Repeat(rvT, 0.05f) < dt) fx.Mote(RV(rvP.x + Random.Range(-1.2f, 1.2f), 0.15f, rvZ - 1f), new Vector3(Random.Range(-1f, 1f), 2.4f, 0f), Color.white, 0.4f, 0.5f); rvSound -= dt; if (rvSound <= 0f) { rvSound = 1.7f; fx.Play("Surf", 0.28f, 0.15f); }
            DrawBits(me, dt); StepBog(dt, v); if (!riverOn || inBlack != null) return true; StepGreen(dt, v); StepReeds(dt, v); if (!riverOn || inBlack != null) return true; StepRiverBabies(dt, Mathf.Max(4f, v)); foreach (var w in rvViews) { float d = w.z - rvZ; bool on = d > (rdK > 0.1f ? -60f : -24f) && d < (rdK > 0.6f ? 170f : 260f); if (w.t.gameObject.activeSelf != on) w.t.gameObject.SetActive(on); } StepRvRings(dt); StepRvThings(dt, me); if (!riverOn || inBlack != null) return true;
            if (rvFrom < 0f && rvZ > 0f && OnBack(Green_) != null) { rvFrom = 0f; Toast("You start from here now"); fx.Play("Chime", 0.9f); if (hearts < maxHearts) Heal("A heart!"); tip = "The ring shows the safe way"; tipT = 5f; } if (rvFrom < RvMid && rvZ > RvMid) { rvFrom = RvMid; Toast("Halfway! You start from here now"); fx.Play("Chime", 0.9f); if (hearts < maxHearts) Heal("A heart!"); } if (rvFrom < RvArch && rvZ > RvArch + 8f) { rvFrom = RvArch + 8f; Toast("You start from here now"); fx.Play("Chime", 0.9f); if (hearts < maxHearts) Heal("A heart!"); } if (rvZ > RdEnd + 4f) { FilmFall(); return true; } RiverCamera(dt); return true;
        }
        void RiverCamera(float dt)
        {
            float back = rvZ - 8.8f, on = rvZ + 14f; Vector3 eye = RV(rvP.x * 0.90f, Mathf.Max(2.1f, rvP.y * 0.82f + 2.5f), back), look = RV(rvP.x * 0.72f, rvP.y * 0.62f + 1.5f, on); if (rdK > 0f) ReedCamera(ref eye, ref look); float k = 1f - Mathf.Exp(-9f * dt); camPos = new Vector3(Mathf.Lerp(camPos.x, eye.x, k), Mathf.Lerp(camPos.y, eye.y, k), eye.z); camYaw = sim.Yaw; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 3f, 4f * dt); cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos));
        }
        void StepRvRings(float dt)
        {
            foreach (var g in rvRings) { float d = g.z - rvZ; if (d > 90f || d < -20f) continue; if (g.got) { g.view.localScale = Vector3.MoveTowards(g.view.localScale, Vector3.zero, dt * 2f); continue; } if (Mathf.Abs(d) > 1f || (new Vector2(g.x, g.y) - rvP).magnitude > 2.3f) continue; g.got = true; fx.Play("Chime", 0.45f, 0.08f); fx.Burst(RV(g.x, g.y, g.z + 2f), Gold, 18, 4f, 0.3f, 0.5f); }
        }
        void StepRvThings(float dt, Vector3 me)
        {
            float v = Mathf.Max(6f, RiverSpeed); foreach (var q in rvThings)
            {
                float d = q.z - rvZ; if (q.kind == Rv.Fish) { StepFish(q, d, d / v, dt); if (!riverOn || inBlack != null) return; continue; } if (q.done || d > 0.4f) { if (!q.done && d < 60f) RvWord(q.kind); continue; } q.done = true;
                bool hit = q.kind == Rv.Rock ? Mathf.Abs(rvP.x - q.x) < q.r + 0.55f && rvP.y < q.high * 0.95f : q.kind == Rv.Log ? rvP.y < q.high + 0.65f : q.kind == Rv.Root ? rvP.y > q.high - 0.75f : rvP.y < q.high - 0.2f && Mathf.Abs(rvP.x - q.x) > q.r - 0.45f; if (!hit) { if (q.kind == Rv.Gate) { fx.Play("Whoosh", 0.8f, 0.1f); fx.Burst(me, Color.white, 14, 5f, 0.3f, 0.4f); } continue; }
                if (Spinning || Golden) { fx.Play("Ting", 0.7f); fx.Burst(me, Gold, 24, 6f, 0.4f, 0.6f); continue; } if (safeT > 0f || noHurt) continue; RvHurt(me, q.kind == Rv.Rock ? "Fly around the rocks!" : q.kind == Rv.Log ? "Fly over the logs!" : q.kind == Rv.Root ? "Fly under the roots!" : "Through the gap!"); rvV = q.kind == Rv.Log ? new Vector2(rvV.x, 9f) : q.kind == Rv.Root ? new Vector2(rvV.x, -9f) : new Vector2(q.kind == Rv.Rock ? Mathf.Sign(rvP.x - q.x) * 9f : Mathf.Sign(q.x - rvP.x) * 9f, rvV.y); if (!riverOn || inBlack != null) return;
            }
        }
        void RvWord(Rv k) { if (calmT > 0f || !RvOnce((int)k)) return; tip = k == Rv.Rock ? "Around the rocks" : k == Rv.Log ? "Over the logs" : k == Rv.Root ? "Under the roots" : "Through the gap"; tipT = 3f; }
        /// <summary>Half a heart on Easy, a whole one from Normal on.</summary>
        void RvHurt(Vector3 me, string words) { rvHits++; BounceBabies(); if (rvAuto) Debug.Log($"[Tour] river hit at {rvZ:0}: {words}"); shake = 0.7f; fx.Burst(me, Color.white, 34, 6f, 0.5f, 0.7f); fx.Play("Pop", 0.9f); if (Difficulty.Level == 0) SideNip(); else Hurt(words); }
        void StepFish(RvThing q, float d, float soon, float dt)
        {
            if (q.done) { if (d < -14f && q.view.gameObject.activeSelf) q.view.gameObject.SetActive(false); if (!q.out_) return; } if (soon > FishSoon + 0.55f) return;
            // A ring of foam where it comes out, then the leap across.
            float side = -q.dir * 9f; if (soon > FishSoon) { if (Mathf.Repeat(rvT, 0.05f) < dt) fx.Mote(RV(side + Random.Range(-0.9f, 0.9f), 0.1f, q.z + Random.Range(-0.9f, 0.9f)), Vector3.up * 1.6f, Color.white, 0.5f, 0.45f); return; } if (!q.out_ && !q.done) { q.out_ = true; q.view.gameObject.SetActive(true); fx.Play("Surf", 0.5f, 0.2f, 0.1f); fx.Play("Pop", 0.6f, 0.2f); fx.Burst(RV(side, 0.3f, q.z), Color.white, 26, 6f, 0.4f, 0.6f); if (RvOnce(6)) { tip = "Watch out for the fish. FIRE scares them off"; tipT = 3.5f; } }
            float u = (FishSoon - soon) / (FishSoon * 1.32f), x = side + q.dir * 18f * u, y = FishHigh * Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) - 0.4f; if (u > 1f) { if (q.view.gameObject.activeSelf) { q.view.gameObject.SetActive(false); fx.Burst(RV(x, 0.2f, q.z), Color.white, 20, 5f, 0.4f, 0.5f); } q.out_ = false; q.done = true; if (q.aim != null) q.aim.on = false; return; }
            float up = Mathf.Cos(Mathf.Clamp01(u) * Mathf.PI) * 42f; q.at = RV(x, y, q.z); q.view.SetPositionAndRotation(q.at, Quaternion.Euler(0f, q.dir > 0 ? 90f : -90f, 0f) * Quaternion.Euler(up, 0f, 0f) * Quaternion.Euler(0f, 9f * Mathf.Sin(Time.time * 22f), 0f)); if (q.mark != null) q.mark.pos = q.at; if (q.aim != null) { q.aim.on = q.out_ && !q.done; q.aim.at = q.at; } if (q.done || Mathf.Abs(d) > 1.0f) return;
            if ((new Vector2(x, y) - rvP).magnitude > FishHits) return; q.done = true; if (Spinning || Golden) { fx.Play("Ting", 0.8f); fx.Burst(q.at, Gold, 20, 6f, 0.4f, 0.5f); FishGone(q); return; } if (safeT > 0f || noHurt) return; RvHurt(q.at, "Watch the fish!");
        }
        void FishGone(RvThing q) { q.done = true; if (q.aim != null) q.aim.on = false; q.out_ = false; q.view.gameObject.SetActive(false); fx.Play("Pop", 0.8f, 0.12f); fx.Burst(q.at, Color.white, 30, 6f, 0.45f, 0.7f); Fill(Charge.Soul, null, q.at); }

        // ---------------------------------------------------------------- the babies on this stretch: Orange rides a log down the river and eats, Blue clings to the top of a waterfall gate

        const float LowGate = 6.6f, OrangeAt = 240f, OrangePace = 10.5f, OrangeAgain = 75f; readonly List<RvThing> blueGates = new List<RvThing>(); Transform rvLog; float rvLogZ, blueLate; int orangeTry, blueTry;
        /// <summary>The safe way at this place: straight lines from ring to ring.</summary>
        Vector2 RvSafe(float z) { for (int i = 0; i < rvRings.Count; i++) if (rvRings[i].z > z) { if (i == 0) return new Vector2(rvRings[0].x, rvRings[0].y); var a = rvRings[i - 1]; var b = rvRings[i]; float u = Mathf.SmoothStep(0f, 1f, (z - a.z) / (b.z - a.z)); return new Vector2(Mathf.Lerp(a.x, b.x, u), Mathf.Lerp(a.y, b.y, u)); } return Vector2.zero; }
        void RiverBabies(float from)
        {
            if (rvLog == null) { rvLog = Spawn("RiverLog", Vector3.zero, Quaternion.identity, 0.30f, riverMat).transform; rvLog.SetParent(riverRoot.transform, true); }
            bool half = from >= RvMid; int had = from > BogFrom + 1f ? babyMask : 0; if (from >= 0f) had |= 1; if (from == 0f) had &= 1; DropBabies(); for (int i = 0; i < 5; i++) if ((had & 1 << i) != 0) SeatBaby(i, true); orangeTry = blueTry = 0; blueLate = 0f; rvLogZ = half ? RvMid + 120f : OrangeAt; bool ride = OnBack(Orange_) == null; rvLog.gameObject.SetActive(ride); if (ride) Wild(Orange_, "Sit"); if (OnBack(Blue_) == null) Wild(Blue_, "Hide");
        }
        void Wild(int who, string clip) { var b = BabyOf(who); b.root.SetParent(riverRoot.transform, false); b.root.localScale = Vector3.one * 1.7f; b.root.gameObject.SetActive(true); b.rig?.Play(clip, 0f); }
        void StepRiverBabies(float dt, float v)
        {
            // Orange on his log: he never lets go of it by himself, she has to come close.
            if (OnBack(Orange_) == null && rvZ > OrangeAt - 160f && rvZ < RvArch - 60f)
            {
                float d = rvLogZ - rvZ; if (d < 70f) rvLogZ += OrangePace * dt; Vector2 way = RvSafe(rvLogZ); float x = Mathf.Clamp(way.x, -6f, 3.4f), bob = 0.10f * Mathf.Sin(rvT * 2.6f); Vector3 at = RV(x, 0.25f + bob, rvLogZ); rvLog.SetPositionAndRotation(at, Quaternion.Euler(0f, 90f + 6f * Mathf.Sin(rvT * 1.3f), 3f * Mathf.Sin(rvT * 2.1f))); var o = BabyOf(Orange_); o.root.SetPositionAndRotation(at + Vector3.up * 0.95f, Quaternion.Euler(0f, 25f * Mathf.Sin(rvT * 0.8f), 0f)); BabyBeam(o.root.position, dt); if (Mathf.Repeat(rvT, 0.12f) < dt && d < 90f) fx.Mote(at + new Vector3(Random.Range(-1f, 1f), 0f, 1.5f), Vector3.up * 0.8f, Color.white, 0.35f, 0.6f);
                if (d < 60f && RvOnce(8)) { fx.Play("Croak", 0.8f); tip = "Fly close to him!"; tipT = 4f; Say("Nyx", "There's one! Is he... eating?"); } if (Mathf.Abs(d) < 2.2f && (new Vector2(x, 1.3f) - rvP).magnitude < 2.9f + 0.7f * orangeTry) { rvLog.gameObject.SetActive(false); SeatBaby(Orange_); Say("Nyx", BabyCount == 2 ? "Got you! That's two." : "Got you!"); }
                else if (d < -5f) { orangeTry++; rvLogZ = rvZ + OrangeAgain; if (RvOnce(9)) Say("Flex", "He'll come around again."); }
            }
            // Blue, on top of the low waterfall: fly over it close and he drops onto her tail by accident. He only notices three seconds later.
            if (OnBack(Blue_) == null && blueTry < blueGates.Count)
            {
                var g = blueGates[blueTry]; float d = g.z - rvZ, x = Mathf.Clamp(g.x * 0.4f, -2f, 2f); var b = BabyOf(Blue_); b.root.SetPositionAndRotation(RV(x, LowGate + 0.35f, g.z), Quaternion.Euler(0f, 0f, 4f * Mathf.Sin(rvT * 19f))); b.rig?.Play("Hide", 0.1f); bool see = d < 170f; if (see) BabyBeam(b.root.position, dt); if (b.root.gameObject.activeSelf != see) b.root.gameObject.SetActive(see);
                if (d < 95f && RvOnce(10 + blueTry)) { fx.Play("Croak", 0.6f); tip = "Over the top, close to him!"; tipT = 4.5f; if (blueTry == 0) Say("Nyx", "On top of the waterfall! He's got his eyes shut."); }
                if (d < 1f) { if ((new Vector2(x, LowGate + 0.9f) - rvP).magnitude < 3.0f + 1.0f * blueTry) { SeatBaby(Blue_); blueLate = 3f; } else if (d < -3f) { blueTry++; if (blueTry < blueGates.Count) Say("Nyx", "He jumped to the next one!"); } }
            }
            if (blueLate > 0f && (blueLate -= dt) <= 0f) { var b = OnBack(Blue_); if (b != null) { Once(b, "Peek", 1.1f); b.hop = 0.35f; fx.Sing("Croak", 1f, 1.5f); Say("Nyx", "Surprise. You're flying."); } }
            float danger = 9f; foreach (var q in rvThings) if (!q.done && q.z > rvZ) danger = Mathf.Min(danger, (q.z - rvZ) / v); StepBabies(dt, input.Steer.x, danger, !ReedsOn && rvV.y < -6f);
        }

        void StepOutOfRiver() { Vector3 at = comeBack; float yaw = comeYaw; LeaveInside(); at.y = land.Height(at.x, at.z); StandAt(at, yaw); land.Update(at, true); Toast("That was a test of level 3"); }
    }
}
