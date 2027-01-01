using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The place of the title screen in the new style (P's yes of Jan 1, Tools/art/concepts/title-screen): one drawing for the whole wood, the moon, and moths that beat their round wings.
    /// Made by Tools/art/title_set.py, one for the phone upright and one for sideways, because the picture stands differently there.
    /// </summary>
    public class TitleSet
    {
        public readonly Transform root, moon; readonly List<Moth> moths = new List<Moth>(); static Material solid, soft, both;
        class Moth { public Transform at, left, right; public Vector3 home; public float turn, beat; }
        // where they fly in the picture: x, y (to the camera), z (up), size, turn, gold
        static readonly float[,] Tall = { { -3.1f, 7f, 5.1f, 0.55f, 14f, 0f }, { 3.3f, 6.5f, 4.6f, 0.62f, -18f, 1f }, { -4.0f, 4f, 7.4f, 0.52f, -22f, 0f }, { 4.2f, 3f, 8.8f, 0.55f, 20f, 0f }, { 1.6f, 9.5f, 1.9f, 0.34f, -12f, 0f }, { -1.9f, 8.8f, 2.5f, 0.36f, 16f, 1f } };
        static readonly float[,] Wide = { { -0.9f, 8f, 2.5f, 0.40f, 14f, 0f }, { -8.6f, 7f, 3.2f, 0.42f, -18f, 1f }, { 7.6f, 7f, 2.3f, 0.42f, 16f, 0f }, { 0.6f, 7f, 6.9f, 0.40f, -20f, 1f } };
        /// <summary>How big the moon is in the file, from edge to edge.</summary>
        public readonly float MoonWide;

        static Material Mat(float src, float dst, float depth, float cull, int queue) { var m = new Material(Resources.Load<Shader>("Realm/TitleSet")) { renderQueue = queue }; m.SetFloat("_Src", src); m.SetFloat("_Dst", dst); m.SetFloat("_Depth", depth); m.SetFloat("_Cull", cull); return m; }
        public TitleSet(bool wide, Transform parent)
        {
            if (solid == null) { solid = Mat(1f, 0f, 1f, 2f, 2000); both = Mat(1f, 0f, 1f, 0f, 2000); soft = Mat(5f, 10f, 0f, 0f, 2900); }
            MoonWide = wide ? 44f : 50f; root = new GameObject(wide ? "Wood, sideways" : "Wood, upright").transform; root.SetParent(parent, false); var parts = new Dictionary<string, Mesh>(); var b = Resources.Load<TextAsset>(wide ? "Realm/TitleSetWide" : "Realm/TitleSetTall").bytes; int p = 0; int Int() { int v = BitConverter.ToInt32(b, p); p += 4; return v; }
            int n = Int(); for (int i = 0; i < n; i++)
            {
                int l = Int(); string name = System.Text.Encoding.ASCII.GetString(b, p, l); p += l; int vs = Int(), ix = Int(); var m = new Mesh { name = name }; m.SetVertexBufferParams(vs, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2)); m.SetVertexBufferData(b, p, 0, vs * 28); p += vs * 28;
                var idx = new int[ix]; Buffer.BlockCopy(b, p, idx, 0, ix * 4); p += ix * 4; m.indexFormat = vs > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16; m.SetIndices(idx, MeshTopology.Triangles, 0, false); m.bounds = new Bounds(Vector3.zero, Vector3.one * 900f); m.UploadMeshData(true); parts[name] = m;
            }
            Transform Piece(Transform under, string name, Material m) { var g = new GameObject(name); g.transform.SetParent(under, false); g.AddComponent<MeshFilter>().sharedMesh = parts[name]; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; return g.transform; }
            Piece(root, "set", solid); moon = Piece(root, "moon", soft);
            var list = wide ? Wide : Tall; for (int i = 0; i < list.GetLength(0); i++) { string kind = list[i, 5] > 0f ? "mothgold" : "mothblue"; var o = new Moth { at = new GameObject("Moth").transform, home = new Vector3(-list[i, 0], list[i, 2], -list[i, 1]), turn = list[i, 4], beat = i * 1.7f }; o.at.SetParent(root, false); o.at.localScale = Vector3.one * list[i, 3]; o.left = Piece(o.at, kind + "left", both); o.right = Piece(o.at, kind + "right", both); Piece(o.at, kind + "body", solid); moths.Add(o); }
        }
        public void Step()
        {
            float t = Time.unscaledTime; foreach (var m in moths) { float b = m.beat; m.at.localPosition = m.home + new Vector3(0.30f * Mathf.Sin(t * 0.5f + b * 2f), 0.22f * Mathf.Sin(t * 0.83f + b) + 0.05f * Mathf.Sin(t * 7f + b), 0f); m.at.localRotation = Quaternion.Euler(0f, 0f, m.turn + 7f * Mathf.Sin(t * 0.7f + b)); float w = 32f + 30f * Mathf.Sin(t * 7f + b); m.left.localRotation = Quaternion.Euler(0f, w, 0f); m.right.localRotation = Quaternion.Euler(0f, -w, 0f); }
        }
    }
}
