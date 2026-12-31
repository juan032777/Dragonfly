using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    public enum GreyKind { Scout, Trooper, Shield }

    /// <summary>One Grey soldier: rules only (RealmFight.cs draws him).</summary>
    public class Grey
    {
        public enum State { Hover, Patrol, Fight, Aim, Fire, Stun, Beamed, Gone }
        public GreyKind kind; public State state; public Vector3 pos, home; public float yaw, hp, shield, t, wait, leash; public bool armed = true, onLand, asleep;
        /// <summary>Which group he belongs to: they wake up together.</summary>
        public int group;
        public Vector3 go; public float late, strafe = 1f, think, stunFor, hurtT, panic; public int burst; public bool moving;
        /// <summary>A patrol's path: where to, which way along it, and how far to one side he walks.</summary>
        public Vector3[] route; public int leg, step = 1; public float side;
        public object view;
        public bool Alive => state != State.Beamed && state != State.Gone;
        public Vector3 Chest => pos + Vector3.up * 0.95f;
        public bool HasShield => shield > 0f;
    }

    public class GreyShot { public Vector3 pos, dir; public float left; public bool on; public Grey from; public object view; public bool back; }

    /// <summary>
    /// The Greys' rules: they patrol, notice you, keep their distance, use cover, and every shot is announced: they stop and their gun glows
    /// first. Never more than <see cref="MaxShooting"/> aim or shoot at once. No Unity objects, so whole fights can be simulated.
    /// </summary>
    public class RealmGreys
    {
        public class Kind { public float hp, speed, near, far, range, aim, rest, gap, bolt, shield; public int shots; }
        /// <summary>Scout, Trooper, Shield. aim = seconds of warning before the first shot, rest = seconds between turns.</summary>
        public static readonly Kind[] Kinds =
        {
            new Kind { hp = 3f, speed = 4.8f, near = 8f, far = 14f, range = 26f, aim = 0.75f, rest = 2.2f, shots = 1, gap = 0.2f, bolt = 16f },
            new Kind { hp = 4.5f, speed = 3.5f, near = 11f, far = 19f, range = 30f, aim = 0.95f, rest = 3.1f, shots = 3, gap = 0.17f, bolt = 18f },
            new Kind { hp = 6f, speed = 2.5f, near = 4.5f, far = 9f, range = 24f, aim = 1.05f, rest = 2.5f, shots = 1, gap = 0.2f, bolt = 15f, shield = 9f },
        };
        /// <summary>The first Light Drop's three waves.</summary>
        public static readonly GreyKind[][] Waves = { new[] { GreyKind.Scout, GreyKind.Scout, GreyKind.Scout }, new[] { GreyKind.Scout, GreyKind.Scout, GreyKind.Trooper, GreyKind.Trooper }, new[] { GreyKind.Shield, GreyKind.Trooper, GreyKind.Scout, GreyKind.Scout } };
        public static int MaxShooting => Difficulty.Shooters; public const float Body = 0.42f, Sees = 27f;

        public readonly List<Grey> all = new List<Grey>(); public readonly List<GreyShot> shots = new List<GreyShot>();
        readonly RealmSolids world; readonly System.Random rnd;
        /// <summary>Low rocks and logs a soldier can hide behind (x, z, radius).</summary>
        public readonly List<Vector3> cover = new List<Vector3>();
        /// <summary>What happened this step, for sound and sparkles: aiming, a shot, woken up.</summary>
        public System.Action<Grey> Aiming = _ => { }, Shot = _ => { }, Woke = _ => { };

        public RealmGreys(RealmSolids world, int seed = 5) { this.world = world; rnd = new System.Random(seed); }
        float R(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
        public static Kind Of(Grey g) => Kinds[(int)g.kind];
        public int Alive(int group) { int n = 0; foreach (var g in all) if (g.group == group && g.Alive) n++; return n; }
        public int Shooting { get { int n = 0; foreach (var g in all) if (g.state == Grey.State.Aim || g.state == Grey.State.Fire) n++; return n; } }

        public Grey Add(GreyKind kind, Vector3 at, int group, float leash, bool fromSky)
        {
            var k = Kinds[(int)kind]; var g = new Grey { kind = kind, pos = at, home = at, group = group, leash = leash, hp = k.hp, shield = k.shield, yaw = R(0f, 360f), state = fromSky ? Grey.State.Hover : Grey.State.Patrol, wait = R(0.6f, 2.2f), go = at, strafe = rnd.NextDouble() < 0.5 ? -1f : 1f };
            if (!fromSky) g.pos.y = world.Floor(at.x, at.z, at.y + 1f); all.Add(g); return g;
        }

        static float Bearing(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        static Vector3 Dir(float yaw) { float a = yaw * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }
        static float Flat(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }

        public bool Clear(Vector3 a, Vector3 b)
        {
            Vector3 d = b - a; int n = Mathf.FloorToInt(d.magnitude / 1.1f) + 1; for (int i = 1; i < n; i++) if (world.Inside(a + d * (i / (float)n), 0.2f)) return false; return true;
        }

        /// <summary>Moves everyone. me = the middle of the player, canHurt = he can be hit now. Returns true if a shot hit him.</summary>
        public bool Step(float dt, Vector3 me, float meRadius, bool canHurt, bool present)
        {
            for (int i = all.Count - 1; i >= 0; i--) { StepOne(all[i], dt, me, present); if (all[i].state == Grey.State.Gone) all.RemoveAt(i); }
            // Nobody stands inside anybody.
            for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count; j++)
            {
                var a = all[i]; var b = all[j]; if (!a.Alive || !b.Alive || Mathf.Abs(a.pos.y - b.pos.y) > 1.5f) continue; float dx = b.pos.x - a.pos.x, dz = b.pos.z - a.pos.z, m = Mathf.Sqrt(dx * dx + dz * dz); if (m > 1.3f || m < 1e-3f) continue;
                float p = (1.3f - m) * 0.5f / m; a.pos.x -= dx * p; a.pos.z -= dz * p; b.pos.x += dx * p; b.pos.z += dz * p;
            }
            bool hit = false;
            foreach (var s in shots)
            {
                if (!s.on) continue; s.left -= dt; Vector3 step = s.dir * dt; if (s.left <= 0f) { s.on = false; continue; }
                for (int i = 1; i <= 2; i++)
                {
                    Vector3 p = s.pos + step * (i * 0.5f); if (canHurt && !hit && Near(p, me, meRadius)) { hit = true; s.on = false; break; }
                    if (world.Inside(p, 0.2f) || p.y < 0f) { s.on = false; break; }
                }
                s.pos += step;
            }
            return hit;
        }
        static bool Near(Vector3 p, Vector3 me, float r) { float x = p.x - me.x, z = p.z - me.z, y = p.y - me.y, up = Mathf.Max(0f, Mathf.Abs(y) - 0.5f); return x * x + z * z + up * up < r * r; }

        void StepOne(Grey g, float dt, Vector3 me, bool present)
        {
            g.t += dt; if (g.hurtT > 0f) g.hurtT -= dt; if (g.panic > 0f) g.panic -= dt; var k = Of(g); g.moving = false; Vector3 to = me - g.pos; float dist = (me - g.Chest).magnitude, flat = Flat(me, g.pos);
            switch (g.state)
            {
                case Grey.State.Beamed: g.pos.y += (2f + 16f * g.t) * dt; if (g.t > 1.1f) g.state = Grey.State.Gone; return;
                case Grey.State.Hover:
                    { float y = world.Floor(g.pos.x, g.pos.z, 9999f > g.pos.y ? g.pos.y : g.pos.y); g.pos.y -= 6.5f * dt; g.yaw = Mathf.MoveTowardsAngle(g.yaw, Bearing(to), 120f * dt); if (g.pos.y <= y) { g.pos.y = y; g.home = g.pos; Go(g, Grey.State.Fight); g.wait = R(0.7f, 1.8f) + g.late; g.think = 0f; } return; }
                case Grey.State.Stun: Settle(g, dt); if (g.t > g.stunFor) Go(g, Grey.State.Fight); return;
                case Grey.State.Patrol:
                    if (g.asleep) { Settle(g, dt); if (present && dist < 4.6f && Clear(g.Chest, me)) Wake(g.group); return; }
                    if (present && dist < Sees && Clear(g.Chest, me)) { Wake(g.group); return; }
                    if (g.route != null)
                    {
                        // Up and down the path, side by side, with a short stop at each end.
                        if (g.wait > 0f && g.think <= 0f) { g.wait -= dt; Settle(g, dt); return; } Vector3 a = g.route[g.leg], b = g.route[Mathf.Clamp(g.leg - g.step, 0, g.route.Length - 1)], along = a - b; along.y = 0f; Vector3 aim = a + (along.sqrMagnitude > 0.01f ? new Vector3(along.z, 0f, -along.x).normalized : Vector3.zero) * g.side * g.step; g.think -= dt;
                        if (Flat(aim, g.pos) < 1f || g.think <= 0f) { int next = g.leg + g.step; if (next < 0 || next >= g.route.Length) { g.step = -g.step; next = g.leg + g.step; g.wait = R(1.5f, 3f); g.leg = next; g.think = 0f; g.home = g.pos; return; } g.leg = next; g.think = 9f; g.wait = 0f; }
                        Walk(g, aim, k.speed * 0.5f, dt, true); g.home = g.pos; Settle(g, dt); return;
                    }
                    if (Flat(g.go, g.pos) < 0.6f || g.think <= 0f) { if (g.t > g.wait) { g.go = g.home + Dir(R(0f, 360f)) * R(2f, Mathf.Min(8f, g.leash)); g.think = 4f; g.t = 0f; g.wait = R(3f, 6f); } } else { g.think -= dt; Walk(g, g.go, k.speed * 0.42f, dt, true); }
                    Settle(g, dt); return;
                case Grey.State.Aim:
                    g.yaw = Mathf.MoveTowardsAngle(g.yaw, Bearing(to), (g.kind == GreyKind.Shield ? 75f : 260f) * dt); Settle(g, dt);
                    if (!present || flat > k.range + 8f) { Go(g, Grey.State.Fight); return; }
                    if (g.t >= k.aim) { Go(g, Grey.State.Fire); g.burst = k.shots; g.wait = 0f; } return;
                case Grey.State.Fire:
                    Settle(g, dt); g.wait -= dt; if (g.wait > 0f) return;
                    if (g.burst-- > 0) { Bolt(g, me, k); g.wait = k.gap; return; }
                    Go(g, Grey.State.Fight); g.wait = k.rest * R(0.8f, 1.35f); g.think = 0f; return;
            }
            // ---- Fight
            g.wait -= dt; g.think -= dt; if (!present) { if (Flat(g.pos, g.home) > 2f) Walk(g, g.home, k.speed * 0.6f, dt, true); Settle(g, dt); return; }
            if (!g.armed || g.panic > 0f) { if (g.think <= 0f) { g.go = g.pos + Dir(Bearing(to) + 180f + R(-70f, 70f)) * R(5f, 9f); g.think = R(0.6f, 1.2f); } Walk(g, g.go, k.speed * 1.15f, dt, true); Settle(g, dt); return; }
            if (g.wait <= 0f && dist < k.range && Shooting < MaxShooting && Clear(g.pos + Vector3.up * 1.15f, me) && (g.kind != GreyKind.Shield || Mathf.Abs(Mathf.DeltaAngle(g.yaw, Bearing(to))) < 40f)) { Go(g, Grey.State.Aim); Aiming(g); return; }
            if (g.think <= 0f) Decide(g, k, me, flat);
            bool there = Flat(g.go, g.pos) < 0.7f; if (!there) Walk(g, g.go, k.speed, dt, g.kind != GreyKind.Shield); if (there || g.kind == GreyKind.Shield) g.yaw = Mathf.MoveTowardsAngle(g.yaw, Bearing(to), (g.kind == GreyKind.Shield ? 75f : 300f) * dt); Settle(g, dt);
        }

        /// <summary>Where next? Scouts circle, Troopers go from rock to rock, Shields walk straight at you.</summary>
        void Decide(Grey g, Kind k, Vector3 me, float flat)
        {
            Vector3 away = g.pos - me; away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : Dir(g.yaw); float want = Mathf.Clamp(flat, k.near, k.far);
            if (g.kind == GreyKind.Shield) { g.go = me + away * k.near; g.think = 0.5f; }
            else if (g.kind == GreyKind.Trooper && g.wait > 0.8f && Hide(g, me, k, out var spot)) { g.go = spot; g.think = 1.2f; }
            else { if (rnd.NextDouble() < 0.3) g.strafe = -g.strafe; float turn = g.strafe * (g.kind == GreyKind.Scout ? R(28f, 55f) : R(12f, 30f)); g.go = me + Dir(Bearing(away) + turn) * want; g.think = R(0.7f, 1.3f); }
            // Stay near the fight's own ground.
            Vector3 h = g.go - g.home; h.y = 0f; if (h.magnitude > g.leash) g.go = g.home + h.normalized * g.leash;
        }

        bool Hide(Grey g, Vector3 me, Kind k, out Vector3 spot)
        {
            float best = 15f; spot = g.pos; foreach (var c in cover)
            {
                float d = Flat(c, g.pos), m = Flat(c, me); if (d > best || m < k.near - 2f || m > k.range - 4f || Flat(c, g.home) > g.leash) continue; Vector3 o = c - me; o.y = 0f; Vector3 p = c + o.normalized * (c.y + 0.75f); p.y = g.pos.y;
                bool taken = false; foreach (var q in all) if (q != g && q.Alive && q.kind == GreyKind.Trooper && Flat(q.go, p) < 1.4f) taken = true; if (taken) continue; best = d; spot = p;
            }
            return best < 15f;
        }

        void Go(Grey g, Grey.State s) { g.state = s; g.t = 0f; }
        public void Wake(int group) { bool any = false; foreach (var g in all) if (g.group == group && g.state == Grey.State.Patrol) { g.asleep = false; Go(g, Grey.State.Fight); g.wait = R(0.8f, 2.2f); g.think = 0f; if (!any) { any = true; Woke(g); } } }

        /// <summary>One step toward a place, round what is in the way; never into water or off a ledge.</summary>
        void Walk(Grey g, Vector3 to, float speed, float dt, bool face)
        {
            Vector3 d = to - g.pos; d.y = 0f; float m = d.magnitude; if (m < 0.05f) return; float b = Bearing(d), step = Mathf.Min(m, speed * dt);
            for (int i = 0; i < 5; i++)
            {
                float turn = i == 0 ? 0f : (i % 2 == 1 ? 1f : -1f) * g.strafe * (i < 3 ? 50f : 100f); Vector3 f = Dir(b + turn), p = g.pos + f * step, look = g.pos + f * Mathf.Max(step, 0.6f); float y = world.Floor(look.x, look.z, g.pos.y);
                if (y < 0.3f || Mathf.Abs(y - g.pos.y) > 0.75f || NoGo != null && NoGo(g.pos, look)) continue; Vector3 q = look; if (i < 4 && world.Push(ref q, Body, 1.5f) && Flat(q, look) > 0.25f) continue;
                world.Push(ref p, Body, 1.5f); g.pos.x = p.x; g.pos.z = p.z; g.moving = true; if (face) g.yaw = Mathf.MoveTowardsAngle(g.yaw, b + turn, 420f * dt); return;
            }
        }
        void Settle(Grey g, float dt) { float y = world.Floor(g.pos.x, g.pos.z, g.pos.y); g.pos.y = g.pos.y > y ? Mathf.Max(y, g.pos.y - 12f * dt) : y; }

        void Bolt(Grey g, Vector3 me, Kind k)
        {
            Vector3 at = g.pos + Dir(g.yaw) * 0.7f + Vector3.up * 1.15f, d = me - at; float off = 0.035f * d.magnitude; d.x += R(-off, off); d.y += R(-off, off) * 0.5f; d.z += R(-off, off);
            GreyShot s = null; foreach (var q in shots) if (!q.on) { s = q; break; } if (s == null) { if (shots.Count >= 26) return; shots.Add(s = new GreyShot()); }
            s.on = true; s.back = false; s.pos = at; s.dir = d.normalized * k.bolt; s.left = 2.4f; s.from = g; Shot(g);
        }

        /// <summary>A pink shot from something else of theirs (a drone).</summary>
        public void Fire(Vector3 at, Vector3 dir, float speed)
        {
            GreyShot s = null; foreach (var q in shots) if (!q.on) { s = q; break; } if (s == null) { if (shots.Count >= 26) return; shots.Add(s = new GreyShot()); } s.on = true; s.back = false; s.pos = at; s.dir = dir.normalized * speed; s.left = 3f; s.from = null;
        }

        /// <summary>How well the gun that is hitting eats shields.</summary>
        public float ShieldK = 1f;
        /// <summary>Steps they don't take (from, to): into the quiet circles round the lanterns.</summary>
        public System.Func<Vector3, Vector3, bool> NoGo;
        public enum Result { Miss, Blocked, ShieldBroken, Hurt, Beaten }
        /// <summary>A shot going in direction dir hits him. The shield stops anything from the front.</summary>
        public Result Hit(Grey g, float power, Vector3 dir, bool pierce = false)
        {
            if (!g.Alive) return Result.Miss; Wake(g.group); g.hurtT = 0.12f;
            if (g.HasShield && !pierce && Mathf.Abs(Mathf.DeltaAngle(g.yaw, Bearing(dir) + 180f)) < 68f) { g.shield -= power * ShieldK; if (g.shield > 0f) return Result.Blocked; g.shield = 0f; Stun(g, 1.1f); return Result.ShieldBroken; }
            g.hp -= power; if (g.hp <= 0.001f) { Go(g, Grey.State.Beamed); return Result.Beaten; }
            if (g.state != Grey.State.Hover && (g.kind == GreyKind.Scout || power >= 1f) && rnd.NextDouble() < 0.4 + power * 0.25) Stun(g, 0.4f); return Result.Hurt;
        }
        public void Stun(Grey g, float time) { if (g.state == Grey.State.Hover) return; Go(g, Grey.State.Stun); g.stunFor = time; g.wait = Mathf.Max(g.wait, 0.6f); }
        /// <summary>Nyx takes his gun or shield. Without a gun he runs about in a panic.</summary>
        public void Disarm(Grey g) { g.armed = false; Stun(g, 0.8f); }
        public void PullShield(Grey g) { g.shield = 0f; Stun(g, 1.4f); }
        /// <summary>Everyone in a group leaves at once (the player ran away, or started again from a lantern).</summary>
        public void Recall(int group) { foreach (var g in all) if (g.group == group && g.Alive) Go(g, Grey.State.Beamed); }
    }
}
