using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    public enum Obj3DKind { Root, Ring, Moth, Target, Fork, Chest, Thorn, Rock, Log, Branch, Fish, Gate, Spire, Birds, Pod, RaceGate, Web, Acorn, Orb, Lantern }

    public class Obj3D
    {
        public Obj3DKind kind;
        public float z, x, y;      // ring and moth position
        public float angle, nx, ny, offset; // root: crossing bar along angle, at offset along its normal
        public bool golden, done, collected;
        public bool alive = true; // targets
        public float z1;            // fork: the split runs from z to z1
        public bool axisX;          // fork: the divider splits left/right (true) or up/down (false)
        public int good;            // fork: which side (+1 / -1) holds the chest
        public bool bumped, told;
        public float r, ph;         // river: rock radius; fish leap phase 0..1
        public int dir;             // river: fish leaps left (-1) or right (+1)
        public bool gateRing;       // river: the ring inside a waterfall's opening
        public bool small;          // climb: a thin branch beside a web
        public Transform view;
    }

    /// <summary>
    /// 3D flight, step for step the same as index8.html f3Update() and f3Build() for the base
    /// tunnel (no mode). Steering offset (OX, OY) is set by the input; Nyx eases toward it.
    /// </summary>
    public class NyxFlight3D
    {
        const float Dt = 1f / 60f;
        readonly Flight3DTuning t;
        System.Random rng;

        public float CamZ, CamX, CamY, PX, PY, VX, OX, OY;
        public float Progress; // 0..1 over the level (HTML colorP)
        public float Built;
        public int Rings;
        /// <summary>Hollow Tree Run's 'fork' style (index8.html F3 mode 'fork'): every third ring the tree splits.</summary>
        public bool ForkMode;
        int forkCount;
        /// <summary>Lava Tube Run's 'deliver' style (index8.html F3 mode 'deliver'): of every three rings, the first becomes an
        /// ember to pick up and the third a lantern to fly it through. Getting hit drops the ember.</summary>
        public bool DeliverMode;
        public bool Carry;
        public int Lit;
        int deliverCount;
        public System.Action ForkAhead;
        public readonly List<Obj3D> Objects = new List<Obj3D>();

        public class Shot { public float x, y, z; public Transform view; }
        public readonly List<Shot> Shots = new List<Shot>();
        public System.Action<Shot> ShotSpawned, ShotRemoved;

        public System.Action<Obj3D> Spawned;
        public System.Action<Obj3D> Removed;

        public NyxFlight3D(Flight3DTuning tuning) { t = tuning; }

        // ---------------------------------------------------------------- Giant Tree Climb (index8.html clInit / clSpawn / clUpdate)

        /// <summary>
        /// Giant Tree Climb: the camera orbits a giant trunk while climbing. Objects sit at an angle round the trunk (o.angle)
        /// and a height (o.y, up is +). Nyx flies at radius ClimbRF; the stick moves her up/down and a little round the trunk.
        /// </summary>
        public bool Climb;
        public const float ClimbRT = 80f, ClimbD = 260f, ClimbRF = 135f, ClimbAP = -0.2f;
        public float ClimbAng, ClimbY, ClimbW = 0.5f, ClimbVY = 55f, ClimbNextA = 1.4f, LevelDuration = 75f;
        public float? ClimbEndY;
        public float ClimbPA => ClimbAng + ClimbAP + OX / 42f * 0.42f;
        public float ClimbPY => ClimbY - OY / 42f * 125f;

        void ClimbSpawn(float prog)
        {
            float A = ClimbNextA, dtA = (A - (ClimbAng + ClimbAP)) / ClimbW, bas = ClimbY + ClimbVY * dtA, r = Rnd();
            void Moths(float off) { for (int k = 1; k <= 2; k++) Add(new Obj3D { kind = Obj3DKind.Moth, angle = A + k * 0.13f, y = bas + off, golden = k == 2 && Rnd() < 0.12f }); }
            if (r < 0.38f)
            {
                // A pair of branches with a gap to fly through.
                float g = (Rnd() * 2f - 1f) * 75f, half = 78f - prog * 18f;
                Add(new Obj3D { kind = Obj3DKind.Branch, angle = A, y = bas + g + half + 10f });
                Add(new Obj3D { kind = Obj3DKind.Branch, angle = A, y = bas + g - half - 10f });
                if (Rnd() < 0.5f) Add(new Obj3D { kind = Obj3DKind.Branch, angle = A, y = bas + g + half + 130f });
                Add(new Obj3D { kind = Obj3DKind.Ring, angle = A, y = bas + g });
                if (Rnd() < 0.6f) Moths(g);
            }
            else if (r < 0.62f)
            {
                float off = (Rnd() * 2f - 1f) * 85f, ro = off > 0f ? off - 95f : off + 95f;
                Add(new Obj3D { kind = Obj3DKind.Branch, angle = A, y = bas + off });
                Add(new Obj3D { kind = Obj3DKind.Ring, angle = A, y = bas + ro });
                if (Rnd() < 0.6f) Moths(ro);
            }
            else if (r < 0.84f)
            {
                float wo = (Rnd() * 2f - 1f) * 60f, wro = wo > 0f ? wo - 110f : wo + 110f;
                Add(new Obj3D { kind = Obj3DKind.Web, angle = A, y = bas + wo });
                Add(new Obj3D { kind = Obj3DKind.Branch, angle = A, y = bas + wo + 52f, small = true });
                Add(new Obj3D { kind = Obj3DKind.Branch, angle = A, y = bas + wo - 52f, small = true });
                Add(new Obj3D { kind = Obj3DKind.Ring, angle = A, y = bas + wro });
                if (Rnd() < 0.6f) Moths(wro);
            }
            else
            {
                // Falling acorns: aimed to cross Nyx's height when she gets there.
                for (int k = 0; k < 3; k++)
                {
                    float aA = A + k * 0.24f, adt = (aA - (ClimbAng + ClimbAP)) / ClimbW, tgt = ClimbY + ClimbVY * adt + (Rnd() * 2f - 1f) * 90f;
                    Add(new Obj3D { kind = Obj3DKind.Acorn, angle = aA, y = tgt + 120f * adt, ph = 120f });
                }
                Add(new Obj3D { kind = Obj3DKind.Ring, angle = A + 0.36f, y = bas + (Rnd() * 2f - 1f) * 60f });
            }
            ClimbNextA += 0.9f - prog * 0.22f;
        }

        void StepClimb(List<Obj3D> hits, List<Obj3D> collected)
        {
            float prog = Mathf.Min(1f, Progress);
            ClimbW = 0.5f * (1f + prog * 0.25f) * SpeedMultiplier; ClimbVY = 55f * (1f + prog * 0.25f) * SpeedMultiplier;
            ClimbAng += ClimbW * Dt; ClimbY += ClimbVY * Dt;
            if (prog < 0.9f) while (ClimbNextA < ClimbAng + 2.3f) ClimbSpawn(prog);
            if (ClimbEndY == null && prog > 0.78f) ClimbEndY = ClimbY + ClimbVY * (1f - prog) * LevelDuration - 110f;
            float PA = ClimbPA, PYc = ClimbPY;
            foreach (var o in Objects)
            {
                if (o.kind == Obj3DKind.Acorn) o.y -= o.ph * Dt;
                if (o.done || o.angle > PA) continue;
                o.done = true;
                float dh = Mathf.Abs(o.y - PYc);
                if (o.kind == Obj3DKind.Ring) { if (dh < 22f) { Rings++; o.collected = true; collected.Add(o); } }
                else if (o.kind == Obj3DKind.Moth) { if (dh < 18f) { o.collected = true; collected.Add(o); } }
                else if ((o.kind == Obj3DKind.Branch && dh < (o.small ? 13f : 17f)) || (o.kind == Obj3DKind.Web && dh < 40f) || (o.kind == Obj3DKind.Acorn && dh < 17f)) hits.Add(o);
            }
            for (int i = Objects.Count - 1; i >= 0; i--)
                if (Objects[i].angle < ClimbAng - 1.6f) { Removed?.Invoke(Objects[i]); Objects.RemoveAt(i); }
        }

        // ---------------------------------------------------------------- Treetop Sky Race (index8.html skInit / skBuild / skUpdate)

        /// <summary>Treetop Sky Race: open sky above the forest roof (HTML SK_CY). y measured down; the canopy is at SkyCanopyY.</summary>
        public bool Sky;
        public float SpeedMultiplier = 1f;   // level spd3D
        public const float SkyCanopyY = 60f;
        public static float SkyX(float z) => Mathf.Sin(z * 0.0012f) * 110f + Mathf.Sin(z * 0.0031f) * 30f;
        public float SkySpeed => 300f * SpeedMultiplier * (1f + Mathf.Min(1f, Progress) * 0.22f);

        void BuildSky()
        {
            float prog = Mathf.Min(1f, Progress), gap = 300f - prog * 70f;
            while (Built < CamZ + t.buildAhead + 200f)
            {
                float z = Built, c = SkyX(z), r = Rnd(), sx = c, sh = 60f;
                if (r < 0.3f)
                {
                    // Tall tree spires poking out of the canopy, in a row to one side.
                    int n = 1 + (prog > 0.3f ? 1 : 0) + (Rnd() < 0.3f ? 1 : 0); float side = Rnd() < 0.5f ? -1f : 1f;
                    for (int k = 0; k < n; k++) Add(new Obj3D { kind = Obj3DKind.Spire, z = z + k * 30f, x = c + side * (5f + k * 42f), y = 70f + Rnd() * 55f });
                    sx = c - side * 60f; sh = 45f;
                }
                else if (r < 0.5f)
                {
                    int dir = Rnd() < 0.5f ? -1 : 1; float bh = 30f + Rnd() * 60f;
                    Add(new Obj3D { kind = Obj3DKind.Birds, z = z, dir = dir, y = bh });
                    sh = bh > 60f ? bh - 40f : bh + 40f;
                }
                else if (r < 0.7f)
                {
                    float ps = Rnd() < 0.5f ? -1f : 1f;
                    for (int p = 0; p < 3; p++) Add(new Obj3D { kind = Obj3DKind.Pod, z = z + p * 45f, x = c + ps * (30f + Rnd() * 50f), y = 25f + Rnd() * 80f, ph = Rnd() * 6f });
                    sx = c - ps * 45f; sh = 60f;
                }
                else
                {
                    float gh = 35f + Rnd() * 55f, gx = c + (Rnd() * 2f - 1f) * 40f;
                    Add(new Obj3D { kind = Obj3DKind.RaceGate, z = z, x = gx, y = gh });
                    Add(new Obj3D { kind = Obj3DKind.Ring, z = z, x = gx, y = SkyCanopyY - gh, gateRing = true });
                    Built += gap; continue;
                }
                float rz = z + gap * 0.55f;
                Add(new Obj3D { kind = Obj3DKind.Ring, z = rz, x = sx, y = SkyCanopyY - sh });
                if (Rnd() < 0.6f)
                    for (int m = 1; m <= 2; m++) Add(new Obj3D { kind = Obj3DKind.Moth, z = rz + m * 50f, x = sx, y = SkyCanopyY - sh, golden = m == 2 && Rnd() < 0.12f });
                Built += gap;
            }
        }

        /// <summary>Bird b (0..2) of a flock: they cross the race left-to-right or back as the flock's phase runs 0..1.</summary>
        public static Vector2 BirdPos(Obj3D o, int b)
        {
            float bx = SkyX(o.z) + o.dir * (-140f + o.ph * 280f);
            return new Vector2(bx - o.dir * b * 16f, o.y + (b % 2) * 10f);   // y = height above the canopy
        }

        /// <summary>Gate rings count double in the race (HTML GATE +2).</summary>
        public int RingValue(Obj3D o) => Sky && o.gateRing ? 2 : 1;

        void StepSky(List<Obj3D> hits, List<Obj3D> collected)
        {
            float spd = SkySpeed;
            CamZ += spd * Dt;
            BuildSky();
            float pz = CamZ + t.nyxDistance, c = SkyX(pz);
            float h = 14f + (1f - (OY + 42f) / 84f) * 104f;   // 14 to 118 above the canopy
            float tx = c + OX / 42f * 95f, ty = SkyCanopyY - h, k = Mathf.Min(1f, Dt * 7f), opx = PX;
            PX += (tx - PX) * k; PY += (ty - PY) * k; VX = (PX - opx) / Dt;
            CamX += ((PX * 0.6f + c * 0.4f) - CamX) * Mathf.Min(1f, Dt * 4f);
            CamY += ((PY - 16f) - CamY) * Mathf.Min(1f, Dt * 4f);   // HTML 28 above; lower for the bigger Nyx model
            float ph = SkyCanopyY - PY;
            foreach (var o in Objects)
            {
                if (o.kind == Obj3DKind.Birds) o.ph = Mathf.Clamp01(1f - (o.z - pz + 80f) / 200f);
                if (o.kind == Obj3DKind.Pod) o.ph += Dt;
                if (o.done || o.z > pz || o.z < pz - spd * Dt * 1.6f) continue;
                o.done = true;
                bool hit = false;
                switch (o.kind)
                {
                    case Obj3DKind.Ring:
                        if (Dist(PX - o.x, PY - o.y) < (o.gateRing ? 22f : 16f)) { Rings++; o.collected = true; collected.Add(o); }
                        continue;
                    case Obj3DKind.Moth:
                        if (Dist(PX - o.x, PY - o.y) < 13f) { o.collected = true; collected.Add(o); }
                        continue;
                    case Obj3DKind.Spire: { float dx = Mathf.Abs(PX - o.x); hit = (dx < 10f && ph < o.y - 10f) || Dist(PX - o.x, ph - o.y) < 26f; break; }
                    case Obj3DKind.Birds:
                        for (int b = 0; b < 3; b++) { var bp = BirdPos(o, b); if (Dist(PX - bp.x, ph - bp.y) < 14f) hit = true; }
                        break;
                    case Obj3DKind.Pod: hit = Dist(PX - o.x, ph - (o.y + Mathf.Sin(o.ph) * 6f)) < 13f; break;
                }
                if (hit) hits.Add(o);
            }
            for (int i = Objects.Count - 1; i >= 0; i--)
                if (Objects[i].z <= CamZ - 20f) { Removed?.Invoke(Objects[i]); Objects.RemoveAt(i); }
        }

        // ---------------------------------------------------------------- River Rapids (index8.html rvInit / rvBuild / rvUpdate)

        /// <summary>River Rapids: open air, Nyx skims a winding river. y is height above the water, measured down from it (HTML RV_WY).</summary>
        public bool River;
        public const float RiverWaterY = 40f, RiverHalfWidth = 95f;
        public static float RiverX(float z) => Mathf.Sin(z * 0.0018f) * 90f + Mathf.Sin(z * 0.0006f) * 70f;
        public float RiverSpeed => 270f * (1f + Mathf.Min(1f, Progress) * 0.22f);

        void BuildRiver()
        {
            float prog = Mathf.Min(1f, Progress), gap = 330f - prog * 80f;
            while (Built < CamZ + t.buildAhead + 200f)
            {
                float z = Built, c = RiverX(z), r = Rnd(), safeX = c, safeH = 40f;
                if (r < 0.24f)
                {
                    float off = (Rnd() < 0.5f ? -1f : 1f) * (25f + Rnd() * 30f);
                    Add(new Obj3D { kind = Obj3DKind.Rock, z = z, x = c + off, r = 20f + Rnd() * 8f });
                    if (Rnd() < 0.5f) Add(new Obj3D { kind = Obj3DKind.Rock, z = z + 40f, x = c - off * 0.9f, r = 16f });
                    safeX = c - off * 0.3f; safeH = 55f;
                }
                else if (r < 0.42f) { Add(new Obj3D { kind = Obj3DKind.Log, z = z }); safeH = 60f; }
                else if (r < 0.58f) { Add(new Obj3D { kind = Obj3DKind.Branch, z = z }); safeH = 16f; }
                else if (r < 0.76f)
                {
                    int dir = Rnd() < 0.5f ? -1 : 1;
                    Add(new Obj3D { kind = Obj3DKind.Fish, z = z, dir = dir });
                    if (Rnd() < 0.5f && prog > 0.3f) Add(new Obj3D { kind = Obj3DKind.Fish, z = z + 70f, dir = -dir });
                    safeH = 20f; safeX = c;
                }
                else
                {
                    // Waterfall gate: fly through the opening (the ring sits in it).
                    float gx = c + (Rnd() * 2f - 1f) * 45f, gh = 22f + Rnd() * 40f;
                    Add(new Obj3D { kind = Obj3DKind.Gate, z = z, x = gx, y = gh });
                    Add(new Obj3D { kind = Obj3DKind.Ring, z = z, x = gx, y = RiverWaterY - gh, gateRing = true });
                    Built += gap; continue;
                }
                float rz = z + gap * 0.5f;
                Add(new Obj3D { kind = Obj3DKind.Ring, z = rz, x = safeX, y = RiverWaterY - safeH });
                if (Rnd() < 0.6f)
                    for (int k = 1; k <= 2; k++)
                    {
                        float mz = rz + k * 50f;
                        Add(new Obj3D { kind = Obj3DKind.Moth, z = mz, x = RiverX(mz) + (safeX - c) * 0.5f, y = RiverWaterY - safeH, golden = k == 2 && Rnd() < 0.12f });
                    }
                Built += gap;
            }
        }

        /// <summary>Where a leaping fish is (HTML: arcs across the river over its leap phase).</summary>
        public static Vector2 FishPos(Obj3D o)
        {
            float c = RiverX(o.z);
            return new Vector2(c + o.dir * (-RiverWaterY * 1.5f + o.ph * RiverWaterY * 3f), RiverWaterY - Mathf.Sin(o.ph * Mathf.PI) * 50f);
        }

        void StepRiver(List<Obj3D> hits, List<Obj3D> collected)
        {
            float spd = RiverSpeed;
            CamZ += spd * Dt;
            BuildRiver();
            float pz = CamZ + t.nyxDistance, c = RiverX(pz);
            // Stick left/right moves across the river; up/down sets the height (8 to 80 above the water).
            float h = 8f + (1f - (OY + 42f) / 84f) * 72f;
            float tx = c + OX / 42f * 78f, ty = RiverWaterY - h, k = Mathf.Min(1f, Dt * 7f), opx = PX;
            PX += (tx - PX) * k; PY += (ty - PY) * k; VX = (PX - opx) / Dt;
            CamX += ((PX * 0.6f + c * 0.4f) - CamX) * Mathf.Min(1f, Dt * 4f);
            CamY += ((PY - 14f) - CamY) * Mathf.Min(1f, Dt * 4f);   // HTML: 26 above; our Nyx model is bigger, so the camera sits a little lower to keep her on screen
            float ph = RiverWaterY - PY;   // Nyx's height above the water
            foreach (var o in Objects)
            {
                if (o.kind == Obj3DKind.Fish) o.ph = Mathf.Clamp01(1f - (o.z - pz + 60f) / 160f);
                if (o.done || o.z > pz || o.z < pz - spd * Dt * 1.6f) continue;
                o.done = true;
                float dxp = PX - (o.kind == Obj3DKind.Rock ? o.x : c);
                bool hit = false;
                switch (o.kind)
                {
                    case Obj3DKind.Ring:
                        if (Dist(PX - o.x, PY - o.y) < (o.gateRing ? 20f : 16f)) { Rings++; o.collected = true; collected.Add(o); }
                        continue;
                    case Obj3DKind.Moth:
                        if (Dist(PX - o.x, PY - o.y) < 13f) { o.collected = true; collected.Add(o); }
                        continue;
                    case Obj3DKind.Rock: hit = Mathf.Abs(dxp) < o.r + 5f && ph < o.r * 1.35f; break;
                    case Obj3DKind.Log: hit = ph < 38f; break;
                    case Obj3DKind.Branch: hit = ph > 34f; break;
                    case Obj3DKind.Fish: { var f = FishPos(o); hit = Dist(PX - f.x, PY - f.y) < 16f; break; }
                    case Obj3DKind.Gate: hit = Dist(PX - o.x, ph - o.y) > 24f; break;
                }
                if (hit) hits.Add(o);
            }
            for (int i = Objects.Count - 1; i >= 0; i--)
                if (Objects[i].z <= CamZ - 20f) { Removed?.Invoke(Objects[i]); Objects.RemoveAt(i); }
        }

        float Rnd() => (float)rng.NextDouble();

        public void Reset(int seed)
        {
            rng = new System.Random(seed);
            CamZ = 0f; OX = 0f; OY = 0f;
            PX = TunnelPath.X(t.nyxDistance); PY = TunnelPath.Y(t.nyxDistance);
            CamX = PX; CamY = PY; VX = 0f; Progress = 0f; Rings = 0;
            foreach (var o in Objects) Removed?.Invoke(o);
            Objects.Clear();
            foreach (var sh in Shots) ShotRemoved?.Invoke(sh);
            Shots.Clear();
            Built = t.firstObjectZ; forkCount = 0; skipRootsUntil = 0f; deliverCount = 0; Carry = false; Lit = 0;
            if (Climb) { ClimbAng = 0f; ClimbY = 0f; ClimbNextA = 1.4f; ClimbW = 0.5f; ClimbVY = 55f; ClimbEndY = null; OX = 0f; OY = 0f; }
            if (Sky)
            {
                Built = 420f;
                PX = SkyX(t.nyxDistance); PY = SkyCanopyY - 60f; CamX = PX; CamY = PY - 24f;
                OY = (1f - (60f - 14f) / 104f) * 84f - 42f;   // start 60 above the canopy
            }
            if (River)
            {
                Built = 420f;
                PX = RiverX(t.nyxDistance); PY = RiverWaterY - 40f; CamX = PX; CamY = PY - 22f;
                OY = 0f;   // middle height
            }
        }

        public float Speed => t.speed * (1f + Mathf.Min(1f, Progress) * t.speedRamp);

        void Build()
        {
            float prog = Mathf.Min(1f, Progress);
            while (Built < CamZ + t.buildAhead + 200f)
            {
                float z = Built, a = Rnd() * 3.1416f;
                float nx = Mathf.Cos(a + 1.5708f), ny = Mathf.Sin(a + 1.5708f), d = 10f + Rnd() * 12f;
                if (z > skipRootsUntil) Add(new Obj3D { kind = Obj3DKind.Root, z = z, angle = a, nx = nx, ny = ny, offset = d });
                if (prog > 0.45f && Rnd() < 0.35f + prog * 0.3f)
                {
                    float a2 = a + 1.2f + Rnd() * 0.7f;
                    float d2 = -(14f + Rnd() * 8f) * (Rnd() < 0.5f ? 1f : -1f);
                    Add(new Obj3D { kind = Obj3DKind.Root, z = z + t.gap * 0.25f, angle = a2, nx = Mathf.Cos(a2 + 1.5708f), ny = Mathf.Sin(a2 + 1.5708f), offset = d2 });
                }
                float rz = z + t.gap * 0.5f;
                var ringKind = Obj3DKind.Ring;
                if (DeliverMode) { int q = ++deliverCount % 3; ringKind = q == 1 ? Obj3DKind.Orb : q == 0 ? Obj3DKind.Lantern : Obj3DKind.Ring; }
                Add(new Obj3D { kind = ringKind, z = rz, x = TunnelPath.X(rz) - nx * t.ringOffset, y = TunnelPath.Y(rz) - ny * t.ringOffset });
                if (ForkMode && ++forkCount % 3 == 0 && rz > 600f) AddFork(rz);
                if (Rnd() < 0.6f)
                {
                    for (int k = 1; k <= 2; k++)
                    {
                        float mz = rz + k * 55f, f = t.ringOffset - k * 9f;
                        Add(new Obj3D { kind = Obj3DKind.Moth, z = mz, x = TunnelPath.X(mz) - nx * f, y = TunnelPath.Y(mz) - ny * f, golden = k == 2 && Rnd() < 0.12f });
                    }
                }
                if (Rnd() < t.targetChance)
                {
                    float tz = z + t.gap * 0.78f, ta = Rnd() * 6.2832f, tr = Rnd() * t.targetSpread;
                    Add(new Obj3D { kind = Obj3DKind.Target, z = tz, x = TunnelPath.X(tz) + Mathf.Cos(ta) * tr, y = TunnelPath.Y(tz) + Mathf.Sin(ta) * tr });
                }
                Built += t.gap * (1f - prog * 0.18f);
            }
        }

        void Add(Obj3D o) { Objects.Add(o); Spawned?.Invoke(o); }

        /// <summary>The tree splits: a divider wall, a chest down the good side, three thorn pods down the other (HTML f3Build 'fork').</summary>
        void AddFork(float rz)
        {
            float z0 = rz + t.gap * 0.35f, z1 = z0 + t.gap * 1.1f;
            bool ax = Rnd() < 0.6f; int good = Rnd() < 0.5f ? 1 : -1;
            float zm = (z0 + z1) / 2f, off = 28f;
            // Roots inside the split would block a side completely: clear them (HTML filters them out).
            for (int i = Objects.Count - 1; i >= 0; i--)
            {
                var o = Objects[i];
                if (o.kind == Obj3DKind.Root && o.z > z0 - 60f && o.z < z1 + 60f) { Removed?.Invoke(o); Objects.RemoveAt(i); }
            }
            Add(new Obj3D { kind = Obj3DKind.Fork, z = z0, z1 = z1, axisX = ax, good = good });
            Add(new Obj3D { kind = Obj3DKind.Chest, z = zm, x = TunnelPath.X(zm) + (ax ? good * off : 0f), y = TunnelPath.Y(zm) + (ax ? 0f : good * off) });
            for (int k = 0; k < 3; k++)
            {
                float tz = z0 + (z1 - z0) * (0.2f + k * 0.3f);
                Add(new Obj3D { kind = Obj3DKind.Thorn, z = tz,
                    x = TunnelPath.X(tz) + (ax ? -good * off : (k - 1) * 16f),
                    y = TunnelPath.Y(tz) + (ax ? (k - 1) * 16f : -good * off) });
            }
            skipRootsUntil = Mathf.Max(skipRootsUntil, z1 + 60f);
        }
        float skipRootsUntil;

        /// <summary>One step. Returns objects Nyx passed this step that hit her or were collected.</summary>
        public void Step(List<Obj3D> hitRoots, List<Obj3D> collected)
        {
            if (River) { StepRiver(hitRoots, collected); return; }
            if (Sky) { StepSky(hitRoots, collected); return; }
            if (Climb) { StepClimb(hitRoots, collected); return; }
            float spd = Speed;
            CamZ += spd * Dt;
            Build();
            float pz = CamZ + t.nyxDistance, ccx = TunnelPath.X(pz), ccy = TunnelPath.Y(pz);
            float k = Mathf.Min(1f, Dt * t.followRate), opx = PX;
            PX += (ccx + OX - PX) * k;
            PY += (ccy + OY - PY) * k;
            VX = (PX - opx) / Dt;
            float kc = Mathf.Min(1f, Dt * t.cameraFollowRate), w = t.cameraNyxWeight;
            // Inside a split the camera stays on Nyx's side, so the divider isn't filling the view.
            foreach (var o in Objects) if (o.kind == Obj3DKind.Fork && pz > o.z - 120f && pz < o.z1 + 60f) { w = 0.95f; kc = Mathf.Min(1f, Dt * t.cameraFollowRate * 2f); break; }
            CamX += ((PX * w + ccx * (1f - w)) - CamX) * kc;
            CamY += ((PY * w + ccy * (1f - w) - t.cameraLift) - CamY) * kc;

            foreach (var o in Objects)
            {
                if (o.kind != Obj3DKind.Fork || pz < o.z || pz > o.z1) continue;
                float dv = o.axisX ? PX - ccx : PY - ccy;
                if (!o.told) { o.told = true; ForkAhead?.Invoke(); }
                if (Mathf.Abs(dv) < 10f)
                {
                    if (!o.bumped) { o.bumped = true; hitRoots.Add(o); }
                    // Bounce off the divider toward the nearer side.
                    if (o.axisX) OX += (dv >= 0f ? 1f : -1f) * 10f; else OY += (dv >= 0f ? 1f : -1f) * 10f;
                    SetOffset(OX, OY);
                }
            }
            foreach (var o in Objects)
            {
                if (o.kind == Obj3DKind.Target || o.kind == Obj3DKind.Fork) continue; // targets are shot, not flown into
                if (o.done || o.z > pz || o.z < pz - spd * Dt * 1.6f) continue;
                o.done = true;
                if (o.kind == Obj3DKind.Ring)
                {
                    if (Dist(PX - o.x, PY - o.y) < t.ringRadius) { Rings++; o.collected = true; collected.Add(o); }
                }
                else if (o.kind == Obj3DKind.Moth)
                {
                    if (Dist(PX - o.x, PY - o.y) < t.mothRadius) { o.collected = true; collected.Add(o); }
                }
                else if (o.kind == Obj3DKind.Chest)
                {
                    if (Dist(PX - o.x, PY - o.y) < 20f) { o.collected = true; collected.Add(o); }
                }
                else if (o.kind == Obj3DKind.Orb)
                {
                    if (!Carry && Dist(PX - o.x, PY - o.y) < 16f) { Carry = true; o.collected = true; collected.Add(o); }
                }
                else if (o.kind == Obj3DKind.Lantern)
                {
                    // Reported either way: lit (collected) if Nyx brought an ember, otherwise a reminder.
                    if (Dist(PX - o.x, PY - o.y) < 18f) { if (Carry) { Carry = false; Lit++; o.collected = true; } collected.Add(o); }
                }
                else if (o.kind == Obj3DKind.Thorn)
                {
                    if (Dist(PX - o.x, PY - o.y) < 13f) hitRoots.Add(o);
                }
                else
                {
                    float cx = TunnelPath.X(o.z), cy = TunnelPath.Y(o.z);
                    float dd = (PX - cx) * o.nx + (PY - cy) * o.ny - o.offset;
                    if (Mathf.Abs(dd) < t.rootHalfWidth + t.rootHitPadding) hitRoots.Add(o);
                }
            }
            for (int i = Objects.Count - 1; i >= 0; i--)
            {
                if ((Objects[i].kind == Obj3DKind.Fork ? Objects[i].z1 : Objects[i].z) <= CamZ - 20f) { Removed?.Invoke(Objects[i]); Objects.RemoveAt(i); }
            }
        }

        /// <summary>Flex fires straight ahead from Nyx (HTML: {x: px, y: py - 3, z: camZ + DIST + 4}).</summary>
        public void FireShot()
        {
            var sh = new Shot { x = PX, y = PY - 3f, z = CamZ + t.nyxDistance + 4f };
            Shots.Add(sh);
            ShotSpawned?.Invoke(sh);
        }

        /// <summary>Move shots forward and hit target bugs. Returns targets destroyed this step.</summary>
        public void StepShots(List<Obj3D> destroyed)
        {
            for (int i = Shots.Count - 1; i >= 0; i--)
            {
                var sh = Shots[i];
                sh.z += t.shotSpeed * Dt;
                bool hit = false;
                foreach (var o in Objects)
                {
                    if (o.kind != Obj3DKind.Target || !o.alive) continue;
                    if (Mathf.Abs(o.z - sh.z) < t.shotHitDepth && Dist(o.x - sh.x, o.y - sh.y) < t.shotHitRadius)
                    {
                        o.alive = false; destroyed.Add(o); hit = true; break;
                    }
                }
                if (hit || sh.z > CamZ + t.buildAhead) { ShotRemoved?.Invoke(sh); Shots.RemoveAt(i); }
            }
        }

        static float Dist(float x, float y) => Mathf.Sqrt(x * x + y * y);

        /// <summary>Drag steering (f3PtrMove): start offset + finger movement, clamped to a circle.</summary>
        public void SetOffset(float ox, float oy)
        {
            float l = Dist(ox, oy);
            if (l > t.maxOffset) { ox *= t.maxOffset / l; oy *= t.maxOffset / l; }
            OX = ox; OY = oy;
        }
    }
}
