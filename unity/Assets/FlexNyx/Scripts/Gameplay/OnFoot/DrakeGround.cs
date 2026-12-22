using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// The Inferno Drake's first phase, on foot (new in Unity: every boss uses all three styles). He stands on the lair floor
    /// at Flex's right and works through his attacks, always with a warning first: lobbed fireballs, a low breath (get on a
    /// ledge or jump it), a high breath (get off the ledges) and a slam that sends shockwaves along the ground and leaves his
    /// head stuck on the floor: stomp it, or shoot it. At 70% health he breaks the floor and Nyx catches Flex.
    /// HTML pixels, y down. No Unity objects are made here.
    /// </summary>
    public class DrakeGround
    {
        public enum Mode { Enter, Idle, Balls, LowBreath, HighBreath, Rear, Slam, Stun, Rise, Collapse }
        public class Wave { public float x, dir; }
        public class Ledge { public OneWay o; public float y0, gone; }

        public const float Scale = 1.4f, EndFraction = 0.7f, LedgeH = 130f, Band = 34f, WaveSpeed = 330f, WaveHeight = 34f;
        public const float WarnTime = 0.95f, FireTime = 1.0f, RearTime = 0.85f, StunTilt = 68f, FloorBreak = 1.3f, CatchDone = 3.4f;
        const float Dt = 1f / 60f;
        static readonly Mode[] Calm = { Mode.Balls, Mode.LowBreath, Mode.Rear, Mode.HighBreath, Mode.Rear }, Angry = { Mode.LowBreath, Mode.Rear, Mode.Balls, Mode.HighBreath, Mode.Rear };

        public Mode mode = Mode.Enter;
        public float X, Tilt, T, BreathLength, Hurt;
        public int HP, Full;
        public readonly List<Wave> waves = new List<Wave>();
        public readonly List<Ledge> ledges = new List<Ledge>();
        public bool FloorGone;
        public System.Action<string> Toast; public System.Action<string, float> Sound;
        public System.Action<float, float> Impact, Struck; public System.Action Shield, FloorBroke;
        /// <summary>Adds a fireball: x, y, vx, vy.</summary>
        public System.Action<float, float, float, float> Ball;

        readonly float gy, x0, x1;
        int step, balls, stomps;
        float shotCool, shieldPing;

        public DrakeGround(float groundY, float arenaX0, float arenaX1, int full) { gy = groundY; x0 = arenaX0; x1 = arenaX1; HP = Full = full; X = x0 + 640f; }

        public bool Furious => HP <= Full * 0.85f;
        public bool Warning => (mode == Mode.LowBreath || mode == Mode.HighBreath) && T < WarnTime;
        public bool Burning => (mode == Mode.LowBreath || mode == Mode.HighBreath) && T >= WarnTime;
        public float LineY => gy - (mode == Mode.HighBreath ? 175f : 36f);
        public bool Open => mode == Mode.Stun;
        public bool Done => mode == Mode.Collapse && T > CatchDone;

        /// <summary>A point given from his feet (px left, px up) once he has leaned forward by Tilt degrees.</summary>
        public Vector2 Point(float left, float up, float tilt)
        {
            float a = tilt * Mathf.PI / 180f, c = Mathf.Cos(a), s = Mathf.Sin(a);
            return new Vector2(X - left * c - up * s, gy + left * s - up * c);
        }
        public Vector2 Head => Point(84f, 350f, Tilt);
        public Vector2 Mouth => Point(126f, 333f, Tilt);
        /// <summary>Where the head comes down in a slam.</summary>
        public float SlamX => Point(84f, 350f, StunTilt).x;

        void Go(Mode m) { mode = m; T = 0f; }
        void Lean(float to, float speed) => Tilt += Mathf.Clamp(to - Tilt, -speed * Dt, speed * Dt);
        void Walk(float to, float speed) => X = Mathf.Clamp(X + Mathf.Clamp(to - X, -speed * Dt, speed * Dt), x0 + 420f, x1 - 60f);

        /// <summary>One step. True when Flex should be hurt.</summary>
        public bool Step(FlexOnFoot flex, float prevY, float bodyW, float bodyH, float reach)
        {
            T += Dt;
            if (Hurt > 0f) Hurt -= Dt;
            if (shotCool > 0f) shotCool -= Dt;
            if (shieldPing > 0f) shieldPing -= Dt;
            foreach (var l in ledges) if (l.gone > 0f && (l.gone -= Dt) <= 0f && !FloorGone) l.o.y = l.y0;
            float stand = flex.X + reach, hx0 = flex.X - bodyW / 2f, hx1 = flex.X + bodyW / 2f, hy0 = flex.Y - bodyH, hy1 = flex.Y;
            bool hit = false;
            switch (mode)
            {
                case Mode.Enter:
                    if (T > 2.4f) { Toast?.Invoke("Dodge his attacks · stomp his head when it's down!"); Go(Mode.Idle); }
                    break;
                case Mode.Idle:
                    Lean(0f, 90f); Walk(stand, 130f);
                    if (T > (Furious ? 0.7f : 1.1f))
                    {
                        var plan = Furious ? Angry : Calm; var next = plan[step++ % plan.Length];
                        Go(next); balls = 0;
                        if (next == Mode.LowBreath) { Toast?.Invoke("🔥 Low fire! Get up high!"); Sound?.Invoke("Whoosh", 0.7f); }
                        else if (next == Mode.HighBreath) { Toast?.Invoke("🔥 High fire! Stay on the ground!"); Sound?.Invoke("Whoosh", 0.7f); }
                    }
                    break;
                case Mode.Balls:
                    Lean(8f, 60f);
                    int n = Furious ? 4 : 3;
                    if (balls < n && T > 0.5f + balls * 0.38f)
                    {
                        var m = Mouth; float fly = 1.05f, tx = flex.X + (balls - 1) * 95f;   // lands round Flex, one of them where he stands
                        Ball?.Invoke(m.x, m.y, (tx - m.x) / fly, (gy - m.y - 450f * fly * fly) / fly);
                        balls++; Sound?.Invoke("Shot", 0.6f);
                    }
                    if (T > 0.9f + n * 0.38f) Go(Mode.Idle);
                    break;
                case Mode.LowBreath:
                case Mode.HighBreath:
                    Lean(mode == Mode.LowBreath ? 62f : 39f, 170f);
                    if (T < WarnTime) { BreathLength = 0f; break; }
                    if (BreathLength == 0f) Sound?.Invoke("Boom", 0.8f);
                    BreathLength += 2400f * Dt;
                    if (T < WarnTime + FireTime)
                    {
                        float mx = Mouth.x;
                        hit = hx0 < mx && hx1 > mx - BreathLength && hy1 > LineY - Band && hy0 < LineY + Band;
                    }
                    else Go(Mode.Idle);
                    break;
                case Mode.Rear:
                    // Rears back and lines his head up with Flex, then holds still for a moment before coming down.
                    Lean(-16f, 80f);
                    if (T < RearTime - 0.3f) Walk(flex.X + (X - SlamX), 420f);
                    if (T >= RearTime) { Go(Mode.Slam); Sound?.Invoke("Whoosh", 1f); }
                    break;
                case Mode.Slam:
                    Tilt = Mathf.Lerp(-16f, StunTilt, Mathf.Clamp01(T / 0.16f));
                    if (T < 0.16f) break;
                    Tilt = StunTilt; stomps = 0; Go(Mode.Stun);
                    float sx = Head.x;
                    Impact?.Invoke(sx, gy); Sound?.Invoke("Boom", 1f);
                    foreach (var l in ledges) if (sx > l.o.x - 60f && sx < l.o.x + l.o.w + 60f) { l.o.y = gy + 3000f; l.gone = 6f; }
                    waves.Add(new Wave { x = sx - 40f, dir = -1f }); waves.Add(new Wave { x = sx + 40f, dir = 1f });
                    hit = Mathf.Abs(flex.X - sx) < 66f && hy1 > gy - 110f;
                    Toast?.Invoke("STOMP HIS HEAD!");
                    break;
                case Mode.Stun:
                {
                    var h = Head;
                    if (flex.VY > 0f && Mathf.Abs(flex.X - h.x) < 58f && prevY <= h.y - 14f && hy1 >= h.y - 40f)
                    {
                        flex.VY = -560f; flex.OnGround = false; flex.Flutter = true;
                        stomps++; Damage(6, h.x, h.y - 30f);
                    }
                    if (mode == Mode.Stun && (T > (Furious ? 2.3f : 2.8f) || stomps >= 2)) Go(Mode.Rise);
                    break;
                }
                case Mode.Rise:
                    Lean(0f, 150f); if (T > 0.5f) Go(Mode.Idle);
                    break;
                case Mode.Collapse:
                    Lean(-10f, 70f);
                    if (!FloorGone && T > FloorBreak) { FloorGone = true; Sound?.Invoke("Shatter", 1f); FloorBroke?.Invoke(); }
                    return false;
            }
            for (int i = waves.Count - 1; i >= 0; i--)
            {
                var w = waves[i]; w.x += w.dir * WaveSpeed * Dt;
                if (w.x < x0 - 500f || w.x > x1 + 100f) { waves.RemoveAt(i); continue; }
                if (hx1 > w.x - 12f && hx0 < w.x + 12f && hy1 > gy - WaveHeight) hit = true;
            }
            // He's too big to run past.
            float wall = X - 150f;
            if (flex.X > wall && mode != Mode.Collapse) { flex.X = wall; if (flex.VX > 0f) flex.VX = 0f; }
            return hit && mode != Mode.Collapse;
        }

        void Damage(int n, float x, float y)
        {
            int end = Mathf.RoundToInt(Full * EndFraction);
            bool calm = !Furious;
            HP = Mathf.Max(end, HP - n); Hurt = 0.3f; Struck?.Invoke(x, y);
            if (calm && Furious && HP > end) Toast?.Invoke("THE DRAKE IS GETTING ANGRY!");
            if (HP > end) return;
            waves.Clear(); Go(Mode.Collapse); Toast?.Invoke("🐉 He's breaking the floor!"); Sound?.Invoke("Thunder", 1f);
        }

        /// <summary>Flex's shot: true if it hit him. It only hurts while his head is down; otherwise the shield stops it.</summary>
        public bool Shot(float bx, float by)
        {
            if (mode == Mode.Enter || mode == Mode.Collapse) return false;
            var h = Head;
            bool head = Mathf.Abs(bx - h.x) < 46f && Mathf.Abs(by - h.y) < 46f;
            if (!head && !(bx > X - 90f && bx < X + 90f && by > gy - 260f)) return false;
            if (Open && head) { if (shotCool <= 0f) { shotCool = 0.3f; Damage(1, h.x, h.y); } }
            else if (shieldPing <= 0f) { shieldPing = 0.9f; Shield?.Invoke(); }
            return true;
        }
    }
}
