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
            switch (trailStop) { case 1: Foot(20f); break; case 2: Foot(72f); break; case 3: Foot(126f); break; case 4: Foot(172f); break; case 5: Foot(248f); break; case 6: Foot(284f); break; case 7: Air(0f, 20f, 326f); break; case 8: Air(6f, 11f, 392f); break; case 9: Air(0f, 11f, 490f); break; case 10: Foot(624f); break; case 11: Foot(664f); break; case 12: Foot(690f); break; case 13: Air(0f, 11f, 736f); StartCrack(); break; case 14: Air(0f, 12f, 862f); StartCrack(); break; case 15: Foot(984f); SplitLog(1f); break; default: Foot(1004f); trailStop = 0; break; }
        }
        void AutoNote(string s) { string line = $"{(int)autoT / 60}:{(int)autoT % 60:00} {s} (hearts lost {save.heartsLost})"; autoLog += line + "\n"; Debug.Log("[Trail] " + line); System.IO.Directory.CreateDirectory("Builds/shots"); System.IO.File.WriteAllText("Builds/shots/trail.txt", autoLog); }
        float autoMark; int autoRound;
        void TrailBot(float dt)
        {
            if (!trailAuto || paused) return; if (trailPage == 3) { AutoNote($"DONE, moths {pageMoths}, carvings {pageCarve}"); trailAuto = false; Time.timeScale = 1f; return; } if (place != Place.Trail) return; autoT += dt; Time.timeScale = 2f; Vector3 l = Me - TrailRoute.O; if (l.z > autoMark + 40f || l.z < autoMark - 200f) { autoMark = l.z; AutoNote("z " + (int)l.z); }
            if (film != null || inBlack != null || mode != Mode.Walk && mode != Mode.Fly) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); return; } autoJump -= dt; if ((Me - autoWas).magnitude > 1.5f) { autoWas = Me; autoStuck = 0f; } else autoStuck += dt; if (autoStuck > 25f) { autoStuck = 0f; AutoNote($"STUCK at {(int)l.x} {(int)l.y} {(int)l.z}"); }
            if (mode == Mode.Fly)
            {
                // Look 14 m ahead along the tunnel: the risky ways, so they get tested.
                float want = l.z + 13f; Vector3 aim = new Vector3(0f, 14f, want); float best = 1e9f; foreach (var t in route.tubes) { if (t.open && l.z > 345f && l.z < 950f || t.name == "window" || t.name == "safeA" || t.name == "riskB" || t.name == "lastL") continue; foreach (var p in t.at) if (Mathf.Abs(p.z - want) < best) { best = Mathf.Abs(p.z - want); aim = p; } }
                foreach (var h in thorns) if (!h.gone && h.at.z - TrailRoute.O.z > l.z && h.at.z - TrailRoute.O.z < l.z + 22f) { route.Outside(h.at - TrailRoute.O, out var m, out float r); aim += (m - (h.at - TrailRoute.O)).normalized * r * 0.45f; break; }
                Vector3 d = aim - l; float yaw = Mathf.DeltaAngle(sim.Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), up = Mathf.Atan2(d.y, d.z) * Mathf.Rad2Deg; input.Drive(new Vector2(Mathf.Clamp(yaw / 14f, -1f, 1f), Mathf.Clamp(up / tuning.maxPitch, -1f, 1f)), Vector2.zero, true, false, false, false, false); return;
            }
            Vector3 goal = TrailRoute.OnWay(l.z + 5f); bool jump = false, fire = beasts.Count > 0 || l.z > 150f && l.z < 230f; if (swing >= 0 || toss != null) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); return; }
            if (l.z > 74f && l.z < 108f) { foreach (var s in Stones) if (s.y > l.z + 1.5f) { goal = new Vector3(s.x, s.z, s.y); break; } bool edge = true; foreach (var s in Stones) if (Mathf.Abs(s.y - l.z) < 0.7f) edge = true; jump = walk.OnGround && edge && l.z > 77f; }
            if (gateT <= 0f && l.z > 128f && l.z < 160f) { goal = boulder.held ? new Vector3(PlateAt.x - 1f, 0f, PlateAt.z - 2.5f) : boulder.pos - TrailRoute.O + new Vector3(0f, 0f, -4f); if (!boulder.held && !boulder.flying && beamCan && autoJump <= 0f) { autoJump = 1f; input.DriveBeam(true, true); } else input.DriveBeam(false, false); if (boulder.held) fire = false; }
            for (int i = 0; i < 3; i++) if (l.z > SwingZ[i] - 17f && l.z < SwingZ[i] - 4f) { goal = new Vector3(0f, 0f, SwingZ[i] - 10.6f); jump = l.z > SwingZ[i] - 13.5f && walk.OnGround; }
            if (l.z > 289.8f && l.z < 300f) jump = walk.OnGround; if (l.z > 690f && l.z < 730f && plugT < 0f) { goal = new Vector3(6f, 0f, 696f); camYaw = Mathf.MoveTowardsAngle(camYaw, Bearing(l, PlugAt), 200f * dt); if (beamCan && grabLoose == plug && autoJump <= 0f) { autoJump = 1f; input.DriveBeam(true, true); } else input.DriveBeam(false, false); if ((l - goal).magnitude < 5f) goal = l; }
            Vector3 go = goal - l; go.y = 0f; go = Vector3.ClampMagnitude(go, 1f); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n = Mathf.Sin(camYaw * Mathf.Deg2Rad); if (jump && autoJump > 0f) jump = false; if (jump) autoJump = 0.5f; input.Drive(new Vector2(go.x * c - go.z * n, go.x * n + go.z * c), Vector2.zero, fire, jump, jump, false, false);
        }
    }
}
