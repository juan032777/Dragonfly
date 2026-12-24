using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    public enum SolidKind { Ground, Block, Ledge, Wall, Log, Rock, Crate, Stump, Trunk, Branch, Boulder, Gate, Crumble, BreakRock, Rail, RuneBlock, Beam, Slab }

    public class Solid
    {
        public float x, y, w, h;
        public SolidKind kind;
        public bool broken; // crates, and rocks smashed by Lava Dash
        public float by, st, gone; // crumbling bridge stones: home y, time stood on, time until it comes back
    }

    public class OneWay { public float x, y, w; }
    /// <summary>Moonlight platform (HTML ench moons): a one-way that fades in and out on a 3.2 s rhythm; group 1 is half a cycle later.</summary>
    public class MoonPlat { public OneWay o; public float y0, a, left; public int g; }
    /// <summary>Forest wisp (HTML ench wisps): drifts after Flex when he is near. Stomp or shoot it for +2.</summary>
    public class Wisp { public float x, y, hx, hy, ph; public int face = 1; public bool alive = true; }
    /// <summary>Three fairy rings (HTML ench rings): stand in each to light it for 9 s; all three lit at once opens the spirit gate.</summary>
    public class FairyRings
    {
        public float[] rx = new float[3], ry = new float[3], lit = new float[3];
        public Solid gate; public float gateY0, open; public bool solved, hinted;
    }

    /// <summary>Leaf platform that slides back and forth (HTML mover k:'leaf').</summary>
    public enum MoverKind { Slide, Lily, Sink, Frog, Still }   // Frog: moved by BigFrog. Still: moved by its puzzle.

    /// <summary>
    /// A platform that moves. Slide: back and forth. Lily (HTML k:'lily'): bobs on the water and dips when stood on.
    /// Sink (k:'sink'): a sinking step; stand on it 0.65 s and it drops into the bog, coming back 2.6 s later.
    /// </summary>
    public class Mover
    {
        public float x, y, w, ax, range, speed, phase, prevX, prevY;
        public MoverKind kind;
        public float baseY, sink, st, dvy, rt;
        public bool stood, drop, leaf, rider;   // rider: Flex is on board, so a leaping frog keeps hold of him
        public void Step(float dt)
        {
            if (kind == MoverKind.Frog || kind == MoverKind.Still) return;   // stepped (and 'stood' cleared) by their owners
            prevX = x; prevY = y;
            switch (kind)
            {
                case MoverKind.Slide:
                    phase += dt * speed;
                    x = ax + (Mathf.Sin(phase) * 0.5f + 0.5f) * range;
                    break;
                case MoverKind.Lily:
                    phase += dt * 2f;
                    sink = stood ? Mathf.Min(12f, sink + dt * 30f) : Mathf.Max(0f, sink - dt * 20f);
                    y = baseY + Mathf.Sin(phase) * 2f + sink;
                    break;
                case MoverKind.Sink:
                    if (drop)
                    {
                        dvy += 2600f * dt; y += dvy * dt; rt -= dt;
                        if (rt <= 0f) { drop = false; y = baseY; sink = 0f; st = 0f; }
                    }
                    else
                    {
                        if (stood) { st += dt; sink = Mathf.Min(70f, sink + dt * 38f); if (st > 0.65f) { drop = true; dvy = 250f; rt = 2.6f; } }
                        else { st = Mathf.Max(0f, st - dt * 1.5f); sink = Mathf.Max(0f, sink - dt * 20f); }
                        y = baseY + sink;
                    }
                    break;
            }
            stood = false;
        }
    }

    /// <summary>Bog frog (HTML obs t:'frog'): hops at Flex when he is near. Stomp it for +3.</summary>
    public class Frog { public float x, y, baseY, homeX, vx, vy, cool; public bool air, alive = true; }
    /// <summary>Skimmer bug (flyer t:'skim'): zooms low along the ground once Flex passes its trigger. Jump it or stomp it.</summary>
    public class Skimmer { public float x, y, hy, trig, ph; public bool go, alive = true; }

    public class Vine { public float x, y0, y1; }

    public class Beetle { public float x, y, vx, minX = float.NaN, maxX = float.NaN; public bool alive = true, crab; }
    /// <summary>Palm tree (HTML obs t:'cocoTree') that throws coconuts at Flex as he comes near.</summary>
    public class CocoTree { public float x, y, timer; public int n; }
    public class Coconut { public float x, y, vx, vy, rot; public bool alive = true; }
    /// <summary>A wave (t:'wave') that rolls in from the right when Flex gets close. Jump it.</summary>
    public class Wave { public float x, y, wx; public int state; }   // 0 waiting, 1 rolling, 2 gone
    public class Thorn { public float x, y, w; }
    /// <summary>Cave stalactite (HTML obs t:'stalac'): shakes when Flex walks under, then falls and breaks. y is the tip.</summary>
    public class Stalactite { public float x, y, y0, vy, shake; public int state; }   // 0 hang, 1 shake, 2 fall, 3 broken
    /// <summary>Bounce mushroom (HTML obs t:'mush'): landing on it throws Flex high.</summary>
    public class Mush { public float x, y, w, sq; }
    /// <summary>Glowshroom door (HTML puz k:'shrooms'): bounce the four shrooms in the order shown on the door.</summary>
    public class ShroomPuzzle
    {
        public class Shroom { public float x, y, sq, cd; public int col; public bool lit; }
        public readonly List<Shroom> sh = new List<Shroom>();
        public int[] order; public int step;
        public Solid gate; public float gateY0, open, flash;
        public bool hinted, told;
    }
    public class Moth { public float x, y; public bool golden, got; }

    public enum WaspState { Hover, Dive, Rise }
    /// <summary>Wasp (HTML flyer t:'wasp'): hovers in a figure eight, dives at Flex when he walks under, rises back.</summary>
    public class Wasp { public float x, y, hx, hy, ph, dvx, dvy; public WaspState state; public bool alive = true; }
    /// <summary>Overhanging tree (flyer t:'tree') that drops one acorn when Flex comes near.</summary>
    public class AcornTree { public float x; public bool dropped; }
    public class Acorn { public float x, y, vy; public bool gone; }
    /// <summary>Nyx waits here (HTML item t:'perch'): touch it and she carries Flex for 7 s. It comes back 2.5 s after the ride.</summary>
    public class Perch { public float x, y, cool; public bool got; }
    /// <summary>The silk spider (item t:'spider'): touch it for 25 s of silk; tap jump in the air near an anchor to swing.</summary>
    public class Spider { public float x, y; public bool got; }
    public class Anchor { public float x, y; }
    /// <summary>
    /// Boulder gate (HTML puz k:'plate'): push the boulder off its ledge onto the stone plate and the gate slides up for
    /// good. Standing on the plate yourself only holds it open while you stand there.
    /// </summary>
    public class BoulderPuzzle
    {
        public Solid boulder, gate;
        public float plateX0, plateX1, startX, startY, gateY0, vy, rot, open;
        public bool down, solved, hinted;
    }
    /// <summary>Spots for decorations.</summary>
    public class Marker { public string kind; public float x, y; }
    /// <summary>Where each chunk starts (for the editor's skip-ahead key and for debugging).</summary>
    public class ChunkStart { public string name; public float x; }

    /// <summary>
    /// One on-foot level layout in HTML pixels (y down). Built from chunk names the same way
    /// index8.html's gBuild() does, for the chunk types the test level uses.
    /// </summary>
    public partial class OnFootMap
    {
        public readonly List<Solid> solids = new List<Solid>();
        public readonly List<OneWay> oneWays = new List<OneWay>();
        public readonly List<Mover> movers = new List<Mover>();
        public readonly List<Vine> vines = new List<Vine>();
        public readonly List<Beetle> beetles = new List<Beetle>();
        public readonly List<Thorn> thorns = new List<Thorn>();
        public readonly List<Moth> moths = new List<Moth>();
        public readonly List<Wasp> wasps = new List<Wasp>();
        public readonly List<AcornTree> acornTrees = new List<AcornTree>();
        public readonly List<Acorn> acorns = new List<Acorn>();
        public readonly List<Marker> markers = new List<Marker>();
        public readonly List<ChunkStart> chunkStarts = new List<ChunkStart>();
        public readonly List<Perch> perches = new List<Perch>();
        public readonly List<Spider> spiders = new List<Spider>();
        public readonly List<Anchor> anchors = new List<Anchor>();
        public readonly List<BoulderPuzzle> puzzles = new List<BoulderPuzzle>();
        public readonly List<Frog> frogs = new List<Frog>();
        public readonly List<Skimmer> skimmers = new List<Skimmer>();
        public readonly List<CocoTree> cocoTrees = new List<CocoTree>();
        public readonly List<Coconut> coconuts = new List<Coconut>();
        public readonly List<Wave> waves = new List<Wave>();
        public readonly List<Stalactite> stalacs = new List<Stalactite>();
        public readonly List<Mush> mushes = new List<Mush>();
        public readonly List<ShroomPuzzle> shroomPuzzles = new List<ShroomPuzzle>();
        public readonly List<MoonPlat> moons = new List<MoonPlat>();
        public readonly List<Wisp> wisps = new List<Wisp>();
        public readonly List<FairyRings> fairyRings = new List<FairyRings>();
        public readonly List<float> arches = new List<float>();
        float cliffTop = float.NaN;
        float CliffTop => float.IsNaN(cliffTop) ? groundY - 470f : cliffTop;
        /// <summary>Bog levels: the gaps are water (Flex splashes in) and lily pads float at ground level.</summary>
        public bool bog;
        /// <summary>Beach levels (Crab Cove): sand and sea instead of grass and forest. Looks only.</summary>
        public bool beachLook;
        /// <summary>Cave levels (Glowshroom Caves): dark stone, glowing moss and crystals. Looks only.</summary>
        public bool caveLook;
        /// <summary>Enchanted Forest: blue-violet moonlit grass, glowing trees. Looks only.</summary>
        public bool enchLook;
        float bogHigh = float.NaN;
        float treeTop = float.NaN;
        float TreeTop => float.IsNaN(treeTop) ? groundY - 520f : treeTop;
        public float groundY, goalX, length, screenHeight;
        public readonly List<string> skipped = new List<string>();

        float x;
        System.Random rng;
        float lenForRamp;

        float Rnd() => (float)rng.NextDouble();

        public static OnFootMap Build(IList<string> chunks, OnFootTuning t, bool practicePyramid, int seed = 1, bool bog = false, bool beach = false, bool cave = false, bool ench = false, bool fire = false, bool dunes = false, bool obsidian = false, bool mines = false, bool magma = false, bool lair = false)
        {
            var m = new OnFootMap { rng = new System.Random(seed), lenForRamp = t.levelLengthForRamp, screenHeight = t.screenHeight, bog = bog, beachLook = beach, caveLook = cave, enchLook = ench, fireLook = fire || obsidian || mines || magma || lair, magma = magma, lair = lair, obsidian = obsidian || lair, mines = mines, dunesLook = dunes };
            m.groundY = Mathf.Round(t.screenHeight * t.groundFraction);
            m.x = -300f;
            m.Ground(1000f);
            m.AddMoths(-60f, m.groundY - 40f, 4, false);
            if (practicePyramid) m.Pyramid(140f); // HTML adds it when a level has no chunk list
            foreach (var c in chunks) { m.chunkStarts.Add(new ChunkStart { name = c, x = m.x }); m.Chunk(c); }
            m.Ground(200f);
            m.goalX = lair ? 1e7f : m.x + 40f;   // a boss arena has no flag
            m.Ground(700f);
            m.length = m.x;
            return m;
        }

        /// <summary>
        /// Difficulty: fewer (Easy) or more (Hard) of the walking and flying foes than the layout has. 1 = as laid out. Puzzle creatures are left alone.
        /// </summary>
        public void Crowd(float many)
        {
            if (many < 0.99f) { int k = 0; beetles.RemoveAll(b => ++k % 3 == 0); k = 0; wasps.RemoveAll(w => ++k % 3 == 0); k = 0; owlets.RemoveAll(o => ++k % 3 == 0); return; } if (many < 1.01f) return;
            bool Floor(float at, float y) { foreach (var s in solids) if (s.kind == SolidKind.Ground && at - 70f > s.x && at + 70f < s.x + s.w && Mathf.Abs(s.y - y) < 60f) return true; return false; }
            int n = beetles.Count; for (int i = 0; i < n; i += 2) { var b = beetles[i]; float at = b.x + 110f; if (!Floor(at, b.y)) continue; beetles.Add(new Beetle { x = at, y = b.y, vx = -b.vx, minX = b.minX, maxX = b.maxX, crab = b.crab }); }
            n = wasps.Count; for (int i = 0; i < n; i += 2) { var w = wasps[i]; wasps.Add(new Wasp { x = w.x + 130f, y = w.y - 26f, hx = w.hx + 130f, hy = w.hy - 26f, ph = w.ph + 1.7f, state = w.state }); }
        }

        void Ground(float len, float? y = null)
        {
            float gy = y ?? groundY;
            solids.Add(new Solid { x = x, y = gy, w = len, h = screenHeight + 400f - gy, kind = SolidKind.Ground });
            x += len;
        }

        void AddMoths(float x0, float y, int n, bool arc, float spacing = 34f)
        {
            for (int k = 0; k < n; k++)
            {
                float lift = arc ? Mathf.Sin(k / (float)Mathf.Max(1, n - 1) * Mathf.PI) * 50f : 0f;
                moths.Add(new Moth { x = x0 + k * spacing, y = y - lift, golden = k == n - 1 && Rnd() < 0.15f });
            }
        }

        void Pyramid(float x0)
        {
            const float B = 40f;
            int[] heights = { 1, 2, 3, 4, 3, 2, 1 };
            for (int c = 0; c < heights.Length; c++)
            {
                float cx = x0 + c * B * 2f;
                for (int r = 0; r < heights[c]; r++)
                    solids.Add(new Solid { x = cx, y = groundY - B * (r + 1), w = B, h = B, kind = SolidKind.Block });
                AddMoths(cx + B / 2f, groundY - B * heights[c] - 34f, 1, false);
            }
        }

        void Chunk(string type)
        {
            float gy = groundY, d = Mathf.Min(1f, x / lenForRamp);
            switch (type)
            {
                case "pit":
                {
                    Ground(80f); float w = 90f + d * 70f; AddMoths(x + w * 0.2f, gy - 120f, 3, true); x += w; Ground(220f);
                    break;
                }
                case "beetle":
                {
                    Ground(100f); float bx = x; Ground(320f); int n = 1 + (d > 0.4f ? 1 : 0);
                    for (int b = 0; b < n; b++) beetles.Add(new Beetle { x = bx + 90f + b * 110f, y = gy, vx = -40f });
                    AddMoths(bx + 60f, gy - 110f, 3, false);
                    break;
                }
                case "thorn":
                {
                    Ground(120f); thorns.Add(new Thorn { x = x + 30f, w = 40f + Rnd() * 30f, y = gy }); AddMoths(x + 20f, gy - 120f, 3, true); Ground(240f);
                    break;
                }
                case "log":
                {
                    Ground(110f);
                    solids.Add(new Solid { x = x + 40f, y = gy - 30f, w = 70f + Rnd() * 30f, h = 30f, kind = SolidKind.Log });
                    solids.Add(new Solid { x = x + 220f, y = gy - 42f, w = 46f, h = 42f, kind = SolidKind.Rock });
                    AddMoths(x + 40f, gy - 80f, 3, false); Ground(340f);
                    break;
                }
                case "pyramid":
                {
                    Ground(80f); float px0 = x; Ground(640f); Pyramid(px0 + 40f);
                    break;
                }
                case "step":
                {
                    Ground(80f); solids.Add(new Solid { x = x, y = gy - 55f, w = 200f, h = screenHeight, kind = SolidKind.Ledge });
                    AddMoths(x + 30f, gy - 110f, 4, true); x += 200f; Ground(200f);
                    break;
                }
                case "float":
                {
                    Ground(80f); float pw = 300f + d * 60f; oneWays.Add(new OneWay { x = x + pw * 0.35f, y = gy - 80f, w = 90f });
                    AddMoths(x + pw * 0.35f + 10f, gy - 120f, 3, false); x += pw; Ground(220f);
                    break;
                }
                case "vine":
                {
                    Ground(140f); const float wh = 200f;
                    solids.Add(new Solid { x = x, y = gy - wh, w = 260f, h = screenHeight, kind = SolidKind.Wall });
                    vines.Add(new Vine { x = x, y0 = gy - wh, y1 = gy });
                    AddMoths(x + 40f, gy - wh - 40f, 4, false);
                    if (Rnd() < 0.5f) beetles.Add(new Beetle { x = x + 200f, y = gy - wh, vx = -30f, minX = x + 10f, maxX = x + 250f });
                    x += 260f; Ground(60f); x += 110f; Ground(220f);
                    break;
                }
                case "crates":
                {
                    Ground(60f); float cx = x + 60f;
                    for (int c = 0; c < 3; c++) solids.Add(new Solid { x = cx + c * 42f, y = gy - 125f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    solids.Add(new Solid { x = cx + 160f, y = gy - 32f, w = 40f, h = 32f, kind = SolidKind.Rock });
                    Ground(320f);
                    break;
                }
                case "mover":
                {
                    Ground(80f); const float mw = 340f;
                    movers.Add(new Mover { x = x + 40f, y = gy - 60f, w = 84f, ax = x + 40f, range = mw - 170f, speed = 0.9f, phase = 0f });
                    AddMoths(x + mw * 0.4f, gy - 110f, 3, false); x += mw; Ground(220f);
                    break;
                }
                default:
                    if (!WorldOneChunk(type) && !BogChunk(type) && !OwletChunk(type) && !FireChunk(type) && !DunesChunk(type) && !MinesChunk(type) && !MagmaChunk(type) && !LairChunk(type)) skipped.Add(type);
                    break;
            }
        }

        // ---------------------------------------------------------------- World 1 chunks (index8.html w1Chunk + gBuild)

        void FrogAt(float fx, float fy, float cool) => frogs.Add(new Frog { x = fx, y = fy, baseY = fy, homeX = fx, cool = cool });
        void SkimAt(float sx, float sy, float trig) => skimmers.Add(new Skimmer { x = sx, y = sy, hy = sy, trig = trig, ph = Rnd() * 6f });
        void Lily(float lx, float gy) => movers.Add(new Mover { kind = MoverKind.Lily, x = lx, y = gy + 4f, baseY = gy + 4f, w = 62f, phase = Rnd() * 6f, ax = lx });
        void Branches(float baseY, (float gap, float w, float dy, string who)[] plan)
        {
            foreach (var b in plan)
            {
                x += b.gap; float by = baseY + b.dy;
                Branch(x, by, b.w);
                AddMoths(x + 20f, by - 40f, Mathf.Max(2, Mathf.RoundToInt(b.w / 60f)), false, 40f);
                if (b.who == "frog") FrogAt(x + b.w / 2f, by, 1f);
                else if (b.who == "beetle") Beetle(x + b.w - 40f, by, x + 20f, x + b.w - 20f);
                else if (b.who == "skim") SkimAt(x + b.w + 120f, by - 24f, x - 200f);
                else if (b.who == "wasp") WaspAt(x + b.w / 2f, by - 110f);
                x += b.w;
            }
        }
        void Beetle(float bx, float by, float a = float.NaN, float b = float.NaN) => beetles.Add(new Beetle { x = bx, y = by, vx = -35f, minX = a, maxX = b });
        void WaspAt(float wx, float wy) => wasps.Add(new Wasp { x = wx, y = wy, hx = wx, hy = wy, ph = Rnd() * 6f });
        void Moon(float mx, float my, float w, int g) { var o = new OneWay { x = mx, y = my, w = w }; oneWays.Add(o); moons.Add(new MoonPlat { o = o, y0 = my, g = g, a = 1f }); }
        void WispAt(float wx, float wy) => wisps.Add(new Wisp { x = wx, y = wy, hx = wx, hy = wy, ph = Rnd() * 6f });
        void Stalac(float sx, float sy) => stalacs.Add(new Stalactite { x = sx, y = sy, y0 = sy });
        void Branch(float bx, float by, float w) => solids.Add(new Solid { x = bx, y = by, w = w, h = 22f, kind = SolidKind.Branch });

        bool WorldOneChunk(string type)
        {
            float gy = groundY, x0, d = Mathf.Min(1f, x / lenForRamp);
            switch (type)
            {
                // ---------- Mossy Trail ----------
                case "lonebeetle": Ground(520f); Beetle(x - 220f, gy); AddMoths(x - 440f, gy - 60f, 4, false); return true;
                case "bricks":
                    Ground(80f); x0 = x; Ground(520f);
                    for (int k = 0; k < 5; k++) solids.Add(new Solid { x = x0 + 100f + k * 42f, y = gy - 125f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    solids.Add(new Solid { x = x0 + 184f, y = gy - 250f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    Beetle(x0 + 400f, gy);
                    return true;
                case "stumps":
                {
                    Ground(100f); x0 = x; Ground(900f);
                    float[,] p = { { 150f, 52f }, { 400f, 84f }, { 660f, 120f } };
                    for (int i = 0; i < 3; i++)
                    {
                        solids.Add(new Solid { x = x0 + p[i, 0], y = gy - p[i, 1], w = 58f, h = p[i, 1], kind = SolidKind.Stump });
                        AddMoths(x0 + p[i, 0] + 6f, gy - p[i, 1] - 46f, 2, false, 40f);
                        if (i < 2) Beetle(x0 + p[i, 0] + 150f, gy, x0 + p[i, 0] + 70f, x0 + p[i, 0] + 230f);
                    }
                    return true;
                }
                case "greattree":
                {
                    Ground(180f); x0 = x; const float TH = 520f;
                    solids.Add(new Solid { x = x0, y = gy - TH, w = 170f, h = screenHeight + TH, kind = SolidKind.Trunk });
                    vines.Add(new Vine { x = x0, y0 = gy - TH, y1 = gy });
                    for (int k = 1; k < 6; k++) AddMoths(x0 - 24f, gy - k * 90f, 1, false);
                    AddMoths(x0 + 30f, gy - TH - 40f, 3, false, 40f);
                    treeTop = gy - TH; x = x0 + 170f;
                    return true;
                }
                case "canopy":
                {
                    float ty = TreeTop;
                    var plan = new (float gap, float w, float dy, string who)[] { (110f, 200f, 0f, "beetle"), (120f, 150f, -50f, ""), (100f, 220f, -10f, "wasp"), (150f, 90f, -70f, ""), (120f, 240f, 0f, "beetle") };
                    foreach (var b in plan)
                    {
                        x += b.gap; float by = ty + b.dy;
                        Branch(x, by, b.w);
                        AddMoths(x + 20f, by - 40f, Mathf.Max(2, Mathf.RoundToInt(b.w / 60f)), false, 40f);
                        if (b.who == "beetle") Beetle(x + b.w - 40f, by, x + 20f, x + b.w - 20f);
                        else if (b.who == "wasp") WaspAt(x + b.w / 2f, by - 110f);
                        x += b.w;
                    }
                    return true;
                }
                case "perchgap":
                {
                    float ty2 = TreeTop;
                    Branch(x, ty2, 160f); perches.Add(new Perch { x = x + 110f, y = ty2 - 34f });
                    x += 160f; x0 = x; x += 640f;
                    WaspAt(x0 + 220f, ty2 - 120f); WaspAt(x0 + 430f, ty2 - 40f);
                    AddMoths(x0 + 60f, ty2 - 160f, 8, true, 70f);
                    Branch(x, ty2 - 60f, 220f); x += 220f;
                    return true;
                }
                case "canopyswing":
                {
                    float ty3 = TreeTop - 60f;
                    spiders.Add(new Spider { x = x - 60f, y = ty3 - 46f });
                    x0 = x;
                    anchors.Add(new Anchor { x = x0 + 170f, y = ty3 - 170f });
                    anchors.Add(new Anchor { x = x0 + 400f, y = ty3 - 150f });
                    AddMoths(x0 + 60f, ty3 - 60f, 6, true, 60f);
                    x += 560f; Branch(x, ty3 + 70f, 200f); x += 200f;
                    return true;
                }
                case "treedown":
                {
                    float ty4 = TreeTop + 10f;
                    solids.Add(new Solid { x = x, y = ty4, w = 150f, h = screenHeight + 600f, kind = SolidKind.Trunk });
                    x += 150f; Ground(160f); AddMoths(x - 120f, gy - 60f, 3, false);
                    return true;
                }
                case "boulder":
                {
                    Ground(160f); x0 = x;
                    solids.Add(new Solid { x = x0, y = gy - 118f, w = 270f, h = screenHeight, kind = SolidKind.Ledge });
                    x = x0 + 270f; Ground(700f);
                    var bl = new Solid { x = x0 + 150f, y = gy - 118f - 46f, w = 46f, h = 46f, kind = SolidKind.Boulder };
                    var gate = new Solid { x = x0 + 520f, y = gy - 480f, w = 44f, h = 480f, kind = SolidKind.Gate };
                    solids.Add(bl); solids.Add(gate);
                    puzzles.Add(new BoulderPuzzle { boulder = bl, gate = gate, plateX0 = x0 + 272f, plateX1 = x0 + 392f, startX = bl.x, startY = bl.y, gateY0 = gate.y });
                    AddMoths(x0 + 40f, gy - 170f, 3, false); AddMoths(x0 + 600f, gy - 60f, 4, false);
                    return true;
                }
                case "staircase":
                    Ground(120f); x0 = x; Ground(560f);
                    for (int k = 0; k < 8; k++)
                        for (int r = 0; r <= k; r++) solids.Add(new Solid { x = x0 + 40f + k * 40f, y = gy - 40f * (r + 1), w = 40f, h = 40f, kind = SolidKind.Block });
                    AddMoths(x0 + 60f, gy - 380f, 4, false, 40f);
                    return true;
                // ---------- Frog Bog (W1_SEQ.e3; most are the HTML bog chunks in gBuild) ----------
                case "lily":
                {
                    Ground(80f); float lw = 300f + d * 80f; const int np = 3;
                    for (int k = 0; k < np; k++) Lily(x + 30f + k * (lw - 60f) / np, gy);
                    AddMoths(x + 40f, gy - 70f, 4, true, (lw - 60f) / 4f); x += lw; Ground(200f);
                    return true;
                }
                case "lilyFrog":
                    Ground(80f);
                    for (int k = 0; k < 4; k++) Lily(x + 30f + k * 120f, gy);
                    FrogAt(x + 30f + 2 * 120f + 31f, gy + 4f, 0.8f);
                    AddMoths(x + 50f, gy - 80f, 5, true, 110f); x += 520f; Ground(220f);
                    return true;
                case "frog":
                {
                    Ground(120f); float fx0 = x; Ground(340f); int nf = 1 + (d > 0.45f ? 1 : 0);
                    for (int k = 0; k < nf; k++) FrogAt(fx0 + 120f + k * 130f, gy, 0.6f + k * 0.7f);
                    AddMoths(fx0 + 80f, gy - 130f, 3, true);
                    return true;
                }
                case "frogs3":
                {
                    Ground(120f); float f3 = x; Ground(520f);
                    for (int k = 0; k < 3; k++) FrogAt(f3 + 110f + k * 140f, gy, 0.4f + k * 0.5f);
                    AddMoths(f3 + 80f, gy - 140f, 5, true, 70f);
                    return true;
                }
                case "skim":
                case "skim2":
                {
                    float sl = type == "skim2" ? 720f : 560f; Ground(sl); int ns = type == "skim2" ? 2 : 1;
                    for (int k = 0; k < ns; k++) SkimAt(x - 60f - k * 170f, gy - 24f, x - 60f - 430f);
                    AddMoths(x - sl + 80f, gy - 120f, 4, true);
                    return true;
                }
                case "sinkLong":
                    Ground(80f);
                    for (int k = 0; k < 4; k++) movers.Add(new Mover { kind = MoverKind.Sink, x = x + 40f + k * 125f, y = gy - 10f, baseY = gy - 10f, w = 76f, ax = x + 40f + k * 125f });
                    AddMoths(x + 60f, gy - 60f, 6, false, 80f); x += 560f; Ground(220f);
                    return true;
                case "spider1":
                case "spider2":
                case "spider3":
                {
                    Ground(140f); spiders.Add(new Spider { x = x - 70f, y = gy - 46f }); Ground(60f);
                    float spw = type == "spider1" ? 380f : type == "spider2" ? 540f : 760f;
                    float[] spa = type == "spider1" ? new[] { 0.5f } : type == "spider2" ? new[] { 0.3f, 0.7f } : new[] { 0.2f, 0.5f, 0.8f };
                    float[] spy = type == "spider3" ? new[] { 250f, 215f, 250f } : new[] { 250f, 250f };
                    for (int k = 0; k < spa.Length; k++) anchors.Add(new Anchor { x = x + spw * spa[k], y = gy - spy[k] });
                    AddMoths(x + spw * 0.15f, gy - 150f, Mathf.RoundToInt(spw / 60f), true, 50f); x += spw; Ground(260f);
                    return true;
                }
                case "tree":
                {
                    // Climb a giant tree, then run across the branches high above the swamp.
                    float TH = Mathf.Max(170f, Mathf.Min(270f, gy - 190f)), ty0 = gy - TH;
                    Ground(160f);
                    solids.Add(new Solid { x = x, y = ty0, w = 130f, h = screenHeight, kind = SolidKind.Trunk });
                    vines.Add(new Vine { x = x, y0 = ty0, y1 = gy });
                    AddMoths(x - 20f, gy - 90f, 3, false, 0.1f); AddMoths(x + 30f, ty0 - 40f, 3, false); x += 130f;
                    Branches(ty0, new[] { (100f, 200f, 0f, "frog"), (105f, 150f, -40f, ""), (110f, 230f, 10f, "beetle"), (95f, 140f, -30f, ""), (115f, 260f, 0f, "skim"), (100f, 170f, 30f, ""), (95f, 200f, -10f, "frog") });
                    Ground(220f);
                    return true;
                }
                case "chute":
                {
                    // Nyx carries Flex up the chute past the wasps to the high branches (DKC2 Parrot Chute Panic).
                    Ground(160f); perches.Add(new Perch { x = x - 70f, y = gy - 40f }); x0 = x; x += 520f;
                    WaspAt(x0 + 170f, gy - 260f); WaspAt(x0 + 330f, gy - 420f);
                    AddMoths(x0 + 80f, gy - 160f, 10, false, 40f);
                    for (int k = 0; k < 6; k++) AddMoths(x0 + 260f, gy - 140f - k * 70f, 1, false);
                    bogHigh = gy - 540f; Branch(x, gy - 540f, 220f); x += 220f;
                    return true;
                }
                case "highbranches":
                {
                    float hy = float.IsNaN(bogHigh) ? gy - 540f : bogHigh;
                    Branches(hy, new[] { (120f, 140f, 20f, "frog"), (140f, 120f, -30f, ""), (110f, 180f, 10f, "skim") });
                    solids.Add(new Solid { x = x, y = hy, w = 110f, h = screenHeight + 600f, kind = SolidKind.Trunk }); x += 110f; Ground(200f);
                    return true;
                }
                case "crateBridge":
                    Ground(80f);
                    for (int k = 0; k < 4; k++) solids.Add(new Solid { x = x + 40f + k * 95f, y = gy - 30f - (k % 2) * 30f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    AddMoths(x + 40f, gy - 130f, 6, true, 60f); x += 420f; Ground(240f);
                    return true;
                // ---------- Crab Cove (W1_SEQ.e9) ----------
                case "crab":
                {
                    Ground(100f); float cx1 = x; Ground(330f); int nc = 1 + (d > 0.4f ? 1 : 0);
                    for (int k = 0; k < nc; k++) beetles.Add(new Beetle { x = cx1 + 90f + k * 120f, y = gy, vx = k % 2 == 1 ? 60f : -60f, minX = cx1 + 40f, maxX = cx1 + 300f, crab = true });
                    AddMoths(cx1 + 60f, gy - 110f, 3, true);
                    return true;
                }
                case "coconut":
                    Ground(500f); cocoTrees.Add(new CocoTree { x = x - 120f, y = gy, n = 2 + (d > 0.5f ? 1 : 0) });
                    AddMoths(x - 420f, gy - 60f, 4, false);
                    return true;
                case "wave":
                    Ground(560f); waves.Add(new Wave { x = x - 40f, y = gy });
                    AddMoths(x - 460f, gy - 140f, 4, true);
                    return true;
                case "cliffs":
                {
                    Ground(100f);
                    var t = new (float h, float w, bool crab)[] { (90f, 200f, false), (180f, 190f, true), (270f, 170f, false), (380f, 220f, true), (470f, 200f, false) };
                    for (int i = 0; i < t.Length; i++)
                    {
                        float ly = gy - t[i].h;
                        solids.Add(new Solid { x = x, y = ly, w = t[i].w, h = screenHeight + 500f, kind = SolidKind.Ledge });
                        AddMoths(x + 30f, ly - 50f, 3, false, 40f);
                        if (t[i].crab) beetles.Add(new Beetle { x = x + t[i].w / 2f, y = ly, vx = 50f, minX = x + 20f, maxX = x + t[i].w - 20f, crab = true });
                        if (i == 3) vines.Add(new Vine { x = x, y0 = ly, y1 = gy - 270f });
                        x += t[i].w;
                    }
                    cliffTop = gy - 470f;
                    return true;
                }
                case "clifftop":
                {
                    float ct = CliffTop;
                    solids.Add(new Solid { x = x, y = ct, w = 520f, h = screenHeight + 600f, kind = SolidKind.Ledge });
                    cocoTrees.Add(new CocoTree { x = x + 260f, y = ct, n = 2 });
                    WaspAt(x + 380f, ct - 150f); AddMoths(x + 40f, ct - 60f, 6, false, 60f); x += 520f;
                    return true;
                }
                case "perchcanyon":
                {
                    float ct2 = CliffTop;
                    perches.Add(new Perch { x = x - 60f, y = ct2 - 34f }); x0 = x; x += 700f;
                    WaspAt(x0 + 250f, ct2 - 80f); WaspAt(x0 + 470f, ct2 - 190f); AddMoths(x0 + 80f, ct2 - 120f, 9, true, 66f);
                    solids.Add(new Solid { x = x, y = ct2 + 40f, w = 300f, h = screenHeight + 600f, kind = SolidKind.Ledge });
                    spiders.Add(new Spider { x = x + 240f, y = ct2 - 6f }); x += 300f;
                    return true;
                }
                case "cliffdown":
                {
                    float ct3 = CliffTop + 40f; x0 = x;
                    anchors.Add(new Anchor { x = x0 + 160f, y = ct3 - 150f }); anchors.Add(new Anchor { x = x0 + 380f, y = ct3 - 60f }); x += 470f;
                    foreach (var (h, w) in new[] { (300f, 160f), (190f, 160f), (90f, 180f) })
                    {
                        solids.Add(new Solid { x = x, y = gy - h, w = w, h = screenHeight + 400f, kind = SolidKind.Ledge });
                        AddMoths(x + 30f, gy - h - 50f, 2, false, 50f); x += w;
                    }
                    Ground(200f);
                    return true;
                }
                // ---------- Glowshroom Caves (W1_SEQ.e13) ----------
                case "stalac":
                {
                    Ground(420f); int n3 = 2 + (d > 0.5f ? 1 : 0);
                    for (int k = 0; k < n3; k++) Stalac(x - 360f + k * 110f + Rnd() * 30f, gy - 330f);
                    AddMoths(x - 380f, gy - 50f, 5, false, 60f);
                    return true;
                }
                case "mush":
                    Ground(80f); mushes.Add(new Mush { x = x + 30f, w = 40f, y = gy }); Ground(160f);
                    solids.Add(new Solid { x = x, y = gy - 150f, w = 260f, h = screenHeight, kind = SolidKind.Ledge });
                    AddMoths(x + 40f, gy - 190f, 4, false); x += 260f; Ground(180f);
                    return true;
                case "shroomclimb":
                {
                    Ground(90f); x0 = x; mushes.Add(new Mush { x = x0 + 10f, w = 40f, y = gy });
                    foreach (var (dx, h, w, m) in new[] { (100f, 200f, 200f, true), (320f, 400f, 200f, true), (540f, 600f, 280f, false) })
                    {
                        solids.Add(new Solid { x = x0 + dx, y = gy - h, w = w, h = screenHeight + 700f, kind = SolidKind.Ledge });
                        AddMoths(x0 + dx + 30f, gy - h - 50f, 3, false, 40f);
                        if (m) mushes.Add(new Mush { x = x0 + dx + w - 60f, w = 40f, y = gy - h });
                    }
                    WaspAt(x0 + 430f, gy - 520f);
                    solids.Add(new Solid { x = x0 + 700f, y = gy - 600f - 125f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    x = x0 + 820f; Ground(200f);
                    return true;
                }
                case "liftpit":
                case "liftpit2":
                {
                    Ground(100f); x0 = x; float lw = type == "liftpit2" ? 640f : 520f;
                    movers.Add(new Mover { x = x0 + 40f, y = gy - 50f, w = 84f, ax = x0 + 40f, range = lw * 0.55f, speed = 0.8f, phase = 0f, leaf = true });
                    if (type == "liftpit2") movers.Add(new Mover { x = x0 + lw - 200f, y = gy - 130f, w = 84f, ax = x0 + lw * 0.45f, range = lw * 0.4f, speed = 1.1f, phase = 2f, leaf = true });
                    for (int k = 0; k < 3; k++) Stalac(x0 + 120f + k * (lw / 3.2f), gy - 330f);
                    AddMoths(x0 + 60f, gy - 110f, 6, true, lw / 7f); x += lw; Ground(200f);
                    return true;
                }
                case "shroomdoor":
                {
                    Ground(100f); x0 = x; Ground(1000f);
                    var order = new[] { 0, 1, 2, 3 };
                    for (int i = 3; i > 0; i--) { int j = (int)(Rnd() * (i + 1)); if (j > i) j = i; (order[i], order[j]) = (order[j], order[i]); }
                    var door = new Solid { x = x0 + 820f, y = gy - 480f, w = 50f, h = 480f, kind = SolidKind.Gate };
                    solids.Add(door);
                    var pz = new ShroomPuzzle { order = order, gate = door, gateY0 = door.y };
                    for (int k = 0; k < 4; k++) pz.sh.Add(new ShroomPuzzle.Shroom { x = x0 + 90f + k * 180f, y = gy, col = k });
                    shroomPuzzles.Add(pz); AddMoths(x0 + 40f, gy - 250f, 8, true, 90f);
                    return true;
                }
                // ---------- Enchanted Forest (W1_SEQ.e6) ----------
                case "enchgrove":
                    Ground(700f); arches.Add(x - 420f);
                    AddMoths(x - 640f, gy - 60f, 5, false, 50f); AddMoths(x - 300f, gy - 150f, 4, true, 40f);
                    return true;
                case "moonsteps":
                case "moonsteps2":
                {
                    Ground(100f); x0 = x;
                    var L = type == "moonsteps2" ? new[] { (60f, 70f, 0), (210f, 120f, 1), (360f, 80f, 0), (500f, 140f, 1) } : new[] { (70f, 70f, 0), (230f, 100f, 1), (390f, 70f, 0) };
                    foreach (var (dx, h, g) in L) { Moon(x0 + dx, gy - h, 92f, g); AddMoths(x0 + dx + 16f, gy - h - 44f, 2, false, 40f); }
                    x = x0 + (type == "moonsteps2" ? 680f : 560f); Ground(260f);
                    return true;
                }
                case "wisps":
                case "wisps2":
                    Ground(80f); x0 = x; Ground(type == "wisps2" ? 820f : 660f);
                    WispAt(x0 + 300f, gy - 100f); WispAt(x0 + 520f, gy - 170f); if (type == "wisps2") WispAt(x0 + 720f, gy - 110f);
                    AddMoths(x0 + 60f, gy - 60f, 6, false, 90f);
                    return true;
                case "fairyring":
                {
                    Ground(100f); x0 = x; Ground(1120f);
                    solids.Add(new Solid { x = x0 + 360f, y = gy - 100f, w = 84f, h = 100f, kind = SolidKind.Stump });
                    solids.Add(new Solid { x = x0 + 560f, y = gy - 110f, w = 64f, h = 110f, kind = SolidKind.Stump });
                    solids.Add(new Solid { x = x0 + 660f, y = gy - 210f, w = 170f, h = screenHeight + 400f, kind = SolidKind.Ledge });
                    var gate = new Solid { x = x0 + 960f, y = gy - 480f, w = 44f, h = 480f, kind = SolidKind.Gate };
                    solids.Add(gate);
                    var fr = new FairyRings { gate = gate, gateY0 = gate.y };
                    fr.rx[0] = x0 + 150f; fr.ry[0] = gy; fr.rx[1] = x0 + 402f; fr.ry[1] = gy - 100f; fr.rx[2] = x0 + 745f; fr.ry[2] = gy - 210f;
                    fairyRings.Add(fr);
                    AddMoths(x0 + 150f, gy - 150f, 3, true, 40f); AddMoths(x0 + 690f, gy - 260f, 3, false, 40f);
                    return true;
                }
                case "moonclimb":
                {
                    Ground(140f); x0 = x;
                    foreach (var (dx, h, g) in new[] { (20f, 100f, 0), (160f, 190f, 1), (30f, 280f, 0), (170f, 370f, 1) }) { Moon(x0 + dx, gy - h, 100f, g); AddMoths(x0 + dx + 20f, gy - h - 44f, 2, false, 40f); }
                    solids.Add(new Solid { x = x0 + 300f, y = gy - 440f, w = 340f, h = screenHeight + 500f, kind = SolidKind.Ledge });
                    solids.Add(new Solid { x = x0 + 460f, y = gy - 440f - 125f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    AddMoths(x0 + 330f, gy - 490f, 6, false, 40f); WispAt(x0 + 560f, gy - 560f);
                    x = x0 + 640f; Ground(320f);
                    return true;
                }
                // ---------- shared chunks (gBuild) ----------
                case "wasp":
                    Ground(400f); WaspAt(x - 200f, gy - 170f); if (d > 0.4f) WaspAt(x - 60f, gy - 210f);
                    AddMoths(x - 300f, gy - 60f, 4, false);
                    return true;
                case "acorn":
                    Ground(420f); acornTrees.Add(new AcornTree { x = x - 260f }); acornTrees.Add(new AcornTree { x = x - 120f });
                    AddMoths(x - 330f, gy - 50f, 5, false, 40f);
                    return true;
            }
            return false;
        }

        /// <summary>Unbroken crates count as solid, like gAllSolids().</summary>
        public bool IsSolid(Solid s) => !((s.kind == SolidKind.Crate || s.kind == SolidKind.BreakRock) && s.broken);
    }
}
