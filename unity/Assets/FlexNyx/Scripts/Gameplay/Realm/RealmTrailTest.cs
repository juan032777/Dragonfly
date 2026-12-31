using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Test help for level 1. F8: into the level, then on to its next part. Shift+F8: a simple test player runs it from the beginning; the result goes to Builds/shots/trail.txt.</summary>
    public partial class RealmLevel
    {
        int trailStop = -1; bool trailAuto, autoSkips; float autoT, autoJump, autoStuck; Vector3 autoWas; string autoLog = "";
        void TrailTour(bool auto)
        {
            Hush(); film = null; glance = 0f; if (UnityEngine.InputSystem.Keyboard.current.f7Key.wasPressedThisFrame) { if (place != Place.Out) LeaveInside(); Vector3 s = new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z); StandAt(s, map.start.yaw); land.Update(s, true); return; } if (auto) { trailAuto = !trailAuto; autoSkips = trailAuto; autoLog = ""; autoT = 0f; if (!trailAuto) { Time.timeScale = 1f; return; } EnterTrail(true); return; }
            if (place != Place.Trail) { trailStop = 0; EnterTrail(true); return; } trailStop++; void Foot(float z, float x = 0f) { route.flying = false; route.minZ = -999f; route.maxZ = 9999f; Vector3 p = TRP(TrailRoute.OnWay(z, x)); StandAt(p, 0f); point = new Point_ { at = p }; checkpoint = lastDry = p; } void Air(float x, float y, float z) { point = new Point_ { at = TL(x, y, z), fly = true }; FlyAt(point.at, 0f); }
            void Side(float x, float h, int lit = 1) { if (route == null) return; hearts = maxHearts; halfGone = false; point = new Point_ { at = SW(x, h), side = lit }; EnterSide(lit, x, h); sf.X = x; }
            LeaveSide(); switch (trailStop) { case 1: Foot(20f); break; case 2: Foot(72f); break; case 3: Foot(126f); break; case 4: Foot(172f); break; case 5: Foot(248f); break; case 6: Foot(284f); break; case 7: Air(0f, 20f, 326f); break; case 8: Air(0f, 11f, 490f); break; case 9: Foot(526f); break; case 10: Side(1150f, 0f); break; case 11: Side(1780f, 0f); break; case 12: Side(2780f, 0f); break; case 13: Side(4000f, 600f); break; case 14: Side(6330f, 0f); break; case 15: Side(7760f, 60f); break; case 16: Side(9080f, 0f); break; case 17: Side(10500f, 0f); break; case 18: Side(11260f, 0f, 2); break; case 19: Side(13220f, 0f, 2); break; case 20: Side(13440f, 1950f, 2); break; case 21: Side(14120f, TrailSideMap.TopH, 3); break; case 22: Air(0f, 11f, 736f); StartCrack(); break; case 23: Air(0f, 12f, 862f); StartCrack(); break; case 24: Foot(984f); SplitLog(1f); break; default: Foot(1004f); trailStop = 0; break; }
        }
        void AutoNote(string s) { string line = $"{(int)autoT / 60}:{(int)autoT % 60:00} {s} (hearts lost {save.heartsLost})"; autoLog += line + "\n"; Debug.Log("[Trail] " + line); System.IO.Directory.CreateDirectory("Builds/shots"); System.IO.File.WriteAllText("Builds/shots/trail.txt", autoLog); }
        float autoMark; int autoRound;
        void TrailBot(float dt)
        {
            if (!trailAuto || paused) return; BotShot("level1"); if (sideOn && film == null) { autoT += dt; Time.timeScale = 2f; float mark = SX + SH; if (Mathf.Abs(mark - autoSideMark) > 400f) { autoSideMark = mark; AutoNote($"side {(int)SX},{(int)SH}"); } bool shoot = sideFoes.Count > 0 || QueenThere || autoPlug; input.Drive(autoStick, Vector2.zero, shoot, false, false, false, false); return; } if (trailPage == 3) { AutoNote($"DONE, moths {pageMoths}, carvings {trailCarvings}"); trailAuto = false; Time.timeScale = 1f; return; } if (place != Place.Trail) return; autoT += dt; Time.timeScale = 2f; Vector3 l = Me - TrailRoute.O; if (l.z > autoMark + 40f || l.z < autoMark - 200f) { autoMark = l.z; AutoNote("z " + (int)l.z); }
            if (film != null || inBlack != null || mode != Mode.Walk && mode != Mode.Fly) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); return; } autoJump -= dt; if ((Me - autoWas).magnitude > 1.5f) { autoWas = Me; autoStuck = 0f; } else autoStuck += dt; if (autoStuck > 25f) { autoStuck = 0f; AutoNote($"STUCK at {(int)l.x} {(int)l.y} {(int)l.z}"); }
            if (mode == Mode.Fly)
            {
                // Look 14 m ahead along the tunnel: the risky ways, so they get tested.
                float want = l.z + 13f; Vector3 aim = new Vector3(0f, 14f, want); float best = 1e9f; foreach (var t in route.tubes) { if (t.open && l.z > 345f && l.z < 950f || t.name == "safeA" || t.name == "lastL") continue; foreach (var p in t.at) if (Mathf.Abs(p.z - want) < best) { best = Mathf.Abs(p.z - want); aim = p; } }
                foreach (var h in thorns) if (!h.gone && h.at.z - TrailRoute.O.z > l.z && h.at.z - TrailRoute.O.z < l.z + 22f) { route.Outside(h.at - TrailRoute.O, out var m, out float r); aim += (m - (h.at - TrailRoute.O)).normalized * r * 0.45f; break; }
                Vector3 d = aim - l; float yaw = Mathf.DeltaAngle(sim.Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), up = Mathf.Atan2(d.y, d.z) * Mathf.Rad2Deg; input.Drive(new Vector2(Mathf.Clamp(yaw / 14f, -1f, 1f), Mathf.Clamp(up / tuning.maxPitch, -1f, 1f)), Vector2.zero, true, false, false, false, false); return;
            }
            Vector3 goal = TrailRoute.OnWay(l.z + 5f); bool jump = false, fire = beasts.Count > 0 || l.z > 150f && l.z < 230f; if (swing >= 0 || toss != null) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); return; }
            if (l.z > 74f && l.z < 108f) { foreach (var s in Stones) if (s.y > l.z + 1.5f) { goal = new Vector3(s.x, s.z, s.y); break; } bool edge = true; foreach (var s in Stones) if (Mathf.Abs(s.y - l.z) < 0.7f) edge = true; jump = walk.OnGround && edge && l.z > 77f; }
            if (gateT <= 0f && l.z > 128f && l.z < 160f) { goal = boulder.held ? new Vector3(PlateAt.x - 1f, 0f, PlateAt.z - 2.5f) : boulder.pos - TrailRoute.O + new Vector3(0f, 0f, -4f); if (!boulder.held && !boulder.flying && beamCan && autoJump <= 0f) { autoJump = 1f; input.DriveBeam(true, true); } else input.DriveBeam(false, false); if (boulder.held) fire = false; }
            for (int i = 0; i < 3; i++) if (l.z > SwingZ[i] - 17f && l.z < SwingZ[i] - 4f) { goal = new Vector3(0f, 0f, SwingZ[i] - 10.6f); jump = l.z > SwingZ[i] - 13.5f && walk.OnGround; }
            if (l.z > 289.8f && l.z < 300f) jump = walk.OnGround;
            Vector3 go = goal - l; go.y = 0f; go = Vector3.ClampMagnitude(go, 1f); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n = Mathf.Sin(camYaw * Mathf.Deg2Rad); if (jump && autoJump > 0f) jump = false; if (jump) autoJump = 0.5f; input.Drive(new Vector2(go.x * c - go.z * n, go.x * n + go.z * c), Vector2.zero, fire, jump, jump, false, false);
        }

        // ---------------------------------------------------------------- the test player in the side view: tries jumps in his head with the real movement code and takes the one that gets him furthest along this route

        static Vector2 V(float x, float h) => new Vector2(x, h); static readonly Vector2[] SideRoute = { V(120f, 0f), V(479f, 0f), V(762f, 0f), V(1100f, 0f), V(1475f, 0f), V(1851f, 0f), V(2227f, 0f), V(2564f, 0f), V(2901f, 0f), V(3277f, 0f), V(3653f, 0f), V(4028f, 0f), V(4404f, 0f), V(4780f, 0f), V(5155f, 0f), V(5531f, 0f), V(5907f, 0f), V(6282f, 0f), V(6647f, 40f), V(7022f, 40f), V(7302f, 60f), V(7586f, 70f), V(8729f, 60f), V(8943f, 60f), V(9200f, 110f), V(9817f, 0f), V(10193f, 0f), V(10569f, 0f), V(10879f, 0f), V(11255f, 0f), V(11630f, 0f), V(12006f, 0f), V(12343f, 0f), V(12719f, 0f), V(13056f, 0f), V(13432f, 0f), V(13816f, 330f), V(13644f, 440f), V(13502f, 550f), V(13330f, 660f), V(13416f, 1010f), V(13874f, 1130f), V(13803f, 1250f), V(13619f, 1370f), V(13435f, 1490f), V(13416f, 1950f), V(13706f, 2060f), V(13742f, 2290f), V(13510f, 2400f), V(13496f, 2850f), V(13744f, 2960f), V(14001f, 3060f), V(14377f, 3060f) };
        Vector2 autoStick; float autoSideMark; bool autoPlug; int autoAt, autoWait; readonly List<Vector3> autoPlan = new List<Vector3>(); int autoStep; FlexOnFoot autoFlex; static readonly System.Reflection.MethodInfo Copy_ = typeof(object).GetMethod("MemberwiseClone", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        void SideBot(ref Vector2 stick)
        {
            if (autoFlex != sf) { autoFlex = sf; autoPlan.Clear(); autoStep = 0; autoAt = 0; for (int i = 0; i < SideRoute.Length; i++) if (SideRoute[i].x < SX - 40f && SH > SideRoute[i].y - 60f) autoAt = i + 1; } void Go(float x) { autoStick = new Vector2(x, 0f); } autoPlug = false; foreach (var l in sm.lights) if (!l.open && !l.always && !l.boss && Mathf.Abs(l.x - SX) < 330f && l.x > SX - 60f) autoPlug = true;
            if (sf.Carry > 0f) { autoPlan.Clear(); autoStep = 0; Go(0f); stick = Vector2.zero; float near = 1e9f; for (int i = 0; i < SideRoute.Length; i++) { float d = Mathf.Abs(SideRoute[i].x - sf.SafeX) + 2f * Mathf.Abs(SideRoute[i].y + sf.SafeY); if (d < near) { near = d; autoAt = i; } } return; }
            if (QueenThere) { QueenBot(); stick = autoStick; return; }
            if (sf.SwingOn != null) { autoPlan.Clear(); autoStep = 0; Go(1f); stick = autoStick; if (sf.SwingOn.th > 0.62f && sf.SwingOn.w > 0.3f && sf.SwingOn.age > 0.4f) { sf.Press(); for (int i = 0; i < 9; i++) autoPlan.Add(new Vector3(1f, 0f, 0f)); autoPlan.Add(new Vector3(1f, 1f, 0f)); for (int i = 0; i < 90; i++) autoPlan.Add(new Vector3(1f, 0f, i == 4 ? 1f : 0f)); } return; }
            if (sf.Climb != null) { autoPlan.Clear(); autoStep = 0; autoStick = new Vector2(0f, 1f); stick = new Vector2(0f, -1f); return; }
            if (autoStep < autoPlan.Count && !(sf.OnGround && autoStep > 14 && autoPlan.Count > 40)) { var q = autoPlan[autoStep++]; if (q.y > 0f) SidePress(); if (q.z > 0f && sf.Hold) sf.Release(); Go(q.x); stick = autoStick; return; }
            autoPlan.Clear(); autoStep = 0; if (sf.Hold) sf.Release(); if (!sf.OnGround) { stick = autoStick; return; } if (autoWait > 0) { autoWait--; Go(0f); stick = Vector2.zero; return; }
            if (!acornIn && SX > 9185f && SX < 9640f) { if (SX < sm.acornX) { Go(1f); stick = autoStick; return; } for (int i = 0; i < SideRoute.Length; i++) if (SideRoute[i].x == 9200f) autoAt = i; } for (int i = Mathf.Min(SideRoute.Length - 1, autoAt + 4); i >= autoAt; i--) if (Mathf.Abs(SideRoute[i].x - SX) < 70f && Mathf.Abs(SideRoute[i].y - SH) < 10f) { autoAt = i + 1; break; } if (autoAt >= SideRoute.Length) { Go(SX < 14380f ? 1f : 0f); stick = autoStick; return; }
            Vector2 goal = SideRoute[autoAt]; float Far(FlexOnFoot f) { Vector2 p = f.Climb != null ? new Vector2(f.Climb.x + 16f, -f.Climb.y0) : new Vector2(f.X, -f.Y); if (f.SwingOn != null) p.x += 120f; return Mathf.Abs(goal.x - p.x) + 1.6f * Mathf.Abs(goal.y - p.y); } float best = Far(sf) - 6f; List<Vector3> plan = null; float D = Mathf.Sign(goal.x - SX);
            foreach (float dir in new[] { D, -D }) foreach (int run in new[] { -1, 0, 12 }) foreach (int hold in new[] { 4, 16 }) foreach (int two in new[] { -1, 24, 40 }) foreach (int cut in new[] { 999, 30, 48 })
            {
                if (run < 0 && (hold > 4 || two > 0 || cut < 999)) continue; var f = (FlexOnFoot)Copy_.Invoke(sf, null); f.CrateBroken = null; f.SwingStarted = null; var got = new List<Vector3>(); bool bad = false; void Do(float x, float press, float let) { got.Add(new Vector3(x, press, let)); if (press > 0f) f.Press(); if (let > 0f) f.Release(); f.Silk = sf.Silk; f.Step(new Vector2(x, 0f)); foreach (var t in sm.thorns) if (f.X > t.x0 - 14f && f.X < t.x1 + 14f && -f.Y < t.h + 32f && -f.Y > t.h - 10f) bad = true; if (-f.Y < (f.X > 13960f ? TrailSideMap.TopH - 200f : -260f)) bad = true; }
                if (run < 0) { for (int i = 0; i < 9; i++) Do(dir, 0f, 0f); if (!f.OnGround && f.Climb == null) continue; } else { for (int i = 0; i < run && f.OnGround; i++) Do(dir, 0f, 0f); if (!f.OnGround) continue; for (int i = 0; i < 170 && !bad; i++) { Do(i < cut ? dir : 0f, i == 0 || i == two ? 1f : 0f, i == hold || two > 0 && i == two + 3 ? 1f : 0f); if (f.OnGround && i > 1 || f.Climb != null || f.SwingOn != null) break; } } if (bad) continue; float far = Far(f); if (far < best) { best = far; plan = got; }
            }
            if (plan == null) { autoWait = 8; Go(0f); } else autoPlan.AddRange(plan); stick = autoStick;
        }
        void QueenBot()
        {
            if (sf.Hold && sf.VY > -200f) sf.Release(); float dx = SX - queenX; float want = SX; if (queen == Queen_.Stun) want = queenX + (dx >= 0f ? 170f : -170f); else { float side = queenX > TrailSideMap.ArenaMid ? 14640f : 14860f; want = side; } bool hole = sf.OnGround && sm.FloorAt(SX + Mathf.Sign(want - SX) * 45f, SH + 5f) < SH - 20f; autoStick = new Vector2(Mathf.Abs(want - SX) < 16f ? 0.001f * -dx : Mathf.Sign(want - SX), 0f); if (Mathf.Abs(autoStick.x) < 0.3f && sf.OnGround) sf.Face = dx > 0f ? -1 : 1; if (hole && Mathf.Abs(want - SX) > 16f) SidePress(); if (queen == Queen_.Charge && sf.OnGround && Mathf.Abs(dx) < 230f) SidePress(); else if (queen == Queen_.Charge && !sf.OnGround && sf.Flutter && sf.VY > -60f && Mathf.Abs(dx) < 200f) SidePress();
        }
    }
}
