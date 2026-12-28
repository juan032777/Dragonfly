using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>Sets and characters of the story movies, made from their files.</summary>
    public static class MovieMesh
    {
        static readonly Dictionary<string, Mesh> made = new Dictionary<string, Mesh>(); static readonly Dictionary<string, Vector4> dec = new Dictionary<string, Vector4>();
        const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds;
        /// <summary>One piece of a set. The corners are whole numbers inside a box; the box (place and size) comes with it.</summary>
        public static Mesh Set(string n, out Vector4 box)
        {
            if (made.TryGetValue(n, out var m) && m != null) { box = dec[n]; return m; } box = Vector4.zero; var raw = MovieFiles.Get("m_" + n); if (raw == null) return null; float s = System.BitConverter.ToSingle(raw, 4); box = new Vector4(System.BitConverter.ToSingle(raw, 8), System.BitConverter.ToSingle(raw, 12), System.BitConverter.ToSingle(raw, 16), s);
            int nv = System.BitConverter.ToInt32(raw, 20), ni = System.BitConverter.ToInt32(raw, 24); m = new Mesh { name = n }; m.SetVertexBufferParams(nv, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.UNorm16, 4), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4));
            m.SetVertexBufferData(raw, 28, 0, nv * 20, 0, Quick); Fill(m, raw, 28 + nv * 20, ni, nv > 65535); m.bounds = new Bounds(Vector3.one * 0.5f, Vector3.one); m.UploadMeshData(true); made[n] = m; dec[n] = box; MovieFiles.Forget("m_" + n); return m;
        }
        public static void Fill(Mesh m, byte[] raw, int at, int ni, bool big) { m.SetIndexBufferParams(ni, big ? IndexFormat.UInt32 : IndexFormat.UInt16); m.SetIndexBufferData(raw, at, 0, ni * (big ? 4 : 2), Quick); m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, ni), Quick); }
        /// <summary>Lets go of the pieces the next movie doesn't use.</summary>
        public static void KeepOnly(HashSet<string> names) { var gone = new List<string>(); foreach (var k in made.Keys) if (!names.Contains("m_" + k)) gone.Add(k); foreach (var k in gone) { if (made[k] != null) Object.Destroy(made[k]); made.Remove(k); } }
    }

    /// <summary>A character: mesh, bones and every clip as the design chat baked them. One drawing for the whole body; the colours are a tiny picture, so skins and glowing sockets are only numbers.</summary>
    public class MovieCast
    {
        public class Clip { public int n; public byte[] how; public Quaternion[][] q; public Vector3[][] p; }
        public string[] names, bones; public Dictionary<string, float[]> looks = new Dictionary<string, float[]>(); public int[] parent; public Matrix4x4[] rest, inv; public Mesh mesh; public Vector4 box; public Dictionary<string, Clip> clips = new Dictionary<string, Clip>();
        static readonly Dictionary<string, MovieCast> made = new Dictionary<string, MovieCast>();
        /// <summary>Which file plays this part: Nyx's family and the little ones up close share her bones.</summary>
        public static string File(string who, string look) => who.EndsWith("inf") ? who : who.StartsWith("flex") ? "flex" : who == "scout" ? "gScout" : who == "nyx" && look != "nyx" && look != "mom" ? "kin" : who;
        public static MovieCast Get(string file) { if (made.TryGetValue(file, out var c) && c.mesh != null) return c; var raw = MovieFiles.Get("c_" + file); if (raw == null) return null; c = new MovieCast(raw, file); made[file] = c; MovieFiles.Forget("c_" + file); return c; }
        public static bool Ready(string file) => made.TryGetValue(file, out var c) && c.mesh != null;
        static string S(BinaryReader r) => System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte()));
        MovieCast(byte[] raw, string file)
        {
            using (var ms = new MemoryStream(raw)) using (var r = new BinaryReader(ms))
            {
                r.ReadBytes(4); names = new string[r.ReadByte()]; for (int i = 0; i < names.Length; i++) names[i] = S(r); int nl = r.ReadByte(); for (int k = 0; k < nl; k++) { string n = S(r); var t = new float[names.Length * 7]; for (int i = 0; i < t.Length; i++) t[i] = r.ReadSingle(); looks[n] = t; }
                int nb = r.ReadByte(); bones = new string[nb]; parent = new int[nb]; rest = new Matrix4x4[nb]; inv = new Matrix4x4[nb]; for (int i = 0; i < nb; i++) { bones[i] = S(r); parent[i] = r.ReadByte(); if (parent[i] == 255) parent[i] = -1; for (int k = 0; k < 16; k++) rest[i][k] = r.ReadSingle(); inv[i] = rest[i].inverse; }
                float sc = r.ReadSingle(); box = new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), sc); int nv = (int)r.ReadUInt32(), ni = (int)r.ReadUInt32(), at = (int)ms.Position; mesh = new Mesh { name = file };
                mesh.SetVertexBufferParams(nv, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.UNorm16, 4), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4));
                mesh.SetVertexBufferData(raw, at, 0, nv * 24, 0, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds); MovieMesh.Fill(mesh, raw, at + nv * 24, ni, false); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2000f); mesh.UploadMeshData(true); ms.Position = at + nv * 24 + ni * 2;
                int nc = r.ReadByte(); for (int c = 0; c < nc; c++)
                {
                    string n = S(r); var k = new Clip { n = r.ReadUInt16(), how = new byte[nb], q = new Quaternion[nb][], p = new Vector3[nb][] }; for (int b = 0; b < nb; b++)
                    {
                        k.how[b] = r.ReadByte(); var q = k.q[b] = new Quaternion[(k.how[b] & 1) != 0 ? k.n : 1]; for (int i = 0; i < q.Length; i++) q[i] = new Quaternion(r.ReadInt16(), r.ReadInt16(), r.ReadInt16(), r.ReadInt16()).normalized; var p = k.p[b] = new Vector3[(k.how[b] & 2) != 0 ? k.n : 1]; for (int i = 0; i < p.Length; i++) p[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    } clips[n] = k;
                }
            }
        }
        /// <summary>Only a mesh with its colours: the extra parts of a level look, on the bones of the body they belong to.</summary>
        public MovieCast(Mesh m, string[] names_, float[] look, Vector4 box_) { mesh = m; names = names_; looks[""] = look; box = box_; bones = new string[0]; }
        public int Bone(string n) => System.Array.IndexOf(bones, n); public int Mat(string n) => System.Array.IndexOf(names, n);
        static readonly HashSet<string> once = new HashSet<string> { "A", "C", "Table", "Grab", "Stir", "SitUp", "Hum", "Shrug", "Jump", "Fall", "Guard", "Promise", "Touch", "Scared", "Brave", "Pull", "Hit", "Infinite", "Inf" };
        readonly Dictionary<string, float[]> strides = new Dictionary<string, float[]>();
        /// <summary>The second of a walking clip that belongs to this much way (metres at size 1): worked out from how far the lower foot moves back in each picture. Pictures at the end where nothing moves don't count.</summary>
        public float WalkTime(string clip, float way)
        {
            if (!strides.TryGetValue(clip, out var sum))
            {
                int fp = Bone("foot_p"), fn = Bone("foot_n"), n = clips[clip].n; var at = new Vector3[n, 2]; for (int i = 0; i < n; i++) for (int k = 0; k < 2; k++) { var m = Matrix4x4.identity; for (int b = k == 0 ? fp : fn; b >= 0; b = parent[b]) { Local(clip, (i + 0.001f) / 24f, b, out var q, out var p); m = Matrix4x4.TRS(p, q, Vector3.one) * m; } at[i, k] = m.GetColumn(3); }
                int used = n; while (used > 2 && (at[used - 1, 0] - at[0, 0]).sqrMagnitude < 1e-5f && (at[used - 1, 1] - at[0, 1]).sqrMagnitude < 1e-5f) used--; sum = new float[used + 1]; for (int i = 0; i < used; i++) { int j = (i + 1) % used, k = at[i, 0].y < at[i, 1].y ? 0 : 1; sum[i + 1] = sum[i] + Mathf.Clamp(at[i, k].z - at[j, k].z, 0.02f, 0.09f); } strides[clip] = sum;
            }
            int last = sum.Length - 1; float d = Mathf.Repeat(way, sum[last]); int a = 0; while (a < last - 1 && sum[a + 1] <= d) a++; return (a + Mathf.InverseLerp(sum[a], sum[a + 1], d)) / 24f;
        }
        /// <summary>Where a bone is in a clip at this second, inside its parent.</summary>
        public void Local(string clip, float t, int b, out Quaternion q, out Vector3 p)
        {
            if (!clips.TryGetValue(clip, out var c)) { q = Quaternion.identity; p = Vector3.zero; return; } float f = t * 24f; int i = Mathf.Clamp((int)f, 0, c.n - 1), j = i + 1 < c.n ? i + 1 : once.Contains(clip) ? i : 0; float k = Mathf.Clamp01(f - i); var a = c.q[b]; var o = c.p[b]; q = a.Length == 1 ? a[0] : Quaternion.Lerp(a[i], a[j], k); p = o.Length == 1 ? o[0] : Vector3.LerpUnclamped(o[i], o[j], k);
        }
    }

    /// <summary>One character on the set.</summary>
    public class MovieActor
    {
        public readonly MovieCast cast; public readonly string look; readonly GameObject go; readonly MeshRenderer view; readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); readonly Matrix4x4[] skin = new Matrix4x4[26]; public readonly Matrix4x4[] world; readonly Texture2D pal; readonly Color[] cells; readonly float[] basis, now; public Matrix4x4 at; bool dirty = true;
        /// <summary>His body walks one way, his head and chest look this many degrees to the side.</summary>
        public float Glance;
        static readonly int Bones = Shader.PropertyToID("_Bones"), EggW = Shader.PropertyToID("_EggW"), EggI = Shader.PropertyToID("_EggI");
        public bool Shown { get => go.activeSelf; set { if (go.activeSelf != value) go.SetActive(value); } }
        public MovieActor(Transform parent, MovieCast c, string look_, bool hero, Shader shader)
        {
            cast = c; look = look_; go = new GameObject(c.mesh.name); go.transform.SetParent(parent, false); go.layer = MoviePlayer.Layer; go.AddComponent<MeshFilter>().sharedMesh = c.mesh; view = go.AddComponent<MeshRenderer>(); view.sharedMaterial = new Material(shader); view.shadowCastingMode = ShadowCastingMode.Off; view.receiveShadows = false; world = new Matrix4x4[c.bones.Length];
            int n = c.names.Length; pal = new Texture2D(n, 2, TextureFormat.RGBAHalf, false, true) { filterMode = FilterMode.Point }; cells = new Color[n * 2]; basis = (float[])(c.looks.TryGetValue(look, out var t) ? t : First(c)).Clone(); now = new float[basis.Length];
            if (hero) for (int i = 0; i < n; i++) if (Outfits.Look((c.mesh.name.StartsWith("flex") ? "Flex_" : "Nyx_") + c.names[i], c.mesh.name.StartsWith("flex"), out var col, out var glow))
                    { var l = col.linear; float was = Mathf.Max(basis[i * 7 + 3], basis[i * 7 + 4], basis[i * 7 + 5]); for (int k = 0; k < 3; k++) { basis[i * 7 + k] = l[k]; if (was > 0.001f) basis[i * 7 + 3 + k] = l[k] / Mathf.Max(0.05f, l.maxColorComponent) * was; } }
            if (hero) { bool fx = c.mesh.name.StartsWith("flex"); var e = LevelLooks.ForFilm(LevelLooks.Parts(fx), c, fx); if (e != null) { var g = new GameObject("Level look"); g.transform.SetParent(go.transform, false); g.layer = go.layer; g.AddComponent<MeshFilter>().sharedMesh = e.mesh; extra = g.AddComponent<MeshRenderer>(); extra.sharedMaterial = new Material(shader); extra.shadowCastingMode = ShadowCastingMode.Off; extra.receiveShadows = false; extraBox = e.box; int w = e.names.Length; var l = e.looks[""]; var px = new Color[w * 2]; for (int i = 0; i < w; i++) { px[i] = new Color(l[i * 7], l[i * 7 + 1], l[i * 7 + 2], l[i * 7 + 6]); px[w + i] = new Color(l[i * 7 + 3], l[i * 7 + 4], l[i * 7 + 5], 1f); } var q = new Texture2D(w, 2, TextureFormat.RGBAHalf, false, true) { filterMode = FilterMode.Point }; q.SetPixels(px); q.Apply(false); extra.sharedMaterial.SetTexture("_Pal", q); } }
            System.Array.Copy(basis, now, now.Length); view.sharedMaterial.SetTexture("_Pal", pal); block.SetFloat("_Skin", 1f); block.SetVector("_Dec", c.box);
        }
        readonly MeshRenderer extra; readonly Vector4 extraBox;
        /// <summary>The extra parts of a level look: gone once her shell breaks and she is gold.</summary>
        public bool Extra { set { if (extra != null && extra.enabled != value) extra.enabled = value; } }
        static float[] First(MovieCast c) { foreach (var v in c.looks.Values) return v; return null; }
        public Renderer View => view; public void Set(string what, float v) => block.SetFloat(what, v); public void Set(string what, Vector4 v) => block.SetVector(what, v);
        public void Plain() { System.Array.Copy(basis, now, now.Length); dirty = true; }
        public void Mix(string other, float k) { if (cast.looks.TryGetValue(other, out var o)) { for (int i = 0; i < now.Length; i++) now[i] = Mathf.Lerp(basis[i], o[i], k); dirty = true; } }
        /// <summary>Colour, own light and shine of one part, as the film had them. On a hero with another skin only the change counts.</summary>
        public void Paint(string part, float[] v, bool own) { int m = cast.Mat(part); if (m < 0) return; var d = First(cast); if (cast.looks.TryGetValue(look, out var q)) d = q; for (int k = 0; k < 7; k++) now[m * 7 + k] = own || d[m * 7 + k] < 1e-4f ? v[k] : basis[m * 7 + k] * v[k] / d[m * 7 + k]; dirty = true; }
        public void Glow(string part, float times) { int m = cast.Mat(part); if (m < 0) return; for (int k = 0; k < 3; k++) { now[m * 7 + 3 + k] = basis[m * 7 + 3 + k] * times; now[m * 7 + k] = basis[m * 7 + k] * (0.25f + 0.75f * Mathf.Min(1, times)); } dirty = true; }
        public void Pose(Matrix4x4 place, string a, float ta, string b = null, float tb = 0f, float w = 1f, float[] baby = null)
        {
            at = place; view.bounds = new Bounds(place.MultiplyPoint3x4((Vector3)cast.box + Vector3.one * cast.box.w * 0.5f), Vector3.one * (cast.box.w * 2.2f * place.lossyScale.x)); var c = cast; int n = c.bones.Length; for (int i = 0; i < n; i++)
            {
                c.Local(a, ta, i, out var q, out var p); if (b != null && w < 0.999f) { c.Local(b, tb, i, out var q2, out var p2); q = Quaternion.Slerp(q2, q, w); p = Vector3.Lerp(p2, p, w); }
                float s = 1f; if (baby != null) { string bn = c.bones[i]; s = bn == "head" ? baby[0] : bn == "tail1" ? baby[3] : bn.StartsWith("wing") ? baby[2] : 1f; }
                var m = Matrix4x4.TRS(p, q, Vector3.one * s); world[i] = (c.parent[i] < 0 ? place : world[c.parent[i]]) * m; if (Glance != 0f && (c.bones[i] == "chest" || c.bones[i] == "head")) { Vector3 o = world[i].GetColumn(3); world[i] = Matrix4x4.Translate(o) * Matrix4x4.Rotate(Quaternion.AngleAxis(Glance * 0.45f, Vector3.up)) * Matrix4x4.Translate(-o) * world[i]; } skin[i] = world[i] * c.inv[i];
            }
            block.SetMatrixArray(Bones, skin);
        }
        /// <summary>Only the part that shows through the hole of the egg.</summary>
        public void InEgg(Matrix4x4 egg, float wide) { block.SetFloat(EggW, wide); if (wide > 0) { block.SetMatrix(EggI, egg.inverse); block.SetVector("_EggC", MovieEgg.Middle); block.SetVector("_EggD", MovieEgg.ToHole); } }
        public Vector3 On(string bone, Vector3 restPoint) { int b = cast.Bone(bone); return world[b].MultiplyPoint3x4(cast.inv[b].MultiplyPoint3x4(restPoint)); }
        public void Done()
        {
            if (dirty) { int n = cast.names.Length; for (int i = 0; i < n; i++) { cells[i] = new Color(now[i * 7], now[i * 7 + 1], now[i * 7 + 2], now[i * 7 + 6]); cells[n + i] = new Color(now[i * 7 + 3], now[i * 7 + 4], now[i * 7 + 5], 1); } pal.SetPixels(cells); pal.Apply(false); dirty = false; }
            view.SetPropertyBlock(block); if (extra != null && extra.enabled) { extra.bounds = view.bounds; block.SetVector("_Dec", extraBox); extra.SetPropertyBlock(block); block.SetVector("_Dec", cast.box); }
        }
    }
}
