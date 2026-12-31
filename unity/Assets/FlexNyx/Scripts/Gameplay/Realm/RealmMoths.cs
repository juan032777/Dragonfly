using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The new moths (claude/safe-houses-and-scope.md, step 6; Tools/art/props_moth.py and moth_lite.py). Blue ones count for 3, golden ones for 10; every 100 give a golden
    /// heart. They only sit where they say something: a line that leads to a chest, a lookout or a far place, a jump, a climb. The three nearest are drawn in full, the rest light.
    /// </summary>
    public partial class RealmLevel
    {
        public const int MothWorth = 3, MothGoldWorth = 10; const float FullNear = 14f; const int FullMost = 3;
        class MothSet { public Mesh body, wing; public Matrix4x4 bodyAt, wingAt; public Material m; public readonly Matrix4x4[] b = new Matrix4x4[250], w = new Matrix4x4[500]; public int n; }
        MothSet[] mothSets; Material mothMat, mothGold; int mothFull; bool mothsNew;

        /// <summary>Row r of the small picture with the moths' colours: 0 blue, 1 its glow, 2 golden, 3 its glow.</summary>
        internal static Texture2D MothColours(int r)
        {
            var d = Resources.Load<TextAsset>("Realm/MothPalette").bytes; var t = new Texture2D(32, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Moth " + r }; var c = new Color32[32]; for (int i = 0; i < 32; i++) { int k = (r * 32 + i) * 4; c[i] = new Color32(d[k], d[k + 1], d[k + 2], 255); } t.SetPixels32(c); t.Apply(false); return t;
        }
        void SetUpMothLook()
        {
            Material Look(int r) { var m = new Material(still) { enableInstancing = true }; m.SetTexture("_BaseMap", MothColours(r)); m.SetTexture("_GlowMap", MothColours(r + 1)); m.SetFloat("_Glow", 1f); m.SetColor("_Tint", new Color(0.80f, 0.80f, 0.86f)); return m; } mothMat = Look(0); mothGold = Look(2);
            MothSet Set(string k, Material m) { var s = new MothSet { m = m }; RealmPlants.Get(props, k + "Body", out s.body, out s.bodyAt); RealmPlants.Get(props, k + "Wing", out s.wing, out s.wingAt); return s; } mothSets = new[] { Set("MothLite", mothMat), Set("MothLite", mothGold), Set("MothFull", mothMat), Set("MothFull", mothGold) };
        }

        static readonly Matrix4x4 Mirror_ = Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
        /// <summary>One moth for this frame. It looks at the camera, nose up, so its wings and its smile show; with a yaw it flies that way.</summary>
        void MothAt(Vector3 at, float size, float phase, bool gold = false, float yaw = -999f)
        {
            if (mothSets == null) return; if (!mothsNew) { mothsNew = true; mothFull = 0; foreach (var q in mothSets) q.n = 0; }
            Vector3 to = cam.transform.position - at; float d = to.sqrMagnitude, t = Time.time; if (d < 7f) return; bool full = d < FullNear * FullNear && mothFull < FullMost && yaw < -900f; var s = mothSets[(gold ? 1 : 0) + (full ? 2 : 0)]; if (s.n >= s.b.Length || s.body == null) return; if (full) mothFull++;
            if (yaw < -900f) yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg + 32f * Mathf.Sin(t * 0.7f + phase * 2.1f); float beat = Mathf.Sin(t * 13f + phase * 3.7f), flap = 24f + 42f * beat;
            var root = Matrix4x4.TRS(at + new Vector3(0f, 0.12f * Mathf.Sin(t * 2.2f + phase) - 0.04f * beat, 0f), Quaternion.Euler(-32f, yaw, 9f * Mathf.Sin(t * 1.3f + phase)), Vector3.one * size); int i = s.n++; s.b[i] = root * s.bodyAt;
            s.w[i * 2] = root * Matrix4x4.TRS(new Vector3(0.05f, 0.03f, 0.02f), Quaternion.Euler(0f, 0f, flap), Vector3.one) * s.wingAt; s.w[i * 2 + 1] = root * Matrix4x4.TRS(new Vector3(-0.05f, 0.03f, 0.02f), Quaternion.Euler(0f, 0f, -flap), Vector3.one) * Mirror_ * s.wingAt;
        }
        /// <summary>Draws what MothAt has collected. While a box or a look at something holds the game, the last ones stay in the picture.</summary>
        void DrawMoths()
        {
            if (mothSets == null) return; WorldMothsNow(); if (!mothsNew && teach == null) return; mothsNew = false; var p = cam.transform.position;
            foreach (var s in mothSets) { if (s.n == 0) continue; var r = new RenderParams(s.m) { worldBounds = new Bounds(p, Vector3.one * 700f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }; Graphics.RenderMeshInstanced(r, s.body, 0, s.b, s.n); Graphics.RenderMeshInstanced(r, s.wing, 0, s.w, s.n * 2); }
        }

        // ---------------------------------------------------------------- counting

        float mothJump;
        /// <summary>He caught one that was flying there.</summary>
        void Catch(Vector3 at, bool gold)
        {
            int n = (gold ? MothGoldWorth : MothWorth) * (Golden ? 2 : 1); Earn(n); fx.Play(gold ? "MothGold" : "Moth", 0.7f, 0.08f); fx.Burst(at, gold ? Gold : new Color(0.45f, 0.6f, 1f), gold ? 26 : 10, gold ? 4f : 2.4f, 0.25f, 0.5f);
        }
        /// <summary>Moths he gets, however: into the wallet, on the counter, and every 100 of them give a golden heart.</summary>
        void Earn(int n)
        {
            if (n <= 0) return; GameState.AddMoths(n); mothCount += n; save.runMoths += n; mothFlash = 1.4f; mothJump = 0.35f; save.mothSum += n; if (save.mothSum < 100) return;
            int got = save.mothSum / 100; save.mothSum %= 100; save.golden += got; soulFlash = 1.6f; fx.Play("Chime", 1f); Toast(got == 1 ? "100 moths: a golden heart!" : $"{got * 100} moths: {got} golden hearts!");
        }
        Rect MothBox => new Rect(12f, HeartsY + (ride != null ? 36f : 64f), 46f + 9.5f * GameState.Data.wallet.moths.ToString().Length, 25f);
        /// <summary>A small moth and the number, always there.</summary>
        void MothHud()
        {
            float k = mothJump > 0f ? Mathf.Sin(mothJump / 0.35f * Mathf.PI) : 0f; if (mothJump > 0f && !paused) mothJump -= Time.unscaledDeltaTime * (Event.current.type == EventType.Repaint ? 1f : 0f); var r = MothBox; r.y -= 4f * k; Box(r, new Color(0.07f, 0.12f, 0.2f, 0.62f), 12f); MothIcon(new Vector2(r.x + 18f, r.y + 12.5f), 11f * (1f + 0.35f * k));
            var a = small.alignment; int f = small.fontSize; small.alignment = TextAnchor.MiddleLeft; small.fontSize = 15; Label(new Rect(r.x + 35f, r.y, r.width, 25f), GameState.Data.wallet.moths.ToString(), small, Color.Lerp(Color.white, new Color(1f, 0.85f, 0.35f), k)); small.alignment = a; small.fontSize = f;
        }

        // ---------------------------------------------------------------- the open world

        class WildMoth { public int id; public Vector3 at; public bool gold, gone, air; } readonly List<WildMoth> wild = new List<WildMoth>();
        /// <summary>The old numbers 324 to 452 are the moths through the hollow log and the five lines in the air (Tools/realm/layout.py); the scattered ones before them are gone.</summary>
        const int LogMoths = 324, AirMoths = 336; static readonly int[] AirEnds = { 350, 377, 411, 437, 452 };
        void SetUpWild()
        {
            void Add(int id, Vector3 at, bool gold, bool air) => wild.Add(new WildMoth { id = id, at = at, gold = gold, air = air, gone = save.moths.Contains(id) });
            for (int i = LogMoths; i < moths.Count; i++) { bool end = System.Array.IndexOf(AirEnds, i) >= 0; if (end || (i < AirMoths ? i % 3 == 0 : EndOf(i) % 3 == 0)) Add(i, moths[i].pos, end, i >= AirMoths); }
            // Lines on the ground: to every chest, lookout and drawing, from the side where he comes from.
            foreach (var c in chests) Lead(1000 + c.i * 10, c.pos, 4, c.hidden); for (int i = 0; i < looks.Count; i++) Lead(2000 + i * 10, looks[i].at, 4, false); for (int i = 0; i < sketches.Count; i++) Lead(3000 + i * 10, sketches[i].at, 3, false);
            int EndOf(int i) { foreach (int e in AirEnds) if (i <= e) return e - i; return 1; }
            void Lead(int id, Vector3 to, int n, bool gold)
            {
                Vector2 from = Vector2.zero; float near = 1e9f; foreach (var a in map.areas) { float q = (new Vector2(a.lx - to.x, a.lz - to.z)).sqrMagnitude; if (q < near) { near = q; from = new Vector2(a.lx, a.lz); } }
                float yaw = Mathf.Atan2(from.x - to.x, from.y - to.z) * Mathf.Rad2Deg; List<Vector3> best = null; for (int k = 0; k < 12; k++)
                {
                    float a = yaw + (k % 2 == 0 ? 1f : -1f) * (k + 1) / 2 * 30f; var line = new List<Vector3>(); float h = to.y; for (int i = 0; i < n; i++) { Vector3 p = to + Dir_(a + 6f * Mathf.Sin(i * 1.4f)) * (4.5f + 5.5f * i); p.y = solids.Floor(p.x, p.z, h + 2f); if (p.y < 0.4f || Mathf.Abs(p.y - h) > 2.6f) break; h = p.y; Vector3 q = p + Vector3.up * 0.05f; if (solids.Push(ref q, 0.5f, 1.5f)) continue; line.Add(p + Vector3.up * 1.25f); }
                    if (best == null || line.Count > best.Count) best = line; if (best.Count == n) break;
                }
                for (int i = 0; i < best.Count; i++) Add(id + i, best[i], gold && i == 0, false);
            }
        }
        void WorldMothsNow()
        {
            if (place != Place.Out || Night || ride != null) return; Vector3 eye = cam.transform.position; foreach (var m in wild) { if (m.gone) continue; float d = (m.at - eye).sqrMagnitude; if (d < (m.air ? 62500f : 16900f)) MothAt(m.at, m.gold ? 1.15f : m.air ? 1.25f : 0.85f, m.id * 0.37f, m.gold); }
        }
        void StepWild(Vector3 me, float reach)
        {
            if (Night) return; foreach (var m in wild) { if (m.gone || (m.at - me).sqrMagnitude > reach * reach) continue; m.gone = true; save.moths.Add(m.id); Catch(m.at, m.gold); }
        }
        void AddGlint(Vector3 at, bool gold = false) => bits.Add(new Glint { at = at, gold = gold });
    }
}
