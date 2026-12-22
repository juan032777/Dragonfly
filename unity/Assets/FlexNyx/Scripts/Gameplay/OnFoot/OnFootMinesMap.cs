using System.Collections.Generic;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>A minecart (index8.html G.carts): stand by it to hop in; it rolls at 430 px/s to the end of the line.</summary>
    public class Minecart { public float x, y, home, end, px; public bool on, done; }
    /// <summary>Three rune blocks to bump from below before a 5.5 s timer runs out; then the mine door opens.</summary>
    public class RunePuzzle
    {
        public class Rune { public float x, y, bump; public bool lit; public Solid block; }
        public readonly List<Rune> runes = new List<Rune>();
        public Solid door; public float doorY0, timer, open; public bool solved, hinted;
        public const float Limit = 5.5f;
    }
    /// <summary>A stretch where embers fall from the mine roof onto Flex (G.fz k:'embers').</summary>
    public class EmberFall
    {
        public class Ember { public float x, y, vx; }
        public float x0, x1, t;
        public readonly List<Ember> list = new List<Ember>();
    }

    public partial class OnFootMap
    {
        /// <summary>Ember Mines (f11): dark mine shafts, timber and lanterns.</summary>
        public bool mines;
        public readonly List<Minecart> carts = new List<Minecart>();
        public readonly List<RunePuzzle> runePuzzles = new List<RunePuzzle>();
        public readonly List<EmberFall> emberFalls = new List<EmberFall>();

        void EmberBat(float bx, float by, float ph) =>
            fireFoes.Add(new FireFoe { kind = FireFoe.Kind.EmberBat, x = bx, hx = bx, hy = by, y = by, ph = ph });

        /// <summary>The Ember Mines chunks (fireChunk + w2Chunk in index8.html).</summary>
        bool MinesChunk(string type)
        {
            float gy = groundY, x0;
            switch (type)
            {
                case "embers":
                    Ground(540f); emberFalls.Add(new EmberFall { x0 = x - 520f, x1 = x - 20f });
                    AddMoths(x - 480f, gy - 60f, 5, false, 80f); return true;
                case "ebat":
                case "ebat2":
                {
                    Ground(460f); int n = type == "ebat2" ? 3 : 2;
                    for (int e = 0; e < n; e++) EmberBat(x - 300f + e * 60f, gy - 200f - (e % 2) * 30f, e);
                    AddMoths(x - 400f, gy - 50f, 4, false); return true;
                }
                case "cart":
                case "cart2":
                {
                    // Ride the minecart over broken track: rails with gaps you jump while it rolls.
                    Ground(220f); x0 = x;
                    var cart = new Minecart { x = x0 - 80f, y = gy, home = x0 - 80f };
                    carts.Add(cart);
                    var segs = type == "cart2" ? new[] { 520f, 150f, 380f, 170f, 420f, 180f, 360f, 160f, 500f } : new[] { 600f, 140f, 500f, 160f, 450f, 150f, 520f };
                    for (int i = 0; i < segs.Length; i++)
                    {
                        float L = segs[i];
                        if (i % 2 == 0) { solids.Add(new Solid { x = x, y = gy, w = L, h = screenHeight, kind = SolidKind.Rail }); AddMoths(x + 60f, gy - 50f, UnityEngine.Mathf.RoundToInt(L / 110f), false, 90f); }
                        else AddMoths(x - 10f, gy - 150f, 3, true, L / 3f);
                        x += L;
                    }
                    for (int k = 0; k < 3; k++) EmberBat(x0 + 600f + k * 620f, gy - 150f, k);
                    cart.end = x - 60f; Ground(260f); return true;
                }
                case "runes":
                {
                    Ground(100f); x0 = x; Ground(820f);
                    var door = new Solid { x = x0 + 680f, y = gy - 480f, w = 50f, h = 480f, kind = SolidKind.Gate };
                    solids.Add(door);
                    var rz = new RunePuzzle { door = door, doorY0 = door.y };
                    for (int k = 0; k < 3; k++)
                    {
                        float sx = x0 + 120f + k * 190f, sy = gy - 150f - (k == 1 ? 60f : 0f);
                        var block = new Solid { x = sx - 20f, y = sy, w = 40f, h = 40f, kind = SolidKind.RuneBlock };
                        solids.Add(block);
                        rz.runes.Add(new RunePuzzle.Rune { x = sx, y = sy, block = block });
                    }
                    runePuzzles.Add(rz);
                    AddMoths(x0 + 60f, gy - 60f, 6, false, 90f); return true;
                }
                case "shaft":
                {
                    // Climb a mine shaft on timber beams, ember bats hanging off two of them, a crate of moths at the top.
                    Ground(80f); x0 = x;
                    var B = new[] { (0f, -90f, 180f), (220f, -190f, 150f), (20f, -290f, 150f), (240f, -390f, 150f), (40f, -490f, 180f) };
                    for (int i = 0; i < B.Length; i++)
                    {
                        var (bx, by, bw) = B[i];
                        solids.Add(new Solid { x = x0 + bx, y = gy + by, w = bw, h = 18f, kind = SolidKind.Beam });
                        AddMoths(x0 + bx + 30f, gy + by - 46f, 2, false, 50f);
                        if (i == 2 || i == 4) EmberBat(x0 + bx + 80f, gy + by - 120f, i);
                    }
                    solids.Add(new Solid { x = x0 + 260f, y = gy - 490f, w = 280f, h = 18f, kind = SolidKind.Beam });
                    solids.Add(new Solid { x = x0 + 420f, y = gy - 490f - 125f, w = 40f, h = 40f, kind = SolidKind.Crate });
                    Ground(560f); return true;
                }
            }
            return false;
        }
    }
}
