using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Old Echo's fight, rounds two and three (claude/level-2-remake.md; P, Dec 31: "Old Echo as a real boss, a full heart a hit, three rounds, the roll needed: YES").
    /// Two: it is dark, only her screech shows her for a moment, small bats come, and she has to be lured into the crystals at the end of the hall. Three: she breaks the wall and chases him over floors that fall,
    /// until he turns the last big mushroom on right in front of her. Round one is in RealmGloomEcho.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Round 2: seconds between screeches, how long one lights her up; how near the crystals he has to be (30 = a metre). Small bats: how many, how fast, seconds until a new one.</summary>
        static float SonarRest => Difficulty.Of(2.6f, 3.6f, 4.4f); const float SonarShows = 1.5f, LureNear = 430f; static int BabyMost => Difficulty.Level == 0 ? 1 : Difficulty.Level == 1 ? 2 : 3; static float BabyPace => Difficulty.Of(95f, 125f, 150f); const float BabyRest = 5f;
        /// <summary>Round 3: how fast she comes (his running is 230), how near she has to be when the mushroom flashes, how far she falls back after she got him.</summary>
        static float ChasePace => Difficulty.Of(178f, 200f, 214f); const float FlashNear = 640f, ChaseBack = 330f;

        // ----------------------------------------------------------------

        class Baby { public BeastView view; public float x, h, t, rest; public bool on; public Mark mark; } readonly Baby[] babies = new Baby[3]; float sonarT, mushT, fleeT_; bool Chasing => echo == Echo_.Chase;
        void ResetRounds()
        {
            sonarT = 1f; mushT = 0f; fleeT_ = 0f; foreach (var q in gm.slabs) q.t = -1f; for (int i = 0; i < babies.Length; i++) { var b = babies[i]; if (b == null) continue; b.on = false; b.rest = 1.5f + 1.4f * i; b.mark = null; var k = b; AddGloomMark(k.mark = new Mark { r = 0.8f, foe = true, inside = true, live = () => gloomOn && k.on, hit = (p, d) => { k.on = false; k.rest = BabyRest; save.creatures++; Vector3 at = SW(k.x, k.h, 0.4f); fx.Play("Pop", 0.8f, 0.1f); fx.Burst(at, new Color(0.7f, 0.6f, 1f), 18, 4f, 0.3f, 0.5f); Moths(1, at); } }); }
            AddGloomMark(new Mark { pos = SW(GloomMap.BigMush, GloomMap.DenH + 170f), r = 2.8f, inside = true, live = () => gloomOn && denRound == 3 && mushT <= 0f && Chasing, hit = (p, d) => Flash_() });
        }
        /// <summary>The crystals ring, or the mushroom flashes: she sees stars.</summary>
        void Stars_(float x) { echoX = x; echoSinger = null; echoCap = null; echoSeek = echoSeekNext = false; EchoDo(Echo_.Dizzy); echoTrick = true; echoHp = Mathf.Max(echoHp, 0.1f); shake = 1.2f; fx.Play("Boom", 1f); }

        void StepRound2(float dt)
        {
            sonarT -= dt; if (sonarT <= 0f && echo != Echo_.Dizzy) { sonarT = SonarRest; fx.Play("Screech", 0.45f, 0.06f); shake = Mathf.Max(shake, 0.25f); foreach (var q in denCrystals) if (Random.value < 0.6f) fx.Burst(q.position + Vector3.up * 1.2f, new Color(0.8f, 0.6f, 1f), 3, 2f, 0.2f, 0.5f); }
            int n = 0; foreach (var b in babies) { if (b == null) continue; if (n++ >= BabyMost) { b.on = false; continue; } if (!b.on) { b.rest -= dt; if (b.rest <= 0f && echo != Echo_.Dizzy) { b.on = true; b.t = 0f; b.x = SX > 13900f ? GloomMap.Den0 + 40f : GloomMap.Den1; b.h = GloomMap.DenH + 300f; fx.Play("Hiss", 0.3f, 0.2f); } continue; } b.t += dt; float dx = SX - b.x, dh = SH + 46f - b.h, far = Mathf.Max(1f, Mathf.Sqrt(dx * dx + dh * dh)); b.x += dx / far * BabyPace * dt; b.h += (dh / far * BabyPace * 0.8f + 70f * Mathf.Sin(b.t * 5f)) * dt; b.mark.pos = SW(b.x, b.h, 0.2f); if (far < 32f && rollSafe <= 0f && safeT <= 0f) { b.on = false; b.rest = BabyRest; lostTo = "a small bat"; SideNip(); fx.Burst(SW(b.x, b.h), new Color(0.7f, 0.6f, 1f), 14, 3f, 0.3f, 0.5f); if (inBlack != null) return; } else if (b.t > 14f) { b.on = false; b.rest = BabyRest; } }
        }
        /// <summary>The end of her low flight: did he lure her into the crystals?</summary>
        bool Crashed(float end) { if (denRound != 2) return false; bool lured = Mathf.Abs(SX - end) < LureNear; if (!lured) return false; fx.Play("Shatter", 1f); foreach (var q in denCrystals) if (Mathf.Abs(q.position.z - SW(end, 0f).z) < 6f) fx.Burst(q.position + Vector3.up, new Color(0.85f, 0.6f, 1f), 22, 7f, 0.45f, 1f); Stars_(end - swoopDir * 60f); return true; }

        void StartChase()
        {
            fleeT_ = 0f; mushT = 0f; swoopDir = 1f; foreach (var b in babies) if (b != null) b.on = false; echoX = Mathf.Min(SX - 330f, GloomMap.RunA - 60f); echoH = GloomMap.DenH + 200f; EchoDo(Echo_.Chase); if (gm.map.solids.Remove(gm.denWall)) { shake = 1.6f; fx.Play("Boom", 1f); fx.Play("Shatter", 1f); for (int i = 0; i < 6; i++) { Vector3 p = SW(GloomMap.RunA + 24f, GloomMap.DenH + 60f + 90f * i, 0.8f); fx.Burst(p, new Color(0.5f, 0.46f, 0.75f), 24, 7f, 0.5f, 1f); Smoke(p, Vector3.right, 2.8f, 1.2f); } } fx.Play("Screech", 1f); Big("Run!"); Say("Nyx", "The wall is open! Run!"); tip = "Jump the holes, ROLL under the stones"; tipT = 5f;
        }
        void StepChase(float dt)
        {
            fleeT_ += dt; if (mushT > 0f) mushT -= dt; bool there = SX > GloomMap.BigMush - 420f; float gap = SX - echoX, pace = ChasePace; if (fleeT_ < 1.4f) pace *= 0.25f; else if (gap > 620f) pace = 420f; else if (gap > Difficulty.Of(390f, 320f, 275f)) pace = 238f; echoX += pace * dt; float at = Mathf.Max(gm.FloorAt(Mathf.Min(echoX + 60f, SX), GloomMap.DenH + 80f), GloomMap.DenH); echoH = Mathf.Lerp(echoH, at + 92f + 10f * Mathf.Sin(fleeT_ * 6f), 1f - Mathf.Exp(-4f * dt)); if (Mathf.Repeat(fleeT_, 0.8f) < dt) fx.Play("Flap", 0.7f, 0.1f); shake = Mathf.Max(shake, 0.18f * Mathf.InverseLerp(520f, 160f, gap));
            foreach (var q in gm.slabs) { if (q.t < 0f) { if (echoX > q.s.x + q.s.w + 30f && SX > q.s.x + q.s.w + 40f) { q.t = 0f; gm.map.solids.Remove(q.s); fx.Play("Crack", 0.7f, 0.15f); fx.Play("Boom", 0.4f, 0.2f); Smoke(SW(q.s.x + q.s.w * 0.5f, -q.s.y, 0.8f), Vector3.up, 2.6f, 1f); } } else q.t += dt; }
            if (gap < 128f && safeT <= 0f && sf.Carry <= 0f && !noHurt) { lostTo = "Echo's chase"; SideHurt("Ouch! That was her", 1.2f, 330f); if (inBlack != null) return; safeT = Mathf.Max(safeT, EchoSafe); echoX = SX - ChaseBack; }
            if (sf.Carry > 0f) echoX = Mathf.Min(echoX, sf.SafeX - ChaseBack); if (there && TellOnce(84)) { tip = "The big mushroom! Shoot when she is close"; tipT = 5f; }
        }
        void Flash_()
        {
            float d = GloomMap.BigMush - echoX; mushT = 1.6f; fx.Sing("Bloom", 1f, 0.5f); if (d > FlashNear) { fx.Burst(SW(GloomMap.BigMush, GloomMap.DenH + 200f, 1f), new Color(0.4f, 1f, 0.95f), 20, 4f, 0.3f, 0.7f); Toast("Too early! Let her come closer"); return; }
            fx.Play("Boom", 1f); fx.Play("Star", 1f); lookFlash = save.softFlash ? 0.12f : 0.4f; for (int i = 0; i < 3; i++) fx.Burst(SW(GloomMap.BigMush, GloomMap.DenH + 160f + 60f * i, 1f), new Color(0.5f, 1f, 0.95f), 60, 10f, 0.5f, 1.2f); Stars_(Mathf.Clamp(echoX, GloomMap.BigMush - 260f, GloomMap.BigMush - 150f)); if (SX > echoX - 60f && SX < echoX + 150f) sf.X = echoX + 170f; mushT = 5f;
        }

        void DenPicture(float dt)
        {
            float T = Time.time; if (sonarT > SonarRest - SonarShows && denRound == 2) { float u = SonarRest - sonarT; sonarRing.enabled = u < 0.9f; if (sonarRing.enabled) { sonarRing.transform.SetPositionAndRotation(SW(echoX, echoH + 20f, 1.4f), ToEye); sonarRing.transform.localScale = Vector3.one * (4f + 46f * u); LevelFx.SetGlow(sonarRing, new Color(0.75f, 0.65f, 1f) * 0.7f * (1f - u / 0.9f)); } } else sonarRing.enabled = false;
            foreach (var b in babies) { if (b == null) continue; bool on = b.on && denRound == 2; if (b.view.root.gameObject.activeSelf != on) b.view.root.gameObject.SetActive(on); if (!on) continue; b.view.root.SetPositionAndRotation(SW(b.x, b.h, 0.2f), Quaternion.Euler(0f, SX > b.x ? 30f : 150f, 0f)); b.view.root.localScale = Vector3.one * 0.85f; if (b.view.wingL != null) { float a = 34f * Mathf.Sin(T * 17f + b.t); b.view.wingL.localRotation = Quaternion.Euler(0f, 0f, -a); b.view.wingR.localRotation = Quaternion.Euler(0f, 0f, a); } }
            denWallView.gameObject.SetActive(gm.map.solids.Contains(gm.denWall)); for (int i = 0; i < slabViews.Count; i++) { float t = gm.slabs[i].t; slabViews[i].gameObject.SetActive(t < 1.6f); slabViews[i].position = GloomO + (t > 0f ? new Vector3(0f, -13f * t * t, 0f) : Vector3.zero); }
            bool lit = mushT > 3f; bigMush.gameObject.SetActive(SX > 16000f); if (SX > 16000f) { Paint_(bigMush, lit || Chasing && mushT <= 0f && Mathf.Repeat(T, 0.7f) < 0.18f); bigLamp.power = lit ? 1.6f : 0.35f; bigMush.localScale = bigSize * (1f + 0.02f * Mathf.Sin(T * 2f)); }
        }
    }
}
