using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    public enum Obj3DKind { Root, Ring, Moth, Target, Fork, Chest, Thorn }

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
        public System.Action ForkAhead;
        public readonly List<Obj3D> Objects = new List<Obj3D>();

        public class Shot { public float x, y, z; public Transform view; }
        public readonly List<Shot> Shots = new List<Shot>();
        public System.Action<Shot> ShotSpawned, ShotRemoved;

        public System.Action<Obj3D> Spawned;
        public System.Action<Obj3D> Removed;

        public NyxFlight3D(Flight3DTuning tuning) { t = tuning; }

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
            Built = t.firstObjectZ; forkCount = 0; skipRootsUntil = 0f;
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
                Add(new Obj3D { kind = Obj3DKind.Ring, z = rz, x = TunnelPath.X(rz) - nx * t.ringOffset, y = TunnelPath.Y(rz) - ny * t.ringOffset });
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
