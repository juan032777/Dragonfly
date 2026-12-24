using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// What happens in a side-scroll flying level, copied from index8.html: trees, frogs, wasps and beetles,
    /// moths (with golden moths and combos), the wind power-up, lives, score and stars. Ancient Forest (e1) uses its
    /// own gentler rules, like the HTML game; other Earth levels use the generic Earth rules for now.
    /// HTML units: pixels (x right, y down, 0 = top of the playfield) and 60 steps per second. No Unity objects
    /// are made here; the level builds views for whatever is in the lists.
    /// </summary>
    public partial class FlyingRules
    {
        // ------------------------------------------------------------ things in the level

        /// <summary>A tree from the floor or hanging from the canopy: a trunk with a round crown near its tip.</summary>
        public class Tree
        {
            public float x, y, w, h, phase;
            public bool bottom, paired;
            public bool rock;   // Fire Realm lava spire: a plain rectangle (index8.html obstStyle 'lava'), not a tree
            public Transform view;
            // A trunk that moves (hand-placed levels): it starts "slide" px away from its place and arrives as Nyx gets near.
            public float slide, baseY, slideFrom, slideTo; public bool slams, stirred;
            public float Cx => x + w * 0.5f;
            public float Tip => bottom ? y + h * 0.4f : y + h * 0.6f;   // earthTreeGeom (root style)
            public float Rx => w * 1.5f;
            public float Ry => w * 0.9f;
            public float TrunkW => w * 0.46f;
            public float Cy => bottom ? Tip + Ry : Tip - Ry;
        }

        public enum FoeKind { Wasp, Beetle, Owlet, Parrot, EmberBat, FireWisp, Magmite }
        public class Foe
        {
            public FoeKind kind; public float x, y, y0, r, ph, vx, vy, ty, cool; public int hp, hurt; public bool diving, dead, rear; public Transform view;
            public bool beetle => kind == FoeKind.Beetle;
        }
        public enum FrogState { Idle, Alert, Leap }
        public class Frog { public float x, y, vx, vy, phase; public FrogState state; public Transform view; }
        public class Moth { public float x, y, ph; public bool golden, trail; public int value; public Transform view; }
        public class Wind { public float x, y, ph; public Transform view; }
        public enum PickupKind { SlowMo, Ghost, Magnet }
        public class Pickup { public PickupKind kind; public float x, y, ph; public Transform view; public float Bob => Mathf.Sin(ph) * 8f; }
        /// <summary>The Infinite Lightning Jar (index8.html infMoth): catch it to become Infinite Dragonfly.</summary>
        public class Jar { public float x, y, ph; public Transform view; public float Bob => Mathf.Sin(ph) * 12f; }

        public readonly List<Tree> trees = new List<Tree>();
        public readonly List<Foe> foes = new List<Foe>();
        public readonly List<Frog> frogs = new List<Frog>();
        public readonly List<Moth> moths = new List<Moth>();
        public readonly List<Wind> winds = new List<Wind>();
        public readonly List<Pickup> pickups = new List<Pickup>();
        public Jar jar;

        /// <summary>A view whose thing is gone; the level destroys or hides it. Pop text and bursts use the other events.</summary>
        public event System.Action<Transform> Removed;
        /// <summary>x, y, text, golden (moth pop, enemy kill).</summary>
        public event System.Action<float, float, string, bool> Popup;
        public event System.Action<string> Toast;
        /// <summary>Nyx was hit (for shake and sound). The reason: tree, floor, frog, wasp, beetle.</summary>
        public event System.Action<string> Hurt;
        /// <summary>Feel events (sound and sparkles): x, y in HTML pixels.</summary>
        public event System.Action<float, float, bool> MothCollected;   // golden
        public event System.Action<float, float, bool> FoeKilled;       // beetle
        public event System.Action<float, float> ArmorHit;              // beetle took a shot but lives
        public event System.Action<float, float> WindGrabbed;
        public event System.Action<float, float> FrogLeaped;
        public event System.Action<float, float, PickupKind> PickupGrabbed;
        public event System.Action<float, float> GhostUsed;            // phased through a tree
        public event System.Action<PickupKind> PowerFaded;
        public event System.Action InfiniteStarted, InfiniteEnded;
        public event System.Action<float, float> Smashed;              // Infinite Nyx broke through something (+1 moth)

        // ------------------------------------------------------------ state

        public readonly string levelId;
        public readonly float gameH;
        public float gameW;
        readonly FlyingTuning t;
        readonly System.Random rng;

        public int Frame { get; private set; }
        public int TotalFrames { get; }
        public float Progress => Course ? Mathf.Min(1f, Dist / CourseLength) : Mathf.Min(1f, Frame / (float)TotalFrames);
        public int SecondsLeft => Mathf.Max(0, Mathf.CeilToInt((TotalFrames - Frame) / 60f));
        public int Lives { get; private set; }
        public int Invincible { get; private set; }
        public int Score { get; private set; }               // +1 a frame, like the HTML game
        public int RunMoths { get; private set; }
        public int MothsSpawned { get; private set; }
        public int MothsCaught { get; private set; }
        public bool NoDamage { get; private set; } = true;
        public int Combo { get; private set; }
        public int ComboMult { get; private set; } = 1;
        public bool WindActive => windActiveT > 0;
        public float WindLeft => windActiveT / (float)WindDuration;
        public float Speed { get; private set; }               // pixels a frame, difficulty and Slow-Mo included
        // Slow-Mo (8 s, world at 40%), Ghost (pass through the next tree), Magnet (6 s): index8.html power-ups.
        public bool SlowMo => slowT > 0;
        public float SlowLeft => slowT / (float)SlowMoDuration;
        public bool GhostArmed { get; private set; }
        public bool MagnetActive => magnetT > 0;
        public float MagnetLeft => magnetT / (float)MagnetDuration;
        public const int SlowMoDuration = 480, MagnetDuration = 360;
        // Infinite Dragonfly: 1.35x speed, nothing hurts, trees and enemies shatter for +1 moth each. Lasts the rest of
        // the level (a jar: at least 1 s; a tapped charge: at least 30 s). The first 3 s are the transformation.
        public bool Infinite => infT > 0;
        public float InfiniteLeft => infTotal > 0 ? infT / (float)infTotal : 0f;
        public int InfiniteSecondsLeft => Mathf.CeilToInt(infT / 60f);
        public int InfiniteFrame => infTotal - infT;                    // frames since it started
        public const int TransformFrames = 180;
        /// <summary>Editor testing only: hits do nothing.</summary>
        public bool God;
        /// <summary>Boss level: no trees, frogs, enemies, wind or timer, only moths; the boss decides when it ends.</summary>
        public bool Boss;

        bool IsE1 => levelId == "e1";

        int obstTimer, obstInterval = 180, mothTimer, mothInterval = 160, windTimer, windInterval = 1800, windActiveT;
        int comboT, foeSpawnT, foeCombo, foeComboT;
        bool windIntroShown;
        int infT, infTotal;
        int slowT, magnetT, slowSpawnT, slowEvery = 2200, ghostSpawnT, ghostEvery = 3000, magSpawnT, magEvery = 2200;

        const int WindDuration = 420, ComboWindow = 180;
        const float DiffRamp = 0.85f; static float DiffSpeed => 0.95f * Difficulty.FlySpeed; static float DiffGap => 1.08f * Difficulty.Room;   // DIFF_SET, see Core/Difficulty.cs

        public FlyingRules(string levelId, float seconds, float gameH, float gameW, FlyingTuning tuning, int lives, int seed)
        {
            this.levelId = levelId ?? "";
            this.gameH = gameH;
            this.gameW = gameW;
            t = tuning;
            Lives = lives;
            TotalFrames = Mathf.Max(60, Mathf.RoundToInt(seconds * 60f));
            rng = new System.Random(seed);
            if (IsE1 || IsJungle) StartCourse();
        }

        float R() => (float)rng.NextDouble();

        // ------------------------------------------------------------ one frame

        /// <summary>Advance one 60 fps frame. Returns false once the level is over (cleared or out of lives).</summary>
        public void Step(float nyxX, float nyxY, List<Vector2> shots)
        {
            Frame++;
            Score++;
            if (Invincible > 0) Invincible--;
            float p = Progress;

            // Speed and obstacle gap (index8.html update()).
            float speed, interval;
            if (IsE1)
            {
                speed = 1.8f + Mathf.Pow(p, 1.5f) * 1.4f;
                interval = Mathf.Max(110f, p < 0.7f ? Mathf.Floor(220f - p * 90f) : Mathf.Floor(170f - p * 50f));
            }
            else
            {
                // index8.html update(): base speed and ramp by world; base gap by level; Earth never closer than 110.
                float baseSpd = FireWorld ? 2.4f : 2.0f, ramp = (FireWorld ? 1.6f : 1.2f) * DiffRamp;
                speed = baseSpd + Mathf.Pow(p, 1.5f) * ramp;
                float baseInterval = levelId == "f5" ? 160f : levelId == "f4" ? 170f : 180f;
                float floor = FireWorld ? 80f : 110f;
                interval = Mathf.Round(Mathf.Max(floor, Mathf.Floor(baseInterval - p * 80f)) * DiffGap * 1.3f);
            }
            obstInterval = (int)interval;
            Speed = speed * DiffSpeed * (SlowMo ? 0.4f : 1f) * (Infinite ? 1.35f : 1f);
            float s = Speed;

            if (Course) { s = Speed = CourseSpeed() * DiffSpeed * (SlowMo ? 0.4f : 1f) * (Infinite ? 1.35f : 1f); StepCourse(s, nyxX, nyxY, shots); }

            if (Boss)
            {
                StepMoths(s, nyxX, nyxY);
                StepPickups(s, nyxX, nyxY);
                StepJar(nyxX, nyxY);
                if (infT > 0 && --infT == 0) { Toast?.Invoke("Infinite power faded"); InfiniteEnded?.Invoke(); }
                if (!Infinite && Invincible <= 0 && OutOfPlay(nyxY)) LoseLife("floor");
                return;
            }
            if (!Course && p > 0.44f && p < 0.46f && winds.Count == 0 && !WindActive)
            {
                SpawnWind();
                if (IsE1 && !windIntroShown) { windIntroShown = true; Toast?.Invoke("Grab the wind to attract moths!"); }
            }

            StepTrees(s);
            StepMoths(s, nyxX, nyxY);
            StepWind(s, nyxX, nyxY);
            StepPickups(s, nyxX, nyxY);
            StepJar(nyxX, nyxY);
            if (infT > 0 && --infT == 0) { Toast?.Invoke("Infinite power faded"); InfiniteEnded?.Invoke(); }
            StepFrogs(s, nyxX, nyxY);
            StepFoes(s, nyxX, nyxY, shots);
            if (FireWorld) StepFire(s, nyxX, nyxY, shots);
            CheckTreesAndFrogs(nyxX, nyxY);
            if (Course) StepCheckpoints();
        }

        // ------------------------------------------------------------ trees

        void StepTrees(float s)
        {
            for (int i = trees.Count - 1; i >= 0; i--)
            {
                var o = trees[i];
                o.x -= s;
                if (o.x + o.w < -20f - o.w * 1.5f) { Removed?.Invoke(o.view); trees.RemoveAt(i); }
            }
            if (Course) return;
            obstTimer++;
            if (obstTimer >= obstInterval) { SpawnTree(); obstTimer = 0; }
        }

        void SpawnTree()
        {
            float p = Progress, x = gameW + 30f;
            bool bottom = obstTimer % 2 == 0;
            if (FireWorld) { SpawnFireRock(x, bottom); return; }
            if (IsE1)
            {
                float w = 38f + R() * 16f;
                if (p > 0.70f && R() < 0.4f && AddPair(x, w, 0.26f, 0.26f, 0.30f, 0.25f, 80f)) return;
                float minH = 0.68f + p * 0.14f, maxH = 0.85f + p * 0.08f;
                AddTree(x, w, gameH * (minH + R() * (maxH - minH)), bottom, false);
                if (p > 0.50f && R() < 0.15f && frogs.Count < 2) AddFrog(gameW + 100f);
                return;
            }
            // Generic Earth tree level (e2 Jungle Canopy numbers until each level gets its own rules).
            float w2 = 36f + R() * 18f;
            if (p > 0.65f && R() < 0.45f && AddPair(x, w2, 0.27f, 0.33f, 0.20f, 0.40f, 70f)) return;
            float lo = 0.48f + p * 0.14f, hi = 0.68f + p * 0.10f;
            AddTree(x, w2, gameH * (Mathf.Min(0.92f, lo + 0.08f) + R() * (hi - lo)), bottom, false);
            if (p > 0.40f && R() < 0.18f && frogs.Count < 2) AddFrog(gameW + 120f);
        }

        bool AddPair(float x, float w, float gapMin, float gapMax, float gapYMin, float gapYRange, float minPart)
        {
            float gap = gameH * (gapMin + R() * (gapMax - gapMin));
            float gapY = gameH * (gapYMin + R() * gapYRange);
            float topH = gapY, botH = gameH - gapY - gap;
            if (topH <= minPart || botH <= minPart) return false;
            AddTree(x, w, topH, false, true);
            AddTree(x, w, botH, true, true);
            return true;
        }

        void AddTree(float x, float w, float h, bool bottom, bool paired)
        {
            trees.Add(new Tree { x = x, w = w, h = h, bottom = bottom, paired = paired, y = bottom ? gameH - h : 0f, phase = R() * 6.28f });
        }

        /// <summary>earthTreeHit: the trunk box plus the crown ellipse, both a little inside the art.</summary>
        bool TreeHit(Tree o, float hx, float hy, float hw, float hh)
        {
            if (o.rock) return hx < o.x + o.w && hx + hw > o.x && hy < o.y + o.h && hy + hh > o.y;
            float tx = o.Cx - o.TrunkW * 0.42f, tW = o.TrunkW * 0.84f;
            float ty0 = o.bottom ? o.Cy : 0f, ty1 = o.bottom ? gameH : o.Cy;
            if (hx < tx + tW && hx + hw > tx && hy < ty1 && hy + hh > ty0) return true;
            float fx = hx + hw / 2f, fy = hy + hh / 2f;
            float ex = o.Rx * 0.86f + hw * 0.4f, ey = o.Ry * 0.84f + hh * 0.4f;
            float dx = (fx - o.Cx) / ex, dy = (fy - o.Cy) / ey;
            return dx * dx + dy * dy < 1f;
        }

        // ------------------------------------------------------------ frogs

        void AddFrog(float x) => frogs.Add(new Frog { x = x, y = gameH - 20f, phase = R() * 6.28f });

        void StepFrogs(float s, float nx, float ny)
        {
            if (!FireWorld && !Course && frogs.Count < 1 && Frame > 1800 && R() < 0.0005f) AddFrog(gameW + 80f);
            for (int i = frogs.Count - 1; i >= 0; i--)
            {
                var f = frogs[i];
                f.x -= s * 0.5f; f.phase += 0.04f;
                float dx = nx - f.x, dy = ny - f.y;
                bool inRange = Mathf.Abs(dx) < 100f && dy > -gameH * 0.25f && f.x < gameW - 50f;
                if (inRange && f.state == FrogState.Idle) f.state = FrogState.Alert;
                if (f.state == FrogState.Alert && Mathf.Abs(dx) < 60f && inRange) { f.state = FrogState.Leap; FrogLeaped?.Invoke(f.x, f.y); }
                if (f.state != FrogState.Idle && Mathf.Abs(dx) > 180f) f.state = FrogState.Idle;
                if (f.state == FrogState.Leap) { f.vx += dx * 0.002f; f.vy += dy * 0.002f; f.vy -= 0.10f; }
                f.x += f.vx; f.y += f.vy; f.vy += 0.04f;
                if (f.y > gameH - 10f)
                {
                    f.y = gameH - 10f; f.vy *= -0.5f; f.vx *= 0.8f;
                    if (Mathf.Abs(f.vy) < 0.5f) { f.vy = 0f; f.state = FrogState.Idle; }
                }
                if (f.x <= -60f) { Removed?.Invoke(f.view); frogs.RemoveAt(i); }
            }
        }

        // ------------------------------------------------------------ moths and wind

        void SpawnMoth()
        {
            bool golden = R() < 0.12f;
            moths.Add(new Moth { x = gameW + 20f, y = gameH * 0.12f + R() * gameH * 0.76f, ph = R() * 6.28f, golden = golden, value = golden ? 10 : 2 });
            MothsSpawned++;
        }

        void StepMoths(float s, float nx, float ny)
        {
            if (!Course) mothTimer++;
            if (mothTimer >= mothInterval) { SpawnMoth(); mothTimer = 0; mothInterval = Mathf.Max(120, mothInterval - 1); }
            if (comboT > 0) comboT--; else { Combo = 0; ComboMult = 1; }

            float hx = nx - 14f, hy = ny - 8f, hw = 28f, hh = 16f;
            for (int i = moths.Count - 1; i >= 0; i--)
            {
                var m = moths[i];
                m.ph += 0.04f;
                if (WindActive)
                {
                    float dx = nx - m.x, dy = ny - m.y, d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 5f) { m.x += dx / d * 4f; m.y += dy / d * 3f; }
                }
                else if (MagnetActive)
                {
                    float dx = nx - m.x, dy = ny - m.y, d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 5f) { m.x += dx / d * 5f; m.y += dy / d * 4f; }
                }
                else m.x -= s;

                if (hx < m.x + 12f && hx + hw > m.x - 12f && hy < m.y + 10f && hy + hh > m.y - 10f)
                {
                    comboT = ComboWindow; Combo++;
                    ComboMult = Combo >= 8 ? 4 : Combo >= 5 ? 3 : Combo >= 3 ? 2 : 1;
                    int earned = m.trail ? m.value : m.value * ComboMult;   // trail moths are worth 1 each, so a dense level doesn't flood the wallet
                    RunMoths += earned; MothsCaught++;
                    Popup?.Invoke(m.x, m.y, (Combo >= 3 && !m.trail ? $"x{ComboMult} " : "") + "+" + earned, m.golden);
                    MothCollected?.Invoke(m.x, m.y, m.golden);
                    Removed?.Invoke(m.view); moths.RemoveAt(i);
                    continue;
                }
                if (m.x <= -20f) { Removed?.Invoke(m.view); moths.RemoveAt(i); }
            }
        }

        void SpawnWind() => winds.Add(new Wind { x = gameW + 30f, y = gameH * (0.15f + R() * 0.7f), ph = R() * 6.28f });

        void StepWind(float s, float nx, float ny)
        {
            if (!Course) windTimer++;
            if (windTimer >= windInterval) { SpawnWind(); windTimer = 0; windInterval = 1400 + (int)(R() * 800f); }
            if (windActiveT > 0 && --windActiveT == 0) Toast?.Invoke("Wind faded...");
            for (int i = winds.Count - 1; i >= 0; i--)
            {
                var w = winds[i];
                w.x -= s; w.ph += 0.05f;
                float wy = w.y + Mathf.Sin(w.ph) * 6f;
                if (Mathf.Abs(nx - w.x) < 26f && Mathf.Abs(ny - wy) < 26f)
                {
                    windActiveT = WindDuration;
                    WindGrabbed?.Invoke(w.x, wy);
                    Toast?.Invoke("Wind! Moths fly to you!");
                    Removed?.Invoke(w.view); winds.RemoveAt(i);
                    continue;
                }
                if (w.x < -40f) { Removed?.Invoke(w.view); winds.RemoveAt(i); }
            }
        }

        // ------------------------------------------------------------ Slow-Mo, Ghost and Magnet orbs

        void SpawnPickup(PickupKind k) => pickups.Add(new Pickup { kind = k, x = gameW + 30f, y = gameH * (0.15f + R() * 0.7f), ph = R() * 6.28f });

        void StepPickups(float s, float nx, float ny)
        {
            if (slowT > 0 && --slowT == 0) { Toast?.Invoke("Slow-Mo faded"); PowerFaded?.Invoke(PickupKind.SlowMo); }
            if (magnetT > 0 && --magnetT == 0) { Toast?.Invoke("Magnet faded..."); PowerFaded?.Invoke(PickupKind.Magnet); }

            // Spawning (updatePowerupItems / updateMagnet). Slow-Mo and Ghost only while not already on.
            if (!Course && ++slowSpawnT >= slowEvery && !SlowMo && R() < 0.5f) { SpawnPickup(PickupKind.SlowMo); slowSpawnT = 0; slowEvery = 2000 + (int)(R() * 1200f); }
            if (!Course && ++ghostSpawnT >= ghostEvery && !GhostArmed && R() < 0.4f) { SpawnPickup(PickupKind.Ghost); ghostSpawnT = 0; ghostEvery = 2800 + (int)(R() * 1500f); }
            if (!Course && ++magSpawnT >= magEvery) { SpawnPickup(PickupKind.Magnet); magSpawnT = 0; magEvery = 1800 + (int)(R() * 800f); }

            for (int i = pickups.Count - 1; i >= 0; i--)
            {
                var o = pickups[i];
                o.x -= s; o.ph += o.kind == PickupKind.Ghost ? 0.04f : o.kind == PickupKind.SlowMo ? 0.05f : 0.06f;
                float oy = o.y + o.Bob, reach = o.kind == PickupKind.Magnet ? 22f : 24f;
                if (Mathf.Abs(nx - o.x) < reach && Mathf.Abs(ny - oy) < reach)
                {
                    Activate(o.kind);
                    PickupGrabbed?.Invoke(o.x, oy, o.kind);
                    Removed?.Invoke(o.view); pickups.RemoveAt(i);
                    continue;
                }
                if (o.x < -40f) { Removed?.Invoke(o.view); pickups.RemoveAt(i); }
            }
        }

        /// <summary>Turns a power-up on (an orb grabbed, or a charge tapped on the power-up bar).</summary>
        public void Activate(PickupKind k)
        {
            switch (k)
            {
                case PickupKind.SlowMo: slowT = SlowMoDuration; Toast?.Invoke("Slow-Mo! Time slows!"); break;
                case PickupKind.Ghost: GhostArmed = true; Toast?.Invoke("Ghost! Pass through one obstacle!"); break;
                case PickupKind.Magnet: magnetT = MagnetDuration; Toast?.Invoke("Magnet! Moths pulled to you for 6 seconds!"); break;
            }
        }

        // ------------------------------------------------------------ Infinite Dragonfly and the Lightning Jar

        /// <summary>Puts a Lightning Jar in the air ahead (index8.html spawnInfMoth). Ancient Forest never spawns one by
        /// itself: the HTML game introduces the jar on a later level. The level's test key and later levels call this.</summary>
        public void SpawnJar()
        {
            if (jar != null || Infinite) return;
            jar = new Jar { x = gameW + 40f, y = gameH * (0.4f + R() * 0.2f) };
            Toast?.Invoke("An Infinite Lightning Jar! Catch it!");
        }

        void StepJar(float nx, float ny)
        {
            if (jar == null) return;
            jar.x -= Speed / (Infinite ? 1.35f : 1f); jar.ph += 0.06f;
            float jy = jar.y + jar.Bob;
            if (nx - 20f < jar.x + 20f && nx + 20f > jar.x - 20f && ny - 15f < jy + 20f && ny + 15f > jy - 20f)
            {
                Removed?.Invoke(jar.view); jar = null;
                StartInfinite(60);
                return;
            }
            if (jar.x < -60f) { Removed?.Invoke(jar.view); jar = null; }
        }

        /// <summary>activateInfinite: clears the trees and frogs in the way and turns Nyx Infinite.</summary>
        public void StartInfinite(int minFrames)
        {
            if (Infinite) return;
            infTotal = infT = Mathf.Max(minFrames, Course ? (int)((CourseLength - Dist) / 4f) : TotalFrames - Frame);
            foreach (var o in trees) Smashed?.Invoke(o.Cx, o.Cy);
            foreach (var f in frogs) Smashed?.Invoke(f.x, f.y);
            foreach (var o in trees) Removed?.Invoke(o.view);
            foreach (var f in frogs) Removed?.Invoke(f.view);
            trees.Clear(); frogs.Clear();
            Toast?.Invoke("⚡ INFINITE DRAGONFLY!");
            InfiniteStarted?.Invoke();
        }

        void Smash(float x, float y)
        {
            RunMoths++;
            Popup?.Invoke(x, y, "+1", true);
            Smashed?.Invoke(x, y);
        }

        // ------------------------------------------------------------ wasps and beetles (Flex shoots them)

        void StepFoes(float s, float nx, float ny, List<Vector2> shots)
        {
            float p = Progress;
            if (foeComboT > 0) foeComboT--; else foeCombo = 0;
            if (!Course) foeSpawnT++;
            int every = Mathf.Max(70, Mathf.RoundToInt((150f - p * 70f) / Mathf.Max(0.7f, DiffSpeed)));
            if (Frame > 180 && foeSpawnT >= every)
            {
                foeSpawnT = 0;
                if (FireWorld) foes.Add(PickFireFoe());
                else
                {
                    bool big = R() < 0.25f + p * 0.15f;
                    float y = gameH * (0.15f + R() * 0.62f);
                    foes.Add(new Foe { kind = big ? FoeKind.Beetle : FoeKind.Wasp, x = gameW + 40f, y = y, y0 = y, ph = R() * 6f, hp = big ? 2 : 1, r = big ? 18f : 13f });
                }
            }

            for (int i = foes.Count - 1; i >= 0; i--)
            {
                var e = foes[i];
                e.ph += 0.08f;
                if (e.hurt > 0) e.hurt--;
                if (e.rear) { e.x += 5.2f * (SlowMo ? 0.4f : 1f); e.y = e.y0 + Mathf.Sin(e.ph * 1.6f) * 7f; }
                else if (e.kind == FoeKind.Beetle) { e.x -= s * 0.85f; e.y = e.y0 + Mathf.Sin(e.ph * 0.5f) * 10f; }
                else if (e.kind == FoeKind.Wasp) { e.x -= s * 1.25f; e.y = e.y0 + Mathf.Sin(e.ph) * 34f; }
                else if (e.kind == FoeKind.Owlet) StepOwlet(e, s, nx, ny);
                else if (e.kind == FoeKind.Parrot) { e.x -= s * 1.35f; e.y = e.y0 + Mathf.Sin(e.ph * 0.7f) * 9f; }
                else MoveFireFoe(e, s, nx, ny);
            }

            // Shots: each shot hits one enemy.
            if (shots != null)
                for (int si = shots.Count - 1; si >= 0; si--)
                {
                    var sh = shots[si];
                    for (int i = foes.Count - 1; i >= 0; i--)
                    {
                        var e = foes[i];
                        if (Vector2.Distance(sh, new Vector2(e.x, e.y)) >= e.r + 5f) continue;
                        shots.RemoveAt(si);
                        e.hp--; e.hurt = 8;
                        if (e.hp <= 0)
                        {
                            foeCombo++; foeComboT = 100;
                            int earned = 2 + Mathf.Min(3, foeCombo / 4);   // f3Collect in ffReward
                            RunMoths += earned; MothsCaught++;
                            Popup?.Invoke(e.x, e.y, (foeCombo > 2 ? foeCombo + "x " : "") + (e.beetle ? "CRACK" : e.kind == FoeKind.Owlet ? "HOOT" : "POP") + " +" + earned, false);
                            if (e.kind == FoeKind.Owlet) OwletHit?.Invoke(e.x, e.y);
                            FoeKilled?.Invoke(e.x, e.y, e.beetle);
                            Removed?.Invoke(e.view); foes.RemoveAt(i);
                        }
                        else ArmorHit?.Invoke(e.x, e.y);
                        break;
                    }
                }

            // Touching Nyx (hit box 28 x 16 from (x-14, y-8)).
            float hx = nx - 14f, hy = ny - 8f;
            for (int i = foes.Count - 1; i >= 0; i--)
            {
                var e = foes[i];
                if (Infinite && e.x + e.r > hx && e.x - e.r < hx + 28f && e.y + e.r > hy && e.y - e.r < hy + 16f)
                {
                    Smash(e.x, e.y);
                    Removed?.Invoke(e.view); foes.RemoveAt(i);
                    continue;
                }
                if (Invincible <= 0 && !GhostArmed && !Infinite && e.x + e.r > hx && e.x - e.r < hx + 28f && e.y + e.r > hy && e.y - e.r < hy + 16f)
                {
                    Removed?.Invoke(e.view); foes.RemoveAt(i);
                    LoseLife(e.kind.ToString().ToLowerInvariant());
                    continue;
                }
                if ((e.x < -60f && !e.rear) || (e.rear && e.x > gameW + 60f) || e.dead) { Removed?.Invoke(e.view); foes.RemoveAt(i); }
            }
        }

        // ------------------------------------------------------------ hits

        void CheckTreesAndFrogs(float nx, float ny)
        {
            float hw = t.hitbox.x, hh = t.hitbox.y, hx = nx - hw / 2f, hy = ny - hh / 2f;
            if (Infinite)
            {
                // Infinite Nyx bursts through trees and frogs; the floor and ceiling only stop her.
                for (int i = trees.Count - 1; i >= 0; i--)
                    if (TreeHit(trees[i], hx, hy, hw, hh)) { Smash(trees[i].Cx, ny); Removed?.Invoke(trees[i].view); trees.RemoveAt(i); }
                for (int i = frogs.Count - 1; i >= 0; i--)
                    if (Mathf.Abs(nx - frogs[i].x) < 18f && Mathf.Abs(ny - frogs[i].y) < 18f) { Smash(frogs[i].x, frogs[i].y); Removed?.Invoke(frogs[i].view); frogs.RemoveAt(i); }
                return;
            }
            if (Invincible > 0) return;
            if (Rise > 0.25f) return;                         // above the treetops nothing hurts
            if ((hy < 0f && !Course) || hy + hh > gameH - 4f) { LoseLife("floor"); return; }   // in a course the wind may press her against the top
            for (int i = trees.Count - 1; i >= 0; i--)
            {
                var o = trees[i];
                if (!TreeHit(o, hx, hy, hw, hh)) continue;
                if (GhostArmed)
                {
                    // Ghost: phase through this tree (it is gone) and the charge is used up.
                    GhostArmed = false;
                    GhostUsed?.Invoke(o.Cx, o.Cy);
                    Toast?.Invoke("Ghost mode used!");
                    Removed?.Invoke(o.view); trees.RemoveAt(i);
                    return;
                }
                LoseLife("tree"); return;
            }
            foreach (var f in frogs) if (Mathf.Abs(nx - f.x) < 18f && Mathf.Abs(ny - f.y) < 18f) { LoseLife("frog"); return; }
        }

        bool OutOfPlay(float ny) { float hh = t.hitbox.y, hy = ny - hh / 2f; return hy < 0f || hy + hh > gameH - 4f; }

        /// <summary>Something outside the rules (a boss) hit Nyx. Ignored while invincible or Infinite.</summary>
        public bool TryHurt(string why)
        {
            if (Infinite || Invincible > 0) return false;
            LoseLife(why);
            return true;
        }

        /// <summary>Moths earned outside the rules (blocking boss feathers).</summary>
        public void AddMoths(int n) { RunMoths += n; }

        /// <summary>Lives and moths carried back from the boss chase scene.</summary>
        public void Restore(int lives, int moths) { Lives = Mathf.Max(1, lives); RunMoths = moths; }

        void LoseLife(string why)
        {
            if (God) { Invincible = (int)(t.invincibleFrames * Difficulty.Safe); return; }
            Lives--;
            NoDamage = false;
            Invincible = (int)(t.invincibleFrames * Difficulty.Safe);
            Hurt?.Invoke(why);
            if (Course && Lives > 0) sendBack = true;
        }

        // ------------------------------------------------------------ end of level

        public bool Cleared => !Boss && Lives > 0 && (Course ? Dist >= CourseLength : Frame >= TotalFrames);
        public bool Dead => Lives <= 0;

        /// <summary>calcStars: 3 = 60%+ of moths and never hit, 2 = 30%+, else 1.</summary>
        public int Stars
        {
            get
            {
                float ratio = MothsSpawned > 0 ? MothsCaught / (float)MothsSpawned : 0f;
                if (ratio >= 0.6f && NoDamage) return 3;
                return ratio >= 0.3f ? 2 : 1;
            }
        }

        public void ClearAll()
        {
            foreach (var o in trees) Removed?.Invoke(o.view);
            foreach (var o in foes) Removed?.Invoke(o.view);
            foreach (var o in frogs) Removed?.Invoke(o.view);
            foreach (var o in moths) Removed?.Invoke(o.view);
            foreach (var o in winds) Removed?.Invoke(o.view);
            foreach (var o in pickups) Removed?.Invoke(o.view);
            foreach (var o in hazards) Removed?.Invoke(o.view);
            foreach (var o in enemyShots) Removed?.Invoke(o.view);
            hazards.Clear(); enemyShots.Clear();
            ClearCourse();
            if (jar != null) { Removed?.Invoke(jar.view); jar = null; }
            trees.Clear(); foes.Clear(); frogs.Clear(); moths.Clear(); winds.Clear(); pickups.Clear();
        }
    }
}
