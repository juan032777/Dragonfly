using System.IO;
using UnityEngine;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>The egg of the forest: whole, breaking in three steps, or bursting. Every piece of shell moves like in the films (egg() in mv2.py and p7.py).</summary>
    public class MovieEgg
    {
        struct Piece { public int stage; public bool low; public Vector3 c, d, ax, v, ax2; public float r1, r2, an; public int from, to; }
        public static readonly Vector3 Middle = new Vector3(0f, 0.78f, 0f); static readonly Vector3 Hole = new Vector3(-0.20f, 1.10f, -0.56f); public static Vector3 ToHole => (Hole - Middle).normalized;
        readonly Piece[] pieces; readonly Vector3[] rest, restN, now, nowN; readonly Mesh mesh; readonly GameObject go; readonly MeshRenderer view; readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); readonly bool[] moved; bool dirty = true; readonly int half; readonly int[] tris; bool closed = true;
        public Renderer View => view;
        public bool Shown { set { if (go.activeSelf != value) go.SetActive(value); } }
        public MovieEgg(Transform parent, byte[] raw, Material m)
        {
            using (var r = new BinaryReader(new MemoryStream(raw)))
            {
                r.ReadBytes(4); pieces = new Piece[r.ReadUInt16()]; moved = new bool[pieces.Length]; Vector3 V() => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                for (int i = 0; i < pieces.Length; i++) { var p = new Piece { stage = r.ReadByte(), low = r.ReadByte() == 1, c = V(), d = V(), r1 = r.ReadSingle(), r2 = r.ReadSingle(), ax = V(), v = V(), an = r.ReadSingle(), ax2 = V(), from = -1 }; pieces[i] = p; }
                int n = (int)r.ReadUInt32(); half = n * 3; rest = new Vector3[half * 2]; restN = new Vector3[half * 2]; var col = new Color32[half * 2]; var uv = new Vector4[half * 2]; tris = new int[half * 2]; var mat = new float[n * 7];
                for (int a = 0; a < n; a++)
                {
                    for (int k = 0; k < 3; k++) { int j = a * 3 + k; rest[j] = V(); restN[j] = V(); rest[half + j] = V(); restN[half + j] = -restN[j]; } int pi = r.ReadUInt16(); if (pieces[pi].from < 0) pieces[pi].from = a * 3; pieces[pi].to = a * 3 + 3; for (int k = 0; k < 7; k++) mat[a * 7 + k] = r.ReadSingle();
                }
                var inner = new float[7]; for (int k = 0; k < 7; k++) inner[k] = r.ReadSingle(); for (int j = 0; j < half; j++) { Tint(mat, j / 3 * 7, out col[j], out uv[j], 0.33f); Tint(inner, 0, out col[half + j], out uv[half + j], 1f); tris[j] = j; tris[half + j] = half + (j / 3) * 3 + (3 - j % 3) % 3; }
                now = (Vector3[])rest.Clone(); nowN = (Vector3[])restN.Clone(); mesh = new Mesh { name = "Egg" }; mesh.MarkDynamic(); mesh.vertices = now; mesh.normals = nowN; mesh.colors32 = col; mesh.SetUVs(0, uv); mesh.triangles = tris; mesh.bounds = new Bounds(Vector3.up * 1.5f, Vector3.one * 14f);
            }
            go = new GameObject("Egg"); go.layer = MoviePlayer.Layer; go.transform.SetParent(parent, false); go.AddComponent<MeshFilter>().sharedMesh = mesh; view = go.AddComponent<MeshRenderer>(); view.sharedMaterial = m;
        }
        static void Tint(float[] c, int o, out Color32 col, out Vector4 uv, float warm)
        {
            float em = Mathf.Max(c[o + 3], c[o + 4], c[o + 5]); bool g = em > 0.02f && c[o] < 0.6f; float G(float x) => Mathf.Pow(Mathf.Clamp01(x), 1f / 2.2f); var h = new Vector3(c[o], c[o + 1], c[o + 2]); col = new Color(G(h.x), G(h.y), G(h.z), 1f); float al = Mathf.Max(h.x, h.y, h.z); uv = new Vector4(c[o + 6], g ? em / Mathf.Max(0.05f, al) / 4f : 0f, 1f, warm);
        }
        static readonly Color Green = new Color(0.102f, 1f, 0.069f), Soft = new Color(0.204f, 1f, 0.102f);
        /// <summary>ages = seconds since each step of the shell broke; hot = the light in the shell.</summary>
        public void Break(Matrix4x4 at, float a1, float a2, float a3, float hot)
        {
            Stand(at); for (int i = 0; i < pieces.Length; i++)
            {
                var p = pieces[i]; float a = p.stage == 1 ? a1 : p.stage == 2 ? a2 : p.stage == 3 ? a3 : -1f; if (a <= 0f) { if (moved[i]) Set(i, Quaternion.identity, Vector3.zero, false); continue; }
                float w = Mathf.Max(0f, a - 0.05f * (i % 4)), f = p.c.y - 0.03f, tf = Mathf.Sqrt(Mathf.Max(0.01f, 2f * f / 6f)), u = Mathf.Min(w, tf); Set(i, Quaternion.AngleAxis(p.r2 * u * Mathf.Rad2Deg, p.ax), new Vector3(p.d.x, 0f, p.d.z) * (1.1f * p.r1 * u) + Vector3.down * (3f * u * u), true);
            }
            Warm(Soft * (0.6f * hot)); Flush();
        }
        /// <summary>The whole shell flies apart, w seconds ago.</summary>
        public void Burst(Matrix4x4 at, float w)
        {
            Stand(at); float dr = (1f - Mathf.Exp(-w * 2.2f)) / 2.2f; for (int i = 0; i < pieces.Length; i++)
            {
                var p = pieces[i]; if (p.stage > 0) { Set(i, Quaternion.identity, Vector3.down * 50f, true); continue; } if (p.low) { if (moved[i]) Set(i, Quaternion.identity, Vector3.zero, false); continue; }
                var m = p.v * dr; m.y = Mathf.Max(m.y + 2.2f * w - 4.2f * w * w, -p.c.y - 0.08f); Set(i, Quaternion.AngleAxis(p.an * dr * Mathf.Rad2Deg, p.ax2), m, true);
            }
            Warm(new Color(0.185f, 0.9f, 0.092f) * Mathf.Max(0.06f, Mathf.Exp(-w * 0.9f))); Flush();
        }
        void Stand(Matrix4x4 m) { go.transform.localPosition = m.GetColumn(3); go.transform.localRotation = m.rotation; go.transform.localScale = Vector3.one * m.lossyScale.x; }
        void Warm(Color c) { block.SetVector("_Warm", new Vector4(c.r, c.g, c.b, 0f)); view.SetPropertyBlock(block); }
        void Set(int i, Quaternion q, Vector3 m, bool mv) { var p = pieces[i]; for (int s = 0; s < 2; s++) for (int j = p.from; j < p.to; j++) { int k = j + s * half; now[k] = q * (rest[k] - p.c) + p.c + m; nowN[k] = q * restN[k]; } moved[i] = mv; dirty = true; }
        void Flush() { if (!dirty) return; mesh.vertices = now; mesh.normals = nowN; dirty = false; }
    }
}
