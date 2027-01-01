using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Who lives in level 4's woods (claude/level-4-plan.md): roly beetles that go down like bowling pins, red-eyed owlets with acorns (and Gerald, who falls off everything), gray hands out of the ground,
    /// shadow moths that sit on Heru and make his light small. Where they stand is in WoodsMap.cs. A hit on Heru throws Flex off, on foot it costs a heart (WoodsHit).
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these (30 = a metre)

        /// <summary>Beetles in a row, metres between them, how fast they come; the acorn: how far ahead it starts to roll, its speed.</summary>
        static int BeetleMany => Difficulty.Of(3, 4, 5); const float BeetleGap = 54f, BeetlePace = 26f, AcornFrom = 560f; static float AcornPace => Difficulty.Of(110f, 150f, 190f);
        /// <summary>A gray hand: seconds of red light before it comes, seconds it stays, shots it takes. Shadow moths: how many, how fast, how much light each one takes.</summary>
        const float HandWarn = 1.5f, HandStays = 3.2f, HandHp = 3f; static int MothMany => Difficulty.Of(2, 3, 3); const float MothPace = 300f, MothTakes = 0.27f;

        // ----------------------------------------------------------------

        enum W_ { Beetle, Owlet, Gerald, Hand, Moth, Acorn, Monkey, Fruit, Banana } static readonly int[] WoodBig = { 21, 22, 22, 24, 20, -1, 23, -1, -1 }; static readonly float[] WoodSize = { 0.9f, 1.15f, 1.15f, 1f, 0.5f, 1f, 1.5f, 1f, 1f };
        class WFoe { public W_ k; public WoodsMap.Thing of; public float x, h, vx, vh, t, hp = 1f, spin, deep; public int s, i; public Transform v, ball; public CharacterRig rig; public Mark mark; public Renderer glow; public bool over; }
        readonly List<WFoe> wFoes = new List<WFoe>(); readonly Dictionary<W_, Stack<WFoe>> wPool = new Dictionary<W_, Stack<WFoe>>();

        WFoe NewFoe(W_ k, WoodsMap.Thing of, float x, float h)
        {
            if (!wPool.TryGetValue(k, out var pool)) wPool[k] = pool = new Stack<WFoe>(); WFoe f = null; if (pool.Count > 0) { var o = pool.Pop(); f = new WFoe { v = o.v, rig = o.rig, ball = o.ball, glow = o.glow }; }
            else { f = new WFoe { v = new GameObject(k.ToString()).transform }; f.v.SetParent(woodsRoot, false); f.v.localScale = Vector3.one * WoodSize[(int)k]; if (WoodBig[(int)k] >= 0) f.rig = WoodBody(f.v, WoodBig[(int)k], woodsMat); if (k == W_.Beetle) f.ball = InW("BeetleBall", Vector3.zero, 0f, 1.05f, woodsMat); if (k == W_.Acorn) f.ball = InW("WoodAcorn", Vector3.zero, 0f, 1.05f, woodsMat); if (k == W_.Fruit) f.ball = InW("JungleFruit", Vector3.zero, 0f, 2.1f, woodsMat); if (k == W_.Banana) f.ball = InW("JungleBanana", Vector3.zero, 0f, 2.1f, woodsMat); if (k == W_.Hand) f.glow = fx.Glow(woodsRoot, Color.black, 5f); InkNew(f.v); if (f.ball != null) { InkNew(f.ball.parent == woodsRoot ? f.ball : f.ball); } }
            f.k = k; f.of = of; f.x = x; f.h = h; f.v.gameObject.SetActive(true); if (f.ball != null) f.ball.gameObject.SetActive(k == W_.Acorn || k == W_.Fruit || k == W_.Banana); if (f.glow != null) { f.glow.gameObject.SetActive(true); LevelFx.SetGlow(f.glow, Color.black); } var me = f; f.mark = new Mark { pos = SW(x, h + 20f), r = k == W_.Hand ? 1.3f : k == W_.Fruit ? 1.25f : k == W_.Moth ? 0.8f : 0.75f, inside = true, foe = true, live = () => woodsOn && !me.over && CanShoot(me), hit = (p, d) => ShotFoe(me, p) }; AddWoodMark(f.mark); wFoes.Add(f); return f;
        }
        void EndFoe(WFoe f) { f.over = true; marks.Remove(f.mark); woodMarks.Remove(f.mark); f.v.gameObject.SetActive(false); if (f.ball != null) f.ball.gameObject.SetActive(false); if (f.glow != null) f.glow.gameObject.SetActive(false); wFoes.Remove(f); wPool[f.k].Push(f); }
        void ClearFoes() { while (wFoes.Count > 0) EndFoe(wFoes[0]); woodsDim = 1f; }
        void ResetFoes() { ClearFoes(); foreach (var t in wm.things) { t.t = 0f; if (t.k >= WoodsMap.K.Beetles) t.broken = t.x < SX - 60f; } }

        /// <summary>Somebody comes to life when Flex gets near.</summary>
        void WakeFoes()
        {
            foreach (var t in wm.things)
            {
                if (t.k < WoodsMap.K.Beetles || t.broken || t.t > 0f || t.x > SX + 1000f || t.x < SX - 200f) continue; t.t = 1f; float h = wm.Floor(t.x + 30f);
                switch (t.k)
                {
                    case WoodsMap.K.Beetles: for (int i = 0; i < BeetleMany; i++) { var b = NewFoe(W_.Beetle, t, t.x + 60f + i * BeetleGap, h); b.i = i; b.rig?.Play("Walk", 0f); } break;
                    case WoodsMap.K.Owlet: { var o = NewFoe(W_.Owlet, t, t.x + 110f, h); o.rig?.Play("Idle", 0f); var a = NewFoe(W_.Acorn, t, t.x + 72f, h + 16f); a.deep = 0f; break; }
                    case WoodsMap.K.Gerald: { var g = NewFoe(W_.Gerald, t, t.x + 90f, h + 96f); g.rig?.Play("GeraldHop", 0f); break; }
                    case WoodsMap.K.Hand: { var g = NewFoe(W_.Hand, t, t.x + 20f, h); g.hp = HandHp; g.v.gameObject.SetActive(false); break; }
                    case WoodsMap.K.Monkey: case WoodsMap.K.Banana: NewFoe(W_.Monkey, t, t.x + 30f, h + 150f); break;
                    case WoodsMap.K.Moths: for (int i = 0; i < MothMany; i++) { var m = NewFoe(W_.Moth, t, t.x + 120f + i * 60f, h + 190f + 40f * (i % 2)); m.i = i; m.hp = 1f; m.rig?.Play("Fly", 0f); } break;
                }
            }
        }
        bool CanShoot(WFoe f) => f.k == W_.Fruit ? f.s == 0 : f.k == W_.Banana ? false : f.k == W_.Monkey ? f.s < 3 && f.of.k == WoodsMap.K.Monkey : f.k == W_.Hand ? f.s == 2 || f.s == 3 : f.k == W_.Gerald ? false : f.k == W_.Beetle || f.k == W_.Owlet || f.k == W_.Acorn ? f.s == 0 || f.s == 1 && f.k != W_.Beetle : f.s == 0;
        void ShotFoe(WFoe f, float power)
        {
            f.hp -= Mathf.Max(0.5f, power); fx.Play("Crack", 0.4f, 0.2f); switch (f.k) { case W_.Beetle: Bowl(f, walk.Yaw < 90f ? 1f : -1f, 0.55f); break; case W_.Acorn: BreakAcorn(f); break; case W_.Owlet: OwletOff(f, 1f); break; case W_.Fruit: FruitBack(f); break; case W_.Monkey: f.s = 3; f.rig?.Restart("Hit", 0.05f); hangs.Add((f, 1f)); fx.Play("Boing", 0.7f); break; case W_.Moth: MothOff(f); break; case W_.Hand: if (f.hp <= 0f) HandOff(f); else f.rig?.Restart("Hit", 0.05f); break; }
        }

        // ---------------------------------------------------------------- how they go

        /// <summary>A beetle is hit: it curls up and rolls off, and whoever it meets rolls too.</summary>
        void Bowl(WFoe f, float side, float power) { if (f.s > 0) return; f.s = 1; f.t = 0f; f.vx = side * (300f + 210f * power + 30f * f.i); f.vh = 190f + 130f * power + 40f * (f.i % 2); f.deep = 0f; f.spin = 0f; f.ball.gameObject.SetActive(true); f.v.gameObject.SetActive(false); fx.Sing("Pop", 0.8f, 0.8f + 0.12f * f.i); fx.Play("Boing", 0.5f, 0.1f); fx.Burst(SW(f.x, f.h + 20f, 0.4f), Gold, 12, 5f, 0.3f, 0.5f); Fill(Charge_Soul, null, SW(f.x, f.h + 20f)); }
        const int Charge_Soul = FlexNyx.Save.Charge.Soul;
        void BreakAcorn(WFoe f) { if (f.s > 1) return; f.s = 2; fx.Play("Crack", 0.9f, 0.1f); fx.Burst(SW(f.x, f.h, 0.4f), new Color(0.75f, 0.5f, 0.28f), 24, 6f, 0.35f, 0.7f); f.hp = 0f; }
        void OwletOff(WFoe f, float side) { if (f.s > 2) return; f.s = 3; f.t = 0f; f.vx = side * 260f; f.vh = 420f; f.rig?.Play("Flail", 0.05f); fx.Play("Fid" + Random.Range(0, 8), 0.8f, 0.1f); fx.Burst(SW(f.x, f.h + 20f, 0.4f), new Color(0.8f, 0.7f, 0.95f), 18, 4f, 0.3f, 0.8f); Fill(Charge_Soul, null, SW(f.x, f.h + 20f)); }
        void MothOff(WFoe f) { if (f.s > 1) return; f.s = 2; f.t = 0f; f.vx = -sf.Face * 120f + Random.Range(-60f, 60f); f.vh = 200f; f.rig?.Restart("Burn", 0.04f); fx.Burst(SW(f.x, f.h, 0.5f), Gold, 16, 4f, 0.35f, 0.7f); fx.Play("Spark", 0.6f, 0.1f); Fill(Charge_Soul, null, SW(f.x, f.h)); }
        void HandOff(WFoe f) { if (f.s >= 4) return; f.s = 4; f.t = 0f; f.rig?.Restart("Sink", 0.08f); fx.Play("Hiss", 0.7f); fx.Burst(SW(f.x, f.h + 30f, 0.5f), new Color(0.65f, 0.62f, 0.72f), 22, 5f, 0.4f, 0.8f); Fill(Charge_Soul, null, SW(f.x, f.h + 40f)); }
        /// <summary>The dash burns whatever sits on Heru.</summary>
        void BurnMoths() { foreach (var f in wFoes.ToArray()) if (f.k == W_.Moth && (f.s == 1 || f.s == 0 && Mathf.Abs(f.x - SX) < 130f && Mathf.Abs(f.h - SH) < 170f)) MothOff(f); }

        bool Meets(WFoe f, float half, float low, float high) { float mine = OnHeru ? 30f : 11f, tall = OnHeru ? sf.Low > 0f ? 50f : 84f : 54f; return sf.Carry <= 0f && Mathf.Abs(SX - f.x) < mine + half && SH < f.h + high && SH + tall > f.h + low; }
        void StepFoes(float dt, float wasH)
        {
            WakeFoes(); StepHangs(dt); int cling = 0; for (int n = wFoes.Count - 1; n >= 0; n--)
            {
                if (n >= wFoes.Count) continue; var f = wFoes[n]; f.t += dt; if (f.x < SX - 1500f || f.x > SX + 2600f) { EndFoe(f); continue; } float yaw = SX < f.x ? 168f : 12f; f.mark.pos = SW(f.x, f.h + (f.k == W_.Hand ? 45f : f.k == W_.Acorn || f.k == W_.Fruit || f.k == W_.Moth ? 0f : 15f), f.k == W_.Moth ? 0.6f : 0f); switch (f.k)
                {
                    case W_.Beetle:
                        if (f.s == 0)
                        {
                            if (Mathf.Abs(SX - f.x) < 700f) f.x -= BeetlePace * dt; f.v.SetPositionAndRotation(SW(f.x, f.h), Quaternion.Euler(0f, 180f, 0f)); if (!Meets(f, 17f, 0f, 20f)) break; if (Dashing) { Bowl(f, sf.Face, 1f); shake = Mathf.Max(shake, 0.25f); } else if (sf.VY > 60f && wasH > f.h + 12f) { Bowl(f, 1f, 0.2f); sf.VY = -430f; sf.OnGround = false; } else { WoodsHit("Roly beetles! Dash into them", -1f); if (!woodsOn || inBlack != null) return; }
                        }
                        else
                        {
                            f.vh -= 1300f * dt; f.x += f.vx * dt; f.h += f.vh * dt; float g = wm.Floor(f.x); bool pit = wm.Pit(f.x); if (f.h < g && !pit) { f.h = g; f.vh = Mathf.Abs(f.vh) * 0.5f; } f.spin += f.vx * dt * 4f; f.ball.SetPositionAndRotation(SW(f.x, f.h + 13f, f.deep), Quaternion.Euler(f.spin, 0f, 0f)); f.deep = Mathf.MoveTowards(f.deep, 1.5f * (f.i % 2 == 0 ? 1f : -1f), dt * 1.2f);
                            foreach (var o in wFoes) if (o.k == W_.Beetle && o.s == 0 && o.of == f.of && Mathf.Abs(o.x - f.x) < 34f) { Bowl(o, Mathf.Sign(f.vx), 1f); if (o.i == BeetleMany - 1) { fx.Play("Star", 0.9f); if (TellOnce(10)) Toast("Strike!"); } break; } if (f.t > 2.2f || f.h < g - 300f) EndFoe(f);
                        }
                        break;
                    case W_.Acorn:
                        if (f.s == 2) { EndFoe(f); break; } if (f.s == 0) { if (!Thrower(f)) { EndFoe(f); break; } } else { f.x += f.vx * dt; f.spin += f.vx * dt * 3.6f; float g = wm.Floor(f.x); if (wm.Pit(f.x)) { f.vh -= 1300f * dt; f.h += f.vh * dt; if (f.h < g - 400f) { EndFoe(f); break; } } else { f.h = Mathf.MoveTowards(f.h, g + 16f, 420f * dt); } foreach (var t in wm.things) if (!t.broken && t.s != null && t.k == WoodsMap.K.Log && Mathf.Abs(t.x + t.w * 0.5f - f.x) < 42f) { BreakAcorn(f); break; } if (f.s == 2) { EndFoe(f); break; } }
                        f.ball.SetPositionAndRotation(SW(f.x, f.h), Quaternion.Euler(f.spin, 0f, 0f)); if (f.s == 1 && Meets(f, 14f, -14f, 14f)) { if (Dashing) { BreakAcorn(f); EndFoe(f); } else { BreakAcorn(f); EndFoe(f); WoodsHit("An acorn! Jump over it", -1f); if (!woodsOn || inBlack != null) return; } } break;
                    case W_.Owlet:
                        f.v.rotation = Quaternion.Euler(0f, f.s >= 3 ? 90f : yaw, 0f); if (f.s == 0 && Mathf.Abs(SX - f.x) < AcornFrom) { f.s = 1; f.t = 0f; f.rig?.Restart("Push", 0.1f); } if (f.s == 1 && f.t > 13f / 24f) { f.s = 2; fx.Play("Roll", 0.5f); foreach (var a in wFoes) if (a.k == W_.Acorn && a.of == f.of && a.s == 0) { a.s = 1; a.vx = SX < f.x ? -AcornPace : AcornPace; } } if (f.s == 2 && f.t > 1f) f.rig?.Play("Hop", 0.2f);
                        if (f.s < 3) { f.v.position = SW(f.x, f.h); if (Meets(f, 12f, 0f, 30f)) { if (Dashing) OwletOff(f, sf.Face); else if (sf.VY > 60f && wasH > f.h + 18f) { OwletOff(f, 1f); sf.VY = -430f; sf.OnGround = false; } else { WoodsHit("Ouch! That owlet means it", -1f); if (!woodsOn || inBlack != null) return; } } } else { f.vh -= 1100f * dt; f.x += f.vx * dt; f.h += f.vh * dt; f.v.position = SW(f.x, f.h, 1.2f); f.v.rotation = Quaternion.Euler(f.t * 300f, 90f, 0f); if (f.t > 1.8f) EndFoe(f); } break;
                    case W_.Gerald:
                        // He hops on his branch, loses it, and sits there seeing stars. He never hurts anybody.
                        if (f.s == 0 && Mathf.Abs(SX - f.x) < 330f) { f.s = 1; f.t = 0f; f.rig?.Restart("Fall", 0.1f); fx.Play("Fid3", 0.8f); } if (f.s == 1 && f.t > 0.7f) { f.s = 2; f.vh = 60f; f.rig?.Play("Flail", 0.1f); } if (f.s == 2) { f.vh -= 900f * dt; f.h += f.vh * dt; float g = wm.Floor(f.x); if (f.h <= g) { f.h = g; f.s = 3; fx.Play("Boing", 0.9f); fx.Play("Pop", 0.6f); fx.Burst(SW(f.x, g + 10f, 0.6f), new Color(0.7f, 0.7f, 1f), 16, 3f, 0.3f, 0.7f); f.rig?.Play("Dizzy", 0.1f); if (TellOnce(11)) Say("Nyx", "That's Gerald."); } } f.deep = f.s >= 2 ? 1.1f : -0.3f; f.v.SetPositionAndRotation(SW(f.x, f.h, f.deep), Quaternion.Euler(0f, f.s >= 2 ? 90f : 130f, 0f)); break;
                    case W_.Monkey: StepMonkey(f, dt); break;
                    case W_.Fruit: case W_.Banana: StepFruit(f, dt); if (!woodsOn || inBlack != null) return; break;
                    case W_.Hand: StepHand(f, dt); if (!woodsOn || inBlack != null) return; break;
                    case W_.Moth:
                        if (f.s == 0)
                        {
                            bool near = Mathf.Abs(f.x - SX) < 620f; Vector2 to = new Vector2(SX + (f.i - 1) * 24f - 8f, SH + 86f) - new Vector2(f.x, f.h); if (near && OnHeru) { Vector2 v = to.normalized * (MothPace + Mathf.Abs(sf.VX) * 0.5f); f.vx = Mathf.Lerp(f.vx, v.x + 60f * Mathf.Sin(f.t * 5f + f.i), 3f * dt); f.vh = Mathf.Lerp(f.vh, v.y + 90f * Mathf.Sin(f.t * 7f + f.i * 2f), 3f * dt); } else { f.vx = Mathf.Lerp(f.vx, 0f, 2f * dt); f.vh = 30f * Mathf.Sin(f.t * 2.4f + f.i); } f.x += f.vx * dt; f.h += f.vh * dt; f.v.SetPositionAndRotation(SW(f.x, f.h, 0.6f), Quaternion.Euler(0f, yaw + 20f, 0f)); f.rig?.Play("Fly", 0.2f); if (Dashing && Mathf.Abs(f.x - SX) < 100f && Mathf.Abs(f.h - SH - 50f) < 90f) { MothOff(f); break; } if (near && OnHeru && to.magnitude < 34f) { f.s = 1; f.t = 0f; f.rig?.Play("Cling", 0.15f); fx.Play("Hiss", 0.5f, 0.1f); }
                        }
                        else if (f.s == 1) { if (!OnHeru) { f.s = 2; f.t = 0f; f.vx = -80f; f.vh = 160f; break; } cling++; f.x = SX - (24f - 26f * f.i) * sf.Face; f.h = SH + 70f - 6f * f.i; f.v.SetPositionAndRotation(heruView.position + heruView.rotation * new Vector3(0.45f, 2.05f - 0.2f * f.i, 0.9f - 1.05f * f.i), heruView.rotation * Quaternion.Euler(0f, 90f, -24f)); }
                        else { f.x += f.vx * dt; f.h += f.vh * dt; f.v.position = SW(f.x, f.h, 1f); if (f.t > 0.85f) EndFoe(f); } break;
                }
            }
            if (cling > 0 && TellOnce(12)) { tip = "Dash burns them off!"; tipT = 4f; } if (!Inner) woodsDim = Mathf.MoveTowards(woodsDim, 1f - MothTakes * Mathf.Min(cling, 3), dt * (cling > 0 ? 0.8f : 1.8f));
        }
        bool Thrower(WFoe a) { foreach (var o in wFoes) if (o.k == W_.Owlet && o.of == a.of && o.s < 2) return true; return a.s > 0; }
        void StepHand(WFoe f, float dt)
        {
            float d = f.x - SX; Vector3 at = SW(f.x, f.h); f.glow.transform.SetPositionAndRotation(at + new Vector3(1.4f, 0.35f, 0f), cam.transform.rotation); f.glow.transform.localScale = new Vector3(5.2f, 2.2f, 1f); float red = 0f; switch (f.s)
            {
                case 0: if (d < Mathf.Max(260f, Mathf.Abs(sf.VX) * (HandWarn + 0.35f)) && d > -60f) { f.s = 1; f.t = 0f; fx.Play("Hum", 0.6f); } break;
                case 1: red = 0.8f + 0.3f * Mathf.Sin(f.t * 15f); if (Mathf.Repeat(f.t, 0.1f) < dt) fx.Mote(at + new Vector3(0.6f, 0.1f, Random.Range(-1f, 1f)), Vector3.up * 1.6f, new Color(1f, 0.25f, 0.3f), 0.3f, 0.7f); if (f.t > HandWarn) { f.s = 2; f.t = 0f; f.v.gameObject.SetActive(true); f.rig?.Restart("Rise", 0f); fx.Play("Crack", 0.9f); shake = Mathf.Max(shake, 0.35f); fx.Burst(at, new Color(0.45f, 0.4f, 0.55f), 26, 6f, 0.4f, 0.9f); } break;
                case 2: red = 0.6f; if (f.t > 16f / 24f) { f.s = 3; f.t = 0f; f.spin = 0f; f.rig?.Play("Wave", 0.15f); } break;
                case 3: red = 0.5f; if (f.spin <= 0f && Mathf.Abs(d) < 110f) { f.spin = 1.4f; f.rig?.Restart("Grab", 0.1f); fx.Play("Whoosh", 0.5f); } else if (f.spin > 0f && (f.spin -= dt) <= 0f) f.rig?.Play("Wave", 0.2f); if (f.t > HandStays && Mathf.Abs(d) > 120f) HandOff(f); break;
                case 4: if (f.t > 16f / 24f) { f.v.gameObject.SetActive(false); f.s = 5; f.of.broken = true; } break;
            }
            LevelFx.SetGlow(f.glow, new Color(1f, 0.12f, 0.2f) * (red * 1.5f)); f.v.SetPositionAndRotation(at, Quaternion.Euler(0f, 90f + (d > 0f ? 40f : -40f), 0f)); if (f.s != 2 && f.s != 3 || f.s == 2 && f.t < 0.2f || !Meets(f, 17f, 0f, 74f)) return; if (Dashing) HandOff(f); else WoodsHit("A gray hand! Jump over it", -1f);
        }
        string FoeCall(WoodsMap.Thing t, ref int kind)
        {
            switch (t.k) { case WoodsMap.K.Beetles: kind = OnHeru ? 3 : 1; return OnHeru ? "Beetles! DASH!" : "Beetles! Jump!"; case WoodsMap.K.Owlet: kind = 1; return "Acorn! Jump!"; case WoodsMap.K.Hand: kind = 1; return "Hand! Jump!"; case WoodsMap.K.Moths: if (!OnHeru) return ""; kind = 3; return "Moths! DASH!"; case WoodsMap.K.Monkey: return "Monkey! Shoot the fruit!"; } return "";
        }
    }
}
