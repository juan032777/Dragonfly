using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>How level 1 looks: the valley's ground and the tunnel walls are made here from TrailRoute, the rest are models from Tools/art/props_adventure.py (TRAIL). Trees and flowers are drawn in bulk.</summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- flat-coloured meshes in the realm's own colours

        /// <summary>Numbers of the palette's colours (NAMES in props_realm.py).</summary>
        const int cGrass = 31, cGrass2 = 32, cMoss = 30, cMoss2 = 131, cDirt = 77, cDirt2 = 78, cRock = 28, cRock2 = 29, cWet = 142, cBark = 0, cIn = 239, cIn2 = 240, cIn3 = 241, cRing = 242, cRing2 = 243, cLight = 5, cSap = 236, cSand = 80;
        internal class Soup
        {
            readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Vector2> uv = new List<Vector2>(); readonly List<int> t = new List<int>();
            public void Tri(Vector3 a, Vector3 b, Vector3 c, int color, float shade)
            {
                Vector3 up = Vector3.Cross(b - a, c - a); if (up.sqrMagnitude < 1e-8f) return; up.Normalize(); int i = color * 4 + Mathf.Clamp(Mathf.RoundToInt(shade), 0, 3); var u = new Vector2((i % 32 + 0.5f) / 32f, (i / 32 + 0.5f) / 32f); int k = v.Count; v.Add(a); v.Add(b); v.Add(c); n.Add(up); n.Add(up); n.Add(up); uv.Add(u); uv.Add(u); uv.Add(u); t.Add(k); t.Add(k + 1); t.Add(k + 2);
            }
            public Mesh Bake(string name) { var m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m; }
        }
        static readonly float[] Across = { -96f, -70f, -52f, -40f, -31f, -24f, -18.5f, -14f, -10.5f, -7.5f, -5f, -2.6f, 0f, 2.6f, 5f, 7.5f, 10.5f, 14f, 18.5f, 24f, 31f, 40f, 52f, 70f, 96f };
        Mesh TrailGround(float z0, float z1, float step, bool valley)
        {
            var r = new System.Random(5); float R() => (float)r.NextDouble(); var rows = new List<float>(); for (float z = z0; z < z1; z += step) rows.Add(z); rows.Add(z1); if (valley) foreach (var e in new[] { 77.4f, 78.6f, 79.8f, 107.4f, 108.6f, 109.8f, 177.8f, 178.8f, 179.9f, 242.2f, 243.3f, 244.4f, 296.1f, 298f, 300f, 302f }) rows.Add(e); rows.Sort(); var s = new Soup();
            Vector3 P(int i, int j) { float z = rows[j]; TrailRoute.Way(z, out float cx, out _, out _); float x = cx + Across[i] + (i > 0 && i < Across.Length - 1 ? 0.5f * Mathf.Sin(i * 3.1f + z) : 0f); return new Vector3(x, Mathf.Max(-34f, TrailRoute.Ground(x, z)), z); }
            void One(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 m = (a + b + c) / 3f, up = Vector3.Cross(b - a, c - a).normalized; TrailRoute.Way(m.z, out float cx, out float y, out float w); float d = Mathf.Abs(m.x - cx); int col = up.y < 0.52f ? R() < 0.5f ? cRock : cRock2 : valley && m.y < TrailRoute.WaterY + 0.4f && m.z > 70f && m.z < 116f ? cWet : m.y < -8f ? cMoss : d < 2.2f + 0.7f * Mathf.Sin(m.z * 0.4f) ? R() < 0.6f ? cDirt : cDirt2 : d < w + 2f ? R() < 0.55f ? cGrass : cGrass2 : R() < 0.5f ? cMoss : R() < 0.5f ? cMoss2 : cGrass; s.Tri(a, b, c, col, 1.5f + up.y * 0.9f + (R() - 0.5f) * 1.1f - 0.4f);
            }
            for (int j = 0; j + 1 < rows.Count; j++) for (int i = 0; i + 1 < Across.Length; i++) { if (rows[j + 1] - rows[j] < 0.05f) continue; Vector3 a = P(i, j), b = P(i, j + 1), c = P(i + 1, j + 1), d = P(i + 1, j); if ((i + j) % 2 == 0) { One(a, b, c); One(a, c, d); } else { One(a, b, d); One(b, c, d); } }
            return s.Bake("Trail ground");
        }

        /// <summary>The inside of a tunnel. Where two tunnels meet, the wall between them is left out.</summary>
        Mesh TunnelWall(TrailRoute.Tube t)
        {
            var s = new Soup(); int n = t.r[0] > 7f ? 18 : 14; var r = new System.Random(t.name.GetHashCode() & 255); float R() => (float)r.NextDouble(); int L = t.at.Length; var ring = new Vector3[L, n];
            for (int i = 0; i < L; i++) { Vector3 f = (t.at[Mathf.Min(L - 1, i + 1)] - t.at[Mathf.Max(0, i - 1)]).normalized; Vector3 up = Mathf.Abs(f.y) > 0.8f ? Vector3.forward : Vector3.up, side = Vector3.Cross(up, f).normalized; up = Vector3.Cross(f, side); for (int k = 0; k < n; k++) { float a = k * 2f * Mathf.PI / n, w = 1f + 0.10f * Mathf.Sin(k * 5.3f + i * 0.35f) + 0.05f * Mathf.Sin(i * 1.9f + k); ring[i, k] = t.at[i] + (side * Mathf.Sin(a) + up * Mathf.Cos(a)) * (t.r[i] * w + 0.25f); } }
            for (int i = 0; i + 1 < L; i++) for (int k = 0; k < n; k++)
            {
                Vector3 a = ring[i, k], b = ring[i, (k + 1) % n], c = ring[i + 1, (k + 1) % n], d = ring[i + 1, k];
                void One(Vector3 p, Vector3 q, Vector3 o) { Vector3 m = (p + q + o) / 3f; if (route.Outside(m, out _, out _, t) < -1.0f || TrailRoute.At(m.z) == TrailRoute.Zone.Nest && NestHas(m, -0.4f)) return; float low = Mathf.InverseLerp(0.4f, -1f, (m.y - t.at[i].y) / t.r[i]); int col = low > 0.75f && R() < 0.55f ? cMoss : k % 5 == 0 ? cRing2 : R() < 0.45f ? cIn : R() < 0.6f ? cIn2 : cIn3; s.Tri(p, q, o, col, 1.4f + (R() - 0.5f) * 1.6f); }
                One(a, b, d); One(b, c, d);
            }
            // Wood across the ends, where no other tunnel goes on.
            for (int end = 0; end < 2; end++) { int i = end == 0 ? 0 : L - 1; for (int k = 0; k < n; k++) for (int q = 0; q < 5; q++) { Vector3 c = t.at[i], a = Vector3.Lerp(c, ring[i, k], q / 5f), b = Vector3.Lerp(c, ring[i, (k + 1) % n], q / 5f), a2 = Vector3.Lerp(c, ring[i, k], (q + 1) / 5f), b2 = Vector3.Lerp(c, ring[i, (k + 1) % n], (q + 1) / 5f), m = (a + b + a2 + b2) / 4f; if (route.Outside(m, out _, out _, t) < -0.8f || TrailRoute.At(m.z) == TrailRoute.Zone.Nest && NestHas(m, -0.2f)) continue; int col = R() < 0.4f ? cRing : R() < 0.5f ? cRing2 : cIn2; s.Tri(a, a2, b2, col, 1.5f + R()); s.Tri(a, b2, b, col, 1.5f + R()); s.Tri(a, b2, a2, col, 1.5f + R()); s.Tri(a, b, b2, col, 1.5f + R()); } }
            return s.Bake(t.name);
        }
        /// <summary>Is a local point inside the nest's open space (by more than this)?</summary>
        static bool NestHas(Vector3 p, float grow) { if (p.z < TrailRoute.NestIn + 3f || p.z > TrailRoute.NestOut - 1f) return false; TrailRoute.Way(p.z, out float x, out float y, out float w); float s = (p.x - x) / (w + 0.3f + grow), up = (p.y - y) / (TrailRoute.RoofAt(w) + grow); return p.y > y - 0.3f && s * s + up * up * up < 1f; }
        Mesh NestWall()
        {
            var s = new Soup(); var r = new System.Random(9); float R() => (float)r.NextDouble(); const int N = 14; var z = new List<float>(); for (float q = 510f; q <= 561f; q += 2.2f) z.Add(q);
            Vector3 P(int j, int k) { TrailRoute.Way(z[j], out float x, out float y, out float w); float a = Mathf.Lerp(-Mathf.PI * 0.5f, Mathf.PI * 0.5f, k / (float)N), b = 1f + 0.07f * Mathf.Sin(k * 4.7f + j * 0.9f); return new Vector3(x + Mathf.Sin(a) * (w + 0.55f) * b, y + Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 0.72f) * TrailRoute.RoofAt(w) * b + (k == 0 || k == N ? -0.4f : 0f), z[j]); }
            for (int j = 0; j + 1 < z.Count; j++)
            {
                for (int k = 0; k < N; k++) { Vector3 a = P(j, k), b = P(j, k + 1), c = P(j + 1, k + 1), d = P(j + 1, k); void One(Vector3 p, Vector3 q, Vector3 o) { if (route.Outside((p + q + o) / 3f, out _, out _) < -0.4f) return; float at = Mathf.Abs(k - 6.5f); s.Tri(p, q, o, at > 5f && R() < 0.6f ? cMoss : at > 3f ? R() < 0.5f ? cIn : cRing2 : R() < 0.55f ? cIn2 : cBark, 1.2f + (R() - 0.5f) * 1.7f); } One(a, b, d); One(b, c, d); }
                TrailRoute.Way(z[j], out float x0, out float y0, out float w0); TrailRoute.Way(z[j + 1], out float x1, out float y1, out float w1); w0 += 0.9f; w1 += 0.9f; for (int k = 0; k < 6; k++) { float u = k / 6f * 2f - 1f, v = (k + 1) / 6f * 2f - 1f; Vector3 a = new Vector3(x0 + u * w0, y0, z[j]), b = new Vector3(x1 + u * w1, y1, z[j + 1]), c = new Vector3(x1 + v * w1, y1, z[j + 1]), d = new Vector3(x0 + v * w0, y0, z[j]); int col = k == 2 || k == 3 ? R() < 0.6f ? cDirt : cSand : R() < 0.55f ? cMoss : R() < 0.5f ? cIn : cMoss2; s.Tri(a, b, c, col, 1.6f + R()); s.Tri(a, c, d, col, 1.6f + R()); }
            }
            return s.Bake("Nest");
        }

        // ---------------------------------------------------------------- trees, bushes and flowers, drawn in bulk

        class Clump { public Mesh mesh; public Matrix4x4 local; public Material m; public float far; public readonly List<Matrix4x4> at = new List<Matrix4x4>(); public readonly List<float> z = new List<float>(); }
        readonly Dictionary<string, Clump> clumps = new Dictionary<string, Clump>(); readonly Matrix4x4[] clumpNow = new Matrix4x4[500];
        void Plant(string model, Vector3 local, float yaw, float size, float far, bool sways = false)
        {
            if (!clumps.TryGetValue(model, out var c)) { c = new Clump { far = far, m = sways ? sway : still }; if (!RealmPlants.Get(props, model, out c.mesh, out c.local)) return; clumps[model] = c; } c.at.Add(Matrix4x4.TRS(TrailRoute.O + local, Quaternion.Euler(0f, yaw, 0f), Vector3.one * size) * c.local); c.z.Add(local.z); Solid_(model, TrailRoute.O + local, size);
        }
        /// <summary>A crown or a bush between the camera and Flex isn't drawn.</summary>
        bool ClumpHides(Matrix4x4 m, Clump c) { Vector3 p = new Vector3(m.m03, m.m13, m.m23), me = cam.transform.position; if ((p - me).sqrMagnitude > 500f || c.far < 70f) return false; float high = c.mesh.bounds.size.magnitude * 0.4f * m.lossyScale.x; return Hides(p + Vector3.up * high * 0.6f, high * 0.42f); }
        void DrawClumps()
        {
            float z = cam.transform.position.z - TrailRoute.O.z, look = cam.transform.forward.z; if (logDark >= 1f) return; foreach (var c in clumps.Values)
            {
                int n = 0; float a = look > 0.3f ? z - 26f : z - c.far, b = look < -0.3f ? z + 26f : z + c.far; for (int i = 0; i < c.at.Count && n < clumpNow.Length; i++) if (c.z[i] > a && c.z[i] < b && !ClumpHides(c.at[i], c)) clumpNow[n++] = c.at[i]; if (n > 0) Graphics.RenderMeshInstanced(new RenderParams(c.m) { worldBounds = new Bounds(TrailRoute.O + new Vector3(0f, 0f, z), Vector3.one * 1400f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, c.mesh, 0, clumpNow, n);
            }
        }
        void PlantTrail()
        {
            var r = new System.Random(21); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); string[] big = { "Oak", "OakLight", "Oak", "ElderOlive", "Pine", "OakLight" }, far = { "Oak_Far", "OakLight_Far", "Pine_Far", "ElderOlive_Far" }, low = { "Bush", "Fern", "Fern", "BushGold", "Rock", "Fern" };
            void Side(float z, float d, string k, float size, float reach) { TrailRoute.Way(z, out float cx, out _, out float w); float x = cx + (r.Next(2) == 0 ? -1f : 1f) * (w + d), y = TrailRoute.Ground(x, z); if (y < (z > 70f && z < 116f ? 8.2f : -5f) || y < -100f) return; if (z > 172f && z < 250f && y < 10f) return; Plant(k, new Vector3(x, y - 0.35f, z), R(0f, 360f), size, reach); }
            for (float z = -12f; z < 296f; z += 3.1f) { Side(z, R(4f, 13f), big[r.Next(big.Length)], R(0.75f, 1.15f), 150f); if (r.Next(3) > 0) Side(z + 1f, R(15f, 30f), far[r.Next(far.Length)], R(1f, 1.5f), 330f); if (r.Next(2) == 0) Side(z, R(32f, 60f), far[r.Next(far.Length)], R(1.2f, 1.9f), 420f); Side(z, R(0.8f, 3.4f), low[r.Next(low.Length)], R(0.8f, 1.4f), 80f); }
            for (float z = 2f; z < 292f; z += 1.25f) { if (z > 74f && z < 113f || z > 174f && z < 248f) continue; TrailRoute.Way(z, out float cx, out _, out float w); for (int s = -1; s <= 1; s += 2) { float x = cx + s * R(2.9f, w - 0.2f); Plant(r.Next(4) == 0 ? "Flowers" : "Grass", new Vector3(x, TrailRoute.Ground(x, z) - 0.05f, z), R(0f, 360f), R(0.8f, 1.3f), 60f, true); } }
            for (float z = 966f; z < 1026f; z += 2.6f) { Side(z, R(4f, 12f), big[r.Next(big.Length)], R(0.8f, 1.2f), 150f); Side(z, R(14f, 36f), far[r.Next(far.Length)], R(1.1f, 1.7f), 300f); Side(z, R(0.6f, 3f), low[r.Next(low.Length)], R(0.8f, 1.3f), 90f); for (int s = -1; s <= 1; s += 2) { TrailRoute.Way(z, out float cx, out _, out float w); float x = cx + s * R(2.6f, w); Plant(r.Next(3) == 0 ? "Flowers" : "Grass", new Vector3(x, TrailRoute.Ground(x, z) - 0.05f, z), R(0f, 360f), R(0.9f, 1.4f), 70f, true); } }
            for (int i = 0; i < 16; i++) { float x = R(-15f, 15f), z = R(182f, 240f); Plant(i % 3 == 0 ? "Fern" : "Rock", new Vector3(x, TrailRoute.Ground(x, z), z), R(0f, 360f), R(1f, 2f), 110f); }
        }

        // ---------------------------------------------------------------- light: a golden morning outside, warm brown dark inside the log

        float logDark; static readonly Color Haze = new Color(0.80f, 0.90f, 0.76f), Wood = new Color(0.13f, 0.078f, 0.045f);
        void TrailLight(float dark)
        {
            logDark = dark; RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); Color C(Color a, Color b) => Color.Lerp(a, b, dark); RealmLight.Inside(cam, C(new Color(0.52f, 0.60f, 0.58f), new Color(0.72f, 0.56f, 0.42f)), C(new Color(0.34f, 0.37f, 0.27f), new Color(0.46f, 0.32f, 0.22f)), C(Haze, Wood), Mathf.Lerp(110f, 14f, dark), Mathf.Lerp(980f, 118f, dark), Mathf.Lerp(1.2f, 0.62f, dark)); Shader.SetGlobalColor("_RealmSun", new Color(1f, 0.90f, 0.66f) * 0.68f * (1f - dark));
            sky.gameObject.SetActive(dark < 1f); cam.farClipPlane = dark >= 1f ? 190f : 760f; if (mode == Mode.Walk || mode == Mode.Fly) still.SetFloat("_Glow", 1f);
        }

        // ---------------------------------------------------------------- moths

        class Glint { public Vector3 at; public bool got; } readonly List<Glint> bits = new List<Glint>(); int bitsGot;
        void Bits(int n, System.Func<float, Vector3> where) { for (int i = 0; i < n; i++) bits.Add(new Glint { at = TrailRoute.O + where(n == 1 ? 0f : i / (n - 1f)) }); }
        void DrawBits(Vector3 me, float dt)
        {
            if (mothMesh == null) return; float reach = mode == Mode.Fly ? 3.6f : 1.8f, t = Time.time; Vector3 body = me + Vector3.up * (mode == Mode.Fly ? 0f : 0.9f); int n = 0; for (int i = 0; i < bits.Count; i++)
            {
                var b = bits[i]; if (b.got || Mathf.Abs(b.at.z - me.z) > 90f || Mathf.Abs(b.at.x - me.x) > 200f || Mathf.Abs(b.at.y - me.y) > 80f) continue; if ((mode == Mode.Walk || mode == Mode.Fly) && (b.at - body).sqrMagnitude < reach * reach) { b.got = true; bitsGot++; GameState.AddMoths(1); mothCount++; save.runMoths++; mothFlash = 1.4f; fx.Play("Moth", 0.7f, 0.08f); fx.Burst(b.at, new Color(0.8f, 0.7f, 1f), 8, 2f, 0.25f, 0.45f); continue; }
                if (n < swarmM.Length) swarmM[n++] = Matrix4x4.TRS(b.at + Vector3.up * 0.16f * Mathf.Sin(t * 2.4f + i), Quaternion.Euler(0f, t * 70f + i * 40f, 0f), Vector3.one * 0.85f) * mothLocal;
            }
            if (n > 0) Graphics.RenderMeshInstanced(new RenderParams(still) { worldBounds = new Bounds(me, Vector3.one * 260f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, mothMesh, 0, swarmM, n);
        }
    }
}
