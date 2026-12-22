using System.Collections.Generic;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>A patch of quicksand on the ground (index8.html G.dunes.sand).</summary>
    public class SandPit { public float x0, x1; }
    /// <summary>A stretch where sandstorm gusts blow on a 4.2 s cycle (G.dunes.storms).</summary>
    public class Sandstorm { public float x0, x1, ph; public bool warned, blow, warn; }

    public partial class OnFootMap
    {
        /// <summary>Scorched Dunes (f2): sand, ruins and a hot sky.</summary>
        public bool dunesLook;
        public readonly List<SandPit> sandPits = new List<SandPit>();
        public readonly List<Sandstorm> storms = new List<Sandstorm>();
        /// <summary>Ruined columns (they also shield Flex from the sandstorm).</summary>
        public readonly HashSet<Solid> pillars = new HashSet<Solid>();
        public readonly List<float> sphinxes = new List<float>();

        Solid Column(float cx, float h, float w)
        {
            var s = new Solid { x = cx, y = groundY - h, w = w, h = screenHeight + 400f, kind = SolidKind.Ledge };
            solids.Add(s); pillars.Add(s); return s;
        }

        /// <summary>The Scorched Dunes chunks (dunesChunk in index8.html).</summary>
        bool DunesChunk(string type)
        {
            float gy = groundY, x0;
            switch (type)
            {
                case "dunestart":
                    Ground(700f); sphinxes.Add(x - 380f); AddMoths(x - 640f, gy - 60f, 5, false, 50f); return true;
                case "quicksand":
                case "quicksand2":
                {
                    Ground(100f); x0 = x; float qw = type == "quicksand2" ? 520f : 380f; Ground(qw);
                    sandPits.Add(new SandPit { x0 = x0, x1 = x0 + qw });
                    if (type == "quicksand2") Column(x0 + qw / 2f - 35f, 90f, 70f);
                    AddMoths(x0 + 30f, gy - 120f, 5, true, (qw - 60f) / 5f); Ground(200f); return true;
                }
                case "pillars":
                case "pillars2":
                {
                    // Columns to hop across; the gaps between them drop away.
                    Ground(100f); x0 = x;
                    var P = type == "pillars2" ? new[] { (0f, 90f), (150f, 180f), (300f, 270f), (450f, 360f), (630f, 240f), (790f, 120f) }
                                               : new[] { (0f, 80f), (150f, 160f), (300f, 240f), (470f, 150f) };
                    var top = P[0];
                    foreach (var p in P) { Column(x0 + p.Item1, p.Item2, 76f); AddMoths(x0 + p.Item1 + 14f, gy - p.Item2 - 46f, 2, false, 40f); if (p.Item2 > top.Item2) top = p; }
                    solids.Add(new Solid { x = x0 + top.Item1 + 18f, y = gy - top.Item2 - 125f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    x = x0 + P[P.Length - 1].Item1 + 76f; Ground(240f); return true;
                }
                case "sandstorm":
                case "sandstorm2":
                {
                    Ground(100f); x0 = x; float sw = type == "sandstorm2" ? 1000f : 760f; Ground(sw);
                    storms.Add(new Sandstorm { x0 = x0, x1 = x0 + sw, ph = type == "sandstorm2" ? 1.5f : 0f });
                    foreach (var o in type == "sandstorm2" ? new[] { 200f, 480f, 760f } : new[] { 230f, 520f }) Column(x0 + o, 70f, 56f);
                    AddMoths(x0 + 40f, gy - 60f, 8, false, sw / 9f); return true;
                }
            }
            return false;
        }
    }
}
