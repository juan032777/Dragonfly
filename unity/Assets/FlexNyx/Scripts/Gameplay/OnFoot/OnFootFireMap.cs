using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>A fire hazard on the ground (index8.html G.fz): flame vents and fire walls burn on a rhythm.</summary>
    public class FireZone
    {
        public enum Kind { Vent, Wall, Fall }   // Fall: lava pouring from above (HTML k:'lfall')
        public Kind kind; public float x, ph;
        public bool on, warn;
        public float Period => kind == Kind.Wall ? 3.2f : kind == Kind.Fall ? 2.8f : 3.0f;
        public float OnTime => kind == Kind.Wall ? 2.0f : kind == Kind.Fall ? 1.5f : 1.0f;
        public float HalfWidth => kind == Kind.Wall ? 22f : kind == Kind.Fall ? 20f : 14f;
        public float Height => kind == Kind.Wall ? 160f : kind == Kind.Fall ? 1200f : 130f;
    }

    /// <summary>Fire Realm enemies (G.obs / G.flyers): salamanders, the big fireball-spitting salamander, lava slugs,
    /// hopping ground dragons, the old fire-breathing dragon (2 stomps), baby dragons in the air and drifting sparks.</summary>
    public class FireFoe
    {
        public enum Kind { Salamander, BigSalamander, Slug, GroundDragon, OldDragon, BabyDragon, Spark, EmberBat }
        public Kind kind; public bool alive = true;
        public float x, y, vx, vy, minX, maxX, ph, tr, cool, mouth, breath, hurtT, baseY, homeX, hx, hy;
        public int hp = 1, face = 1;
        public int st;          // ember bat: 0 hanging, 1 diving, 2 rising
        public float dvx, dvy;  // ember bat dive
        public bool air;
    }

    /// <summary>Short-lived fire: salamander trails, slug slime, spat fireballs and dragon breath.</summary>
    public class FireBit
    {
        public enum Kind { Trail, Slime, Ball, Breath }
        public Kind kind; public float x, y, vx, vy, life, dir;
    }

    /// <summary>A lava geyser (G.fz k:'geyser'): shoots up out of a gap when Flex is near, falls back, waits.</summary>
    public class Geyser { public float x, y, ph, by, vy; public bool up; }
    /// <summary>A rotating fire bar (k:'firebar'): n fireballs on an arm spinning round a stone block.</summary>
    public class Firebar { public float x, y, a, sp; public int n; }
    /// <summary>The Fire Beetle (item t:'firebeetle'): Lava Dash for 18 s, run on lava and smash rocks.</summary>
    public class FireBeetleItem { public float x, y; public bool got; }

    public partial class OnFootMap
    {
        public bool fireLook;
        /// <summary>Obsidian Bridges (f9): the cinder look with glassy black obsidian.</summary>
        public bool obsidian;
        public readonly List<Geyser> geysers = new List<Geyser>();
        public readonly List<Firebar> firebars = new List<Firebar>();
        public readonly List<FireBeetleItem> fireBeetles = new List<FireBeetleItem>();

        void Crumble(float cx, float cy) => solids.Add(new Solid { x = cx, y = cy, w = 62f, h = 18f, kind = SolidKind.Crumble, by = cy });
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
                // ---------- Obsidian Bridges (fireChunk + w2Chunk) ----------
                case "crumble":
                case "crumble2":
                case "lavapool":
                {
                    // Stones over a lava gap that crumble half a second after Flex lands, then come back 3 s later.
                    Ground(80f); x0 = x; float span = type == "lavapool" ? 440f : 360f; int n = type == "lavapool" ? 2 : 3;
                    for (int k = 0; k < n; k++) Crumble(x0 + 30f + k * (span - 90f) / (n - 1), gy - 8f - (type == "crumble2" ? (k % 2) * 44f : 0f));
                    AddMoths(x0 + 40f, gy - 70f, 5, true, (span - 60f) / 5f); x += span; Ground(240f); return true;
                }
                case "geyser":
                    Ground(90f); x0 = x; x += 150f;
                    geysers.Add(new Geyser { x = x0 + 75f, y = gy + 30f, by = gy + 30f, ph = Rnd() * 2f });
                    AddMoths(x0 + 30f, gy - 120f, 3, true); Ground(280f); return true;
                case "brock":
                    Ground(120f); solids.Add(new Solid { x = x + 50f, y = gy - 92f, w = 56f, h = 92f, kind = SolidKind.BreakRock });
                    AddMoths(x + 40f, gy - 130f, 3, true); Ground(320f); return true;
                case "firebeetle":
                    Ground(160f); fireBeetles.Add(new FireBeetleItem { x = x - 80f, y = gy - 40f }); Ground(60f); return true;
                case "firebar":
                case "firebar2":
                {
                    Ground(type == "firebar2" ? 620f : 460f); int nf = type == "firebar2" ? 2 : 1;
                    for (int k = 0; k < nf; k++)
                    {
                        float px = x - (nf == 2 ? 470f : 300f) + k * 250f;
                        solids.Add(new Solid { x = px - 20f, y = gy - 150f, w = 40f, h = 40f, kind = SolidKind.Block });
                        firebars.Add(new Firebar { x = px, y = gy - 130f, a = k * Mathf.PI, sp = (k % 2 == 1 ? -1f : 1f) * 1.7f, n = 5 });
                    }
                    AddMoths(x - (nf == 2 ? 560f : 380f), gy - 60f, 5, false, 60f); return true;
                }
                case "bridges":
                    Ground(80f); x0 = x;
                    for (int k = 0; k < 6; k++) Crumble(x0 + 20f + k * 95f, gy - 8f);
                    for (int k = 0; k < 4; k++) Crumble(x0 + 70f + k * 130f, gy - 170f);
                    geysers.Add(new Geyser { x = x0 + 260f, y = gy + 30f, by = gy + 30f, ph = 0.5f });
                    AddMoths(x0 + 80f, gy - 215f, 8, false, 64f); x += 600f; Ground(240f); return true;
                case "bridgeclimb":
                    Ground(80f); x0 = x;
                    for (int k = 0; k < 5; k++) Crumble(x0 + 30f + k * 100f, gy - 60f - k * 70f);
                    solids.Add(new Solid { x = x0 + 530f, y = gy - 400f, w = 300f, h = screenHeight + 500f, kind = SolidKind.Ledge });
                    fireFoes.Add(new FireFoe { kind = FireFoe.Kind.OldDragon, x = x0 + 700f, y = gy - 400f, vx = -30f, minX = x0 + 560f, maxX = x0 + 800f, hp = 2, cool = 1.5f });
                    AddMoths(x0 + 40f, gy - 110f, 5, false, 100f); x = x0 + 830f; Ground(240f); return true;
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
