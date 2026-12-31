using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Who lives on level 2's beach: crabs that lift a claw for a full second before they throw sand (no buckets here, one hit), gulls whose shadow you see on the sand before they dive,
    /// and Tumble, once, floating by in a swimming ring. The crab is made of parts that turn; build part 4 puts buckets on the same one.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Crab: how far he notices you, seconds the claw is up, seconds between throws (easy, normal, hard), how close the sand has to land to hurt, how fast he walks sideways.</summary>
        const float CrabSees = 19f, CrabLift = 1.0f, SandHurts = 1.2f, CrabPace = 2.6f; static float CrabRest => Difficulty.Of(3.2f, 2.3f, 1.6f);
        /// <summary>Gull: seconds the shadow follows you, seconds it stands still before the dive ends there, how close hurts.</summary>
        const float GullShadow = 1.3f, GullWarn = 0.75f, GullHurts = 1.3f;
        /// <summary>With a bucket: seconds he stands there shocked, how fast he runs to get it back. A guard's spade: how near it hurts.</summary>
        const float ShockTime = 1.0f, ShockSafe = 0.4f, FetchPace = 4.4f, SpadeHurts = 2.9f;
        /// <summary>Waves per second.</summary>
        const float SurfOften = 0.19f;
        /// <summary>z, side, 1 = only on Normal and Hard.</summary>
        static readonly float[][] CrabSpots = { new[] { 33f, 0f, 0f }, new[] { 49f, -4f, 0f }, new[] { 52f, 3f, 1f }, new[] { 84f, -4f, 0f }, new[] { 88f, 4f, 0f }, new[] { 95f, 0f, 1f }, new[] { 124f, -4f, 0f }, new[] { 128f, 4f, 0f }, new[] { 133f, 0f, 1f }, new[] { 156f, 3f, 0f }, new[] { 159f, -4f, 1f } };
        /// <summary>Where a gull has a go at you (z), and whether it's only on Normal and Hard.</summary>
        static readonly float[][] GullSpots = { new[] { 72f, 0f }, new[] { 100f, 1f }, new[] { 122f, 0f }, new[] { 150f, 1f } };

        // ---------------------------------------------------------------- the crab

        class CrabView
        {
            public Transform root, body; public readonly Transform[] face = new Transform[2], arm = new Transform[2], claw = new Transform[2], thumb = new Transform[2], legs = new Transform[2]; public Transform ball, bucket, spade;
            /// <summary>walk: how far he has gone (legs), lift: 0 to 1, the claw with the sand (side 0 or 1), snap: 0 to 1, stretch: 1 = normal height, shock: eyes wide.</summary>
            public void Pose(float walk, float lift, int side, float snap, float stretch, float shock, float t)
            {
                body.localPosition = new Vector3(0f, 0.52f * stretch + 0.03f * Mathf.Sin(t * 5f), 0f); body.localScale = new Vector3(2f - stretch, stretch, 2f - stretch); body.localRotation = Quaternion.Euler(-10f * lift, 0f, 5f * Mathf.Sin(walk * 4f));
                for (int i = 0; i < 2; i++) { float up = i == side ? lift : 0.22f * lift, open = i == side ? 34f * snap : 12f * snap; face[i].localScale = Vector3.one * (1f + 0.35f * shock); face[i].localRotation = Quaternion.Euler(-9f * lift, 0f, 5f * Mathf.Sin(t * 2.1f + i)); arm[i].localRotation = Quaternion.Euler(0f, -28f * up, 58f * up + 4f * Mathf.Sin(t * 3f + i * 2f)); claw[i].localRotation = Quaternion.Euler(Mathf.Lerp(-28f, 14f, up), 14f * (1f - up), 8f - 50f * up); thumb[i].localRotation = Quaternion.Euler(0f, 0f, open); legs[i].localRotation = Quaternion.Euler(0f, 14f * Mathf.Sin(walk * 7f + i * 2.6f), 7f * Mathf.Sin(walk * 7f + 1.5f + i * 2.6f)); }
            }
        }
        CrabView MakeCrab(string bucket = null, bool spade = false)
        {
            var v = new CrabView { root = new GameObject("Crab").transform }; v.root.SetParent(beachRoot.transform, false); Transform Node(string n, Transform up, Vector3 at, float mirror = 1f) { var t = new GameObject(n).transform; t.SetParent(up, false); t.localPosition = at; t.localScale = new Vector3(mirror, 1f, 1f); return t; }
            Transform PartOf(string model, Transform up) { var g = Spawn(model, Vector3.zero, Quaternion.identity, 1f, beachMat); var t = g.transform; Quaternion q = t.localRotation; Vector3 s = t.localScale; t.SetParent(up, false); t.localPosition = Vector3.zero; t.localRotation = q; t.localScale = s; return t; }
            v.body = Node("body", v.root, new Vector3(0f, 0.52f, 0f)); PartOf("CrabBody", v.body);
            for (int i = 0; i < 2; i++) { var half = Node("side", v.body, Vector3.zero, i == 0 ? -1f : 1f); v.face[i] = Node("eye", half, new Vector3(0.21f, 0.30f, -0.44f)); PartOf("CrabFace", v.face[i]); v.arm[i] = Node("arm", half, new Vector3(0.60f, 0.02f, -0.22f)); PartOf("CrabArm", v.arm[i]); v.claw[i] = Node("claw", v.arm[i], new Vector3(0.31f, 0.12f, -0.30f)); PartOf("CrabClaw", v.claw[i]); v.thumb[i] = Node("thumb", v.claw[i], new Vector3(-0.13f, 0.37f, 0f)); PartOf("CrabThumb", v.thumb[i]); v.legs[i] = Node("legs", half, Vector3.zero); PartOf("CrabLegs", v.legs[i]); }
            v.ball = PartOf("CrabSandball", v.root); v.ball.gameObject.SetActive(false); if (bucket != null) { v.bucket = PartOf("CrabBucket" + bucket, v.root); v.bucket.gameObject.SetActive(false); } if (spade) { v.spade = PartOf("CrabSpade", v.claw[1]); v.spade.localPosition = new Vector3(0.02f, 0.30f, -0.12f); v.spade.localRotation = Quaternion.Euler(30f, 0f, 0f) * v.spade.localRotation; } return v;
        }

        enum Crab_ { Away, Walk, Lift, Throw, Shock, Fetch, Out }
        class BeachCrab { public Vector3 home, at, aim; public float yaw, t, walk, dir = 1f, wait, gone, spin, turn; public int side, push; public bool extra, told, tunnel; public Crab_ s; public CrabView v;
            // Build part 4: buckets, spades, and floors that are not the sand.
            public bool castle, guard, bucketOn, hid; public string bucket; public float a0, a, rad, floor, bucketT; public Vector3 bucketFrom, bucketTo; }
        readonly List<BeachCrab> shoreCrabs = new List<BeachCrab>(); class SandBall { public Vector3 from, to; public float t, time; public Transform view; public Renderer ring; public bool on; } readonly List<SandBall> sandBalls = new List<SandBall>();
        class Gull { public Vector3 from, to, at; public float t, yaw; public int s; public Transform root, left, right, shade; } Gull gull; readonly bool[] gullDone = new bool[8]; readonly List<Gull> farGulls = new List<Gull>(); Transform swimRing; OwletView bather; float batheT, surfT; bool batheTold;

        Material softDark; Transform SoftSpot(string n) { if (softDark == null) softDark = new Material(shadow.GetComponent<Renderer>().sharedMaterial) { color = new Color(0.06f, 0.05f, 0.10f, 0.62f) }; var q = Quad(n, 1f, softDark); q.SetParent(beachRoot.transform, false); q.gameObject.SetActive(false); return q; }
        Gull MakeGull(float size)
        {
            var g = new Gull { root = new GameObject("Gull").transform }; g.root.SetParent(beachRoot.transform, false); Transform P(string m, Transform up) { var t = Spawn(m, Vector3.zero, Quaternion.identity, 1f, beachMat).transform; Quaternion q = t.localRotation; Vector3 s = t.localScale; t.SetParent(up, false); t.localPosition = Vector3.zero; t.localRotation = q; t.localScale = s; return t; }
            P("GullBody", g.root); for (int i = 0; i < 2; i++) { var w = new GameObject("wing").transform; w.SetParent(g.root, false); w.localPosition = new Vector3(i == 0 ? -0.12f : 0.12f, 0.08f, 0.1f); w.localScale = new Vector3(i == 0 ? -1f : 1f, 1f, 1f); var hinge = new GameObject("hinge").transform; hinge.SetParent(w, false); P("GullWing", hinge); if (i == 0) g.left = hinge; else g.right = hinge; } g.root.localScale = Vector3.one * size; return g;
        }
        static void Flap(Gull g, float deg) { g.left.localRotation = g.right.localRotation = Quaternion.Euler(0f, 0f, deg); }

        void BuildBeachLife()
        {
            foreach (var q in CrabSpots) { var c = new BeachCrab { home = BP(BeachRoute.On(q[0], q[1])), extra = q[2] > 0f, v = MakeCrab() }; c.v.root.gameObject.SetActive(false); shoreCrabs.Add(c); }
            for (int i = 0; i < 6; i++) { var b = new SandBall { view = Spawn("CrabSandball", Vector3.zero, Quaternion.identity, 1.15f, beachMat).transform }; b.view.SetParent(beachRoot.transform, true); b.ring = fx.Glow(beachRoot.transform, Color.black, 1f); b.view.gameObject.SetActive(false); b.ring.enabled = false; sandBalls.Add(b); }
            gull = MakeGull(1.35f); gull.shade = SoftSpot("Gull's shadow"); for (int i = 0; i < 5; i++) farGulls.Add(MakeGull(1.2f));
            swimRing = PutB("SwimRing", Vector3.zero, 0f, 1.25f, beachMat); bather = new OwletView(transform, true, fx); Dress_(bather); bather.root.name = "Tumble in his ring"; bather.root.SetParent(beachRoot.transform, true);
        }
        void ClearBeachLife() { foreach (var b in sandBalls) { b.on = false; b.view.gameObject.SetActive(false); b.ring.enabled = false; } }
        /// <summary>Everybody back in his place. The marks are what FIRE aims at; leaving the level removes them.</summary>
        void ResetBeachLife()
        {
            ClearBeachLife(); marks.RemoveAll(m => m.view != null && m.view.name == "Crab" || m.view != null && m.view == gull.root); float from = point.at.z; foreach (var c in shoreCrabs)
            {
                c.s = Crab_.Away; c.at = c.home; c.v.root.gameObject.SetActive(false); c.a = c.a0; c.bucketOn = c.bucket != null; c.bucketT = 9f; if (c.castle) c.rad = c.floor > 1f ? 15.1f : 8f; if (c.v.bucket != null) c.v.bucket.gameObject.SetActive(false); if (c.tunnel != tunnelOn) { c.gone = 1f; continue; } if (!tunnelOn && beachLamp && c.home.z < point.at.z || !tunnelOn && topLamp) { c.gone = 1f; continue; } c.gone = 0f; var k = c; marks.Add(new Mark { pos = c.home + Vector3.up * 0.6f, r = 1.0f, inside = true, foe = true, view = c.v.root, live = () => k.s != Crab_.Away && k.s != Crab_.Out, hit = (p, d) => HitCrab(k, d) }); if (c.hid) c.gone = 1f;
            }
            marks.Add(new Mark { r = 1.2f, inside = true, foe = true, view = gull.root, live = () => gull.s == 2 || gull.s == 3, hit = (p, d) => { gull.s = 4; gull.t = 0f; gull.from = gull.at; gull.to = gull.at + new Vector3(-26f, 20f, 14f); fx.Play("Gull", 0.8f, 0.1f); fx.Burst(gull.at, Color.white, 24, 4f, 0.3f, 0.9f); Moths(3, gull.at); CountWin(gull.at); } });
            gull.s = 0; gull.root.gameObject.SetActive(false); gull.shade.gameObject.SetActive(false); for (int i = 0; i < gullDone.Length; i++) gullDone[i] = false; if (!beachLamp) { batheT = -1f; batheTold = false; } ResetRocks(); ResetSand();
        }

        void StepBeachLife(float dt, Vector3 l, bool foot)
        {
            float T = Time.time; surfT -= dt; if (surfT <= 0f) { surfT = 1f / SurfOften; BeachRoute.Way(l.z, out float cx, out _, out _); fx.Play("Surf", 0.42f * Mathf.Clamp01(1.25f - (l.x - cx + 14f) / 40f), 0.08f); }
            int busy = 0; foreach (var c in shoreCrabs) if (c.s == Crab_.Lift) busy++; foreach (var c in shoreCrabs) StepBeachCrab(c, dt, foot, ref busy); StepSandBalls(dt, foot); StepGull(dt, l, foot); StepBather(dt, l);
            for (int i = 0; i < farGulls.Count; i++) { var g = farGulls[i]; float a = T * (0.16f + 0.03f * i) + i * 1.9f, r = 16f + 7f * i; Vector3 mid_ = BP(new Vector3(-26f + 9f * (i % 3), 19f + 3.5f * i, l.z + 46f + 13f * (i % 4))); Vector3 p = mid_ + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(T * 0.7f + i) * 1.2f, Mathf.Sin(a) * r); g.root.SetPositionAndRotation(p, Quaternion.LookRotation(new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a))) * Quaternion.Euler(0f, 0f, 16f)); float beat = Mathf.Repeat(T * 0.31f + i * 0.37f, 1f); Flap(g, beat < 0.35f ? 30f * Mathf.Sin(T * 13f) : 9f); }
        }

        float CrabGround(BeachCrab c) => c.castle ? BeachRoute.O.y + BeachRoute.CastleY + c.floor : BeachRoute.O.y + BeachRoute.Ground(c.at.x - BeachRoute.O.x, c.at.z - BeachRoute.O.z);
        /// <summary>Between the camera and Flex, or right in front of the camera? There a crab would cover the picture and the buttons (P, Dec 31). out: how far he is in front of the camera, and to its right.</summary>
        bool InTheWay(Vector3 p, Vector3 me, float spare, out float ahead, out float right)
        {
            Vector3 eye = cam.transform.position, f = cam.transform.forward; f.y = 0f; f.Normalize(); Vector3 q = p - eye; ahead = Vector3.Dot(q, f); right = q.x * f.z - q.z * f.x; float he = Vector3.Dot(me - eye, f);
            return ahead < he - spare && ahead > -2.5f && Mathf.Abs(right) < Mathf.Max(0f, ahead) * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect + 1.7f && p.y - eye.y < 2f;
        }
        /// <summary>He hurries sideways out of the picture, as crabs do, and doesn't throw meanwhile.</summary>
        bool StepAside(BeachCrab c, Vector3 me, float dt)
        {
            if (!InTheWay(c.at, me, 0.9f, out _, out float right)) return false; if (c.castle) return true;
            Vector3 f = cam.transform.forward; Vector3 side = new Vector3(f.z, 0f, -f.x).normalized * (right < 0f ? -1f : 1f), next = c.at + side * 7.5f * dt; float g = BeachRoute.O.y + BeachRoute.Ground(next.x - BeachRoute.O.x, next.z - BeachRoute.O.z); if (g > BeachRoute.O.y - 0.6f && Mathf.Abs(g - c.at.y) < 1.2f) { next.y = g; solids.Push(ref next, 0.7f, 1f); c.at = next; } c.walk += 7.5f * dt; return true;
        }
        /// <summary>Not drawn while he would still cover the lower part of the screen.</summary>
        void Seen(BeachCrab c, Vector3 me) { bool show = !InTheWay(c.at, me, 1.8f, out _, out _); if (c.v.root.gameObject.activeSelf != show) c.v.root.gameObject.SetActive(show); }
        void StepBeachCrab(BeachCrab c, float dt, bool foot, ref int busy)
        {
            if (c.castle && c.s == Crab_.Away && (!shore.gateOpen || (Me - c.home).sqrMagnitude > 42f * 42f)) return;
            Vector3 me = Me, d = me - c.at; float far = new Vector2(d.x, d.z).magnitude; if (c.s == Crab_.Away) { if (c.push > 0 && (shellS != Big_Shell.Push || pushWaves < c.push)) return; if (c.gone > 0f || c.extra && Difficulty.Level == 0 || Mathf.Abs(me.z - c.home.z) > 60f) return; c.s = Crab_.Walk; c.at = c.home; c.wait = 0.6f + 0.3f * (c.home.z % 3f); c.yaw = 0f; c.v.root.gameObject.SetActive(true); }
            else if (c.s != Crab_.Out && Mathf.Abs(me.z - c.home.z) > 75f) { c.s = Crab_.Away; c.v.root.gameObject.SetActive(false); return; }
            c.t += dt; var v = c.v; bool close = foot && far < CrabSees && Mathf.Abs(d.y) < 4.5f; float snap = 0f, lift = 0f, shock = 0f, stretch = 1f; foreach (var m in marks) if (m.view == v.root) m.pos = c.at + Vector3.up * 0.6f;
            if (c.s != Crab_.Out && c.s != Crab_.Fetch && c.s != Crab_.Shock) { float want = Bearing(c.at, me) + 180f; if (close || far < 32f) c.yaw = Mathf.MoveTowardsAngle(c.yaw, want, 200f * dt); }
            void Sidle(float pace)
            {
                if (c.castle)
                {
                    // Round the ring: always sideways, never far from his place. A guard stays between you and the way on.
                    Vector3 along = new Vector3(-Mathf.Sin(c.a), 0f, Mathf.Cos(c.a)); float sign = Mathf.Sign(Vector3.Dot(along, Quaternion.Euler(0f, c.yaw, 0f) * Vector3.right)) * c.dir, wide = c.floor > 1f ? 0.20f : 0.55f; if (Mathf.Abs(c.a - c.a0) > wide && Mathf.Sign(c.a - c.a0) == sign) { c.dir = -c.dir; sign = -sign; } c.a += sign * pace * dt / c.rad; if (c.guard && close) { float pr = new Vector2(me.x - BeachRoute.O.x - BeachRoute.CastleX, me.z - BeachRoute.O.z - BeachRoute.CastleZ).magnitude; c.rad = Mathf.MoveTowards(c.rad, Mathf.Clamp(pr, 13.9f, 16.2f), 1.6f * dt); } c.at = BP(BeachRoute.InCastle(c.a, c.rad, c.floor)); c.walk += pace * dt; return;
                }
                Vector3 side = Quaternion.Euler(0f, c.yaw, 0f) * Vector3.right * c.dir, next = c.at + side * pace * dt, l = next - BeachRoute.O, touch = next; if (solids.Push(ref touch, 0.7f, 1f) && Vector3.Dot(touch - next, side) < 0f) { c.dir = -c.dir; return; } BeachRoute.Way(l.z, out float cx, out _, out float w); float g = BeachRoute.Ground(l.x, l.z); if ((next - c.home).magnitude > 4.5f && Vector3.Dot(side, next - c.home) > 0f || !c.tunnel && Mathf.Abs(l.x - cx) > w || Mathf.Abs(BeachRoute.O.y + g - c.at.y) > 1.2f) { c.dir = -c.dir; return; } next.y = BeachRoute.O.y + g; c.at = next; c.walk += pace * dt;
            }
            switch (c.s)
            {
                case Crab_.Walk: if (c.guard) { Sidle(close ? CrabPace * 0.5f : CrabPace * 0.35f); c.wait -= dt; if (close && far < 3.6f && Mathf.Abs(d.y) < 2f && c.wait <= 0f && safeT <= 0.2f) { c.s = Crab_.Lift; c.t = 0f; c.side = 1; fx.Play("Snap", 0.6f, 0.1f); } break; } Sidle(close ? CrabPace : CrabPace * 0.6f); c.wait -= dt; snap = Mathf.Repeat(c.t, 1.7f) < 0.22f ? 1f : 0f; if (close && c.wait <= 0f && busy < (Difficulty.Level == 2 ? 2 : 1) && safeT <= 0.4f && far > 2.2f) { busy++; c.s = Crab_.Lift; c.t = 0f; c.side = 1 - c.side; fx.Play("Snap", 0.5f, 0.1f); } break;
                case Crab_.Lift: lift = Mathf.SmoothStep(0f, 1f, c.t / 0.35f); snap = c.t > 0.45f && Mathf.Repeat(c.t, 0.24f) < 0.12f ? 1f : 0f; if (c.t > 0.5f && c.t - dt <= 0.5f) fx.Play("Snap", 0.8f, 0.05f); stretch = 1f + 0.07f * lift; if (c.t >= CrabLift) { c.s = Crab_.Throw; c.t = 0f; if (c.guard) { fx.Play("Whoosh", 0.8f, 0.05f); fx.Burst(c.at - Quaternion.Euler(0f, c.yaw, 0f) * Vector3.forward * 1.8f + Vector3.up * 0.2f, new Color(0.96f, 0.84f, 0.55f), 20, 4f, 0.32f, 0.5f); shake = 0.2f; if (foot && mode == Mode.Walk && far < SpadeHurts && d.y < 1.2f && d.y > -1.5f && !noHurt && safeT <= 0f) { Hurt("Bonk!"); Vector3 off = new Vector3(d.x, 0f, d.z).normalized; walk.Velocity = new Vector2(off.x, off.z) * 9f; } } else ThrowSand(c, me); } break;
                case Crab_.Throw: lift = 1f - Mathf.SmoothStep(0f, 1f, c.t / 0.18f); stretch = 1f - 0.12f * Mathf.Sin(Mathf.Clamp01(c.t / 0.4f) * Mathf.PI); if (c.t > 0.45f) { c.s = Crab_.Walk; c.t = 0f; c.wait = CrabRest * (0.85f + 0.3f * Mathf.Repeat(c.home.x, 1f)); } break;
                case Crab_.Shock: shock = 1f; stretch = 1f + 0.10f * Mathf.Sin(c.t * 34f) * Mathf.Exp(-c.t * 3f); lift = 0.5f; if (c.t > ShockTime) { c.s = c.guard ? Crab_.Walk : Crab_.Fetch; c.t = 0f; c.wait = 0.8f; } break;
                case Crab_.Fetch:
                {
                    // Sideways to his bucket, as quick as he can, and back on with it.
                    Vector3 to = c.bucketTo - c.at; to.y = 0f; if (to.magnitude < 0.7f) { c.bucketOn = true; c.s = Crab_.Walk; c.t = 0f; c.wait = 0.9f; fx.Play("Kong", 0.35f, 0.1f); fx.Play("Pop", 0.6f); break; } if (c.t > 7f) { c.s = Crab_.Walk; c.t = 0f; break; } if (c.castle) { float want = Mathf.Atan2(c.bucketTo.z - BeachRoute.O.z - BeachRoute.CastleZ, c.bucketTo.x - BeachRoute.O.x - BeachRoute.CastleX), da = Mathf.Repeat(want - c.a + Mathf.PI, 2f * Mathf.PI) - Mathf.PI; c.a += Mathf.Clamp(da, -FetchPace * dt / c.rad, FetchPace * dt / c.rad); c.rad = Mathf.MoveTowards(c.rad, new Vector2(c.bucketTo.x - BeachRoute.O.x - BeachRoute.CastleX, c.bucketTo.z - BeachRoute.O.z - BeachRoute.CastleZ).magnitude, 2f * dt); c.at = BP(BeachRoute.InCastle(c.a, c.rad, c.floor)); } else { c.at += to.normalized * FetchPace * dt; c.at.y = CrabGround(c); }
                    c.walk += FetchPace * dt; c.yaw = Mathf.MoveTowardsAngle(c.yaw, Bearing(Vector3.zero, to) + 90f, 500f * dt); break;
                }
                case Crab_.Out:
                    // Thrown up, over on his back, legs in the air, and gone into the sand.
                    Seen(c, me); shock = 1f; float u = Mathf.Clamp01(c.t / 0.55f), g0 = CrabGround(c); c.at += c.aim * dt * (1f - u); c.walk += dt * 9f; float down = Mathf.Clamp01((c.t - 1.1f) / 0.35f); v.root.SetPositionAndRotation(new Vector3(c.at.x, g0 + 2.1f * 4f * u * (1f - u) + 0.95f * u - 1.4f * down, c.at.z), Quaternion.Euler(0f, c.yaw + 200f * u, 180f * u)); v.Pose(c.walk, 0.4f, c.side, 1f, 1f, shock, c.t * 3f); v.ball.gameObject.SetActive(false); StepBucket(c, dt); if (c.t > 1.5f) { fx.Burst(new Vector3(c.at.x, g0 + 0.2f, c.at.z), new Color(0.96f, 0.86f, 0.6f), 16, 2.5f, 0.3f, 0.5f); c.s = Crab_.Away; c.gone = 1f; v.root.gameObject.SetActive(false); } return;
            }
            if (StepAside(c, me, dt)) { lift = 0f; if (c.s == Crab_.Lift || c.s == Crab_.Throw) { c.s = Crab_.Walk; c.t = 0f; } c.wait = Mathf.Max(c.wait, 0.8f); } Seen(c, me);
            v.root.SetPositionAndRotation(c.at, Quaternion.Euler(0f, c.yaw, 0f)); v.Pose(c.walk, lift, c.side, snap, stretch, shock, c.t + c.home.z); StepBucket(c, dt); bool ball = c.s == Crab_.Lift && c.t > 0.18f && !c.guard; v.ball.gameObject.SetActive(ball); if (ball) { v.ball.position = v.claw[c.side].TransformPoint(new Vector3(0f, 0.98f, 0f)); v.ball.localScale = Vector3.one * Mathf.Clamp01((c.t - 0.18f) / 0.4f); }
            // On him from above beats him; from the side he is just solid.
            if (!foot || mode != Mode.Walk || far > 1.35f || Mathf.Abs(d.y) > 1.7f) return; if (!walk.OnGround && walk.VY < -1f && d.y > 0.45f) { walk.Launch(9.5f); HitCrab(c, Vector3.down); return; } if (d.y < 0.9f && far < 1.15f) { Vector3 o = far > 0.05f ? new Vector3(d.x, 0f, d.z) / far : Vector3.back; walk.Position += o * (1.15f - far); }
        }
        /// <summary>The first hit knocks his bucket off (kong!) and he stands there shocked; without it one hit is enough.</summary>
        void HitCrab(BeachCrab c, Vector3 dir)
        {
            if (c.s == Crab_.Out || c.s == Crab_.Away || c.s == Crab_.Shock && c.t < ShockSafe) return; if (!c.bucketOn) { BeatCrab(c, dir); return; } c.bucketOn = false; c.s = Crab_.Shock; c.t = 0f; c.bucketT = 0f; c.bucketFrom = c.v.bucket.position; fightT = 4f; fx.Play("Kong", 1f, 0.06f); fx.Burst(c.bucketFrom + Vector3.up * 0.4f, Gold, 18, 4f, 0.28f, 0.5f);
            if (c.castle) { float s = (c.home.x * 7.3f) % 1f > 0f ? 1f : -1f, a = c.a + s * 3.2f / c.rad; if (Mathf.Abs(a - c.a0) > 0.45f) a = c.a - s * 3.2f / c.rad; c.bucketTo = BP(BeachRoute.InCastle(a, Mathf.Clamp(c.rad, 14f, 16f) * (c.floor > 1f ? 1f : 0f) + (c.floor > 1f ? 0f : c.rad), c.floor)); } else { dir.y = 0f; Vector3 to = c.at + (dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.forward) * 3.2f; to.y = BeachRoute.O.y + BeachRoute.Ground(to.x - BeachRoute.O.x, to.z - BeachRoute.O.z); solids.Push(ref to, 0.7f, 1f); c.bucketTo = to; }
        }
        void StepBucket(BeachCrab c, float dt)
        {
            if (c.v.bucket == null) return; c.v.bucket.gameObject.SetActive(c.s != Crab_.Out || c.t < 1.1f); if (c.bucketOn) { c.v.bucket.SetPositionAndRotation(c.v.body.TransformPoint(new Vector3(0f, 0.26f, 0.06f)), c.v.body.rotation); return; }
            c.bucketT += dt; float u = Mathf.Clamp01(c.bucketT / 0.75f); Vector3 p = Vector3.Lerp(c.bucketFrom, c.bucketTo, u) + Vector3.up * 3.4f * 4f * u * (1f - u); c.v.bucket.SetPositionAndRotation(p, Quaternion.Euler(720f * u * (1f - u * 0.5f), 60f + 300f * u, u < 1f ? 90f * u : 0f)); if (u >= 1f && c.bucketT - dt < 0.75f) fx.Play("Kong", 0.4f, 0.15f);
        }
        void BeatCrab(BeachCrab c, Vector3 dir)
        {
            if (c.s == Crab_.Out || c.s == Crab_.Away) return; c.s = Crab_.Out; c.t = 0f; dir.y = 0f; c.aim = dir.normalized * 4f; save.creatures++; AmmoBit(c.at + Vector3.up); fightT = 4f; CountHit(c, c.at); CountWin(c.at); if (JarOn) Longer(); AddSoul(c.at + Vector3.up * 0.8f, false, false); Moths(2, c.at + Vector3.up); fx.Play("Pop", 0.9f, 0.12f); fx.Play("Snap", 0.5f, 0.2f); fx.Burst(c.at + Vector3.up * 0.6f, new Color(1f, 0.7f, 0.5f), 20, 3.6f, 0.3f, 0.55f); sinceHeart++; if (hearts < maxHearts && sinceHeart >= 5) { sinceHeart = 0; Drop(PickKind.Heart, Gun.None, 0, c.at + Vector3.up * 0.8f); }
        }

        // ---------------------------------------------------------------- sand

        void ThrowSand(BeachCrab c, Vector3 me)
        {
            SandBall b = null; foreach (var q in sandBalls) if (!q.on) { b = q; break; } if (b == null) return; Vector3 to = me + new Vector3(walk.Velocity.x, 0f, walk.Velocity.y) * 0.30f; to.y = solids.Floor(to.x, to.z, me.y + 0.5f); b.on = true; b.t = 0f; b.from = c.v.claw[c.side].TransformPoint(new Vector3(0f, 0.98f, 0f)); b.to = to; b.time = 0.72f + 0.018f * (to - b.from).magnitude; b.view.gameObject.SetActive(true); b.ring.enabled = true; fx.Play("Whoosh", 0.45f, 0.15f);
        }
        void StepSandBalls(float dt, bool foot)
        {
            foreach (var b in sandBalls)
            {
                if (!b.on) continue; b.t += dt; float u = Mathf.Clamp01(b.t / b.time); Vector3 p = Vector3.Lerp(b.from, b.to, u) + Vector3.up * 3.2f * 4f * u * (1f - u); b.view.position = p; b.view.Rotate(300f * dt, 200f * dt, 0f); if (Mathf.Repeat(b.t, 0.05f) < dt) fx.Mote(p, Vector3.down, new Color(0.96f, 0.84f, 0.55f), 0.3f, 0.4f);
                b.ring.transform.SetPositionAndRotation(b.to + Vector3.up * 0.12f, Quaternion.LookRotation(Vector3.down, Vector3.forward)); b.ring.transform.localScale = Vector3.one * Mathf.Lerp(4.2f, 2.6f, u); LevelFx.SetGlow(b.ring, new Color(1f, 0.38f, 0.22f) * (0.55f + 0.5f * u)); if (u < 1f) continue;
                b.on = false; b.view.gameObject.SetActive(false); b.ring.enabled = false; fx.Play("Pop", 0.5f, 0.25f); fx.Burst(b.to + Vector3.up * 0.2f, new Color(0.96f, 0.84f, 0.55f), 26, 4.2f, 0.35f, 0.6f); Vector3 d = Me - b.to; if (foot && mode == Mode.Walk && !noHurt && safeT <= 0f && new Vector2(d.x, d.z).magnitude < SandHurts && d.y < 1.1f && d.y > -1.5f) Hurt("Sand!");
            }
        }

        // ---------------------------------------------------------------- the gull: a shadow, then the dive

        void StepGull(float dt, Vector3 l, bool foot)
        {
            var g = gull; if (g.s == 0) { if (!foot || !walk.OnGround || inBlack != null) return; for (int i = 0; i < GullSpots.Length; i++) { if (gullDone[i] || l.z < GullSpots[i][0] || l.z > GullSpots[i][0] + 14f || GullSpots[i][1] > 0f && Difficulty.Level == 0) continue; gullDone[i] = true; g.s = 1; g.t = 0f; g.to = Me; fx.Play("Gull", 0.8f, 0.05f); return; } return; }
            g.t += dt; Vector3 me = Me; foreach (var m in marks) if (m.view == g.root) m.pos = g.at; float k;
            if (g.s == 1) { Vector3 want = me + new Vector3(walk.Velocity.x, 0f, walk.Velocity.y) * 0.25f; g.to = Vector3.Lerp(g.to, want, 1f - Mathf.Exp(-6f * dt)); if (g.t > GullShadow) { g.s = 2; g.t = 0f; g.to.y = solids.Floor(g.to.x, g.to.z, me.y + 0.6f); g.from = g.to + new Vector3(-9f, 15f, 15f); g.at = g.from; fx.Play("Gull", 0.9f, 0.1f); } }
            if (g.s == 1 || g.s == 2) { k = g.s == 1 ? 0.35f + 0.35f * Mathf.Clamp01(g.t / GullShadow) : 0.7f + 0.3f * Mathf.Clamp01(g.t / GullWarn); Vector3 on = g.to; on.y = solids.Floor(on.x, on.z, me.y + 0.6f) + 0.09f; g.shade.gameObject.SetActive(true); g.shade.position = on; g.shade.localScale = new Vector3(3.6f, 1f, 1.9f) * k * (g.s == 1 ? 1f + 0.12f * Mathf.Sin(g.t * 16f) : 1f); } else g.shade.gameObject.SetActive(false);
            if (g.s == 1) { g.root.gameObject.SetActive(false); return; } g.root.gameObject.SetActive(true); Vector3 was = g.at;
            if (g.s == 2) { k = Mathf.Clamp01(g.t / GullWarn); g.at = Vector3.Lerp(g.from, g.to + Vector3.up * 0.7f, k * k); Flap(g, -34f); if (k >= 1f) { g.s = 3; g.t = 0f; g.from = g.at; fx.Play("Whoosh", 0.7f, 0.1f); fx.Burst(g.to + Vector3.up * 0.2f, new Color(0.96f, 0.86f, 0.6f), 22, 4f, 0.35f, 0.6f); Vector3 d = me - g.to; if (foot && mode == Mode.Walk && !noHurt && safeT <= 0f && new Vector2(d.x, d.z).magnitude < GullHurts && Mathf.Abs(d.y) < 1.7f) Hurt("Watch the shadow!"); } }
            else { k = Mathf.Clamp01(g.t / 1.5f); Vector3 end = g.s == 4 ? g.to : g.from + new Vector3(-16f, 17f, -20f); g.at = Vector3.Lerp(g.from, end, k) + Vector3.down * 1.2f * Mathf.Sin(Mathf.Min(1f, k * 3f) * Mathf.PI) * (g.s == 3 ? 0.3f : 0f); Flap(g, 38f * Mathf.Sin(g.t * 20f)); if (k >= 1f) { g.s = 0; g.root.gameObject.SetActive(false); } }
            Vector3 go = g.at - was; if (go.sqrMagnitude > 1e-5f) g.root.rotation = Quaternion.LookRotation(go) * Quaternion.Euler(0f, 0f, g.s == 4 ? g.t * 500f * Mathf.Clamp01(1f - g.t) : 0f); g.root.position = g.at;
        }

        // ---------------------------------------------------------------- Tumble, much too relaxed

        /// <summary>How high the water stands here now: the same sum as in RealmShore.shader.</summary>
        static float SeaAt(float x, float z)
        {
            float g = BeachRoute.Ground(x, z), t = Time.timeSinceLevelLoad * SurfOften * 6.2832f, s = Mathf.Clamp01(Mathf.Sin(g * 2.2f - t + Mathf.Sin((z + BeachRoute.O.z) * 0.05f) * 0.8f) * 0.5f + 0.5f); s *= s; s *= s; return 0.17f * Mathf.Sin(t + 0.6f) + 0.55f * s * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-4.2f, -2.2f, g)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.05f, -0.75f, g));
        }
        void StepBather(float dt, Vector3 l)
        {
            if (batheT < 0f && l.z > 58f && l.z < 100f) batheT = 0f; bool on = batheT >= 0f && batheT < 46f; bather.root.gameObject.SetActive(on); swimRing.gameObject.SetActive(on); if (!on) return; batheT += dt; float T = Time.time, z = 79f + batheT * 1.15f; BeachRoute.Way(z, out float cx, out _, out _); Vector3 p = BP(new Vector3(cx - 19f, SeaAt(cx - 19f, z) + 0.10f, z)); float turn = T * 13f, rock = 5f * Mathf.Sin(T * 1.7f + 0.6f);
            swimRing.SetPositionAndRotation(p + Vector3.up * 0.06f, Quaternion.Euler(rock, turn, 0f)); float wave = Mathf.Repeat(T, 6f) < 1.4f ? 95f + 30f * Mathf.Sin(T * 9f) : 26f + 4f * Mathf.Sin(T * 1.2f); bather.Pose(p + Vector3.down * 0.28f, 1.05f, 0f, 0f, wave, 1f + 0.02f * Mathf.Sin(T * 1.7f)); bather.root.rotation = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(-24f + rock, 180f, 0f); foreach (var r in bather.root.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (!batheTold && batheT > 1.2f && !Talking && fightT <= 1f && film == null && l.z > 62f && l.z < 104f) { batheTold = true; Say("Flex", "Is that Tumble?"); Say("Nyx", "Don't wave. He'll wave back and fall in."); }
        }
    }
}
