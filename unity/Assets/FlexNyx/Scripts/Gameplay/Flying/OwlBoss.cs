using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The Great Owl, Earth's boss, step for step from index8.html (initBoss, updateBoss, fireFeathers, hitBoss and
    /// the "Flex vs bosses" shield rules). She flies in from the right, floats, lunges at Nyx and throws feathers.
    /// Tapping (flapping) close to her is the only way to hurt her; Flex's shots bounce off her Heartglow shield but
    /// knock her feathers out of the air. Below half health she enrages: faster lunges and more feathers.
    /// HTML units: pixels (x right, y down) and 60 steps per second. No Unity objects are made here.
    /// </summary>
    public partial class OwlBoss
    {
        public class Feather { public float x, y, vx, vy, ang; public Transform view; }

        public const int MaxHP = 80, EntryFrames = 180, TelegraphFrames = 18, ChargeFrames = 45, DeathFrames = 180;
        public const float TapRange = 130f, ContactRange = 44f, ShieldRange = 58f;

        public float X, Y;
        /// <summary>Full health: 80 for the Owl, 110 for the Inferno Drake (HTML bossMaxHP).</summary>
        public readonly int Full = MaxHP;
        public int HP = MaxHP;
        public int Phase = 1;                // 2 = enraged (below 50%)
        public int Entry = EntryFrames;      // counts down while she flies in
        public int Telegraph;                // counts down before a feather volley (warning glow)
        public int Hurt;                     // frames of red flash after a hit
        public bool Charging;
        public bool Defeated;
        public int DeathTimer;
        public float Anim;                   // b.phase: drives the float and wing beat
        public bool ChaseReady;              // hit 30%: the 3D chase starts here (piece 2)
        public readonly List<Feather> feathers = new List<Feather>();

        public float HPFraction => Mathf.Max(0, HP) / (float)Full;
        public bool Done => Defeated && DeathTimer >= DeathFrames;

        public event System.Action<Transform> Removed;
        public event System.Action<string> Toast;
        public event System.Action Announce, Arrived, Enraged, ChargeStart, Volley, Died;
        public event System.Action<float, float> Struck;            // took a hit (x, y)
        public event System.Action<float, float> Shielded;          // a shot bounced off (x, y)
        public event System.Action<float, float, bool> Blocked;     // a shot destroyed a feather (x, y, bonus moth)

        readonly float W, H;
        readonly System.Random rng;
        float tx, ty;
        int attackTimer, chargeTimer, frame, shieldPing, blockCombo;
        bool announced;

        public OwlBoss(float gameW, float gameH, int seed, bool drake = false)
        {
            Drake = drake; if (drake) HP = Full = DrakeHP;
            W = gameW; H = gameH;
            rng = new System.Random(seed);
            X = W + 160f; Y = H * 0.35f; tx = W * 0.72f; ty = H * 0.35f;
        }

        float R() => (float)rng.NextDouble();

        /// <summary>One frame. Returns the reason if Nyx got hurt this frame ("owl" or "feather"), else null.</summary>
        public string Step(float nyxX, float nyxY, bool infinite, List<Vector2> shots)
        {
            frame++;
            if (Defeated) { DeathTimer++; return null; }
            Anim += 0.04f;
            if (Hurt > 0) Hurt--;
            if (shieldPing > 0) shieldPing--;

            if (Entry > 0)
            {
                // Slow, dramatic entrance with an ease-out and a sway that settles.
                Entry--;
                float ep = 1f - Entry / (float)EntryFrames;
                X = W + 120f - (W + 120f - W * 0.72f) * (1f - Mathf.Pow(1f - ep, 2.5f));
                Y = ty + Mathf.Sin(ep * Mathf.PI * 3f) * 20f * (1f - ep);
                if (!announced && ep > 0.4f) { announced = true; Announce?.Invoke(); }
                if (Entry == 0) { Arrived?.Invoke(); Toast?.Invoke("FLY CLOSE & TAP TO ATTACK!"); }
                return null;
            }

            if (HPFraction < 0.5f && Phase < 2) { Phase = 2; Enraged?.Invoke(); Toast?.Invoke(Drake ? "THE DRAKE IS FURIOUS!" : "THE OWL ENRAGES!"); }

            // Lunge: she dives just in front of Nyx, the moment to tap her.
            bool breathing = Drake && StepBreath(nyxY);
            if (!Charging && !breathing)
            {
                attackTimer++;
                if (attackTimer >= (Phase >= 2 ? 220 : 360))
                {
                    attackTimer = 0; Charging = true; chargeTimer = 0;
                    tx = nyxX + 60f; ty = nyxY;
                    ChargeStart?.Invoke(); Toast?.Invoke("ATTACK NOW!");
                }
            }
            if (Charging)
            {
                chargeTimer++;
                X += (tx - X) * 0.18f; Y += (ty - Y) * 0.18f;
                if (chargeTimer >= ChargeFrames)
                {
                    Charging = false;
                    tx = W * 0.72f; ty = H * 0.25f + R() * H * 0.45f;
                    FireFeathers(nyxX, nyxY);
                }
            }
            else if (!breathing)
            {
                float amp = Phase >= 2 ? H * 0.22f : H * 0.16f;
                ty = H * 0.38f + Mathf.Sin(Anim * 0.6f) * amp;
                X += (tx - X) * 0.03f; Y += (ty - Y) * 0.03f;
            }

            // Feather volleys with a short warning glow first.
            if (!breathing && Telegraph <= 0 && frame % (Phase >= 2 ? 70 : 110) == 0) Telegraph = TelegraphFrames;
            if (Telegraph > 0 && --Telegraph <= 0) FireFeathers(nyxX, nyxY);

            for (int i = feathers.Count - 1; i >= 0; i--)
            {
                var f = feathers[i];
                f.x += f.vx; f.y += f.vy; f.ang += 0.12f; f.vy += 0.08f;
                if (f.x < -40f || f.x > W + 40f || f.y > H + 40f) { Removed?.Invoke(f.view); feathers.RemoveAt(i); }
            }

            // Flex's shots: knock feathers out of the air (every third gives a moth), bounce off the shield.
            if (shots != null)
                for (int s = shots.Count - 1; s >= 0; s--)
                {
                    var p = shots[s];
                    bool gone = false;
                    for (int i = feathers.Count - 1; i >= 0 && !gone; i--)
                    {
                        var f = feathers[i];
                        if (Mathf.Abs(p.x - f.x) < 16f && Mathf.Abs(p.y - f.y) < 16f && (p - new Vector2(f.x, f.y)).sqrMagnitude < 16f * 16f)
                        {
                            blockCombo++;
                            Blocked?.Invoke(f.x, f.y, blockCombo % 3 == 0);
                            Removed?.Invoke(f.view); feathers.RemoveAt(i); gone = true;
                        }
                    }
                    if (!gone && (p - new Vector2(X, Y)).sqrMagnitude < ShieldRange * ShieldRange)
                    {
                        gone = true;
                        if (shieldPing <= 0) { shieldPing = 50; Shielded?.Invoke(p.x, p.y); }
                    }
                    if (gone) shots.RemoveAt(s);
                }

            if (Drake && !infinite && BreathHits(nyxX, nyxY)) return "breath";

            // Infinite Nyx shatters feathers she touches, and each one hurts the owl.
            if (infinite)
            {
                for (int i = feathers.Count - 1; i >= 0; i--)
                    if (Mathf.Abs(nyxX - feathers[i].x) < 20f && Mathf.Abs(nyxY - feathers[i].y) < 20f)
                    { Removed?.Invoke(feathers[i].view); feathers.RemoveAt(i); Hit(); }
                // once per fight: a big golden ram, instead of being hurt by touching her
                if (!rammed && (new Vector2(nyxX - X, nyxY - Y)).sqrMagnitude < ContactRange * ContactRange * 2.2f) { rammed = true; Rammed?.Invoke(X, Y); for (int k = 0; k < Full / 8 && !Defeated; k++) Hit(); X = W * 0.86f; }
                return null;
            }
            if ((new Vector2(nyxX - X, nyxY - Y)).sqrMagnitude < ContactRange * ContactRange) { X = W * 0.72f; return "owl"; }
            for (int i = feathers.Count - 1; i >= 0; i--)
                if (Mathf.Abs(nyxX - feathers[i].x) < 14f && Mathf.Abs(nyxY - feathers[i].y) < 14f)
                { Removed?.Invoke(feathers[i].view); feathers.RemoveAt(i); return "feather"; }
            return null;
        }

        bool rammed; public event System.Action<float, float> Rammed;

        /// <summary>A flap: hurts her if Nyx is within reach. Returns true on a hit.</summary>
        public bool Tap(float nyxX, float nyxY)
        {
            if (Defeated || Entry > 0) return false;
            if ((new Vector2(nyxX - X, nyxY - Y)).sqrMagnitude >= TapRange * TapRange) return false;
            Hit();
            return true;
        }

        public void Hit()
        {
            if (Defeated) return;
            HP--; Hurt = 20;
            Struck?.Invoke(X, Y);
            if (HP > 0 && HP <= Full * 0.3f) ChaseReady = true;
            if (HP <= 0)
            {
                Defeated = true; Charging = false; BreathWarn = BreathOn = 0;
                foreach (var f in feathers) Removed?.Invoke(f.view);
                feathers.Clear();
                Died?.Invoke();
            }
        }

        void FireFeathers(float nyxX, float nyxY)
        {
            int n = Phase >= 2 ? 3 + rng.Next(3) : 2 + rng.Next(3);
            float speed = Drake ? (Phase >= 2 ? 4.5f : 3f) + R() * 2f : Phase >= 2 ? 3.5f + R() * 2f : 2f + R() * 1.5f;
            int aimed = Phase >= 2 ? 3 : 1;
            for (int i = 0; i < n; i++)
            {
                float ang = R() * Mathf.PI * 2f;
                var f = new Feather { x = Drake ? MouthX : X, y = Drake ? MouthY : Y, ang = ang };
                if (i < aimed)
                {
                    var d = new Vector2(nyxX - f.x, nyxY - f.y);
                    float len = Mathf.Max(1f, d.magnitude);
                    f.vx = d.x / len * speed + (R() - 0.5f) * 0.6f;
                    f.vy = d.y / len * speed + (R() - 0.5f) * 0.6f;
                }
                else { f.vx = Mathf.Cos(ang) * speed; f.vy = Mathf.Sin(ang) * speed; }
                feathers.Add(f);
            }
            Volley?.Invoke();
        }

        public void ClearAll()
        {
            foreach (var f in feathers) Removed?.Invoke(f.view);
            feathers.Clear();
        }
    }
}
