using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The test player at the camps' own adventures: the cannon, the tower and the walking machine.</summary>
    public partial class RealmLevel
    {
        /// <summary>True while one of them is keeping it busy.</summary>
        bool BotCamps(float dt, Vector3 me)
        {
            if (gunner != null)
            {
                botGoal = "cannon"; Pod low = null; float best = 1e9f; foreach (var p in pods) if (p.pos.y - p.to.y < best && p.pos.y > p.to.y + 4f) { best = p.pos.y - p.to.y; low = p; } Vector2 st = Vector2.zero; bool fire = false; if (low != null) { Vector3 d = low.pos + Vector3.up - cannonGun.position; float yaw = Mathf.DeltaAngle(gunner.yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), up = Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg - gunner.pitch; st = new Vector2(Mathf.Clamp(yaw / 14f, -1f, 1f), Mathf.Clamp(up / 14f, -1f, 1f)); fire = Mathf.Abs(yaw) < 9f && Mathf.Abs(up) < 9f; }
                input.Drive(st, Vector2.zero, fire, false, false, false, false); return true;
            }
            if (mode != Mode.Walk) return false; bool guards = false; foreach (var g in greys.all) if (g.Alive && Vector3.Distance(g.pos, me) < 26f) guards = true;
            if (tower != null && towerFall < 0f && Vector3.Distance(me, towerAt) < 30f && !guards && posts[3].here) { botGoal = "tower"; BotAt(me, towerAt, 12f, dt, true, laserDo == Laser.Lock && laserT > 0.7f); return true; }
            if (!Did(Big_.Cannon) && posts[2].here && !guards && greys.Alive(posts[2].group) == 0 && Vector3.Distance(me, cannonAt) < 60f) { botGoal = "to the cannon"; BotAt(me, cannonAt, 1f, dt, false, false); return true; }
            if (!WalkerFights) return false; botGoal = "walker"; bool hop = ripples.Exists(r => !r.hit && Mathf.Abs(new Vector2(me.x - r.at.x, me.z - r.at.z).magnitude - r.r) < 2.6f); if (wk == Walk_.Open) { BotAt(me, wkAt, 9f, dt, true, hop); return true; } if (!WalkerUp) { BotGo(Vector3.zero, Vector2.zero, false, false, false, false); return true; }
            Vector3 heart = wkAt + Vector3.up * 4.8f; float ring = Bearing(Yard, me), his = Bearing(Yard, wkAt), away = Mathf.DeltaAngle(ring, his);
            if (Loaded) { float turn = Mathf.DeltaAngle(camYaw, Bearing(me, wkAt)); bool see = Vector3.Distance(me, wkAt) < 25f && greys.Clear(me + Vector3.up * 2.4f, heart - (heart - me).normalized * 3f); Vector3 go = see ? Vector3.zero : Dir_(ring + Mathf.Sign(away) * 90f); BotGo(go, new Vector2(Mathf.Clamp(turn, -170f * dt, 170f * dt), 0f), false, hop, false, false); if (see && Mathf.Abs(turn) < 7f && loadT > 0.8f && botHold <= 0f) { input.DriveBeam(true, true); botHold = 0.6f; } return true; }
            Loose c = null; float near = 24f; if (save.beam) foreach (var l in looses) if (l.model == "Crate" && !l.held && !l.flying && !heaves.Exists(h => h.l == l && h.t < 0.5f)) { float d = Vector3.Distance(l.pos, me); if (d < near) { near = d; c = l; } }
            if (c != null) { float turn = Mathf.DeltaAngle(camYaw, Bearing(me, c.pos)); Vector3 go = near > 9f ? Dir_(ring + Mathf.Sign(Mathf.DeltaAngle(ring, Bearing(Yard, c.pos))) * 90f) : Vector3.zero; BotGo(go, new Vector2(Mathf.Clamp(turn, -170f * dt, 170f * dt), 0f), false, hop, false, false); if (near < 13f && Mathf.Abs(turn) < 25f && beamCan && grabLoose == c && botHold <= 0f) { input.DriveBeam(true, true); botHold = 0.5f; } return true; }
            Rock_ r_ = null; float good = save.beam ? 12.5f : 18f; foreach (var r in rocks) if (!r.falling && r.back <= 0f) { float d = Vector2.Distance(new Vector2(r.home.x, r.home.z), new Vector2(wkAt.x, wkAt.z)); if (d < good) { good = d; r_ = r; } } if (r_ != null && wk != Walk_.Dizzy) { bool see = greys.Clear(me + Vector3.up * 1.2f, r_.home + Vector3.up * 0.8f - (r_.home - me).normalized * 1.6f); Vector3 l = r_.home - me; float turn = Mathf.DeltaAngle(camYaw, Bearing(me, r_.home)); BotGo(see ? Vector3.zero : Dir_(ring + Mathf.Sign(away) * 90f), new Vector2(Mathf.Clamp(turn, -170f * dt, 170f * dt), 0f), see && Mathf.Abs(turn) < 12f, hop, false, false); return true; }
            BotGo(Dir_(ring + (botSide > 0f ? 90f : -90f)) * 0.7f, Vector2.zero, false, hop, false, false); return true;
        }
        void BotAt(Vector3 me, Vector3 at, float stop, float dt, bool fire, bool hop) { Vector3 d = at - me; d.y = 0f; float turn = Mathf.DeltaAngle(camYaw, Bearing(me, at)); Vector3 go = d.magnitude > stop ? d.normalized : fire ? Vector3.Cross(Vector3.up, d.normalized) * botSide * 0.7f : Vector3.zero; if (botStuck > 1.5f && d.magnitude > stop) { go = Quaternion.Euler(0f, 70f * botSide, 0f) * go; hop = true; } BotGo(go, new Vector2(Mathf.Clamp(turn, -170f * dt, 170f * dt), 0f), fire && Mathf.Abs(turn) < 25f, hop, false, false); }
    }
}
