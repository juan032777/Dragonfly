using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The plan of level 5's stretches on foot, seen from the side (claude/level-5-plan.md). 30 = a metre, heights go UP. The Ancient Forest is written as a line of letters; the bark and the last steps are lists of ledges.
    /// Only the plan: RealmCeibah.cs plays it, RealmCeibahLook.cs draws it.
    /// </summary>
    public class CeibahMap
    {
        // ---------------------------------------------------------------- change these

        /// <summary>. eight metres   A an old trunk to hide behind   R a red root: jump   P pit   B a branch falls here   o a red-eyed owlet with acorns   u d a step up, down   m moths</summary>
        public const string Forest = "..A...A.R..A..P..A.R.m.A..o..A..B..A.P..u..A.o.R.A..B.P..A...d..A.R.o..A.P.B..A..u.P..A.R.B.o..A..P.m.A...";
        /// <summary>The bark: every ledge is (metres from the left, metres up from the one before, how wide). Kinds: 0 firm, 1 breaks a moment after he stands on it, 2 the one she warns him about.</summary>
        public static readonly (float x, float up, float w, int kind)[] Bark =
        {
            (3f, 3.4f, 4f, 0), (9f, 3.6f, 4f, 0), (13f, 3.8f, 3.4f, 0), (7.5f, 4.2f, 3.6f, 0), (2f, 3.8f, 3.4f, 1), (7f, 4.0f, 3.2f, 0), (13.5f, 5.6f, 3.4f, 0),      // the big jump to "2"
            (9f, 3.8f, 3f, 1), (4f, 4.0f, 3.2f, 0), (9f, 4.4f, 2.8f, 1), (13f, 4.0f, 3.2f, 0), (5.5f, 6.0f, 3.2f, 0),                                                     // "3"
            (1.5f, 4.0f, 3f, 0), (6.5f, 4.2f, 3.4f, 2), (11.5f, 4.0f, 3f, 0), (7f, 4.4f, 2.6f, 1), (2.5f, 4.2f, 3f, 0), (10.5f, 6.4f, 3.2f, 0),                             // "5"
            (14f, 4.2f, 2.8f, 0), (9.5f, 4.4f, 2.6f, 1), (4.5f, 4.4f, 2.6f, 1), (1f, 4.2f, 3f, 0), (9f, 6.8f, 3.4f, 0),                                                     // "8"
            (13.5f, 4.0f, 3f, 0), (8f, 4.0f, 7f, 0),                                                                                                                          // the drawing, and the bark that opens
        };
        /// <summary>The last steps to the nest, in the storm.</summary>
        public static readonly (float x, float up, float w, int kind)[] Steps =
        {
            (4f, 3.6f, 3.4f, 0), (10f, 4.0f, 3f, 1), (14f, 4.2f, 2.8f, 0), (8f, 4.6f, 2.8f, 1), (2.5f, 4.2f, 2.8f, 0), (7.5f, 4.4f, 2.6f, 1), (13f, 4.4f, 2.8f, 1), (7f, 5.6f, 3f, 0), (1.5f, 4.2f, 2.8f, 1), (6.5f, 4.4f, 2.6f, 1), (12.5f, 4.6f, 2.8f, 0), (6f, 6.0f, 3f, 0), (10f, 4.2f, 8f, 0),
        };
        /// <summary>The ledges beside which 2, 3, 5 and 8 are scratched in, and the drawing.</summary>
        public const int Number2 = 6, Number3 = 11, Number5 = 17, Number8 = 22, Drawing = 24;
        public const float Px = 30f, RootHigh = 1.55f, PitWide = 5.6f, StepUp = 1.7f, WallWide = 17f;

        // ----------------------------------------------------------------

        public class Trunk { public float x, h; public bool b; } public class Ground { public float x0, x1, h; } public class Root { public float x, h; }
        public class Faller { public float x, h, t = -1f; public bool done; } public class Perch { public float x, h; public bool awake; }
        public class Ledge { public OneWay o; public float x, y, w, t = -1f; public int kind, i; public bool gone; }
        /// <summary>A wall to climb: where it begins along the way, its ground, its ledges.</summary>
        public class Wall { public float x, h, top; public readonly List<Ledge> ledges = new List<Ledge>(); }

        public readonly OnFootMap map = new OnFootMap { groundY = 0f, screenHeight = 1e7f, length = 400000f };
        public readonly List<Trunk> trunks = new List<Trunk>(); public readonly List<Ground> grounds = new List<Ground>(); public readonly List<Root> roots = new List<Root>(); public readonly List<Faller> fallers = new List<Faller>(); public readonly List<Perch> perches = new List<Perch>(); public readonly List<Vector2> moths = new List<Vector2>(); public readonly Wall bark = new Wall(), steps = new Wall();
        /// <summary>Where the forest ends, where the little room begins and ends.</summary>
        public float forestEnd, roomX, roomEnd; float at, h, from;

        public CeibahMap()
        {
            from = -12f; at = 4f; Block(-14f, 2f, -40f, 60f); foreach (char c in Forest) Put(c); forestEnd = at * Px; at += 26f; Close(at); Block(at - 2f, 2f, -40f, 80f);
            at += 60f; Climb(bark, Bark); at += 60f; roomX = at * Px; from = at - 9f; h = 0f; at += 9f; roomEnd = at * Px; Close(at); Block(roomX / Px - 10f, 2f, -4f, 20f); Block(at - 1f, 2f, -4f, 20f); at += 60f; Climb(steps, Steps);
        }
        void Block(float x, float w, float y0, float y1) => map.solids.Add(new Solid { x = x * Px, y = -y1 * Px, w = w * Px, h = (y1 - y0) * Px });
        void Close(float to) { if (to <= from) return; map.solids.Add(new Solid { x = from * Px, y = -h * Px, w = (to - from) * Px, h = 40f * Px }); grounds.Add(new Ground { x0 = from * Px, x1 = to * Px, h = h * Px }); from = to; }
        void Climb(Wall w, (float x, float up, float w, int kind)[] plan)
        {
            w.x = at * Px; w.h = 0f; h = 0f; from = at - 1f; Close(at + WallWide + 1f); float y = 0f; foreach (var p in plan) { y += p.up; var l = new Ledge { x = (at + p.x - p.w * 0.5f + 1.5f) * Px, y = y * Px, w = p.w * Px, kind = p.kind, i = w.ledges.Count }; l.o = new OneWay { x = l.x, y = -l.y, w = l.w }; map.oneWays.Add(l.o); w.ledges.Add(l); } w.top = y * Px; Block(at - 2.5f, 1.5f, -4f, y + 40f); Block(at + WallWide + 1f, 1.5f, -4f, y + 40f); at += WallWide + 2f; from = at;
        }
        void Put(char c)
        {
            switch (c)
            {
                case '.': at += 8f; break;
                case 'A': trunks.Add(new Trunk { x = (at + 1.6f) * Px, h = h * Px, b = trunks.Count % 2 == 1 }); at += 3.4f; break;
                case 'R': roots.Add(new Root { x = (at + 1f) * Px, h = h * Px }); map.solids.Add(new Solid { x = (at + 0.4f) * Px, y = -(h + RootHigh) * Px, w = 1.2f * Px, h = RootHigh * Px }); at += 3f; break;
                case 'P': Close(at); moths.Add(new Vector2((at + PitWide * 0.5f) * Px, (h + 3.6f) * Px)); at += PitWide; from = at; break;
                case 'B': fallers.Add(new Faller { x = (at + 1.5f) * Px, h = h * Px }); at += 3f; break;
                case 'o': perches.Add(new Perch { x = (at + 2f) * Px, h = h * Px }); at += 4f; break;
                case 'u': Close(at); h += StepUp; at += 1f; break;
                case 'd': Close(at); h -= StepUp; at += 1f; break;
                case 'm': for (int i = 0; i < 4; i++) moths.Add(new Vector2((at + 1f + i * 1.3f) * Px, (h + 1.2f + 1.1f * Mathf.Sin(i * 1.05f)) * Px)); at += 6f; break;
            }
        }
        public bool Inside(float x, float y) { foreach (var s in map.solids) if (x > s.x && x < s.x + s.w && -y > s.y && -y < s.y + s.h) return true; return false; }
        public float Floor(float x) { float last = 0f; foreach (var g in grounds) { if (x < g.x0) break; last = g.h; } return last; }
        public bool Pit(float x) { foreach (var g in grounds) if (x >= g.x0 && x <= g.x1) return false; return true; }
    }
}
