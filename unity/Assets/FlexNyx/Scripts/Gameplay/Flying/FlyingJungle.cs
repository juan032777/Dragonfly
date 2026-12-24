using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Jungle Canopy (e2), hand-placed. Star idea: vines that swing across the way, and fruit Flex can shoot down.
    /// Monkeys throw coconuts (shoot one and it goes back), parrots fly in a V, one vine is really a snake, a dive down a waterfall,
    /// and a rope bridge that comes apart behind them at the end.
    /// </summary>
    public partial class FlyingRules
    {
        /// <summary>A flowering clump on a vine from the canopy, swinging like a pendulum. snake: it hangs still, opens its eyes and drops as Nyx comes near.</summary>
        public class Vine { public float x, len, swing, rate, ph, r = 27f, full; public bool snake, awake; public Transform view; public float A => snake ? 0.05f * Mathf.Sin(ph) : swing * Mathf.Sin(ph); public float Tx => x + Mathf.Sin(A) * len; public float Ty => Mathf.Cos(A) * len; }
        /// <summary>sad: he has just thrown his own banana. hp 0 = knocked off by his own coconut.</summary>
        public class Monkey { public float x, y, vy; public int t, every, thrown; public bool joke, sad, hit; public Transform view; }
        public class Coco { public float x, y, vx, vy, spin; public bool back, banana; public Monkey from; public int life; public Transform view; }
        /// <summary>One plank of the rope bridge. It drops when Nyx has passed; gaps are where it already has.</summary>
        public class Plank { public float x, y, vy; public bool fall; public Transform view; }
        /// <summary>The waterfall: only for the eyes. The wind does the pushing.</summary>
        public class Falls { public float w0, w1, x0, x1; public Transform view; }

        public readonly List<Vine> vines = new List<Vine>(); public readonly List<Monkey> monkeys = new List<Monkey>(); public readonly List<Coco> cocos = new List<Coco>(); public readonly List<Plank> planks = new List<Plank>(); public readonly List<Falls> falls = new List<Falls>();
        public event System.Action<float, float, string> JungleSaid;   // "throw", "bonk", "snake", "banana", "crack"
        public bool IsJungle => levelId == "e2";

        void VineAt(float w, float len, float swing, float rate = 0.030f, float ph = 0f) => Put(w, x => vines.Add(new Vine { x = x, len = len, full = len, swing = swing, rate = rate, ph = ph }));
        void SnakeAt(float w, float len, float full) => Put(w, x => vines.Add(new Vine { x = x, len = len, full = full, snake = true, rate = 0.02f, r = 24f }));
        void MonkeyAt(float w, float y, int every = 95, bool joke = false) => Put(w, x => monkeys.Add(new Monkey { x = x, y = y, every = every, t = every - 45, joke = joke }));
        /// <summary>A ripe fruit: two shots and it bursts into moths. page: something is hidden in it.</summary>
        void FruitAt(float w, float y, float r = 34f, int page = -1) => Put(w, x => pods.Add(new Pod { x = x, y = y, r = r, page = page, ph = w, fruit = true, hp = r > 45f ? 4 : 2 }));
        void Parrots(float w, float y, int side = 2) { ParrotAt(w, y); for (int i = 1; i <= side; i++) { ParrotAt(w + i * 62f, y - i * 44f); ParrotAt(w + i * 62f, y + i * 44f); } }
        void ParrotAt(float w, float y) => Put(w, x => foes.Add(new Foe { kind = FoeKind.Parrot, x = x, y = y, y0 = y, ph = w * 0.02f, hp = 1, r = 15f }));
        void Bridge(float w0, float w1, float y, params (float a, float b)[] gaps) { for (float w = w0; w < w1; w += 38f) { bool open = false; foreach (var g in gaps) open |= w > g.a && w < g.b; if (!open) { float y1 = y + 26f * Mathf.Sin((w - w0) * 0.004f); Put(w, x => planks.Add(new Plank { x = x, y = y1 })); } } }

        void PlanJungle()
        {
            speeds = new List<(float, float)> { (0f, 2.15f), (2600f, 2.3f), (6400f, 2.4f), (9000f, 2.55f), (10600f, 3.1f), (12300f, 3.1f), (12700f, 2.4f), (14600f, 2.55f), (15500f, 2.6f), (16000f, 4.6f), (19600f, 4.6f), (20400f, 2.8f) }; dashFrom = riseFrom = 1e8f; dashTo = riseTo = 2e8f;

            // 1. Safe: fruit to shoot, moths inside. One vine that hangs still, then one that swings slowly.
            Trail(420f, 420f, 760f, 420f, 5, 60f); FruitAt(900f, 420f); FruitAt(1180f, 300f); FruitAt(1290f, 560f);
            Up(1560f, 640f); VineAt(1840f, 300f, 0f); Trail(1760f, 470f, 2000f, 470f, 4, -50f);
            VineAt(2220f, 380f, 0.42f, 0.024f); Trail(2140f, 640f, 2400f, 600f, 4); FruitAt(2560f, 380f);

            // 2. Monkeys. The first is alone and slow; a shot coconut knocks him off his perch.
            Up(2860f, 560f); MonkeyAt(2860f, 500f, 120); FruitAt(3120f, 260f); MothAt(3130f, 420f, true);
            Up(3480f, 610f); MonkeyAt(3480f, 548f, 105); VineAt(3760f, 360f, 0.5f, 0.028f, 1.2f); Trail(3700f, 640f, 3920f, 520f, 4);
            Up(4180f, 500f); MonkeyAt(4180f, 440f, 95); Up(4460f, 650f); OwletAt(4400f, 260f, 50);
            // Page 1: on a ledge of leaves above the way, behind a swinging vine.
            VineAt(4800f, 430f, 0.62f, 0.032f); PageAt(4960f, 110f, 0); MothAt(4880f, 200f); MothAt(4920f, 150f); VineAt(5120f, 330f, 0.4f, 0.03f, 2f); Up(5120f, 660f);
            Parrots(5420f, 380f); Trail(5480f, 620f, 5760f, 620f, 5);
            // The joke: he throws the wrong thing.
            Up(6080f, 600f); MonkeyAt(6080f, 538f, 70, true); Orb(5900f, 360f, PickupKind.SlowMo);

            // 3. The leaf tunnel: vines swing across in turn, and one of them has eyes.
            LanternAt(6420f); float[] ph = { 0f, 1.6f, 3.1f, 4.7f, 0.8f, 2.4f }; for (int i = 0; i < 6; i++) { float w = 6700f + i * 270f; VineAt(w, 420f + (i % 2) * 70f, 0.55f, 0.031f + i * 0.0007f, ph[i]); Up(w + 135f, 690f - (i % 3) * 30f); Trail(w - 40f, 590f - (i % 2) * 60f, w + 130f, 560f, 3); }
            SnakeAt(8480f, 250f, 520f); Trail(8420f, 690f, 8640f, 640f, 4); FruitAt(8760f, 400f, 34f); SnakeAt(9080f, 210f, 470f); Up(9080f, 720f); Parrots(9360f, 460f); WaspAt(9700f, 240f); WaspAt(9760f, 620f);
            // Page 2: inside the biggest fruit in the jungle (four shots).
            Up(10020f, 560f); FruitAt(10020f, 440f, 58f, 1); Orb(10220f, 300f, PickupKind.Ghost);

            // 4. The waterfall. She dives with it, between wet rocks, and pulls up over the pool. Page 3 is behind the water.
            LanternAt(10420f); Put(10700f, x => falls.Add(new Falls { w0 = 10700f, w1 = 12300f })); Trail(10480f, 300f, 10760f, 170f, 5);
            Blow(10820f, 11180f, DownWind * 1.15f); Trail(10800f, 180f, 11240f, 600f, 9); Up(10960f, 690f, 60f); Down(11330f, 440f, 60f); Up(11600f, 560f, 60f); Trail(11260f, 610f, 11520f, 500f, 4); PageAt(11570f, 320f, 2); MothAt(11500f, 400f);
            Blow(11700f, 11960f, DownWind * 1.15f); Down(11960f, 540f, 60f); Trail(11680f, 420f, 12040f, 730f, 7); Blow(12060f, 12300f, UpWind); Trail(12080f, 700f, 12320f, 360f, 6); MothAt(12420f, 330f, true);

            // 5. The twist: they all live here. Monkeys on both sides, vines between.
            FruitAt(12820f, 440f); Up(13080f, 600f); MonkeyAt(13080f, 540f, 90); VineAt(13320f, 400f, 0.6f, 0.033f, 1f); Down(13560f, 260f); Up(13640f, 640f); MonkeyAt(13640f, 578f, 80); Parrots(13880f, 300f, 1); Parrots(13980f, 560f, 1); SnakeAt(14260f, 260f, 560f); Trail(14180f, 720f, 14400f, 690f, 4); OwletAt(14480f, 280f, 40); OwletAt(14480f, 600f, 70);
            Gap(14760f, 430f, 300f); FruitAt(15000f, 430f); Orb(15240f, 400f, PickupKind.Magnet);

            // 6. Finale: the rope bridge. It comes apart behind her, the whole way across.
            LanternAt(15460f); Bridge(15620f, 19700f, 690f, (16900f, 17120f), (17900f, 18160f), (18800f, 19020f)); float[] mid = { 520f, 330f, 560f, 300f, 500f, 380f }; Trail(15700f, 560f, 16200f, 520f, 7);
            for (int i = 0; i < 6; i++) { float w = 16420f + i * 520f; if (i % 2 == 0) { Down(w, mid[i] - 130f * Difficulty.Room); VineAt(w + 260f, 330f, 0.55f, 0.045f, i); } else { Up(w, mid[i] + 150f * Difficulty.Room); } Trail(w - 260f, i == 0 ? 520f : mid[i - 1], w + 60f, mid[i], 7); }
            Trail(19400f, 430f, 19900f, 300f, 8, 40f); for (int i = 0; i < 30; i++) MothAt(20050f + i * 40f, 400f - Mathf.Sin(i * 0.45f) * 150f, i % 10 == 9); CourseLength = 21500f;
        }

        void StepJungle(float s, float nx, float ny, List<Vector2> shots)
        {
            float slow = SlowMo ? 0.4f : 1f; bool safe = Invincible > 0 || Infinite; float hx = nx - 12f, hy = ny - 7f; bool Touch(float x, float y, float r) { float dx = Mathf.Clamp(x, hx, hx + 24f) - x, dy = Mathf.Clamp(y, hy, hy + 14f) - y; return dx * dx + dy * dy < r * r; }
            for (int i = vines.Count - 1; i >= 0; i--)
            {
                var v = vines[i]; v.x -= s; v.ph += v.rate * slow; if (v.snake) { if (!v.awake && v.x < nx + 250f && v.x > nx) { v.awake = true; JungleSaid?.Invoke(v.Tx, v.Ty, "snake"); } if (v.awake) v.len = Mathf.MoveTowards(v.len, v.x < nx - 40f ? v.full * 0.4f : v.full, 5.2f * slow); }
                if (v.Tx < -90f && v.x < -90f) { Removed?.Invoke(v.view); vines.RemoveAt(i); continue; } if (!Touch(v.Tx, v.Ty, v.r * 0.82f)) continue; if (Infinite) { Smash(v.Tx, v.Ty); Removed?.Invoke(v.view); vines.RemoveAt(i); continue; } if (safe) continue; if (GhostArmed) { GhostArmed = false; Invincible = 40; GhostUsed?.Invoke(v.Tx, v.Ty); continue; } LoseLife("vine");
            }
            for (int i = monkeys.Count - 1; i >= 0; i--)
            {
                var m = monkeys[i]; m.x -= s; if (m.hit) { m.vy += 0.25f * slow; m.y += m.vy * slow; } if (m.x < -80f || m.y > gameH + 120f) { Removed?.Invoke(m.view); monkeys.RemoveAt(i); continue; } if (m.hit || m.sad || m.x > gameW - 10f || m.x < nx + 90f || m.thrown >= 4) continue; m.t += SlowMo ? (Frame % 5 < 2 ? 1 : 0) : 1; if (m.t < m.every) continue;
                m.t = 0; m.thrown++; float T = Mathf.Clamp((m.x - nx) / 5.4f, 34f, 70f), g = 0.11f; var c = new Coco { x = m.x - 14f, y = m.y - 34f, from = m, banana = m.joke, vx = (nx + 8f - m.x) / T, life = 0 }; c.vy = (ny - c.y) / T - 0.5f * g * T; cocos.Add(c); if (m.joke) m.sad = true; JungleSaid?.Invoke(m.x, m.y, m.joke ? "banana" : "throw");
            }
            for (int i = cocos.Count - 1; i >= 0; i--)
            {
                var c = cocos[i]; c.life++; c.spin += 0.2f * slow; if (c.back) { float dx = c.from.x - c.x, dy = c.from.y - 20f - c.y, d = Mathf.Sqrt(dx * dx + dy * dy); c.x += dx / d * 11f * slow; c.y += dy / d * 11f * slow; if (d < 16f || c.from.hit) { if (!c.from.hit) { c.from.hit = true; c.from.vy = -5f; RunMoths += 3; Popup?.Invoke(c.x, c.y, "BONK +3", false); AddMoth(c.from.x + 30f, c.from.y - 60f, true); JungleSaid?.Invoke(c.x, c.y, "bonk"); } Removed?.Invoke(c.view); cocos.RemoveAt(i); } continue; }
                c.vy += 0.11f * slow; c.x += c.vx * slow; c.y += c.vy * slow; if (!c.banana && shots != null) for (int k = shots.Count - 1; k >= 0; k--) if (Mathf.Abs(shots[k].x - c.x) < 22f && Mathf.Abs(shots[k].y - c.y) < 22f) { shots.RemoveAt(k); c.back = true; JungleSaid?.Invoke(c.x, c.y, "crack"); break; } if (c.back) continue;
                if (Touch(c.x, c.y, 13f)) { if (c.banana) { RunMoths += 1; Popup?.Invoke(c.x, c.y, "YUM +1", true); Removed?.Invoke(c.view); cocos.RemoveAt(i); continue; } if (!safe) { Removed?.Invoke(c.view); cocos.RemoveAt(i); if (GhostArmed) { GhostArmed = false; Invincible = 40; } else LoseLife("coconut"); continue; } } if (c.y > gameH + 60f || c.x < -60f) { Removed?.Invoke(c.view); cocos.RemoveAt(i); }
            }
            for (int i = planks.Count - 1; i >= 0; i--)
            {
                var p = planks[i]; p.x -= s; if (!p.fall && p.x < nx - 46f) { p.fall = true; if ((i & 3) == 0) JungleSaid?.Invoke(p.x, p.y, "plank"); } if (p.fall) { p.vy += 0.35f * slow; p.y += p.vy * slow; } if (p.x < -60f || p.y > gameH + 80f) { Removed?.Invoke(p.view); planks.RemoveAt(i); continue; } if (!p.fall && !safe && Mathf.Abs(p.x - nx) < 28f && ny + 7f > p.y - 7f && ny - 7f < p.y + 10f) { if (GhostArmed) { GhostArmed = false; Invincible = 60; } else LoseLife("bridge"); }
            }
            for (int i = falls.Count - 1; i >= 0; i--) { var f = falls[i]; f.x0 = nx + f.w0 - Dist; f.x1 = nx + f.w1 - Dist; if (f.x1 < -200f) { Removed?.Invoke(f.view); falls.RemoveAt(i); } }
        }
        void ClearJungle() { foreach (var o in vines) Removed?.Invoke(o.view); foreach (var o in monkeys) Removed?.Invoke(o.view); foreach (var o in cocos) Removed?.Invoke(o.view); foreach (var o in planks) Removed?.Invoke(o.view); foreach (var o in falls) Removed?.Invoke(o.view); vines.Clear(); monkeys.Clear(); cocos.Clear(); planks.Clear(); falls.Clear(); }
#if UNITY_EDITOR
        /// <summary>The test pilot's idea of what else is in the way here: vines where they will be, coconuts, the bridge.</summary>
        float BotJungle(float nx, float ny, float want, float top, float bottom)
        {
            foreach (var p in planks) if (!p.fall && p.x > nx - 60f && p.x < nx + 200f) bottom = Mathf.Min(bottom, p.y - 45f); if (bottom < top + 20f) bottom = top + 20f; want = Mathf.Clamp(want, top, bottom); float best = want, score = -1e9f;
            for (float y = top; y <= bottom; y += 15f)
            {
                // Where she would be on the way there, against where everything will be by then.
                float d = -Mathf.Abs(y - want) * 0.35f - Mathf.Abs(y - ny) * 0.05f; for (int k = 0; k <= 84; k += 4)
                {
                    float at = Mathf.MoveTowards(ny, y, 5f * k); foreach (var v in vines) { float a = v.snake ? 0f : v.swing * Mathf.Sin(v.ph + v.rate * k), len = v.snake ? v.x - Speed * k < nx + 250f || v.awake ? v.full : v.len : v.len, vx = v.x - Speed * k + Mathf.Sin(a) * len, vy = Mathf.Cos(a) * len; if (Mathf.Abs(vx - nx) < 48f && Mathf.Abs(vy - at) < 58f) d -= k < 20 ? 400f : 240f; }
                    foreach (var c in cocos) if (!c.back && !c.banana) { float cx = c.x + c.vx * k, cy = c.y + c.vy * k + 0.055f * k * k; if (Mathf.Abs(cx - nx) < 28f && Mathf.Abs(cy - at) < 40f) d -= 300f; } foreach (var e in foes) if (e.kind == FoeKind.Parrot && Mathf.Abs(e.x - Speed * 1.35f * k - nx) < 34f && Mathf.Abs(e.y0 - at) < 40f) d -= 200f;
                } if (d > score) { score = d; best = y; }
            } return best;
        }
#endif
    }
}
