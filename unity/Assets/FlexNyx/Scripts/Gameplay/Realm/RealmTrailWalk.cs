using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>Level 1, the first half: the mossy path, the old mill stream with the branch road above it, the Tractor Beam gate, the three silk swings and the cliff. Heights and widths come from TrailRoute.cs.</summary>
    public partial class RealmLevel
    {
        readonly List<RealmLayout.Deck> trailDecks = new List<RealmLayout.Deck>(); readonly List<Lamp> trailLamps = new List<Lamp>();
        RealmLayout.Deck Step_(string kind, float x, float z, float top, float a, float b, float thick, float yaw = 0f) { var d = new RealmLayout.Deck { kind = kind, x = TrailRoute.O.x + x, z = TrailRoute.O.z + z, y = TrailRoute.O.y + top, y2 = TrailRoute.O.y + top, a = a, b = b, yaw = yaw, thick = thick }; trailDecks.Add(d); return d; }
        Transform Put_(string model, Vector3 local, float yaw = 0f, float size = 1f) => In(trailRoot, model, TrailRoute.O + local, Quaternion.Euler(0f, yaw, 0f), size).transform;

        // ---------------------------------------------------------------- building it

        Transform millWheel, gateDoor, plate; Loose boulder; RealmLayout.Deck gateWall; float gateT; static readonly Vector3 PlateAt = new Vector3(4.2f, 12.6f, 143f), GateAt = new Vector3(2f, 12.55f, 153f);
        static readonly Vector4[] Stones = { new Vector4(-1f, 80.4f, 10.2f, 0f), new Vector4(-0.5f, 84.8f, 9.7f, 1f), new Vector4(1.8f, 89.4f, 10.0f, 0f), new Vector4(0.5f, 94f, 9.6f, 1f), new Vector4(-1.5f, 98.6f, 10.1f, 0f), new Vector4(0f, 103.2f, 9.8f, 1f), new Vector4(0.8f, 107.2f, 10.4f, 0f) };
        void BuildValley()
        {
            // The stream: wide stumps and floating logs, or up the vines to the branch road.
            foreach (var s in Stones) if (s.w == 0f) { Put_("StumpStep", new Vector3(s.x, s.z, s.y), s.y * 40f); Step_("disc", s.x, s.y, s.z, 1.85f, 1.85f, 9f); } else { Put_("FloatLog", new Vector3(s.x, s.z - 0.1f, s.y)); Step_("box", s.x, s.y, s.z, 4.9f, 0.95f, 1.6f); }
            Put_("MillHouse", new Vector3(17f, 8.6f, 95f), -90f); millWheel = new GameObject("Mill wheel").transform; millWheel.SetParent(trailRoot.transform, false); millWheel.position = TL(11.2f, 10.2f, 95f); Put_("MillWheel", new Vector3(11.2f, 10.2f, 95f)).SetParent(millWheel, true);
            for (int s = -1; s <= 1; s += 2) Put_("ClimbVine", Vine + new Vector3(s * 0.7f, 0f, 0.3f), s * 30f); foreach (var b in Branches) { Put_("BigBranch", new Vector3(b.x, b.y, b.z), b.w); Step_("box", b.x, b.z, b.y, 2.1f, 6.6f, 1.2f, b.w); Plant("Oak", new Vector3(b.x - 9f, TrailRoute.Ground(b.x - 9f, b.z) - 1f, b.z), b.z * 31f, 1.5f, 200f); }
            Bits(12, u => TrailRoute.OnWay(Mathf.Lerp(10f, 66f, u), Mathf.Sin(u * 9f) * 2.2f, 1.2f)); foreach (var s in Stones) { var q = s; Bits(1, u => new Vector3(q.x, q.z + 1.3f, q.y)); } foreach (var b in Branches) { var q = b; Bits(6, u => new Vector3(q.x, q.y + 1.3f, q.z + Mathf.Lerp(-5f, 5f, u))); } Bits(8, u => Vector3.Lerp(new Vector3(-7f, 21f, 124f), new Vector3(-3f, 14f, 130f), u)); AddFind("Carving", new Vector3(-9.6f, 26.1f, 126.5f), 200f, 5, 0); Put_("BigBranch", new Vector3(-9.6f, 26f, 128f), -14f); Step_("box", -9.6f, 128f, 26f, 2.1f, 6.6f, 1.2f, -14f);
            // The gate. The boulder's place is the stone plate.
            Put_("MossGate", GateAt); gateDoor = Put_("GateDoor", GateAt); plate = Put_("StonePlate", PlateAt); for (int s = -1; s <= 1; s += 2) Step_("box", GateAt.x + s * 10.2f, GateAt.z, GateAt.y + 9f, 6.6f, 0.9f, 12f); gateWall = Step_("box", GateAt.x, GateAt.z, GateAt.y + 6.5f, 3.6f, 0.5f, 9f); trailDecks.Remove(gateWall);
            Bits(8, u => TrailRoute.OnWay(Mathf.Lerp(157f, 174f, u), Mathf.Sin(u * 6f) * 1.6f, 1.2f)); var lamp = Put_("Lantern", new Vector3(-3.5f, 13.2f, 165f), 90f); Put_("LanternLight", new Vector3(-3.5f, 13.2f, 165f), 90f);
            // The hollow: two pillars, three silk ropes under a long bough, nests below.
            Put_("Bough", new Vector3(0f, 29.2f, 169f)); foreach (float z in Pillars) { Put_("HollowPillar", new Vector3(0f, 14f, z), z * 13f); Step_("disc", 0f, z, 14f, 4.3f, 4.3f, 27f); }
            for (int i = 0; i < 3; i++) { var r = new GameObject("Silk swing").transform; r.SetParent(trailRoot.transform, false); r.position = TL(0f, RopeTop, SwingZ[i]); var rope = Put_("SilkRope", new Vector3(0f, RopeTop, SwingZ[i])); rope.localScale = Vector3.Scale(rope.localScale, Vector3.one); rope.SetParent(r, true); Stretch(rope, RopeLong); rope.position = r.position - Vector3.up * RopeLong; Put_("SilkSeat", new Vector3(0f, RopeTop - RopeLong, SwingZ[i])).SetParent(r, true); ropes[i] = r; int k = i; Bits(4, u => new Vector3(0f, RopeTop - RopeLong * Mathf.Cos(Mathf.Lerp(-28f, 34f, u) * Mathf.Deg2Rad) + 1.1f, SwingZ[k] + RopeLong * Mathf.Sin(Mathf.Lerp(-28f, 34f, u) * Mathf.Deg2Rad))); }
            foreach (var p in new[] { new Vector3(-7f, 13f, 189f), new Vector3(7.5f, 12f, 212f), new Vector3(-7f, 13.5f, 233f) }) { var n = new WaspNest_ { view = Put_("WaspNest", p) }; n.home = n.view.localPosition; var rope = Put_("SilkRope", p + Vector3.up * 4f); Stretch(rope, 26f - p.y); waspNests.Add(n); }
            AddFind("Carving", new Vector3(-11.4f, 14.4f, 248.5f), 120f, 5, 1); for (int i = 0; i < 3; i++) Plant("Bush", new Vector3(-8.2f + i * 0.7f, 14f, 246.6f + i * 1.6f), i * 70f, 1.3f, 80f);
            // Up to the cliff.
            Bits(12, u => TrailRoute.OnWay(Mathf.Lerp(250f, 289f, u), Mathf.Sin(u * 7f) * 2f, 1.2f));
            Foes(Critter.Beetle, 16f, TrailRoute.OnWay(34f, 1f), TrailRoute.OnWay(37f, -2f), TrailRoute.OnWay(39f, 2.5f)); Foes(Critter.Beetle, 44f, TrailRoute.OnWay(62f, 3f), TrailRoute.OnWay(65f, -3f)); Foes(Critter.Wasp, 48f, TrailRoute.OnWay(66f, 0f, 3f), TrailRoute.OnWay(68f, 3f, 3.5f)); Foes(Critter.Beetle, 108f, TrailRoute.OnWay(127f, -2f), TrailRoute.OnWay(130f, 5f), TrailRoute.OnWay(133f, 1f)); Foes(Critter.Beetle, 262f, TrailRoute.OnWay(277f, 1f)); Foes(Critter.Termite, 246f, TrailRoute.OnWay(265f, -2f), TrailRoute.OnWay(268f, 2.5f), TrailRoute.OnWay(272f, 0f));
            Dangle(TrailRoute.OnWay(171f, 1f), 9f); Dangle(TrailRoute.OnWay(257f, 2.5f), 10f); Dangle(TrailRoute.OnWay(283f, -2f), 10f);
        }
        static readonly Vector3 Vine = new Vector3(-7.4f, 10.4f, 74.5f); static readonly Vector4[] Branches = { new Vector4(-7.4f, 21.5f, 82f, 4f), new Vector4(-6.6f, 22.4f, 98.4f, -3f), new Vector4(-7.4f, 21.6f, 115f, 3f) }; static readonly float[] Pillars = { 200f, 222f };
        /// <summary>Makes a rope model (1 m, upwards) this long.</summary>
        static void Stretch(Transform t, float m) { t.localScale = Vector3.Scale(t.localScale, Mathf.Abs((t.localRotation * Vector3.forward).y) > 0.7f ? new Vector3(1f, 1f, m) : new Vector3(1f, m, 1f)); }
        void ResetGate()
        {
            gateT = 0f; gateDoor.localPosition = GateAt + Vector3.zero; gateDoor.position = TRP(GateAt); foreach (var d in trailDecks) { solids.Add(d); walls.Add(d); } if (!walls.Contains(gateWall)) { solids.Add(gateWall); walls.Add(gateWall); } boulder = AddLoose("CaveBoulder", TRP(new Vector3(-3.6f, 12.4f, 135f)), 0.95f, 1.15f, false, true); foreach (var p in new[] { new Vector3(6f, 12f, 128f), new Vector3(-6f, 12f, 129f), new Vector3(7f, 13.2f, 160f) }) { var q = p; q.y = TrailRoute.Ground(p.x, p.z); AddLoose("Crate", TRP(q), 0.6f, 1f, true, true); }
            marks.Add(new Mark { pos = TRP(PlateAt) + Vector3.up * 0.6f, r = 1.5f, inside = true, heavy = true, live = () => gateT <= 0f, hit = (p, d) => PlateDown() }); foreach (var n in waspNests) { var w = n; marks.Add(new Mark { pos = w.view.position + Vector3.up * 0.4f, r = 1.5f, inside = true, live = () => w.down < 0f, hit = (p, d) => { w.down = 0f; fx.Play("Crack", 0.8f); Moths(4, w.view.position); } }); } foreach (var l in trailLamps) lamps.Add(l);
        }
        static Vector3 TRP(Vector3 local) => TrailRoute.O + local;
        void PlateDown() { if (gateT > 0f) return; if (load == boulder) DropLoad(); gateT = 0.001f; boulder.gone = true; fx.Play("Boom", 0.8f); fx.Play("Star", 0.8f); shake = 0.6f; Big("The gate opens!"); fx.Burst(TRP(PlateAt) + Vector3.up, Gold, 40, 5f, 0.4f, 0.9f); Unwall(gateWall); }

        // ---------------------------------------------------------------- playing it

        void StepValley(float dt, Vector3 l, bool foot)
        {
            route.minZ = l.z > 246f ? 245.2f : -4.4f; route.maxZ = 296.2f; millWheel.Rotate(24f * dt, 0f, 0f, Space.World); if (l.z > 60f && l.z < 124f && Mathf.Repeat(Time.time, 0.16f) < dt) fx.Mote(TRP(new Vector3(11.2f + Random.Range(-1f, 1f), 7.6f, 95f + Random.Range(-3f, 3f))), new Vector3(0f, 1.6f, -0.6f), new Color(0.8f, 0.95f, 1f), 0.4f, 0.7f); if (Mathf.Repeat(Time.time, 0.45f) < dt) fx.Mote(Me + new Vector3(Random.Range(-9f, 9f), Random.Range(1f, 7f), Random.Range(3f, 18f)), new Vector3(0.4f, -0.3f, 0f), new Color(1f, 0.95f, 0.6f), 0.18f, 3.4f);
            if (gateT > 0f) { gateT += dt; boulder.flying = false; boulder.pos = Vector3.Lerp(boulder.pos, TRP(PlateAt) + Vector3.up * (0.75f + boulder.r - 0.55f * Mathf.Clamp01(gateT)), 9f * dt); boulder.view.position = boulder.pos; gateDoor.position = TRP(GateAt) + new Vector3(gateT < 1.6f ? Mathf.Sin(gateT * 45f) * 0.05f : 0f, 6.4f * Mathf.SmoothStep(0f, 1f, gateT / 1.6f), 0f); if (gateT < 1.6f && Mathf.Repeat(gateT, 0.2f) < dt) Smoke(TRP(GateAt) + new Vector3(Random.Range(-3f, 3f), 0.3f, 0f), Vector3.up, 1.6f, 1.2f); }
            else if (load == boulder && load != null) { Vector3 d = load.pos - TRP(PlateAt); d.y = 0f; if (d.magnitude < 1.9f) PlateDown(); }
            StepNests(dt, l, foot); StepSwingLook(dt); if (!foot || toss != null || swing >= 0) return;
            if (l.z < -3.9f) { route.minZ = -4.4f; Through(() => { LeaveInside(); Vector3 at = comeBack; at.y = land.Height(at.x, at.z); StandAt(at, comeYaw); land.Update(at, true); trailAsk = 4f; }); return; }
            // Falling: Nyx lifts him back to the last dry place. A few seconds, no heart.
            if (l.z > 77f && l.z < 111f && l.y < TrailRoute.WaterY - 0.3f) { fx.Play("Whoosh", 0.8f); fx.Burst(TRP(new Vector3(l.x, TrailRoute.WaterY, l.z)), new Color(0.7f, 0.95f, 1f), 40, 5f, 0.4f, 0.8f); LiftBack("Splash! Nyx has you"); return; }
            if (l.z > 177f && l.z < 245f && l.y < 8.5f) { fx.Play("Whoosh", 0.8f); LiftBack(TellOnce(9) ? "Let go when you swing forward" : "Nyx has you"); return; }
            // Places you start from again.
            if (l.z > 112f && l.z < 124f && walk.OnGround && l.y < 14f) Save_(TrailRoute.OnWay(118f).x, TrailRoute.OnWay(118f).y, 118f); if (l.z > 162f && l.z < 176f && point.at.z < TRP(Vector3.forward * 165f).z) { Save_(0f, 13.4f, 168f); fx.Play("Chime", 0.9f); fx.Burst(TRP(new Vector3(-3.5f, 15.2f, 165f)), new Color(1f, 0.75f, 0.3f), 24, 3f, 0.35f, 0.9f); Toast("Lantern lit. You start from here now"); } if (l.z > 247f && walk.OnGround) Save_(0f, 14.6f, 249f);
            // Words, once each.
            if (l.z > 8f && TellOnce(0)) { Say("Nyx", "Mossy Trail. The old way to Hollow Tree Run."); } if (l.z > 70f && TellOnce(1)) { tip = "Hop across, or climb the vines on the left"; tipT = 5f; } if (l.z > 128f && gateT <= 0f && TellOnce(2)) { Say("Flex", "A gate, a stone plate, and one big rock."); tip = "BEAM lifts the rock. Put it on the round stone"; tipT = 8f; } if (l.z > 172f && TellOnce(3)) { tip = "JUMP grabs the silk. JUMP again lets go"; tipT = 7f; } if (l.z > 284f && TellOnce(4)) { Say("Flex", "The path just stops."); Say("Nyx", "So jump. I'm right behind you."); }
            // The vines.
            Vector3 v = l - Vine; if (vineWait > 0f) vineWait -= dt; if (vineWait <= 0f && Mathf.Abs(v.x) < 1.7f && v.z > -2.1f && v.z < 1.2f && v.y < 10f && v.y > -1f && (input.Steer.y > 0.2f || input.MainPressed || !walk.OnGround)) { StartClimb(); return; }
            for (int i = 0; i < 3; i++) if (l.z > SwingZ[i] - 17f && l.z < SwingZ[i] - 4f && Vector3.Distance(l + Vector3.up * 1.4f, Seat(i, ropeA[i]) - TrailRoute.O) < (walk.OnGround ? 7f : 4.4f) && (walk.JustJumped || walk.JustDoubled || !walk.OnGround && Vector3.Distance(l + Vector3.up * 1.4f, Seat(i, ropeA[i]) - TrailRoute.O) < 2.6f)) { Grab(i); return; }
            if (l.z > 289.5f && (walk.JustJumped || l.z > 296f)) FilmLeap();
        }
        void LiftBack(string words) { DropLoad(); if (!FallCost()) return; Toast(words); nyxRig?.Face("Happy", 1f); walk.Yaw = bodyYaw = dryYaw; StartRescue(lastDry); }

        // ---------------------------------------------------------------- silk swings: a tap grabs, a tap lets go

        const float RopeTop = 28.6f, RopeLong = 15.6f, SwingWide = 40f, SwingBeat = 3.5f; static readonly float[] SwingZ = { 187.4f, 211f, 234.4f }, SwingTo = { 199.5f, 221.5f, 247.5f }; readonly Transform[] ropes = new Transform[3]; readonly float[] ropeRest = new float[3], ropeA = { -SwingWide, -SwingWide, -SwingWide }; int swing = -1; float swingT, grabT; Vector3 grabFrom;
        Vector3 Seat(int i, float a) => TL(0f, RopeTop - RopeLong * Mathf.Cos(a * Mathf.Deg2Rad), SwingZ[i] + RopeLong * Mathf.Sin(a * Mathf.Deg2Rad));
        void Grab(int i) { swing = i; swingT = 0f; grabT = 0f; grabFrom = walk.Position; fx.Play("Flap", 0.8f); fx.Play("Ting", 0.4f); flexRig?.Restart("Jump"); DropLoad(); }
        void StepSwingLook(float dt)
        {
            for (int i = 0; i < 3; i++) { if (i != swing && ropeRest[i] > 0f) { ropeRest[i] -= dt; ropeA[i] = Mathf.MoveTowards(ropeA[i], 34f, 70f * dt); } else if (i != swing) { float rest = -SwingWide + 3f * Mathf.Sin(Time.time * 1.3f + i); ropeA[i] = Mathf.MoveTowards(ropeA[i], rest, 42f * dt); } ropes[i].gameObject.SetActive(ropeRest[i] <= 0f || Mathf.Abs(cam.transform.position.z - TrailRoute.O.z - SwingZ[i]) > 15f); ropes[i].rotation = Quaternion.Euler(-ropeA[i], 0f, 0f); if (Mathf.Abs(Me.z - Seat(i, ropeA[i]).z) < 16f && swing < 0 && Mathf.Repeat(Time.time, 0.3f) < dt) fx.Mote(Seat(i, ropeA[i]) + Random.insideUnitSphere * 0.6f, Vector3.up * 0.4f, Color.white, 0.3f, 0.8f); }
        }
        void StepSwing(float dt)
        {
            int i = swing; grabT += dt; if (grabT > 0.28f) swingT += dt; float ph = swingT * 2f * Mathf.PI / SwingBeat, a = -SwingWide * Mathf.Cos(ph), v = Mathf.Sin(ph); ropeA[i] = grabT < 0.28f ? Mathf.MoveTowards(ropeA[i], -SwingWide, 60f * dt) : a; Vector3 seat = Seat(i, ropeA[i]) + new Vector3(0f, 0.06f, -0.22f); walk.Position = grabT < 0.28f ? Vector3.Lerp(grabFrom, seat, grabT / 0.28f) : seat; walk.VY = 0f; walk.Yaw = bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, 0f, 500f * dt); SyncFlex(); flexView.rotation = Quaternion.Euler(-ropeA[i], bodyYaw, 0f); if (grabT > 0.3f) flexRig?.Play("Idle", 0.25f);
            Follow_(dt); camYaw = Mathf.MoveTowardsAngle(camYaw, 0f, 90f * dt); WalkCamera(dt); PutShadow(walk.Position + Vector3.up * 0.4f, 1.3f); if (Mathf.Abs(v) > 0.96f && Mathf.Repeat(Time.time, 0.4f) < dt) fx.Play("Wind", 0.25f); bool good = a > -8f && v > 0f || a > 18f; if (good && Mathf.Repeat(Time.time, 0.1f) < dt) fx.Mote(walk.Position + Random.insideUnitSphere * 0.7f, Vector3.zero, new Color(0.6f, 1f, 0.7f), 0.4f, 0.4f);
            if (!input.MainPressed && !(trailAuto && good && a > 14f) || grabT < 0.45f) { if (a > 6f && TellOnce(10)) { tip = "Now! JUMP"; tipT = 1.2f; } return; } swing = -1; ropeRest[i] = 2.4f; fx.Play("Whoosh", 0.7f); fx.Play("Flap", 0.6f);
            if (good) { Vector3 to = TL(0f, SwingZ[i] > 230f ? TrailRoute.Ground(0f, SwingTo[i]) : 14f, SwingTo[i]); Fling(to, 3.2f, 0.95f, "DoubleJump"); } else { float d = v > 0f ? 5f : -4f; Vector3 to = walk.Position + new Vector3(0f, -9.5f, d); to.y = TrailRoute.O.y + 7.5f; Fling(to, 1f, 0.8f, "Fall", () => LiftBack("Let go when you swing forward")); }
        }

        // ---------------------------------------------------------------- wasp nests: shoot one and it drops; stay near one and they come out

        class WaspNest_ { public Transform view; public Vector3 home; public float down = -1f; public bool woke; } readonly List<WaspNest_> waspNests = new List<WaspNest_>();
        void StepNests(float dt, Vector3 l, bool foot)
        {
            if (l.z < 150f || l.z > 262f) return; foreach (var n in waspNests)
            {
                if (n.down >= 0f && n.view.gameObject.activeSelf) { n.down += dt; n.view.position += Vector3.down * n.down * 16f * dt; n.view.Rotate(120f * dt, 0f, 60f * dt); if (n.view.position.y < TrailRoute.O.y - 12f) { fx.Play("Pop", 0.8f); fx.Burst(n.view.position, new Color(1f, 0.8f, 0.3f), 40, 6f, 0.4f, 0.9f); n.view.gameObject.SetActive(false); } continue; }
                Vector3 d = n.view.position - Me; if (n.down < 0f) n.view.localRotation = n.view.localRotation; if (!n.woke && foot && d.magnitude < 12.5f && walk.OnGround) { n.woke = true; fx.Play("Hoot", 0f); for (int i = 0; i < Difficulty.Of(1, 2, 2); i++) { var b = AddBeast(Critter.Wasp, n.view.position + new Vector3(i - 0.5f, -0.5f, 0f), null); b.life = 9999f; b.wait = 1.6f + i; } }
            }
        }

        // ---------------------------------------------------------------- spiders on threads

        class Dangler { public Vector3 floor; public float high, t; public BeastView view; public Transform rope; public int state; } readonly List<Dangler> danglers = new List<Dangler>();
        void Dangle(Vector3 floor, float high) { var rope = Put_("SilkRope", floor + Vector3.up * high, 0f, 0.35f); rope.localScale = Vector3.Scale(rope.localScale, Mathf.Abs((rope.localRotation * Vector3.forward).y) > 0.7f ? new Vector3(1f, 1f, 1f / 0.35f) : new Vector3(1f, 1f / 0.35f, 1f)); danglers.Add(new Dangler { floor = TRP(floor), high = high, rope = rope }); }
        void StepDanglers(float dt, Vector3 me)
        {
            foreach (var d in danglers)
            {
                float far = Vector3.Distance(new Vector3(d.floor.x, me.y, d.floor.z), me); if (d.state == 3) { if (point.at.z < d.floor.z - 4f && far > 40f) d.state = 0; else continue; } if (far > 46f || mode == Mode.Fly) { if (d.view != null) { d.view.body.gameObject.SetActive(true); PutAway(d.view); d.view = null; } d.rope.gameObject.SetActive(false); d.state = 0; continue; }
                if (d.view == null) { d.view = BeastLook(Critter.Spider); d.view.glow.enabled = false; } d.t += dt; float y = d.high - 0.6f + 0.25f * Mathf.Sin(d.t * 1.6f); if (d.state == 0 && far < 10.5f && mode == Mode.Walk) { d.state = 1; d.t = 0f; fx.Play("Whoosh", 0.4f); } if (d.state == 1) { float u = Mathf.Clamp01(d.t / 0.7f); y = Mathf.Lerp(d.high - 0.6f, 2.1f, u * u); if (d.t > 1.5f) { d.state = 2; d.t = 0f; } } if (d.state == 2) { y = 2.1f - 9f * d.t * d.t; if (y <= 0.1f) { d.view.body.gameObject.SetActive(true); PutAway(d.view); d.view = null; d.rope.gameObject.SetActive(false); d.state = 3; var b = AddBeast(Critter.Spider, d.floor, null); b.life = 9999f; b.wait = 0.7f; b.yaw = Bearing(d.floor, me); continue; } }
                Vector3 at = d.floor + Vector3.up * y; d.view.root.SetPositionAndRotation(at, Quaternion.Euler(0f, Bearing(at, me) + 20f * Mathf.Sin(d.t * 2f), 0f)); d.rope.gameObject.SetActive(true); d.rope.position = at + Vector3.up * 0.4f; d.view.body.gameObject.SetActive(!InTheWay(at, 0.7f)); float m = Mathf.Max(0.1f, d.high - y + 2f), had = d.rope.localScale.magnitude; Stretch_(d.rope, m);
            }
        }
        readonly Dictionary<Transform, Vector3> ropeUnit = new Dictionary<Transform, Vector3>(); void Stretch_(Transform t, float m) { if (!ropeUnit.TryGetValue(t, out var u)) ropeUnit[t] = u = t.localScale; t.localScale = u; Stretch(t, m); }

        // ---------------------------------------------------------------- Gerald, learning to jump

        int geraldAt; float geraldT; OwletView hopper; static readonly Vector3[] GeraldSpots = { new Vector3(-3.6f, 0f, 24f), new Vector3(4.6f, 0f, 75f), new Vector3(-4.5f, 0f, 116f), new Vector3(3.8f, 0f, 168f), new Vector3(-4f, 0f, 286f) };
        /// <summary>When Flex jumps near him, Gerald jumps too. It never works. At the very end it does.</summary>
        void StepGerald(float dt, Vector3 l, bool foot)
        {
            bool end = l.z > 940f; if (hopper == null) { hopper = new OwletView(transform, true, fx); Part("GeraldGear", hopper.root.GetChild(0), Vector3.zero); hopper.root.name = "Gerald, jumping"; hopper.root.SetParent(trailRoot.transform, true); } Vector3 best = end ? new Vector3(-3.5f, 0f, 993f) : GeraldSpots[0]; if (!end) foreach (var s in GeraldSpots) if (Mathf.Abs(s.z - l.z) < Mathf.Abs(best.z - l.z)) best = s; if (end || l.z < 300f) best = TrailRoute.OnWay(best.z, best.x); float d = Mathf.Abs(best.z - l.z); hopper.root.gameObject.SetActive(d < 60f && film == null); if (d > 60f || film != null) return;
            if (geraldT <= 0f && foot && d < 11f && walk.JustJumped) { geraldT = 0.001f; } float up = 0f, tilt = 0f, flap = 6f, squash = 1f + 0.03f * Mathf.Sin(Time.time * 4f); if (geraldT > 0f)
            {
                geraldT += dt; float t = geraldT; if (t < 0.7f) { up = 5.2f * t - 7.4f * t * t; flap = 50f * Mathf.Sin(t * 40f); if (!end) tilt = 190f * t * t; } else if (end) { if (t - dt < 0.7f) { fx.Play("Star", 1f); Big("Gerald landed it!"); fx.Burst(TRP(best) + Vector3.up, Gold, 50, 5f, 0.4f, 1f); Moths(10, TRP(best) + Vector3.up); } flap = 40f * Mathf.Sin(t * 14f); squash = 1f + 0.08f * Mathf.Sin(t * 12f); } else { if (t - dt < 0.7f) { fx.Play("Pop", 0.7f); fx.Burst(TRP(best) + Vector3.up * 0.2f, new Color(0.8f, 0.75f, 0.55f), 14, 2.4f, 0.3f, 0.5f); } tilt = t < 1.9f ? 92f : Mathf.Lerp(92f, 0f, (t - 1.9f) * 3f); flap = t < 1.9f ? 3f : 20f; } if (t > (end ? 3f : 2.4f)) geraldT = 0f;
            }
            hopper.Pose(TRP(best) + Vector3.up * Mathf.Max(0f, up), 0.9f, 0f, 0f, flap, squash); hopper.root.rotation = Quaternion.Euler(0f, Bearing(TRP(best), Me) + 180f, 0f) * Quaternion.Euler(-tilt, 0f, 0f);
        }
    }
}
