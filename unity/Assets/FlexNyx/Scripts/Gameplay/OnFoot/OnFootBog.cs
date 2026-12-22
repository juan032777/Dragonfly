using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Frog Bog's rules (the layout is in OnFootBogMap.cs, the looks in OnFootBogViews.cs), plus two things every reworked
    /// on-foot level shares: checkpoints and hidden sketchbook pages.
    /// P's lives rule (Dec 22): lose one life and Nyx carries Flex back to the last checkpoint; lose them all and the level
    /// starts over. Levels without checkpoints keep the old rule until their own rework.
    /// </summary>
    public partial class OnFootTestLevel
    {
        float checkX, checkY, backFade;
        int pagesFound;

        void ResetBog()
        {
            checkX = 120f; checkY = map.groundY; backFade = 0f; pagesFound = 0;
        }

        /// <summary>A life was lost: back to the last checkpoint, with what is ahead of it set up again.</summary>
        void BackToCheckpoint()
        {
            flex.SafeX = checkX; flex.SafeY = checkY;
            flex.Silk = 0f; flex.Respawn();
            backFade = 1f;
            cam = Mathf.Max(0f, checkX - screenW * tuning.camLeadFraction); nyxX = checkX; nyxY = checkY - 140f;
            foreach (var f in map.bigFrogs) if (f.sx[0] > checkX - 200f) f.Reset();
            foreach (var s in map.spiders) if (s.x > checkX - 40f) s.got = false;
            foreach (var p in map.perches) if (p.x > checkX) p.got = false;
            foreach (var s in map.skimmers) if (s.go && s.trig > checkX) { s.go = false; s.alive = false; }
            timeLeft = Mathf.Max(timeLeft, 90f);
        }

        void StepBog(float hy0, float hy1)
        {
            if (backFade > 0f) backFade = Mathf.Max(0f, backFade - Dt * 1.6f);

            foreach (var c in map.checkpoints)
                if (!c.lit && flex.X > c.x && flex.OnGround)
                {
                    c.lit = true; checkX = c.x; checkY = c.y;
                    fx.Play("Chime", 0.9f, 0f); fx.Burst(W(c.x, c.y - 130f), new Color(1f, 0.85f, 0.4f), 26, 3f, 0.15f, 0.8f);
                    Toast("Checkpoint!");
                }

            foreach (var p in map.pages)
                if (!p.got && Mathf.Abs(p.x - flex.X) < 34f && p.y > hy0 - 22f && p.y < hy1 + 14f)
                {
                    p.got = true; pagesFound |= 1 << p.index;
                    int n = (pagesFound & 1) + (pagesFound >> 1 & 1) + (pagesFound >> 2 & 1);
                    fx.Play("Chime", 1f, 0f); fx.Burst(W(p.x, p.y), new Color(1f, 0.86f, 0.45f), 34, 3.4f, 0.16f, 0.9f);
                    Toast("A page from Flex's sketchbook!  " + n + " of 3");
                }

            foreach (var h in map.hiddenBlocks)
                if (!h.found && flex.VY < 0f && flex.X + 11f > h.x && flex.X - 11f < h.x + h.w && hy0 < h.y + h.h && hy0 > h.y + h.h - 26f)
                {
                    h.found = true; flex.VY = 60f; flex.Y = h.y + h.h + (hy1 - hy0);
                    map.solids.Add(h.solid = new Solid { x = h.x, y = h.y, w = h.w, h = h.h, kind = SolidKind.Block });
                    if (h.page >= 0) map.pages.Add(new FootPage { x = h.x + h.w / 2f, y = h.y - 42f, index = h.page });
                    fx.Play("MothGold", 0.9f, 0f); fx.Burst(W(h.x + h.w / 2f, h.y), new Color(1f, 0.85f, 0.4f), 18, 2.6f, 0.13f, 0.6f);
                }

            foreach (var f in map.bigFrogs)
            {
                float mid = f.m.x + f.m.w / 2f;
                if (f.justLeapt) { fx.Play("Croak", 0.8f, 0.08f); fx.Play("Whoosh", 0.4f, 0.1f); fx.Burst(W(mid, f.m.y + 60f), new Color(0.55f, 0.85f, 0.8f), 14, 2.6f, 0.13f, 0.5f); }
                if (f.justLanded) { fx.Play("Pop", 0.6f, 0.1f); fx.Burst(W(mid, f.m.y + 60f), new Color(0.55f, 0.85f, 0.8f), 16, 2.8f, 0.13f, 0.5f); }
            }

            foreach (var g in map.smugLogs)
            {
                if (!g.started && Mathf.Abs(flex.X - g.x) < 330f) g.started = true;
                if (!g.started) continue;
                float was = g.t; g.t += Dt;
                if (g.t > 7.5f) g.t = 0f;
                if (was < 4.1f && g.t >= 4.1f && Mathf.Abs(flex.X - g.x) < 700f) { fx.Play("Croak", 0.7f, 0f); fx.Burst(W(g.x, g.y), new Color(0.7f, 0.9f, 0.9f), 20, 2f, 0.12f, 0.8f); }
            }

            foreach (var p in map.frogLogs) StepFrogLog(p);
        }

        void StepFrogLog(FrogLog p)
        {
            var log = p.log;
            bool flexOn = log.stood; log.stood = false;
            log.prevX = log.x; log.prevY = log.y;
            bool near = flex.X > log.x - 90f && flex.X < log.x + log.w + 90f;
            int line = 0;
            foreach (var f in p.frogs)
            {
                float px = f.x, py = f.y;
                if (f.onLog)
                {
                    if (f.jumpT < 1f)
                    {
                        // The hop onto the log.
                        f.jumpT = Mathf.Min(1f, f.jumpT + Dt / 0.5f);
                        float tx = log.x + 46f + f.slot * 70f;
                        f.x = Mathf.Lerp(f.jx, tx, f.jumpT); f.y = Mathf.Lerp(f.jy, log.y, f.jumpT) - Mathf.Sin(f.jumpT * Mathf.PI) * 70f;
                        if (f.jumpT >= 1f) { fx.Play("Pop", 0.6f, 0.1f); p.sat = 0.35f; }
                    }
                    else f.y = log.y;
                    continue;
                }
                if (!f.following)
                {
                    f.hop += Dt;
                    if (Mathf.Abs(f.x - flex.X) < 48f && Mathf.Abs(f.y - flex.Y) < 60f)
                    {
                        f.following = true;
                        fx.Play("Croak", 0.7f, 0.2f); fx.Burst(W(f.x, f.y - 20f), new Color(1f, 0.9f, 0.4f), 10, 2f, 0.1f, 0.5f);
                        Toast("The little frog wants to come along!");
                    }
                    continue;
                }
                if (near && !p.solved)
                {
                    f.onLog = true; f.slot = p.On - 1; f.jumpT = 0f; f.jx = f.x; f.jy = f.y;
                    fx.Play("Croak", 0.5f, 0.25f);
                    continue;
                }
                // Hops along behind Flex, one after the other.
                line++;
                float want = flex.X - flex.Face * 44f * line;
                float gap = want - f.x;
                if (Mathf.Abs(gap) > 6f) { f.x += Mathf.Clamp(gap * 5f, -330f, 330f) * Dt; f.hop += Dt * 7.5f; }
                float floor = FrogFloor(f.x, flex.Y);
                f.y += ((float.IsNaN(floor) ? flex.Y : floor) - Mathf.Abs(Mathf.Sin(f.hop)) * 26f - f.y) * 0.3f;
            }

            // The log settles by how many are sitting on it; Flex alone only makes it bob.
            int sitting = 0; foreach (var f in p.frogs) if (f.onLog && f.jumpT >= 1f) sitting++;
            float target = p.topY + sitting * 17f + (flexOn ? 7f : 0f);
            log.y += (target - log.y) * 0.06f; log.baseY = log.y;
            if (flexOn && sitting < 3 && !p.hinted) { p.hinted = true; Toast("The gate moved a little... the log isn't heavy enough"); }
            if (sitting >= 3 && !p.solved) { p.solved = true; fx.Play("LevelStart", 0.8f, 0f); fx.Burst(W(p.gate.x + 22f, map.groundY - 90f), new Color(1f, 0.85f, 0.4f), 30, 3.2f, 0.15f, 0.8f); Toast("Three frogs, one heavy log. The gate opens!"); }
            float open = p.solved ? 1f : sitting * 0.07f + (flexOn ? 0.05f : 0f);
            p.open += (open - p.open) * 0.05f;
            p.gate.y = p.gateY0 - p.open * 250f;
        }

        /// <summary>The surface a little frog hops on at x, near the height y.</summary>
        float FrogFloor(float x, float y)
        {
            float best = float.NaN, d = 90f;
            foreach (var s in map.solids) if (map.IsSolid(s) && s.kind != SolidKind.Gate && x > s.x && x < s.x + s.w && Mathf.Abs(s.y - y) < d) { d = Mathf.Abs(s.y - y); best = s.y; }
            foreach (var m in map.movers) if (x > m.x && x < m.x + m.w && Mathf.Abs(m.y - y) < d) { d = Mathf.Abs(m.y - y); best = m.y; }
            return best;
        }

#if UNITY_EDITOR
        /// <summary>The test bot's moves for the riding frogs: hop on, stay put while he carries you, walk off at the end.</summary>
        Vector2? AutoBog(bool holdNow)
        {
            foreach (var f in map.bigFrogs)
            {
                float mid = f.m.x + f.m.w / 2f, dx = mid - flex.X;
                if (f.m.rider && flex.OnGround)
                {
                    if (f.Last && !f.Flying) return null;
                    return new Vector2(Mathf.Abs(dx) > 8f ? Mathf.Clamp(dx / 30f, -1f, 1f) : 0f, 0f);
                }
                if (f.Last || dx < -30f || dx > 230f || Mathf.Abs(f.sy[0] - flex.Y) > 330f) continue;
                if (f.at != 0 || f.Flying) return Vector2.zero;    // wait for him to come home
                if (flex.OnGround && !holdNow && dx < 165f) { input.JumpEvents.Add(true); autoHold = 12; }
                return new Vector2(Mathf.Clamp(dx / 45f, -1f, 1f), 0f);
            }
            return map.checkpoints.Count > 0 ? AutoPads(holdNow) : null;
        }

        float padX0, padX1, padY; bool padAim;

        /// <summary>Careful jumping for reworked levels: walk to the edge, jump, and steer down onto the middle of the next platform.</summary>
        Vector2? AutoPads(bool holdNow)
        {
            if (flex.Climb != null || flex.Silk > 0f && AnchorAhead()) { padAim = false; return null; }
            if (flex.OnGround)
            {
                padAim = false;
                float here0 = flex.X - 1f, here1 = flex.X + 1f;
                bool grew = true;
                while (grew)   // everything joined to what he stands on, at the same height
                {
                    grew = false;
                    Tops((x0, x1, y) => { if (Mathf.Abs(y - flex.Y) < 14f && x0 <= here1 + 6f && x1 >= here0 - 6f && (x0 < here0 - 0.5f || x1 > here1 + 0.5f)) { here0 = Mathf.Min(here0, x0); here1 = Mathf.Max(here1, x1); grew = true; } });
                }
                if (here1 - flex.X > 60f) return null;                 // plenty of floor: the ordinary bot handles it
                float best = 1e9f;
                Tops((x0, x1, y) =>
                {
                    float gap = x0 - here1;
                    if (x1 < here1 + 30f || gap > 330f || y < flex.Y - 215f || y > flex.Y + 700f) return;
                    float cost = Mathf.Max(0f, gap) + (y > flex.Y + 60f ? 260f : 0f) + (y < flex.Y - 60f ? 40f : 0f) + (x1 - x0 < 50f ? 40f : 0f);
                    if (cost < best) { best = cost; padX0 = x0; padX1 = x1; padY = y; }
                });
                if (best > 1e8f) return null;
                float need = padX0 - here1;
                if (need < 8f && padY > flex.Y - 6f) return new Vector2(1f, 0f);
                foreach (var f in map.frogs) if (f.alive && f.air && f.x > padX0 - 60f && f.x < padX1 + 60f) return Vector2.zero;   // let the frog come down first
                if (!holdNow && flex.X > here1 - 16f)
                {
                    input.JumpEvents.Add(true); padAim = true;
                    autoHold = padY < flex.Y - 90f || need > 190f ? 22 : need > 95f || padY < flex.Y - 30f ? 14 : 7;
                }
                return new Vector2(1f, 0f);
            }
            if (!padAim) return null;
            // In the air: the nearest comfortable spot on the platform he picked.
            float inset = Mathf.Min(30f, (padX1 - padX0) / 2f), goal = Mathf.Clamp(flex.X + 20f, padX0 + inset, padX1 - inset), dx = goal - flex.X;
            foreach (var m in map.movers) if (Mathf.Abs(m.ax - padX0) < 2f) padY = m.y;
            if (!holdNow && flex.VY > 40f && autoAirJumps == 0 && (flex.Y > padY - 12f || dx > 120f && flex.Y > padY - 70f)) { input.JumpEvents.Add(true); autoHold = 12; autoAirJumps++; }
            return new Vector2(Mathf.Clamp((dx - flex.VX * 0.1f) / 26f, -1f, 1f), 0f);
        }

        void Tops(System.Action<float, float, float> visit)
        {
            foreach (var s in map.solids) if (map.IsSolid(s) && s.x < flex.X + 700f && s.x + s.w > flex.X - 60f) visit(s.x, s.x + s.w, s.y);
            foreach (var o in map.oneWays) if (o.x < flex.X + 700f && o.x + o.w > flex.X - 60f) visit(o.x, o.x + o.w, o.y);
            foreach (var m in map.movers) if (!m.drop && m.x < flex.X + 700f && m.x + m.w > flex.X - 60f) visit(m.x, m.x + m.w, m.y);
        }

        bool AnchorAhead()
        {
            foreach (var a in map.anchors) if (a.x > flex.X - 40f && a.x < flex.X + 330f) return true;
            return false;
        }
#endif
    }
}
