using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>All the small lights of one picture in one drawing: sparks, trails, shines, notes, smoke. Sizes are in the films' own pixels (1080 high), so they look the same on every screen.</summary>
    public class MovieFx
    {
        struct Corner { public Vector4 p, c, a, b; }
        const int Most = 1500; readonly Corner[] buf = new Corner[Most * 4]; int n; readonly Mesh mesh;
        public Vector3 eye, R, U, F; public float fo = 1000f;
        public int Count => n; public Mesh Mesh => mesh;
        public MovieFx()
        {
            mesh = new Mesh { name = "Movie effects" }; mesh.MarkDynamic(); mesh.SetVertexBufferParams(Most * 4, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4));
            var ix = new ushort[Most * 6]; for (int i = 0; i < Most; i++) { int v = i * 4, k = i * 6; ix[k] = (ushort)v; ix[k + 1] = (ushort)(v + 1); ix[k + 2] = (ushort)(v + 2); ix[k + 3] = (ushort)v; ix[k + 4] = (ushort)(v + 2); ix[k + 5] = (ushort)(v + 3); } mesh.SetIndexBufferParams(ix.Length, IndexFormat.UInt16); mesh.SetIndexBufferData(ix, 0, 0, ix.Length); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 9999f);
        }
        public void Begin(Transform cam, float focal) { n = 0; eye = cam.position; R = cam.right; U = cam.up; F = cam.forward; fo = focal; }
        public void End() { mesh.SetVertexBufferData(buf, 0, 0, n * 4, 0, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); mesh.subMeshCount = 1; mesh.SetSubMesh(0, new SubMeshDescriptor(0, n * 6), MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); }
        public float Depth(Vector3 p) => Vector3.Dot(p - eye, F);
        /// <summary>Where a place in the world is on the film's picture: right and up from the middle, in its pixels.</summary>
        public Vector3 Px(Vector3 p) { var d = p - eye; float z = Vector3.Dot(d, F), q = fo / Mathf.Max(0.05f, z); return new Vector3(Vector3.Dot(d, R) * q, Vector3.Dot(d, U) * q, z); }
        Vector3 At(float x, float y, float z) => eye + F * z + R * (x * z / fo) + U * (y * z / fo);
        static float K(int kind, float room) => kind + Mathf.Clamp(room, 0f, 98f) * 0.01f + 0.00005f;
        void Put(int i, Vector3 w, float k, Vector4 c, float ax, float ay, float az, float aw, Vector3 b) { ref var q = ref buf[n * 4 + i]; q.p = new Vector4(w.x, w.y, w.z, k); q.c = c; q.a = new Vector4(ax, ay, az, aw); q.b = new Vector4(b.x, b.y, b.z, 0f); }
        /// <summary>A square round a place: half its size in pixels.</summary>
        void Square(int kind, Vector3 q, float half, float room, Vector4 c, float az, float aw, Vector3 b, float unit = 1f, float half2 = -1f, float unit2 = 1f, bool down = false, float turn = 0f)
        {
            if (n >= Most) return; if (half2 < 0f) { half2 = half; unit2 = unit; } float k = K(kind, room), cs = 1f, sn = 0f; if (turn != 0f) { cs = Mathf.Cos(turn); sn = Mathf.Sin(turn); }
            for (int i = 0; i < 4; i++) { float x = (i == 0 || i == 3 ? -half : half), y = (i < 2 ? -half2 : half2), lx = x, ly = down ? -y : y; if (turn != 0f) { float t = lx * cs + ly * sn; ly = -lx * sn + ly * cs; lx = t; } Put(i, At(q.x + x, q.y + y, q.z), k, c, lx * unit, ly * unit2, az, aw, b); } n++;
        }
        static float Far(float r, float peak) { float a26 = 0.35f * (1f - Mathf.Exp(-r * r / 1352f)) * peak, a10 = 0.8f * (1f - Mathf.Exp(-r * r / 200f)) * peak; return a26 > 0.012f ? 62f : a10 > 0.012f ? 25f : 9f; }
        public void Spark(Vector3 p, float size, float b, Vector3 col, Vector3 core)
        {
            if (b <= 0.012f) return; var q = Px(p); if (q.z < 0.4f) return; float r = Mathf.Clamp(fo / q.z * size, 1f, 24f), e = r + Far(r, b * Mathf.Max(col.x, col.y, col.z)); if (Mathf.Abs(q.x) > 432f + e || Mathf.Abs(q.y) > 1100f + e) return; Square(0, q, e, 0.35f, new Vector4(col.x, col.y, col.z, b), r, 0f, core);
        }
        public void Trail(Vector3 a, Vector3 b, float wide, float k, Vector3 col, Vector3 core, bool test)
        {
            if (k <= 0.012f || n >= Most) return; var p = Px(a); var q = Px(b); if (p.z < 0.4f || q.z < 0.4f || Mathf.Abs(p.x) > 4000f || Mathf.Abs(q.x) > 4000f || Mathf.Abs(p.y) > 4000f || Mathf.Abs(q.y) > 4000f) return; float w = Mathf.Clamp(fo / p.z * wide, 1f, 26f); Long(1, p, q, w, Far(w * 0.7f, k * Mathf.Max(col.x, col.y, col.z)), test ? 0.35f : 98f, new Vector4(col.x, col.y, col.z, k), core);
        }
        void Long(int kind, Vector3 p, Vector3 q, float w, float more, float room, Vector4 c, Vector3 core)
        {
            var d = new Vector2(q.x - p.x, q.y - p.y); float L = d.magnitude; if (L < 0.5f) { d = Vector2.right; L = 0.5f; } else d /= L; var s = new Vector2(-d.y, d.x); float e = w * 0.5f + more, k = K(kind, room);
            Put(0, At(p.x - d.x * more - s.x * e, p.y - d.y * more - s.y * e, p.z), k, c, -more, -e, L, w, core); Put(1, At(q.x + d.x * more - s.x * e, q.y + d.y * more - s.y * e, q.z), k, c, L + more, -e, L, w, core); Put(2, At(q.x + d.x * more + s.x * e, q.y + d.y * more + s.y * e, q.z), k, c, L + more, e, L, w, core); Put(3, At(p.x - d.x * more + s.x * e, p.y - d.y * more + s.y * e, p.z), k, c, -more, e, L, w, core); n++;
        }
        /// <summary>A soft light round a place.</summary>
        public void Shine(Vector3 p, float r, Vector3 col, float k, float most, bool test) { if (k <= 0.004f) return; var q = Px(p); if (q.z < 0.4f) return; float x = Mathf.Min(most, fo / q.z * r); Square(2, q, x * 2.3f, test ? 0.6f + r * 0.8f : 98f, new Vector4(col.x, col.y, col.z, k), 0f, 0f, Vector3.zero, 1f / x); }
        /// <summary>A light as wide as part of the picture, behind everything nearer than 60 m (the fire on the horizon, the sun).</summary>
        public void Wide(Vector3 p, float rx, float ry, Vector3 col, float k, bool test) { var q = Px(p); if (q.z < 0.4f) return; Square(2, q, rx * 2.3f, test ? Mathf.Clamp(q.z - 60f, 0f, 98f) : 98f, new Vector4(col.x, col.y, col.z, k), 0f, 0f, Vector3.zero, 1f / rx, ry * 2.3f, 1f / ry); }
        public void Note(Vector3 p, float size, Vector3 col, float turn, float b) { if (b <= 0.01f) return; var q = Px(p); if (q.z < 0.4f) return; float r = Mathf.Min(90f, fo / q.z * size); if (r < 1.2f) { Spark(p, size * 0.4f, b, col, col); return; } Square(3, q, r * 1.6f + Mathf.Min(44f, r * 1.3f), 0.35f, new Vector4(col.x, col.y, col.z, b), r, 0f, Vector3.zero, 1f, -1f, 1f, true, turn * Mathf.Deg2Rad); }
        public void Smoke(Vector3 p, float size, Vector3 col, float a) { var q = Px(p); if (q.z < 0.4f) return; float r = fo / q.z * size; Square(4, q, r * 1.8f, 98f, new Vector4(col.x, col.y, col.z, a), 0f, 0f, Vector3.zero, 1f / r); }
        /// <summary>A plain streak at a place on the picture (the film's own corners: 0,0 is top left).</summary>
        public void Streak(float x0, float y0, float x1, float y1, float w, float b, Vector3 col, float behind) { if (b <= 0.004f || n >= Most) return; float z = Mathf.Max(1f, behind); Long(5, new Vector3(x0 - 432f, 540f - y0, z), new Vector3(x1 - 432f, 540f - y1, z), w, 1f, behind > 0f ? 0f : 98f, new Vector4(col.x, col.y, col.z, b), Vector3.zero); }
        /// <summary>The light that falls from the alien ship, 1.9 m wide at the ground.</summary>
        public void Cone(Vector3 foot, Vector3 col, float k)
        {
            if (k <= 0f || n >= Most) return; float h = K(6, 98f); var c = new Vector4(col.x, col.y, col.z, k); for (int i = 0; i < 4; i++) { float x = i == 0 || i == 3 ? -1.25f : 1.25f, u = i < 2 ? -0.08f : 1.4f; Put(i, foot + R * (x * 1.9f) + Vector3.up * (u * 14f), h, c, x, u, 0f, 0f, Vector3.zero); } n++;
        }
        public void Ring(Vector3 p, float r, float w, Vector3 col, float k) { var q = Px(p); if (q.z < 0.4f || k < 0.01f) return; Square(7, q, r + w * 2.2f, 98f, new Vector4(col.x, col.y, col.z, k), r, w, Vector3.zero); }
        public void Water(Vector3 p, float r, Vector3 col) { var q = Px(p); if (q.z < 0.4f) return; r *= fo / q.z; Square(8, q, r, 98f, new Vector4(col.x, col.y, col.z, 1f), r, 0f, Vector3.zero, 1f, -1f, 1f, true); }
        /// <summary>The green beam that pulls: narrow at the ship, wide at what it pulls.</summary>
        public void Beam(Vector3 a, Vector3 b, float wa, float wb, Vector3 col, float k)
        {
            if (k <= 0.01f || n >= Most) return; var p = Px(a); var q = Px(b); var d = new Vector2(q.x - p.x, q.y - p.y).normalized; var s = new Vector2(-d.y, d.x) * 0.5f; float h = K(9, 98f); var c = new Vector4(col.x, col.y, col.z, k); Put(0, At(p.x - s.x * wa, p.y - s.y * wa, p.z), h, c, -1f, 0f, 0f, 0f, Vector3.zero); Put(1, At(q.x - s.x * wb, q.y - s.y * wb, q.z), h, c, -1f, 1f, 0f, 0f, Vector3.zero); Put(2, At(q.x + s.x * wb, q.y + s.y * wb, q.z), h, c, 1f, 1f, 0f, 0f, Vector3.zero); Put(3, At(p.x + s.x * wa, p.y + s.y * wa, p.z), h, c, 1f, 0f, 0f, 0f, Vector3.zero); n++;
        }
        /// <summary>A sharp star with four points; it turns slowly.</summary>
        public void Star(Vector3 p, float size, float turn, Vector3 col, Vector3 core, float b) { if (b <= 0.02f) return; var q = Px(p); if (q.z < 0.8f) return; float r = Mathf.Min(64f, fo / q.z * size); if (r < 1.5f) return; Square(11, q, r + Mathf.Min(48f, r * 1.4f), 0.25f, new Vector4(col.x, col.y, col.z, b), r, 0f, core, 1f, -1f, 1f, false, turn); }
        public void Circle(Vector3 p, float r, Vector3 col, float k) { var q = Px(p); if (q.z < 0.4f) return; float x = fo / q.z * r; if (x < 1f) return; Square(10, q, x + 3f, 0.35f, new Vector4(col.x, col.y, col.z, k), x, 2f, Vector3.zero); }
    }
}
