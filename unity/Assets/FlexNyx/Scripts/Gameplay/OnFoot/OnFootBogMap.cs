using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// A bullfrog you can ride (Frog Bog's twist): stand on his back, he crouches, then leaps to his next resting place with
    /// you on board. Left alone for a couple of seconds he hops back to the start, so nobody gets stuck.
    /// </summary>
    public class BigFrog
    {
        public const float ReadyTime = 0.6f, IdleTime = 2.4f;
        public Mover m; public float[] sx, sy, arc;   // resting places (left edge and back height), and how high each leap goes
        public int at, to; public float ready, idle, air, dur;
        public bool Flying => air > 0f;
        public bool Last => at == sx.Length - 1;
        public bool justLeapt, justLanded;
        public void Reset() { at = to = 0; ready = idle = air = 0f; m.x = m.prevX = sx[0]; m.y = m.prevY = m.baseY = sy[0]; m.rider = false; }
        public void Step(float dt)
        {
            justLeapt = justLanded = false;
            m.prevX = m.x; m.prevY = m.y;
            if (Flying)
            {
                air += dt / dur;
                float k = Mathf.Min(1f, air), up = arc[Mathf.Min(at, to)];
                m.x = Mathf.Lerp(sx[at], sx[to], k);
                m.y = Mathf.Lerp(sy[at], sy[to], k) - Mathf.Sin(k * Mathf.PI) * up;
                if (k >= 1f) { at = to; air = 0f; ready = -0.25f; justLanded = true; }
                return;
            }
            if (m.stood)
            {
                idle = 0f;
                if (!Last && (ready += dt) > ReadyTime) Leap(at + 1);
            }
            else
            {
                ready = Mathf.Min(0f, ready);
                if (at > 0 && (idle += dt) > IdleTime) Leap(at - 1);
            }
            m.y = sy[at] + Mathf.Max(0f, ready) / ReadyTime * 12f;   // crouching: the warning before he goes
            m.stood = false;
        }
        void Leap(int target)
        {
            to = target; air = 0.0001f; ready = 0f; justLeapt = true; m.stood = false;
            float dx = Mathf.Abs(sx[to] - sx[at]), dy = Mathf.Abs(sy[to] - sy[at]);
            dur = 0.62f + dx / 900f + dy / 1300f;
            if (idle > 0f) idle = IdleTime * 0.7f;   // on the way home he doesn't dawdle
        }
    }

    /// <summary>A little frog that follows Flex once he has said hello, and jumps on the sinking log when he passes it.</summary>
    public class Froglet { public float x, y, hop, px; public bool following, onLog; public int slot; public float jumpT, jx, jy; }
    /// <summary>The frog log: three little frogs weigh it down, the log sinks, and its rope pulls the reed gate up. Standing on it yourself is not enough.</summary>
    public class FrogLog
    {
        public Mover log; public Solid gate; public float gateY0, topY, open, sat; public bool solved, hinted;
        public readonly List<Froglet> frogs = new List<Froglet>();
        public int On { get { int n = 0; foreach (var f in frogs) if (f.onLog) n++; return n; } }
    }
    /// <summary>The joke: four frogs, very pleased with their log, which is slowly sinking.</summary>
    public class SmugLog { public float x, y, t; public bool started; }
    /// <summary>An invisible block, Mario style: bump it from below and it appears, with something on top.</summary>
    public class HiddenBlock { public float x, y, w = 44f, h = 40f; public int page = -1; public bool found; public Solid solid; }
    public class FootPage { public float x, y; public int index; public bool got; }
    public class Checkpoint { public float x, y; public bool lit; }

    public partial class OnFootMap
    {
        public readonly List<BigFrog> bigFrogs = new List<BigFrog>();
        public readonly List<FrogLog> frogLogs = new List<FrogLog>();
        public readonly List<SmugLog> smugLogs = new List<SmugLog>();
        public readonly List<HiddenBlock> hiddenBlocks = new List<HiddenBlock>();
        public readonly List<FootPage> pages = new List<FootPage>();
        public readonly List<Checkpoint> checkpoints = new List<Checkpoint>();
        /// <summary>Shallow water you can wade through (x, width, depth of the bed below the bank).</summary>
        public readonly List<(float x, float w, float bed)> shallows = new List<(float, float, float)>();
        /// <summary>Where the huge moon stands behind the finale (0 = none).</summary>
        public float moonX;
        /// <summary>Reworked, longer levels get more time on the clock.</summary>
        public float TimeLimit(float normal) => checkpoints.Count > 0 ? 480f : normal;

        void Page(float px, float py, int index) => pages.Add(new FootPage { x = px, y = py, index = index });
        void Sink(float sx, float sy, float w = 76f) => movers.Add(new Mover { kind = MoverKind.Sink, x = sx, y = sy, baseY = sy, w = w, ax = sx });
        void Shallow(float w, float bed = 44f) { shallows.Add((x, w, bed)); Ground(w, groundY + bed); }
        void Toad(float[] sx, float[] back, float[] arc)
        {
            var m = new Mover { kind = MoverKind.Frog, x = sx[0], y = back[0], baseY = back[0], w = 96f, ax = sx[0], prevX = sx[0], prevY = back[0] };
            movers.Add(m);
            bigFrogs.Add(new BigFrog { m = m, sx = sx, sy = back, arc = arc });
        }
        /// <summary>A trail of moths along a leap, so the way he will go can be read in advance.</summary>
        void LeapMoths(float x0, float y0, float x1, float y1, float arc, int n)
        {
            for (int k = 1; k <= n; k++)
            {
                float t = k / (n + 1f);
                moths.Add(new Moth { x = Mathf.Lerp(x0, x1, t) + 48f, y = Mathf.Lerp(y0, y1, t) - Mathf.Sin(t * Mathf.PI) * arc - 40f });
            }
        }

        /// <summary>
        /// Frog Bog, the density pass. Introduce (pads and logs over water you can stand in) → test → checkpoint → twist
        /// (frogs that carry you) → checkpoint → finale (a chain of silk swings past the moon, then up into the treetops).
        /// </summary>
        bool BogChunk(string type)
        {
            float gy = groundY, x0;
            switch (type)
            {
                case "checkpoint":
                    Ground(150f); checkpoints.Add(new Checkpoint { x = x, y = gy }); Ground(170f);
                    return true;

                // ---- introduce: nothing here can hurt
                case "lilysafe":
                    Ground(60f); x0 = x; Shallow(420f);
                    for (int k = 0; k < 3; k++) Lily(x0 + 40f + k * 130f, gy);
                    AddMoths(x0 + 66f, gy - 60f, 3, false, 130f); Ground(200f);
                    return true;
                case "sinksafe":
                    Ground(60f); x0 = x; Shallow(440f);
                    for (int k = 0; k < 3; k++) Sink(x0 + 40f + k * 135f, gy - 8f, 92f);
                    AddMoths(x0 + 80f, gy - 70f, 3, false, 135f); Ground(200f);
                    return true;

                // ---- the joke
                case "smuglog":
                    Ground(120f); x0 = x;
                    smugLogs.Add(new SmugLog { x = x0 + 200f, y = gy - 4f });
                    Lily(x0 + 34f, gy); Lily(x0 + 170f, gy); Lily(x0 + 306f, gy);
                    x += 400f; Ground(220f);
                    return true;

                // ---- low road (pads and frogs) or high road (steps that sink, and a page at the end)
                case "tworoads":
                    Ground(140f); x0 = x;
                    for (int k = 0; k < 6; k++) Lily(x0 + 34f + k * 124f, gy);
                    FrogAt(x0 + 34f + 2 * 124f + 31f, gy + 4f, 0.7f); FrogAt(x0 + 34f + 4 * 124f + 31f, gy + 4f, 1.2f);
                    AddMoths(x0 + 60f, gy - 70f, 6, false, 124f);
                    for (int k = 0; k < 5; k++) Sink(x0 + 30f + k * 128f, gy - 120f - k * 42f, 66f);
                    for (int k = 0; k < 5; k++) moths.Add(new Moth { x = x0 + 63f + k * 128f, y = gy - 165f - k * 42f, golden = k == 4 });
                    Page(x0 + 63f + 5 * 128f, gy - 400f, 2);
                    x += 770f; Ground(220f);
                    return true;

                // ---- up a stair of sinking logs, quickly
                case "sinkclimb":
                    Ground(90f); x0 = x;
                    for (int k = 0; k < 4; k++) Sink(x0 + 34f + k * 118f, gy - 50f - k * 62f, 82f);
                    AddMoths(x0 + 70f, gy - 110f, 1, false); AddMoths(x0 + 188f, gy - 172f, 1, false); AddMoths(x0 + 306f, gy - 234f, 1, false); AddMoths(x0 + 424f, gy - 296f, 1, false);
                    x += 520f;
                    solids.Add(new Solid { x = x, y = gy - 270f, w = 230f, h = screenHeight, kind = SolidKind.Wall });
                    AddMoths(x + 40f, gy - 320f, 4, false); Beetle(x + 170f, gy - 270f, x + 20f, x + 210f);
                    x += 230f; Ground(240f);
                    return true;

                // ---- the puzzle: three little frogs, one log, one gate
                case "frogpuzzle":
                {
                    Ground(160f); x0 = x;
                    var p = new FrogLog();
                    p.frogs.Add(new Froglet { x = x0 + 60f, y = gy }); Ground(420f);
                    solids.Add(new Solid { x = x0 + 190f, y = gy - 70f, w = 80f, h = 70f, kind = SolidKind.Stump });
                    solids.Add(new Solid { x = x0 + 270f, y = gy - 140f, w = 90f, h = 140f, kind = SolidKind.Stump });
                    p.frogs.Add(new Froglet { x = x0 + 315f, y = gy - 140f });
                    float pond = x; Lily(pond + 26f, gy); Lily(pond + 160f, gy); Lily(pond + 294f, gy);
                    p.frogs.Add(new Froglet { x = pond + 191f, y = gy + 4f }); AddMoths(pond + 50f, gy - 90f, 6, true, 55f);
                    x += 390f; Ground(170f);
                    p.topY = gy - 40f;
                    p.log = new Mover { kind = MoverKind.Still, x = x + 34f, y = p.topY, baseY = p.topY, w = 232f, ax = x + 34f, prevX = x + 34f, prevY = p.topY };
                    movers.Add(p.log); x += 300f;
                    float bank = x; Ground(520f);
                    p.gate = new Solid { x = bank + 110f, y = gy - 480f, w = 44f, h = 480f, kind = SolidKind.Gate }; p.gateY0 = p.gate.y;
                    solids.Add(p.gate); frogLogs.Add(p);
                    AddMoths(bank + 220f, gy - 60f, 5, false);
                    return true;
                }

                // ---- the twist: frogs that carry you. First over shallow water...
                case "bigfrog1":
                    Ground(140f); x0 = x; Shallow(470f);
                    Toad(new[] { x0 + 24f, x0 + 330f }, new[] { gy - 34f, gy - 34f }, new[] { 120f });
                    LeapMoths(x0 + 24f, gy - 34f, x0 + 330f, gy - 34f, 120f, 5); Ground(220f);
                    return true;
                // ...then across the wide bog, over a skimmer and under a wasp.
                case "bigfrog2":
                    Ground(140f); x0 = x;
                    Toad(new[] { x0 + 20f, x0 + 350f, x0 + 700f, x0 + 1060f }, new[] { gy - 30f, gy - 30f, gy - 30f, gy - 30f }, new[] { 110f, 170f, 120f });
                    LeapMoths(x0 + 20f, gy - 30f, x0 + 350f, gy - 30f, 110f, 4); LeapMoths(x0 + 350f, gy - 30f, x0 + 700f, gy - 30f, 170f, 5); LeapMoths(x0 + 700f, gy - 30f, x0 + 1060f, gy - 30f, 120f, 4);
                    WaspAt(x0 + 560f, gy - 470f);
                    Lily(x0 + 480f, gy); Lily(x0 + 870f, gy);              // somewhere to land if you fall off early
                    SkimAt(x0 + 1240f, gy - 16f, x0 + 760f);
                    x += 1190f; Ground(240f);
                    return true;

                // ---- an ordinary-looking spot with one golden moth hanging over nothing
                case "hidblock":
                    Ground(520f); hiddenBlocks.Add(new HiddenBlock { x = x - 320f, y = gy - 176f, page = 1 });
                    moths.Add(new Moth { x = x - 298f, y = gy - 110f, golden = true });
                    HopOwlAt(x - 120f, gy, 0.8f);
                    thorns.Add(new Thorn { x = x - 220f, w = 46f, y = gy });
                    return true;

                // ---- everything at once: pads, frogs and a wasp
                case "lilygauntlet":
                    Ground(110f); x0 = x;
                    for (int k = 0; k < 7; k++) if (k != 3) Lily(x0 + 30f + k * 122f, gy); else Sink(x0 + 24f + k * 122f, gy - 26f);
                    FrogAt(x0 + 30f + 2 * 122f + 31f, gy + 4f, 0.5f); FrogAt(x0 + 30f + 5 * 122f + 31f, gy + 4f, 0.9f);
                    BabyOwlAt(x0 + 470f, gy - 250f);
                    AddMoths(x0 + 56f, gy - 75f, 7, true, 122f); x += 880f; Ground(230f);
                    return true;

                // ---- the high branches after the chute, with a page in the leaves above the way
                case "highpage":
                {
                    float hy = float.IsNaN(bogHigh) ? gy - 540f : bogHigh;
                    Branches(hy, new[] { (115f, 190f, 0f, "frog"), (120f, 240f, -20f, "wasp") });
                    solids.Add(new Solid { x = x - 120f, y = hy - 190f, w = 96f, h = 22f, kind = SolidKind.Branch });
                    Page(x - 72f, hy - 270f, 0);
                    return true;
                }

                // ---- finale 1: five silk swings in a row, the moon behind the last ones
                case "swingfinale":
                {
                    Ground(180f); spiders.Add(new Spider { x = x - 80f, y = gy - 46f }); Ground(60f); x0 = x;
                    const float wide = 1230f; float[] hang = { 255f, 235f, 265f, 235f, 255f };
                    for (int k = 0; k < 5; k++) anchors.Add(new Anchor { x = x0 + 130f + k * 238f, y = gy - hang[k] });
                    for (int k = 0; k < 5; k++) AddMoths(x0 + 60f + k * 238f, gy - 60f, 4, false, 46f);
                    BabyOwlAt(x0 + 487f, gy - 400f); BabyOwlAt(x0 + 963f, gy - 400f, 2f);   // two watching from above the swings
                    moonX = x0 + 1000f; x += wide; Ground(230f);
                    return true;
                }
                // ---- finale 2: one enormous leap up into the treetops, and a run along them before the logs drop away
                case "froglaunch":
                {
                    float top = gy - 500f; x0 = x; Ground(200f);
                    Toad(new[] { x0 + 90f, x0 + 330f }, new[] { gy - 62f, top - 58f }, new[] { 150f });
                    LeapMoths(x0 + 90f, gy - 62f, x0 + 330f, top - 58f, 150f, 6);
                    x = x0 + 200f; solids.Add(new Solid { x = x0 + 300f, y = top, w = 300f, h = screenHeight + 600f, kind = SolidKind.Trunk });
                    x = x0 + 600f; bogHigh = top;
                    return true;
                }
                case "treetoprun":
                {
                    float hy = bogHigh;
                    for (int k = 0; k < 4; k++) { Sink(x + 60f + k * 124f, hy + (k % 2) * -34f, 84f); moths.Add(new Moth { x = x + 100f + k * 124f, y = hy - 60f - (k % 2) * 34f }); }
                    x += 540f;
                    Branches(hy, new[] { (70f, 210f, 0f, "frog") });
                    for (int k = 0; k < 5; k++) { Sink(x + 60f + k * 120f, hy - 30f - k * 26f, 78f); moths.Add(new Moth { x = x + 98f + k * 120f, y = hy - 95f - k * 26f, golden = k == 4 }); }
                    WaspAt(x + 330f, hy - 270f); x += 650f;
                    Branches(hy - 130f, new[] { (40f, 260f, 0f, "") });
                    x += 170f; Ground(420f); AddMoths(x - 360f, gy - 60f, 6, false, 44f);
                    return true;
                }
            }
            return false;
        }
    }
}
