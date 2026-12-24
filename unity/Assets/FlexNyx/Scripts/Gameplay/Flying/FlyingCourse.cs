using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Hand-placed side-scroll levels (the density pass, claude/level-design-playbook.md). Everything has a fixed place
    /// along the way, like a Mario level, instead of spawning from timers. "W" is how far Nyx has flown in HTML pixels when
    /// the thing reaches her, so the layout plays the same on a tall phone and on a wide screen.
    /// New toys: wind gusts that carry or push Nyx, cocoons Flex shoots open, wasps from behind (with a warning),
    /// 3 hidden sketchbook pages, and a frog that never catches his wasp.
    /// </summary>
    public partial class FlyingRules
    {
        /// <summary>A stretch of wind. force: added to Nyx's vertical speed each step (up is negative).</summary>
        public class Gust { public float w0, w1, x0, x1, force; public Transform view; }
        /// <summary>A silk cocoon: shoot it open. Blocking ones hurt to touch. Holds nothing, a golden moth or a page.</summary>
        public class Pod { public float x, y, r = 34f, ph; public int hp = 2, hurt, page = -1; public bool blocks, golden, fruit; public Transform view; }
        public class Page { public float x, y, ph; public int index; public Transform view; }
        /// <summary>The running joke. act 0-2: on the ground, missing wasps. act 3: blown past above the treetops, tongue stuck to his wasp.</summary>
        public class JokeFrog { public float x, y; public int act, t; public Transform view; }
        /// <summary>Wasps are about to come from behind at this height.</summary>
        public class RearWarning { public float y; public int t; public Transform view; }

        public readonly List<Gust> gusts = new List<Gust>();
        public readonly List<Pod> pods = new List<Pod>();
        public readonly List<Page> pageItems = new List<Page>();
        public readonly List<JokeFrog> jokes = new List<JokeFrog>();
        public readonly List<RearWarning> warnings = new List<RearWarning>();
        /// <summary>Sketchbook pages found this run, one bit each.</summary>
        public int PagesFound { get; private set; }
        public event System.Action<float, float, int> PageFound;
        public event System.Action<float, float, bool> PodOpened;
        public event System.Action<float> RearWarned;

        public bool Course => (IsE1 || IsJungle) && !Boss;
        public float Dist { get; private set; }
        public float CourseLength { get; private set; }
        /// <summary>What the gusts are doing to Nyx this step (add to her vertical speed).</summary>
        public float WindPush { get; private set; }
        /// <summary>0 in the forest, 1 once she has burst out above the treetops (nothing hurts up there).</summary>
        public float Rise { get; private set; }
        /// <summary>0..1: the big gust at her back.</summary>
        public float Tailwind { get; private set; }

        const int RearWarnFrames = 80;
        List<(float w, System.Action<float> make)> plan;
        List<(float w, float speed)> speeds;
        int planAt;
        float dashFrom, dashTo, riseFrom, riseTo;

        // ------------------------------------------------------------ building blocks

        void Put(float w, System.Action<float> make) => plan.Add((w, make));
        /// <summary>A tree from the floor whose crown stops at topY.</summary>
        void Up(float w, float topY, float wide = 46f) => Put(w, x => AddTree(x - wide / 2f, wide, (gameH - topY) / 0.6f, true, false));
        /// <summary>A tree hanging from the canopy down to bottomY.</summary>
        void Down(float w, float bottomY, float wide = 46f) => Put(w, x => AddTree(x - wide / 2f, wide, bottomY / 0.6f, false, false));
        void Gap(float w, float mid, float gap, float wide = 46f) { Down(w, mid - gap / 2f, wide); Up(w, mid + gap / 2f, wide); }
        /// <summary>
        /// A pair of trunks that move as Nyx comes near: they start open pixels wider and shifted by drift, and are in place
        /// well before she reaches them. slams: they crash together just behind her.
        /// </summary>
        void Moving(float w, float mid, float gap, float wide, float open, float drift = 0f, bool slams = false, float from = 330f, float to = 150f)
        {
            void Set(float dy) { var o = trees[trees.Count - 1]; o.slide = dy; o.baseY = o.y; o.slideFrom = from; o.slideTo = to; o.slams = slams; o.y = o.baseY + dy; }
            Put(w, x => { AddTree(x - wide / 2f, wide, (mid - gap / 2f) / 0.6f, false, false); Set(drift - open / 2f); });
            Put(w, x => { AddTree(x - wide / 2f, wide, (gameH - mid - gap / 2f) / 0.6f, true, false); Set(drift + open / 2f); });
        }
        void StepMovingTrunks(float nx)
        {
            foreach (var o in trees)
            {
                if (o.slideFrom <= 0f) continue;
                float d = o.Cx - nx;
                float k = Mathf.Clamp01((o.slideFrom - d) / (o.slideFrom - o.slideTo));
                if (k > 0f && !o.stirred) { o.stirred = true; if (o.bottom) TrunksStir?.Invoke(o.Cx, false); }
                o.y = o.baseY + o.slide * (1f - k * k * (3f - 2f * k));
                if (!o.slams || d > -o.Rx - 30f) continue;
                // Behind her now, so it can't hurt: the two crowns crash together.
                float shut = Mathf.Clamp01((-o.Rx - 30f - d) / 34f);
                if (shut >= 1f && o.stirred && o.bottom && !o.paired) { o.paired = true; TrunksStir?.Invoke(o.Cx, true); }
                o.y += (o.bottom ? -1f : 1f) * shut * shut * 105f;
            }
        }
        /// <summary>Trunks start to move (or, with true, have just crashed together behind Nyx).</summary>
        public event System.Action<float, bool> TrunksStir;

        // ------------------------------------------------------------ checkpoints: lose a life, go back to the last lantern

        public class Lantern { public float w, x; public bool lit; public Transform view; }
        public readonly List<Lantern> lanterns = new List<Lantern>();
        public event System.Action<float> LanternLit;
        /// <summary>A life was lost: Nyx is back at the last lantern (or the start).</summary>
        public event System.Action SentBack;
        bool sendBack;
        float backTo; int backMoths, backSpawned, backCaught;

        void LanternAt(float w) => lanterns.Add(new Lantern { w = w });

        void StepCheckpoints()
        {
            if (sendBack) { sendBack = false; GoBack(); return; }
            foreach (var c in lanterns)
                if (!c.lit && Dist >= c.w)
                {
                    c.lit = true; backTo = c.w; backMoths = RunMoths; backSpawned = MothsSpawned; backCaught = MothsCaught;
                    LanternLit?.Invoke(c.w);
                }
        }

        /// <summary>P's lives rule: one life lost = back to the last lantern, all lives lost = the level from the start.</summary>
        void GoBack()
        {
            ClearAll();
            Dist = backTo; RunMoths = backMoths; MothsSpawned = backSpawned; MothsCaught = backCaught;
            planAt = 0; while (planAt < plan.Count && plan[planAt].w < backTo - 60f) planAt++;
            rearAt = 0; while (rearAt < rearPlan.Count && rearPlan[rearAt].w < backTo) rearAt++;
            Invincible = 90; WindPush = 0f; Rise = 0f; Tailwind = 0f;
            StepCourse(0f, lastNx, gameH * 0.4f, null);   // set out what is around her at once
            SentBack?.Invoke();
        }

        void AddMoth(float x, float y, bool golden) { moths.Add(new Moth { x = x, y = y, ph = x * 0.02f, golden = golden, value = golden ? 5 : 1, trail = !golden }); MothsSpawned++; }
        void MothAt(float w, float y, bool golden = false) => Put(w, x => AddMoth(x, y, golden));
        /// <summary>A trail of n moths from (w0, y0) to (w1, y1), bowed by arch pixels (up is positive).</summary>
        void Trail(float w0, float y0, float w1, float y1, int n, float arch = 0f)
        {
            for (int i = 0; i < n; i++)
            {
                float t = n > 1 ? i / (n - 1f) : 0f;
                MothAt(Mathf.Lerp(w0, w1, t), Mathf.Lerp(y0, y1, t) - Mathf.Sin(t * Mathf.PI) * arch);
            }
        }
        void Blow(float w0, float w1, float force) => Put(w0, x => gusts.Add(new Gust { w0 = w0, w1 = w1, force = force }));
        void WaspAt(float w, float y) => Put(w, x => foes.Add(new Foe { kind = FoeKind.Wasp, x = x, y = y, y0 = y, ph = w * 0.01f, hp = 1, r = 13f }));
        void BeetleAt(float w, float y) => Put(w, x => foes.Add(new Foe { kind = FoeKind.Beetle, x = x, y = y, y0 = y, ph = w * 0.01f, hp = 2, r = 18f }));
        void CocoonAt(float w, float y, bool blocks = false, bool golden = false, int page = -1) =>
            Put(w, x => pods.Add(new Pod { x = x, y = y, blocks = blocks, golden = golden, page = page, ph = w }));
        void PageAt(float w, float y, int index) => Put(w, x => { if ((PagesFound & 1 << index) == 0) pageItems.Add(new Page { x = x, y = y, index = index }); });
        void FrogJoke(float w, int act, float y = -1f) => Put(w, x => jokes.Add(new JokeFrog { x = x, y = y < 0f ? gameH - 20f : y, act = act }));
        void Orb(float w, float y, PickupKind k) => Put(w, x => pickups.Add(new Pickup { kind = k, x = x, y = y }));
        /// <summary>Wasps from behind: when Nyx has flown w, a warning lights up at each height, then they come.</summary>
        void Rear(float w, params float[] ys) => rearPlan.Add((w, ys));
        readonly List<(float w, float[] ys)> rearPlan = new List<(float, float[])>();
        int rearAt;

        // ------------------------------------------------------------ Ancient Forest

        /// <summary>
        /// About 2 min 20 s. Star idea: wind gusts. Learn them safely, use them, squeeze between giant trunks, rest, a wasp
        /// swarm from behind, gusts that push the wrong way, then the big gust carries Nyx up through the canopy.
        /// </summary>
        void PlanAncientForest()
        {
            speeds = new List<(float, float)> { (0f, 2.1f), (2200f, 2.3f), (5700f, 2.35f), (7600f, 2.75f), (8450f, 2.75f), (8700f, 2.35f), (9700f, 2.6f), (12500f, 2.6f), (15800f, 2.6f), (16300f, 5.2f), (18900f, 5.2f), (20200f, 3.3f), (22300f, 3.0f) };

            // 1. Safe start: moths to follow, one easy tree, and an updraft with moths climbing it. Nothing can hurt here but the trees.
            Trail(420f, 400f, 780f, 400f, 5, 60f);
            Up(1000f, 620f);
            Trail(1120f, 560f, 1330f, 730f, 4);
            Blow(1360f, 1700f, UpWind); Trail(1380f, 700f, 1680f, 250f, 7);
            Down(1980f, 300f); Trail(1900f, 420f, 2120f, 430f, 4, -40f);

            // 2. Use it: over a tall tree on the wind, under a hanging one with the wind pushing down. The frog appears.
            Up(2420f, 470f); OwletAt(2550f, 330f, 60);   // the first owlet, alone and in the open
            Blow(2860f, 3130f, UpWind); Trail(2880f, 560f, 3120f, 180f, 6); Up(3230f, 270f); MothAt(3230f, 150f, true);
            Blow(3400f, 3640f, DownWind); Down(3610f, 540f); Trail(3480f, 520f, 3760f, 700f, 5);
            FrogJoke(4020f, 0); Trail(3900f, 560f, 4120f, 480f, 4);
            // Hidden page 1: up in the notch between two hanging trees. Ride the wind up, dive out.
            Down(4330f, 410f); Blow(4440f, 4600f, UpWind); PageAt(4545f, 120f, 0); MothAt(4500f, 300f); Down(4830f, 395f);
            Up(5180f, 510f); BeetleAt(5310f, 340f); Up(5450f, 420f); OwletAt(5560f, 280f);

            // 3. Set piece: the squeeze. Giant trunks closing in, ending in a corridor.
            Orb(5700f, 430f, PickupKind.Ghost);
            // They move: each pair starts wide open, groans and closes in as Nyx comes near, and the later ones crash shut behind her.
            float[] mid = { 450f, 350f, 500f, 610f, 440f, 310f }, gap = System.Array.ConvertAll(SqueezeGaps, g => g * Mathf.Lerp(1f, Difficulty.Room, 0.7f));
            for (int i = 0; i < mid.Length; i++)
            {
                float w = 5960f + i * 340f;
                Moving(w, mid[i], gap[i], 72f, 200f, 0f, i >= 2);
                float next = i + 1 < mid.Length ? mid[i + 1] : 450f;
                Trail(w - 30f, mid[i], w + 250f, Mathf.Lerp(mid[i], next, 0.8f), 4);
            }
            float[] tight = { 440f, 500f, 430f, 490f };
            for (int i = 0; i < 4; i++) { Moving(7990f + i * 135f, tight[i], SqueezeEnd, 72f, 220f, 0f, true); Trail(7960f + i * 135f, tight[i], 8040f + i * 135f, tight[i], 2); }
            MothAt(8530f, 460f, true);

            // 4. Rest: a wind orb and a cloud of moths that fly to her. The frog tries again.
            LanternAt(8640f);
            Put(8760f, x => winds.Add(new Wind { x = x, y = 430f }));
            for (int i = 0; i < 14; i++) MothAt(8800f + i * 34f, 200f + (i * 173) % 460);
            FrogJoke(8950f, 1);
            // Hidden page 2: at the bottom of a pit between two trees. Dive in, climb out.
            Up(9200f, 500f); PageAt(9345f, 790f, 1); MothAt(9290f, 640f); Up(9640f, 500f);

            // 5. Set piece: the swarm from behind. Moths mark the safe height, then Flex gets his own back.
            Orb(9860f, 380f, PickupKind.SlowMo);
            Rear(9980f, 250f, 330f); Trail(10080f, 580f, 10340f, 580f, 5);
            Rear(10420f, 560f, 640f); Trail(10520f, 300f, 10780f, 300f, 5);
            Rear(10880f, 180f, 720f, 270f); Trail(10980f, 500f, 11240f, 500f, 5);
            Rear(11340f, 170f, 290f, 410f, 780f); Trail(11440f, 610f, 11720f, 610f, 5);
            for (int i = 0; i < 2; i++) { WaspAt(12100f + i * 90f, 330f + i * 40f); WaspAt(12100f + i * 90f, 620f - i * 40f); }
            OwletAt(12320f, 280f, 45); OwletAt(12320f, 620f, 85);                               // a pair: one swoops, then the other
            BeetleAt(12700f, 470f); MothAt(12780f, 470f, true);

            // 6. The twist: now the wind pushes the wrong way, and silk blocks the path.
            Blow(12900f, 13180f, UpWind); Down(13150f, 430f); Trail(12960f, 600f, 13220f, 600f, 5);
            Blow(13400f, 13660f, DownWind); Up(13640f, 480f); Trail(13460f, 360f, 13720f, 320f, 5);
            FrogJoke(13950f, 2);
            CocoonAt(14010f, 430f, golden: true);                                              // meet a cocoon where it can't hurt
            Gap(14420f, 450f, 330f); CocoonAt(14420f, 375f, blocks: true); CocoonAt(14420f, 455f, blocks: true); CocoonAt(14420f, 535f, blocks: true);
            Up(14860f, 420f); CocoonAt(14860f, 372f, page: 2); WaspAt(14960f, 200f);           // hidden page 3: inside the one on the treetop
            Blow(15060f, 15260f, UpWind); Gap(15340f, 330f, 290f); Trail(15100f, 480f, 15360f, 330f, 5);
            Blow(15460f, 15640f, DownWind); Gap(15740f, 590f, 290f); Trail(15480f, 430f, 15760f, 590f, 5);

            // 7. Finale. A second lantern first, so a bump in here costs seconds, not the whole second half.
            LanternAt(15880f);
            OwletAt(15830f, 250f, 28); OwletAt(15830f, 450f, 48); OwletAt(15830f, 650f, 68);      // the whole nest turns out before the big wind
            // The big gust. Fast, with a river of moths showing the way, then up through the canopy.
            dashFrom = 16000f; dashTo = 19300f; riseFrom = 18900f; riseTo = 20100f;
            // The gale bends the trees: each gap slides up or down before Nyx gets there, and the moths show where it will stop.
            float[] dashMid = { 450f, 290f, 560f, 340f, 600f }, bend = { 120f, 190f, -190f, 200f, -200f };
            for (int i = 0; i < dashMid.Length; i++)
            {
                float w = 16620f + i * DashStep, from = i == 0 ? 450f : dashMid[i - 1];
                Trail(w - DashStep * 0.7f, Mathf.Lerp(from, dashMid[i], 0.35f), w + 60f, dashMid[i], 8);
                Moving(w, dashMid[i], DashGap * Mathf.Lerp(1f, Difficulty.Room, 0.7f), 60f, 0f, bend[i], false, 480f, 165f);
            }
            // Silk blown across two of the gaps: shoot it open at full speed, or slip past it.
            CocoonAt(16620f + DashStep * 2f, 560f, blocks: true); CocoonAt(16620f + DashStep * 4f, 600f, blocks: true);
            Blow(18640f, 19350f, UpWind * 1.1f); Trail(18560f, 500f, 19300f, 170f, 12);
            Orb(19650f, 330f, PickupKind.Magnet);
            for (int i = 0; i < 44; i++) MothAt(19900f + i * 40f, 355f - Mathf.Sin(i * 0.42f) * 185f, i % 11 == 10);
            FrogJoke(20900f, 3, 330f);
            CourseLength = 22300f;
        }

        // Difficulty of the two set pieces, easy to change: gaps in pixels (Nyx is 12 tall and bobs about 40).
        static readonly float[] SqueezeGaps = { 270f, 250f, 232f, 216f, 205f, 195f };
        const float SqueezeEnd = 190f, DashGap = 235f, DashStep = 425f;

        const float UpWind = -0.68f, DownWind = 0.30f;

        // ------------------------------------------------------------ one frame

        float CourseSpeed()
        {
            for (int i = 1; i < speeds.Count; i++)
                if (Dist < speeds[i].w) return Mathf.Lerp(speeds[i - 1].speed, speeds[i].speed, (Dist - speeds[i - 1].w) / (speeds[i].w - speeds[i - 1].w));
            return speeds[speeds.Count - 1].speed;
        }

        void StartCourse()
        {
            plan = new List<(float, System.Action<float>)>();
            if (IsJungle) PlanJungle(); else PlanAncientForest();
            plan.Sort((a, b) => a.w.CompareTo(b.w));
            planAt = 0; rearAt = 0;
        }

        /// <summary>Scrolls, places what is coming up, and runs the gusts, cocoons, pages and the swarm.</summary>
        float lastNx;
        void StepCourse(float s, float nx, float ny, List<Vector2> shots)
        {
            lastNx = nx;
            Dist += s;
            float ahead = gameW - nx + 220f;   // just off the right edge, tree crowns included
            while (planAt < plan.Count && plan[planAt].w < Dist + ahead) { var e = plan[planAt++]; e.make(nx + e.w - Dist); }

            Rise = Mathf.Clamp01((Dist - riseFrom) / (riseTo - riseFrom));
            Tailwind = Mathf.Clamp01((Dist - dashFrom) / 400f) * Mathf.Clamp01((dashTo + 900f - Dist) / 900f);

            StepMovingTrunks(nx); if (IsJungle) StepJungle(s, nx, ny, shots);
            foreach (var c in lanterns) c.x = nx + c.w - Dist;

            // Wind.
            float push = 0f;
            for (int i = gusts.Count - 1; i >= 0; i--)
            {
                var g = gusts[i];
                g.x0 = nx + g.w0 - Dist; g.x1 = nx + g.w1 - Dist;
                if (nx > g.x0 && nx < g.x1) push += g.force * Mathf.Clamp01(Mathf.Min(nx - g.x0, g.x1 - nx) / (g.force < 0f ? 24f : 70f) + (g.force < 0f ? 0.2f : 0f));
                if (g.x1 < -80f) { Removed?.Invoke(g.view); gusts.RemoveAt(i); }
            }
            if (Rise > 0.4f && ny > gameH * 0.62f) push -= 0.75f;   // the air above the canopy holds her up, clear of the leaves
            WindPush = push;

            // Cocoons: two shots open one.
            for (int i = pods.Count - 1; i >= 0; i--)
            {
                var p = pods[i];
                p.x -= s; p.ph += 0.05f;
                if (p.hurt > 0) p.hurt--;
                if (shots != null)
                    for (int k = shots.Count - 1; k >= 0 && p.hp > 0; k--)
                        if (Mathf.Abs(shots[k].x - p.x) < p.r && Mathf.Abs(shots[k].y - p.y) < p.r + 6f) { shots.RemoveAt(k); p.hp--; p.hurt = 8; if (p.hp > 0) ArmorHit?.Invoke(p.x, p.y); }
                float dx = nx - p.x, dy = ny - p.y;
                bool touch = dx * dx + dy * dy < (p.r + 4f) * (p.r + 4f);
                if (touch && (Infinite || GhostArmed) && p.blocks) p.hp = 0;
                if (p.hp <= 0)
                {
                    PodOpened?.Invoke(p.x, p.y, p.page >= 0);
                    if (p.golden) AddMoth(p.x, p.y, true); if (p.fruit) for (int k = 0; k < (p.r > 45f ? 7 : 4); k++) AddMoth(p.x + 60f + k * 26f, p.y + Mathf.Sin(k * 1.7f) * 46f, false);
                    if (p.page >= 0 && (PagesFound & 1 << p.page) == 0) pageItems.Add(new Page { x = p.x, y = p.y - 30f, index = p.page });
                    Removed?.Invoke(p.view); pods.RemoveAt(i);
                    continue;
                }
                if (touch && p.blocks && Invincible <= 0) { PodOpened?.Invoke(p.x, p.y, false); Removed?.Invoke(p.view); pods.RemoveAt(i); LoseLife("cocoon"); continue; }
                if (p.x < -80f) { Removed?.Invoke(p.view); pods.RemoveAt(i); }
            }

            for (int i = pageItems.Count - 1; i >= 0; i--)
            {
                var p = pageItems[i];
                p.x -= s; p.ph += 0.05f;
                if (Mathf.Abs(nx - p.x) < 34f && Mathf.Abs(ny - p.y) < 34f)
                {
                    PagesFound |= 1 << p.index;
                    PageFound?.Invoke(p.x, p.y, p.index);
                    Removed?.Invoke(p.view); pageItems.RemoveAt(i);
                    continue;
                }
                if (p.x < -60f) { Removed?.Invoke(p.view); pageItems.RemoveAt(i); }
            }

            for (int i = jokes.Count - 1; i >= 0; i--)
            {
                var j = jokes[i]; j.t++;
                j.x -= j.act == 3 ? s * 0.55f : s;      // blown along on the same wind as Nyx, only slower
                if (j.x < -160f) { Removed?.Invoke(j.view); jokes.RemoveAt(i); }
            }

            // The swarm from behind: a warning at the left edge, then three wasps in a row at that height.
            while (rearAt < rearPlan.Count && Dist > rearPlan[rearAt].w)
            {
                foreach (float y in rearPlan[rearAt].ys) warnings.Add(new RearWarning { y = y, t = RearWarnFrames });
                RearWarned?.Invoke(rearPlan[rearAt].ys[0]);
                rearAt++;
            }
            for (int i = warnings.Count - 1; i >= 0; i--)
            {
                var a = warnings[i];
                if (SlowMo && Frame % 5 < 3) continue;
                if (--a.t > 0) continue;
                for (int k = 0; k < 3; k++) foes.Add(new Foe { kind = FoeKind.Wasp, x = -40f - k * 62f, y = a.y, y0 = a.y, ph = k * 0.5f, hp = 1, r = 13f, rear = true });
                Removed?.Invoke(a.view); warnings.RemoveAt(i);
            }
        }

        void ClearCourse()
        {
            ClearJungle();
            foreach (var o in gusts) Removed?.Invoke(o.view);
            foreach (var o in pods) Removed?.Invoke(o.view);
            foreach (var o in pageItems) Removed?.Invoke(o.view);
            foreach (var o in jokes) Removed?.Invoke(o.view);
            foreach (var o in warnings) Removed?.Invoke(o.view);
            foreach (var o in lanterns) { Removed?.Invoke(o.view); o.view = null; }
            gusts.Clear(); pods.Clear(); pageItems.Clear(); jokes.Clear(); warnings.Clear();
        }

#if UNITY_EDITOR
        /// <summary>Test key N: jump to the start of the next section.</summary>
        public void SkipSection()
        {
            if (!Course) return;
            foreach (float w in IsJungle ? new[] { 2650f, 5900f, 8300f, 10380f, 12700f, 15400f, 19500f } : new[] { 2250f, 5650f, 8400f, 9800f, 12750f, 15900f, 18600f, 21400f })
            {
                if (w <= Dist + 50f) continue;
                foreach (var o in trees) Removed?.Invoke(o.view);
                foreach (var o in moths) Removed?.Invoke(o.view);
                foreach (var o in foes) Removed?.Invoke(o.view);
                trees.Clear(); moths.Clear(); foes.Clear(); ClearCourse();
                while (planAt < plan.Count && plan[planAt].w < w) planAt++;
                while (rearAt < rearPlan.Count && rearPlan[rearAt].w < w) rearAt++;
                Dist = w; Invincible = 90;
                return;
            }
        }

        /// <summary>Test pilot: the height to aim for right now. Keeps to the gaps, dodges the swarm, then goes for pages and moths.</summary>
        public float BotTarget(float nx, float ny, bool pages)
        {
            float top = 40f, bottom = gameH - 60f, bestX = 1e9f;
            Page goal = null;
            if (pages) foreach (var p in pageItems) if (p.x > nx - 34f && p.x < nx + 330f) goal = p;
            float look = goal != null ? 100f : 200f;   // going for a page: brave, so only the nearest tree counts
            foreach (var o in trees)
            {
                float reach = o.Rx + 16f;
                if (o.Cx + reach < nx - 12f || o.Cx - reach > nx + look) continue;
                if (o.Cx < bestX - 60f) { top = 40f; bottom = gameH - 60f; bestX = o.Cx; }
                else if (o.Cx > bestX + 60f) continue;
                if (o.bottom) bottom = Mathf.Min(bottom, o.Tip - 34f); else top = Mathf.Max(top, o.Tip + 34f);
            }
            float want = bestX < 1e8f ? (top + bottom) / 2f : ny, near = 1e9f;
            foreach (var m in moths) if (m.x > nx - 5f && m.x < nx + 260f && m.x < near) { near = m.x; want = m.y; }
            foreach (var p in pods) if (p.x > nx && p.x < nx + 420f && (p.blocks || p.page >= 0) && Mathf.Abs(p.y - 455f) < 60f | p.page >= 0) want = p.y + 8f;
            if (goal != null) want = goal.y;
            want = Mathf.Clamp(want, top, bottom);
            foreach (var a in warnings) if (Mathf.Abs(want - a.y) < 70f) want = Dodge();
            foreach (var e in foes) if (e.rear && e.x < nx + 30f && Mathf.Abs(want - e.y0) < 70f) want = Dodge();
            return IsJungle ? BotJungle(nx, ny, want, top, bottom) : want;

            float Dodge()
            {
                float best = want, score = -1f;
                for (float y = 90f; y < gameH - 90f; y += 20f)
                {
                    float d = 1e9f;
                    foreach (var a in warnings) d = Mathf.Min(d, Mathf.Abs(y - a.y));
                    foreach (var e in foes) if (e.rear) d = Mathf.Min(d, Mathf.Abs(y - e.y0));
                    d = Mathf.Min(d, 110f) - Mathf.Abs(y - ny) * 0.05f;
                    if (d > score) { score = d; best = y; }
                }
                return best;
            }
        }
#endif
    }
}
