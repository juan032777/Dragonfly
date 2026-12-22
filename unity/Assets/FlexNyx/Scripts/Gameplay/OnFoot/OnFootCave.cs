using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>Glowshroom Caves (index8.html e13): falling stalactites, bounce mushrooms and the glowshroom door.</summary>
    public partial class OnFootTestLevel
    {
        float preStepVY;   // Flex's VY before this frame's physics (a mushroom on the floor must still bounce him after he lands)

        static readonly Color[] ShroomCols =
        {
            new Color(64f / 255f, 224f / 255f, 1f), new Color(1f, 96f / 255f, 192f / 255f),
            new Color(1f, 208f / 255f, 64f / 255f), new Color(112f / 255f, 1f, 112f / 255f),
        };
        static readonly Color BounceCol = new Color(0.45f, 0.85f, 1f);

        readonly Dictionary<Stalactite, Transform> stalacViews = new Dictionary<Stalactite, Transform>();
        readonly Dictionary<Mush, Transform> mushViews = new Dictionary<Mush, Transform>();
        readonly Dictionary<ShroomPuzzle.Shroom, (Transform v, Renderer glow)> shroomViews = new Dictionary<ShroomPuzzle.Shroom, (Transform, Renderer)>();
        readonly Dictionary<ShroomPuzzle, (Transform door, Renderer[] sockets)> doorViews = new Dictionary<ShroomPuzzle, (Transform, Renderer[])>();
        readonly Dictionary<(Material, Color), Material> tintMats = new Dictionary<(Material, Color), Material>();

        void ClearCaveViews() { stalacViews.Clear(); mushViews.Clear(); shroomViews.Clear(); doorViews.Clear(); }

        bool Landing(float topY, float reach) =>
            (flex.VY > 0f || (preStepVY > 0f && flex.OnGround)) && flex.Y >= topY - reach && flex.Y <= topY + 1f;

        void Launch(float vy) { flex.VY = -vy; flex.OnGround = false; flex.Flutter = true; }

        void StepCave(float hx0, float hx1, float hy0, float hy1)
        {
            foreach (var o in map.stalacs)
            {
                switch (o.state)
                {
                    case 0: if (o.x - flex.X < 95f && o.x - flex.X > -20f) { o.state = 1; o.shake = 0.45f; fx.Play("Crack", 0.35f, 0.2f); } break;
                    case 1: o.shake -= Dt; if (o.shake <= 0f) o.state = 2; break;
                    case 2:
                    {
                        o.vy += 1400f * Dt; o.y += o.vy * Dt;
                        float gs = Surface(o.x, o.y - 40f);
                        if ((!float.IsNaN(gs) && o.y >= gs) || o.y > H + 60f)
                        {
                            o.state = 3;
                            if (!float.IsNaN(gs)) { fx.Play("Crack", 0.6f, 0.15f); fx.Burst(W(o.x, gs - 6f), new Color(0.55f, 0.6f, 0.75f), 14, 2.2f, 0.12f, 0.45f); }
                        }
                        if (o.state == 2 && Mathf.Abs(o.x - flex.X) < 16f && o.y > hy0 && o.y - 34f < hy1 && flex.Carry <= 0f)
                        {
                            o.state = 3; fx.Burst(W(o.x, o.y), new Color(0.55f, 0.6f, 0.75f), 10, 2f, 0.1f, 0.4f);
                            if (Hurt() && phase != Phase.Playing) return;
                        }
                        break;
                    }
                }
            }
            foreach (var m in map.mushes)
            {
                if (m.sq > 0f) m.sq -= Dt;
                if (hx1 > m.x && hx0 < m.x + m.w && Landing(m.y, 24f))
                {
                    Launch(980f); m.sq = 0.25f; fx.Play("Pop", 0.7f, 0.1f);
                    fx.Burst(W(m.x + m.w / 2f, m.y - 20f), BounceCol, 10, 2f, 0.1f, 0.4f);
                }
            }
            foreach (var p in map.shroomPuzzles)
            {
                if (p.flash > 0f) p.flash -= Dt;
                for (int mi = 0; mi < p.sh.Count; mi++)
                {
                    var m = p.sh[mi];
                    if (m.sq > 0f) m.sq -= Dt;
                    if (m.cd > 0f) m.cd -= Dt;
                    if (m.cd > 0f || Mathf.Abs(flex.X - m.x) >= 30f || !Landing(m.y, 38f)) continue;
                    Launch(860f); m.sq = 0.25f; m.cd = 0.4f; fx.Play("Pop", 0.7f, 0.1f);
                    if (p.step >= p.order.Length) continue;
                    if (p.order[p.step] == mi && !m.lit)
                    {
                        m.lit = true; p.step++;
                        fx.Burst(W(m.x, m.y - 40f), ShroomCols[m.col], 16, 2.4f, 0.12f, 0.5f);
                        if (p.step == 4) { Toast("✨ DOOR OPEN!"); fx.Play("Chime", 0.9f, 0f); }
                        else { Toast("✓"); fx.Play("Chime", 0.5f, 0.2f); }
                    }
                    else if (!m.lit)
                    {
                        foreach (var q in p.sh) q.lit = false;
                        p.step = 0; p.flash = 0.5f; fx.Play("Hurt", 0.4f, 0.3f);
                        Toast(p.told ? "✗ wrong order" : "🍄 Bounce on the glowshrooms in the order shown on the door"); p.told = true;
                    }
                }
                if (!p.hinted && Mathf.Abs(flex.X - p.gate.x) < 700f) { p.hinted = true; Toast("🍄 The door shows a pattern. Bounce the glowshrooms in that order!"); }
                p.open = Mathf.Clamp01(p.open + (p.step >= 4 ? 1.2f : -2f) * Dt);
                p.gate.y = p.gateY0 - p.open * 470f;
            }
        }

        // ---------------------------------------------------------------- views

        /// <summary>Re-colours the glowing cap of a GlowShroom (or a door) model; one shared material per colour.</summary>
        void TintCap(Transform t, Color c, float glow, string match = "shroomcap")
        {
            if (t == null) return;
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++)
                {
                    if (ms[i] == null || !ms[i].name.Contains(match)) continue;
                    var key = (ms[i], c * glow);
                    if (!tintMats.TryGetValue(key, out var tm))
                    {
                        tm = new Material(ms[i]);
                        if (tm.HasProperty("_BaseColor")) tm.SetColor("_BaseColor", c);
                        tm.EnableKeyword("_EMISSION"); tm.SetColor("_EmissionColor", c * glow);
                        tintMats[key] = tm;
                    }
                    ms[i] = tm;
                }
                r.sharedMaterials = ms;
            }
        }

        Transform Shroom(float x, float y, float size, Color c, float glow)
        {
            var v = Place("GlowShroom", levelRoot, x, y, size, -0.1f);
            if (v == null)
            {
                v = new GameObject("GlowShroom").transform; v.SetParent(levelRoot, false); v.position = ToWorld(x, y, -0.1f);
                var stem = Prim(PrimitiveType.Cylinder, v, new Color(0.85f, 0.82f, 0.75f)); stem.localScale = new Vector3(0.12f, 0.12f, 0.12f); stem.localPosition = new Vector3(0f, 0.12f, 0f);
                var cap = Prim(PrimitiveType.Sphere, v, c); cap.localScale = new Vector3(size, size * 0.45f, size * 0.8f); cap.localPosition = new Vector3(0f, 0.3f, 0f);
                return v;
            }
            TintCap(v, c, glow);
            return v;
        }

        void BuildCaveViews()
        {
            foreach (var o in map.stalacs)
            {
                var v = Place("Stalactite", levelRoot, o.x, o.y, 0.75f, 0.05f);
                if (v == null) { v = Prim(PrimitiveType.Capsule, levelRoot, new Color(0.45f, 0.42f, 0.55f)); v.localScale = new Vector3(0.2f, 0.4f, 0.2f); }
                stalacViews[o] = v;
                // The rock it hangs from stays put when the tip breaks off and falls.
                var root = Place("Stalactite", levelRoot, o.x, o.y - 100f, 1.9f, 0.15f, 40f);
                if (root != null) root.localScale = new Vector3(1.9f, 3.2f, 1.9f);
            }
            foreach (var m in map.mushes)
            {
                var v = Shroom(m.x + m.w / 2f, m.y, 0.6f, BounceCol, 0.9f);
                fx.Glow(v, new Color(0.3f, 0.7f, 1f, 0.45f), 1.4f).transform.localPosition = new Vector3(0f, 0.45f, 0.3f);
                mushViews[m] = v;
            }
            foreach (var p in map.shroomPuzzles)
            {
                foreach (var m in p.sh)
                {
                    var v = Shroom(m.x, m.y, 0.62f, ShroomCols[m.col], 0.8f);
                    var g = fx.Glow(v, ShroomCols[m.col] * 0.5f, 1.6f); g.transform.localPosition = new Vector3(0f, 0.5f, 0.3f);
                    shroomViews[m] = (v, g);
                }
                var door = new GameObject("Shroom door").transform; door.SetParent(levelRoot, false);
                var dm = Stretch("ShroomDoor", door, p.gate.x, p.gate.y, p.gate.w, p.gate.h, 0.9f);
                if (dm == null) Box(door, p.gate.x, p.gate.y, p.gate.w, p.gate.h, 0.9f, new Color(0.3f, 0.3f, 0.42f));
                // The pattern: four coloured lights down the door, top to bottom in the order to bounce.
                var sockets = new Renderer[4];
                for (int i = 0; i < 4; i++)
                {
                    var c = ShroomCols[p.order[i]];
                    var s = Prim(PrimitiveType.Sphere, door, c);
                    s.localScale = Vector3.one * 0.2f;
                    s.position = ToWorld(p.gate.x + p.gate.w / 2f, p.gate.y + p.gate.h - 330f + i * 58f, -0.5f);
                    var mat = s.GetComponent<Renderer>().material; mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", c * 0.8f);
                    sockets[i] = fx.Glow(s, c * 0.5f, 2.2f);
                }
                doorViews[p] = (door, sockets);
            }
        }

        void SyncCaveViews()
        {
            float t = Time.time;
            foreach (var kv in stalacViews)
            {
                var o = kv.Key;
                kv.Value.gameObject.SetActive(o.state != 3);
                if (o.state == 3) continue;
                float shx = o.state == 1 ? Mathf.Sin(t * 80f) * 2f : 0f;
                kv.Value.position = ToWorld(o.x + shx, o.y, 0.05f);
            }
            foreach (var kv in mushViews)
            {
                float sq = kv.Key.sq > 0f ? Mathf.Sin(kv.Key.sq / 0.25f * Mathf.PI) * 0.35f : 0f;
                kv.Value.localScale = new Vector3(0.6f * (1f + sq), 0.6f * (1f - sq), 0.6f);
            }
            foreach (var p in map.shroomPuzzles)
            {
                foreach (var m in p.sh)
                {
                    if (!shroomViews.TryGetValue(m, out var sv)) continue;
                    float sq = m.sq > 0f ? Mathf.Sin(m.sq / 0.25f * Mathf.PI) * 0.3f : 0f;
                    sv.v.localScale = new Vector3(0.62f * (1f + sq), 0.62f * (1f - sq), 0.62f);
                    float glow = m.lit ? 1f : p.flash > 0f ? 0.1f : 0.35f + 0.1f * Mathf.Sin(t * 3f + m.col);
                    LevelFx.SetGlow(sv.glow, ShroomCols[m.col] * glow);
                    sv.glow.transform.localScale = Vector3.one * (m.lit ? 2.4f : 1.6f);
                }
                if (!doorViews.TryGetValue(p, out var dv)) continue;
                dv.door.localPosition = new Vector3(0f, -(p.gate.y - p.gateY0) / Ppu, 0f);
                for (int i = 0; i < 4; i++)
                {
                    bool on = i < p.step;
                    LevelFx.SetGlow(dv.sockets[i], ShroomCols[p.order[i]] * (on ? 1f : 0.3f + 0.15f * Mathf.Sin(t * 4f - i)));
                    dv.sockets[i].transform.parent.localScale = Vector3.one * (on ? 0.3f : 0.18f);
                }
            }
        }
    }
}
