using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 1, part 2: inside the Hollow Tree, seen from the side. Flex moves with Frog Bog's on-foot code (FlexOnFoot.cs) through the plan in TrailSideMap.cs, with the
    /// realm's guns, hearts and creatures. The idea of it is light: shoot a wooden plug and sunlight falls in. Termites run from it, the big ones are stunned,
    /// and it shows hidden steps. The look is in RealmTrailSideLook.cs, the Queen in RealmTrailQueen.cs, the way in and out in RealmTrailFilm.cs.
    /// </summary>
    public partial class RealmLevel
    {
        static readonly Vector3 SideO = TrailRoute.O + new Vector3(600f, 0f, 0f); bool sideOn; TrailSideMap sm; FlexOnFoot sf; OnFootTuning st; float sideAcc, sideDark, sideVy; bool sideAir, sideFell; int sideFrom; const int SideBit = 2048;
        /// <summary>From the plan's measures to the world: x along, h up, deep toward the camera.</summary>
        static Vector3 SW(float x, float h, float deep = 0f) => SideO + new Vector3(deep, h / TrailSideMap.Px, x / TrailSideMap.Px);
        float SX => sf.X; float SH => -sf.Y;

        /// <summary>from: 1 the squeeze, 2 the middle lantern, 3 the lantern under the Queen's hall.</summary>
        void EnterSide(int from, float x = -1f, float h = -1f)
        {
            foreach (var f in sideFoes.ToArray()) if (beasts.Contains(f.b)) Forget(f.b); sideFoes.Clear(); while (beasts.Count > 0) Forget(beasts[0]); marks.RemoveAll(m => m.view == sideMark); sm = new TrailSideMap(); st ??= new OnFootTuning(); sf = new FlexOnFoot(st); sf.Reset(sm.map); sf.AutoCatch = true; sf.SwingStarted = () => { fx.Play("Flap", 0.7f); fx.Play("Ting", 0.4f); if (TellOnce(20)) { tip = "Hold the joystick forward. JUMP lets go, and he grabs the next rope"; tipT = 6f; } };
            sf.X = x >= 0f ? x : from == 1 ? 130f : from == 2 ? TrailSideMap.MidLantern : TrailSideMap.TopLantern; sf.Y = -(x >= 0f ? h : from == 3 ? TrailSideMap.TopH : 0f); sf.SafeX = sf.X; sf.SafeY = sf.Y; sideOn = true; sideFrom = from; sideAcc = 0f; sideDark = 0f; swarmH = -500f; swarmGo = false; peckT = -1f; beamBent = 0f; acornV = acornVy = 0f; acornIn = false; lanternLit = from; climbing = false; route.flying = false; roundT = -1f; peekT = 0f; rush.Clear(); rushRest = 0f; if (from > 1) { foreach (var l in sm.lights) if (l.always && !l.moves) l.open = false; DoorAlreadyOpen(); }
            foreach (var l in sm.lights) { if (l.always) continue; var q = l; marks.Add(new Mark { pos = SW(l.x, l.h - 14f, 0.2f), r = 1.25f, inside = true, view = sideMark, live = () => sideOn && !q.open && q.t < 0f, hit = (p, d) => OpenLight(q) }); }
            marks.Add(wallMark = new Mark { pos = SW(10575f, 268f, 0f), r = 1.75f, inside = true, view = sideMark, live = () => sideOn && sm.map.solids.Contains(sm.cracked), hit = (p, d) => BreakCracked() }); ResetQueen(); foreach (var f in hiddens) f.view.gameObject.SetActive(!f.got); mode = Mode.Walk; modeT = 0f; rider?.SetVisible(false); flexView.gameObject.SetActive(true); nyxView.position = SideO + Vector3.down * 200f; SyncSide(1f); SideCamera(0f, true); SideLight();
        }
        Transform sideMark => trailRoot.transform; int lanternLit;
        void LeaveSide() { if (!sideOn) return; sideOn = false; foreach (var f in sideFoes.ToArray()) if (beasts.Contains(f.b)) Forget(f.b); sideFoes.Clear(); marks.RemoveAll(m => m.view == sideMark); climbPose?.Set(false, 0f); flexView.localScale = Vector3.one; HideQueen(); if (swarmFx != null) swarmFx.gameObject.SetActive(false); shadow.gameObject.SetActive(true); cam.fieldOfView = Fov; }

        // ---------------------------------------------------------------- the loop

        void StepSide(float dt)
        {
            trailTime += dt; save.trailClock = trailTime; save.trailSlips = trailFalls; if (peekT > 0f) { trailTime -= dt; peekT -= dt; StepSideDoor(dt); StepPeek(dt); SyncSide(dt); SideCamera(dt, false); SideLook(dt); return; } if (inBlack != null) { SideCamera(dt, false); SideLook(dt); return; } Vector2 s = trailAuto ? autoStick : input.Steer; float ax = Mathf.Abs(s.x) < 0.25f || Mathf.Abs(s.x) < 0.45f * Mathf.Abs(s.y) ? 0f : Mathf.Sign(s.x) * Mathf.Clamp01((Mathf.Abs(s.x) - 0.1f) * 1.5f); var stick = new Vector2(ax, -s.y); if (sf.Climb != null && s.y < -0.3f) stick.x = 0f;
            if (!trailAuto) { if (input.MainPressed && sf.Carry <= 0f) SidePress(); if (!input.Main && sf.Hold) sf.Release(); }
            sideAcc += dt; int n = 0; while (sideAcc >= 1f / 60f && n++ < 4) { sideAcc -= 1f / 60f; if (trailAuto) SideBot(ref stick); SideTick(stick, 1f / 60f); if (!sideOn || inBlack != null || film != null) return; } if (sideAcc > 0.1f) sideAcc = 0f;
            SyncSide(dt); SideCamera(dt, false); SideLook(dt); DrawBits(walk.Position, dt); StepPrize(dt); StepFinds_(dt, walk.Position); SideWords();
        }
        void SidePress() { bool g = sf.OnGround || sf.Climb != null; float vy = sf.VY; bool had = sf.SwingOn != null; sf.Press(); if (had) { fx.Play("Whoosh", 0.6f); return; } if (sf.SwingOn == null && sf.VY < vy - 1f) fx.Play("Flap", g ? 0.6f : 0.8f, 0.06f); }

        void SideTick(Vector2 stick, float dt)
        {
            StepShelves(dt); StepChews(dt); StepSideDoor(dt); bool near = false; foreach (var a in sm.map.anchors) if (Mathf.Abs(a.x - SX) < 420f && Mathf.Abs(-a.y - SH) < 420f) near = true; sf.Silk = near ? 1f : 0f; bool wasGround = sf.OnGround; float vy = sf.VY, prev = SH; sf.Step(stick);
            if (sf.OnGround && !wasGround) { if (vy > 260f) fx.Burst(walk.Position + Vector3.up * 0.1f, new Color(0.7f, 0.55f, 0.35f), 6, 1.6f, 0.2f, 0.35f); }
            StepSideLights(dt); StepAcorn(dt); StepSideFoes(dt, prev); StepDarkRun(dt); StepSwarm(dt); StepPeck(dt); StepQueen(dt, prev); if (!sideOn || inBlack != null || film != null) return;
            foreach (var t in sm.thorns) if (SX > t.x0 - 6f && SX < t.x1 + 6f && SH < t.h + 26f && SH > t.h - 10f) SideHurt("Ouch! Thorns", Mathf.Sign(SX - (t.x0 + t.x1) * 0.5f), 420f);
            float low = SX > 13960f ? TrailSideMap.TopH - 300f : -330f; if (SH < low && sf.Carry <= 0f) SideFall(); if (inBlack != null) return;
            if (lanternLit < 2 && Mathf.Abs(SX - TrailSideMap.MidLantern) < 70f && SH < 60f) SideLantern(2); if (lanternLit < 3 && Mathf.Abs(SX - TrailSideMap.TopLantern) < 80f && SH > TrailSideMap.TopH - 30f) SideLantern(3);
        }
        void SideLantern(int i)
        {
            lanternLit = i; point = new Point_ { at = SW(SX, SH), side = i }; if (save.trail / SideBit % 4 < i) { save.trail = save.trail & ~(SideBit * 3) | SideBit * i; } GameState.Save(); fx.Play("Chime", 1f); Vector3 p = SW(i == 2 ? TrailSideMap.MidLantern : TrailSideMap.TopLantern, i == 2 ? 60f : TrailSideMap.TopH + 60f, -1.2f); fx.Burst(p, new Color(1f, 0.75f, 0.3f), 40, 4f, 0.4f, 1f); if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } Toast("Lantern lit. You start from here now"); if (i == 3) { swarmGo = false; swarmH = Mathf.Min(swarmH, TrailSideMap.TopH - 500f); }
        }

        /// <summary>A hit: a heart, a push away, and a moment of safety.</summary>
        void SideHurt(string why, float push, float up = 260f) { if (safeT > 0f || sf.Carry > 0f || noHurt) return; sf.SwingOn = null; sf.Climb = null; sf.VX = push * 210f; sf.VY = -up; sf.OnGround = false; sf.Hold = false; fx.Burst(walk.Position + Vector3.up, new Color(1f, 0.8f, 0.4f), 14, 3f, 0.25f, 0.35f); fightT = 6f; Hurt(why); }
        /// <summary>A fall: little moths lift him back to where he last stood.</summary>
        void SideFall()
        {
            fx.Play("Whoosh", 0.8f); if (!FallCost()) return; float x = sf.SafeX; if (x > TrailSideMap.Arena0 - 60f && SX > TrailSideMap.Arena0 - 60f) { float best = 1e9f; foreach (var s in sm.arena) if (sm.map.solids.Contains(s)) { float m = s.x + 50f, d = Mathf.Abs(m - x); if (d < best && Mathf.Abs(m - queenX) > 150f) { best = d; sf.SafeX = m; sf.SafeY = -TrailSideMap.TopH; } } } sf.Respawn(); safeT = Mathf.Max(safeT, 2.2f); Toast(TellOnce(21) ? "The little moths lift you back up" : "The moths have you");
        }

        // ---------------------------------------------------------------- where he is in the picture

        // On a rope he hangs by his hands: where they were in his pose a moment ago goes to the rope's end.
        float handsT; Transform[] sideHands;
        void HandsOnRope(float dt)
        {
            sideHands ??= new[] { flexRig.Bone("hand_p"), flexRig.Bone("hand_n") }; if (sideHands[0] == null || sideHands[1] == null) return;
            var sw = sf.SwingOn; Vector3 end = SW(sw.a.x + Mathf.Sin(sw.th) * sw.L, -(sw.a.y + Mathf.Cos(sw.th) * sw.L)); handsT = Mathf.MoveTowards(handsT, 1f, dt * 5f);
            Vector3 mid = (flexView.InverseTransformPoint(sideHands[0].position) + flexView.InverseTransformPoint(sideHands[1].position)) * 0.5f, off = end - flexView.TransformPoint(mid); off.x = 0f; flexView.position += Vector3.ClampMagnitude(off, 2.4f) * handsT;
        }

        void SyncSide(float dt)
        {
            Vector3 at = SW(SX, SH); bool ground = sf.OnGround; walk.Puppet(at, ground, -sf.VY / TrailSideMap.Px); bool swinging = sf.SwingOn != null, climb = sf.Climb != null; float want = climb ? 4f : sf.Face > 0 ? 6f : 174f; if (Aiming && Target && !climb && !swinging) want = aimDir.z >= 0f ? 6f : 174f; bodyYaw = Mathf.Clamp(Mathf.MoveTowards(bodyYaw < -20f || bodyYaw > 200f ? 6f : bodyYaw, want, 900f * dt), 4f, 176f); walk.Yaw = want < 90f ? 0f : 180f; SyncFlex(); if (sf.Carry > 0f) { flexRig?.Play("Fall", 0.2f); if (Mathf.Repeat(Time.time, 0.05f) < dt) for (int i = 0; i < 2; i++) fx.Mote(at + Vector3.up + Random.insideUnitSphere * 1.6f, Vector3.up * 1.2f, new Color(0.85f, 0.8f, 1f), 0.4f, 0.7f); }
            if (flexRig == null) return; if (climbPose == null) climbPose = ClimbPose.On(flexRig); climbPose.Set(climb || swinging, climb ? (Mathf.Abs(SH - sideWasH) > 0.4f ? Mathf.Sign(SH - sideWasH) * 3f : 0f) : 0f); sideWasH = SH; if (swinging) flexView.rotation = Quaternion.Euler(-sf.SwingOn.th * Mathf.Rad2Deg * 0.8f, 0f, 0f) * flexView.rotation; if (swinging) HandsOnRope(dt); else handsT = 0f; if (climb || swinging) { flexRig.Play("Idle", 0.15f); sideAir = true; return; }
            float v = Mathf.Abs(sf.VX); if (ground) { if (v > 25f) flexRig.Play("Run", 0.1f, Mathf.Clamp(v / st.runSpeed * 1.9f, 0.7f, 2.1f)); else flexRig.Play("Idle", 0.15f); } else if (!sideAir && sf.VY < 0f) flexRig.Restart("Jump"); else if (sideAir && sf.VY < sideVy - 250f) flexRig.Restart("DoubleJump"); else if (sf.VY > 80f) flexRig.Play("Fall", 0.2f); sideAir = !ground; sideVy = sf.VY;
        }
        float sideWasH; Vector2 sideCam; float sideLead;
        float sideFov; float SideFov => sideFov > 1f ? sideFov : cam.aspect < 1f ? 38f : 22f; float WantFov { get { bool up = cam.aspect < 1f, climb = SX > 13110f && SX < 13960f && SH < TrailSideMap.TopH - 10f, boss = queen >= Queen_.Come && SX > 14200f; return up ? boss || HighPlug || PeckLook ? 47f : climb ? 43f : NearRopes ? 45f : 38f : boss || climb || PeckLook || NearRopes ? 26f : 22f; } }
        /// <summary>A plug high over him that is still to be shot, or the puzzle: the picture opens up so he can see it.</summary>
        bool HighPlug { get { if (SX > 9100f && SX < 10240f && beamBent < 1f) return true; foreach (var l in sm.lights) if (!l.open && !l.boss && l.h - SH > 300f && l.h - SH < 620f && Mathf.Abs(l.x - SX) < 420f) return true; return false; } } const float SideFar = 30f;
        void SideCamera(float dt, bool now)
        {
            sideFov = now || sideFov < 1f ? WantFov : Mathf.Lerp(sideFov, WantFov, 1f - Mathf.Exp(-1.8f * dt)); float half = SideFar * Mathf.Tan(SideFov * 0.5f * Mathf.Deg2Rad), wide = half * cam.aspect; if (now) holdLook = Vector2.zero; sideLead = Mathf.Lerp(sideLead, (sf.Climb != null || sf.SwingOn != null ? 0.2f : Mathf.Clamp(sf.VX / 230f, -1f, 1f)) * wide * 0.42f, 1f - Mathf.Exp(-1.8f * dt)); if (now) sideLead = wide * 0.15f; Vector2 want = new Vector2(SX / 30f + sideLead, SH / 30f + (cam.aspect < 1f ? HighPlug ? 3.9f : 2.6f : HighPlug ? 3.2f : 2.2f));
            if (SX > 13110f && SX < 13960f && SH < TrailSideMap.TopH - 10f) { want.y += cam.aspect < 1f ? 0.6f : 0.5f; want.x = Mathf.Clamp(want.x, 437f + Mathf.Min(wide, 14f), 465.3f - Mathf.Min(wide, 14f)); } if (queen >= Queen_.Come && SX > 14200f) { want.x = Mathf.Clamp(Mathf.Lerp(want.x, (SX + queenX) / 60f, 0.55f), 476f + Mathf.Min(wide, 15f), 507.4f - Mathf.Min(wide, 15f)); want.y = TrailSideMap.TopH / 30f + (cam.aspect < 1f ? 3.2f : 3.6f); }
            // The next hold is always in the picture; and for a moment the camera may look at something important.
            Vector2 to = Vector2.zero; if (NextHold(out var hold)) { Vector2 d = hold / 30f - want, me = new Vector2(SX, SH) / 30f; to = new Vector2(Mathf.Clamp(want.x + d.x * 0.6f, me.x - wide * 0.72f, me.x + wide * 0.72f) - want.x, Mathf.Clamp(want.y + Mathf.Max(0f, hold.y / 30f + 1.6f - want.y - half * 0.85f), me.y - half * 0.4f, me.y + half * 0.62f) - want.y); } holdLook = Vector2.Lerp(holdLook, to, 1f - Mathf.Exp(-2.6f * dt)); want += holdLook;
            if (peekT > 0f) { sideCam = Vector2.Lerp(sideCam, peekAt / 30f + new Vector2(0f, 0.6f), 1f - Mathf.Exp(-5f * dt)); PlaceSideCamera(dt); return; }
            sideCam = now ? want : new Vector2(Mathf.Lerp(sideCam.x, want.x, 1f - Mathf.Exp(-6f * dt)), Mathf.Lerp(sideCam.y, want.y, 1f - Mathf.Exp(-(sf.OnGround || sf.Climb != null ? 5f : 2.6f) * dt))); float low = SH / 30f - half * 0.55f, high = SH / 30f + half * 0.5f; sideCam.y = Mathf.Clamp(sideCam.y, low, high); PlaceSideCamera(dt);
        }
        Vector2 holdLook;
        void PlaceSideCamera(float dt)
        {
            Vector3 look = SideO + new Vector3(0f, sideCam.y, sideCam.x), eye = look + new Vector3(SideFar, 2.6f, 0f); if (shake > 0f) { eye += new Vector3(0f, Mathf.Sin(Time.time * 53f + 1f), Mathf.Sin(Time.time * 61f)) * 0.16f * shake; shake -= dt; } cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); cam.fieldOfView = SideFov; camPos = eye; camYaw = 270f;
        }
        /// <summary>Darker than outside, so the sunbeams count.</summary>
        void SideLight() { logDark = 1f; sky.gameObject.SetActive(false); cam.farClipPlane = 90f; RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); RealmLight.Inside(cam, new Color(0.74f, 0.60f, 0.53f), new Color(0.44f, 0.33f, 0.33f), new Color(0.155f, 0.095f, 0.115f), 31.5f, 43f, 1.35f); Shader.SetGlobalColor("_RealmSun", Color.black); still.SetFloat("_Glow", 1f); }

        // ---------------------------------------------------------------- light

        void OpenLight(TrailSideMap.Light l)
        {
            if (l.open || l.boss && queen == Queen_.Gone) return; l.open = true; l.t = 0f; fx.Play("Pop", 1f); fx.Play("Star", 0.7f); shake = Mathf.Max(shake, 0.35f); fx.Burst(SW(l.x, l.h - 10f, 0.4f), DayIn, 50, 7f, 0.4f, 1f); fx.Burst(SW(l.x, l.h - 20f, 0.4f), new Color(0.8f, 0.55f, 0.3f), 24, 5f, 0.4f, 0.8f); if (TellOnce(22)) Big("Sunlight!");
        }
        void StepSideLights(float dt)
        {
            foreach (var l in sm.lights)
            {
                if (!l.open) continue; l.t += dt; if (l.moves)
                {
                    float m = l.mid + l.sway * Mathf.Sin(trailTime * 0.7f + l.phase * 6f); l.x0 = m - l.half; l.x1 = m + l.half; float want = 1f; if (l.beat > 0f) { float off = Difficulty.Of(1.0f, 1.35f, 1.6f), u = Mathf.Repeat(trailTime + l.phase * l.beat, l.beat); want = u > l.beat - off ? 0f : u > l.beat - off - 0.6f ? 0.72f : 1f; } l.bright = Mathf.MoveTowards(l.bright, want, dt * 2.6f);
                }
                else l.bright = Mathf.Clamp01(l.t * 3f);
            }
            foreach (var m in sm.mounds) { var l = sm.lights[m.light]; if (!l.open || l.t < 0.5f || m.t >= 0f && m.t > 0.8f) continue; if (m.t < 0f) { m.t = 0f; fx.Play("Crack", 0.8f); } m.t += dt; if (m.t > 0.8f) { sm.map.solids.Remove(m.s); Crumble_(m.s); if (TellOnce(23)) Say("Flex", "They really hate the sun."); } }
            // The puzzle: with the acorn on its plate the lump of sap has turned, and the beam goes to the dark door.
            var z = PuzzleLight; if (z.open && acornIn && beamBent < 1f) { if (beamBent <= 0f) fx.Play("Chime", 0.8f); beamBent = Mathf.Min(1f, beamBent + dt * 0.9f); if (beamBent >= 1f) StartDoor(); }
        }
        TrailSideMap.Light PuzzleLight { get { foreach (var l in sm.lights) if (l.x == TrailSideMap.SapX) return l; return null; } } float beamBent;
        void Crumble_(Solid s) { fx.Play("Crack", 1f); shake = Mathf.Max(shake, 0.4f); for (int i = 0; i < 10; i++) { Vector3 p = SW(Random.Range(s.x, s.x + s.w), -Random.Range(s.y, s.y + Mathf.Min(s.h, 330f)), 0.8f); fx.Burst(p, new Color(0.8f, 0.55f, 0.32f), 8, 3.5f, 0.35f, 0.8f); if (i % 2 == 0) Smoke(p, Vector3.up, 1.8f, 1.1f); } }
        void BreakCracked() { sm.map.solids.Remove(sm.cracked); Crumble_(sm.cracked); }

        void StepShelves(float dt)
        {
            foreach (var s in sm.shelves) { if (s.chewed) { StepChewed(s, dt); continue; } if (s.light < 0) continue; var l = sm.lights[s.light]; bool on = l.open && l.t > 0.4f; if (on == s.on) continue; s.on = on; if (on) { sm.map.oneWays.Add(s.o); fx.Play("Ting", 0.5f, 0.1f, 0f); fx.Burst(SW(s.x + s.w * 0.5f, s.h), SapGold, 20, 3f, 0.3f, 0.8f); if (TellOnce(24)) { tip = "The light shows hidden steps"; tipT = 4f; } } else sm.map.oneWays.Remove(s.o); }
        }
        /// <summary>Floors the termites chew through while he stands on them.</summary>
        void StepChews(float dt)
        {
            foreach (var c in sm.chews)
            {
                if (c.back > 0f) { c.back -= dt; if (c.back <= 0f && (Mathf.Abs(SX - c.s.x - c.s.w * 0.5f) > c.s.w * 0.5f + 14f || SH > c.home + 5f || SH < c.home - 100f)) { sm.map.solids.Add(c.s); c.t = 0f; } else if (c.back <= 0f) c.back = 0.1f; continue; }
                bool on = sf.OnGround && Mathf.Abs(SH - c.home) < 3f && SX > c.s.x - 10f && SX < c.s.x + c.s.w + 10f; if (on) { c.t += dt; if (Mathf.Repeat(c.t, 0.2f) < dt) { fx.Play("Crack", 0.35f, 0.3f); fx.Burst(SW(Random.Range(c.s.x, c.s.x + c.s.w), c.home - 10f, 0.9f), new Color(0.8f, 0.55f, 0.32f), 5, 2f, 0.2f, 0.5f); } if (TellOnce(25)) { tip = "They're chewing the floor. Keep moving!"; tipT = 4f; } } else if (c.t > 0f && c.t < 0.35f) c.t = Mathf.Max(0f, c.t - dt * 0.5f); else if (c.t > 0f) c.t += dt * 0.7f;
                if (c.t > Difficulty.Of(1.3f, 0.95f, 0.75f)) { c.back = 3.4f; sm.map.solids.Remove(c.s); Crumble_(c.s); }
            }
        }

        // ---------------------------------------------------------------- the acorn

        float acornV, acornVy; bool acornIn;
        void StepAcorn(float dt)
        {
            if (Mathf.Abs(SX - sm.acornX) > 900f) return; const float R = TrailSideMap.AcornR; float dx = sm.acornX - SX; bool touch = Mathf.Abs(dx) < R + 13f && SH < sm.acornH + R * 0.7f && SH + 58f > sm.acornH - R; if (touch && sf.VY > 60f && SH > sm.acornH + 8f) { sf.VY = -300f; sf.OnGround = false; fx.Play("Pop", 0.6f); }
            else if (touch && !acornIn) { float side = Mathf.Sign(dx); acornV = Mathf.MoveTowards(acornV, side * Mathf.Max(70f, Mathf.Abs(sf.VX) * 0.8f), 900f * dt); sf.X = sm.acornX - side * (R + 13f); if (Mathf.Abs(sf.VX) > 110f) sf.VX = Mathf.Sign(sf.VX) * 110f; } else if (touch) { sf.X = sm.acornX - Mathf.Sign(dx) * (R + 13f); }
            else acornV = Mathf.MoveTowards(acornV, 0f, 60f * dt); if (acornIn) { sm.acornX = Mathf.MoveTowards(sm.acornX, TrailSideMap.PlateX, 60f * dt); sm.acornH = Mathf.MoveTowards(sm.acornH, -30f + R, 200f * dt); return; }
            float x = sm.acornX + acornV * dt; if (x < 9214f + R && sm.acornH > 100f) { x = 9214f + R; acornV = 0f; } if (x < 9380f + R && sm.acornH < 100f + R) { x = 9380f + R; acornV = Mathf.Abs(acornV) * 0.4f; } sm.acornX = x; acornVy -= 1500f * dt; float h = sm.acornH + acornVy * dt, floor = sm.FloorAt(x, sm.acornH - R + 14f) + R; if (h <= floor) { if (acornVy < -260f) { fx.Play("Boom", 0.4f, 0.1f); shake = Mathf.Max(shake, 0.25f); } h = floor; acornVy = 0f; } sm.acornH = h; if (Mathf.Abs(x - TrailSideMap.PlateX) < 26f && h < 20f) { acornIn = true; fx.Play("Boom", 0.7f); fx.Play("Star", 0.8f); shake = 0.4f; fx.Burst(SW(TrailSideMap.PlateX, 0f), Gold, 30, 4f, 0.35f, 0.8f); if (!PuzzleLight.open) { tip = "The lump of sap has turned. Now it needs light from above"; tipT = 5f; } }
        }

        // ---------------------------------------------------------------- creatures

        class SideFoe { public Beast b; public TrailSideMap.Foe f; public float x, h, vx, t, stun, face = -1f; public int doing; public bool fled; } readonly List<SideFoe> sideFoes = new List<SideFoe>();
        SideFoe AddSideFoe(TrailSideMap.Foe f)
        {
            var k = f.kind == TrailSideMap.Kind.Spider ? Critter.Spider : f.kind == TrailSideMap.Kind.Beetle ? Critter.Beetle : Critter.Termite; var b = AddBeast(k, SW(f.x, f.h), null); b.life = 9999f; b.air = true; var s = new SideFoe { b = b, f = f, x = f.x, h = f.h, t = Random.value, face = f.x < SX ? 1f : -1f }; b.side_ = s; if (f.kind == TrailSideMap.Kind.Soldier) b.hp = Difficulty.Of(2f, 3f, 4f); sideFoes.Add(s); return s;
        }
        void StepSideFoes(float dt, float prevH)
        {
            foreach (var f in sm.foes) { if (f.wake < 0f) continue; bool here = f.behind ? SX > f.x + 260f && SX < f.x1 : Mathf.Abs(SX - f.x) < f.wake; if (!here || Mathf.Abs(SH - f.h) > (f.kind == TrailSideMap.Kind.Spider ? 620f : 260f)) continue; f.wake = -1f; if (f.extra && Difficulty.Level == 0) continue; AddSideFoe(f); }
            bool can = sf.Carry <= 0f; for (int i = sideFoes.Count - 1; i >= 0; i--)
            {
                var s = sideFoes[i]; if (!beasts.Contains(s.b)) { sideFoes.RemoveAt(i); continue; } var b = s.b; b.age += dt; if (b.hurtT > 0f) b.hurtT -= dt; float dx = SX - s.x, dh = SH - s.h; if (Mathf.Abs(dx) > 1100f || Mathf.Abs(dh) > 1200f) { Forget(b); sideFoes.RemoveAt(i); continue; } bool lit = sm.InLight(s.x, s.h + 12f), soldier = s.f.kind == TrailSideMap.Kind.Soldier, spider = s.f.kind == TrailSideMap.Kind.Spider; s.t += dt; if (s.stun > 0f) s.stun -= dt;
                if (spider)
                {
                    bool overPit = sm.FloorAt(s.x, s.f.h - 60f) < -100f; float floor = overPit ? s.f.h - 230f : sm.FloorAt(s.x, s.f.h - 60f) + 70f; if (overPit) { s.h = Mathf.Lerp(s.f.h - 20f, floor, 0.5f - 0.5f * Mathf.Cos(s.t * (s.f.soft ? 0.9f : 1.7f))); s.doing = 1; }
                    else switch (s.doing) { case 0: s.h = s.f.h - 22f + 4f * Mathf.Sin(s.t * 3f); if (can && Mathf.Abs(dx) < 105f && SH < s.f.h - 40f) { s.doing = 1; s.t = 0f; fx.Play("Charge", 0.3f, 0.2f); } break; case 1: b.doing = Doing.Warn; b.t = s.t; if (s.t > 0.4f) { s.doing = 2; s.t = 0f; b.doing = Doing.Attack; fx.Play("Whoosh", 0.35f, 0.2f); } break; case 2: s.h = Mathf.MoveTowards(s.h, Mathf.Max(floor, s.f.h - 320f), 620f * dt); if (s.t > 1.2f) { s.doing = 3; s.t = 0f; b.doing = Doing.Calm; } break; default: s.h = Mathf.MoveTowards(s.h, s.f.h - 22f, 130f * dt); if (s.t > 2.6f) { s.doing = 0; s.t = 0f; } break; }
                }
                else
                {
                    if (lit && !soldier && s.f.kind == TrailSideMap.Kind.Termite && !s.fled) { s.fled = true; s.t = 0f; b.doing = Doing.Attack; fx.Play("Pop", 0.3f, 0.3f); s.face = LightAway(s.x); } if (lit && soldier && s.stun <= 0f && s.doing != 9) { s.stun = Difficulty.Of(5f, 3.8f, 3f); s.doing = 9; b.doing = Doing.Calm; fx.Play("Ghost", 0.4f); fx.Burst(SW(s.x, s.h + 50f), DayIn, 24, 3f, 0.3f, 0.7f); if (TellOnce(26)) { tip = "The light stuns the big ones. Now!"; tipT = 3.5f; } }
                    if (s.fled) { s.x += s.face * 330f * dt; if (s.t > 0.9f || s.x < s.f.x0 - 60f || s.x > s.f.x1 + 60f) { fx.Burst(SW(s.x, s.h + 12f), new Color(0.8f, 0.6f, 0.4f), 12, 2f, 0.25f, 0.5f); Moths(1, SW(s.x, s.h + 20f)); Forget(b); sideFoes.RemoveAt(i); continue; } }
                    else if (s.stun > 0f && s.doing == 9) { }
                    else
                    {
                        if (s.doing == 9) { s.doing = 0; s.t = 0f; } bool see = can && Mathf.Abs(dx) < (soldier ? 330f : 380f) && Mathf.Abs(dh) < 170f; switch (s.doing)
                        {
                            case 0: b.doing = Doing.Calm; if (see) s.face = Mathf.Sign(dx); s.vx = see ? s.face * (soldier ? 34f : 62f) : s.face * 40f; if (!see && s.t > 1.4f && Random.value < 0.01f) s.face = -s.face; if (see && s.t > (soldier ? 1.3f : 0.7f) + 0.35f * (i % 3)) { s.doing = 1; s.t = 0f; fx.Play("Charge", 0.25f, 0.2f, 0.15f); } break;
                            case 1: b.doing = Doing.Warn; b.t = s.t; s.vx = 0f; s.face = Mathf.Sign(dx); if (s.t > (soldier ? 0.7f : 0.45f)) { s.doing = 2; s.t = 0f; } break;
                            case 2: b.doing = Doing.Attack; s.vx = s.face * (soldier ? 330f : s.f.kind == TrailSideMap.Kind.Beetle ? 340f : 245f) * Difficulty.Of(0.8f, 1f, 1.12f); if (s.t > (soldier ? 1.15f : 0.85f)) { s.doing = 0; s.t = 0f; } break;
                        }
                        float nx = s.x + s.vx * dt; bool wall = nx < s.f.x0 || nx > s.f.x1; foreach (var o in sideFoes) if (o != s && o.f.kind != TrailSideMap.Kind.Spider && o.doing != 2 && s.doing != 2 && Mathf.Abs(o.x - nx) < 34f && Mathf.Abs(o.h - s.h) < 40f && Mathf.Abs(o.x - nx) < Mathf.Abs(o.x - s.x)) wall = true; if (wall) { if (s.doing == 2) { s.doing = 0; s.t = 0f; } if (nx < s.f.x0 || nx > s.f.x1) s.face = -s.face; } else s.x = nx;
                    }
                }
                b.pos = SW(s.x, s.h, 0.05f); if (!can || s.fled) continue;
                // Touching: from above he jumps on it, else it hurts.
                float wide = soldier ? 40f : 24f, tall = soldier ? 62f : spider ? 34f : 30f, lowH = spider ? s.h - 16f : s.h; if (Mathf.Abs(dx) > wide + 9f || SH > lowH + tall || SH + 56f < lowH) continue;
                if (sf.VY > 60f && prevH > lowH + tall * 0.45f) { sf.Bounce(); fx.Play("Pop", 0.8f, 0.1f); if (soldier && s.stun <= 0f) { fx.Play("Armor", 0.6f, 0.1f); fx.Burst(SW(s.x, s.h + 60f), Gold, 10, 3f, 0.25f, 0.3f); if (TellOnce(27)) { tip = "Its shell is too hard in the dark. Find a plug!"; tipT = 4f; } } else HitBeast(b, soldier ? 2f : 99f, Vector3.down); continue; }
                if (soldier && s.stun > 0f) continue; if (s.f.soft) { SideNip(); continue; } if (safeT <= 0f) { SideHurt("Ouch!", dx >= 0f ? 1f : -1f); s.doing = 0; s.t = -0.6f; if (inBlack != null) return; }
            }
        }
        /// <summary>Which way is out of the light from here?</summary>
        float LightAway(float x) { foreach (var l in sm.lights) if (l.open && x > l.x0 && x < l.x1) return x > (l.x0 + l.x1) * 0.5f ? 1f : -1f; return 1f; }
        /// <summary>A shot at one of them. False: it bounces off.</summary>
        bool SideHit(Beast b, float power) { var s = b.side_ as SideFoe; if (s == null || s.f.kind != TrailSideMap.Kind.Soldier || s.stun > 0f) return true; fx.Play("Ting", 0.6f, 0.1f, 0.05f); fx.Burst(b.Mid + Vector3.up * 0.7f, new Color(1f, 0.95f, 0.7f), 6, 2.4f, 0.2f, 0.25f); if (TellOnce(27)) { tip = "Its shell is too hard in the dark. Find a plug!"; tipT = 4f; } return false; }

        /// <summary>What FIRE leans toward in the side view: creatures ahead, plugs above and ahead.</summary>
        void SideTarget(Vector3 at, float range)
        {
            aimGrey = null; aimBeast = null; aimBreak = null; aimShip = aimBird = false; aimMark = null; range = Mathf.Min(range, 15f); float f = walk.Yaw < 90f ? 1f : -1f, best = 1e9f; bool hard = false; foreach (var s in sideFoes) { if (s.fled || !beasts.Contains(s.b)) continue; Vector3 d = s.b.Mid - at; if (d.z * f < 0.2f || d.magnitude > range || Mathf.Abs(d.y) > Mathf.Abs(d.z) * 1.3f + 1f) continue; bool armored = s.f.kind == TrailSideMap.Kind.Soldier && s.stun <= 0f; float score = d.magnitude + (armored ? 6f : 0f); if (score < best && SideClear(at, s.b.Mid)) { best = score; aimBeast = s.b; hard = armored; } }
            if (QueenThere) { Vector3 d = QueenMid - at; if (d.z * f > 0f) { aimMark = queenMark; aimBeast = null; best = queenStun > 0f ? 0f : 9f; hard = true; } }
            foreach (var m in marks) { if (m.view != sideMark || m == queenMark || !m.live()) continue; Vector3 d = m.pos - at; if (d.magnitude > range || d.z * f < -2.4f || d.y < -2f) continue; float score = d.magnitude * 0.9f + (aimBeast != null && !hard ? 5f : 0f); if (hard && queenStun > 0f) score += 50f; if (hard && QueenThere && Mathf.Abs(m.pos.z - QueenMid.z) < 3.6f) score = 1f; if (score < best && SideClear(at, Vector3.MoveTowards(m.pos, at, m == wallMark ? 2.6f : 1.5f))) { best = score; aimBeast = null; aimMark = m; } }
        }
        bool SideClear(Vector3 a, Vector3 b) { for (int i = 1; i < 12; i++) if (SideInside(Vector3.Lerp(a, b, i / 12f))) return false; return true; }
        bool SideInside(Vector3 p) { p -= SideO; return Mathf.Abs(p.x) < 3f && sm.Inside(p.z * 30f, p.y * 30f); }

        // ---------------------------------------------------------------- the woodpecker lets the light in

        float peckT = -1f;
        void StepPeck(float dt)
        {
            if (peckT < 0f) { if (SX > TrailSideMap.PeckX - 190f && SX < TrailSideMap.PeckX + 200f && SH < 300f) { peckT = 0f; } return; } float was = peckT; peckT += dt; var l = sm.lights[sm.mounds[1].light]; if (peckT < 1.5f && Mathf.Repeat(peckT, 0.22f) < dt) { fx.Play("Ting", 0.6f, 0.05f); fx.Play("Crack", 0.25f, 0.2f); fx.Burst(SW(TrailSideMap.PeckX, 330f, 0.6f), new Color(0.85f, 0.6f, 0.35f), 6, 2.5f, 0.2f, 0.4f); } if (was < 1.6f && peckT >= 1.6f) { l.open = true; l.t = 0f; fx.Play("Pop", 0.9f); fx.Play("Star", 0.8f); shake = 0.4f; fx.Burst(SW(TrailSideMap.PeckX, 330f, 0.6f), DayIn, 50, 6f, 0.4f, 1f); fx.Burst(SW(10575f, 330f, 1f), new Color(0.85f, 0.6f, 0.35f), 16, 3f, 0.3f, 0.7f); } if (was < 3.4f && peckT >= 3.4f && PeckSeen) Say("Flex", "...He looks so proud of that hole.");
        }

        // ---------------------------------------------------------------- the dark run: the swarm waits between the sunbeams

        void StepDarkRun(float dt)
        {
            // On the floor and out of the light, eyes gather; then they run at him. On a step he is safe, but they chew at it (StepChewed).
            if (rushRest > 0f) rushRest -= dt; bool zone = SX > TrailSideMap.Dark0 + 40f && SX < TrailSideMap.Dark1 && SH < 90f && sf.Carry <= 0f, lit = !zone || LitHere(SX), low = zone && sf.OnGround; float most = Difficulty.Of(2.2f, 1.45f, 1.1f);
            sideDark = Mathf.Clamp(sideDark + (lit ? -dt * 3f : low && rushRest <= 0f ? dt : 0f), 0f, most); if (!lit && Mathf.Repeat(sideDark, 0.35f) < dt) fx.Play("Crack", 0.15f + 0.2f * sideDark / most, 0.4f); if (sideDark >= most && rush.Count == 0) StartRush(); StepRush(dt, lit || !low);
        }
        float DarkShare => sideDark / Difficulty.Of(2.2f, 1.45f, 1.1f);

        // ---------------------------------------------------------------- the climb: the swarm eats its way up from below

        float swarmH = -500f; bool swarmGo;
        void StepSwarm(float dt)
        {
            if (lanternLit >= 3) return; if (!swarmGo) { if (SX > TrailSideMap.Climb0 + 60f && SX < 13960f && SH < 400f) { swarmGo = true; swarmH = -420f; fx.Play("Boom", 0.8f); fx.Play("Crack", 1f); shake = 0.9f; fx.PlayMusic("HollowEscape", 0.4f); Big("Climb!"); Say("Flex", "They're coming up through the floor!"); } return; }
            if (SX > 13960f && SH > TrailSideMap.TopH - 20f) return; float gap = SH - swarmH; if (sf.Carry <= 0f) swarmH += dt * (gap > 620f ? 210f : gap > 420f ? 105f : gap > 220f ? 62f : 44f) * Difficulty.Of(0.75f, 1f, 1.15f); swarmH = Mathf.Min(swarmH, TrailSideMap.TopH - 90f); shake = Mathf.Max(shake, Mathf.InverseLerp(260f, 60f, gap) * 0.35f); if (Mathf.Repeat(Time.time, 0.5f) < dt) fx.Play("Crack", Mathf.InverseLerp(700f, 100f, gap) * 0.4f, 0.4f);
            if (gap < 16f && sf.Carry <= 0f) { fx.Burst(walk.Position, new Color(0.8f, 0.5f, 0.3f), 30, 5f, 0.3f, 0.6f); swarmH = Mathf.Min(swarmH - 330f, -sf.SafeY - 230f); SideFall(); if (inBlack == null) Toast("The moths pull you out!"); }
        }

        // ---------------------------------------------------------------- words, once each

        void SideWords()
        {
            if (SX > 160f && SX < 1100f && TellOnce(12)) Say("Flex", "Something is chewing. A lot of somethings."); if (SX > 1180f && SX < 2300f && TellOnce(13)) { Say("Nyx", "Flex? I can hear you through the bark. See that plug? It's daylight out here!"); tip = "FIRE at the wooden plug"; tipT = 7f; } if (SX > 2560f && SX < 3000f && SH < 60f && TellOnce(14)) { tip = "Two roads: the tunnel, or jump to the vine"; tipT = 5f; } if (sf.Climb != null && TellOnce(11)) { tip = "Push up to climb"; tipT = 3f; } if (SX > 7760f && SX < 7900f && TellOnce(15)) { tip = "Jump to the rope. He grabs it by himself"; tipT = 7f; } if (SX > 9060f && SX < 9900f && TellOnce(16)) { Say("Flex", "A round acorn. A round plate. I see where this is going."); } if (SX > TrailSideMap.Dark0 - 60f && SX < TrailSideMap.Dark1 && TellOnce(17)) { Say("Flex", "All those eyes..."); tip = "Run from light to light"; tipT = 6f; }
        }

        /// <summary>Drawn over the game: the dark closing in.</summary>
        Texture2D edgeTex;
        void SideHud(float w, float h)
        {
            if (!sideOn) return; float k = DarkShare; if (k > 0.05f) { if (edgeTex == null) { edgeTex = new Texture2D(48, 48, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) { float u = (x - 23.5f) / 23.5f, v = (y - 23.5f) / 23.5f; edgeTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.25f, Mathf.Sqrt(u * u + v * v))))); } edgeTex.Apply(); } GUI.color = new Color(0.05f, 0f, 0.02f, 0.95f * k); GUI.DrawTexture(new Rect(0f, 0f, w, h), edgeTex); GUI.color = Color.white; } QueenHud(w, h);
        }
    }
}
