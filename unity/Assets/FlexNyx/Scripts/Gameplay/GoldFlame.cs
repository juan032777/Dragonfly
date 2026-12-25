using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// The crisp flame that climbs from Infinite Nyx, as in the film. Each frame her outline is drawn into a small picture as the camera sees her,
    /// a second small picture works out how high the flame is at every place, and a flat card behind her shows it.
    /// </summary>
    public class GoldFlame
    {
        public readonly List<Renderer> body = new List<Renderer>(); public Camera cam; public Vector3 centre; public float metre = 1f, height = 1.02f, lean, strength, behind = 0.5f; public Vector2 size = new Vector2(7.6f, 7.2f); public float clock;
        readonly bool own; readonly Material mat; readonly GameObject card; RenderTexture mask, val; CommandBuffer cb; Mesh tri; bool alive = true;
        static readonly int VP = Shader.PropertyToID("_GfVP"), Rect_ = Shader.PropertyToID("_GfRect"), T = Shader.PropertyToID("_GfT"), C = Shader.PropertyToID("_GfC"), R = Shader.PropertyToID("_GfR"), U = Shader.PropertyToID("_GfU");
        /// <param name="film">In a movie the bodies draw their own outline (second pass "GoldOutline") and colours stay plain light.</param>
        public GoldFlame(Transform parent, bool film, int layer = 0)
        {
            own = film; mat = new Material(Resources.Load<Shader>("Movies/GoldFlame")); mat.SetFloat("_ZT", (float)CompareFunction.LessEqual); mat.renderQueue = 2995; card = new GameObject("Gold flame") { layer = layer }; card.transform.SetParent(parent, false);
            card.AddComponent<MeshFilter>().sharedMesh = new Mesh { name = "Card", vertices = new[] { new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 99999f) }; var r = card.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; card.SetActive(false);
            tri = new Mesh { name = "Whole picture", vertices = new[] { new Vector3(-1, -1, 0), new Vector3(3, -1, 0), new Vector3(-1, 3, 0) }, triangles = new[] { 0, 1, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one * 9999f) }; RenderPipelineManager.beginCameraRendering += Draw;
        }
        public bool On { get => card != null && card.activeSelf; set { if (card != null && card.activeSelf != value) card.SetActive(value); } }
        public void Drop() { alive = false; RenderPipelineManager.beginCameraRendering -= Draw; if (mask != null) mask.Release(); if (val != null) val.Release(); if (card != null) Object.Destroy(card); Object.Destroy(mat); Object.Destroy(tri); }

        void Draw(ScriptableRenderContext ctx, Camera c)
        {
            if (!alive || c != cam || card == null || !card.activeInHierarchy) return;
            if (mask == null) { mask = Small(224); val = Small(320); cb = new CommandBuffer { name = "Gold flame" }; mat.SetTexture("_GfMask", mask); mat.SetTexture("_GfVal", val); }
            var t = c.transform; Vector3 mid = centre + t.up * (height * 0.42f * metre), d = mid - t.position; float z = Vector3.Dot(d, t.forward); bool see = z > 0.8f * metre && strength > 0.01f; float hw = size.x * 0.5f * metre, hh = size.y * 0.5f * metre;
            var P = c.projectionMatrix; float zn = Mathf.Max(0.1f, z); float nx = Vector3.Dot(d, t.right) * P.m00 / zn, ny = Vector3.Dot(d, t.up) * P.m11 / zn, sx = hw * P.m00 / zn, sy = hh * P.m11 / zn; var crop = Matrix4x4.identity; crop.m00 = 1f / sx; crop.m03 = -nx / sx; crop.m11 = 1f / sy; crop.m13 = -ny / sy;
            float back = z + behind * metre, grow = back / zn; Vector3 at = t.position + d * grow; mat.SetVector(C, at); mat.SetVector(R, t.right * (hw * 2f * grow)); mat.SetVector(U, t.up * (hh * 2f * grow)); mat.SetVector(T, new Vector4(clock, see ? strength : 0f, own ? 0f : 1f, 0f)); mat.SetVector(Rect_, new Vector4(size.x, size.y, height, lean)); if (!see) return;
            cb.Clear(); cb.SetGlobalMatrix(VP, GL.GetGPUProjectionMatrix(crop * P, true) * c.worldToCameraMatrix); cb.SetRenderTarget(mask); cb.ClearRenderTarget(false, true, Color.clear);
            foreach (var r in body) { if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue; if (own) cb.DrawRenderer(r, r.sharedMaterial, 0, 2); else { int n = r.sharedMaterials.Length; for (int i = 0; i < n; i++) cb.DrawRenderer(r, mat, i, 0); } }
            cb.SetRenderTarget(val); cb.ClearRenderTarget(false, true, Color.clear); cb.DrawMesh(tri, Matrix4x4.identity, mat, 0, 1); ctx.ExecuteCommandBuffer(cb);
        }
        static RenderTexture Small(int n) { var r = new RenderTexture(n, n, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; r.Create(); return r; }
    }

    /// <summary>The stars that circle Infinite Nyx and the small soft lightning close round her body, by the film's own clock.</summary>
    public static class GoldLights
    {
        static readonly Vector3 Blue = new Vector3(0.069f, 0.392f, 1f), Core = new Vector3(0.75f, 0.9f, 1f), StarC = new Vector3(1f, 0.631f, 0.08f), StarK = new Vector3(1.15f, 1.10f, 0.92f), Warm = new Vector3(1f, 0.578f, 0.095f);
        /// <param name="body">Her place, turn and size: forward is z, up is y, one unit is one of her metres.</param>
        /// <param name="burst">Seconds since the shell burst: the stars shoot out and come home.</param>
        /// <param name="trail">0 to 1: more stars left behind in flight.</param>
        public static void Draw(Movies.MovieFx fx, Matrix4x4 body, float t, float burst, float g, float trail, float size, bool sparks)
        {
            var rnd = new System.Random(1000 + (int)(t * 12f)); float Q() => (float)rnd.NextDouble(); float R(float a, float b) => a + (b - a) * Q(); for (int i = 0; i < 17; i++)
            {
                float a = i / 17f * 6.283f + t * 0.5f, bx = (i % 7) switch { 0 => -2.1f, 1 => -1.5f, 2 => -0.9f, 3 => -0.35f, 4 => 0.2f, 5 => 0.7f, _ => 1f }; var p = body.MultiplyPoint3x4(new Vector3(-Mathf.Cos(a * 2.3f + i) * (0.62f + 0.25f * Q()), 0.25f + Mathf.Sin(a * 2.3f + i) * (0.62f + 0.25f * Q()), bx + R(-0.15f, 0.15f))); if (Q() < 0.28f) continue;
                float z = fx.Depth(p); if (z < 0.6f) continue; float len = R(0.20f, 0.42f) * size, th = R(0f, 6.283f); Vector3 d = (fx.R * Mathf.Cos(th) + fx.U * Mathf.Sin(th)) * len; Bolt(fx, p - d * 0.5f, p + d * 0.5f, rnd, 0.014f * size, 0.20f, 5, R(0.55f, 1f) * g, Core, Blue);
            }
            float con = 1f - S(burst, 0.10f, 1.5f), far = S(burst, 0f, 0.28f) * con, fs = t * 60f; for (int i = 0; i < 15; i++)
            {
                bool more = i >= 9; if (more && con <= 0.02f && trail <= 0f) continue; float ang = fs * (0.020f + i % 9 * 0.003f) * 0.62f + i * 6.283f / 9f + Mathf.Sin(fs * 0.015f + i) * 0.4f, rr = 1.60f + Mathf.Sin(fs * 0.045f + i * 1.2f) * 0.42f + i % 9 * 0.055f + far * 3.2f, fl = 0.62f + 0.38f * Mathf.Sin(fs * 0.10f + i * 2.7f), sz = (0.095f + 0.040f * Mathf.Sin(fs * 0.08f + i * 1.6f)) * (1f + far * 0.7f);
                Vector3 p = new Vector3(-Mathf.Sin(ang) * rr, 0.45f + Mathf.Sin(ang + i * 1.9f) * (0.75f + far * 1.4f), Mathf.Cos(ang) * rr * 1.05f - 0.25f); if (trail > 0f && more) { float c = Mathf.Repeat(t * 1.6f + i * 0.37f, 1f); p = new Vector3(-Mathf.Sin(i * 2.1f) * (0.5f + c * 0.9f), 0.35f + Mathf.Cos(i * 2.9f) * (0.4f + c * 0.7f), -0.8f - c * 5.5f); fl *= (1f - c) * Mathf.Min(1f, c * 6f) * trail; sz *= 1.15f; }
                fx.Star(body.MultiplyPoint3x4(p), sz * 1.9f * size, t * 1.5f + i * 0.7f, StarC, StarK, fl * g);
            }
            if (!sparks) return; rnd = new System.Random(9); for (int i = 0; i < 46; i++) { float a = R(-2.2f, 1.6f), b = R(-1.8f, 1.8f), c = Q(), s = R(0.7f, 1.6f), z = Mathf.Repeat(c + t * s * 0.55f, 1f); var p = body.MultiplyPoint3x4(new Vector3(b, -1.4f + 4.2f * z, a)); fx.Trail(p, p + Vector3.up * (0.05f * s * size), 0.008f * size, Mathf.Sin(z * Mathf.PI) * (0.5f + 0.5f * Mathf.Sin(t * 9f + i)) * 0.7f * g, Warm, Warm, true); }
        }
        public static float S(float x, float a, float b) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
        /// <summary>A jagged line between two places, with a short branch here and there.</summary>
        public static void Bolt(Movies.MovieFx fx, Vector3 a, Vector3 b, System.Random rnd, float wide, float amp, int n, float k, Vector3 core, Vector3 glow, float fork = 0.2f)
        {
            float N() => ((float)rnd.NextDouble() + (float)rnd.NextDouble() + (float)rnd.NextDouble() - 1.5f) * 1.15f; Vector3 d = b - a, was = a; float L = d.magnitude; var s = Vector3.Cross(d, fx.F).normalized; for (int i = 1; i <= n; i++)
            {
                float u = i / (float)n; var p = a + d * u; if (i < n) p += (s * N() + Vector3.Cross(s, d).normalized * (N() * 0.5f)) * (L * amp * Mathf.Sin(Mathf.PI * Mathf.Clamp(u, 0.08f, 0.92f))); fx.Trail(was, p, wide, k, glow, core, true); if (i < n && rnd.NextDouble() < fork) fx.Trail(p, p + d * (0.12f + 0.18f * (float)rnd.NextDouble()) + s * (N() * L * 0.12f), wide * 0.55f, k * 0.6f, glow, core, true); was = p;
            }
        }
    }
}
