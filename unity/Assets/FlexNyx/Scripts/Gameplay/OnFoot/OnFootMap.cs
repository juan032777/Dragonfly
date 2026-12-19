using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    public enum SolidKind { Ground, Block, Ledge, Wall, Log, Rock, Crate }

    public class Solid
    {
        public float x, y, w, h;
        public SolidKind kind;
        public bool broken; // crates
    }

    public class OneWay { public float x, y, w; }

    /// <summary>Leaf platform that slides back and forth (HTML mover k:'leaf').</summary>
    public class Mover
    {
        public float x, y, w, ax, range, speed, phase, prevX, prevY;
        public void Step(float dt)
        {
            prevX = x; prevY = y;
            phase += dt * speed;
            x = ax + (Mathf.Sin(phase) * 0.5f + 0.5f) * range;
        }
    }

    public class Vine { public float x, y0, y1; }

    public class Beetle { public float x, y, vx, minX = float.NaN, maxX = float.NaN; public bool alive = true; }
    public class Thorn { public float x, y, w; }
    public class Moth { public float x, y; public bool golden, got; }

    /// <summary>
    /// One on-foot level layout in HTML pixels (y down). Built from chunk names the same way
    /// index8.html's gBuild() does, for the chunk types the test level uses.
    /// </summary>
    public class OnFootMap
    {
        public readonly List<Solid> solids = new List<Solid>();
        public readonly List<OneWay> oneWays = new List<OneWay>();
        public readonly List<Mover> movers = new List<Mover>();
        public readonly List<Vine> vines = new List<Vine>();
        public readonly List<Beetle> beetles = new List<Beetle>();
        public readonly List<Thorn> thorns = new List<Thorn>();
        public readonly List<Moth> moths = new List<Moth>();
        public float groundY, goalX, length, screenHeight;
        public readonly List<string> skipped = new List<string>();

        float x;
        System.Random rng;
        float lenForRamp;

        float Rnd() => (float)rng.NextDouble();

        public static OnFootMap Build(IList<string> chunks, OnFootTuning t, bool practicePyramid, int seed = 1)
        {
            var m = new OnFootMap { rng = new System.Random(seed), lenForRamp = t.levelLengthForRamp, screenHeight = t.screenHeight };
            m.groundY = Mathf.Round(t.screenHeight * t.groundFraction);
            m.x = -300f;
            m.Ground(1000f);
            m.AddMoths(-60f, m.groundY - 40f, 4, false);
            if (practicePyramid) m.Pyramid(140f); // HTML adds it when a level has no chunk list
            foreach (var c in chunks) m.Chunk(c);
            m.Ground(200f);
            m.goalX = m.x + 40f;
            m.Ground(700f);
            m.length = m.x;
            return m;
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
                    skipped.Add(type);
                    break;
            }
        }

        /// <summary>Unbroken crates count as solid, like gAllSolids().</summary>
        public bool IsSolid(Solid s) => !(s.kind == SolidKind.Crate && s.broken);
    }
}
