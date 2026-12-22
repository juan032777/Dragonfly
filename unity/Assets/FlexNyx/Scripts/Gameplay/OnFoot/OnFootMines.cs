using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Ember Mines (index8.html f11, w2Tick + fireTick): minecart rides over broken track, rune blocks to bump before a
    /// timer runs out, embers falling from the roof, ember bats that drop on Flex, and a timber shaft to climb.
    /// </summary>
    public partial class OnFootTestLevel
    {
        const float CartSpeed = 430f;
        Minecart cartOn;
        FlexNyx.Data.PropSet minesSet;
        readonly Dictionary<Minecart, Transform> cartViews = new Dictionary<Minecart, Transform>();
        readonly List<(RunePuzzle.Rune r, Transform v)> runeViews = new List<(RunePuzzle.Rune, Transform)>();
        readonly Dictionary<RunePuzzle, Transform> mineDoorViews = new Dictionary<RunePuzzle, Transform>();
        readonly Dictionary<EmberFall.Ember, Renderer> emberViews = new Dictionary<EmberFall.Ember, Renderer>();
        static readonly Color RuneOff = new Color(0.45f, 0.5f, 0.7f), RuneOn = new Color(0.4f, 0.9f, 1f);

        void ClearMinesViews()
        {
            cartOn = null;
            cartViews.Clear(); runeViews.Clear(); mineDoorViews.Clear();
            foreach (var kv in emberViews) if (kv.Value != null) Destroy(kv.Value.gameObject);
            emberViews.Clear();
        }

        /// <summary>Right after Flex's step: the cart carries him along at 430 px/s (HTML sets G.x = px + 430 dt).</summary>
        void StepCarts(float preX)
        {
            foreach (var ct in map.carts)
            {
                if (!ct.on)
                {
                    if (!ct.done && cartOn == null && flex.OnGround && Mathf.Abs(flex.X - ct.x) < 30f && Mathf.Abs(flex.Y - ct.y) < 6f)
                    {
                        ct.on = true; cartOn = ct;
                        Toast("🛤️ Minecart! Tap JUMP over the broken track"); fx.Play("Whoosh", 0.6f, 0.05f);
                    }
                    continue;
                }
                if (flex.Carry > 0f) { ct.on = false; cartOn = null; ct.x = ct.home; ct.y = map.groundY; continue; }   // fell: back to the start
                flex.X = preX + CartSpeed * Dt; flex.Face = 1;
                ct.x = flex.X; ct.y = flex.Y;
                if (flex.X >= ct.end)
                {
                    ct.on = false; ct.done = true; cartOn = null;
                    flex.VY = -520f; flex.OnGround = false;
                    Toast("CRASH! 💥"); fx.Play("Boom", 0.8f, 0.05f);
                    fx.Burst(W(ct.x + 20f, ct.y - 10f), new Color(0.45f, 0.3f, 0.18f), 24, 3f, 0.14f, 0.6f);
                }
            }
        }

        void StepMines(float hy0, float hy1)
        {
            if (!map.mines) return;
            float gy = map.groundY;
            foreach (var z in map.emberFalls)
            {
                z.t -= Dt;
                if (z.t <= 0f && flex.X > z.x0 - 200f && flex.X < z.x1 + 100f)
                {
                    z.t = 0.35f;
                    z.list.Add(new EmberFall.Ember { x = flex.X - 100f + Random.value * 420f, y = 80f - camY, vx = -20f + Random.value * 40f });
                }
                for (int e = z.list.Count - 1; e >= 0; e--)
                {
                    var em = z.list[e];
                    em.y += 140f * Dt; em.x += em.vx * Dt;
                    bool hit = Mathf.Abs(em.x - flex.X) < 12f && em.y > hy0 && em.y < hy1;
                    if (em.y > gy || hit)
                    {
                        z.list.RemoveAt(e);
                        if (emberViews.TryGetValue(em, out var r)) { Destroy(r.gameObject); emberViews.Remove(em); }
                        if (hit && FireHurt() && phase != Phase.Playing) return;
                    }
                }
            }
            foreach (var p in map.runePuzzles)
            {
                foreach (var s in p.runes)
                {
                    if (s.bump > 0f) s.bump -= Dt;
                    float head = flex.Y - tuning.bodyHeight;
                    if (!s.lit && flex.VY <= 60f && Mathf.Abs(flex.X - s.x) < 28f && head <= s.y + 46f && head >= s.y + 28f)
                    {
                        s.lit = true; s.bump = 0.25f;
                        if (p.timer <= 0f) p.timer = RunePuzzle.Limit;
                        flex.VY = Mathf.Max(flex.VY, 80f);
                        fx.Play("Chime", 0.6f, 0.15f); fx.Burst(W(s.x, s.y + 20f), RuneOn, 12, 2f, 0.1f, 0.4f);
                    }
                }
                int lit = 0; foreach (var s in p.runes) if (s.lit) lit++;
                if (lit == 3 && !p.solved) { p.solved = true; p.timer = 0f; Toast("✨ DOOR OPEN!"); fx.Play("Chime", 1f, 0f); }
                if (!p.solved && p.timer > 0f)
                {
                    p.timer -= Dt;
                    if (p.timer <= 0f) { p.timer = 0f; foreach (var s in p.runes) s.lit = false; Toast("⏱️ Too slow!"); fx.Play("Hurt", 0.4f, 0.1f); }
                }
                if (!p.hinted && Mathf.Abs(flex.X - p.door.x) < 720f) { p.hinted = true; Toast("⚡ Bump all three rune blocks before the timer runs out!"); }
                p.open = Mathf.Clamp01(p.open + (p.solved ? 1.2f : -2f) * Dt);
                p.door.y = p.doorY0 - p.open * 470f;
            }
        }

        // ---------------------------------------------------------------- views

        void BuildMinesViews()
        {
            if (!map.mines) return;
            foreach (var ct in map.carts)
            {
                var v = Place("MineCart", levelRoot, ct.x, ct.y, 0.62f, -0.15f);
                if (v == null) { v = Prim(PrimitiveType.Cube, levelRoot, new Color(0.45f, 0.22f, 0.1f)); v.localScale = new Vector3(0.6f, 0.35f, 0.4f); }
                cartViews[ct] = v;
            }
            foreach (var p in map.runePuzzles)
            {
                foreach (var r in p.runes)
                {
                    var v = Stretch("RuneBlock", levelRoot, r.block.x, r.block.y, r.block.w, r.block.h, 0.5f) ?? Box(levelRoot, r.block.x, r.block.y, r.block.w, r.block.h, 0.5f, new Color(0.3f, 0.28f, 0.3f));
                    runeViews.Add((r, v));
                }
                var door = new GameObject("Mine door").transform; door.SetParent(levelRoot, false);
                if (Stretch("MineDoor", door, p.door.x, p.door.y, p.door.w, p.door.h, 0.7f) == null)
                    Box(door, p.door.x, p.door.y, p.door.w, p.door.h, 0.7f, new Color(0.35f, 0.24f, 0.14f));
                mineDoorViews[p] = door;
            }
        }

        void SyncMinesViews()
        {
            if (!map.mines) return;
            float t = Time.time;
            foreach (var kv in cartViews)
            {
                var ct = kv.Key;
                kv.Value.position = ToWorld(ct.x, ct.on ? flex.Y : ct.y, -0.15f);
                kv.Value.gameObject.SetActive(!ct.done);
                kv.Value.rotation = ct.on ? Quaternion.Euler(0f, 0f, Mathf.Sin(t * 30f) * 1.5f) : Quaternion.identity;
            }
            foreach (var (r, v) in runeViews)
            {
                TintCap(v, r.lit ? RuneOn : RuneOff, r.lit ? 2.2f : 0.5f, "rune");
                v.position = ToWorld(r.block.x + r.block.w / 2f, r.block.y + r.block.h - (r.bump > 0f ? Mathf.Sin(r.bump / 0.25f * Mathf.PI) * 8f : 0f), 0f);
            }
            foreach (var kv in mineDoorViews) kv.Value.localPosition = new Vector3(0f, (kv.Key.doorY0 - kv.Key.door.y) / Ppu, 0f);
            foreach (var z in map.emberFalls)
                foreach (var em in z.list)
                {
                    if (!emberViews.TryGetValue(em, out var r)) { r = fx.Glow(levelRoot, FireCol, 0.35f); emberViews[em] = r; }
                    r.transform.position = ToWorld(em.x, em.y, -0.4f);
                }
        }

        void MinesGUI(float w)
        {
            foreach (var p in map.runePuzzles)
                if (!p.solved && p.timer > 0f) GUI.Label(new Rect(0, 136, w, 26), $"⚡ RUNES {Mathf.CeilToInt(p.timer)}s", center);
        }
    }
}
