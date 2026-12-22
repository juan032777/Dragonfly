using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Obsidian Bridges (index8.html f9, fireTick): crumbling stones over lava, lava geysers, rotating fire bars,
    /// rocks only Lava Dash can smash, and the Fire Beetle power-up: 18 s of Lava Dash (run on lava, fire can't hurt you,
    /// most enemies just bounce off you).
    /// </summary>
    public partial class OnFootTestLevel
    {
        const float LavaDashSeconds = 18f;
        float lavaDash;
        Solid lavaFloor;
        readonly Dictionary<Solid, Transform> crumbleViews = new Dictionary<Solid, Transform>();
        readonly Dictionary<Solid, Transform> rockViews = new Dictionary<Solid, Transform>();
        readonly List<(Geyser g, Transform root, List<Renderer> glows, Transform magma)> geyserViews = new List<(Geyser, Transform, List<Renderer>, Transform)>();
        readonly List<(Firebar f, List<Renderer> balls)> firebarViews = new List<(Firebar, List<Renderer>)>();
        readonly Dictionary<FireBeetleItem, Transform> beetleItemViews = new Dictionary<FireBeetleItem, Transform>();
        Renderer dashGlow;

        void ClearObsidianViews()
        {
            lavaDash = 0f; lavaFloor = null;
            crumbleViews.Clear(); rockViews.Clear(); geyserViews.Clear(); firebarViews.Clear(); beetleItemViews.Clear();
            if (dashGlow != null) { Destroy(dashGlow.gameObject); dashGlow = null; }
        }

        /// <summary>Fire damage (vents, trails, fireballs, geysers, fire bars, sparks): none during Lava Dash.</summary>
        bool FireHurt() => lavaDash <= 0f && flex.Carry <= 0f && Hurt();

        void StepObsidian(float hx0, float hx1, float hy0, float hy1)
        {
            if (lavaDash > 0f)
            {
                lavaDash -= Dt;
                if (lavaDash <= 0f) { lavaDash = 0f; if (lavaFloor != null) map.solids.Remove(lavaFloor); lavaFloor = null; Toast("🪲 Lava Dash wore off"); }
                // Smashes breakable rock on contact.
                foreach (var s in map.solids)
                    if (s.kind == SolidKind.BreakRock && !s.broken && hx1 > s.x - 6f && hx0 < s.x + s.w + 6f && hy1 > s.y)
                    {
                        s.broken = true; Toast("SMASH!"); fx.Play("Boom", 0.7f, 0.05f);
                        fx.Burst(W(s.x + s.w / 2f, s.y + 30f), new Color(0.3f, 0.22f, 0.22f), 26, 3f, 0.16f, 0.7f);
                    }
            }
            foreach (var s in map.solids)
            {
                if (s.kind != SolidKind.Crumble) continue;
                if (s.gone > 0f) { s.gone -= Dt; if (s.gone <= 0f) { s.y = s.by; s.st = 0f; } continue; }
                bool on = flex.OnGround && Mathf.Abs(flex.Y - s.y) < 2f && flex.X > s.x - 8f && flex.X < s.x + s.w + 8f;
                if (on || s.st > 0f) s.st += Dt;
                if (s.st > 0.5f)
                {
                    s.gone = 3f; fx.Play("Crack", 0.6f, 0.1f);
                    fx.Burst(W(s.x + 31f, s.by), new Color(0.2f, 0.14f, 0.2f), 14, 2.2f, 0.12f, 0.6f);
                    s.y = H + 400f;
                }
            }
            foreach (var g in map.geysers)
            {
                if (!g.up)
                {
                    g.ph -= Dt;
                    if (g.ph <= 0f && Mathf.Abs(flex.X - g.x) < 420f) { g.up = true; g.vy = -760f; fx.Play("Whoosh", 0.4f, 0.1f); }
                }
                else
                {
                    g.vy += 1300f * Dt; g.by += g.vy * Dt;
                    if (g.by >= g.y) { g.by = g.y; g.up = false; g.ph = 1.6f + Random.value; }
                }
                if (g.up && Mathf.Abs(flex.X - g.x) < 20f && g.by > hy0 - 10f && g.by < hy1 + 10f && FireHurt() && phase != Phase.Playing) return;
            }
            foreach (var f in map.firebars)
            {
                f.a += f.sp * Dt;
                for (int i = 1; i <= f.n; i++)
                {
                    float bx = f.x + Mathf.Cos(f.a) * i * 17f, by = f.y + Mathf.Sin(f.a) * i * 17f;
                    if (bx > hx0 - 7f && bx < hx1 + 7f && by > hy0 - 7f && by < hy1 + 7f) { if (FireHurt() && phase != Phase.Playing) return; break; }
                }
            }
            foreach (var it in map.fireBeetles)
            {
                if (it.got || Mathf.Abs(it.x - flex.X) >= 28f || it.y <= hy0 - 16f || it.y >= hy1 + 14f) continue;
                it.got = true; lavaDash = LavaDashSeconds;
                if (lavaFloor == null) { lavaFloor = new Solid { x = -1000f, y = map.groundY + 28f, w = 1e6f, h = 60f, kind = SolidKind.Ground }; map.solids.Add(lavaFloor); }
                Toast("🪲 LAVA DASH! Run on lava & smash through fire"); fx.Play("Chime", 1f, 0f);
                fx.Burst(W(it.x, it.y), new Color(1f, 0.5f, 0.15f), 30, 3.4f, 0.14f, 0.7f);
            }
        }

        // ---------------------------------------------------------------- views

        void BuildObsidianViews()
        {
            if (!map.fireLook) return;
            float gy = map.groundY;
            foreach (var s in map.solids)
            {
                if (s.kind == SolidKind.Crumble)
                {
                    var v = Stretch("ObsidianSlab", levelRoot, s.x, s.by, s.w, s.h, 0.7f) ?? Box(levelRoot, s.x, s.by, s.w, s.h, 0.7f, new Color(0.12f, 0.08f, 0.14f));
                    crumbleViews[s] = v;
                }
                else if (s.kind == SolidKind.BreakRock)
                    rockViews[s] = Stretch("BreakRock", levelRoot, s.x, s.y, s.w, s.h, 0.8f) ?? Box(levelRoot, s.x, s.y, s.w, s.h, 0.8f, new Color(0.3f, 0.22f, 0.2f));
            }
            foreach (var g in map.geysers)
            {
                var root = new GameObject("Geyser").transform; root.SetParent(levelRoot, false);
                var gl = new List<Renderer>();
                for (int k = 0; k < 6; k++) { var r = fx.Glow(root, Color.Lerp(HotCol, FireCol, k / 6f), 0.9f - k * 0.07f); gl.Add(r); }
                var magma = Place("Magmite", levelRoot, g.x, g.y, 0.55f, -0.3f);
                geyserViews.Add((g, root, gl, magma));
            }
            foreach (var f in map.firebars)
            {
                var balls = new List<Renderer>();
                for (int i = 1; i <= f.n; i++) balls.Add(fx.Glow(levelRoot, FireCol, 0.5f));
                firebarViews.Add((f, balls));
            }
            foreach (var it in map.fireBeetles)
            {
                var v = Place("FireBeetle", levelRoot, it.x, it.y + 14f, 0.6f, -0.1f);
                if (v == null) { v = Prim(PrimitiveType.Sphere, levelRoot, new Color(1f, 0.4f, 0.1f)); v.localScale = Vector3.one * 0.3f; }
                fx.Glow(v, FireCol * 0.6f, 1.6f).transform.localPosition = new Vector3(0f, 0.2f, 0.3f);
                beetleItemViews[it] = v;
            }
            dashGlow = fx.Glow(flexView, FireCol, 1.5f);
            dashGlow.transform.localPosition = new Vector3(0f, 0.3f, 0.3f);
            dashGlow.enabled = false;
        }

        void SyncObsidianViews()
        {
            if (!map.fireLook) return;
            float t = Time.time;
            foreach (var kv in crumbleViews)
            {
                var s = kv.Key; var v = kv.Value;
                v.gameObject.SetActive(s.gone <= 0f);
                float shake = s.st > 0f ? Mathf.Sin(t * 60f) * 2f : 0f;
                v.position = ToWorld(s.x + s.w / 2f + shake, s.by + s.h + s.st * 6f, 0f);
            }
            foreach (var kv in rockViews) kv.Value.gameObject.SetActive(!kv.Key.broken);
            foreach (var (g, root, gl, magma) in geyserViews)
            {
                root.gameObject.SetActive(g.up || g.ph < 0.5f);
                float top = g.by, depth = map.groundY + 30f - top;
                for (int k = 0; k < gl.Count; k++)
                {
                    float y = top + k / (float)gl.Count * Mathf.Max(0f, depth);
                    gl[k].transform.position = ToWorld(g.x + Mathf.Sin(t * 20f + k) * 3f, g.up ? y : map.groundY + 10f, -0.35f);
                    gl[k].enabled = g.up || k == 0;
                }
                if (magma != null) { magma.gameObject.SetActive(g.up); magma.position = ToWorld(g.x, g.by, -0.3f); }
            }
            foreach (var (f, balls) in firebarViews)
                for (int i = 0; i < balls.Count; i++)
                {
                    float r = (i + 1) * 17f;
                    balls[i].transform.position = ToWorld(f.x + Mathf.Cos(f.a) * r, f.y + Mathf.Sin(f.a) * r, -0.4f);
                    LevelFx.SetGlow(balls[i], Color.Lerp(HotCol, FireCol, i / (float)balls.Count) * (0.9f + 0.2f * Mathf.Sin(t * 15f + i)));
                }
            foreach (var kv in beetleItemViews)
            {
                kv.Value.gameObject.SetActive(!kv.Key.got);
                kv.Value.position = ToWorld(kv.Key.x, kv.Key.y + 14f + Mathf.Sin(t * 3f) * 5f, -0.1f);
            }
            if (dashGlow != null)
            {
                bool blink = lavaDash > 0f && lavaDash < 3f && Mathf.Sin(t * 20f) < 0f;
                dashGlow.enabled = lavaDash > 0f && !blink;
            }
        }

        void ObsidianGUI(float w)
        {
            if (lavaDash > 0f) GUI.Label(new Rect(0, 136, w, 26), $"🪲 LAVA DASH {Mathf.CeilToInt(lavaDash)}s", center);
        }
    }
}
