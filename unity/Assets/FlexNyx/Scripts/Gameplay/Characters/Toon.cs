using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// The cartoon look (P, Dec 31): two flat tones instead of soft light, and a dark line round the characters and the things you can touch. Off until P has seen the pictures.
    /// Flex and Nyx get flat copies of their materials and one extra part in their mesh, the line; props get the line as a second material. Shaders: Resources/Realm/RealmToon, RealmInk; the realm's own shaders read _Toon.
    /// </summary>
    public static class Toon
    {
        public static bool On { get; private set; }
        static readonly Dictionary<Material, Material> flat = new Dictionary<Material, Material>(); static readonly Dictionary<Mesh, Mesh> lined = new Dictionary<Mesh, Mesh>(); static readonly HashSet<Mesh> done = new HashSet<Mesh>(); static readonly Dictionary<Renderer, Material[]> inked = new Dictionary<Renderer, Material[]>(); static readonly Material[] inks = new Material[3];
        // painted on the face, thin trims and see-through things: no line of their own
        static readonly string[] NoLine = { "white", "iris", "pupil", "eyeo", "lip", "skinsh", "ink", "gem", "glow", "water", "wing", "vein", "gold", "tongue", "mark", "beetle" };
        /// <summary>No line of their own: plants, ground, water, sky.</summary>
        public static readonly string[] Bare = { "=Sand", "Palm", "Jungle", "Bush", "Leaf", "Grass", "Fern", "=Sea", "=Water", "=Sky", "Land", "Door light", "Moth", "Shells", "CastleNear", "CastleCrack", "CrabCave", "CrabTide", "ShellGroove", "SeaFloor", "SeaStorm", "SeaKelp", "Leviathan", "Siren", "GlassCrack", "Lamps", "Cracks in the door", "Dark way", "Water", "Into the cave", "BogTree", "ReedWall", "BogLily", "Lines on the water", "River", "Foam line", "Deep water", "Hill", "Calm sea" };
        // 0 Flex and Nyx, 1 big things, 2 small things: the smaller, the finer (P, Dec 31: much thinner, and thinner still on small or far away things)
        static Material Ink(int k) { ref Material m = ref inks[k]; if (m == null) { m = new Material(Resources.Load<Shader>("Realm/RealmInk")) { name = "Line " + k }; m.SetFloat("_ByNormal", k > 0 ? 1f : 0f); m.SetFloat("_Side", k > 0 ? 0f : 1f); m.SetFloat("_Wide", k == 0 ? 0.00075f : k == 1 ? 0.0008f : 0.0005f); } return m; }

        public static void Set(bool on)
        {
            if (On == on) return; On = on; Shader.SetGlobalFloat("_Toon", on ? 1f : 0f); Outfits.DressAll(); if (on) return; foreach (var k in inked) if (k.Key != null) k.Key.sharedMaterials = k.Value; inked.Clear();
        }

        static Material Flat(Material m)
        {
            if (m == null || m.renderQueue >= 3000 || !m.shader.name.EndsWith("/Lit")) return m; if (flat.TryGetValue(m, out var t) && t != null) return t;
            t = new Material(Resources.Load<Shader>("Realm/RealmToon")) { name = m.name }; t.SetColor("_BaseColor", m.GetColor("_BaseColor")); t.SetColor("_EmissionColor", m.IsKeywordEnabled("_EMISSION") ? m.GetColor("_EmissionColor") : Color.black); bool skin = m.name.Contains("skin"); t.SetFloat("_Cut", skin ? -0.25f : 0.12f); t.SetFloat("_Shine", skin || m.name.Contains("pants") || m.name.Contains("suit") || m.name.Contains("ink") ? 0f : 1f); return flat[m] = t;
        }
        /// <summary>The materials this character draws with in the cartoon look.</summary>
        public static Material[] Dress(Renderer r, Material[] was)
        {
            int n = was.Length; bool line = r is SkinnedMeshRenderer sk && Line(sk, was); var ms = new Material[line ? n + 1 : n]; for (int i = 0; i < n; i++) ms[i] = Flat(was[i]); if (line) ms[n] = Ink(0); return ms;
        }
        /// <summary>Puts one more part in the mesh: every solid triangle again, for the line. Which way the line goes from each corner (the middle of all its faces) sits in the tangent, so it moves with the bones.</summary>
        static bool Line(SkinnedMeshRenderer r, Material[] mats)
        {
            var m = r.sharedMesh; if (m == null) return false; if (done.Contains(m)) return true; if (lined.TryGetValue(m, out var made) && made != null) { r.sharedMesh = made; return true; }
            if (!m.isReadable || m.subMeshCount != mats.Length) { Debug.LogWarning($"[Toon] no line for {m.name}: readable {m.isReadable}, parts {m.subMeshCount}, materials {mats.Length}"); return false; }
            var c = Object.Instantiate(m); c.name = m.name; Vector3[] v = m.vertices, nr = m.normals; var sum = new Dictionary<Vector3Int, Vector3>(); float size = 20000f / Mathf.Max(1e-6f, m.bounds.size.magnitude); Vector3Int K(Vector3 p) => new Vector3Int(Mathf.RoundToInt(p.x * size), Mathf.RoundToInt(p.y * size), Mathf.RoundToInt(p.z * size));
            for (int i = 0; i < v.Length; i++) { var k = K(v[i]); sum.TryGetValue(k, out var a); sum[k] = a + nr[i]; } var tan = new Vector4[v.Length]; for (int i = 0; i < v.Length; i++) { var d = sum[K(v[i])]; d = d.sqrMagnitude < 1e-6f ? nr[i] : d.normalized; tan[i] = new Vector4(d.x, d.y, d.z, 1f); } c.tangents = tan;
            var ix = new List<int>(); for (int s = 0; s < m.subMeshCount; s++) { string n = mats[s] != null ? mats[s].name : ""; bool no = mats[s] == null || mats[s].renderQueue >= 3000; foreach (var q in NoLine) if (n.Contains("_" + q)) no = true; if (!no) ix.AddRange(m.GetTriangles(s)); }
            c.subMeshCount = m.subMeshCount + 1; c.SetTriangles(ix, m.subMeshCount, false); c.bounds = m.bounds; lined[m] = c; done.Add(c); r.sharedMesh = c; return true;
        }

        /// <summary>Somebody with bones and several materials (the Greys): the same line as Flex and Nyx.</summary>
        public static void InkBody(Renderer r) { if (inked.ContainsKey(r) || !(r is SkinnedMeshRenderer)) return; var ms = r.sharedMaterials; inked[r] = ms; r.sharedMaterials = Dress(r, ms); }

        /// <summary>A line round everything solid under here, but not round plants, ground, water and sky.</summary>
        public static int InkAll(Transform root, string[] without)
        {
            int n = 0; foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (inked.ContainsKey(r) || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue; var ms = r.sharedMaterials; if (ms.Length != 1 || ms[0] == null || !(ms[0].shader.name.EndsWith("RealmLit") || ms[0].shader.name.EndsWith("RealmSuit"))) continue;
                bool no = false; for (var t = r.transform; t != null && t != root && !no; t = t.parent) foreach (var w in without) if (w[0] == '=' ? t.name == w.Substring(1) : t.name.Contains(w)) { no = true; break; } if (no) continue; inked[r] = ms; r.sharedMaterials = new[] { ms[0], Ink(r.bounds.size.magnitude > 1.6f ? 1 : 2) }; n++;
            } return n;
        }
    }
}
