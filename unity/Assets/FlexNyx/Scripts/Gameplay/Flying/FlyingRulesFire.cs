using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The Fire Realm's side-scroll flying levels (f1 Volcanic Hellscape, f4 Lava Cavern, f5 Firestorm), from
    /// index8.html: lava spires instead of trees (plain rectangles), no frogs, fireballs drifting across the screen
    /// (updateMovingObstacles 'boulder' + the fire world's flag), flame jets bursting from the floor or ceiling on a
    /// 2.6 s rhythm and baby dragons (FIRE_FLY), and the fire enemies Flex shoots (ffPick: ember bats that dive at
    /// Nyx, fire wisps that spit fireballs, magmites that leap out of the lava).
    /// </summary>
    public partial class FlyingRules
    {
        public enum HazardKind { Fireball, FlameJet, BabyDragon }
        public class Hazard
        {
            public HazardKind kind; public float x, y, w, phase, ph, len; public bool top, warned; public Transform view;
        }
        public class EnemyShot { public float x, y, vx, vy; public bool dead; public Transform view; }

        public readonly List<Hazard> hazards = new List<Hazard>();
        public readonly List<EnemyShot> enemyShots = new List<EnemyShot>();

        /// <summary>A flame jet started its warning glow (x, top).</summary>
        public event System.Action<float, bool> JetWarn;
        /// <summary>A fire wisp spat a fireball.</summary>
        public event System.Action<float, float> WispSpat;

        public bool FireWorld => levelId.Length >= 2 && levelId[0] == 'f' && char.IsDigit(levelId[1]);

        int moveTimer, moveInterval = 220, jetTimer, dragTimer;

        // FIRE_FLY: frames between flame jets and baby dragons (0 = none).
        int JetEvery => levelId == "f1" ? 330 : levelId == "f2" ? 300 : levelId == "f4" ? 260 : levelId == "f5" ? 210 : 0;
        int DragonEvery => levelId == "f2" ? 300 : levelId == "f4" ? 280 : levelId == "f5" ? 240 : 0;

        /// <summary>Flame jets burn for 1.15 s of every 2.6 s and glow a warning for the last 0.6 s before.</summary>
        public bool JetOn(Hazard m) => ((Frame / 60f) + m.ph) % 2.6f < 1.15f;
        public bool JetWarning(Hazard m) => ((Frame / 60f) + m.ph) % 2.6f > 2.0f;

        // ------------------------------------------------------------ lava spires

        void SpawnFireRock(float x, bool bottom)
        {
            float p = Progress;
            float w = levelId == "f4" ? 36f + R() * 16f : levelId == "f5" ? 38f + R() * 14f : 38f + R() * 18f;
            if (levelId == "f4") { if (p > 0.45f && R() < 0.55f && AddRockPair(x, w, 0.26f + p * 0.04f, 0.32f)) return; }
            else if (levelId == "f5") { if (p > 0.40f && R() < 0.65f && AddRockPair(x, w, 0.24f + p * 0.03f, 0.30f)) return; }
            else if (p > 0.35f && R() < 0.50f && AddRockPair(x, w, 0.28f + p * 0.02f, 0.34f)) return;
            float minH = levelId == "f5" ? 0.58f + p * 0.12f : levelId == "f4" ? 0.56f + p * 0.14f : 0.55f + p * 0.14f;
            float maxH = levelId == "f5" ? 0.80f + p * 0.08f : 0.78f + p * 0.08f;
            float h = gameH * (Mathf.Min(0.92f, minH + 0.08f) + R() * (maxH - minH));   // spawnSingle
            trees.Add(new Tree { x = x, y = bottom ? gameH - h : 0f, w = w, h = h, bottom = bottom, rock = true, phase = R() * 6.28f });
        }

        /// <summary>spawnPair: a gap 20-60% down the screen, both halves taller than 70 px.</summary>
        bool AddRockPair(float x, float w, float gapMin, float gapMax)
        {
            float gap = gameH * (gapMin + R() * (gapMax - gapMin)), gapY = gameH * (0.20f + R() * 0.40f);
            float topH = gapY, botH = gameH - gapY - gap;
            if (botH <= 70f || topH <= 70f) return false;
            trees.Add(new Tree { x = x, y = 0f, w = w, h = topH, bottom = false, paired = true, rock = true, phase = R() * 6.28f });
            trees.Add(new Tree { x = x, y = gapY + gap, w = w, h = botH, bottom = true, paired = true, rock = true, phase = R() * 6.28f });
            return true;
        }

        // ------------------------------------------------------------ fireballs, flame jets, baby dragons

        void StepFire(float s, float nx, float ny, List<Vector2> shots)
        {
            if (++moveTimer >= moveInterval && Frame > 120)
            {
                moveTimer = 0; moveInterval = Mathf.Max(120, moveInterval - 1);
                hazards.Add(new Hazard { kind = HazardKind.Fireball, x = gameW + 30f, y = gameH * 0.3f + R() * gameH * 0.4f, w = 28f, phase = R() * 6.28f });
            }
            int je = JetEvery, de = DragonEvery;
            if (je > 0 && ++jetTimer >= je && Frame > 140)
            {
                jetTimer = 0; bool top = R() < 0.5f;
                hazards.Add(new Hazard { kind = HazardKind.FlameJet, x = gameW + 30f, y = top ? 0f : gameH, w = 28f, top = top, len = gameH * (0.3f + R() * 0.12f), ph = R() * 2.6f });
            }
            if (de > 0 && ++dragTimer >= de && Frame > 200)
            {
                dragTimer = 0;
                hazards.Add(new Hazard { kind = HazardKind.BabyDragon, x = gameW + 30f, y = gameH * 0.4f, w = 24f, phase = R() * 6.28f });
            }

            for (int i = hazards.Count - 1; i >= 0; i--)
            {
                var m = hazards[i];
                m.x -= s; m.phase += 0.05f;
                if (m.kind != HazardKind.FlameJet) m.y = gameH * 0.25f + Mathf.Sin(m.phase) * gameH * 0.35f;
                else if (JetWarning(m) && !m.warned) { m.warned = true; JetWarn?.Invoke(m.x, m.top); }
                else if (!JetWarning(m)) m.warned = false;
                if (m.x < -40f) { Removed?.Invoke(m.view); hazards.RemoveAt(i); }
            }

            // Flex's shots bring down baby dragons (ffTick2D: within 20 px).
            if (shots != null)
                for (int si = shots.Count - 1; si >= 0; si--)
                    for (int i = hazards.Count - 1; i >= 0; i--)
                    {
                        var m = hazards[i];
                        if (m.kind != HazardKind.BabyDragon || Vector2.Distance(shots[si], new Vector2(m.x, m.y)) >= 20f) continue;
                        shots.RemoveAt(si);
                        Reward(m.x, m.y, "SKREE", false);
                        Removed?.Invoke(m.view); hazards.RemoveAt(i);
                        break;
                    }

            // Enemy fireballs from the wisps.
            for (int i = enemyShots.Count - 1; i >= 0; i--)
            {
                var b = enemyShots[i];
                b.x += b.vx; b.y += b.vy;
                if (!b.dead && b.x > nx - 16f && b.x < nx + 16f && b.y > ny - 12f && b.y < ny + 12f)
                {
                    b.dead = true;
                    if (!Infinite && !GhostArmed && Invincible <= 0) LoseLife("fireball");
                }
                if (b.dead || b.x < -30f || b.y > gameH + 40f || b.y < -60f) { Removed?.Invoke(b.view); enemyShots.RemoveAt(i); }
            }

            // Touching Nyx: fireballs and dragons by distance (w/2 + 10), flame jets only while they burn.
            for (int i = hazards.Count - 1; i >= 0; i--)
            {
                var m = hazards[i];
                bool hit;
                if (m.kind == HazardKind.FlameJet)
                    hit = JetOn(m) && Mathf.Abs(nx - m.x) < 18f && (m.top ? ny - 8f < m.len : ny + 8f > gameH - m.len);
                else
                {
                    float dx = nx - m.x, dy = ny - m.y, r = m.w * 0.5f + 10f;
                    hit = dx * dx + dy * dy < r * r;
                }
                if (!hit) continue;
                if (Infinite)
                {
                    if (m.kind != HazardKind.FlameJet) { Smash(m.x, m.y); Removed?.Invoke(m.view); hazards.RemoveAt(i); }
                    continue;
                }
                if (Invincible > 0) continue;
                if (m.kind == HazardKind.FlameJet && GhostArmed) continue;
                LoseLife(m.kind == HazardKind.FlameJet ? "flame" : m.kind == HazardKind.BabyDragon ? "dragon" : "fireball");
                return;
            }
        }

        void Reward(float x, float y, string word, bool beetle)
        {
            foeCombo++; foeComboT = 100;
            int earned = 2 + Mathf.Min(3, foeCombo / 4);
            RunMoths += earned; MothsCaught++;
            Popup?.Invoke(x, y, (foeCombo > 2 ? foeCombo + "x " : "") + word + " +" + earned, false);
            FoeKilled?.Invoke(x, y, beetle);
        }

        // ------------------------------------------------------------ fire enemies

        Foe PickFireFoe()
        {
            float q = R();
            if (q < 0.4f) { float y = gameH * (0.12f + R() * 0.35f); return new Foe { kind = FoeKind.EmberBat, x = gameW + 40f, y = y, y0 = y, ph = R() * 6f, hp = 1, r = 13f }; }
            if (q < 0.75f) { float y = gameH * (0.2f + R() * 0.55f); return new Foe { kind = FoeKind.FireWisp, x = gameW + 40f, y = y, y0 = y, ph = R() * 6f, hp = 1, r = 12f, cool = 40f + R() * 40f }; }
            return new Foe { kind = FoeKind.Magmite, x = gameW * (0.55f + R() * 0.35f), y = gameH + 30f, vy = -(9f + R() * 2.5f), hp = 2, r = 16f };
        }

        void MoveFireFoe(Foe e, float s, float nx, float ny)
        {
            switch (e.kind)
            {
                case FoeKind.EmberBat:
                    e.x -= s * 1.15f;
                    if (!e.diving)
                    {
                        e.y = e.y0 + Mathf.Sin(e.ph * 1.4f) * 14f;
                        if (e.x - nx < 260f && e.x > nx) { e.diving = true; e.ty = ny; }
                    }
                    else e.y += (e.ty - e.y) * 0.06f;
                    break;
                case FoeKind.FireWisp:
                    e.x -= s * 0.7f; e.y = e.y0 + Mathf.Sin(e.ph * 0.7f) * 20f;
                    e.cool -= DiffSpeed;
                    if (e.cool <= 0f && e.x < gameW - 20f && e.x > nx + 60f)
                    {
                        e.cool = 120f;
                        float a = Mathf.Atan2(ny - e.y, nx - e.x);
                        enemyShots.Add(new EnemyShot { x = e.x - 10f, y = e.y, vx = Mathf.Cos(a) * 4.2f, vy = Mathf.Sin(a) * 4.2f });
                        WispSpat?.Invoke(e.x, e.y);
                    }
                    break;
                case FoeKind.Magmite:
                    e.x -= s * 0.6f; e.y += e.vy; e.vy += 0.22f;
                    if (e.vy > 0f && e.y > gameH + 40f) e.dead = true;
                    break;
            }
        }
    }
}
