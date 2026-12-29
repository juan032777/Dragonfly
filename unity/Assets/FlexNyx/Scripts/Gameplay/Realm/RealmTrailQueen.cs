using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Termite Queen, the small boss at the end of level 1's side view: huge, grumpy and very proud of her house. In the dark her shell can't be hurt. She charges
    /// and stops where Flex was; get her to stop under a plug, shoot it, the sun stuns her, then hit her. Three rounds, less floor each time. At the end she bites through the wall by mistake.
    /// </summary>
    public partial class RealmLevel
    {
        enum Queen_ { None, Come, Stalk, Warn, Charge, Tired, Stun, Rage, Bite, Gulp, Gone }
        Queen_ queen; float queenX, queenT, queenFace = -1f, queenStun, queenHp, queenGo, queenHurt, queenWalk; int queenRound, queenRuns; Mark queenMark; Transform queenView, queenHead, queenJawL, queenJawR; readonly Transform[] queenLegs = new Transform[6]; static readonly int[][] QueenBites = { new[] { 2, 6 }, new[] { 0, 8 } };
        bool QueenThere => sideOn && queen >= Queen_.Come && queen < Queen_.Gulp; Vector3 QueenMid => SW(queenX, TrailSideMap.TopH + 58f); float QueenHpFull => Difficulty.Of(5f, 7f, 9f);
        void QueenDo(Queen_ q) { queen = q; queenT = 0f; }

        void ResetQueen()
        {
            queen = Queen_.None; queenRound = 0; queenStun = 0f; queenX = 15110f; queenFace = -1f; queenHp = QueenHpFull; HideQueen(); queenMark = new Mark { pos = QueenMid, r = 2.3f, inside = true, foe = true, view = sideMark, live = () => QueenThere, hit = (p, d) => HitQueen(p) }; marks.Add(queenMark);
        }
        void HideQueen() { if (queenView != null) queenView.gameObject.SetActive(false); }
        void BuildQueen()
        {
            queenView = new GameObject("Termite Queen").transform; queenView.SetParent(trailRoot.transform, false); queenView.localScale = Vector3.one * 0.86f; Part("QueenBody", queenView, Vector3.zero); queenHead = new GameObject("head").transform; queenHead.SetParent(queenView, false); queenHead.localPosition = new Vector3(0f, 1.75f, 1.35f); Part("QueenHead", queenHead, Vector3.zero, 1.12f);
            Transform Jaw(float s) { var j = new GameObject("jaw").transform; j.SetParent(queenHead, false); j.localPosition = new Vector3(s * 0.38f, -0.42f, 1.45f); var f = new GameObject("flip").transform; f.SetParent(j, false); f.localScale = new Vector3(s, 1f, 1f); Part("QueenJaw", f, Vector3.zero, 1.1f); return j; } queenJawL = Jaw(-1f); queenJawR = Jaw(1f);
            for (int i = 0; i < 6; i++) { float s = i < 3 ? -1f : 1f; var l = new GameObject("leg").transform; l.SetParent(queenView, false); l.localPosition = new Vector3(s * 0.75f, 1.4f, 0.85f - (i % 3) * 0.75f); var f = new GameObject("flip").transform; f.SetParent(l, false); f.localScale = new Vector3(s, 1f, 1f); Part("QueenLeg", f, Vector3.zero); queenLegs[i] = l; }
        }

        void HitQueen(float power)
        {
            if (queen != Queen_.Stun) { fx.Play("Ting", 0.6f, 0.1f, 0.06f); fx.Burst(QueenMid + new Vector3(1.6f, 0.6f, 0f), new Color(1f, 0.95f, 0.7f), 6, 2.6f, 0.2f, 0.25f); if (TellOnce(28)) { tip = "Her shell is too hard in the dark. Get her under a plug!"; tipT = 5f; } return; }
            queenHp -= power * bossK; queenHurt = 0.14f; fx.Play("Armor", 0.5f, 0.15f, 0.05f); fx.Burst(QueenMid + new Vector3(1.4f, Random.Range(-0.5f, 1f), Random.Range(-1f, 1f)), Gold, 8, 3f, 0.25f, 0.35f); if (queenHp > 0f) return;
            queenRound++; queenStun = 0f; fx.Play("Boom", 0.8f); fx.Play("Star", 1f); shake = 1f; fx.Burst(QueenMid + Vector3.up, Gold, 70, 7f, 0.45f, 1f); Moths(10, QueenMid + Vector3.up); if (queenRound >= 3) { queen = Queen_.Gulp; queenT = 0f; Fill(Charge.Boss, null, QueenMid); FilmBreakout(); return; } queenHp = QueenHpFull; CloseBossLights(); QueenDo(Queen_.Bite); Big(queenRound == 1 ? "Two more!" : "One more!"); if (hearts < maxHearts) Heal("A heart!");
        }
        void CloseBossLights() { foreach (var l in sm.lights) if (l.boss && l.open) { l.open = false; l.t = -1f; fx.Burst(SW(l.x, l.h, 0.5f), new Color(0.8f, 0.55f, 0.3f), 14, 3f, 0.3f, 0.6f); } }

        void StepQueen(float dt, float prevH)
        {
            const float H = TrailSideMap.TopH; if (queen == Queen_.None) { if (SX > 14350f && SH > H - 30f && sf.OnGround) { sm.map.solids.Add(sm.gate); fx.Play("Boom", 0.9f); shake = 0.7f; fx.PlayMusic("LightDrop", 0.5f); QueenDo(Queen_.Come); queenX = 15330f; if (queenView == null) BuildQueen(); queenView.gameObject.SetActive(true); foreach (var f in sideFoes.ToArray()) if (beasts.Contains(f.b)) Forget(f.b); sideFoes.Clear(); } return; }
            if (queen == Queen_.Gone || queen == Queen_.Gulp) return; queenT += dt; if (queenHurt > 0f) queenHurt -= dt; queenMark.pos = QueenMid; float dx = SX - queenX; bool lit = false;
            foreach (var l in sm.lights) if (l.boss && l.open) { if (queenX > l.x0 - 40f && queenX < l.x1 + 40f) lit = true; if (l.t > 5.5f && queen != Queen_.Stun) { l.open = false; l.t = -1f; fx.Play("Pop", 0.5f); fx.Burst(SW(l.x, l.h, 0.5f), new Color(0.8f, 0.55f, 0.3f), 14, 3f, 0.3f, 0.6f); if (TellOnce(29)) { tip = "They stuff the hole again. She has to be under it!"; tipT = 4f; } } }
            if (lit && queen != Queen_.Stun && queen != Queen_.Come && queen != Queen_.Bite && queen != Queen_.Rage) { QueenDo(Queen_.Stun); queenStun = Difficulty.Of(6f, 4.8f, 4f); fx.Play("BirdCry", 0.5f, 0.3f); fx.Burst(QueenMid + Vector3.up * 1.5f, DayIn, 60, 5f, 0.4f, 1f); shake = 0.5f; if (TellOnce(30)) { tip = "She can't see! Hit her now"; tipT = 3f; } }
            float quick = 1f + 0.14f * queenRound; switch (queen)
            {
                case Queen_.Come: queenX = Mathf.MoveTowards(queenX, 15060f, 130f * dt); queenWalk += dt * 6f; if (queenT > 2.1f && queenT - dt <= 2.1f) { Big("The Termite Queen"); fx.Play("BirdCry", 0.6f, 0.4f); shake = 0.8f; } if (queenT > 3.6f) { QueenDo(Queen_.Stalk); if (TellOnce(31)) { } } break;
                case Queen_.Stalk: queenFace = dx >= 0f ? 1f : -1f; if (Mathf.Abs(dx) > 170f) { queenX += queenFace * 74f * quick * dt; queenWalk += dt * 7f; } if (queenT > Difficulty.Of(2.2f, 1.5f, 1.1f)) { QueenDo(Queen_.Warn); fx.Play("Charge", 0.7f, 0.1f); } break;
                case Queen_.Warn: queenFace = dx >= 0f ? 1f : -1f; if (queenT > Difficulty.Of(0.95f, 0.75f, 0.6f)) { QueenDo(Queen_.Charge); queenGo = Mathf.Clamp(SX + queenFace * 20f, 14400f, 15100f); fx.Play("Whoosh", 0.8f); } break;
                case Queen_.Charge: queenX = Mathf.MoveTowards(queenX, queenGo, 440f * quick * dt); queenWalk += dt * 22f; if (Mathf.Repeat(queenT, 0.12f) < dt) { shake = Mathf.Max(shake, 0.25f); fx.Burst(SW(queenX - queenFace * 60f, H, 0.6f), new Color(0.7f, 0.5f, 0.3f), 5, 2.4f, 0.3f, 0.4f); } if (queenX == queenGo || queenT > 2.2f) { if (queenRound == 2 && queenRuns++ % 2 == 0) { QueenDo(Queen_.Warn); queenT = 0.25f; } else { QueenDo(Queen_.Tired); fx.Play("Ghost", 0.35f, 0.2f); } } break;
                case Queen_.Tired: if (queenT > Difficulty.Of(2.4f, 1.8f, 1.4f)) QueenDo(Queen_.Stalk); break;
                case Queen_.Stun: queenStun -= dt; if (Mathf.Repeat(queenT, 0.16f) < dt) fx.Mote(SW(queenX + queenFace * 50f + 34f * Mathf.Sin(queenT * 5f), H + 118f, 1f + Mathf.Cos(queenT * 5f)), Vector3.zero, Gold, 0.4f, 0.4f); if (queenStun <= 0f) { CloseBossLights(); QueenDo(Queen_.Rage); fx.Play("BirdCry", 0.6f, 0.3f); shake = 0.6f; } break;
                case Queen_.Rage: if (queenT > 1f) QueenDo(Queen_.Stalk); break;
                case Queen_.Bite:
                    if (queenT > 0.9f && queenT - dt <= 0.9f) { foreach (int i in QueenBites[queenRound - 1]) if (sm.map.solids.Remove(sm.arena[i])) Crumble_(sm.arena[i]); fx.Play("Boom", 1f); shake = 1.2f; } if (queenT > 1.6f && queenT - dt <= 1.6f) { int n = Difficulty.Of(1, 2, 3); for (int i = 0; i < n; i++) { float x = SX < TrailSideMap.ArenaMid ? 14930f - i * 40f : 14570f + i * 40f; AddSideFoe(new TrailSideMap.Foe { kind = TrailSideMap.Kind.Termite, x = x, h = H, x0 = 14620f, x1 = 14880f }); } }
                    if (queenT > 2.1f) QueenDo(Queen_.Stalk); break;
            }
            // Touching her.
            if (sf.Carry > 0f || queen == Queen_.Come && queenT < 1f || queen == Queen_.Bite) return; if (Mathf.Abs(dx) > 98f || SH > H + 100f) return;
            if (sf.VY > 60f && prevH > H + 62f) { sf.Bounce(); sf.VY = -560f; fx.Play("Pop", 0.8f); if (queen == Queen_.Stun) HitQueen(2f); else { fx.Play("Armor", 0.7f); fx.Burst(QueenMid + Vector3.up * 1.4f, Gold, 10, 3f, 0.25f, 0.3f); } return; }
            if (queen != Queen_.Stun && queen != Queen_.Tired && queen != Queen_.Rage) SideHurt("Ouch! Mind the jaws", dx >= 0f ? 1f : -1f, 420f);
        }

        /// <summary>Her walk, her breath, her jaws.</summary>
        void PoseQueen(float dt)
        {
            if (queenView == null || !queenView.gameObject.activeSelf) return; float t = Time.time, warn = queen == Queen_.Warn ? Mathf.Clamp01(queenT / 0.5f) : 0f, low = queen == Queen_.Tired ? 1f : queen == Queen_.Stun ? 1.25f : 0f, open = queen == Queen_.Warn ? 38f : queen == Queen_.Charge ? 30f : queen == Queen_.Come && queenT > 2.1f && queenT < 3.2f ? 44f : queen == Queen_.Bite ? 40f * Mathf.Abs(Mathf.Sin(queenT * 9f)) : queen == Queen_.Rage ? 36f * Mathf.Abs(Mathf.Sin(queenT * 14f)) : 9f + 6f * Mathf.Sin(t * 2.6f); if (queen != Queen_.Gulp) queenSoft = Mathf.Lerp(queenSoft, low, 7f * dt); queenRear = Mathf.Lerp(queenRear, warn + (queen == Queen_.Come && queenT > 2.1f && queenT < 3.2f ? 1f : 0f), 9f * dt); if (queen != Queen_.Gulp) queenOpen = Mathf.Lerp(queenOpen, open, 14f * dt);
            queenYaw = Mathf.MoveTowards(queenYaw, queenFace > 0f ? 22f : 158f, 420f * dt); float jump = queen == Queen_.Bite && queenT < 0.9f ? 1.5f * Mathf.Sin(queenT / 0.9f * Mathf.PI) : 0f, rage = queen == Queen_.Rage ? 0.06f * Mathf.Sin(t * 60f) : 0f; queenView.SetPositionAndRotation(SW(queenX, TrailSideMap.TopH, -0.3f) + new Vector3(0f, jump - 0.28f * queenSoft + 0.05f * Mathf.Abs(Mathf.Sin(queenWalk)), rage), Quaternion.Euler(0f, queenYaw, 0f) * Quaternion.Euler(-13f * queenRear + 4f * queenSoft, 0f, 1.6f * Mathf.Sin(queenWalk)));
            float pop = queenHurt > 0f ? 1.05f : 1f, breath = 1f + (queen == Queen_.Tired ? 0.04f * Mathf.Sin(t * 11f) : 0.012f * Mathf.Sin(t * 2.4f)); queenView.localScale = new Vector3(0.86f * breath, 0.86f / breath, 0.86f) * pop; queenHead.localRotation = Quaternion.Euler(20f * queenSoft - 10f * queenRear + 3f * Mathf.Sin(t * 1.7f), queen == Queen_.Stun ? 14f * Mathf.Sin(t * 3f) : 0f, queen == Queen_.Stun ? 10f * Mathf.Sin(t * 2.2f) : 0f); queenJawL.localRotation = Quaternion.Euler(0f, -queenOpen, 0f); queenJawR.localRotation = Quaternion.Euler(0f, queenOpen, 0f);
            for (int i = 0; i < 6; i++) { float s = i < 3 ? -1f : 1f, a = queenWalk + (i % 2) * Mathf.PI; queenLegs[i].localRotation = Quaternion.Euler(0f, 16f * Mathf.Sin(a) * s, 0f) * Quaternion.Euler(0f, 0f, s * (6f * Mathf.Max(0f, Mathf.Cos(a)) + 12f * queenSoft)); }
        }
        float queenSoft, queenRear, queenOpen, queenYaw = 158f;

        void QueenHud(float w, float h)
        {
            if (queen < Queen_.Come || queen > Queen_.Bite || queen == Queen_.Come && queenT < 2.1f) return; float x = w * 0.5f, y = HeartsY + 92f; button.fontSize = 14; Label(new Rect(x - 120f, y - 22f, 240f, 20f), "The Termite Queen", button, new Color(1f, 0.86f, 0.5f)); for (int i = 0; i < 3; i++) { var r = new Rect(x - 99f + i * 67f, y, 63f, 12f); Box(r, new Color(0.08f, 0.05f, 0.05f, 0.75f), 6f); float full = i < 2 - queenRound ? 1f : i == 2 - queenRound ? Mathf.Clamp01(queenHp / QueenHpFull) : 0f; if (full > 0.02f) Box(new Rect(r.x + 2f, r.y + 2f, Mathf.Max(8f, (r.width - 4f) * full), 8f), queen == Queen_.Stun ? new Color(1f, 0.85f, 0.35f) : new Color(0.86f, 0.36f, 0.26f), 4f); }
        }
    }
}
