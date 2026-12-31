using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 1, part 2: the inside of the Hollow Tree, seen from the side (claude/mossy-trail-plan.md). Same measures as Frog Bog's on-foot code
    /// (Flex is 58 high), but heights here go UP; 30 = one metre in the realm. Only the plan of the place: RealmTrailSide.cs plays it, RealmTrailSideLook.cs draws it.
    /// Easy to jump: up 150, across 200. With the second jump: up 240, across 280.
    /// </summary>
    public class TrailSideMap
    {
        public const float Px = 30f; public readonly OnFootMap map = new OnFootMap { groundY = 0f, screenHeight = 1e7f, length = 20000f };
        public enum Look { Wood, Ledge, Roof, Post, Sap, Hidden }
        public class Block { public Solid s; public Look look; }
        public class Shelf { public OneWay o; public float x, w, h; public int light = -1; public bool on = true, chewed; public float t, back; }      // light: only there while that sunbeam shines
        public class Chew { public Solid s; public float home, t, back; }
        /// <summary>A wooden plug (or a place where the light comes in): shot open, the sun falls on x0..x1 down to the floor at low.</summary>
        public class Light { public int id; public float x, h, x0, x1, low; public bool open, always; public float t = -1f; public float mid, sway, beat, phase, half; public bool moves; public float bright = 1f; public bool boss; }
        /// <summary>A wall of termites holding a door shut: gone once this light reaches it.</summary>
        public class Mound { public Solid s; public int light; public float t = -1f; }
        public enum Kind { Termite, Soldier, Spider, Beetle }
        public class Foe { public Kind kind; public float x, h, x0, x1, wake; public bool extra, behind, soft; }
        public class Thorns { public float x0, x1, h; }
        public class Find { public string what; public float x, h; public int moths, carving = -1; public bool heart; }
        public class Lamp { public float x, h; public int sort; }

        public readonly List<Block> blocks = new List<Block>(); public readonly List<Shelf> shelves = new List<Shelf>(); public readonly List<Chew> chews = new List<Chew>(); public readonly List<Light> lights = new List<Light>(); public readonly List<Mound> mounds = new List<Mound>();
        public readonly List<Foe> foes = new List<Foe>(); public readonly List<Thorns> thorns = new List<Thorns>(); public readonly List<Find> finds = new List<Find>(); public readonly List<Vector2> moths = new List<Vector2>(); public readonly List<Lamp> lamps = new List<Lamp>();
        public Solid door, cracked, gate; public float acornX = 9304f, acornH = 142f; public const float AcornR = 32f, PlateX = 9610f, SapX = 9800f, SapH = 235f, DoorX = 10180f;
        // The places the rest of the code asks for.
        public const float MidLantern = 10580f, PeckX = 10905f, Dark0 = 11330f, Dark1 = 13060f, Climb0 = 13240f, TopH = 3060f, TopLantern = 14080f, Arena0 = 14300f, Arena1 = 15200f, ArenaMid = 14750f, SwarmLeft = 13110f, SwarmRight = 13960f;
        public readonly Solid[] arena = new Solid[9];

        Solid S(float x0, float x1, float top, float thick, Look look, SolidKind kind = SolidKind.Ledge) { var s = new Solid { x = x0, y = -top, w = x1 - x0, h = thick, kind = kind }; map.solids.Add(s); blocks.Add(new Block { s = s, look = look }); return s; }
        Solid Floor(float x0, float x1, float h, float deep = 420f) => S(x0, x1, h, deep, Look.Wood, SolidKind.Ground);
        void Roof(float x0, float x1, float under, float thick = 420f) => S(x0, x1, under + thick, thick, Look.Roof);
        Shelf Shelf_(float x, float w, float h, int light = -1) { var o = new OneWay { x = x, y = -h, w = w }; var s = new Shelf { o = o, x = x, w = w, h = h, light = light, on = light < 0 }; shelves.Add(s); if (s.on) map.oneWays.Add(o); return s; }
        void Chew_(float x, float w, float h) { var s = new Solid { x = x, y = -h, w = w, h = 26f, kind = SolidKind.Crumble, by = -h }; map.solids.Add(s); chews.Add(new Chew { s = s, home = h }); }
        Light Plug(float x, float h, float x0, float x1, float low) { var l = new Light { id = lights.Count, x = x, h = h, x0 = x0, x1 = x1, low = low }; lights.Add(l); return l; }
        void Vine_(float x, float h0, float h1) => map.vines.Add(new Vine { x = x, y0 = -h1, y1 = -h0 });
        void Foe_(Kind k, float x, float h, float x0, float x1, bool extra = false, float wake = 430f, bool behind = false) => foes.Add(new Foe { kind = k, x = x, h = h, x0 = x0, x1 = x1, extra = extra, wake = wake, behind = behind });
        /// <summary>Only over jumps (arc) and on the way up or down; rows along flat ground are left out. The last one of a long climb or a big jump is golden.</summary>
        public readonly HashSet<int> golds = new HashSet<int>();
        void Moths(float x0, float h0, float x1, float h1, int n, float arc = 0f) { float up = Mathf.Abs(h1 - h0); if (arc < 40f && up < 60f) return; n = n > 5 ? 3 : 2; if (arc >= 100f || up >= 200f) golds.Add(moths.Count + n - 1); for (int i = 0; i < n; i++) { float u = n == 1 ? 0.5f : i / (n - 1f); moths.Add(new Vector2(Mathf.Lerp(x0, x1, u), Mathf.Lerp(h0, h1, u) + arc * 4f * u * (1f - u))); } }
        void Thorn(float x0, float x1, float h) => thorns.Add(new Thorns { x0 = x0, x1 = x1, h = h });
        void Lamp_(float x, float h, int sort = 0) => lamps.Add(new Lamp { x = x, h = h, sort = sort });

        public TrailSideMap()
        {
            // ---- 1. Learn: ledges, the first termite, the first plug. Nothing can end the run here.
            S(-160f, 0f, 700f, 1200f, Look.Wood, SolidKind.Wall); Roof(0f, 420f, 230f, 620f); Floor(0f, 2720f, 0f); Lamp_(330f, 0f); Lamp_(1120f, 0f, 1); Shelf_(520f, 130f, 110f); Shelf_(710f, 130f, 210f); Shelf_(900f, 150f, 110f); Moths(540f, 160f, 640f, 160f, 3); Moths(730f, 260f, 830f, 260f, 3); Moths(200f, 45f, 420f, 45f, 4);
            Roof(1240f, 1720f, 310f); Plug(1385f, 306f, 1290f, 1500f, 0f); mounds.Add(new Mound { s = S(1490f, 1560f, 310f, 310f, Look.Post, SolidKind.Gate), light = 0 }); Foe_(Kind.Termite, 1440f, 0f, 1300f, 1470f, false, 360f); Moths(1600f, 45f, 1700f, 45f, 3);
            Plug(2010f, 480f, 1800f, 2240f, 0f); Roof(1900f, 2420f, 640f, 300f); Shelf_(1850f, 100f, 120f, 1); Shelf_(1990f, 100f, 250f, 1); Shelf_(2130f, 100f, 380f, 1); S(2240f, 2420f, 470f, 60f, Look.Ledge); Moths(2270f, 520f, 2390f, 520f, 6); finds.Add(new Find { what = "SeaTreasure", x = 2380f, h = 470f, moths = 12 }); Moths(1870f, 170f, 2180f, 430f, 6); Lamp_(1790f, 0f); Lamp_(2560f, 0f, 1);
            Foe_(Kind.Termite, 2360f, 0f, 2250f, 2640f); Foe_(Kind.Termite, 2470f, 0f, 2250f, 2690f); Foe_(Kind.Beetle, 2100f, 0f, 1950f, 2690f, true, 560f, true);
            // ---- 2. Two roads: the termites' tunnel below, vines and branches above.
            Floor(2720f, 4230f, 0f); Floor(4400f, 6420f, 0f); S(2900f, 5900f, 300f, 70f, Look.Ledge); Vine_(2900f, 72f, 300f); Moths(2875f, 120f, 2875f, 280f, 4); Lamp_(2840f, 0f, 1);
            Plug(3205f, 226f, 3110f, 3300f, 0f); Foe_(Kind.Termite, 3260f, 0f, 3080f, 3520f); Foe_(Kind.Termite, 3370f, 0f, 3080f, 3520f); Foe_(Kind.Termite, 3440f, 0f, 3080f, 3520f, true); Thorn(3570f, 3650f, 0f); Moths(3540f, 60f, 3680f, 60f, 4, 60f); Lamp_(3470f, 0f, 0);
            Plug(3900f, 226f, 3800f, 4000f, 0f); Foe_(Kind.Soldier, 3930f, 0f, 3720f, 4180f); Foe_(Kind.Termite, 4090f, 0f, 3720f, 4200f); Lamp_(4180f, 0f, 1); Moths(4240f, 60f, 4390f, 60f, 4, 50f); Foe_(Kind.Spider, 4560f, 228f, 4560f, 4560f); Foe_(Kind.Termite, 4720f, 0f, 4450f, 5050f); Foe_(Kind.Termite, 4830f, 0f, 4450f, 5050f); Foe_(Kind.Beetle, 4460f, 0f, 4430f, 5050f, true, 700f, true); Lamp_(4900f, 0f, 0);
            Plug(5330f, 226f, 5230f, 5430f, 0f); Foe_(Kind.Soldier, 5380f, 0f, 5130f, 5540f); Foe_(Kind.Termite, 5470f, 0f, 5130f, 5550f); Thorn(5590f, 5680f, 0f); Lamp_(5540f, 0f, 1); Moths(5100f, 45f, 5250f, 45f, 4); finds.Add(new Find { what = "HeartGem", x = 5800f, h = 0f, heart = true });
            Shelf_(3060f, 120f, 430f); Shelf_(3240f, 110f, 540f); Shelf_(3420f, 120f, 640f); Shelf_(3610f, 110f, 540f); Shelf_(3780f, 110f, 440f); Thorn(3280f, 3860f, 300f); Foe_(Kind.Spider, 3565f, 900f, 3565f, 3565f); Moths(3080f, 480f, 3160f, 480f, 2); Moths(3260f, 590f, 3520f, 690f, 5); Moths(3630f, 590f, 3700f, 590f, 2); Lamp_(3120f, 300f, 0);
            S(3980f, 4200f, 600f, 300f, Look.Wood); Vine_(3980f, 312f, 600f); Foe_(Kind.Beetle, 4120f, 600f, 3990f, 4190f); Shelf_(4310f, 110f, 660f); Shelf_(4510f, 100f, 730f); Shelf_(4710f, 110f, 660f); Moths(4330f, 710f, 4800f, 710f, 7, 60f); Foe_(Kind.Spider, 4640f, 960f, 4640f, 4640f); Lamp_(4080f, 600f, 1);
            S(4890f, 5190f, 660f, 60f, Look.Ledge); var high = Plug(5060f, 1086f, 4960f, 5210f, 660f); Roof(4860f, 5260f, 1090f, 260f); Shelf_(5100f, 80f, 780f, high.id); Shelf_(4990f, 80f, 890f, high.id); S(4860f, 4960f, 980f, 40f, Look.Ledge); finds.Add(new Find { what = "Carving", x = 4905f, h = 980f, moths = 5, carving = 0 }); Foe_(Kind.Termite, 5120f, 660f, 4900f, 5180f, true); Shelf_(5290f, 110f, 570f); Shelf_(5470f, 110f, 460f); Moths(5310f, 620f, 5560f, 510f, 5); Foe_(Kind.Beetle, 5720f, 300f, 5480f, 5890f); Lamp_(5650f, 300f, 0); Moths(5900f, 260f, 6040f, 60f, 5);
            // ---- 3. Test: floors they chew through, then the silk over the deep hollow.
            Lamp_(6330f, 0f, 1); Chew_(6450f, 100f, 0f); Chew_(6590f, 100f, 40f); Chew_(6730f, 100f, 80f); Chew_(6870f, 100f, 50f); Moths(6470f, 60f, 6920f, 110f, 7); Floor(7010f, 7260f, 40f); Plug(7120f, 330f, 7030f, 7230f, 40f); Roof(6990f, 7270f, 340f, 280f); Foe_(Kind.Termite, 7150f, 40f, 7030f, 7250f); Foe_(Kind.Termite, 7220f, 40f, 7030f, 7250f); Lamp_(7050f, 40f, 0);
            Chew_(7300f, 95f, 60f); Chew_(7440f, 95f, 100f); Chew_(7580f, 95f, 70f); Moths(7320f, 120f, 7620f, 130f, 5, 40f); Foe_(Kind.Spider, 7415f, 420f, 7415f, 7415f, true); Floor(7710f, 7900f, 60f); Lamp_(7760f, 60f, 1);
            foreach (var a in new[] { new Vector2(8030f, 350f), new Vector2(8268f, 372f), new Vector2(8506f, 350f) }) map.anchors.Add(new Anchor { x = a.x, y = -a.y }); Foe_(Kind.Spider, 8390f, 330f, 8390f, 8390f, true); foes[foes.Count - 1].soft = true; Moths(7960f, 130f, 8600f, 130f, 9); Roof(7900f, 8720f, 470f, 260f);
            Floor(8720f, 9050f, 60f); Plug(8860f, 350f, 8770f, 8960f, 60f); Roof(8780f, 9050f, 360f, 260f); Foe_(Kind.Soldier, 8900f, 60f, 8740f, 9030f); Foe_(Kind.Termite, 8990f, 60f, 8740f, 9040f); Foe_(Kind.Termite, 9020f, 60f, 8740f, 9040f, true); Lamp_(8740f, 60f, 0);
            // ---- 4. The puzzle: roll the acorn onto the plate, the lump of sap turns and bends the sunbeam onto the dark door.
            Floor(9050f, 9560f, 0f); Floor(9560f, 9660f, -30f); Floor(9660f, 10440f, 0f); S(9180f, 9380f, 110f, 110f, Look.Wood); Shelf_(9080f, 90f, 100f); Roof(9050f, 10100f, 460f); Plug(SapX, 456f, SapX - 40f, SapX + 40f, SapH); door = S(DoorX, DoorX + 60f, 300f, 300f, Look.Post, SolidKind.Gate); Roof(10100f, 10440f, 300f); Foe_(Kind.Termite, 10030f, 0f, 9720f, 10160f); Foe_(Kind.Termite, 10110f, 0f, 9720f, 10170f, true); Lamp_(9130f, 0f, 1); Lamp_(9950f, 0f, 0); Moths(9240f, 170f, 9340f, 170f, 3);
            // ---- 5. The lantern, and the woodpecker who lets the light in.
            Floor(10440f, Dark0, 0f); Shelf_(10640f, 110f, 150f); S(10440f, 10560f, 270f, 40f, Look.Ledge); cracked = S(10560f, 10590f, 400f, 170f, Look.Post, SolidKind.Gate); Roof(10440f, 10800f, 400f); finds.Add(new Find { what = "Carving", x = 10490f, h = 270f, moths = 5, carving = 1 }); Moths(10660f, 200f, 10740f, 200f, 3); Lamp_(10500f, 0f, 1); Lamp_(10760f, 0f, 1);
            var peck = Plug(PeckX, 330f, 10850f, 11090f, 0f); peck.always = true; Roof(10800f, 11240f, 340f); mounds.Add(new Mound { s = S(11080f, 11150f, 340f, 340f, Look.Post, SolidKind.Gate), light = peck.id }); Foe_(Kind.Termite, 11020f, 0f, 10960f, 11070f);
            // ---- 6. The moving sunbeams. In the dark between them the swarm waits.
            Floor(Dark0, 13200f, 0f); Roof(11240f, 13110f, 470f); float[] at = { 11440f, 11730f, 12020f, 12320f, 12620f, 12930f }; for (int i = 0; i < at.Length; i++) { var l = Plug(at[i], 466f, at[i] - 92f, at[i] + 92f, 0f); l.always = l.open = l.moves = true; l.mid = at[i]; l.half = 92f; l.sway = i == 0 ? 0f : 26f + 10f * (i % 3); l.beat = i == 0 ? 0f : 6.2f - 0.25f * i; l.phase = i * 0.37f; l.t = 1f; }
            Thorn(11860f, 11900f, 0f); Thorn(12460f, 12510f, 0f); Shelf_(12150f, 110f, 110f).chewed = true; Shelf_(12770f, 110f, 110f).chewed = true; Moths(11500f, 45f, 11680f, 45f, 4); Moths(11800f, 90f, 11960f, 90f, 4, 40f); Moths(12100f, 160f, 12280f, 160f, 5); Moths(12400f, 90f, 12580f, 90f, 4, 40f); Moths(12700f, 160f, 12880f, 160f, 5); Foe_(Kind.Termite, 12320f, 0f, 12250f, 12420f, true); Foe_(Kind.Beetle, 12960f, 0f, 12860f, 13040f);
            // ---- 7. The climb. The swarm eats its way up from below.
            Floor(13200f, 13960f, 0f); S(13050f, SwarmLeft, 3700f, 3230f, Look.Wood, SolidKind.Wall); S(SwarmRight, 14300f, TopH, 3480f, Look.Wood, SolidKind.Wall); Lamp_(13320f, 0f, 1);
            S(13800f, 13960f, 330f, 330f, Look.Wood); Vine_(13800f, 30f, 330f); Moths(13775f, 80f, 13775f, 300f, 5); Shelf_(13640f, 110f, 440f); Shelf_(13460f, 110f, 550f); Shelf_(13290f, 110f, 660f); S(13110f, 13250f, 770f, 50f, Look.Ledge); Moths(13670f, 490f, 13320f, 710f, 6); Lamp_(13880f, 330f, 0); Lamp_(13160f, 770f, 1); Foe_(Kind.Spider, 13430f, 860f, 13430f, 13430f, true);
            S(13400f, 13560f, 1010f, 190f, Look.Wood); Vine_(13400f, 780f, 1010f); map.anchors.Add(new Anchor { x = 13700f, y = -1340f }); S(13820f, 13960f, 1130f, 50f, Look.Ledge); Moths(13530f, 1070f, 13680f, 1185f, 4); Moths(13750f, 1190f, 13850f, 1190f, 3, 20f); Lamp_(13480f, 1010f, 0); Shelf_(13690f, 110f, 1250f); Shelf_(13520f, 110f, 1370f); Shelf_(13350f, 110f, 1490f); Shelf_(13180f, 120f, 1610f); Foe_(Kind.Spider, 13640f, 1560f, 13640f, 13640f); Moths(13710f, 1300f, 13220f, 1660f, 8);
            Shelf_(13116f, 60f, 1790f); finds.Add(new Find { what = "Carving", x = 13146f, h = 1790f, moths = 5, carving = 2 }); S(13400f, 13560f, 1950f, 270f, Look.Wood); Vine_(13400f, 1640f, 1950f); Moths(13380f, 1700f, 13380f, 1920f, 4); Lamp_(13480f, 1950f, 1); Chew_(13630f, 100f, 2060f); Shelf_(13800f, 120f, 2170f); Chew_(13640f, 100f, 2290f); Shelf_(13480f, 110f, 2400f); Shelf_(13310f, 110f, 2510f); Moths(13650f, 2110f, 13330f, 2560f, 8); Foe_(Kind.Spider, 13760f, 2480f, 13760f, 13760f, true); Lamp_(13870f, 2170f, 0);
            S(13480f, 13640f, 2850f, 270f, Look.Wood); Vine_(13480f, 2560f, 2850f); Shelf_(13740f, 120f, 2960f); Moths(13455f, 2620f, 13455f, 2830f, 4); Lamp_(13560f, 2850f, 1); Moths(13760f, 3010f, 13940f, 3110f, 4);
            // ---- 8. The Queen's hall.
            Lamp_(14020f, TopH, 1); Lamp_(14170f, TopH, 1); gate = new Solid { x = 14255f, y = -(TopH + 420f), w = 40f, h = 420f, kind = SolidKind.Gate }; Roof(SwarmRight, 15360f, TopH + 440f, 300f); for (int i = 0; i < 9; i++) arena[i] = Floor(Arena0 + i * 100f, Arena0 + i * 100f + 100f, TopH, 60f); S(Arena1, 15360f, TopH + 800f, 1100f, Look.Wood, SolidKind.Wall);
            foreach (float x in new[] { 14455f, 14750f, 15045f }) { var l = Plug(x, TopH + 436f, x - 105f, x + 105f, TopH); l.boss = true; }
        }

        public bool Shining(Light l, float x, float h) => l.open && l.bright > 0.55f && x > l.x0 && x < l.x1 && h < l.h && h > l.low - 40f;
        public bool InLight(float x, float h) { foreach (var l in lights) if (Shining(l, x, h)) return true; return false; }
        /// <summary>The top of the ground under a spot (height), or -9999.</summary>
        public float FloorAt(float x, float h) { float best = -9999f; foreach (var s in map.solids) if (map.IsSolid(s) && x > s.x && x < s.x + s.w && -s.y <= h + 12f && -s.y > best) best = -s.y; foreach (var o in map.oneWays) if (x > o.x && x < o.x + o.w && -o.y <= h + 12f && -o.y > best) best = -o.y; return best; }
        public bool Inside(float x, float h) { foreach (var s in map.solids) if (map.IsSolid(s) && x > s.x && x < s.x + s.w && -h > s.y && -h < s.y + s.h) return true; return false; }
    }
}
