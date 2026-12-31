using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// What Flex and Nyx wear inside a level (claude/level-2-final-plan.md, "Level looks"). A look has a name and three files in Resources/Looks, written by unity/Tools/art/skin_&lt;name&gt;.py:
    /// &lt;Name&gt;_Look.json (new colours for the materials they already have), Nyx&lt;Name&gt;.fbx and Flex&lt;Name&gt;.fbx (only the extra parts, on the same bones). A new level needs nothing but its files.
    /// The extra parts hang on the rig that is already there, as one drawing each with a tiny palette. Looks only: weapon and shield of the player's own skin keep working.
    /// </summary>
    public static class LevelLooks
    {
        /// <summary>Every look there is, one for each level. Beating the last boss of the game will put them all in Cosmetics.levelLooks, as skins for the Outfits pocket.</summary>
        public static readonly string[] All = { "Mossy", "Glowshroom" };

        [System.Serializable] public class Paint { public string material, color; public float glow, alpha, metal; public bool pulse; }
        [System.Serializable] class Table { public Paint[] Nyx, Flex, parts; }
        class Look { public Table t; public Material mat; public Extra nyx, flex; public Texture2D[] pal; }
        /// <summary>The extra parts of one of them: for the game, and (made when needed) for the scene in which Nyx turns gold.</summary>
        public class Extra { public string[] bones; public Mesh mesh; public Material mat; public Vector3[] at, turn; public int[] bone, colour, corners; public float unit; public Movies.MovieCast film; public float[] cells; }

        /// <summary>The game's sun is brighter than the design pictures': this much darker, the looks come out as P approved them.</summary>
        const float Dim = 0.74f;
        static readonly Dictionary<string, Look> looks = new Dictionary<string, Look>(); static string nyxWears = "", flexWears = "";
        /// <summary>The name of the level look this one wears right now, or "" for the player's own skin.</summary>
        public static string Now(bool flex) { string s = GameState.Data.settings.ownLooks ? "" : flex ? flexWears : nyxWears; return s == "" && !flex && GameState.Data.cosmetics.nyxSkin == "littleecho" ? "LittleEcho" : s; }
        /// <summary>How bright the glowing parts are right now (1 = as painted): in level 2 they follow Nyx's tune.</summary>
        public static void Pulse(float k) { if (looks.TryGetValue("Glowshroom", out var l) && l != null && l.mat != null) l.mat.SetColor("_EmissionColor", new Color(k, k, k)); }
        public static bool Wears(string name) => nyxWears == name && flexWears == name;
        /// <summary>Both change; "" = back to their own skins.</summary>
        public static void Wear(string name) => Wear(name, name);
        /// <summary>In level 2 Flex changes earlier than Nyx.</summary>
        public static void Wear(string flex, string nyx) { if (flexWears == flex && nyxWears == nyx) return; flexWears = flex; nyxWears = nyx; Outfits.DressAll(); }

        static Look Get(string name)
        {
            if (string.IsNullOrEmpty(name)) return null; if (looks.TryGetValue(name, out var l) && (l == null || l.mat != null)) return l; var raw = Resources.Load<TextAsset>("Looks/" + name + "_Look"); if (raw == null) { Debug.LogWarning("[Looks] no files for " + name); looks[name] = null; return null; } l = new Look { t = JsonUtility.FromJson<Table>(raw.text) }; looks[name] = l; int n = Mathf.Max(1, l.t.parts.Length);
            var c = new Texture2D(n, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = name + " colours" }; var e = new Texture2D(n, 1, TextureFormat.RGBAHalf, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = name + " light" }; for (int i = 0; i < l.t.parts.Length; i++) { var q = Outfits.Hex(l.t.parts[i].color); c.SetPixel(i, 0, q); e.SetPixel(i, 0, q * l.t.parts[i].glow); } c.Apply(false); e.Apply(false); l.pal = new[] { c, e };
            l.mat = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")) { name = name + " parts" }; var dim = new Color(Dim, Dim, Dim); l.mat.SetColor("_BaseColor", dim); l.mat.color = dim; l.mat.SetTexture("_BaseMap", c); l.mat.SetTexture("_EmissionMap", e); l.mat.SetColor("_EmissionColor", Color.white); l.mat.EnableKeyword("_EMISSION"); l.mat.SetFloat("_Smoothness", 0.2f); l.mat.SetFloat("_Metallic", 0f); return l;
        }
        /// <summary>The colour this part gets from the level look, or false when there is none.</summary>
        public static bool Colour(string part, bool flex, out Color c, out float glow, out float metal)
        {
            c = Color.white; glow = metal = 0f; var l = Get(Now(flex)); var t = l == null ? null : flex ? l.t.Flex : l.t.Nyx; if (t == null) return false; foreach (var p in t) if (p.material == part) { c = Outfits.Hex(p.color); if (p.glow < 0.2f) { c.r *= Dim; c.g *= Dim; c.b *= Dim; } glow = p.glow; metal = p.metal; return true; } return false;
        }

        /// <summary>The extra parts for the look this one wears, or null.</summary>
        public static Extra Parts(bool flex)
        {
            var l = Get(Now(flex)); if (l == null) return null; ref Extra x = ref (flex ? ref l.flex : ref l.nyx); if (x != null) return x.mesh == null ? null : x; x = new Extra { mat = l.mat }; var go = Resources.Load<GameObject>("Looks/" + (flex ? "Flex" : "Nyx") + Now(flex)); var sk = go != null ? go.GetComponentInChildren<SkinnedMeshRenderer>() : null; if (sk == null || sk.sharedMesh == null) return null;
            // one mesh with one material: every corner of a triangle by itself, its colour picked by the uv
            var m = sk.sharedMesh; if (!m.isReadable) { Debug.LogWarning("[Looks] " + m.name + " can't be read"); return null; } Vector3[] v = m.vertices, nr = m.normals; var w = m.boneWeights; var mats = sk.sharedMaterials; var P = new List<Vector3>(); var N = new List<Vector3>(); var U = new List<Vector2>(); var W = new List<BoneWeight>(); var ix = new List<int>(); var C = new List<int>(); int many = l.t.parts.Length;
            for (int s = 0; s < m.subMeshCount; s++) { string n = mats[Mathf.Min(s, mats.Length - 1)] != null ? mats[Mathf.Min(s, mats.Length - 1)].name.Split(' ')[0] : ""; int k = 0; for (int i = 0; i < many; i++) if (l.t.parts[i].material == n) k = i; foreach (int i in m.GetTriangles(s)) { ix.Add(P.Count); P.Add(v[i]); N.Add(nr[i]); U.Add(new Vector2((k + 0.5f) / many, 0.5f)); W.Add(w[i]); C.Add(k); } }
            x.mesh = new Mesh { name = m.name + " (one)" }; x.mesh.SetVertices(P); x.mesh.SetNormals(N); x.mesh.SetUVs(0, U); x.mesh.boneWeights = W.ToArray(); x.mesh.bindposes = m.bindposes; x.mesh.SetTriangles(ix, 0); x.mesh.RecalculateBounds(); x.bones = System.Array.ConvertAll(sk.bones, b => b != null ? b.name : "");
            // the same corners standing in the model's own space, for the film
            var to = new Matrix4x4[sk.bones.Length]; for (int i = 0; i < to.Length; i++) to[i] = sk.bones[i] == null ? Matrix4x4.identity : go.transform.worldToLocalMatrix * sk.bones[i].localToWorldMatrix * m.bindposes[i]; x.at = new Vector3[P.Count]; x.turn = new Vector3[P.Count]; x.bone = new int[P.Count]; x.colour = C.ToArray(); x.corners = ix.ToArray(); for (int i = 0; i < P.Count; i++) { int b = x.bone[i] = W[i].boneIndex0; x.at[i] = to[b].MultiplyPoint3x4(P[i]); x.turn[i] = to[b].MultiplyVector(N[i]).normalized; }
            int h = System.Array.IndexOf(x.bones, "head"), o = System.Array.IndexOf(x.bones, flex ? "hips" : "thorax"); x.unit = h >= 0 && o >= 0 ? Vector3.Distance(to[h].MultiplyPoint3x4(m.bindposes[h].inverse.GetColumn(3)), to[o].MultiplyPoint3x4(m.bindposes[o].inverse.GetColumn(3))) : 1f;
            x.cells = new float[many * 7]; for (int i = 0; i < many; i++) { var q = Outfits.Hex(l.t.parts[i].color).linear; for (int k = 0; k < 3; k++) { x.cells[i * 7 + k] = q[k]; x.cells[i * 7 + 3 + k] = q[k] * l.t.parts[i].glow; } x.cells[i * 7 + 6] = 0.2f; } return x;
        }

        /// <summary>The same parts as the films want them: whole numbers in a box, with the numbers of the film's own bones.</summary>
        public static Movies.MovieCast ForFilm(Extra x, Movies.MovieCast body, bool flex)
        {
            if (x == null) return null; if (x.film != null && x.film.mesh != null) return x.film; int h = body.Bone("head"), o = body.Bone(flex ? "hips" : "thorax"); if (h < 0 || o < 0) return null; float k = Vector3.Distance(body.rest[h].GetColumn(3), body.rest[o].GetColumn(3)) / Mathf.Max(1e-5f, x.unit); int n = x.at.Length, many = x.cells.Length / 7; Vector3 lo = Vector3.one * 1e9f, hi = -lo; foreach (var p in x.at) { lo = Vector3.Min(lo, p * k); hi = Vector3.Max(hi, p * k); } float s = Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z));
            // numbers 10 to 14 are the eyes of the film's Nyx, which its shell leaves alone; from 22 on her sparks, which it hides
            int Cell(int c) => c < 10 ? c : c + 5; var names = new string[Cell(many - 1) + 1]; var t = new float[names.Length * 7]; for (int i = 0; i < names.Length; i++) names[i] = "extra" + i; for (int i = 0; i < many; i++) System.Array.Copy(x.cells, i * 7, t, Cell(i) * 7, 7); var map = System.Array.ConvertAll(x.bones, b => (byte)Mathf.Max(0, body.Bone(b)));
            var raw = new byte[n * 24]; for (int i = 0; i < n; i++) { int a = i * 24; var p = (x.at[i] * k - lo) / s; void U16(int at, float q) { int z = Mathf.Clamp(Mathf.RoundToInt(q * 65535f), 0, 65535); raw[at] = (byte)z; raw[at + 1] = (byte)(z >> 8); } U16(a, p.x); U16(a + 2, p.y); U16(a + 4, p.z); for (int q = 0; q < 3; q++) raw[a + 8 + q] = (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(x.turn[i][q], -1f, 1f) * 127f); raw[a + 12] = (byte)Cell(x.colour[i]); raw[a + 16] = 255; raw[a + 20] = map[x.bone[i]]; }
            var m = new Mesh { name = "extra" }; m.SetVertexBufferParams(n, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.UNorm16, 4), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4)); m.SetVertexBufferData(raw, 0, 0, raw.Length); m.SetTriangles(x.corners, 0, false); m.bounds = new Bounds(Vector3.zero, Vector3.one * 2000f);
            return x.film = new Movies.MovieCast(m, names, t, new Vector4(lo.x, lo.y, lo.z, s));
        }
    }
}
