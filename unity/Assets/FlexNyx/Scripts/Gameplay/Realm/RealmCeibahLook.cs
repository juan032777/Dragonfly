using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>How level 5 looks: the sick gray forest, a flat night with a big moon, the wind as white strokes, Ceibah's bark. All her wood uses one picture of colours that can fade from sick to healed (BloomTo).</summary>
    public partial class RealmLevel
    {
        // Colours of CeibahPalette.
        const int cWood = 0, cBarkLit = 1, cBarkDark = 2, cSoil = 20, cSoilDark = 31, cPath = 14, cStone = 17, cDeep = 37;

        Transform ceRoot, ceSide; Material ceMat, woodsMat_; Texture2D ceTex; Color[] ceSick, ceWell; Renderer ceMoon, ceMoonSoft; readonly List<(Transform t, float x, float s)> strokes = new List<(Transform, float, float)>(); Transform[] faller_, perchView, ledgeView; CharacterRig[] perchRig; readonly List<Transform> perchLogs = new List<Transform>();

        Transform InCe(string model, Vector3 at, float yaw, float size, Material m) { var g = In(ceRoot.gameObject, model, at, Quaternion.Euler(0f, yaw, 0f), size, m); return g != null ? g.transform : new GameObject(model).transform; }
        Transform CePiece(string name, Stone_ w, Vector3 at, Transform to = null, Material m = null) { var t = Piece(name, w.Bake(name), m != null ? m : ceMat); t.SetParent(to != null ? to : ceRoot, false); t.position = at; return t; }
        /// <summary>0 sick and gray, 1 healed: the whole blooming.</summary>
        void BloomTo(float k) { var c = new Color[128]; for (int i = 0; i < 128; i++) c[i] = Color.Lerp(ceSick[i], ceWell[i], k); ceTex.SetPixels(c); ceTex.Apply(false); }

        void BuildCeibah()
        {
            if (ceRoot != null) { ceRoot.gameObject.SetActive(true); return; } SideO = CeO; ceRoot = new GameObject("Level 5: Ceibah").transform; ceRoot.SetParent(transform, false); ceMat = Suit("CeibahPalette", 0.02f, 0.03f); var sick = (Texture2D)ceMat.GetTexture("_BaseMap"); var well = Raw("CeibahPaletteBloom", 64, 2, TextureFormat.RGBA32); ceSick = sick.GetPixels(); ceWell = well.GetPixels(); ceTex = new Texture2D(64, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Ceibah" }; BloomTo(0f); ceMat.SetTexture("_BaseMap", ceTex); woodsMat_ = Suit("WoodsPalette", 0.2f, 0.08f); woodMat = woodMat != null ? woodMat : Suit("WoodPalette", 0.10f, 0.08f);
            ceMoonSoft = fx.Glow(ceRoot, new Color(0.24f, 0.31f, 0.55f) * 0.75f, 60f); ceMoon = fx.Glow(ceRoot, new Color(1f, 0.90f, 0.52f), 24f); MoonPicture(ceMoon); for (int i = 0; i < 26; i++) { var r = fx.Glow(ceRoot, Color.black, 1f); RayPicture(r); strokes.Add((r.transform, Random.value, 0.6f + 0.8f * Random.value)); } BuildSide(new CeibahMap()); InkNew(ceRoot);
        }
        static void MoonPicture(Renderer r) { const int N = 128; var mt = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Moon" }; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float d = new Vector2(i - 63.5f, j - 63.5f).magnitude; mt.SetPixel(i, j, new Color(1f, 1f, 1f, Mathf.Clamp01((60f - d) / 1.5f))); } mt.Apply(false); r.sharedMaterial.mainTexture = mt; if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", mt); }
        static void RayPicture(Renderer r) { if (rayPic == null) { rayPic = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 32; i++) { float a = 1f - Mathf.Abs(i - 15.5f) / 15.5f; a = Mathf.Min(1f, a * a * 1.6f); rayPic.SetPixel(0, i, new Color(1f, 1f, 1f, a)); } rayPic.Apply(); } r.sharedMaterial.mainTexture = rayPic; if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", rayPic); }

        // ---------------------------------------------------------------- the stretches seen from the side

        void BuildSide(CeibahMap m)
        {
            ceSide = new GameObject("From the side").transform; ceSide.SetParent(ceRoot, false); var keep = ceRoot; var rnd = new System.Random(5); float R(float a, float b) => a + (b - a) * (float)rnd.NextDouble(); float end = m.forestEnd / 30f + 26f;
            foreach (var g in m.grounds)
            {
                bool wall = g.x0 > m.forestEnd + 1000f, room = Mathf.Abs(g.x0 - m.roomX) < 600f; if (room) continue; for (float z0 = g.x0 / 30f; z0 < g.x1 / 30f - 0.01f; )
                {
                    float z1 = Mathf.Min(z0 + 40f, g.x1 / 30f); if (g.x1 / 30f - z1 < 4f) z1 = g.x1 / 30f; var w = new Stone_((int)(z0 * 9f) + 11); int n = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 1.7f)); float y = g.h / 30f; float Z(int i) => Mathf.Lerp(z0, z1, i / (float)n); float E(int i, float a) { float z = Z(i); return a + 0.26f * Mathf.Sin(z * 1.6f) + 0.18f * Mathf.Sin(z * 3.9f + a); }
                    for (int i = 0; i < n; i++) { Vector3 P(int k, float x, float yy) => new Vector3(x, yy, Z(k)); w.Quad(P(i, E(i, -1.6f), y), P(i + 1, E(i + 1, -1.6f), y), P(i + 1, E(i + 1, 1.4f), y), P(i, E(i, 1.4f), y), Vector3.up, () => w.R() < 0.3f ? cStone : cPath); w.Quad(P(i, E(i, 1.4f), y), P(i + 1, E(i + 1, 1.4f), y), P(i + 1, 2.4f, y - 0.05f), P(i, 2.4f, y - 0.05f), Vector3.up, () => cSoil); w.Quad(P(i, -7.5f, y + 0.2f), P(i + 1, -7.5f, y + 0.2f), P(i + 1, E(i + 1, -1.6f), y), P(i, E(i, -1.6f), y), Vector3.up, () => cSoil); w.Quad(P(i, -34f, y + 3f), P(i + 1, -34f, y + 3f), P(i + 1, -7.5f, y + 0.2f), P(i, -7.5f, y + 0.2f), Vector3.up, () => cSoilDark); w.Quad(P(i, 2.4f, y - 0.05f), P(i + 1, 2.4f, y - 0.05f), P(i + 1, 2.1f, y - 2.4f - 0.9f * Mathf.Abs(Mathf.Sin(Z(i + 1) * 0.9f))), P(i, 2.1f, y - 2.4f - 0.9f * Mathf.Abs(Mathf.Sin(Z(i) * 0.9f))), Vector3.right, () => cSoilDark); w.Quad(P(i, 2.09f, y - 2f), P(i + 1, 2.09f, y - 2f), P(i + 1, 1.7f, y - 18f), P(i, 1.7f, y - 18f), Vector3.right, () => cDeep); }
                    foreach (int e in new[] { 0, n }) { float z = Z(e); if (Mathf.Abs(z - g.x0 / 30f) > 0.1f && Mathf.Abs(z - g.x1 / 30f) > 0.1f) continue; for (int j = 0; j < 6; j++) { float y1 = y - j * 2.2f, y0 = y1 - 2.2f; w.Quad(new Vector3(-34f, y1, z), new Vector3(2.2f, y1, z), new Vector3(2.1f, y0, z), new Vector3(-34f, y0, z), e == 0 ? Vector3.back : Vector3.forward, () => j == 0 ? cSoil : j < 3 ? cSoilDark : cDeep); } }
                    for (float z = z0 + 0.7f; z < z1 - 0.7f; z += 0.9f + 1.6f * w.R()) { float x = w.R() < 0.4f ? 1.7f + 0.5f * w.R() : -2f - 4f * w.R() * w.R(); if (w.R() < 0.55f) Blob(w, new Vector3(x, y, z), Vector3.one * (0.14f + 0.26f * w.R()), new[] { 16, 15, 17, 20 }); else for (int k = 0; k < 3; k++) { var b = new Vector3(x, y, z + 0.13f * (k - 1)); Tube(w, b, b + new Vector3(0f, 0.4f + 0.35f * w.R(), -0.28f - 0.2f * k), 0.045f, 0f, 19, 15, 4); } }
                    CePiece("Land gray", w, CeO, ceSide); z0 = z1;
                }
            }
            // Far trunks as flat shapes, near dead ones, the old trunks to hide behind.
            for (float z0 = -50f; z0 < end + 60f; z0 += 30f) { var w = new Stone_((int)z0 + 2100); float gy = m.Floor((z0 + 15f) * 30f) / 30f; for (int layer = 0; layer < 2; layer++) { float x = layer == 0 ? -17f : -27f; for (float z = z0; z < z0 + 30f; z += 6f + 5f * w.R()) { float wide = (layer == 0 ? 0.8f : 1.3f) + 0.7f * w.R(), lean = 1.8f * (w.R() - 0.5f); int c = layer == 0 ? cSoil : cSoilDark; Tube(w, new Vector3(x, gy - 2f, z), new Vector3(x, gy + 12f + 7f * w.R(), z + lean), wide * 1.2f, wide * 0.55f, c, c, 6); for (int k = 0; k < 2; k++) { float h = 5f + 6f * w.R(), s = w.R() < 0.5f ? -1f : 1f; Tube(w, new Vector3(x, gy + h, z + lean * 0.5f), new Vector3(x + 0.2f, gy + h + 2.2f, z + s * 3f), 0.34f, 0.05f, c, c, 4); } } } CePiece("Jungle far", w, CeO, ceSide); }
            foreach (var t in m.trunks) { var v = InCe(t.b ? "AncientTreeB" : "AncientTree", SW(t.x, t.h, -1.9f), t.b ? 200f : 20f, 1.05f, ceMat); v.SetParent(ceSide, true); v.name = "Jungle old trunk"; } for (float z = -8f; z < end; z += R(11f, 17f)) { if (m.Pit(z * 30f)) continue; bool near = false; foreach (var t in m.trunks) if (Mathf.Abs(t.x / 30f - z) < 5.5f) near = true; if (near) continue; var v = InCe(rnd.Next(2) == 0 ? "AncientTree" : "AncientTreeB", SW(z * 30f, m.Floor(z * 30f), R(-9.5f, -7f)), R(0f, 360f), R(0.9f, 1.2f), ceMat); v.SetParent(ceSide, true); v.name = "Jungle dead"; }
            foreach (var r in m.roots) InCe("RotArch", SW(r.x, r.h, 0f), 90f, 1.05f, woodMat).SetParent(ceSide, true);
            faller_ = new Transform[m.fallers.Count]; for (int i = 0; i < faller_.Length; i++) { faller_[i] = InCe("GrayLog", CeO, 0f, 0.8f, woodMat); faller_[i].SetParent(ceSide, true); faller_[i].gameObject.SetActive(false); }
            perchView = new Transform[m.perches.Count]; perchRig = new CharacterRig[perchView.Length]; for (int i = 0; i < perchView.Length; i++) { var p = m.perches[i]; InCe("GrayStump", SW(p.x, p.h + 24f, -0.3f), 40f * i, 0.72f, woodMat).SetParent(ceSide, true); var t = new GameObject("Owlet").transform; t.SetParent(ceSide, false); t.SetPositionAndRotation(SW(p.x, p.h + 42f, 0f), Quaternion.Euler(0f, 160f, 0f)); t.localScale = Vector3.one * 1.1f; perchRig[i] = WoodBody(t, 22, woodsMat_); perchView[i] = t; }
            foreach (var p in m.moths) AddGlint(SW(p.x, p.y)); BuildWalls(m);
        }
        void BuildWalls(CeibahMap m) { }
        void ResetCeibahLook() { foreach (var p in cm.perches) p.awake = true; for (int i = 0; i < perchView.Length; i++) { var p = cm.perches[i]; perchView[i].SetPositionAndRotation(SW(p.x, p.h + 42f, 0f), Quaternion.Euler(0f, 160f, 0f)); perchView[i].gameObject.SetActive(true); perchOff[i % perchOff.Length] = 0f; } foreach (var f in faller_) f.gameObject.SetActive(false); foreach (var b in bits) if (b.at.x < CeO.x + 400f) b.got = false; }
        readonly float[] perchOff = new float[16]; void OwletGone(CeibahMap.Perch p) { int i = cm.perches.IndexOf(p); perchOff[i % perchOff.Length] = 0.01f; perchRig[i]?.Play("Flail", 0.05f); }

        // ---------------------------------------------------------------- every frame

        void DrawCeibah(float dt)
        {
            for (int i = 0; i < perchView.Length; i++) { if (Mathf.Abs(cm.perches[i].x - SX) > 1300f) continue; var p = cm.perches[i]; if (p.awake) { perchRig[i]?.Play(perchT[i] > OwlAcornEvery - 0.5f ? "Push" : "Idle", 0.15f); perchView[i].rotation = Quaternion.Euler(0f, SX < p.x ? 155f : 25f, 0f); } else { float u = perchOff[i] += dt; if (u > 1.6f) { if (perchView[i].gameObject.activeSelf) perchView[i].gameObject.SetActive(false); } else perchView[i].SetPositionAndRotation(SW(p.x + 120f * u, p.h + 42f + 260f * u - 330f * u * u, 1f), Quaternion.Euler(u * 300f, 90f, 0f)); } }
            for (int i = 0; i < faller_.Length; i++) { var f = cm.fallers[i]; bool on = f.t >= 0f && !f.done; if (faller_[i].gameObject.activeSelf != on) faller_[i].gameObject.SetActive(on); if (!on) continue; float u = Mathf.Clamp01(f.t / BranchWarn), y = f.h + 18f + 480f * (1f - u * u); faller_[i].SetPositionAndRotation(SW(f.x, f.t > BranchWarn ? f.h + 18f : y, 0f), Quaternion.Euler(0f, 20f, 40f * (1f - u))); if (u < 1f && Mathf.Repeat(f.t, 0.07f) < dt) fx.Mote(SW(f.x + Random.Range(-40f, 40f), f.h + 4f, 0.6f), Vector3.up * 0.5f, new Color(1f, 0.4f, 0.35f), 0.3f, 0.4f); }
            MoonAndWind(dt); NyxBeside(dt);
        }
        void MoonAndWind(float dt)
        {
            Vector3 eye = cam.transform.position; Quaternion q = cam.transform.rotation; bool up = cam.aspect < 1f; Vector3 at = eye + q * new Vector3(up ? 9f : 22f, up ? 26f : 15f, 100f); bool on = !InRoom; ceMoon.enabled = ceMoonSoft.enabled = on; ceMoon.transform.SetPositionAndRotation(at, q); ceMoonSoft.transform.SetPositionAndRotation(at, q); if (!barkOn) { foreach (var s in strokes) s.t.gameObject.SetActive(false); return; }
            // The wind: long white strokes that run with it.
            float half = sideFov * 0.5f * Mathf.Deg2Rad, tall = Mathf.Tan(half) * SideFar, wide = tall * cam.aspect + 7f; for (int i = 0; i < strokes.Count; i++) { var (t, x, s) = strokes[i]; float speed = (4f + 34f * gustK) * s * gustWay; float pos = Mathf.Repeat(x + ceStroke * s * 0.02f + 0.13f * i, 1f); float a = Mathf.Clamp01(gustK * 1.3f + 0.10f) * Mathf.Sin(pos * Mathf.PI); bool show = a > 0.03f && on; if (t.gameObject.activeSelf != show) t.gameObject.SetActive(show); if (!show) continue; float z = sideCam.x + (gustWay < 0 ? 1f - 2f * pos : 2f * pos - 1f) * wide, yy = sideCam.y + ((i * 0.617f) % 1f * 2f - 1f) * tall * 0.95f + 0.5f * Mathf.Sin(pos * 9f + i); t.SetPositionAndRotation(CeO + new Vector3(1.6f + i % 3, yy, z), Quaternion.Euler(0f, 270f, 0f) * Quaternion.Euler(0f, 0f, 5f * Mathf.Sin(pos * 9f + i))); t.localScale = new Vector3(3.5f + 7f * gustK, 0.10f, 1f); LevelFx.SetGlow(t.GetComponent<Renderer>(), new Color(0.72f, 0.78f, 0.95f) * (0.55f * a)); }
            ceStroke += dt * (6f + 60f * gustK); if (gustK > 0.25f && Mathf.Repeat(ceT, 0.05f) < dt) fx.Mote(CeO + new Vector3(Random.Range(-3f, 2f), sideCam.y + Random.Range(-tall, tall), sideCam.x - gustWay * wide), new Vector3(0f, Random.Range(-2f, 1f), gustWay * (10f + 16f * gustK)), new Color(0.72f, 0.72f, 0.84f), Random.Range(0.18f, 0.4f), 1.3f);
        }
        float ceStroke;
        void NyxBeside(float dt) { if (film != null || InRoom) { if (InRoom) nyxView.gameObject.SetActive(false); return; } nyxView.gameObject.SetActive(true); Vector3 want = SW(SX - 75f, SH + 150f + 8f * Mathf.Sin(ceT * 1.9f), -0.8f) + Vector3.back * 1.2f * gustK; nyxView.position = (nyxView.position - want).sqrMagnitude > 1200f ? want : Vector3.Lerp(nyxView.position, want, 1f - Mathf.Exp(-3.2f * dt)); nyxView.rotation = Quaternion.Euler(-10f * gustK, sf.Face > 0 ? 14f : 166f, 9f * gustK * Mathf.Sin(ceT * 11f)); nyxRig?.Play("Hover", 0.2f, 1f + gustK); }
        void CeibahLight() { sky.gameObject.SetActive(false); cam.farClipPlane = 400f; if (InRoom) { RoomLight(1f); return; } RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); RealmLight.Inside(cam, new Color(0.62f, 0.64f, 0.80f), new Color(0.38f, 0.38f, 0.52f), new Color(0.125f, 0.175f, 0.345f), 46f, 120f, 0.9f); Shader.SetGlobalColor("_RealmSun", new Color(0.25f, 0.27f, 0.34f)); still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f); }
    }
}
