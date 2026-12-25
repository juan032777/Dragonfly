using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// The one look of a Heartglow, for the whole game (P, Dec 24, 2026; claude/heartglow-look.md): a glowing glass ball with a dark heart beating inside and eight slowly turning rays. Never a crystal.
    /// 0 Earth green, 1 Fire orange, 2 Water blue, 3 Wind white, 4 Space violet.
    /// </summary>
    public class Heartglow : MonoBehaviour
    {
        public static readonly string[] Light_ = { "#dcffc8", "#ffe9a8", "#d4fbff", "#ffffff", "#f8dcff" }, Main_ = { "#6fee5c", "#ff8a2c", "#3cc8ff", "#b9e4ff", "#c07aff" }, Heart_ = { "#176b22", "#93260a", "#123c94", "#454ca6", "#472a9e" };
        public static Color Main(int kind) => Outfits.Hex(Main_[Mathf.Clamp(kind, 0, 4)]);
        public static Vector3 MainLinear(int kind) { var c = Main(kind); return new Vector3(Mathf.GammaToLinearSpace(c.r), Mathf.GammaToLinearSpace(c.g), Mathf.GammaToLinearSpace(c.b)); }
        static Material look; static Mesh quad;
        public static Mesh Quad { get { if (quad == null) quad = new Mesh { name = "Heartglow", vertices = new[] { new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0) }, triangles = new[] { 0, 2, 1, 0, 3, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one * 9f), hideFlags = HideFlags.HideAndDontSave }; return quad; } }
        /// <summary>The material all balls share; it carries the shape of the heart.</summary>
        public static Material Look { get { if (look == null) { look = new Material(Resources.Load<Shader>("Movies/Heartglow")) { hideFlags = HideFlags.HideAndDontSave }; look.SetTexture("_Heart", Shape()); } return look; } }
        static Texture2D Shape()
        {
            const int N = 96, A = 720; var R = new float[A]; for (int i = 0; i < 4000; i++) { float t = i / 4000f * Mathf.PI * 2f, x = 16f * Mathf.Pow(Mathf.Sin(t), 3f) * 1.02f / 17f, y = (13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t) + 2.2f) / 17f - 0.1f; int k = Mathf.Clamp((int)((Mathf.Atan2(y, x) / Mathf.PI + 1f) * A / 2f), 0, A - 1); R[k] = Mathf.Max(R[k], Mathf.Sqrt(x * x + y * y)); }
            for (int p = 0; p < 2; p++) for (int i = 0; i < A; i++) if (R[i] <= 0f) R[i] = R[(i + A - 1) % A]; for (int p = 0; p < 6; p++) { var q = (float[])R.Clone(); for (int i = 0; i < A; i++) R[i] = 0.2f * (q[(i + A - 6) % A] + q[(i + A - 3) % A] + q[i] + q[(i + 3) % A] + q[(i + 6) % A]); }     // the notch goes a little round
            var tex = new Texture2D(N, N, TextureFormat.RFloat, false, true) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; if (!SystemInfo.SupportsTextureFormat(TextureFormat.RFloat) || Application.platform == RuntimePlatform.WebGLPlayer) tex = new Texture2D(N, N, TextureFormat.RHalf, false, true) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float u = ((x + 0.5f) / N - 0.5f) * 1.6f / 0.57f, v = ((y + 0.5f) / N - 0.5f) * 1.6f / 0.57f - 0.1f, at = (Mathf.Atan2(v, u) / Mathf.PI + 1f) * A / 2f; int i = (int)at % A; float r = Mathf.Lerp(R[i], R[(i + 1) % A], at - (int)at); tex.SetPixel(x, y, new Color(Mathf.Min(1f, Mathf.Sqrt(u * u + v * v) / r * 0.5f), 0f, 0f, 1f)); }
            tex.Apply(); return tex;
        }
        static readonly int Kind = Shader.PropertyToID("_Kind"), Lt = Shader.PropertyToID("_Lt"), Md = Shader.PropertyToID("_Md"), Dk = Shader.PropertyToID("_Dk"), Alive = Shader.PropertyToID("_Alive"), Rays = Shader.PropertyToID("_Rays"), Beat_ = Shader.PropertyToID("_Beat"), Pull = Shader.PropertyToID("_Pull");
        public static void Dress(MaterialPropertyBlock b, int kind, float alive = 1f, float rays = 1f, float beat = -1f) { kind = Mathf.Clamp(kind, 0, 4); b.SetFloat(Kind, kind); b.SetColor(Lt, Outfits.Hex(Light_[kind])); b.SetColor(Md, Outfits.Hex(Main_[kind])); b.SetColor(Dk, Outfits.Hex(Heart_[kind])); b.SetFloat(Alive, alive); b.SetFloat(Rays, rays); b.SetFloat(Beat_, beat); }
        /// <summary>Two beats and a rest, every second and a half.</summary>
        public static float Beat(float t, float per = 1.5f) { float u = Mathf.Repeat(t, per) / per, a = (u - 0.10f) / 0.055f, b = (u - 0.27f) / 0.06f; return Mathf.Min(1f, Mathf.Exp(-a * a) + 0.65f * Mathf.Exp(-b * b)); }

        // ---------------------------------------------------------------- one ball standing in a level

        MeshRenderer view; MaterialPropertyBlock block; int kind; float alive = 1f, rays = 1f, pull;
        /// <summary>Puts a Heartglow here: size is the radius of the glass ball in metres.</summary>
        public static Heartglow Make(Transform parent, Vector3 at, float radius, int kind, float alive = 1f, float rays = 1f, float pull = 0f)
        {
            var g = new GameObject("Heartglow"); g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = Vector3.one * radius; g.AddComponent<MeshFilter>().sharedMesh = Quad; var h = g.AddComponent<Heartglow>(); h.view = g.AddComponent<MeshRenderer>(); h.view.sharedMaterial = Look; h.view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; h.view.receiveShadows = false; h.kind = kind; h.alive = alive; h.rays = rays; h.pull = pull; h.Colour(); return h;
        }
        void Colour() { if (view == null) return; if (block == null) block = new MaterialPropertyBlock(); Dress(block, kind, alive, rays); block.SetFloat(Pull, pull); view.SetPropertyBlock(block); }
        public void Set(float alive_, float rays_ = 1f) { if (Mathf.Abs(alive - alive_) < 0.01f && Mathf.Abs(rays - rays_) < 0.01f) return; alive = alive_; rays = rays_; Colour(); }
        public void Which(int k) { if (k == kind) return; kind = k; Colour(); }

        // ---------------------------------------------------------------- small pictures for menus and icons

        static readonly Texture2D[] icons = new Texture2D[5];
        /// <summary>The same ball as a small still picture, for IMGUI.</summary>
        public static Texture2D Icon(int k) { k = Mathf.Clamp(k, 0, 4); if (icons[k] == null) icons[k] = Resources.Load<Texture2D>("Movies/Heartglow" + k); return icons[k] != null ? icons[k] : Texture2D.whiteTexture; }
    }
}
