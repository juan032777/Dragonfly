using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, second half: the plan of the dark cave, seen from the side (claude/level-2-final-plan.md, parts 5 to 9). Same measures as TrailSideMap: Flex is 58 high, heights go UP, 30 = one metre.
    /// Easy to jump: up 150, across 200; with the second jump up 240, across 280. A pink cap throws him about 380 up. Only the plan: RealmGloom.cs plays it, RealmGloomLook.cs draws it.
    /// </summary>
    public class GloomMap
    {
        public const float Px = 30f, CapTall = 51f, HatTall = 132f; public readonly OnFootMap map = new OnFootMap { groundY = 0f, screenHeight = 1e7f, length = 30000f };
        public enum Look { Rock, Ledge, Roof }
        public class Block { public Solid s; public Look look; }
        /// <summary>The blue one: shot or landed on, it sings and gives light; its steps open for a while.</summary>
        public class Singer { public int id, pitch; public float x, h, home, lit, ring, slide, gone; public bool always, off, noHat; public OneWay hat; }
        /// <summary>The gold one, on the wall: only there while its singer shines (by = -1: opened by the song, group 0 or 1).</summary>
        public class Step { public OneWay o; public float x, h, k; public int by = -1, group = -1; public bool open, always; }
        /// <summary>The pink one: throws him up.</summary>
        public class Cap { public float x, h, sq = 9f, lit, gone, kick; public bool chase; public float Top => h + CapTall; }
        public class Spider { public float x, h, roof, x0, x1, t; public int doing; public bool extra, out_; }
        public class Find { public string what; public float x, h; public int moths, shell = -1; public bool heart; }
        /// <summary>Where Nyx waits to fling him, and where he can come down.</summary>
        public class Fling { public float x, h; public Vector2[] to; public bool crosses; }

        public readonly List<Block> blocks = new List<Block>(); public readonly List<Singer> singers = new List<Singer>(); public readonly List<Step> steps = new List<Step>(); public readonly List<Cap> caps = new List<Cap>(); public readonly List<Spider> spiders = new List<Spider>();
        public readonly List<Find> finds = new List<Find>(); public readonly List<Vector2> moths = new List<Vector2>(); public readonly List<Vector3> pools = new List<Vector3>(), tiny = new List<Vector3>(); public readonly List<Fling> flings = new List<Fling>(); public Solid cracked, gate, hallGate, holeLid, denWall; public class Slab { public Solid s; public float t = -1f; } public readonly List<Slab> slabs = new List<Slab>();

        // The places the rest of the code asks for.
        public const float Lamp3 = 150f, Lamp4 = 6060f, Lamp5 = 11860f, HuntA = 6540f, HuntB = 8900f, HuntH = 330f, Room3 = 8120f, HallX = 9560f, HallH = 430f, SongEnd = 11640f, Sea0 = 12080f, Sea1 = 12960f, SeaTop = 2830f, Den0 = 13260f, Den1 = 14560f, DenH = 2830f, DenDoor = 13230f;

        Solid S(float x0, float x1, float top, float thick, Look look, SolidKind kind = SolidKind.Ground) { var s = new Solid { x = x0, y = -top, w = x1 - x0, h = thick, kind = kind }; map.solids.Add(s); blocks.Add(new Block { s = s, look = look }); return s; }
        void Floor(float x0, float x1, float h, float deep = 480f) => S(x0, x1, h, deep, Look.Rock);
        void Ledge(float x0, float x1, float h, float thick = 60f) => S(x0, x1, h, thick, Look.Ledge, SolidKind.Ledge);
        void Roof(float x0, float x1, float under, float thick = 420f) => S(x0, x1, under + thick, thick, Look.Roof);
        Singer Sing(float x, float h, int pitch, bool hat = true) { var s = new Singer { id = singers.Count, x = x, home = x, h = h, pitch = pitch, noHat = !hat }; if (hat) { s.hat = new OneWay { x = x - 58f, y = -(h + HatTall), w = 116f }; map.oneWays.Add(s.hat); } singers.Add(s); return s; }
        void Steps(Singer by, params float[] xh) { for (int i = 0; i + 1 < xh.Length; i += 2) steps.Add(new Step { o = new OneWay { x = xh[i] - 48f, y = -xh[i + 1], w = 96f }, x = xh[i], h = xh[i + 1], by = by.id }); }
        void Beat(int group, float x, float h) => steps.Add(new Step { o = new OneWay { x = x - 48f, y = -h, w = 96f }, x = x, h = h, group = group });
        void Cap_(float x, float h, bool chase = false) => caps.Add(new Cap { x = x, h = h, chase = chase });
        void Spider_(float x, float roof, float x0, float x1, bool extra = false) => spiders.Add(new Spider { x = x, h = roof - 22f, roof = roof, x0 = x0, x1 = x1, extra = extra });
        /// <summary>Only over jumps (arc) and on the way up or down; rows along flat ground are left out. The last one of a long climb or a big jump is golden.</summary>
        public readonly HashSet<int> golds = new HashSet<int>();
        void Moths(float x0, float h0, float x1, float h1, int n, float arc = 0f) { float up = Mathf.Abs(h1 - h0); if (arc < 40f && up < 60f) return; n = n > 5 ? 3 : 2; if (arc >= 100f || up >= 200f) golds.Add(moths.Count + n - 1); for (int i = 0; i < n; i++) { float u = n == 1 ? 0.5f : i / (n - 1f); moths.Add(new Vector2(Mathf.Lerp(x0, x1, u), Mathf.Lerp(h0, h1, u) + arc * 4f * u * (1f - u))); } }
        void Pool(float x0, float x1, float h) => pools.Add(new Vector3(x0, x1, h)); void Tiny(params float[] xh) { for (int i = 0; i + 1 < xh.Length; i += 2) tiny.Add(new Vector3(xh[i], xh[i + 1], 0.8f + 0.25f * (i % 4))); }

        public GloomMap()
        {
            // ---- 1. Safe: one blue mushroom, one set of steps.
            S(-260f, -20f, 900f, 1500f, Look.Rock, SolidKind.Wall); Floor(-20f, 1270f, 0f); var first = Sing(330f, 0f, 0); first.lit = 6f; Tiny(210f, 0f, 455f, 0f, 760f, 0f, 1040f, 280f); Moths(430f, 45f, 520f, 45f, 3);
            var a = Sing(590f, 0f, 3); S(900f, 1270f, 280f, 280f, Look.Rock); Steps(a, 715f, 105f, 840f, 200f); Moths(700f, 160f, 850f, 255f, 4); Moths(930f, 330f, 1060f, 330f, 3);
            // ---- 2. Two in a row: the light of the second one is on a pillar in the middle.
            var b = Sing(1165f, 280f, 5); Steps(b, 1360f, 300f, 1510f, 335f); S(1620f, 1800f, 350f, 1100f, Look.Rock); var c = Sing(1712f, 350f, 7); Steps(c, 1900f, 385f, 2040f, 430f); Floor(2130f, 2480f, 440f, 1000f); Pool(1270f, 2130f, -110f); Moths(1330f, 355f, 1540f, 390f, 4); Moths(1880f, 440f, 2060f, 485f, 4); Tiny(1650f, 350f, 2200f, 440f, 2420f, 440f);
            // ---- 3. From cap to cap; every landing lights the next one.
            foreach (var q in new[] { new Vector2(2600f, 330f), new Vector2(2810f, 400f), new Vector2(3020f, 480f) }) { S(q.x - 34f, q.x + 34f, q.y, 1100f, Look.Rock); Cap_(q.x, q.y); } Pool(2480f, 3130f, -60f); Moths(2600f, 480f, 2810f, 550f, 5, 180f); Moths(2830f, 560f, 3020f, 640f, 5, 180f); Moths(3040f, 700f, 3160f, 800f, 4);
            // ---- 4. Spiders: in the light they freeze, in the dark they climb.
            Floor(3130f, 4150f, 710f, 1300f); Roof(3230f, 4090f, 1010f, 500f); Sing(3360f, 710f, 3); Sing(3800f, 710f, 8); Spider_(3560f, 1010f, 3440f, 3700f); Spider_(3930f, 1010f, 3840f, 4060f); Spider_(3690f, 1010f, 3600f, 3860f, true); Tiny(3200f, 710f, 3620f, 710f, 4040f, 710f); Moths(3450f, 755f, 3700f, 755f, 5);
            // ---- 5. Two roads. Low: along the pools, quicker, more spiders. High: harder bounces, better treasure.
            Floor(4150f, 4560f, 330f, 900f); Floor(4720f, 5160f, 330f, 900f); Floor(5340f, 6600f, 330f, 900f); Pool(4560f, 4720f, 250f); Pool(5160f, 5340f, 250f); Sing(4400f, 330f, 0); Sing(4960f, 330f, 5); Sing(5560f, 330f, 3); Spider_(4640f, 660f, 4500f, 4800f); Spider_(5080f, 640f, 4980f, 5200f); Spider_(5250f, 640f, 5180f, 5400f, true); Spider_(5700f, 700f, 5600f, 5860f); Moths(4580f, 400f, 4700f, 400f, 3, 60f); Moths(5180f, 400f, 5320f, 400f, 4, 60f); Moths(4800f, 375f, 4900f, 375f, 3); Tiny(4240f, 330f, 4780f, 330f, 5120f, 330f, 5420f, 330f, 5900f, 330f);
            S(4236f, 4304f, 660f, 60f, Look.Ledge); Cap_(4270f, 660f); S(4446f, 4514f, 800f, 60f, Look.Ledge); Cap_(4480f, 800f); Ledge(4590f, 4900f, 1010f, 90f); var h1 = Sing(4680f, 1010f, 5); Steps(h1, 4990f, 1050f, 5130f, 1090f); Ledge(5220f, 5540f, 1120f, 90f); var h2 = Sing(5310f, 1120f, 8); Steps(h2, 5440f, 1225f, 5555f, 1330f); Moths(4270f, 850f, 4480f, 990f, 5, 100f); Moths(4490f, 1000f, 4640f, 1100f, 4, 60f); Moths(4970f, 1100f, 5150f, 1140f, 4); finds.Add(new Find { what = "SeaTreasure", x = 4850f, h = 1010f, moths = 12 }); finds.Add(new Find { what = "HeartGem", x = 5470f, h = 1120f, heart = true }); Spider_(5060f, 1420f, 4960f, 5200f, true);
            Ledge(5640f, 5960f, 1400f, 90f); Roof(5640f, 5960f, 1590f, 200f); S(5960f, 6010f, 1790f, 480f, Look.Rock, SolidKind.Wall); cracked = S(5745f, 5775f, 1590f, 190f, Look.Rock, SolidKind.Gate); finds.Add(new Find { what = "RollShell", x = 5880f, h = 1400f, shell = 1 }); Moths(5660f, 1450f, 5720f, 1450f, 2); Moths(5590f, 1050f, 5600f, 480f, 6);
            // ---- Something is listening. Room 1: one mushroom behind him, high up. Room 2: two, one of them right in the way. Room 3: caps, and she is always one behind.
            Roof(6380f, 8080f, 1010f, 500f); Ledge(6520f, 6690f, 600f); Sing(6645f, 600f, 7); Floor(6600f, 8080f, HuntH, 900f); Tiny(6300f, 330f, 6800f, 330f, 7120f, 330f, 7900f, 330f); Moths(6900f, 375f, 7080f, 375f, 4);
            Sing(7560f, HuntH, 3); Ledge(7300f, 7440f, 600f); Sing(7330f, 600f, 10); Moths(7660f, 375f, 7860f, 375f, 5); Pool(8080f, 8940f, 60f);
            foreach (var q in new[] { new Vector2(8210f, 300f), new Vector2(8400f, 350f), new Vector2(8590f, 320f), new Vector2(8780f, 380f) }) { S(q.x - 30f, q.x + 30f, q.y, 900f, Look.Rock); Cap_(q.x, q.y, true); } Moths(8210f, 470f, 8780f, 520f, 9, 160f);
            // ---- The cave sings. Black, and no way on, until she hums.
            Floor(8940f, 9720f, HallH, 1000f); Tiny(9010f, 430f, 9240f, 430f, 9400f, 430f, 9690f, 430f); Sing(9300f, HallH, 0); Pool(9720f, 11640f, 250f); float[] up = { 0f, 24f, 60f, 96f, 72f, 40f, 78f, 120f, 150f, 110f, 70f, 30f }; for (int i = 0; i < 12; i++) Beat(i % 2, 9800f + i * 152f, HallH + up[i]); for (int i = 2; i < 12; i += 3) moths.Add(new Vector2(9800f + i * 152f, HallH + up[i] + 45f));
            Sing(10000f, 290f, 3, false); Sing(10500f, 290f, 5, false); Sing(11000f, 290f, 7, false); Sing(11460f, 290f, 10, false); Floor(11640f, 12100f, HallH, 1000f); Sing(11740f, HallH, 12); Tiny(11690f, 430f, 11960f, 430f);
            // ---- The sea rises: up and up.
            Floor(12100f, 12960f, HallH, 1000f); S(11990f, Sea0, 4000f, 3200f, Look.Rock, SolidKind.Wall); S(Sea1, 13300f, SeaTop, 3400f, Look.Rock, SolidKind.Wall);
            Cap_(12420f, 430f); Ledge(12600f, 12830f, 790f); Moths(12430f, 640f, 12600f, 860f, 5); flings.Add(new Fling { x = 12430f, h = 1010f, to = new[] { new Vector2(12190f, 1130f) } }); Ledge(12080f, 12300f, 1130f); Moths(12120f, 1180f, 12260f, 1180f, 3);
            Ledge(12420f, 12540f, 1270f); Ledge(12620f, 12700f, 1350f, 70f); Cap_(12660f, 1350f); S(12080f, 12160f, 1500f, 50f, Look.Ledge); finds.Add(new Find { what = "RollShell", x = 12112f, h = 1500f, shell = 2 }); Ledge(12300f, 12500f, 1640f); Moths(12640f, 1560f, 12460f, 1720f, 5, 60f);
            flings.Add(new Fling { x = 12560f, h = 1870f, crosses = true, to = new[] { new Vector2(12850f, 2010f), new Vector2(12170f, 2060f) } }); Ledge(12760f, 12960f, 2010f); Ledge(12080f, 12260f, 2060f); golds.Add(moths.Count + 1); for (int i = 0; i < 3; i++) moths.Add(new Vector2(12120f + 50f * i, 2115f));
            Ledge(12440f, 12640f, 2150f); Ledge(12350f, 12430f, 2230f, 70f); Cap_(12390f, 2230f); Ledge(12540f, 12760f, 2540f); Moths(12400f, 2440f, 12600f, 2600f, 5, 60f); flings.Add(new Fling { x = 12640f, h = 2790f, to = new[] { new Vector2(13040f, SeaTop) } });
            Ways();
            // ---- Old Echo's hall. Its right wall breaks in the third round: the way she chases him along.
            Floor(13300f, 14600f, DenH, 900f); denWall = S(RunA, RunA + 50f, DenH + 700f, 700f, Look.Rock, SolidKind.Gate); RunWay(); gate = new Solid { x = DenDoor - 40f, y = -(DenH + 420f), w = 40f, h = 420f, kind = SolidKind.Gate }; for (int i = 0; i < 4; i++) Sing(13480f + i * 285f, DenH, new[] { 0, 3, 7, 10 }[i], false); Tiny(13010f, DenH, 13130f, DenH, 13370f, DenH, 13900f, DenH, 14480f, DenH);
        }
        // ---------------------------------------------------------------- the hall with the big door and the three ways out of it (claude/level-2-remake.md). Far to the right of everything else; dark openings lead there and back.

        public const float Hall0 = 19980f, Hall1 = 20500f, HallFloor = 360f, HallShelf = 520f, HallHigh = 700f, HoleA = 20190f, HoleB = 20275f, BigDoor = 20400f, WayF = 22000f, WayL = 25200f, WayC = 28700f, WayEnd = 31720f, LakeA = 25480f, LakeB = 27800f, LakeH = 380f, LakeUp = 130f, LakeTime = 8f;
        /// <summary>The three giant mushrooms: x, height.</summary>
        public static readonly Vector2[] Giants = { new Vector2(24700f, 1440f), new Vector2(28080f, 560f), new Vector2(31560f, 640f) };
        public const float RunA = 14600f, RunB = 18120f, BigMush = 17800f;
        void Plate(float x, float h) => steps.Add(new Step { o = new OneWay { x = x - 48f, y = -h, w = 96f }, x = x, h = h, always = true });
        void Kick(float x, float h, float kick) { caps.Add(new Cap { x = x, h = h, kick = kick }); }
        void Pillar(float x, float h, float thick = 1000f) => S(x - 34f, x + 34f, h, thick, Look.Rock);

        void Ways()
        {
            S(19700f, Hall0, 1400f, 1500f, Look.Rock, SolidKind.Wall); Floor(Hall0, HoleA, HallFloor); Floor(HoleB, Hall1, HallFloor); S(Hall1, 20800f, 1400f, 1500f, Look.Rock, SolidKind.Wall); Ledge(Hall0, 20070f, HallShelf); Ledge(Hall0, 20060f, HallHigh, 50f); Plate(20165f, 610f);
            hallGate = new Solid { x = BigDoor, y = -(HallFloor + 420f), w = 40f, h = 420f, kind = SolidKind.Gate }; map.solids.Add(hallGate); holeLid = new Solid { x = HoleA, y = -HallFloor, w = HoleB - HoleA, h = 40f, kind = SolidKind.Ledge };
            // The mushroom forest: caps, higher and higher; at the end they throw him sideways.
            S(21700f, WayF, 2300f, 2400f, Look.Rock, SolidKind.Wall); Floor(WayF, 22310f, 360f, 700f); Sing(22190f, 360f, 0); Pillar(22420f, 330f); Cap_(22420f, 330f); Ledge(22540f, 22760f, 640f); Pillar(22860f, 600f, 90f); Cap_(22860f, 600f); Ledge(22960f, 23130f, 880f);
            foreach (var q in new[] { new Vector2(23260f, 820f), new Vector2(23450f, 760f), new Vector2(23640f, 830f) }) { Pillar(q.x, q.y); Cap_(q.x, q.y); } Ledge(23760f, 23900f, 860f); Sing(23830f, 860f, 5); Pillar(23970f, 820f); Kick(23970f, 820f, 430f); Ledge(24280f, 24420f, 940f); Pillar(24480f, 900f); Kick(24480f, 900f, -430f); Plate(24075f, 1200f); Plate(24168f, 1200f); Pillar(23985f, 1165f, 60f); Kick(23985f, 1165f, 430f); Ledge(24300f, 24960f, 1440f, 120f); S(24960f, 25060f, 2300f, 2400f, Look.Rock, SolidKind.Wall);
            Moths(22420f, 520f, 22600f, 760f, 5, 120f); Moths(23260f, 1000f, 23640f, 1020f, 5, 140f); Moths(24000f, 1000f, 24280f, 1100f, 5, 180f); finds.Add(new Find { what = "SeaTreasure", x = 23060f, h = 880f, moths = 8 }); Tiny(22060f, 360f, 22280f, 360f, 22580f, 640f, 22730f, 640f, 22990f, 880f, 23110f, 880f, 23780f, 860f, 24300f, 940f, 24400f, 940f, 24340f, 1440f, 24540f, 1440f, 24900f, 1440f);
            // The underground lake: the water rises and sinks. Low gaps only for somebody who rolls.
            S(LakeA - 520f, WayL, 1500f, 1600f, Look.Rock, SolidKind.Wall); Floor(WayL, LakeA, 520f, 700f); foreach (var q in new[] { new Vector3(25600f, 25700f, 440f), new Vector3(25820f, 25920f, 560f), new Vector3(26040f, 26140f, 440f), new Vector3(26260f, 26360f, 440f), new Vector3(27000f, 27085f, 430f), new Vector3(27190f, 27275f, 430f) }) S(q.x, q.y, q.z, 500f, Look.Rock);
            Floor(26480f, 26900f, 540f, 600f); Roof(26600f, 26820f, 580f, 420f); Floor(27390f, 27700f, 480f, 560f); Roof(27450f, 27640f, 520f, 480f); Floor(LakeB, 28260f, 560f, 700f); S(28260f, 28460f, 1500f, 1600f, Look.Rock, SolidKind.Wall); Sing(25300f, 520f, 3); Sing(26540f, 540f, 7); Sing(27860f, 560f, 10); Moths(25540f, 600f, 25870f, 660f, 5, 120f); Moths(26940f, 600f, 27230f, 560f, 4, 120f); finds.Add(new Find { what = "HeartGem", x = 26860f, h = 540f, heart = true }); Tiny(25230f, 520f, 25450f, 520f, 25870f, 560f, 26500f, 540f, 26880f, 540f, 27830f, 560f, 28220f, 560f);
            // The crystal halls: really dark. One light has to last to the next.
            S(28460f, WayC, 1500f, 1600f, Look.Rock, SolidKind.Wall); Floor(WayC, 29000f, 400f, 700f); var c1 = Sing(28910f, 400f, 0); Steps(c1, 29110f, 430f, 29250f, 470f); S(29360f, 29520f, 500f, 900f, Look.Rock); var c2 = Sing(29440f, 500f, 5); Steps(c2, 29640f, 520f, 29780f, 560f, 29920f, 560f); Floor(30020f, 30620f, 560f, 800f); Roof(30060f, 30600f, 860f, 500f); Sing(30120f, 560f, 3); var c4 = Sing(30540f, 560f, 8); Spider_(30260f, 860f, 30180f, 30360f); Spider_(30430f, 860f, 30360f, 30580f); Steps(c4, 30740f, 580f, 30880f, 620f, 31020f, 640f, 31160f, 640f); Floor(31260f, WayEnd, 640f, 900f); S(WayEnd, 31920f, 1500f, 1600f, Look.Rock, SolidKind.Wall); Moths(29110f, 490f, 29250f, 530f, 4, 60f); Moths(30740f, 640f, 31160f, 700f, 5, 80f);
        }
        /// <summary>Round three: floors that fall when she has passed, holes to jump, low stones to roll under.</summary>
        void RunWay()
        {
            void Slab_(float x0, float x1, float h) { var s = new Solid { x = x0, y = -(DenH + h), w = x1 - x0, h = 200f, kind = SolidKind.Ground }; map.solids.Add(s); slabs.Add(new Slab { s = s }); } void Low(float x0, float x1, float h) => Roof(x0, x1, DenH + h + 40f, 476f - h);
            Slab_(RunA, 14820f, 0f); Slab_(14820f, 15040f, 0f); Slab_(15150f, 15290f, 0f); Slab_(15290f, 15460f, 0f); Low(15250f, 15390f, 0f); Slab_(15580f, 15760f, 40f); Slab_(15760f, 15960f, 40f); Slab_(16090f, 16280f, 0f); Slab_(16280f, 16460f, 0f); Low(16240f, 16390f, 0f); Slab_(16590f, 16760f, 50f); Slab_(16760f, 16900f, 50f); Slab_(17020f, 17180f, 0f); Slab_(17180f, 17330f, 0f); Low(17100f, 17230f, 0f); Floor(17440f, RunB, DenH, 900f); S(RunB, RunB + 200f, DenH + 1400f, 1500f, Look.Rock, SolidKind.Wall);
        }
        /// <summary>Is a singing mushroom near enough to light this spot?</summary>
        public bool Lit(float x, float h, float far = 330f) { foreach (var s in singers) if (s.lit > 0f && !s.off && Mathf.Abs(s.x - x) < far && Mathf.Abs(s.h + 90f - h) < 330f) return true; return false; }
        public float FloorAt(float x, float h) { float best = -9999f; foreach (var s in map.solids) if (map.IsSolid(s) && x > s.x && x < s.x + s.w && -s.y <= h + 12f && -s.y > best) best = -s.y; foreach (var o in map.oneWays) if (x > o.x && x < o.x + o.w && -o.y <= h + 12f && -o.y > best) best = -o.y; return best; }
        public bool Inside(float x, float h) { foreach (var s in map.solids) if (map.IsSolid(s) && x > s.x && x < s.x + s.w && -h > s.y && -h < s.y + s.h) return true; return false; }
    }
}
