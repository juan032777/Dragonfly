using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>How level 4's woods look: night, purple trunks, indigo leaves, flat shapes behind in the mist, a lavender path. Made from the plan in WoodsMap.cs.</summary>
    public partial class RealmLevel
    {
        // Colours of WoodsPalette (Tools/art): path, grass, earth, leaves, thorns.
        const int wPath = 58, wPathLit = 45, wEarth = 57, wDark = 59, wThorn = 5, wTip = 39, wGold = 42;
        static readonly int[] wGrass = { 56, 47, 11 }, wLeaf = { 47, 56, 11, 57 };

        Transform woodsRoot; Material woodsMat, woodMat, heruMat; Transform[] thingViews, lampLights, secretViews, secretLids; readonly List<Transform> nyxMotes = new List<Transform>(); Renderer woodMoon, moonDisc; float[] lidT;

        static Material Suit(string palette, float lift, float shine) { var m = new Material(Resources.Load<Shader>("Realm/RealmSuit")); m.SetTexture("_BaseMap", Raw(palette, 64, 2, TextureFormat.RGBA32)); m.SetFloat("_Lift", lift); m.SetFloat("_Shine", shine); return m; }
        Transform WoodsPiece(string name, Stone_ w, Vector3 at) { var t = Piece(name, w.Bake(name), woodsMat); t.SetParent(woodsRoot, false); t.position = at; return t; }
        Transform InW(string model, Vector3 at, float yaw, float size, Material m) { var g = In(woodsRoot.gameObject, model, at, Quaternion.Euler(0f, yaw, 0f), size, m); return g != null ? g.transform : new GameObject(model).transform; }

        // ---------------------------------------------------------------- small shapes

        static void Out_Tri(Stone_ w, Vector3 a, Vector3 b, Vector3 c, Vector3 from, int col) { if (Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - from) < 0f) { var q = b; b = c; c = q; } w.Tri(a, b, c, col); }
        static readonly Vector3[] Ico = MakeIco(); static readonly int[] IcoT = { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
        static Vector3[] MakeIco() { float g = 1.618034f; var v = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) }; for (int i = 0; i < 12; i++) v[i].Normalize(); return v; }
        /// <summary>A lump of leaves: light on top, dark below.</summary>
        static void Blob(Stone_ w, Vector3 c, Vector3 r, int[] cols) { var p = new Vector3[12]; for (int i = 0; i < 12; i++) p[i] = c + Vector3.Scale(Ico[i], r) * (0.82f + 0.36f * w.R()); for (int i = 0; i < 60; i += 3) { Vector3 a = p[IcoT[i]], b = p[IcoT[i + 1]], d = p[IcoT[i + 2]]; float up = ((a + b + d) / 3f - c).y / r.y; Out_Tri(w, a, b, d, c, up > 0.35f ? cols[0] : up > -0.3f ? cols[1] : cols[Mathf.Min(3, cols.Length - 1)]); } }
        static void Tube(Stone_ w, Vector3 a, Vector3 b, float ra, float rb, int col, int col2, int sides = 6) { Vector3 d = (b - a).normalized, s = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.right : Vector3.up).normalized, u = Vector3.Cross(s, d); Vector3 P(Vector3 c, float r, int i) { float q = i * 2f * Mathf.PI / sides; return c + (s * Mathf.Cos(q) + u * Mathf.Sin(q)) * r; } Vector3 mid = (a + b) * 0.5f; for (int i = 0; i < sides; i++) { int k = i % 2 == 0 ? col : col2; Out_Tri(w, P(a, ra, i), P(a, ra, i + 1), P(b, rb, i), mid, k); if (rb > 0.01f) Out_Tri(w, P(a, ra, i + 1), P(b, rb, i + 1), P(b, rb, i), mid, k); } }
        /// <summary>Thorny vines that loop across the way, high and wide in metres, with pink points.</summary>
        static void Thorns(Stone_ w, float high, float wide, int loops) { for (int k = 0; k < loops; k++) { float deep = Mathf.Lerp(-2.2f, 1.9f, (k + 0.5f) / loops), a0 = w.R() * 6.28f; Vector3 last = Vector3.zero; const int N = 9; for (int i = 0; i <= N; i++) { float u = i / (float)N; var p = new Vector3(deep + 0.55f * Mathf.Sin(a0 + u * 7f), -0.2f + high * (0.16f + 0.84f * u) * (i == 0 ? 0f : 1f), wide * (0.5f + 0.42f * Mathf.Sin(a0 * 2f + u * (5f + k)))); if (i > 0) { Tube(w, last, p, 0.24f - 0.014f * i, 0.226f - 0.014f * i, wThorn, 0, 5); Vector3 o = new Vector3(0.5f + w.R() * 0.5f, w.R() - 0.35f, (w.R() - 0.5f) * 2.2f).normalized; Tube(w, Vector3.Lerp(last, p, 0.5f), Vector3.Lerp(last, p, 0.5f) + o * (0.55f + 0.2f * w.R()), 0.13f, 0f, wTip, 40, 4); } last = p; } } }

        // ---------------------------------------------------------------- building it

        void BuildWoods()
        {
            SideO = WoodsO; woodsRoot = new GameObject("Level 4: the woods").transform; woodsRoot.SetParent(transform, false); var m = new WoodsMap(); woodsMat = Suit("WoodsPalette", 0.16f, 0.08f); woodMat = Suit("WoodPalette", 0.10f, 0.08f); heruMat = Suit("NightPalette", 0.42f, 0.25f); lastFoot = m.last; var r = new System.Random(4); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); float long_ = m.top / 30f + 45f;
            // The ground: a path in the middle, grass beside it, the cut edge with roots.
            foreach (var g in m.grounds)
            {
                if (g.kind == 2) { BoughGround(g); continue; }
                for (float z0 = g.x0 / 30f; z0 < g.x1 / 30f - 0.01f; )
                {
                    float z1 = Mathf.Min(z0 + 36f, g.x1 / 30f); if (g.x1 / 30f - z1 < 4f) z1 = g.x1 / 30f; var w = new Stone_((int)(z0 * 10f) + 7); int n = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 1.6f)); float y = g.h / 30f; float E(int i, float a) { float z = Mathf.Lerp(z0, z1, i / (float)n); return a + 0.28f * Mathf.Sin(z * 1.7f) + 0.2f * Mathf.Sin(z * 4.1f + a); } float Z(int i) => Mathf.Lerp(z0, z1, i / (float)n);
                    for (int i = 0; i < n; i++)
                    {
                        Vector3 P(int k, float x, float yy) => new Vector3(x, yy, Z(k)); w.Quad(P(i, E(i, -1.5f), y), P(i + 1, E(i + 1, -1.5f), y), P(i + 1, E(i + 1, 1.35f), y), P(i, E(i, 1.35f), y), Vector3.up, () => w.R() < 0.3f ? wPathLit : 44);
                        w.Quad(P(i, E(i, 1.35f), y), P(i + 1, E(i + 1, 1.35f), y), P(i + 1, 2.4f, y - 0.05f), P(i, 2.4f, y - 0.05f), Vector3.up, () => wGrass[w.Pick(0, 3)]); w.Quad(P(i, -7.5f, y + 0.25f), P(i + 1, -7.5f, y + 0.25f), P(i + 1, E(i + 1, -1.5f), y), P(i, E(i, -1.5f), y), Vector3.up, () => wGrass[w.Pick(0, 3)]); w.Quad(P(i, -30f, y + 3.2f), P(i + 1, -30f, y + 3.2f), P(i + 1, -7.5f, y + 0.25f), P(i, -7.5f, y + 0.25f), Vector3.up, () => w.R() < 0.5f ? 56 : 57);
                        float lip = 0.35f + 0.4f * w.R(); w.Quad(P(i, 2.4f, y - 0.05f), P(i + 1, 2.4f, y - 0.05f), P(i + 1, 2.3f, y - 0.5f - lip * (i % 2)), P(i, 2.3f, y - 0.5f - lip * ((i + 1) % 2)), Vector3.right, () => wGrass[w.Pick(0, 2)]); w.Quad(P(i, 2.2f, y - 0.3f), P(i + 1, 2.2f, y - 0.3f), P(i + 1, 1.9f + 0.4f * w.R(), y - 5f), P(i, 1.9f + 0.4f * w.R(), y - 5f), Vector3.right, () => w.R() < 0.5f ? wEarth : wDark); w.Quad(P(i, 2f, y - 5f), P(i + 1, 2f, y - 5f), P(i + 1, 1.6f, y - 18f), P(i, 1.6f, y - 18f), Vector3.right, () => w.R() < 0.4f ? 1 : wDark);
                        if (w.R() < 0.3f) { Vector3 a = P(i, 2.35f, y - 0.4f); Vector3 b = a + new Vector3(0.15f, -1.1f - w.R(), 0.8f * (w.R() - 0.5f)); Tube(w, a, b, 0.14f, 0.09f, 16, 28, 5); Tube(w, b, b + new Vector3(0f, -0.9f - w.R(), 0.9f * (w.R() - 0.5f)), 0.09f, 0f, 16, 28, 5); }
                    }
                    foreach (int e in new[] { 0, n }) { float z = Z(e); if (Mathf.Abs(z - g.x0 / 30f) > 0.1f && Mathf.Abs(z - g.x1 / 30f) > 0.1f) continue; for (int j = 0; j < 6; j++) { float y1 = y - j * 2.2f, y0 = y1 - 2.2f; w.Quad(new Vector3(-30f, y1, z), new Vector3(2.2f, y1, z), new Vector3(2.1f, y0, z), new Vector3(-30f, y0, z), e == 0 ? Vector3.back : Vector3.forward, () => j == 0 && w.R() < 0.6f ? 56 : w.R() < 0.5f ? wEarth : wDark); } }
                    // Grass tufts, small lit mushrooms and stones along both edges.
                    for (float z = z0 + 0.6f; z < z1 - 0.6f; z += 0.55f + w.R()) { float x = w.R() < 0.45f ? 1.7f + 0.5f * w.R() : -1.9f - 3.5f * w.R() * w.R(); var at = new Vector3(x, y, z); float q = w.R(); if (q < 0.72f) for (int k = 0; k < 4; k++) { var o = new Vector3(0.1f * (w.R() - 0.5f), 0f, 0.14f * (k - 1.5f)); w.Quad(at + o - Vector3.forward * 0.05f, at + o + Vector3.forward * 0.05f, at + o + new Vector3(0f, 0.34f + 0.3f * w.R(), 0.12f * (k - 1.5f) + 0.02f), at + o + new Vector3(0f, 0.34f, 0.12f * (k - 1.5f)), Vector3.right, () => wGrass[w.Pick(0, 3)]); } else if (q < 0.84f) { float h = 0.25f + 0.3f * w.R(); Tube(w, at, at + Vector3.up * h, 0.06f, 0.05f, 14, 15, 5); Tube(w, at + Vector3.up * h * 0.85f, at + Vector3.up * (h + 0.22f), 0.24f, 0.02f, w.R() < 0.5f ? 55 : wGold, 55, 6); } else Blob(w, at, Vector3.one * (0.16f + 0.2f * w.R()), new[] { 46, 58, 57, 57 }); }
                    WoodsPiece("Land of the woods", w, WoodsO); z0 = z1;
                }
            }
            // Flat shapes far behind, and the roof of leaves with holes for the moon.
            for (float z0 = -60f; z0 < long_ + 60f; z0 += 30f)
            {
                var w = new Stone_((int)z0 + 900); float gy = m.Floor((z0 + 15f) * 30f) / 30f; bool sky_ = z0 > m.top / 30f - 95f; if (sky_) gy -= 13f; for (int layer = 0; layer < 2 && !sky_; layer++) { float x = layer == 0 ? -15f : -25f; for (float z = z0; z < z0 + 30f; z += (layer == 0 ? 5f : 4f) + 4f * w.R()) { float wide = (layer == 0 ? 0.55f : 0.9f) + 0.5f * w.R(), lean = 1.6f * (w.R() - 0.5f); int c = layer == 0 ? 0 : 47; Tube(w, new Vector3(x, gy - 3f, z), new Vector3(x, gy + 20f, z + lean), wide * 1.25f, wide * 0.7f, c, c, 5); for (int k = 0; k < 2; k++) { float h = 5f + 8f * w.R(), s = w.R() < 0.5f ? -1f : 1f; Tube(w, new Vector3(x, gy + h, z), new Vector3(x + 0.3f, gy + h + 2f, z + s * 2.8f), 0.28f, 0.08f, c, c, 4); } } }
                for (int k = 0; k < 5; k++) Blob(w, new Vector3(-17f - 4f * w.R(), gy + 13f + 5f * w.R(), z0 + 6f * k + 3f * w.R()), new Vector3(2f, 2.4f + w.R(), 3.6f + w.R()), new[] { 47, 0, 56, 56 }); for (int k = 0; k < 6; k++) Blob(w, new Vector3(-11f - 2f * w.R(), gy + 1f + 1.2f * w.R(), z0 + 5f * k + 3f * w.R()), new Vector3(1.4f, 1.1f + 0.8f * w.R(), 2f + w.R()), new[] { 47, 56, 57, 57 }); WoodsPiece("Jungle far", w, WoodsO);
                var l = new Stone_((int)z0 + 1900); for (float z = z0; z < z0 + 30f; z += 2.6f) { float y = m.Floor(z * 30f) / 30f; if (m.Kind(z * 30f) == 2 && z > m.top / 30f - 260f) continue; if (Mathf.Sin(z * 0.19f) + 0.5f * Mathf.Sin(z * 0.53f) > 0.95f) continue; Blob(l, new Vector3(-4.5f - 3f * l.R(), y + 9.2f + 1.2f * l.R(), z), new Vector3(1.9f, 1.15f + 0.5f * l.R(), 2.3f + l.R()), wLeaf); if (l.R() < 0.4f) Blob(l, new Vector3(-2.2f + 2f * l.R(), y + 10f + l.R(), z + 1f), new Vector3(1.2f, 0.8f, 1.7f), wLeaf); if (l.R() < 0.35f) { var a = new Vector3(-3.4f, y + 8.8f, z + l.R()); for (int k = 0; k < 3; k++) { var b = a + new Vector3(0f, -0.9f, 0.25f * Mathf.Sin(k + z)); Tube(l, a, b, 0.05f, 0.05f, 56, 56, 4); a = b; } } } WoodsPiece("Leaf roof", l, WoodsO);
            }
            // Big trees right behind the way, never where a thing stands in front of them too tightly.
            int nr = 0; for (float z = -14f; z < long_; z += R(7.5f, 12f)) { int kd = m.Kind(z * 30f); if (kd == 2 || m.Pit(z * 30f)) continue; if (kd == 1) { float dp = R(-7.4f, -5.6f), yw = R(0f, 360f), sz = R(1.05f, 1.3f); Vector3 gt = SW(z * 30f, m.Floor(z * 30f), dp); InW("GrayStump", gt, yw, sz, woodMat); InW(nr++ % 2 == 0 ? "GrayTree" : "GrayTreeB", gt + Vector3.up * 0.5f, yw, sz, woodMat).name = "Jungle gray"; continue; } var t = InW(nr++ % 2 == 0 ? "WoodTree" : "WoodTreeB", SW(z * 30f, m.Floor(z * 30f), R(-7.4f, -5.4f)), R(0f, 360f), R(0.95f, 1.25f), woodMat); t.name = "Jungle " + t.name; }
            thingViews = new Transform[m.things.Count]; foreach (var t in m.things) thingViews[t.i] = ThingView(t);
            var bough = new Stone_(71); { Tube(bough, new Vector3(-5f, 0.1f, 6f), new Vector3(-0.2f, -0.28f, 6.3f), 0.5f, 0.34f, 16, 28, 7); Tube(bough, new Vector3(-0.1f, -0.3f, 0.1f), new Vector3(0.1f, -0.3f, 13f), 0.3f, 0.3f, 16, 28, 7); for (int i = 0; i < 9; i++) Blob(bough, new Vector3(-0.3f + 0.6f * bough.R(), -0.32f, 0.4f + 1.5f * i), new Vector3(1f, 0.3f, 1f), wLeaf); } Mesh bm = bough.Bake("Bough"); foreach (var o in m.boughs) { var t = Piece("Bough", bm, woodsMat); t.SetParent(woodsRoot, false); t.position = SW(o.x, -o.y); }
            lampLights = new Transform[m.lamps.Count]; foreach (var l in m.lamps) { InW("Lantern", SW(l.x, l.h, -1.9f), 90f, 1.5f, still); var g = new GameObject("lit").transform; g.SetParent(woodsRoot, false); g.position = SW(l.x, l.h, -1.9f); InW("LanternLight", g.position, 90f, 1.5f, glowMat).SetParent(g, true); var q = fx.Glow(g, new Color(1f, 0.72f, 0.3f) * 0.8f, 6f); q.transform.SetPositionAndRotation(SW(l.x, l.h + 88f, -1f), Quaternion.Euler(0f, 270f, 0f)); lampLights[l.i] = g; }
            secretViews = new Transform[m.secrets.Count]; secretLids = new Transform[secretViews.Length]; lidT = new float[secretViews.Length]; foreach (var s in m.secrets)
            {
                var root = new GameObject("Hidden way").transform; root.SetParent(woodsRoot, false); secretViews[s.i] = root; foreach (var o in new[] { s.a, s.b, s.top }) { var w = new Stone_((int)o.x); for (float z = 0.25f; z < o.w / 30f; z += 0.62f) Blob(w, new Vector3(0f, -0.16f, z), new Vector3(0.9f, 0.16f, 0.4f), new[] { wGold, wGold, wGold, 12 }); WoodsPiece("Gold step", w, SW(o.x, -o.y)).SetParent(root, true); for (int k = 0; k < 2; k++) { var q = fx.Glow(root, Gold * 0.5f, 3.4f); q.transform.SetPositionAndRotation(SW(o.x + o.w * (0.25f + 0.5f * k), -o.y - 4f, 1f), Quaternion.Euler(0f, 270f, 0f)); } }
                var c = new GameObject("Chest").transform; c.SetParent(root, false); c.SetPositionAndRotation(SW(s.top.x + s.top.w * 0.6f, -s.top.y, -0.2f), Quaternion.Euler(0f, 270f, 0f)); Part("Chest", c, Vector3.zero); var lid = new GameObject("lid").transform; lid.SetParent(c, false); lid.localPosition = new Vector3(0f, 0.73f, 0.5f); Part("ChestLid", lid, Vector3.zero); secretLids[s.i] = lid;
            }
            BuildPuzzles(m); BuildRootWall(m); foreach (var p in m.moths) AddGlint(SW(p.x, p.y)); woodMoon = fx.Glow(woodsRoot, new Color(0.30f, 0.34f, 0.55f) * 0.6f, 46f); moonDisc = fx.Glow(woodsRoot, new Color(0.80f, 0.80f, 0.66f), 9f); { const int N = 128; var mt = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Moon" }; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float d = new Vector2(i - 63.5f, j - 63.5f).magnitude; mt.SetPixel(i, j, new Color(1f, 1f, 1f, Mathf.Clamp01((60f - d) / 1.5f))); } mt.Apply(false); moonDisc.sharedMaterial.mainTexture = mt; if (moonDisc.sharedMaterial.HasProperty("_BaseMap")) moonDisc.sharedMaterial.SetTexture("_BaseMap", mt); }
            heruView = new GameObject("Heru").transform; heruView.SetParent(woodsRoot, false); heruView.localScale = Vector3.one * 2.65f; heruRig = CharacterRig.SpawnBig(heruView, 18); if (heruRig != null) foreach (var q in heruRig.Renderers) { var ms = q.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = heruMat; q.sharedMaterials = ms; q.receiveShadows = false; if (q is SkinnedMeshRenderer s) s.updateWhenOffscreen = true; } heruHalo = fx.Glow(woodsRoot, Color.black, 12f); heruHalo2 = fx.Glow(woodsRoot, Color.black, 12f); InkNew(woodsRoot);
        }
        /// <summary>The end of the ride: roots from the ground to the leaves, with a hole as high as Flex.</summary>
        void BuildRootWall(WoodsMap m)
        {
            var w = new Stone_(97); for (int i = 0; i < 26; i++) { float z = 7.5f * w.R(), x = -3.5f + 6.2f * w.R(); bool hole = x > -1.3f && x < 1.9f; Vector3 a = new Vector3(x, hole ? 2.3f + 0.3f * w.R() : -0.3f, z); int c = w.R() < 0.5f ? 16 : 28; for (int j = 0; j < 7; j++) { var b = new Vector3(Mathf.Clamp(a.x + 1.5f * (w.R() - 0.5f), -4f, 2.4f), a.y + 1.5f, Mathf.Clamp(a.z + 2.2f * (w.R() - 0.5f), -0.6f, 8f)); if (hole && b.y < 2.5f) b.y = 2.5f; Tube(w, a, b, 0.5f - 0.03f * j, 0.47f - 0.03f * j, c, c == 16 ? 28 : 59, 6); a = b; } } for (int i = 0; i < 12; i++) Blob(w, new Vector3(-2.5f + 4.5f * w.R(), 3.4f + 7f * w.R(), 7.5f * w.R()), new Vector3(1f, 0.8f, 1.4f), wLeaf); WoodsPiece("Root wall", w, SW(m.end - 210f, m.Floor(m.end - 210f)));
        }
        float lastFoot = 1e9f;
        /// <summary>One of the giant branches of the Jungle Canopy: round, mossy on top, leaves under it and at its ends.</summary>
        void BoughGround(WoodsMap.Ground g)
        {
            for (float z0 = g.x0 / 30f; z0 < g.x1 / 30f - 0.01f; )
            {
                float z1 = Mathf.Min(z0 + 36f, g.x1 / 30f); if (g.x1 / 30f - z1 < 4f) z1 = g.x1 / 30f; var w = new Stone_((int)(z0 * 10f) + 3); int n = Mathf.Max(2, Mathf.RoundToInt((z1 - z0) / 1.7f)); float y = g.h / 30f; const int K = 12; float End(float z) => Mathf.Clamp01(Mathf.Min(z - g.x0 / 30f, g.x1 / 30f - z) / 1.2f);
                Vector3 P(int i, int k) { float z = Mathf.Lerp(z0, z1, i / (float)n), a = Mathf.PI * (0.5f - 2f * k / K), r = 2.5f + 0.16f * Mathf.Sin(z * 1.3f + k * 2f), e = 0.72f + 0.28f * Mathf.Sqrt(End(z)); float x = Mathf.Cos(a) * r * 1.08f, h = Mathf.Sin(a) * r * 0.8f * e; if (k <= 1 || k == K - 1) h = 2f; return new Vector3(x - 0.2f, y + h - 2f, z); }
                for (int i = 0; i < n; i++) for (int k = 0; k < K; k++) { Vector3 a = P(i, k), b = P(i + 1, k), c = P(i + 1, k + 1), d = P(i, k + 1); bool top = k == 0 || k == K - 1; Vector3 mid = new Vector3(-0.2f, y - 2f, (a.z + b.z) * 0.5f); w.Quad(a, b, c, d, (a + c) * 0.5f - mid, () => top ? w.R() < 0.55f ? 58 : 44 : k < 4 ? w.R() < 0.5f ? 16 : 13 : 28); }
                for (float z = z0 + 0.5f; z < z1; z += 1.0f + w.R()) { float q = w.R(); if (q < 0.45f) Blob(w, new Vector3(1.9f + 0.5f * w.R(), y - 0.25f - 0.5f * w.R(), z), new Vector3(0.6f, 0.3f, 0.9f), wLeaf); else if (q < 0.75f) Blob(w, new Vector3(-2.3f - w.R(), y + 0.1f + 0.4f * w.R(), z), new Vector3(1f, 0.6f, 1.4f), wLeaf); else { Vector3 a = new Vector3(1.9f, y - 2.2f, z); Tube(w, a, a + new Vector3(0.1f, -1.2f - 1.5f * w.R(), 0.2f), 0.05f, 0.03f, 56, 56, 4); } } for (int i = 0; i < 2; i++) { float z = i == 0 ? g.x0 / 30f : g.x1 / 30f; if (z < z0 - 0.1f || z > z1 + 0.1f) continue; for (int k = 0; k < 5; k++) Blob(w, new Vector3(-2f + k * 0.9f, y - 1.2f - 0.9f * w.R(), z), new Vector3(0.9f, 0.8f, 0.9f), wLeaf); }
                // The leaves of other branches, far below.
                for (float z = z0; z < z1 + 4f; z += 4f) { Blob(w, new Vector3(-6f - 5f * w.R(), y - 5f - 2f * w.R(), z), new Vector3(3f, 1.8f, 3.4f), wLeaf); if (w.R() < 0.7f) Blob(w, new Vector3(-1f + 3f * w.R(), y - 9f - 2f * w.R(), z + 2f), new Vector3(2.6f, 1.5f, 3f), wLeaf); } WoodsPiece("Land bough", w, WoodsO); z0 = z1;
            }
        }
        Mesh perchMesh, branchMesh, wallMesh, lowMesh;
        Transform ThingView(WoodsMap.Thing t)
        {
            switch (t.k)
            {
                case WoodsMap.K.Log: { var v = InW(t.x > lastFoot ? "GrayLog" : "MossLog", SW(t.x + t.w * 0.5f, t.h, 0f), 0f, 1.32f, woodMat); return v; }
                case WoodsMap.K.Branch: if (branchMesh == null) { var w = new Stone_(61); float b = WoodsMap.BranchLow + 0.55f; Tube(w, new Vector3(-6.5f, b + 1.6f, 0.4f), new Vector3(-2.2f, b + 0.15f, 1f), 0.95f, 0.72f, 16, 28, 8); Tube(w, new Vector3(-2.4f, b + 0.2f, 1f), new Vector3(2.1f, b, 1.1f), 0.74f, 0.55f, 16, 28, 8); Tube(w, new Vector3(2.0f, b, 1.1f), new Vector3(2.1f, b, 1.1f), 0.55f, 0.02f, 15, 14, 8); for (int i = 0; i < 6; i++) Blob(w, new Vector3(-3.6f + i * 1.05f, b + 0.62f + 0.2f * w.R(), 1.1f + 0.7f * (w.R() - 0.5f)), new Vector3(0.8f, 0.42f, 1.2f), wLeaf); Tube(w, new Vector3(0.9f, b - 0.3f, 1.4f), new Vector3(1f, b - 0.62f, 1.75f), 0.12f, 0.02f, 16, 28, 5); branchMesh = w.Bake("Branch"); } return Thing_("Branch", branchMesh, t);
                case WoodsMap.K.Thorns: if (wallMesh == null) { var w = new Stone_(62); Thorns(w, WoodsMap.WallHigh, 1.7f, 7); wallMesh = w.Bake("Thorn wall"); } return Thing_("Thorn wall", wallMesh, t);
                case WoodsMap.K.Monkey: case WoodsMap.K.Banana: if (perchMesh == null) { var w = new Stone_(64); Tube(w, new Vector3(-6f, 6.1f, -0.4f), new Vector3(-0.4f, 4.75f, 0.7f), 0.42f, 0.26f, 16, 28, 7); Tube(w, new Vector3(-0.5f, 4.78f, 0.5f), new Vector3(0.3f, 4.82f, 2.6f), 0.24f, 0.08f, 16, 28, 6); for (int i = 0; i < 4; i++) Blob(w, new Vector3(-3.2f + 1.1f * i, 5.6f - 0.15f * i, 0.4f + 0.7f * i), new Vector3(0.9f, 0.4f, 1f), wLeaf); perchMesh = w.Bake("Perch"); } return Thing_("Leaf perch", perchMesh, t);
                case WoodsMap.K.Low: if (lowMesh == null) { var w = new Stone_(63); Thorns(w, WoodsMap.LowThorns, 3f, 8); lowMesh = w.Bake("Thorns"); } return Thing_("Thorns", lowMesh, t);
            }
            return null;
        }
        Transform Thing_(string name, Mesh mesh, WoodsMap.Thing t) { var v = Piece(name, mesh, woodsMat); v.SetParent(woodsRoot, false); v.position = SW(t.x, t.h); return v; }

        // ---------------------------------------------------------------- while he rides

        void ResetWoodsLook() { foreach (var t in wm.things) if (thingViews[t.i] != null) thingViews[t.i].gameObject.SetActive(true); foreach (var s in secretViews) s.gameObject.SetActive(false); foreach (var l in secretLids) l.localRotation = Quaternion.identity; for (int i = 0; i < lidT.Length; i++) lidT[i] = 0f; foreach (var b in bits) if (b.at.x < WoodsO.x + 50f) b.got = false; }
        void ThingGone(WoodsMap.Thing t) { if (thingViews[t.i] != null) thingViews[t.i].gameObject.SetActive(false); }
        void GotSecret(WoodsMap.Secret s) { Vector3 at = SW(s.top.x + s.top.w * 0.6f, -s.top.y + 30f); lidT[s.i] = 0.01f; fx.Play("Crack", 0.7f); fx.Play("Treasure", 1f); fx.Burst(at, Gold, 60, 5f, 0.4f, 1.1f); Fill(Charge.Hidden, "Found!", at); Big("Treasure!"); Moths(20, at); if (hearts < maxHearts) Heal("A heart!"); }
        void DrawWoods()
        {
            float dt = Time.deltaTime; foreach (var l in wm.lamps) lampLights[l.i].gameObject.SetActive(l.i < woodsFrom); foreach (var s in wm.secrets) { if (secretViews[s.i].gameObject.activeSelf != s.shown) secretViews[s.i].gameObject.SetActive(s.shown); if (lidT[s.i] > 0f && lidT[s.i] < 1f) { lidT[s.i] += dt; secretLids[s.i].localRotation = Quaternion.Euler(105f * Mathf.SmoothStep(0f, 1f, lidT[s.i] * 2.2f), 0f, 0f); } }
            Vector3 eye = cam.transform.position; bool open = Chased && SX > wm.top - 2900f; woodMoon.transform.SetPositionAndRotation(eye + new Vector3(-92f, open ? 21f : 17f, cam.aspect < 1f ? 31f : 14f), cam.transform.rotation); moonDisc.transform.localScale = Vector3.one * (open ? 15f : 9f); moonDisc.transform.SetPositionAndRotation(woodMoon.transform.position, cam.transform.rotation);
            if (film != null) return; float up = cam.aspect < 1f ? 10.0f : 9.4f; Vector3 want = SW(SX + (OnHeru ? 110f : 40f), wm.Floor(SX), -0.5f) + Vector3.up * (up + 0.35f * Mathf.Sin(woodsT * 1.7f)); nyxView.position = (nyxView.position - want).sqrMagnitude > 900f ? want : Vector3.Lerp(nyxView.position, want, 1f - Mathf.Exp(-4f * dt)); nyxView.rotation = Quaternion.Euler(callT > 0f ? 14f : 4f, sf.Face > 0 ? 12f : 168f, 0f); nyxRig?.Play("Fly", 0.2f); nyxView.gameObject.SetActive(!Inner);
        }
    }
}
