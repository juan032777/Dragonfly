using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The plan of level 4's woods, seen from the side (claude/level-4-plan.md). Same measures as TrailSideMap: 30 = a metre, heights go UP.
    /// The ride is written as a line of letters, so the rhythm is easy to read and change. Only the plan: RealmWoods.cs plays it, RealmWoodsLook.cs draws it.
    /// . nine metres of way   L log: jump, or dash through   B branch: duck   T wall of thorns: dash (or shoot)   t low thorns: jump   P pit
    /// u / d a step up / down   h high road with moths   S secret: the gold sparks of a dash show the steps   C lantern
    /// b roly beetles   o owlet with an acorn   G Gerald   g gray hand   m shadow moths
    /// </summary>
    public class WoodsMap
    {
        // ---------------------------------------------------------------- the ride: change these

        public static readonly string[] Ride =
        {
            // Learn Nyx's calls: one thing at a time, then two together.
            "...L..B..T..L..L..B..B..T..P..L.B..h.T...C",
            // Roly beetles.
            "..b...L..u..b..B..d..P..b..T..S..L..t..u..B.b..d..T..P..L.B..",
            // Red-eyed owlets and their acorns. Gerald falls off everything.
            "..o...L..o..u..B..o..G..d..P..T..h.L..o..S..t..B..P..T..C",
            // Gray hands out of the ground.
            "..g...L..g..u..P..B..g..G..d..t..g..T..b..P..S..g..L..",
            // Shadow moths: they make Heru's light small.
            "..m...B..m..L..P..T..m..o..u..h.P..B..g..m..d..T..L..b..G...",
        };
        /// <summary>On foot in the middle. 1 2 3: the puzzles (RealmWoodsPuzzles.cs).</summary>
        public const string Foot = "C..L..t..b.LC1..P..o..L..t..C2..b..L..P..o..C3......";
        /// <summary>The chase: gray woods that fall, then the giant branches of the Jungle Canopy. k monkeys, K the one with the banana.</summary>
        public const string ChaseA = "C....L..T..B..L.T..P..B..L..g..T.B..P..L..T..d..B.L..T..P..g..L.B..T..P..L.T..B..L..P..T.g..B..L..P", ChaseB = "C...k..u..B..P..u..k..T..P..u..K..P..B..k..u..P..T.P..u..k..B..P..u..T..k..P..u..B..P..k..u..T..P..u..k..P..u.......";
        /// <summary>Metres along the second puzzle: where the ring is. How high the flowers climb, how high the mushroom throws him.</summary>
        public const float RingAt = 14.5f, FlowerCliff = 13f, SneezeCliff = 14f;
        /// <summary>Metres: how high a step is, a pit's width, how low a branch hangs, how high the wall and the low thorns are.</summary>
        public const float Px = 30f, StepUp = 1.7f, PitWide = 6.2f, BranchLow = 2.15f, WallHigh = 5.4f, LowThorns = 1.35f;

        // ----------------------------------------------------------------

        public enum K { Log, Branch, Thorns, Low, Pit, Step, Beetles, Owlet, Gerald, Hand, Moths, Monkey, Banana }
        /// <summary>x: where it begins, w: how wide, h: the ground there.</summary>
        public class Thing { public K k; public float x, w, h; public Solid s, over; public bool broken, called; public float t, hp = 3f; public int i; }
        /// <summary>src: where Heru's light comes in.</summary>
        public class Puzzle { public int k; public float x, h; public Vector2 src; public OneWay[] steps; }
        public class Ground { public int kind; public float x0, x1, h; public Solid s; }
        public class Lamp { public float x, h; public int i; }
        /// <summary>A hidden way: two steps of light, and up there a chest.</summary>
        public class Secret { public float x, h, on; public OneWay a, b, top; public bool shown, got; public int i; }

        public readonly OnFootMap map = new OnFootMap { groundY = 0f, screenHeight = 1e7f, length = 400000f };
        public readonly List<Thing> things = new List<Thing>(); public readonly List<Ground> grounds = new List<Ground>(); public readonly List<Lamp> lamps = new List<Lamp>(); public readonly List<Secret> secrets = new List<Secret>(); public readonly List<OneWay> boughs = new List<OneWay>(); public readonly List<Vector2> moths = new List<Vector2>(), dens = new List<Vector2>(); public readonly List<float> starts = new List<float>();
        public readonly List<Puzzle> puzzles = new List<Puzzle>(); public int footFrom, chaseFrom; public float last, top; int kind; public float end; float at, h, from;

        public WoodsMap()
        {
            at = 0f; h = 0f; from = -60f; starts.Add(4f); at = 6f; foreach (var line in Ride) { starts.Add(at); foreach (char c in line) Put(c); } at += 30f; end = at * Px; at += 8f; Close(at); at += 34f; from = at; map.solids.Add(new Solid { x = (at - 2f) * Px, y = -60f * Px, w = 2f * Px, h = 90f * Px }); at += 3f; footFrom = lamps.Count + 1; foreach (char c in Foot) Put(c); last = at * Px; Close(at); map.solids.Add(new Solid { x = last - 60f, y = -90f * Px, w = Px, h = 120f * Px }); at += 40f; h += 2f; from = at; kind = 1; chaseFrom = lamps.Count + 1; map.solids.Add(new Solid { x = (at - 2f) * Px, y = -90f * Px, w = 2f * Px, h = 120f * Px }); at += 6f; foreach (char c in ChaseA) Put(c); kind = 2; foreach (char c in ChaseB) Put(c); top = at * Px; at += 12f; Close(at); map.solids.Add(wallL); map.solids.Add(wallR); Stage(false);
        }
        /// <summary>Walls nobody sees: behind the beginning of the ride, or round the clearing of the opening.</summary>
        readonly Solid wallL = new Solid { x = -90f * Px, y = -40f * Px, w = 30f * Px, h = 80f * Px }, wallR = new Solid { y = -40f * Px, h = 80f * Px };
        public void Stage(bool on) { wallL.w = on ? 54f * Px : 88f * Px; wallR.x = on ? -16f * Px : -3f * Px; wallR.w = Px; }
        void Close(float to) { if (to <= from) return; var s = new Solid { x = from * Px, y = -h * Px, w = (to - from) * Px, h = 40f * Px }; map.solids.Add(s); grounds.Add(new Ground { kind = kind, x0 = from * Px, x1 = to * Px, h = h * Px, s = s }); from = to; }
        Thing Add(K k, float w) { var t = new Thing { k = k, x = at * Px, w = w * Px, h = h * Px, i = things.Count }; things.Add(t); return t; }
        void Put(char c)
        {
            switch (c)
            {
                case '.': if (things.Count == 0 || at * Px - things[things.Count - 1].x > 7f * Px) dens.Add(new Vector2((at + 4.5f) * Px, h * Px)); at += 9f; break;
                case 'L': { var t = Add(K.Log, 1.7f); t.s = new Solid { x = t.x, y = -t.h - 1.75f * Px, w = t.w, h = 1.75f * Px }; map.solids.Add(t.s); at += 3f; break; }
                case 'B': { var t = Add(K.Branch, 2.2f); t.s = new Solid { x = t.x, y = -t.h - (BranchLow + 1.3f) * Px, w = t.w, h = 1.3f * Px }; map.solids.Add(t.s); at += 4f; break; }
                case 'T': Add(K.Thorns, 1.7f); at += 3.5f; break;
                case 't': Add(K.Low, 3.0f); at += 5f; break;
                case 'P': Close(at); Add(K.Pit, PitWide); moths.Add(new Vector2((at + PitWide * 0.5f) * Px, (h + 4.6f) * Px)); at += PitWide; from = at; break;
                case 'u': Close(at); Add(K.Step, 0.5f); h += StepUp; at += 1f; break;
                case 'd': Close(at); h -= StepUp; at += 1f; break;
                case 'h': boughs.Add(Way(at - 2f, 13f, h + 3.6f)); for (int i = 0; i < 4; i++) moths.Add(new Vector2((at + 1f + i * 2.6f) * Px, (h + 4.9f) * Px)); break;
                case 'S': { var s = new Secret { x = at * Px, h = h * Px, i = secrets.Count, a = Step_(at + 1f, 3.2f, h + 2.9f), b = Step_(at + 5.5f, 3.2f, h + 5.8f), top = Step_(at + 9.5f, 6f, h + 8.4f) }; secrets.Add(s); at += 15f; break; }
                case 'C': lamps.Add(new Lamp { x = at * Px + 60f, h = h * Px, i = lamps.Count }); at += 8f; break;
                case '1':
                {
                    var p = new Puzzle { k = 1, x = at * Px, h = h * Px, src = new Vector2((at - 3f) * Px, (h + 9f) * Px), steps = new OneWay[3] }; puzzles.Add(p); for (int i = 0; i < 3; i++) p.steps[i] = Step_(at + 17f + 4.3f * i, 2.6f, h + 3.9f + 3.5f * i); at += 32f; Close(at); h += FlowerCliff; break;
                }
                case '2': puzzles.Add(new Puzzle { k = 2, x = at * Px, h = h * Px, src = new Vector2((at - 2f) * Px, (h + 8.5f) * Px) }); at += 22.5f; Close(at); h += SneezeCliff; break;
                case '3': puzzles.Add(new Puzzle { k = 3, x = at * Px, h = h * Px, src = new Vector2((at + 1f) * Px, (h + 9f) * Px) }); at += 38f; break;
                case 'b': Add(K.Beetles, 9f); at += 11f; break;
                case 'o': Add(K.Owlet, 1f); at += 5f; break;
                case 'G': Add(K.Gerald, 1f); at += 5f; break;
                case 'g': Add(K.Hand, 2f); at += 5f; break;
                case 'k': Add(K.Monkey, 1f); at += 4f; break;
                case 'K': Add(K.Banana, 1f); at += 4f; break;
                case 'm': Add(K.Moths, 1f); at += 7f; break;
            }
        }
        OneWay Step_(float x, float w, float y) => new OneWay { x = x * Px, y = -y * Px, w = w * Px }; OneWay Way(float x, float w, float y) { var o = Step_(x, w, y); map.oneWays.Add(o); return o; }
        public bool Inside(float x, float y) { foreach (var s in map.solids) if (x > s.x && x < s.x + s.w && -y > s.y && -y < s.y + s.h) return true; return false; }
        /// <summary>The ground at x; over a pit the ground before it.</summary>
        public float Floor(float x) { float last = 0f; foreach (var g in grounds) { if (x < g.x0) break; last = g.h; } return last; }
        /// <summary>0 the woods, 1 the gray woods that fall, 2 the giant branches.</summary>
        public int Kind(float x) { int k = 0; foreach (var g in grounds) { if (x < g.x0) break; k = g.kind; } return k; }
        public bool Pit(float x) { foreach (var g in grounds) if (x >= g.x0 && x <= g.x1) return false; return true; }
        public void Break(Thing t) { t.broken = true; if (t.s != null) map.solids.Remove(t.s); }
    }
}
