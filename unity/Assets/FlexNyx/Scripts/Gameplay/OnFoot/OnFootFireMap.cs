using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>A fire hazard on the ground (index8.html G.fz): flame vents and fire walls burn on a rhythm.</summary>
    public class FireZone
    {
        public enum Kind { Vent, Wall }
        public Kind kind; public float x, ph;
        public bool on, warn;
        public float Period => kind == Kind.Wall ? 3.2f : 3.0f;
        public float OnTime => kind == Kind.Wall ? 2.0f : 1.0f;
        public float HalfWidth => kind == Kind.Wall ? 22f : 14f;
        public float Height => kind == Kind.Wall ? 160f : 130f;
    }

    /// <summary>Fire Realm enemies (G.obs / G.flyers): salamanders, the big fireball-spitting salamander, lava slugs,
    /// hopping ground dragons, the old fire-breathing dragon (2 stomps), baby dragons in the air and drifting sparks.</summary>
    public class FireFoe
    {
        public enum Kind { Salamander, BigSalamander, Slug, GroundDragon, OldDragon, BabyDragon, Spark }
        public Kind kind; public bool alive = true;
        public float x, y, vx, vy, minX, maxX, ph, tr, cool, mouth, breath, hurtT, baseY, homeX, hx, hy;
        public int hp = 1, face = 1;
        public bool air;
    }

    /// <summary>Short-lived fire: salamander trails, slug slime, spat fireballs and dragon breath.</summary>
    public class FireBit
    {
        public enum Kind { Trail, Slime, Ball, Breath }
        public Kind kind; public float x, y, vx, vy, life, dir;
    }

    public partial class OnFootMap
    {
        public bool fireLook;
        public readonly List<FireZone> fireZones = new List<FireZone>();
        public readonly List<FireFoe> fireFoes = new List<FireFoe>();
        public readonly List<FireBit> fireBits = new List<FireBit>();
        /// <summary>Boulder puzzles whose gate is a curtain of fire rather than stone (HTML plugvent gate fire:1).</summary>
        public readonly HashSet<BoulderPuzzle> fireGates = new HashSet<BoulderPuzzle>();

        void Sala(float sx, float sy, float a, float b, float speed) =>
            fireFoes.Add(new FireFoe { kind = FireFoe.Kind.Salamander, x = sx, y = sy, vx = -speed, minX = a, maxX = b });

        /// <summary>World 2 chunks (fireChunk + w2Chunk in index8.html) used by Cinder Path.</summary>
        bool FireChunk(string type)
        {
            float gy = groundY, x0;
            switch (type)
            {
                case "vent":
                    Ground(100f); fireZones.Add(new FireZone { kind = FireZone.Kind.Vent, x = x + 70f, ph = Rnd() * 3f });
                    AddMoths(x + 30f, gy - 150f, 3, true); Ground(320f); return true;
                case "vent2":
                    Ground(100f);
                    fireZones.Add(new FireZone { kind = FireZone.Kind.Vent, x = x + 60f, ph = 0f });
                    fireZones.Add(new FireZone { kind = FireZone.Kind.Vent, x = x + 200f, ph = 1.5f });
                    AddMoths(x + 100f, gy - 60f, 4, false, 50f); Ground(380f); return true;
                case "firewall":
                    Ground(140f); fireZones.Add(new FireZone { kind = FireZone.Kind.Wall, x = x + 40f, ph = Rnd() * 3f });
                    AddMoths(x + 20f, gy - 60f, 3, false); Ground(340f); return true;
                case "sala":
                    Ground(100f); x0 = x; Ground(380f);
                    Sala(x0 + 140f, gy, x0 + 30f, x0 + 340f, 110f); AddMoths(x0 + 60f, gy - 120f, 3, true); return true;
                case "salaBig":
                    Ground(100f); x0 = x; Ground(420f);
                    fireFoes.Add(new FireFoe { kind = FireFoe.Kind.BigSalamander, x = x0 + 260f, y = gy, cool = 1.2f });
                    AddMoths(x0 + 40f, gy - 140f, 4, true); return true;
                case "slug":
                    Ground(100f); x0 = x; Ground(400f);
                    fireFoes.Add(new FireFoe { kind = FireFoe.Kind.Slug, x = x0 + 300f, y = gy, vx = -28f, minX = x0 + 40f, maxX = x0 + 360f });
                    AddMoths(x0 + 60f, gy - 110f, 3, false); return true;
                case "gdrag":
                    Ground(100f); x0 = x; Ground(400f);
                    fireFoes.Add(new FireFoe { kind = FireFoe.Kind.GroundDragon, x = x0 + 200f, y = gy, baseY = gy, homeX = x0 + 200f, cool = 0.6f });
                    AddMoths(x0 + 60f, gy - 130f, 3, true); return true;
                case "odrag":
                    Ground(120f); x0 = x; Ground(480f);
                    fireFoes.Add(new FireFoe { kind = FireFoe.Kind.OldDragon, x = x0 + 300f, y = gy, vx = -30f, minX = x0 + 120f, maxX = x0 + 440f, hp = 2, cool = 1.5f });
                    AddMoths(x0 + 40f, gy - 150f, 4, true); return true;
                case "bdrag":
                case "bdrag2":
                {
                    Ground(480f); int nb = type == "bdrag2" ? 2 : 1;
                    for (int b = 0; b < nb; b++) BabyDragon(x - 260f + b * 140f, gy - 74f - b * 40f, b * 2f);
                    AddMoths(x - 420f, gy - 40f, 4, false); return true;
                }
                case "spark":
                    Ground(460f);
                    for (int k = 0; k < 4; k++) fireFoes.Add(new FireFoe { kind = FireFoe.Kind.Spark, hx = x - 380f + k * 90f, x = x - 380f + k * 90f, hy = gy - 50f - k % 2 * 60f, y = gy - 60f, ph = k * 1.6f });
                    return true;
                // ---------- Cinder Path's signature chunks (w2Chunk) ----------
                case "basalt":
                {
                    // Basalt columns stepping up and down, salamanders patrolling two of the tops, a baby dragon above.
                    Ground(100f);
                    foreach (var (h, w, s) in new[] { (80f, 170f, false), (160f, 150f, true), (240f, 160f, false), (320f, 420f, true), (220f, 150f, false), (110f, 170f, false) })
                    {
                        float ly = gy - h;
                        solids.Add(new Solid { x = x, y = ly, w = w, h = screenHeight + 500f, kind = SolidKind.Ledge });
                        AddMoths(x + 30f, ly - 50f, Mathf.Max(2, Mathf.RoundToInt(w / 70f)), false, 50f);
                        if (s) Sala(x + w / 2f, ly, x + 20f, x + w - 20f, 90f);
                        x += w;
                    }
                    BabyDragon(x - 700f, gy - 420f, 0f);
                    Ground(160f); return true;
                }
                case "plugvent":
                {
                    // Plug the vent: push the boulder off the ledge onto the plate and the wall of fire goes out.
                    Ground(160f); x0 = x;
                    solids.Add(new Solid { x = x0, y = gy - 118f, w = 270f, h = screenHeight, kind = SolidKind.Ledge });
                    x = x0 + 270f; Ground(700f);
                    var bl = new Solid { x = x0 + 150f, y = gy - 118f - 46f, w = 46f, h = 46f, kind = SolidKind.Boulder };
                    var gate = new Solid { x = x0 + 520f, y = gy - 480f, w = 44f, h = 480f, kind = SolidKind.Gate };
                    solids.Add(bl); solids.Add(gate);
                    var pz = new BoulderPuzzle { boulder = bl, gate = gate, plateX0 = x0 + 272f, plateX1 = x0 + 392f, startX = bl.x, startY = bl.y, gateY0 = gate.y };
                    puzzles.Add(pz); fireGates.Add(pz);
                    AddMoths(x0 + 40f, gy - 170f, 3, false); AddMoths(x0 + 600f, gy - 60f, 4, false);
                    return true;
                }
                case "lavalake":
                {
                    // A lake of lava too wide to jump: Nyx waits on the perch and carries Flex over, past baby dragons and sparks.
                    Ground(160f); perches.Add(new Perch { x = x - 70f, y = gy - 40f });
                    x0 = x; x += 700f;
                    BabyDragon(x0 + 250f, gy - 150f, 0f); BabyDragon(x0 + 470f, gy - 300f, 2f);
                    for (int k = 0; k < 3; k++) fireFoes.Add(new FireFoe { kind = FireFoe.Kind.Spark, hx = x0 + 150f + k * 200f, x = x0 + 150f + k * 200f, hy = gy - 80f - k % 2 * 120f, y = gy - 80f, ph = k * 1.6f });
                    AddMoths(x0 + 60f, gy - 200f, 9, true, 70f);
                    Ground(200f); return true;
                }
            }
            return false;
        }

        void BabyDragon(float bx, float by, float ph) =>
            fireFoes.Add(new FireFoe { kind = FireFoe.Kind.BabyDragon, x = bx, hx = bx, hy = by, y = by, ph = ph });
    }
}
