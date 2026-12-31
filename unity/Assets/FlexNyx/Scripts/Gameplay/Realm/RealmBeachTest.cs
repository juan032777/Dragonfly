using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>A simple test player for level 2, only for the one run at the end of build parts 6 and 12 (tour command "call StartBeachBot"). It plays the usual way through and writes the times to Builds/shots/beach.txt.</summary>
    public partial class RealmLevel
    {
        bool beachAuto; float beachStuck, beachHop, shellWait; Vector3 beachAt; string beachLog = "", beachWhere = "";
        void StartBeachBot() { beachAuto = true; noHurt = true; shellWait = 0f; beachLog = ""; beachWhere = ""; EnterBeach(true); }
        /// <summary>In the glass tunnel: to the next switch that is off, then the run.</summary>
        void TunnelBot(Vector3 l)
        {
            Vector3 goal; bool fire = false, jump = beachStuck > 1.5f && beachHop <= 0f; foreach (var m in marks) if (m.foe && m.live() && (m.pos - Me).sqrMagnitude < 200f) fire = true; string at = $"tunnel {TunnelRoute.Near(l).way}/{TunnelRoute.Near(l).i / 10 * 10} run {runOn}"; if (at != beachWhere) { beachWhere = at; BeachNote(at); }
            if (runOn) goal = TunnelRoute.OnRun(TunnelRoute.RunAt(l) + 4f, out _);
            else
            {
                int k = 0; while (k < 3 && switches[k].on) k++; k = Mathf.Min(k, 2); int[] from = { 11, 24, 39 }; var b = TunnelRoute.Near(l); TunnelRoute.Bay Of(int way, int i) => TunnelRoute.bays.Find(q => q.way == way && q.i == i);
                if (b.way == k + 1) { var n = Of(b.way, b.i + 1); goal = n != null ? n.Mid : switches[k].at; if (new Vector2(switches[k].at.x - l.x, switches[k].at.z - l.z).magnitude < 7f) goal = switches[k].at; }
                else if (b.way > 0) { var n = Of(b.way, b.i - 1); goal = n != null ? n.Mid : TunnelRoute.bays[from[b.way - 1]].Mid; }
                else if (b.i == from[k] && (l - b.Mid).magnitude < 3f) goal = Of(k + 1, 0).Mid; else { int to = b.i < from[k] ? b.i + 1 : b.i > from[k] ? b.i - 1 : b.i; goal = TunnelRoute.bays[to].Mid; }
            }
            Vector3 go = goal - l; go.y = 0f; go = Vector3.ClampMagnitude(go, 1f); float c = Mathf.Cos(camYaw * Mathf.Deg2Rad), n_ = Mathf.Sin(camYaw * Mathf.Deg2Rad); if (jump) beachHop = 0.7f; input.Drive(new Vector2(go.x * c - go.z * n_, go.x * n_ + go.z * c), Vector2.zero, fire && !runOn, jump, jump, false, false);
        }
        void BeachNote(string s) { string line = $"{(int)beachT / 60}:{beachT % 60:00.0} {s}  hearts {hearts}, lost {save.heartsLost}, falls {beachFalls}, fps {fps:0}"; beachLog += line + "\n"; Debug.Log("[Beach] " + line); System.IO.File.WriteAllText("Builds/shots/beach.txt", beachLog); }
        void BeachBot(float dt)
        {
            if (!beachAuto || paused) return; BotShot("level2"); Time.timeScale = 2f; if (trailPage == 5) { BeachNote("DONE"); beachAuto = false; Time.timeScale = 1f; return; } if (place != Place.Beach) return; Vector3 l = BeachMe; if (shaftOn && film == null && inBlack == null) { ShaftBot(); return; } if (gloomOn && film == null && inBlack == null) { input.Drive(gloomDrive, Vector2.zero, gloomFire, false, false, false, false); return; } string at = waveS == Wave_.Fly ? "wave " + (int)(waveX / 100f) : film != null ? $"film {(int)Me.x}" : topLamp ? "top" : InTheCastle ? "castle floor " + Mathf.RoundToInt((l.y - BeachRoute.CastleY) / 6f) : "z " + (int)(l.z / 40f) * 40; if (at != beachWhere && (film != null || mode == Mode.Fly || walk.OnGround)) { beachWhere = at; BeachNote(at); }
            if (film != null || inBlack != null || mode != Mode.Walk && mode != Mode.Fly) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); beachStuck = 0f; return; }
            if (mode == Mode.Fly)
            {
                Vector2 go_ = waveX > PodAt && waveX < CrestAt ? PodLine(waveX + 4f) : new Vector2(5.6f, 0f); foreach (var f in rideFalls) if (f.x > waveX - 1f && f.x < waveX + 70f) { go_ = new Vector2(5.6f, f.gap); break; } bool spin = false; foreach (var k in sharks) if (!k.gone && k.leapt && k.x - waveX < 6f && k.x > waveX) spin = true; input.Drive(new Vector2(Mathf.Clamp((waveP.y - go_.y) * 0.5f, -1f, 1f), Mathf.Clamp((go_.x - waveP.x) * 0.5f, -1f, 1f)), Vector2.zero, false, spin, spin, false, false); return;
            }
            if (Slinging) { input.Drive(Vector2.zero, Vector2.zero, false, false, false, false, false); beachStuck = 0f; return; }
            if ((Me - beachAt).magnitude > 1.5f) { beachAt = Me; beachStuck = 0f; } else beachStuck += dt; if (beachStuck > 20f) { beachStuck = 0f; BeachNote($"STUCK at {l.x:0} {l.y:0.0} {l.z:0}"); } beachHop -= dt;
            if (tunnelOn) { TunnelBot(l); return; }
            Vector3 goal; bool jump = beachStuck > 1.2f && beachHop <= 0f, fire = false, hold = false; foreach (var m in marks) if (m.foe && m.live() && (m.pos - Me).sqrMagnitude < 26f * 26f) fire = true;
            if (cellarT > 0f && InTheCastle)
            {
                float cx = l.x - BeachRoute.CastleX, cz = l.z - BeachRoute.CastleZ, ca = Mathf.Atan2(cz, cx) * Mathf.Rad2Deg, off = Mathf.DeltaAngle(ca, CellarAngle * Mathf.Rad2Deg), high = l.y - BeachRoute.CastleY; if (Mathf.Repeat(Time.time, 8f) < dt) BeachNote($"court: angle {ca:0} r {Mathf.Sqrt(cx * cx + cz * cz):0.0} high {high:0.0}");
                goal = high > 3f ? new Vector3(BeachRoute.CastleX, 0f, BeachRoute.CastleZ) : Mathf.Abs(off) > 9f ? BeachRoute.InCastle((ca + Mathf.Clamp(off, -24f, 24f)) * Mathf.Deg2Rad, 9.5f, 0f) : CellarAt + Dir_(CellarYaw) * 0.4f;
            }
            else if (shellS <= Big_Shell.Push && l.z > 258f && l.z < 330f)
            {
                Vector3 s_ = ShellPlace(out float yaw_), d_ = Dir_(yaw_), back = s_ - d_ * 4.6f, off = l - s_; float along = Vector3.Dot(off, d_), side_ = Vector3.Dot(off, Quaternion.Euler(0f, 90f, 0f) * d_); if (along > -2.6f && Mathf.Abs(side_) < 4.2f) goal = l + Quaternion.Euler(0f, 90f, 0f) * d_ * (side_ < 0f ? -4f : 4f) - d_ * 2f; else if (along > -2.6f) goal = l - d_ * 4f; else goal = Mathf.Abs(side_) > 1.4f ? back : l + d_ * 3f - Quaternion.Euler(0f, 90f, 0f) * d_ * side_; jump = false; if (along < -2.4f && Mathf.Abs(side_) < 2.2f) fire = false; shellWait += dt; if (shellWait > 75f) { shellWait = -9999f; BeachNote("SKIPPED the shell"); shellS = Big_Shell.Dash; shellT = 0f; shellV = 2.6f; shellAt = 0f; pushing = pushHeld = false; ClimbArms(0f); } if (Mathf.Repeat(Time.time, 6f) < dt) BeachNote($"shell {shellS} at {shellAt:0.0} of {-PushLong:0.0}, along {along:0.0} side {side_:0.0}, yaw {yaw_:0} me {l.x:0.0} {l.y:0.0} {l.z:0.0} shell y {s_.y:0.0} held {pushHeld} wet {pushWet:0.0} waves {pushWaves} steer {input.Steer} cam {camYaw:0} walk {walk.OnGround} talk {Talking} teach {teach != null}");
            }
            else if (InTheCastle && l.z > 356f)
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
