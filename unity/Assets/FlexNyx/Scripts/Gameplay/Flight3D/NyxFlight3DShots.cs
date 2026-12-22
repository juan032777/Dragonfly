using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>What a shot did: broke something, chipped it, sparked off something solid, or hit the boss.</summary>
    public struct ShotHit
    {
        public Obj3D o;
        public float x, y, z;       // where; in the climb x is unused, y is the height and z the angle round the trunk
        public bool killed, solid, boss;
        public int part;            // which bird of a flock
    }

    /// <summary>
    /// Flex's shots in every 3D level (P, Dec 22: Flex can shoot in EVERY flying level). Shots fly ahead from Nyx, bending
    /// gently onto whatever is locked. Enemies fall to one shot, breakable things take a few, stone and big trees stop shots.
    /// </summary>
    public partial class NyxFlight3D
    {
        public class Shot { public float x, y, z; public Obj3D aim; public int part; public bool boss; public Transform view; }
        public readonly List<Shot> Shots = new List<Shot>();
        public System.Action<Shot> ShotSpawned, ShotRemoved;

        // The boss ahead in a chase: set by the level every frame, in the same coordinates as a shot.
        public bool BossOn;
        public float BossX, BossY, BossZ;

        // What Flex would hit if he fired now (for the aiming marks).
        public Obj3D Lock; public int LockPart; public bool LockBoss;

        const float ClimbShotSpeed = 4.5f;   // radians a second round the trunk

        float TrackX(float z) => River ? RiverX(z) : Sky ? SkyX(z) : TunnelPath.X(z);
        float TrackY(float z) => River || Sky ? 0f : TunnelPath.Y(z);
        float AheadZ => Climb ? ClimbPA : CamZ + t.nyxDistance;

        /// <summary>Shots needed, or 0 when it can't be shot down.</summary>
        int Toughness(Obj3D o)
        {
            switch (o.kind)
            {
                case Obj3DKind.Target: case Obj3DKind.Thorn: case Obj3DKind.Fish: case Obj3DKind.Birds: case Obj3DKind.Pod: case Obj3DKind.Acorn: return 1;
                case Obj3DKind.Log: return 3;
                case Obj3DKind.Web: return 3;
                case Obj3DKind.Branch: return Climb ? (o.small ? 2 : 0) : 2;
            }
            return 0;
        }
        public static bool IsEnemy(Obj3D o) => o.kind == Obj3DKind.Target || o.kind == Obj3DKind.Fish || o.kind == Obj3DKind.Birds || o.kind == Obj3DKind.Acorn;

        bool CanShoot(Obj3D o, int part)
        {
            if (!o.alive || o.done || Toughness(o) == 0) return false;
            if (o.kind == Obj3DKind.Fish) return o.ph > 0f && o.ph < 1f;
            if (o.kind == Obj3DKind.Birds) return o.ph > 0f && o.ph < 1f && (o.down & (1 << part)) == 0;
            return true;
        }

        /// <summary>The point on o to aim at. Logs and branches span the river, so any x on them will do.</summary>
        public Vector2 Spot(Obj3D o, int part, float x)
        {
            switch (o.kind)
            {
                case Obj3DKind.Fish: return FishPos(o);
                case Obj3DKind.Birds: { var b = BirdPos(o, part); return new Vector2(b.x, SkyCanopyY - b.y); }
                case Obj3DKind.Pod: return new Vector2(o.x, SkyCanopyY - (o.y + Mathf.Sin(o.ph) * 6f));
                case Obj3DKind.Log: return new Vector2(x, RiverWaterY - 16f);
                case Obj3DKind.Branch when River: return new Vector2(x, RiverWaterY - 74f);
            }
            return new Vector2(o.x, o.y);
        }

        static int Parts(Obj3D o) => o.kind == Obj3DKind.Birds ? 3 : 1;

        /// <summary>Picks what Flex is aiming at: the nearest thing roughly in line with Nyx, or else the boss.</summary>
        public void FindLock()
        {
            Lock = null; LockPart = 0; LockBoss = false;
            float best = float.MaxValue, from = AheadZ;
            foreach (var o in Objects)
                for (int p = 0; p < Parts(o); p++)
                {
                    if (!CanShoot(o, p)) continue;
                    float score;
                    if (Climb)
                    {
                        float da = o.angle - from, dh = Mathf.Abs(o.y - ClimbPY);
                        if (da < 0.06f || da > 1.3f || dh > (o.kind == Obj3DKind.Web ? 50f : t.lockRadius)) continue;
                        score = da * 300f + dh * 3f;
                    }
                    else
                    {
                        float dz = o.z - from;
                        if (dz < 12f || dz > t.lockRange) continue;
                        float x = PX - TrackX(from) + TrackX(o.z);
                        var s = Spot(o, p, x);
                        // Compared across the track, so a bend in the river or tunnel doesn't throw the aim off.
                        float dx = s.x - x, dy = (s.y - TrackY(o.z)) - (PY - TrackY(from));
                        bool wide = o.kind == Obj3DKind.Log || o.kind == Obj3DKind.Branch;
                        float off = Dist(dx, dy);
                        if (off > (wide ? 48f : River || Sky ? t.lockRadius : t.lockRadiusTunnel)) continue;
                        score = dz + off * 5f;
                    }
                    if (score < best) { best = score; Lock = o; LockPart = p; }
                }
            if (Lock != null || !BossOn) return;
            if (Climb) LockBoss = BossZ > from + 0.05f && Mathf.Abs(BossY - ClimbPY) < 95f;
            else LockBoss = Dist(BossX - TrackX(BossZ) - (PX - TrackX(from)), BossY - TrackY(BossZ) - (PY - TrackY(from))) < 46f;
        }

        /// <summary>Flex fires ahead from Nyx (HTML: {x: px, y: py - 3, z: camZ + DIST + 4}).</summary>
        public void FireShot()
        {
            FindLock();
            var sh = Climb ? new Shot { y = ClimbPY + 3f, z = ClimbPA + 0.04f } : new Shot { x = PX, y = PY - 3f, z = CamZ + t.nyxDistance + 4f };
            sh.aim = Lock; sh.part = LockPart; sh.boss = LockBoss;
            Shots.Add(sh);
            ShotSpawned?.Invoke(sh);
        }

        /// <summary>Moves the shots on and reports what they hit this step.</summary>
        public void StepShots(List<ShotHit> hits)
        {
            float step = (Climb ? ClimbShotSpeed : t.shotSpeed) * Dt;
            for (int i = Shots.Count - 1; i >= 0; i--)
            {
                var sh = Shots[i];
                if (sh.aim != null && !CanShoot(sh.aim, sh.part)) sh.aim = null;
                if (sh.aim != null || (sh.boss && BossOn))
                {
                    // Bend so as to arrive on the mark.
                    float tz = sh.aim != null ? (Climb ? sh.aim.angle : sh.aim.z) : BossZ;
                    var tp = sh.aim != null ? Spot(sh.aim, sh.part, sh.x) : new Vector2(BossX, BossY);
                    float n = Mathf.Max(1f, (tz - sh.z) / step);
                    if (tz >= sh.z - step) { if (!Climb) sh.x += (tp.x - sh.x) / n; sh.y += (tp.y - sh.y) / n; }
                }
                sh.z += step;
                bool gone = false;
                foreach (var o in Objects)
                {
                    if (!Touches(sh, o, step, out int part, out bool solid)) continue;
                    var h = new ShotHit { o = o, x = sh.x, y = sh.y, z = sh.z, part = part, solid = solid };
                    if (!solid) h.killed = Damage(o, part);
                    hits.Add(h); gone = true; break;
                }
                if (!gone && BossOn && sh.z >= BossZ - step && Mathf.Abs(sh.y - BossY) < 34f && (Climb || Mathf.Abs(sh.x - BossX) < 34f))
                { hits.Add(new ShotHit { boss = true, x = sh.x, y = sh.y, z = sh.z }); gone = true; }
                if (gone || (Climb ? sh.z > ClimbAng + 1.7f : sh.z > CamZ + t.buildAhead)) { ShotRemoved?.Invoke(sh); Shots.RemoveAt(i); }
            }
        }

        bool Touches(Shot sh, Obj3D o, float step, out int part, out bool solid)
        {
            part = 0; solid = false;
            if (!o.alive) return false;
            if (Climb)
            {
                if (Mathf.Abs(o.angle - sh.z) > step * 0.8f) return false;
                float dh = Mathf.Abs(o.y - sh.y);
                if (o.kind == Obj3DKind.Branch && !o.small) { solid = true; return dh < 9f; }
                return CanShoot(o, 0) && dh < (o.kind == Obj3DKind.Web ? 40f : o.kind == Obj3DKind.Acorn ? 18f : 12f);
            }
            if (Mathf.Abs(o.z - sh.z) > (o.kind == Obj3DKind.Target ? t.shotHitDepth : 20f)) return false;
            float up = (River ? RiverWaterY : SkyCanopyY) - sh.y;   // height above the water or the canopy
            if (o.kind == Obj3DKind.Rock) { solid = true; return Mathf.Abs(sh.x - o.x) < o.r && up < o.r * 1.3f; }
            if (o.kind == Obj3DKind.Spire) { solid = true; return (Mathf.Abs(sh.x - o.x) < 8f && up < o.y - 10f) || Dist(sh.x - o.x, up - o.y) < 23f; }
            for (part = 0; part < Parts(o); part++)
            {
                if (!CanShoot(o, part)) continue;
                if (o.kind == Obj3DKind.Log) return up < 30f;
                if (o.kind == Obj3DKind.Branch) return up > 60f;
                var s = Spot(o, part, sh.x);
                if (Dist(s.x - sh.x, s.y - sh.y) < (o.kind == Obj3DKind.Target ? t.shotHitRadius : 15f)) return true;
            }
            return false;
        }

        /// <summary>True when this shot finished it off (for a flock: that bird).</summary>
        bool Damage(Obj3D o, int part)
        {
            if (o.kind == Obj3DKind.Birds) { o.down |= 1 << part; if (o.down == 7) { o.alive = false; o.done = true; } return true; }
            if (++o.damage < Toughness(o)) return false;
            o.alive = false; o.done = true;
            return true;
        }
    }
}
