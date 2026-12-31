using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The glass tunnel under the sea, level 2 (claude/level-2-remake.md): the plan. Bays of five metres one behind the other, a few degrees of bend in each; three ways to the side, the last one ends in the dome.
    /// Local metres of the beach (BeachRoute.O), far behind it. RealmTunnel.cs plays it, RealmTunnelLook.cs draws it, BeachRoute asks it where he can walk.
    /// </summary>
    public static class TunnelRoute
    {
        public const float Y = 20f, Z0 = 6000f, L = 5f, Small = 0.75f, DomeR = 7.1f;
        /// <summary>The main hall: how many bays, and degrees of bend per bay (from, to, degrees). The ways to the side: at which bay, -1 left or 1 right, bays, bend.</summary>
        public const int Main = 60, Door = 40; static readonly float[][] Bends = { new[] { 12f, 20f, 4f }, new[] { 27f, 35f, -5f }, new[] { 41f, 48f, 5f }, new[] { 53f, 59f, -4f } }, Sides = { new[] { 10f, -1f, 5f, 0f }, new[] { 23f, 1f, 13f, -4f }, new[] { 38f, -1f, 4f, 0f } };

        /// <summary>way: 0 the main hall, 1 to 3 the ways to the side. zone: which switch lights it (0 to 2).</summary>
        public class Bay { public Vector3 at; public float yaw, size = 1f; public int way, i, zone; public bool side, right; public Vector3 Dir => new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0f, Mathf.Cos(yaw * Mathf.Deg2Rad)); public Vector3 Mid => at + Dir * (L * size * 0.5f); public Vector3 End => at + Dir * (L * size); }
        class Seg { public Vector2 a, b; public float w, size; public int way, i; }
        public static readonly List<Bay> bays = new List<Bay>(); static readonly List<Seg> segs = new List<Seg>(); public static readonly Bay[] ends = new Bay[4]; public static Vector3 dome; public static float domeYaw;
        /// <summary>The door in the main hall is shut until the lights burst; then the hall behind him is shut.</summary>
        public static bool doorShut = true, backShut;

        static TunnelRoute()
        {
            Vector3 p = new Vector3(0f, Y, Z0); float yaw = 0f; Seg S(Vector3 a, Vector3 b, float w, float size, int way, int i) { var s = new Seg { a = new Vector2(a.x, a.z), b = new Vector2(b.x, b.z), w = w, size = size, way = way, i = i }; segs.Add(s); return s; }
            bays.Add(new Bay { at = p - Vector3.forward * L, i = -1 });
            for (int i = 0; i < Main; i++)
            {
                foreach (var q in Bends) if (i >= q[0] && i < q[1]) yaw += q[2]; var b = new Bay { at = p, yaw = yaw, i = i, zone = i < 23 ? 0 : i < 38 ? 1 : 2 }; for (int k = 0; k < Sides.Length; k++) if ((int)Sides[k][0] == i) { b.side = true; b.right = Sides[k][1] > 0f; }
                bays.Add(b); S(p, b.End, 2.95f, 1f, 0, i); p = b.End; ends[0] = b;
            }
            for (int k = 0; k < Sides.Length; k++)
            {
                var from = bays[(int)Sides[k][0] + 1]; float turn = from.yaw + 90f * Sides[k][1]; Vector3 d = Quaternion.Euler(0f, turn, 0f) * Vector3.forward, q = from.Mid + d * 6f; S(from.Mid, q, 1.75f, 1f, k + 1, -1);
                for (int i = 0; i < (int)Sides[k][2]; i++) { if (i > 1) turn += Sides[k][3]; var b = new Bay { at = q, yaw = turn, size = Small, way = k + 1, i = i, zone = k }; bays.Add(b); S(q, b.End, 2.2f, Small, k + 1, i); q = b.End; ends[k + 1] = b; }
                if (k == 2) { domeYaw = turn; dome = q + ends[3].Dir * 7.5f; S(q, dome, 2.4f, Small, 3, 99); }
            }
        }
        static bool Open(Seg s) => s.way != 0 || !(doorShut && s.i >= Door) && !(backShut && s.i < 38);
        static float To(Seg s, Vector2 p, out Vector2 c) { Vector2 d = s.b - s.a; float u = Mathf.Clamp01(Vector2.Dot(p - s.a, d) / d.sqrMagnitude); c = s.a + d * u; return (p - c).magnitude; }
        static bool InDome(float x, float z, float r) => (new Vector2(x - dome.x, z - dome.z)).sqrMagnitude < r * r;

        /// <summary>Keeps him between the walls.</summary>
        public static bool Push(ref Vector3 p, float radius)
        {
            if (InDome(p.x, p.z, DomeR - radius)) return false; Vector2 q = new Vector2(p.x, p.z), best = q; float least = 1e9f; { Vector2 o = q - new Vector2(dome.x, dome.z); float d = o.magnitude; least = d - DomeR + radius; best = new Vector2(dome.x, dome.z) + o / Mathf.Max(d, 0.01f) * (DomeR - radius); }
            foreach (var s in segs) { if (!Open(s)) continue; float d = To(s, q, out var c), room = s.w - radius, over = d - room; if (over <= 0f) return false; if (over < least) { least = over; best = c + (q - c) / d * room; } }
            p.x = best.x; p.z = best.y; return true;
        }
        /// <summary>Behind the glass? For the camera and the shots.</summary>
        public static bool Solid(Vector3 p)
        {
            float h = p.y - Y; if (h < 0.1f) return true; { float dx = p.x - dome.x, dz = p.z - dome.z, dy = (h - 1f) / 0.86f; if (dx * dx + dy * dy + dz * dz < 7.6f * 7.6f) return false; }
            Vector2 q = new Vector2(p.x, p.z); foreach (var s in segs) { if (!Open(s)) continue; float d = To(s, q, out _), up = h - 1.6f * s.size, r = s.i < 0 ? 2.0f : 3.5f * s.size; if (d * d + up * up < r * r) return false; } return true;
        }
        /// <summary>The bay he is in (the nearest one), for the camera and the lights.</summary>
        public static Bay Near(Vector3 p) { Bay best = bays[1]; float least = 1e9f; foreach (var b in bays) { Vector3 d = p - b.Mid; d.y = 0f; float m = d.sqrMagnitude; if (m < least) { least = m; best = b; } } return best; }

        // ---------------------------------------------------------------- the way he runs at the end: out of the dome, round the corner, through the open door, to the cave

        public static readonly List<Vector3> run = new List<Vector3>(); public static float RunLong { get; private set; }
        public static void MakeRun() { if (run.Count > 0) return; run.Add(dome); for (int i = bays.Count - 1; i >= 0; i--) if (bays[i].way == 3) run.Add(bays[i].at); run.Add(bays[39].Mid); for (int i = 40; i <= Main; i++) run.Add(bays[i].at); run.Add(ends[0].End); RunLong = 0f; for (int i = 1; i < run.Count; i++) RunLong += (run[i] - run[i - 1]).magnitude; }
        public static Vector3 OnRun(float s, out float yaw) { yaw = 0f; for (int i = 1; i < run.Count; i++) { Vector3 d = run[i] - run[i - 1]; float m = d.magnitude; if (s <= m || i == run.Count - 1) { yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; return run[i - 1] + d * (s / Mathf.Max(m, 0.01f)); } s -= m; } return run[0]; }
        public static float RunAt(Vector3 p) { float at = 0f, best = 0f, least = 1e9f; for (int i = 1; i < run.Count; i++) { Vector3 a = run[i - 1], d = run[i] - a, q = p - a; d.y = q.y = 0f; float m = d.magnitude; if (m < 0.01f) continue; float u = Mathf.Clamp01(Vector3.Dot(q, d) / (m * m)), far = (q - d * u).sqrMagnitude; if (far < least) { least = far; best = at + m * u; } at += m; } return best; }
    }
}
