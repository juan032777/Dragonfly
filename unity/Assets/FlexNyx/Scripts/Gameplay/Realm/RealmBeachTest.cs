using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>A simple test player for level 2, only for the one run at the end of build parts 6 and 12 (tour command "call StartBeachBot"). It plays the usual way through and writes the times to Builds/shots/beach.txt.</summary>
    public partial class RealmLevel
    {
        bool beachAuto; float beachStuck, beachHop; Vector3 beachAt; string beachLog = "", beachWhere = "";
        void StartBeachBot() { beachAuto = true; noHurt = false; beachLog = ""; beachWhere = ""; EnterBeach(true); }
        void BeachNote(string s) { string line = $"{(int)beachT / 60}:{beachT % 60:00.0} {s}  hearts {hearts}, lost {save.heartsLost}, falls {beachFalls}, fps {fps:0}"; beachLog += line + "\n"; Debug.Log("[Beach] " + line); System.IO.File.WriteAllText("Builds/shots/beach.txt", beachLog); }
        void BeachBot(float dt)
        {
            if (!beachAuto || paused) return; Time.timeScale = 2f; if (trailPage == 5) { BeachNote("DONE"); beachAuto = false; Time.timeScale = 1f; return; } if (place != Place.Beach) return; Vector3 l = BeachMe; if (shaftOn && film == null && inBlack == null) { ShaftBot(); return; } if (gloomOn && film == null && inBlack == null) { input.Drive(gloomDrive, Vector2.zero, gloomFire, false, false, false, false); return; } string at = waveS == Wave_.Fly ? "wave " + (int)(waveX / 100f) : film != null ? $"film {(int)Me.x}" : topLamp ? "top" : InTheCastle ? "castle floor " + Mathf.RoundToInt((l.y - BeachRoute.CastleY) / 6f) : "z " + (int)(l.z / 40f) * 40; if (at != beachWhere && (film != null || mode == Mode.Fly || walk.OnGround)) { beachWhere = at; BeachNote(at); }
            if (film != null || inBlack != null || mode != Mode.Walk && mode != Mode.Fly) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); beachStuck = 0f; return; }
            if (mode == Mode.Fly)
            {
                Vector2[] gap = { new Vector2(5f, -5f), new Vector2(7f, 2.4f), new Vector2(6f, -1.1f) }; Vector2 go_ = waveX < WeedAt + 4f ? new Vector2(5.5f, 2f) : waveX < BurstAt[0] + 5f ? gap[0] : waveX < BurstAt[1] + 5f ? gap[1] : waveX < CrestAt ? PodLine(waveX + 4f) : gap[2]; bool spin = Mathf.Abs(waveX - WeedAt + 6f) < 1.5f; input.Drive(new Vector2(Mathf.Clamp((waveP.y - go_.y) * 0.5f, -1f, 1f), Mathf.Clamp((go_.x - waveP.x) * 0.5f, -1f, 1f)), Vector2.zero, waveX > 330f, spin, spin, false, false); return;
            }
            if (Slinging || waveS == Wave_.Run) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); beachStuck = 0f; return; }
            if ((Me - beachAt).magnitude > 1.5f) { beachAt = Me; beachStuck = 0f; } else beachStuck += dt; if (beachStuck > 20f) { beachStuck = 0f; BeachNote($"STUCK at {l.x:0} {l.y:0.0} {l.z:0}"); } beachHop -= dt;
            Vector3 goal; bool jump = beachStuck > 1.2f && beachHop <= 0f, fire = false, hold = false; foreach (var m in marks) if (m.foe && m.live() && (m.pos - Me).sqrMagnitude < 26f * 26f) fire = true;
            if (InTheCastle && l.z > 356f)
            {
                float x = l.x - BeachRoute.CastleX, z = l.z - BeachRoute.CastleZ, r = Mathf.Sqrt(x * x + z * z), a = Mathf.Atan2(z, x) * Mathf.Rad2Deg, y = l.y - BeachRoute.CastleY; int floor = y > 17.5f ? 3 : y > 11.7f ? 2 : y > 5.7f ? 1 : 0; Vector3 Ring(float to, float rad) { float step = Mathf.Clamp(Mathf.DeltaAngle(a, to), -24f, 24f); return BeachRoute.InCastle((a + step) * Mathf.Deg2Rad, rad, 0f); }
                if (floor == 3) goal = Ring(topLamp ? 95f : 84f, 15.6f);
                else if (!walk.OnGround && walk.VY < 30f && y > floor * 6f + 2.4f) { float to = floor == 0 ? 145f : floor == 1 ? 32f : 140f; goal = Ring(to, 15f); hold = true; }
                else if (floor == 0) { goal = Mathf.Abs(Mathf.DeltaAngle(a, 175f)) > 14f ? Ring(175f, 9.5f) : BeachRoute.InCastle(175f * Mathf.Deg2Rad, 14.4f, 0f); if (r < 5f) goal = BeachRoute.InCastle(-150f * Mathf.Deg2Rad, 9.5f, 0f); if (Mathf.Abs(Mathf.DeltaAngle(a, 175f)) < 14f && r > 10.2f && r < 12.4f && walk.OnGround) jump = true; }
                else if (floor == 1) { if (!sandOpen && a > 90f && a < 140f) { goal = BeachRoute.InCastle(115f * Mathf.Deg2Rad, 14f, 0f); fire = true; } else if (sandOpen && !shellGot) goal = BeachRoute.InCastle(115f * Mathf.Deg2Rad, 16.8f, 0f); else { goal = Ring(-5f, 15f); if (Mathf.Abs(Mathf.DeltaAngle(a, -5f)) < 27f && walk.OnGround) jump = true; } }
                else { goal = Ring(173f, 15f); if (Mathf.Abs(Mathf.DeltaAngle(a, 173f)) < 17f && walk.OnGround) jump = true; }
            }
            else if (slingNext != null) { goal = slingNext.at - BeachRoute.O; if (new Vector2(goal.x - l.x, goal.z - l.z).magnitude < 7.5f && walk.OnGround) jump = true; }
            else if (l.z > 326f) goal = new Vector3(BeachRoute.CastleX, 0f, BeachRoute.CastleZ - (l.z > 350f ? 8f : 16f));
            else goal = BeachRoute.On(l.z + 6f, l.z > 84f && l.z < 126f ? -9f : l.z > 262f ? -2.5f : 0f);
            Vector3 go = goal - l; go.y = 0f; go = Vector3.ClampMagnitude(go, 1f); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n = Mathf.Sin(camYaw * Mathf.Deg2Rad); if (jump && beachHop > 0f) jump = false; if (jump) beachHop = 0.7f; input.Drive(new Vector2(go.x * c - go.z * n, go.x * n + go.z * c), Vector2.zero, fire, jump || hold, jump, false, false);
        }
    }
}
