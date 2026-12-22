using System;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The realm's ground, from Resources/Realm/EarthHeight.bytes (513 x 513, 16 bit, 2.79 m apart). Drawn as 16 x 16 tiles
    /// that use fewer triangles further away; every tile has a skirt so no gaps show between detail levels.
    /// </summary>
    public class RealmLand
    {
        public const float Span = 1430f, Half = 715f;
        const int M = 513, Tiles = 16, Cells = 32;
        const float Step = Span / (M - 1);
        static readonly int[] Skip = { 1, 2, 4, 8 };
        static readonly float[] Until = { 170f, 380f, 760f, float.MaxValue };   // metres from the camera

        readonly float[] h = new float[M * M];

        class Tile { public Vector3 centre; public MeshFilter mf; public readonly Mesh[] lod = new Mesh[4]; public int now = -1; public int i, j; }
        readonly Tile[] tiles = new Tile[Tiles * Tiles];
        int cursor;

        public RealmLand()
        {
            var b = Resources.Load<TextAsset>("Realm/EarthHeight").bytes;
            for (int k = 0; k < h.Length; k++) h[k] = (b[2 * k] | b[2 * k + 1] << 8) / 65535f * 160f - 25f;
        }

        /// <summary>Exactly the height of the drawn (closest) triangles at (x, z). Below 0 is water.</summary>
        public float Height(float x, float z)
        {
            float u = (x + Half) / Step, v = (z + Half) / Step;
            if (u < 0f || v < 0f || u >= M - 1 || v >= M - 1) return -25f;
            int i = (int)u, j = (int)v; u -= i; v -= j; int k = j * M + i;
            float a = h[k], b = h[k + 1], c = h[k + M], d = h[k + M + 1];
            return u + v <= 1f ? a + (b - a) * u + (c - a) * v : d + (c - d) * (1f - u) + (b - d) * (1f - v);
        }

        /// <summary>Metres of rise per metre, uphill direction in <paramref name="up"/> (x, z).</summary>
        public float Slope(float x, float z, out Vector2 up)
        {
            up = new Vector2(Height(x + 1.2f, z) - Height(x - 1.2f, z), Height(x, z + 1.2f) - Height(x, z - 1.2f)) / 2.4f;
            float s = up.magnitude; if (s > 1e-4f) up /= s; return s;
        }

        public void Build(Transform parent, Material mat)
        {
            var root = new GameObject("Land").transform; root.SetParent(parent, false);
            for (int j = 0; j < Tiles; j++)
                for (int i = 0; i < Tiles; i++)
                {
                    float top = -99f; int c0 = i * Cells, r0 = j * Cells;
                    for (int r = r0; r <= r0 + Cells; r += 2) for (int c = c0; c <= c0 + Cells; c += 2) top = Mathf.Max(top, h[r * M + c]);
                    var go = new GameObject($"Land {i} {j}"); go.transform.SetParent(root, false);
                    var t = new Tile { i = i, j = j, centre = new Vector3((c0 + Cells / 2) * Step - Half, Mathf.Max(top, 0f) * 0.5f, (r0 + Cells / 2) * Step - Half), mf = go.AddComponent<MeshFilter>() };
                    var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
                    tiles[j * Tiles + i] = t; Use(t, 3);
                }
        }

        /// <summary>Every frame: a few tiles check whether they need more or less detail.</summary>
        public void Update(Vector3 cam, bool all = false)
        {
            for (int n = all ? tiles.Length : 32; n > 0; n--)
            {
                var t = tiles[cursor]; cursor = (cursor + 1) % tiles.Length;
                var d = t.centre - cam; d.y *= 0.5f; float m = d.magnitude; int l = 0;
                while (m > Until[l] + (l == t.now ? 18f : 0f)) l++;
                Use(t, l);
            }
        }

        void Use(Tile t, int l) { if (t.now == l) return; t.now = l; t.mf.sharedMesh = t.lod[l] != null ? t.lod[l] : t.lod[l] = Make(t, Skip[l]); }

        Vector3 At(int c, int r) => new Vector3(c * Step - Half, h[r * M + c], r * Step - Half);
        float H(int c, int r) => h[Mathf.Clamp(r, 0, M - 1) * M + Mathf.Clamp(c, 0, M - 1)];

        Mesh Make(Tile t, int s)
        {
            int n = Cells / s + 1, rim = (n - 1) * 4, c0 = t.i * Cells, r0 = t.j * Cells;
            var v = new Vector3[n * n + rim]; var nn = new Vector3[v.Length];
            for (int r = 0; r < n; r++) for (int c = 0; c < n; c++)
            {
                int cc = c0 + c * s, rr = r0 + r * s; v[r * n + c] = At(cc, rr);
                nn[r * n + c] = new Vector3(H(cc - 1, rr) - H(cc + 1, rr), 2f * Step, H(cc, rr - 1) - H(cc, rr + 1)).normalized;
            }
            var tri = new int[(n - 1) * (n - 1) * 6 + rim * 6]; int k = 0;
            for (int r = 0; r < n - 1; r++) for (int c = 0; c < n - 1; c++)
            {
                int a = r * n + c, b = a + 1, d = a + n, e = d + 1;
                tri[k++] = a; tri[k++] = d; tri[k++] = b; tri[k++] = b; tri[k++] = d; tri[k++] = e;
            }
            // Skirt: the edge again, lower.
            var edge = new int[rim]; int q = 0;
            for (int c = 0; c < n - 1; c++) edge[q++] = c;
            for (int r = 0; r < n - 1; r++) edge[q++] = r * n + n - 1;
            for (int c = n - 1; c > 0; c--) edge[q++] = (n - 1) * n + c;
            for (int r = n - 1; r > 0; r--) edge[q++] = r * n;
            for (int m = 0; m < rim; m++) { v[n * n + m] = v[edge[m]] + Vector3.down * (2f + 1.5f * s); nn[n * n + m] = nn[edge[m]]; }
            for (int m = 0; m < rim; m++) { int m2 = (m + 1) % rim, a = edge[m], b = edge[m2], d = n * n + m, e = n * n + m2; tri[k++] = a; tri[k++] = b; tri[k++] = d; tri[k++] = b; tri[k++] = e; tri[k++] = d; }
            var mesh = new Mesh { name = "Land tile", vertices = v, normals = nn, triangles = tri }; mesh.RecalculateBounds(); mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
