using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The shape of level 1 (claude/mossy-trail-plan.md, version B): the mossy valley, the tunnels inside the giant log, the termite nest and the clearing
    /// at the end. Both the pictures (RealmTrailLook.cs) and the walking and flying (RealmSolids.cs) read it, so what you see is what stops you.
    /// Local metres: z runs from the door (0) to the way out (1014), y 0 = 900 m up, far above the map where nobody can see it. No Unity objects.
    /// </summary>
    public class TrailRoute
    {
        public static readonly Vector3 O = new Vector3(0f, 900f, -510f);
        public const float WaterY = 7.4f, CliffZ = 296f, MouthZ = 352f, NestIn = 622f, NestOut = 720f, EndZ = 962f, DoorZ = 1014f;

        // ---------------------------------------------------------------- where you walk: z, x of the middle, height, half width

        static readonly float[][] Valley = { new[] { -14f, 0f, 26f, 7f }, new[] { 4f, 0f, 26f, 7f }, new[] { 22f, 3f, 24f, 7f }, new[] { 40f, 7f, 19f, 7f }, new[] { 58f, 1f, 13.6f, 9f }, new[] { 72f, -1f, 10.4f, 11f }, new[] { 112f, -1f, 10.6f, 11f }, new[] { 126f, 1f, 12f, 12f }, new[] { 148f, 2f, 12.6f, 12f }, new[] { 156f, 2f, 12.6f, 8f }, new[] { 168f, 0f, 13.4f, 9f }, new[] { 180f, 0f, 14f, 18f }, new[] { 242f, 0f, 14f, 18f }, new[] { 254f, 1f, 15f, 9f }, new[] { 276f, 2f, 20f, 8f }, new[] { 290f, 0f, 23f, 8f }, new[] { 310f, 0f, 23.4f, 8f } };
        static readonly float[][] Nest = { new[] { 600f, 0f, 4f, 9f }, new[] { 624f, 0f, 4f, 7f }, new[] { 632f, -2f, 4f, 4.6f }, new[] { 642f, -9f, 4f, 4.8f }, new[] { 654f, -11f, 4.4f, 9f }, new[] { 666f, -5f, 4.8f, 4.8f }, new[] { 678f, 6f, 5f, 4.6f }, new[] { 688f, 8f, 5f, 7f }, new[] { 697f, 6f, 5f, 10f }, new[] { 707f, 2f, 5f, 5.4f }, new[] { 718f, 0f, 5f, 7f }, new[] { 734f, 0f, 5f, 8f } };
        static readonly float[][] Meadow = { new[] { 950f, 0f, -1f, 20f }, new[] { 972f, 0f, 0f, 16f }, new[] { 990f, 1f, 0.2f, 15f }, new[] { 1006f, 0f, 0.6f, 9f }, new[] { 1024f, 0f, 0.6f, 8f } };
        public enum Zone { None, Valley, Nest, Meadow }
        public static Zone At(float z) => z > -14f && z < 306f ? Zone.Valley : z > 612f && z < 732f ? Zone.Nest : z > 956f && z < 1030f ? Zone.Meadow : Zone.None;

        /// <summary>The middle of the way at z: x, height and half width.</summary>
        public static void Way(float z, out float x, out float y, out float w)
        {
            var k = z < 400f ? Valley : z < 850f ? Nest : Meadow; if (z <= k[0][0]) { x = k[0][1]; y = k[0][2]; w = k[0][3]; return; }
            for (int i = 1; i < k.Length; i++) if (z <= k[i][0]) { float u = (z - k[i - 1][0]) / (k[i][0] - k[i - 1][0]), s = u * u * (3f - 2f * u); x = Mathf.Lerp(k[i - 1][1], k[i][1], s); y = Mathf.Lerp(k[i - 1][2], k[i][2], s); w = Mathf.Lerp(k[i - 1][3], k[i][3], s); return; }
            var e = k[k.Length - 1]; x = e[1]; y = e[2]; w = e[3];
        }
        public static Vector3 OnWay(float z, float side = 0f, float up = 0f) { Way(z, out float x, out float y, out _); return new Vector3(x + side, y + up, z); }

        static float Ease(float a, float b, float v) { float u = Mathf.Clamp01((v - a) / (b - a)); return u * u * (3f - 2f * u); }
        /// <summary>Bumps, the same every time.</summary>
        static float Wob(float x, float z) => Mathf.Sin(x * 0.21f + z * 0.13f) * 0.5f + Mathf.Sin(x * 0.47f - z * 0.33f + 1.7f) * 0.3f + Mathf.Sin(x * 0.11f + z * 0.41f + 4f) * 0.35f;

        /// <summary>Height of the ground at a local spot; far below where there is none.</summary>
        public static float Ground(float x, float z)
        {
            var at = At(z); if (at == Zone.None) return -9000f; Way(z, out float cx, out float y, out float w); float d = Mathf.Abs(x - cx) - w;
            if (at == Zone.Nest) return d < 3f ? y : -9000f;
            float bump = Wob(x, z), h = y + 0.10f * bump; if (d > 0f) h += Mathf.Min(34f, d * 1.15f + d * d * 0.035f) + bump * Mathf.Min(d * 0.28f, 3.2f);
            if (at == Zone.Meadow) return h;
            float stream = Ease(77f, 80f, z) * (1f - Ease(107f, 110f, z)); if (stream > 0f) h = Mathf.Lerp(h, Mathf.Min(h, 2.4f + 0.6f * bump + Mathf.Max(0f, d - 22f) * 0.5f), stream);
            float hollow = Ease(177.5f, 180f, z) * (1f - Ease(242f, 244.5f, z)); if (hollow > 0f) h = Mathf.Lerp(h, Mathf.Min(h, -15f + 0.8f * bump + Mathf.Max(0f, d + 3f) * 5f), hollow);
            if (z > CliffZ) h = Mathf.Lerp(h, -60f, Ease(CliffZ, CliffZ + 6f, z)); return h;
        }

        // ---------------------------------------------------------------- where you fly: tunnels

        public class Tube { public string name; public Vector3[] at; public float[] r; public bool open; public int From, To; }
        public readonly List<Tube> tubes = new List<Tube>();
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public TrailRoute()
        {
            Add("air", true, 26f, V(0, 26, 292), V(0, 20, 326), V(0, 14, 356)); Add("mouth", false, 9.8f, V(0, 14, 348), V(0, 12, 368), V(0, 12, 390));
            Add("safeA", false, 7.6f, V(0, 12, 380), V(-13, 13, 404), V(-20, 15, 430), V(-12, 13, 456), V(0, 11, 480)); Add("riskA", false, 5.8f, V(0, 12, 380), V(14, 10, 402), V(23, 5, 428), V(14, 4, 454), V(0, 11, 480));
            Add("mid", false, 8.6f, V(0, 11, 474), V(4, 11, 491), V(0, 11, 508)); Add("safeB", false, 7.2f, V(0, 11, 504), V(15, 14, 526), V(2, 20, 554), V(-14, 17, 582), V(0, 12, 606)); Add("riskB", false, 5.8f, V(0, 11, 504), V(-15, 8, 526), V(0, 3.4f, 554), V(14, 6, 582), V(0, 12, 606)); Add("window", false, 3.4f, V(1, 16, 553), V(1, 7, 555));
            Add("land", false, 8.8f, V(0, 12, 600), V(0, 11, 614), V(0, 10, 626)); Add("run", false, 8.2f, V(0, 11, 716), V(0, 11, 730), V(11, 12, 758), V(-10, 13, 794), V(9, 10, 830), V(0, 12, 866));
            Add("lastL", false, 6.8f, V(0, 12, 858), V(-15, 15, 884), V(-12, 13, 912), V(0, 11, 938)); Add("lastR", false, 6.8f, V(0, 12, 858), V(14, 9, 884), V(12, 11, 912), V(0, 11, 938)); Add("out", false, 9.4f, V(0, 11, 932), V(0, 11, 966)); Add("sun", true, 26f, V(0, 14, 962), V(0, 18, 1000));
        }
        void Add(string name, bool open, float r, params Vector3[] p)
        {
            var at = new List<Vector3>(); for (int i = 0; i + 1 < p.Length; i++) { Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Length - 1, i + 2)]; int n = Mathf.Max(2, Mathf.CeilToInt(Vector3.Distance(b, c) / 2.6f)); for (int k = 0; k < n; k++) { float t = k / (float)n; at.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t)); } } at.Add(p[p.Length - 1]);
            var t_ = new Tube { name = name, open = open, at = at.ToArray(), r = new float[at.Count] }; for (int i = 0; i < at.Count; i++) t_.r[i] = r * (1f + 0.07f * Mathf.Sin(i * 0.9f + tubes.Count)); tubes.Add(t_);
        }
        public Tube Get(string name) { foreach (var t in tubes) if (t.name == name) return t; return null; }
        /// <summary>A point u (0 to 1) along a tunnel.</summary>
        public static Vector3 Along(Tube t, float u) { float f = Mathf.Clamp01(u) * (t.at.Length - 1); int i = Mathf.Min(t.at.Length - 2, (int)f); return Vector3.Lerp(t.at[i], t.at[i + 1], f - i); }

        /// <summary>The way not taken at the fork she is in: it no longer counts, so she can't hang on the wood between the two.</summary>
        public Tube avoid; static readonly string[,] ForkNames = { { "safeA", "riskA" }, { "riskB", "safeB" }, { "lastL", "lastR" } }; static readonly float[] ForkFrom = { 384f, 508f, 862f }, ForkTo = { 476f, 602f, 934f };
        /// <summary>At a fork, side below 0 goes left, above 0 right; about 0 takes the wide one.</summary>
        public void Choose(float z, float side)
        {
            for (int i = 0; i < 3; i++) if (z > ForkFrom[i] && z < ForkTo[i]) { if (avoid != null) return; bool left = Mathf.Abs(side) < 0.8f ? i != 1 : side < 0f; avoid = Get(ForkNames[i, left ? 1 : 0]); return; }
            avoid = null;
        }

        /// <summary>How far outside the nearest tunnel a local point is (negative = inside), and the middle and width there.</summary>
        public float Outside(Vector3 p, out Vector3 mid, out float wide, Tube not = null)
        {
            float best = 1e9f; mid = p; wide = 0f; foreach (var t in tubes)
            {
                if (t == not || not == null && t == avoid && flying || t.name != "window" && (p.z < t.at[0].z - 0.6f || p.z > t.at[t.at.Length - 1].z + 0.6f) || Mathf.Abs(p.z - t.at[0].z) > 14f && t.name == "window") continue;      // a tunnel stops at its end, it is no bubble
                for (int i = 0; i + 1 < t.at.Length; i++) { Vector3 a = t.at[i], d = t.at[i + 1] - a; if (Mathf.Abs(a.z - p.z) > 18f + (t.open ? 26f : 0f)) continue; float u = Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude); Vector3 m = a + d * u; float r = Mathf.Lerp(t.r[i], t.r[i + 1], u), o = (p - m).magnitude - r; if (o < best) { best = o; mid = m; wide = r; } }
            }
            return best;
        }

        /// <summary>Which way the nearest tunnel runs here.</summary>
        public Vector3 WayAlong(Vector3 p)
        {
            float best = 1e9f; Vector3 dir = Vector3.forward; foreach (var t in tubes) { if (t.name == "window" || t == avoid || p.z < t.at[0].z - 12f || p.z > t.at[t.at.Length - 1].z + 12f) continue; for (int i = 0; i + 1 < t.at.Length; i++) { Vector3 a = t.at[i], d = t.at[i + 1] - a; if (Mathf.Abs(a.z - p.z) > 18f) continue; float u = Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude), o = (p - a - d * u).magnitude / t.r[i]; if (o < best) { best = o; dir = d.normalized; } } }
            return dir;
        }

        // ---------------------------------------------------------------- keeping you inside (world positions)

        /// <summary>Set by the level: how far he may walk (local z), so doors and the leap are where the story wants them.</summary>
        public float minZ = -4f, maxZ = 296.5f; public bool flying;
        public bool Keep(ref Vector3 world, float radius, float height)
        {
            Vector3 p = world - O; var at = At(p.z); if (flying) return false; if (at == Zone.None) { p.y += height * 0.5f; float o = Outside(p, out var m, out float r); if (o < -radius || o > 200f) return false; Vector3 d = p - m; p = m + d.normalized * Mathf.Max(0.1f, r - radius - 0.02f); p.y -= height * 0.5f; world = p + O; return true; }
            Way(p.z, out float x, out _, out float w); float side = Mathf.Clamp(p.x - x, -w - 0.5f + radius, w + 0.5f - radius) + x, z = Mathf.Clamp(p.z, minZ, maxZ); if (side == p.x && z == p.z) return false; world.x = side + O.x; world.z = z + O.z; return true;
        }
        /// <summary>True inside wood or earth: for shots and the camera.</summary>
        public bool Solid(Vector3 world)
        {
            Vector3 p = world - O; if (p.z > 312f && p.z < 612f || p.z > 732f && p.z < 950f) return Outside(p, out _, out _) > -0.35f; if (At(p.z) != Zone.Nest) return false; Way(p.z, out float x, out float y, out float w); float s = (p.x - x) / (w + 0.3f), up = (p.y - y) / RoofAt(w); return s * s + up * up * up > 1f && Outside(p, out _, out _) > -0.3f;
        }
        /// <summary>How high the termite nest is where it is this wide.</summary>
        public static float RoofAt(float w) => 6.2f + (w - 4.6f) * 0.55f;
    }
}
