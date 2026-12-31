using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// What you can stand on and what stops you: the land, Old Mossback, roofs, stairs, lily pads and islands (decks), tree trunks and
    /// walls, and the long hollow log you can walk or fly through. No Unity physics, so it can be tested without the editor.
    /// </summary>
    public class RealmSolids
    {
        const float Cell = 16f, StepUp = 0.55f;
        readonly RealmLand land; readonly RealmLayout.Moss moss; readonly RealmLayout.Log log;
        readonly Dictionary<long, List<RealmLayout.Solid>> posts = new Dictionary<long, List<RealmLayout.Solid>>();
        readonly Dictionary<long, List<RealmLayout.Deck>> decks = new Dictionary<long, List<RealmLayout.Deck>>();
        /// <summary>Level 1 while you are in it (RealmTrail.cs); its ground and tunnels then count too.</summary>
        public TrailRoute trail;
        /// <summary>Level 2 while you are in it (RealmBeach.cs).</summary>
        public BeachRoute beach;
        readonly Vector3 logA, logDir; readonly float logLen;

        public void Add(RealmLayout.Deck d) => Put(decks, d.x, d.z, Mathf.Sqrt(d.a * d.a + d.b * d.b) + 1.5f, d);
        public void Add(RealmLayout.Solid s) => Put(posts, s.x, s.z, s.r + 1.5f, s);
        public void Remove(RealmLayout.Deck d) { foreach (var l in decks.Values) l.Remove(d); }

        static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

        public RealmSolids(RealmLand land, RealmLayout l)
        {
            this.land = land; moss = l.moss; log = l.log;
            foreach (var s in l.solids) Put(posts, s.x, s.z, s.r + 1.5f, s);
            foreach (var d in l.decks) Put(decks, d.x, d.z, (d.kind == "disc" ? d.a : Mathf.Sqrt(d.a * d.a + d.b * d.b)) + 1.5f, d);
            logA = new Vector3(log.x0, log.y0, log.z0); var v = new Vector3(log.x1, log.y1, log.z1) - logA; logLen = v.magnitude; logDir = v / logLen;
        }

        static void Put<T>(Dictionary<long, List<T>> to, float x, float z, float r, T t)
        {
            for (int i = Mathf.FloorToInt((x - r) / Cell); i <= Mathf.FloorToInt((x + r) / Cell); i++)
                for (int j = Mathf.FloorToInt((z - r) / Cell); j <= Mathf.FloorToInt((z + r) / Cell); j++)
                { long k = Key(i, j); if (!to.TryGetValue(k, out var l)) to[k] = l = new List<T>(); l.Add(t); }
        }
        static List<T> Near<T>(Dictionary<long, List<T>> from, float x, float z) => from.TryGetValue(Key(Mathf.FloorToInt(x / Cell), Mathf.FloorToInt(z / Cell)), out var l) ? l : null;

        /// <summary>His neck, legs, tail, eyelids and the rim of his shell stand out over that round shape: their real height, metre by metre, measured on the model (RealmScan.cs, MossTop).</summary>
        float[] rim; const int RimA = 150, RimZ = -240, RimN = 411;
        float Rim(float x, float z)
        {
            if (rim == null) { rim = new float[(RimA * 2 + 1) * RimN]; for (int i = 0; i < rim.Length; i++) rim[i] = -99f; var t = Resources.Load<TextAsset>("Realm/MossRim"); if (t != null) { var b = t.bytes; short S(int at) => System.BitConverter.ToInt16(b, at); for (int at = 0; at + 6 <= b.Length;) { int k = (S(at) + RimA) * RimN + S(at + 2) - RimZ, n = S(at + 4); at += 6; for (int i = 0; i < n; i++, at += 2) rim[k + i] = S(at) * 0.01f; } } }
            float fx = x + RimA, fz = z - RimZ; int ix = Mathf.FloorToInt(fx), iz = Mathf.FloorToInt(fz); if (ix < 0 || iz < 0 || ix >= RimA * 2 || iz >= RimN - 1) return -99f; float a = rim[ix * RimN + iz], c = rim[(ix + 1) * RimN + iz], d = rim[ix * RimN + iz + 1], e = rim[(ix + 1) * RimN + iz + 1]; if (Mathf.Min(Mathf.Min(a, c), Mathf.Min(d, e)) < -90f) return -99f; fx -= ix; fz -= iz; return Mathf.Lerp(Mathf.Lerp(a, c, fx), Mathf.Lerp(d, e, fx), fz);
        }
        /// <summary>In the air against his neck or a leg: a wall.</summary>
        public bool RimWall(float x, float z, float y) => beach == null && trail == null && Rim(x, z) > y + 1.2f;

        /// <summary>Old Mossback's back and head; far below ground where he isn't.</summary>
        public float Hill(float x, float z)
        {
            float q = 1f - (x / moss.a) * (x / moss.a) - (z / moss.b) * (z / moss.b), dz = (z - moss.headZ) / moss.headB, p = 1f - (x / moss.headA) * (x / moss.headA) - dz * dz;
            float y = -99f; if (q > 0f) y = moss.top * Mathf.Pow(q, 0.85f) - moss.sink; if (p > 0f) y = Mathf.Max(y, (moss.headTop + 1.5f) * Mathf.Pow(p, 0.6f) - 1.5f); return Mathf.Max(y, Rim(x, z));
        }
        public float Ground(float x, float z) => beach != null ? BeachRoute.O.y + BeachRoute.Ground(x - BeachRoute.O.x, z - BeachRoute.O.z) : trail != null ? Mathf.Max(land.Height(x, z), TrailRoute.O.y + TrailRoute.Ground(x - TrailRoute.O.x, z - TrailRoute.O.z)) : Mathf.Max(land.Height(x, z), Hill(x, z));

        static bool Over(RealmLayout.Deck d, float x, float z, float grow, out float y)
        {
            float dx = x - d.x, dz = z - d.z; y = d.y;
            if (d.kind == "disc") return dx * dx + dz * dz < (d.a + grow) * (d.a + grow);
            float a = d.yaw * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a), along = dx * s + dz * c, across = dx * c - dz * s;
            if (Mathf.Abs(along) > d.b + grow || Mathf.Abs(across) > d.a + grow) return false;
            y = Mathf.Lerp(d.y, d.y2, Mathf.Clamp01(along / (2f * d.b) + 0.5f)); return true;
        }

        /// <summary>The highest thing to stand on that is no more than a small step above <paramref name="fromY"/>.</summary>
        public float Floor(float x, float z, float fromY, out float bounce)
        {
            float best = Ground(x, z); bounce = 0f; var l = Near(decks, x, z);
            if (l != null) foreach (var d in l) if (Over(d, x, z, 0f, out float y) && y <= fromY + StepUp && y > best) { best = y; bounce = d.bounce; }
            if (beach != null) { float y = BeachRoute.O.y + beach.Floor(x - BeachRoute.O.x, z - BeachRoute.O.z, fromY + StepUp - BeachRoute.O.y); if (y > best) { best = y; bounce = 0f; } return best; }
            if (LogAt(x, z, out float side, out float axis))
            {
                float s = Mathf.Abs(side);
                if (s < log.inner - 0.4f) { float y = axis - Mathf.Sqrt(log.inner * log.inner - s * s); if (y <= fromY + StepUp && y > best) { best = y; bounce = 0f; } }
                if (s < log.outer * 0.8f) { float y = axis + Mathf.Sqrt(log.outer * log.outer - s * s); if (y <= fromY + StepUp && y > best) { best = y; bounce = 0f; } }
            }
            return best;
        }
        public float Floor(float x, float z, float fromY) => Floor(x, z, fromY, out _);

        /// <summary>Is (x, z) beside or over the log? side = metres off its middle line, axis = height of its middle there.</summary>
        bool LogAt(float x, float z, out float side, out float axis)
        {
            float t = ((x - logA.x) * logDir.x + (z - logA.z) * logDir.z) / (logDir.x * logDir.x + logDir.z * logDir.z);
            float flat = Mathf.Sqrt(logDir.x * logDir.x + logDir.z * logDir.z); side = ((x - logA.x) * logDir.z - (z - logA.z) * logDir.x) / flat; axis = logA.y + logDir.y * t;
            return t > 0f && t < logLen && Mathf.Abs(side) < log.outer + 3f;
        }

        /// <summary>Moves a body (feet at p, this wide and tall) out of anything solid. Returns true if it touched something.</summary>
        public bool Push(ref Vector3 p, float radius, float height)
        {
            bool hit = false; var l = Near(posts, p.x, p.z);
            if (l != null) foreach (var s in l)
            {
                if (p.y > s.y1 - 0.3f || p.y + height < s.y0) continue;
                float dx = p.x - s.x, dz = p.z - s.z, min = s.r + radius, m = dx * dx + dz * dz; if (m >= min * min) continue;
                m = Mathf.Sqrt(m); if (m < 1e-3f) { dx = 1f; m = 1f; } p.x = s.x + dx / m * min; p.z = s.z + dz / m * min; hit = true;
            }
            var n = Near(decks, p.x, p.z);
            if (n != null) foreach (var d in n)
            {
                if (!Over(d, p.x, p.z, radius, out float y) || p.y >= y - StepUp || p.y + height < Mathf.Min(d.y, d.y2) - d.thick || (d.y2 != d.y && p.y + height < y - d.thick)) continue;
                float dx = p.x - d.x, dz = p.z - d.z; hit = true;
                if (d.kind == "disc") { float m = Mathf.Max(1e-3f, Mathf.Sqrt(dx * dx + dz * dz)), min = d.a + radius; p.x = d.x + dx / m * min; p.z = d.z + dz / m * min; continue; }
                float a = d.yaw * Mathf.Deg2Rad, sn = Mathf.Sin(a), c = Mathf.Cos(a), along = dx * sn + dz * c, across = dx * c - dz * sn, ea = d.b + radius - Mathf.Abs(along), ec = d.a + radius - Mathf.Abs(across);
                if (ec < ea) across = Mathf.Sign(across) * (d.a + radius); else along = Mathf.Sign(along) * (d.b + radius);
                p.x = d.x + along * sn + across * c; p.z = d.z + along * c - across * sn;
            }
            if (beach != null) { Vector3 q = p - BeachRoute.O; if (beach.Push(ref q, radius, height)) { p = q + BeachRoute.O; hit = true; } return beach.Keep(ref p, radius) || hit; } if (trail != null) { if (p.y > 500f) hit |= trail.Keep(ref p, radius, height); return hit; }
            if (LogAt(p.x, p.z, out float side, out float axis))
            {
                float dy = p.y + height * 0.5f - axis, r = Mathf.Sqrt(side * side + dy * dy), mid = (log.inner + log.outer) * 0.5f, half = Mathf.Max(radius, height * 0.5f); float want = side;
                if (r < mid) { float max = log.inner - half - 0.15f; if (r > max) want = Mathf.Sign(side) * Mathf.Sqrt(Mathf.Max(0f, max * max - dy * dy)); if (Mathf.Abs(want) > Mathf.Abs(side)) want = side; }
                else { float min = log.outer + radius; if (r < min && dy < log.outer * 0.55f) want = Mathf.Sign(side) * Mathf.Sqrt(Mathf.Max(0f, min * min - dy * dy)); }
                if (Mathf.Abs(want - side) > 1e-3f) { float flat = Mathf.Sqrt(logDir.x * logDir.x + logDir.z * logDir.z), k = want - side; p.x += logDir.z / flat * k; p.z -= logDir.x / flat * k; hit = true; }
            }
            return hit;
        }

        /// <summary>Under a roof (a deck or the log)? How high Nyx can go there.</summary>
        public float Ceiling(Vector3 p)
        {
            float top = float.MaxValue; var l = Near(decks, p.x, p.z);
            if (l != null) foreach (var d in l) if (Over(d, p.x, p.z, 0f, out float y) && y - d.thick > p.y) top = Mathf.Min(top, y - d.thick);
            if (LogAt(p.x, p.z, out float side, out float axis) && Mathf.Abs(side) < log.inner && Mathf.Abs(p.y - axis) < log.inner) top = Mathf.Min(top, axis + Mathf.Sqrt(log.inner * log.inner - side * side));
            return top;
        }

        /// <summary>True inside land, a wall or a thick trunk: for shots and for keeping the camera out of things.</summary>
        public bool Inside(Vector3 p, float thin)
        {
            if (p.y < Ground(p.x, p.z)) return true; if (trail != null && trail.Solid(p)) return true; if (beach != null && beach.Solid(p - BeachRoute.O)) return true; var l = Near(posts, p.x, p.z);
            if (l != null) foreach (var s in l) if (!s.leaf && s.r > thin && p.y > s.y0 && p.y < s.y1 && (p.x - s.x) * (p.x - s.x) + (p.z - s.z) * (p.z - s.z) < s.r * s.r) return true;
            var n = Near(decks, p.x, p.z);
            if (n != null) foreach (var d in n) if (!d.soft && d.thick > 0.6f && Over(d, p.x, p.z, 0f, out float y) && p.y < y && p.y > y - d.thick) return true;
            if (LogAt(p.x, p.z, out float side, out float axis)) { float r = Mathf.Sqrt(side * side + (p.y - axis) * (p.y - axis)); if (r > log.inner - 0.2f && r < log.outer) return true; }
            return false;
        }
    }
}
