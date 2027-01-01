using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The chase of level 4 (claude/level-4-plan.md, part 5): the forest comes down behind them. Heru doesn't stop, nobody is thrown off; gray trees fall right behind, Nyx calls faster, then up over the giant branches
    /// of the Jungle Canopy with monkeys who throw fruit, and out on top. The way is in WoodsMap.cs (ChaseA, ChaseB).
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these (30 = a metre)

        /// <summary>How fast Heru runs here. Stuck behind something this many seconds: the forest hits them. Seconds between two falling trees, how long one falls, how far behind him it lands.</summary>
        const float ChaseRun = 372f, StuckLong_ = 0.9f, TreeEvery = 0.95f, TreeFalls = 1.05f; static float ChaseCall => Difficulty.Of(1.75f, 1.45f, 1.25f);
        /// <summary>Monkeys: from how far they throw, seconds the fruit flies, seconds between two throws, how many throws.</summary>
        const float FruitFrom = 640f, FruitFlies = 1.05f; static float FruitEvery => Difficulty.Of(2.6f, 1.9f, 1.5f); const int FruitMany = 2;

        // ----------------------------------------------------------------

        bool Chased => woodsOn && wm != null && SX > wm.last + 200f; class Fall_ { public Transform tree, stump; public float t = 99f, z, h, lean; } readonly List<Fall_> falls_ = new List<Fall_>(); float fallNext, hangT;
        static readonly string[] Worried = { "Log! LOG! Jump!", "DUCK! Duck, duck, duck!", "Thorns! DASH! DASH!", "HOLE! JUMP!", "Up! UP! Jump!", "HAND! Jump!", "Fruit! Shoot it!" };

        void ResetChase() { foreach (var f in falls_) { f.t = 99f; f.tree.gameObject.SetActive(false); f.stump.gameObject.SetActive(false); } fallNext = 0.6f; hangT = 0f; heruSt.runSpeed = Chased ? ChaseRun : HeruRun; }
        void StepWoodsChase(float dt)
        {
            if (!Chased || film != null) return; if (falls_.Count == 0) for (int i = 0; i < 5; i++) { var f = new Fall_ { tree = InW(i % 2 == 0 ? "GrayTree" : "GrayTreeB", Vector3.zero, 0f, 1.15f, woodMat), stump = InW("GrayStump", Vector3.zero, 0f, 1.15f, woodMat) }; f.tree.gameObject.SetActive(false); f.stump.gameObject.SetActive(false); InkNew(f.tree); InkNew(f.stump); falls_.Add(f); }
            if (sf.Carry <= 0f && (fallNext -= dt) <= 0f) { fallNext = TreeEvery * Random.Range(0.8f, 1.2f); Fall_ f = falls_[0]; foreach (var q in falls_) if (q.t > f.t) f = q; float z = SX - 35f; if (wm.Pit(z)) z -= 190f; f.t = 0f; f.z = z; f.h = wm.Floor(z); f.lean = Random.Range(-24f, 24f); f.tree.gameObject.SetActive(true); f.stump.gameObject.SetActive(true); fx.Play("Crack", 0.8f, 0.2f); }
            foreach (var f in falls_) { if (f.t > 6f) { if (f.tree.gameObject.activeSelf) { f.tree.gameObject.SetActive(false); f.stump.gameObject.SetActive(false); } continue; } bool was = f.t < TreeFalls; f.t += dt; float u = Mathf.Clamp01(f.t / TreeFalls), a = 84f * u * u; if (f.t > TreeFalls) a = 84f - 4f * Mathf.Abs(Mathf.Sin((f.t - TreeFalls) * 9f)) * Mathf.Exp(-(f.t - TreeFalls) * 4f); Vector3 at = SW(f.z, f.h, -2.6f); f.stump.position = at; f.tree.SetPositionAndRotation(at + Vector3.up * 0.5f, Quaternion.Euler(a, f.lean * 0.4f, 0f) * Quaternion.Euler(0f, f.lean * 7f, 0f)); if (was && f.t >= TreeFalls) { fx.Play("Boom", 0.9f, 0.15f); shake = Mathf.Max(shake, 0.55f); for (int i = 0; i < 3; i++) fx.Burst(SW(f.z + 90f + 90f * i, f.h + 12f, 0.6f), new Color(0.62f, 0.6f, 0.74f), 14, 5f, 0.5f, 1f); } }
            if (Mathf.Repeat(woodsT, 0.09f) < dt) fx.Mote(SW(SX + Random.Range(-260f, 260f), SH + Random.Range(200f, 420f), Random.Range(-3f, 2f)), new Vector3(0f, -5f, -2f), new Color(0.55f, 0.55f, 0.75f), 0.3f, 1.6f);
            // He hangs behind something: the forest catches up.
            if (sf.Carry > 0f || Mathf.Abs(sf.VX) > 130f || safeT > 0.6f) { hangT = 0f; return; } hangT += dt; if (hangT < StuckLong_) return; hangT = 0f; foreach (var t in wm.things) if (!t.broken && t.s != null && t.x + t.w > SX - 10f && t.x < SX + 90f) { Smash(t); break; } WoodsHit("Don't stop! Keep running!", -1f);
        }
        /// <summary>A hit in the chase: it costs a heart, and he stumbles on. Nobody falls off.</summary>
        void ChaseHit(string words) { woodsLost++; fx.Burst(SW(SX, SH + 40f, 0.5f), new Color(1f, 0.8f, 0.4f), 18, 4f, 0.3f, 0.5f); sf.VX *= 0.5f; shake = 0.6f; fx.Play("BirdCry", 0.4f, 0.1f); Hurt(words); }

        // ---------------------------------------------------------------- monkeys

        void StepMonkey(WFoe f, float dt)
        {
            float d = f.x - SX; f.v.SetPositionAndRotation(SW(f.x, f.h, -0.4f), Quaternion.Euler(0f, d > 0f ? 150f : 30f, 0f)); if (f.s == 3) return; bool oops = f.of.k == WoodsMap.K.Banana;
            switch (f.s)
            {
                case 0: f.rig?.Play("Idle", 0.2f); if (d < FruitFrom && d > 120f && f.i < FruitMany) { f.s = 1; f.t = 0f; f.i++; f.rig?.Restart(oops ? "Oops" : "Throw", 0.1f); f.deep = 0f; } break;
                case 1:
                    if (f.deep == 0f && f.t > 15f / 24f) { f.deep = 1f; var fr = NewFoe(oops ? W_.Banana : W_.Fruit, f.of, f.x - 12f, f.h + 36f); if (oops) { fr.vx = 40f; fr.vh = 130f; fx.Play("Fid5", 0.7f, 0.1f); } else { float T = FruitFlies, tx = SX + Mathf.Max(sf.VX, 200f) * T * 0.98f, th = wm.Floor(tx) + 44f; fr.vx = (tx - fr.x) / T; fr.vh = (th - fr.h) / T + 0.5f * 900f * T; fx.Play("Whoosh", 0.45f, 0.1f); } }
                    if (oops) { if (f.t > 40f / 24f) { f.s = 3; f.rig?.Play("OopsStay", 0.2f); if (TellOnce(30)) Say("Nyx", "Was that his lunch?"); } } else if (f.t > FruitEvery) f.s = 0; break;
            }
        }
        void StepFruit(WFoe f, float dt)
        {
            f.vh -= 900f * dt; f.x += f.vx * dt; f.h += f.vh * dt; f.spin += 420f * dt; f.ball.SetPositionAndRotation(SW(f.x, f.h, 0.1f), Quaternion.Euler(f.spin, 30f, 0f)); float g = wm.Floor(f.x); if (f.s == 2)
            {
                foreach (var m in wFoes) if (m.k == W_.Monkey && m.of == f.of && m.s != 3 && Mathf.Abs(m.x - f.x) < 60f && Mathf.Abs(m.h + 20f - f.h) < 70f) { m.s = 3; m.rig?.Restart("Hit", 0.05f); hangs.Add((m, 1f)); fx.Play("Boing", 0.9f); fx.Play("Star", 0.5f); fx.Burst(SW(m.x, m.h + 20f, 0.5f), Gold, 22, 5f, 0.35f, 0.8f); Fill(Charge_Soul, null, SW(m.x, m.h)); EndFoe(f); return; } if (f.t > 1.6f) EndFoe(f); return;
            }
            if (f.k == W_.Fruit && Meets(f, 9f, -10f, 10f)) { FruitPop(f); if (!Dashing) WoodsHit("Splat! Shoot the fruit back", -1f); return; } if (f.h < g + 8f && !wm.Pit(f.x)) { if (f.k == W_.Banana) { f.h = g + 8f; f.vh = Mathf.Abs(f.vh) * 0.45f; f.vx *= 0.6f; if (f.t > 5f) EndFoe(f); } else FruitPop(f); } else if (f.h < g - 400f) EndFoe(f);
        }
        readonly List<(WFoe, float)> hangs = new List<(WFoe, float)>();
        void StepHangs(float dt) { for (int i = hangs.Count - 1; i >= 0; i--) { var (m, t) = hangs[i]; t -= dt; if (!wFoes.Contains(m)) { hangs.RemoveAt(i); continue; } if (t <= 0f) { m.rig?.Play("Hang", 0.25f); hangs.RemoveAt(i); } else hangs[i] = (m, t); } }
        void FruitPop(WFoe f) { fx.Play("Pop", 0.8f, 0.1f); fx.Burst(SW(f.x, f.h, 0.4f), new Color(1f, 0.55f, 0.3f), 22, 5f, 0.35f, 0.7f); EndFoe(f); }
        /// <summary>Shot back: it flies home.</summary>
        void FruitBack(WFoe f) { if (f.s == 2 || f.k != W_.Fruit) return; WFoe m = null; foreach (var q in wFoes) if (q.k == W_.Monkey && q.of == f.of) m = q; fx.Play("Ting", 0.9f, 0.05f); fx.Burst(SW(f.x, f.h, 0.4f), Gold, 12, 4f, 0.3f, 0.5f); f.s = 2; f.t = 0f; if (m == null) { f.vx = 400f; f.vh = 300f; return; } float T = 0.55f; f.vx = (m.x - f.x) / T; f.vh = (m.h + 20f - f.h) / T + 0.5f * 900f * T; }

        // ---------------------------------------------------------------- out on top

        void FilmTop()
        {
            float x0 = SX / 30f, h0 = wm.Floor(wm.top - 60f) / 30f; ClearFoes(); int say = 0, beat = 0; float stop = wm.top / 30f - 6f; const float Long = 20.5f; WoodsFilm(Long, (t, dt) =>
            {
                WoodsLight(); woodsT += dt; StepChaseFilm(dt); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } bool Beat(int n, float at) { if (dt > 0f && beat == n && t >= at) { beat++; return true; } return false; } Vector3 her = ST(0f, h0, Mathf.Lerp(x0, stop, S(0f, 1.1f, t))), down = her + new Vector3(1.0f, 0f, 3.4f); bool off = t > 2.2f, away = t > 15.0f; if (Beat(0, 0.7f)) { heruRig?.Restart("Skid", 0.08f); fx.Play("Whoosh", 0.6f); shake = 0.3f; } if (Beat(1, 2.0f)) fx.PlayMusic("HeruStarlight", 1.5f);
                HeruAt(her, t < 2.6f ? 0f : 8f, t < 0.7f ? "Gallop" : t < 1.6f ? null : t < 11.8f ? "Idle" : t < 13.4f ? null : "BowStay", 0.25f, 1.6f); if (Beat(2, 11.8f)) heruRig?.Restart("Bow", 0.25f); if (Beat(3, 15.0f)) { fx.Play("Star", 0.9f); fx.Play("Chime", 0.9f); } float fade = S(15.0f, 16.6f, t); heruView.localScale = Vector3.one * (2.65f * (1f - fade)); heruHalo.transform.localScale = Vector3.one * Mathf.Lerp(14f, 2f, fade); LevelFx.SetGlow(heruHalo, new Color(0.34f, 0.30f, 0.16f) * (away ? 1f - S(16f, 17.4f, t) : 1f)); LevelFx.SetGlow(heruHalo2, new Color(0.30f, 0.27f, 0.20f) * (1f - fade));
                if (dt > 0f && away && t < 17f) for (int i = 0; i < 6; i++) fx.Mote(her + new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.2f, 3f), Random.Range(-2f, 2f)), new Vector3(0f, Random.Range(1f, 4f), Random.Range(-1f, 1f)), Gold, Random.Range(0.25f, 0.5f), 1.8f);
                if (!off) { heruSeat ??= heruRig?.Bone("seat"); seatLean = t < 1f ? 18f : 2f; safeT = 0f; SeatFlex(); walk.Position = flexView.position; } else { float w = Mathf.Clamp01((t - 2.2f) / 0.45f); FlexAt(Vector3.Lerp(her + new Vector3(0.9f, 1f, 0.6f), down, w), t < 14.8f ? 180f : 120f, w < 1f ? "Fall" : "Idle"); } Vector3 nyx = Vector3.Lerp(ST(-0.5f, h0 + 9f, stop + 9f), ST(-1.6f, h0 + 5.4f, stop + 2.6f), S(2.5f, 4.2f, t)) + Vector3.up * 0.15f * Mathf.Sin(t * 2f); NyxAbove(nyx, t < 14.8f ? 196f : 170f);
                Line(0, 3.4f, "Flex", "That boy. Who is he?"); Line(1, 6.0f, "Heru", "Not here. Something is listening."); Line(2, 9.4f, "Nyx", "Who are you talking to?"); Shot(ST(17.5f - 2.5f * S(2f, 5f, t), h0 + 3.2f, Mathf.Lerp(her.z - WoodsO.z, stop + 1.6f, S(0.5f, 2.5f, t))), ST(0f, h0 + 3.0f, Mathf.Lerp(her.z - WoodsO.z, stop + 1.6f, S(0.5f, 2.5f, t))), 44f); woodsBlack = S(Long - 0.7f, Long - 0.05f, t);
            }, () => { woodsBlack = 0f; glance = 0f; film = null; heruView.localScale = Vector3.one * 2.65f; FinishWoods(); });
        }
        void StepChaseFilm(float dt) { foreach (var f in falls_) if (f.t > 1.5f) { f.tree.gameObject.SetActive(false); f.stump.gameObject.SetActive(false); } }
        void FinishWoods() { StepOutOfWoods(); black = 1f; }
    }
}
