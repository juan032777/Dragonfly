using System.Collections.Generic;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>A column of rising heat (index8.html G.fz k:'updraft') that carries Flex up to <see cref="top"/>.</summary>
    public class Updraft { public float x0, x1, top, act; }

    /// <summary>
    /// The rising-lava climb (k:'rlava'): once Flex is on the first slab the lava comes up at 38 px/s until he is over
    /// the top ledge. <see cref="left"/> is how far back it floods, so there is no dry spot to wait it out.
    /// </summary>
    public class RisingLava
    {
        public const float Speed = 38f, Drain = 120f;
        public float left, x0, x1, y, floor, top, startX;
        public bool on;
        public readonly List<Solid> slabs = new List<Solid>();
        public Solid ledge;
    }

    public partial class OnFootMap
    {
        /// <summary>Magma Falls (f13): a red gorge with lava pouring down its walls.</summary>
        public bool magma;
        public readonly List<Updraft> updrafts = new List<Updraft>();
        public readonly List<RisingLava> risingLavas = new List<RisingLava>();

        Solid MagmaLedge(float lx, float rise, float w)
        {
            var s = new Solid { x = lx, y = groundY - rise, w = w, h = screenHeight + 600f, kind = SolidKind.Ledge };
            solids.Add(s); return s;
        }

        /// <summary>The Magma Falls chunks (fireChunk + w2Chunk in index8.html).</summary>
        bool MagmaChunk(string type)
        {
            float gy = groundY, x0;
            switch (type)
            {
                case "lavafall":
                case "lavafall2":
                    Ground(540f);
                    fireZones.Add(new FireZone { kind = FireZone.Kind.Fall, x = x - 330f, ph = Rnd() * 2f });
                    if (type == "lavafall2") fireZones.Add(new FireZone { kind = FireZone.Kind.Fall, x = x - 150f, ph = 1.4f });
                    AddMoths(x - 460f, gy - 50f, 4, false, 50f); return true;
                case "updraft":
                    // Jump into the heat over the lava and ride it up to the ledge.
                    Ground(120f); x0 = x;
                    updrafts.Add(new Updraft { x0 = x0 + 90f, x1 = x0 + 300f, top = gy - 470f });
                    MagmaLedge(x0 + 360f, 330f, 220f);
                    for (int k = 0; k < 9; k++) AddMoths(x0 + 195f, gy - 80f - k * 40f, 1, false);
                    x = x0 + 580f; Ground(260f); return true;
                case "updraft2":
                    // Two updrafts with a stepping ledge between them and a spark drifting over it.
                    Ground(120f); x0 = x;
                    updrafts.Add(new Updraft { x0 = x0 + 60f, x1 = x0 + 240f, top = gy - 420f });
                    MagmaLedge(x0 + 280f, 260f, 150f);
                    updrafts.Add(new Updraft { x0 = x0 + 470f, x1 = x0 + 650f, top = gy - 520f });
                    MagmaLedge(x0 + 700f, 380f, 200f);
                    fireFoes.Add(new FireFoe { kind = FireFoe.Kind.Spark, hx = x0 + 350f, x = x0 + 350f, hy = gy - 400f, y = gy - 400f });
                    AddMoths(x0 + 500f, gy - 460f, 4, false, 40f);
                    x = x0 + 900f; Ground(260f); return true;
                case "risinglava":
                {
                    Ground(120f); x0 = x; Ground(520f);
                    var z = new RisingLava { left = x0 - 900f, x0 = x0 - 10f, x1 = x0 + 520f, y = gy + 30f, floor = gy + 30f, top = gy - 500f, startX = x0 - 60f };   // just before the climb (the HTML drops him under the first slab)
                    foreach (var (dx, h, w) in new[] { (20f, 90f, 170f), (270f, 180f, 150f), (40f, 270f, 150f), (290f, 360f, 150f), (60f, 450f, 150f), (310f, 540f, 150f) })
                    {
                        var s = new Solid { x = x0 + dx, y = gy - h, w = w, h = 20f, kind = SolidKind.Slab };
                        solids.Add(s); z.slabs.Add(s);
                        AddMoths(x0 + dx + 30f, gy - h - 46f, 2, false, 50f);
                    }
                    z.ledge = MagmaLedge(x0 + 520f, 560f, 320f);
                    risingLavas.Add(z);
                    AddMoths(x0 + 560f, gy - 610f, 5, false, 50f);
                    x = x0 + 840f; Ground(240f); return true;
                }
            }
            return false;
        }
    }
}
