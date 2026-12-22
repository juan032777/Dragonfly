using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>Enchanted Forest (index8.html e6): moonlight platforms on a rhythm, drifting wisps, three fairy rings and the spirit gate.</summary>
    public partial class OnFootTestLevel
    {
        const float MoonCycle = 3.2f, MoonOn = 2.2f;
        static readonly Color RingOff = new Color(0.67f, 0.6f, 1f), RingOn = new Color(1f, 0.6f, 0.95f), WispCol = new Color(0.47f, 1f, 0.86f);
        float enchT;

        readonly Dictionary<MoonPlat, Transform> moonViews = new Dictionary<MoonPlat, Transform>();
        readonly Dictionary<Wisp, Transform> wispViews = new Dictionary<Wisp, Transform>();
        readonly List<(FairyRings fr, int i, Transform v, Renderer glow)> ringViews = new List<(FairyRings, int, Transform, Renderer)>();
        readonly Dictionary<FairyRings, Transform> spiritViews = new Dictionary<FairyRings, Transform>();

        void ClearEnchViews() { moonViews.Clear(); wispViews.Clear(); ringViews.Clear(); spiritViews.Clear(); enchT = 0f; }

        void StepEnch(float hy0, float hy1)
        {
            enchT += Dt;
            foreach (var f in map.moons)
            {
                float u = ((enchT + f.g * MoonCycle / 2f) % MoonCycle + MoonCycle) % MoonCycle;
                bool on = u < MoonOn;
                f.left = MoonOn - u;
                f.a = Mathf.Clamp01(on ? Mathf.Min(u / 0.2f, 1f) : 1f - (u - MoonOn) / 0.15f);
                f.o.y = on ? f.y0 : 1e6f;
            }
            foreach (var w in map.wisps)
            {
                if (!w.alive) continue;
                w.ph += Dt * 2f;
                float tx = w.hx, ty = w.hy, dx = flex.X - w.x;
                bool chase = Mathf.Abs(dx) < 300f && Mathf.Abs(flex.Y - w.y) < 320f;
                if (chase) { tx = Mathf.Clamp(flex.X, w.hx - 220f, w.hx + 220f); ty = flex.Y - 40f; }
                float vx = tx - w.x, vy = ty - w.y, d = Mathf.Max(1f, Mathf.Sqrt(vx * vx + vy * vy)), sp = Mathf.Min(d, (chase ? 62f : 45f) * Dt);
                w.x += vx / d * sp; w.y += vy / d * sp + Mathf.Sin(w.ph * 1.7f) * 0.4f; w.face = dx < 0f ? 1 : -1;
                if (Mathf.Abs(w.x - flex.X) < 16f && w.y > hy0 - 8f && w.y < hy1 + 6f)
                {
                    if (flex.VY > 0f && flex.Y < w.y + 12f) { Poof(w, "POOF +2"); flex.VY = -480f; flex.OnGround = false; }
                    else if (flex.Carry <= 0f) { if (Hurt() && phase != Phase.Playing) return; }
                }
            }
            foreach (var fr in map.fairyRings)
            {
                int lit = 0;
                for (int i = 0; i < 3; i++)
                {
                    if (flex.OnGround && Mathf.Abs(flex.X - fr.rx[i]) < 36f && Mathf.Abs(flex.Y - fr.ry[i]) < 8f)
                    {
                        if (fr.lit[i] <= 0f) { fx.Play("Chime", 0.45f, 0.25f); fx.Burst(W(fr.rx[i], fr.ry[i] - 20f), RingOn, 12, 2f, 0.1f, 0.5f); }
                        fr.lit[i] = 9f;
                    }
                    else if (!fr.solved) fr.lit[i] = Mathf.Max(0f, fr.lit[i] - Dt);
                    if (fr.lit[i] > 0f) lit++;
                }
                if (!fr.hinted && Mathf.Abs(flex.X - fr.rx[0]) < 260f) { fr.hinted = true; Toast("🌙 Light all three fairy rings at once to open the spirit gate!"); }
                if (!fr.solved && lit == 3) { fr.solved = true; Toast("✨ SPIRIT GATE OPEN!"); fx.Play("Chime", 0.9f, 0f); fx.Burst(W(fr.gate.x + 22f, map.groundY - 260f), new Color(0.8f, 0.6f, 1f), 30, 2.8f, 0.14f, 0.8f); }
                fr.open = Mathf.Clamp01(fr.open + (fr.solved ? 1.2f : -2f) * Dt);
                fr.gate.y = fr.gateY0 - fr.open * 470f;
            }
        }

        void Poof(Wisp w, string msg)
        {
            w.alive = false; moths += 2; Toast(msg);
            fx.Play("Pop", 0.7f, 0.1f); fx.Burst(W(w.x, w.y), WispCol, 16, 2.4f, 0.12f, 0.5f);
        }

        bool BoltHitsWisp(float bx, float by)
        {
            foreach (var w in map.wisps)
                if (w.alive && Mathf.Abs(bx - w.x) < 18f && Mathf.Abs(by - w.y) < 20f) { Poof(w, "ZAP +2"); return true; }
            return false;
        }

        // ---------------------------------------------------------------- views

        void BuildEnchViews()
        {
            foreach (var ax in map.arches) Place("StoneArch", levelRoot, ax, map.groundY, 1.0f, 0.6f);
            foreach (var f in map.moons)
            {
                var v = Stretch("MoonPlatform", levelRoot, f.o.x, f.y0 - 5f, f.o.w, 14f, 0.6f);
                if (v == null) v = Box(levelRoot, f.o.x, f.y0 - 5f, f.o.w, 14f, 0.6f, new Color(0.9f, 0.88f, 1f));
                fx.Glow(v, new Color(0.67f, 0.78f, 1f) * 0.45f, 1.3f).transform.localPosition = new Vector3(0f, 0.5f, 0.6f);
                moonViews[f] = v;
            }
            foreach (var w in map.wisps)
            {
                var v = Place("Wisp", levelRoot, w.x, w.y, 0.32f, -0.2f);
                if (v == null) { v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.9f, 1f, 0.97f)); v.localScale = Vector3.one * 0.2f; }
                var g = fx.Glow(v, WispCol * 0.55f, 2.4f); g.transform.localPosition = new Vector3(0f, 0f, 0.3f);
                wispViews[w] = v;
            }
            foreach (var fr in map.fairyRings)
            {
                for (int i = 0; i < 3; i++)
                {
                    var v = Place("FairyRing", levelRoot, fr.rx[i], fr.ry[i], 1.0f, -0.05f);
                    if (v == null) { v = Prim(PrimitiveType.Cylinder, levelRoot, RingOff); v.localScale = new Vector3(0.7f, 0.01f, 0.2f); v.position = ToWorld(fr.rx[i], fr.ry[i], -0.05f); }
                    TintCap(v, RingOff, 0.6f, "ringcap");
                    var g = fx.Glow(levelRoot, RingOff * 0.3f, 1.2f); g.transform.position = ToWorld(fr.rx[i], fr.ry[i] - 12f, -0.3f);
                    ringViews.Add((fr, i, v, g));
                }
                var gate = new GameObject("Spirit gate").transform; gate.SetParent(levelRoot, false);
                if (Stretch("SpiritGate", gate, fr.gate.x, fr.gate.y, fr.gate.w, fr.gate.h, 0.6f) == null)
                    Box(gate, fr.gate.x, fr.gate.y, fr.gate.w, fr.gate.h, 0.6f, new Color(0.7f, 0.6f, 1f));
                for (int k = 0; k < 6; k++)
                {
                    var anchor = new GameObject("glow").transform; anchor.SetParent(gate, false);
                    anchor.position = ToWorld(fr.gate.x + fr.gate.w / 2f, fr.gate.y + 40f + k * 70f, -0.5f);
                    fx.Glow(anchor, new Color(0.78f, 0.63f, 1f) * 0.4f, 0.9f);
                }
                spiritViews[fr] = gate;
            }
        }

        void SyncEnchViews()
        {
            float t = Time.time;
            foreach (var kv in moonViews)
            {
                var f = kv.Key;
                bool blink = f.left > 0f && f.left < 0.5f && Mathf.Sin(t * 30f) < 0f;
                float a = blink ? 0.35f : f.a;
                // Off: a thin ghost line so the player can see where it will come back.
                var s = kv.Value.localScale;
                kv.Value.localScale = new Vector3(s.x, Mathf.Lerp(0.02f, 0.14f, a), s.z);
            }
            foreach (var kv in wispViews)
            {
                var w = kv.Key;
                kv.Value.gameObject.SetActive(w.alive);
                if (!w.alive) continue;
                kv.Value.position = ToWorld(w.x, w.y, -0.2f);
                kv.Value.rotation = Quaternion.Euler(0f, w.face == 1 ? 180f : 0f, Mathf.Sin(t * 3f + w.ph) * 8f);
            }
            foreach (var rv in ringViews)
            {
                bool on = rv.fr.lit[rv.i] > 0f;
                TintCap(rv.v, on ? RingOn : RingOff, on ? 1.4f : 0.6f, "ringcap");
                LevelFx.SetGlow(rv.glow, on ? RingOn * (0.6f + 0.4f * Mathf.Min(1f, rv.fr.lit[rv.i] / 2f)) : RingOff * 0.3f);
                rv.glow.transform.localScale = Vector3.one * (on ? 1.9f : 1.2f);
                rv.v.rotation = Quaternion.Euler(-32f, 0f, 0f) * Quaternion.Euler(0f, t * (on ? 70f : 12f), 0f);   // tipped toward the camera so the ring reads as a ring
            }
            foreach (var kv in spiritViews)
                kv.Value.localPosition = new Vector3(0f, -(kv.Key.gate.y - kv.Key.gateY0) / Ppu, 0f);
        }
    }
}
