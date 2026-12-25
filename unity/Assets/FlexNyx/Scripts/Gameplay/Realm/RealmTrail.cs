using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 1 (claude/mossy-trail-plan.md, version B): in through the carved doors at Mossy Trail, down the valley on foot, the leap onto Nyx, through the
    /// giant hollow log, and out at Hollow Tree Run. This file has the doors in the open world, going in and out, where you start again, and the order of
    /// things. The valley's parts are in RealmTrailWalk.cs, the log and the nest in RealmTrailLog.cs, the four short films in RealmTrailFilm.cs,
    /// the look in RealmTrailLook.cs and the shape in TrailRoute.cs.
    /// </summary>
    public partial class RealmLevel
    {
        /// <summary>For the test version (P, Dec 23): level 1 is open from the start, and the pause screen has "Play level 1". TURN THIS OFF BEFORE LAUNCH: then the doors open after the open world's story.</summary>
        public const bool DoorsOpenForTesting = true;
        bool TrailOpen => DoorsOpenForTesting || save.awake; bool TrailBeaten => (save.trail & 2) != 0; const int TrailSaved = 1, TrailWon = 2, CarvingBit = 4;

        // ---------------------------------------------------------------- the carved doors

        class Doors { public Vector3 at; public float yaw, open, want, ajar; public Transform left, right; public GameObject vines; public RealmLayout.Deck shut; public bool lit; public Material look; public Texture2D colors; public Renderer glow; public Heartglow heart; public Vector3 Spot(float x, float y, float z) => at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(x, y, z); }
        Doors doorIn, doorOut, inIn, inOut; Material MakeDoorLook(out Texture2D t) { t = Raw("DoorsPalette", 64, 2, TextureFormat.RGBA32); var m = new Material(Resources.Load<Shader>("Realm/RealmSuit")); m.SetTexture("_BaseMap", t); m.SetFloat("_Lift", 0.16f); m.SetFloat("_Shine", 0.35f); return m; }
        /// <summary>The front looks along -z of its own turn, so yaw is the way you go in.</summary>
        Doors MakeDoors(Vector3 at, float yaw, Transform under, bool solid)
        {
            var d = new Doors { at = at, yaw = yaw }; d.look = MakeDoorLook(out d.colors); var q = Quaternion.Euler(0f, yaw, 0f); Transform S(string n, Vector3 p) { var g = Spawn(n, p, q, 1f, d.look); if (g == null) return new GameObject(n).transform; if (under != null) g.transform.SetParent(under, true); return g.transform; }
            S("DoorMossyFrame", at); d.left = new GameObject("left door").transform; d.left.SetParent(under != null ? under : transform, false); d.left.SetPositionAndRotation(d.Spot(-3.3f, 0f, 0f), q); S("DoorMossyL", d.Spot(-3.3f, 0f, 0f)).SetParent(d.left, true); d.right = new GameObject("right door").transform; d.right.SetParent(under != null ? under : transform, false); d.right.SetPositionAndRotation(d.Spot(3.3f, 0f, 0f), q); S("DoorMossyR", d.Spot(3.3f, 0f, 0f)).SetParent(d.right, true); d.vines = S("DoorMossyVines", at).gameObject;
            var g_ = fx.Glow(under != null ? under : transform, Color.black, 1f); g_.transform.SetPositionAndRotation(d.Spot(0f, 4.6f, -0.9f), q); g_.transform.localScale = new Vector3(11f, 13f, 1f); d.glow = g_; d.heart = Heartglow.Make(under != null ? under : transform, Vector3.zero, 0.42f, 0, 0f, 1f, 1.1f); d.heart.transform.position = d.Spot(0f, 9.48f, -1.2f);      // the stone on top is a small Earth Heartglow
            if (solid) { RealmLayout.Deck B(float x, float z, float a, float b, float high) { var p = d.Spot(x, 0f, z); var k = new RealmLayout.Deck { kind = "box", x = p.x, z = p.z, y = at.y + high, y2 = at.y + high, a = a, b = b, yaw = yaw, thick = high + 3f }; solids.Add(k); return k; } B(-5.2f, 0.4f, 1.7f, 1.3f, 9f); B(5.2f, 0.4f, 1.7f, 1.3f, 9f); d.shut = B(0f, 0.4f, 3.5f, 0.5f, 8.5f); }
            return d;
        }
        void Light(Doors d, bool on) { if (d == null) return; d.lit = on; d.vines.SetActive(!on); if (d.shut != null) { if (on) { solids.Remove(d.shut); d.shut = null; } } DoorGlow(d, on ? 1f : 0f); }
        void DoorGlow(Doors d, float k) { d.heart?.Set(k > 0.05f ? 1f : 0f, k > 0.05f ? 0.9f : 0f); Color line = Color.Lerp(new Color(0.22f, 0.26f, 0.23f), new Color(0.55f, 1f, 0.63f), k), gem = Color.Lerp(new Color(0.18f, 0.35f, 0.24f), new Color(0.10f, 0.45f, 0.18f), k); d.colors.SetPixel(4, 0, line); d.colors.SetPixel(5, 0, gem); d.colors.SetPixel(4, 1, new Color(0.30f, 1f, 0.45f) * k); d.colors.SetPixel(5, 1, new Color(0.02f, 0.10f, 0.03f) * k); d.colors.Apply(false); LevelFx.SetGlow(d.glow, new Color(0.10f, 0.42f, 0.19f) * (0.75f * k)); }
        void StepDoors(Doors d, float dt, float near)
        {
            if (d == null) return; d.want = !d.lit ? 0f : near < 11f ? 1f : d.ajar; d.open = Mathf.MoveTowards(d.open, d.want, dt * 0.85f); float a = 84f * Mathf.SmoothStep(0f, 1f, d.open); d.left.rotation = Quaternion.Euler(0f, d.yaw - a, 0f); d.right.rotation = Quaternion.Euler(0f, d.yaw + a, 0f);
            if (d.lit && near < 90f) { DoorGlow(d, 0.86f + 0.14f * Mathf.Sin(Time.time * 1.8f)); LevelFx.SetGlow(d.glow, new Color(0.10f, 0.42f, 0.19f) * (0.6f * Mathf.InverseLerp(9f, 22f, near))); if (Mathf.Repeat(Time.time, 0.5f) < dt) fx.Mote(d.Spot(Random.Range(-4f, 4f), Random.Range(0.5f, 9f), -1f), Vector3.up * 0.6f, new Color(0.5f, 1f, 0.6f), 0.35f, 1.6f); }
        }

        void SetUpTrail()
        {
            Vector3 at = new Vector3(-120f, land.Height(-120f, -489f), -489f); doorIn = MakeDoors(at, 270f, null, true);      // 22 m left of where you start: flat, dry, and nothing in front
            Light(doorIn, TrailOpen);
            Vector3 log = new Vector3(map.log.x1, 0f, map.log.z1), away = log + (log - new Vector3(map.log.x0, 0f, map.log.z0)).normalized * 14f; at = DoorPlace(away, away, 6f, 46f, 0f); doorOut = MakeDoors(at, Bearing(away, at), null, true); Light(doorOut, TrailOpen && TrailBeaten); if (TrailBeaten) doorIn.ajar = doorOut.ajar = 0.25f;
        }
        /// <summary>A flat, empty place for the doors, 17 m wide, seen from "from" and as near straight ahead as there is.</summary>
        Vector3 DoorPlace(Vector3 near, Vector3 from, float r0, float r1, float ahead)
        {
            Vector3 best = near; float score = 1e9f; for (float r = r0; r <= r1; r += 2f) for (int i = 0; i < 36; i++)
            {
                float a = i * 10f; Vector3 f = Dir_(a), s = Vector3.Cross(Vector3.up, f), p = near + f * r; p.y = land.Height(p.x, p.z); if (p.y < 0.8f) continue; float bad = Mathf.Abs(Mathf.DeltaAngle(a, ahead)) * 0.09f + Mathf.Abs(r - r0) * 0.25f; for (int k = -2; k <= 2; k++) for (int j = -2; j <= 1; j++) { Vector3 q = p + s * k * 3.6f + f * j * 3.6f; float h = land.Height(q.x, q.z); bad += Mathf.Abs(h - p.y) * (j < 1 ? 1.6f : 0.4f); q.y = h; var w = q; if (solids.Push(ref w, 1.2f, 3f)) bad += j < 1 ? 5f : 1.5f; }
                if (bad < score) { score = bad; best = p; }
            }
            return best;
        }
        /// <summary>A marker on the screen that points to the open doors, until level 1 is beaten.</summary>
        void DoorSign(Vector3 me, float w, float h) { if (doorIn == null || !doorIn.lit || TrailBeaten || Vector3.Distance(me, doorIn.at) > 75f) return; if (StoryIsDoors) StorySign(doorIn.Spot(0f, 6f, 0f), me, w, h); else Sign(doorIn.Spot(0f, 6f, 0f), me, Color.white, -1, "1", w, h, 7f); }
        bool toldDoor1;
        /// <summary>In the open world: the doors swing open when you come close, and you walk through.</summary>
        void StepTrailDoors(float dt, Vector3 me)
        {
            float a = Vector3.Distance(me, doorIn.at), b = Vector3.Distance(me, doorOut.at); StepDoors(doorIn, dt, a); StepDoors(doorOut, dt, b); var d = a < b ? doorIn : doorOut; float n = Mathf.Min(a, b); if (n > 26f) { trailAsk = 0f; return; } if (trailAsk > 0f) trailAsk -= dt;
            if (!d.lit) { if (n < 9f && toastT <= 0f && mode == Mode.Walk) Toast(d == doorOut ? "Carved doors. Something opens them from the inside" : "The vines hold these doors shut"); return; }
            if (n < 22f && !toldDoor1 && d == doorIn && !Talking) { toldDoor1 = true; Toast(DoorsOpenForTesting && !save.awake ? "Level 1: Mossy Trail. The doors are open" : "The doors are open"); } if (mode == Mode.Fly && n < 10f && toastT <= 0f) Toast("Land to go in"); if (mode != Mode.Walk || mount != null) return;
            Vector3 l = Quaternion.Euler(0f, -d.yaw, 0f) * (me - d.at); if (l.z < 0.2f || l.z > 4f || Mathf.Abs(l.x) > 3.2f || l.y < -2f || l.y > 4f) return; if (TrailBeaten) { if (trailAsk <= 0f) { trailPage = d == doorIn ? 1 : 2; } return; } Through(() => EnterTrail(false));
        }
        float trailAsk; int trailPage;

        // ---------------------------------------------------------------- going in and out

        TrailRoute route; GameObject trailRoot; float trailTime, ceilingWas = 222f; int trailCarvings, trailWas;
        struct Point_ { public Vector3 at; public float yaw; public bool fly; public int side; } Point_ point;
        Vector3 TL(float x, float y, float z) => TrailRoute.O + new Vector3(x, y, z);

        void EnterTrail(bool fresh)
        {
            Hush(); if (place != Place.Out) LeaveInside(); if (gunner != null) OffCannon(); place = Place.Trail; paused = false; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); foreach (var v in pals) PutAway(v); pals.Clear(); lamps.Clear();
            foreach (var g in greys.all) { onHold.Add(g); if (views.TryGetValue(g, out var gv)) { gv.root.gameObject.SetActive(false); gv.beam.enabled = false; if (gv.glow != null) gv.glow.enabled = false; } } greys.all.Clear(); comeBack = doorIn.Spot(0f, 0f, -7f); comeYaw = doorIn.yaw + 180f; if (route == null) route = new TrailRoute(); solids.trail = route; route.flying = false; ceilingWas = tuning.ceiling; tuning.ceiling = 1400f; sky.gameObject.SetActive(true); Shader.SetGlobalVector("_RealmOut", Vector4.zero); if (trailRoot == null) BuildTrail(); trailRoot.SetActive(true); ResetTrail(); TrailCrack(); SaveGuns();
            bool later = !fresh && (save.trail & (TrailSaved | SideBit * 3)) != 0; if (!later) save.trail &= ~(TrailSaved | SideBit * 3); int inside = later ? save.trail / SideBit % 4 : 0; trailTime = later ? save.trailClock : 0f; trailFalls = later ? save.trailSlips : 0; bitsGot = 0; trailCarvings = 0; if (inside > 0) { fx.PlayMusic("HollowRun", 1f); point = new Point_ { at = TL(0f, 0f, 560f), side = inside }; EnterSide(inside, inside == 1 ? 260f : -1f, 0f); Toast("On from inside the Hollow Tree"); } else if (later) { fx.PlayMusic("HollowRun", 1f); point = new Point_ { at = TL(0f, 21f, 322f), yaw = 0f, fly = true }; FlyAt(point.at, 0f); Toast("On from where Nyx caught you"); }
            else { fx.PlayMusic("AncientForest", 1f); point = new Point_ { at = TL(0f, 26f, 2f), yaw = 0f }; checkpoint = point.at; checkYaw = 0f; StandAt(point.at, 0f); FilmValley(); }
        }
        /// <summary>The open world's aliens wait here while you are in the level, and stand where they stood when you come back.</summary>
        readonly List<Grey> onHold = new List<Grey>();
        void LeaveTrail() { if (trailRoot == null || solids.trail == null) return; foreach (var g in onHold) { greys.all.Add(g); if (views.TryGetValue(g, out var gv)) gv.root.gameObject.SetActive(true); } onHold.Clear(); LeaveSide(); solids.trail = null; tuning.ceiling = ceilingWas; tuning.cruiseSpeed = FlySpeeds[save.flySpeed]; trailRoot.SetActive(false); film = null; toss = null; climbing = false; climbPose?.Set(false, 0f); halfGone = false; swing = -1; logDark = 0f; rider?.SetVisible(mode == Mode.Fly); walk.runSpeed = RunSpeeds[save.runSpeed]; flexView.gameObject.SetActive(mode == Mode.Walk); foreach (var d in danglers) if (d.view != null) { PutAway(d.view); d.view = null; } Clock_(); }
        void Clock_() { RealmLight.Clock(Clock); RealmLight.Mood(cam, 0f); }
        void FlyAt(Vector3 at, float yaw) { route.flying = true; route.avoid = null; flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(at, yaw); flyLook = 0f; camPos = at - HubFlight.Dir(yaw, 0f) * 7f + Vector3.up * 3f; Set(Mode.Fly); }

        /// <summary>All hearts gone, or a fall you can't be lifted out of: back to the last safe point, quickly.</summary>
        void TrailDown() { halfGone = false; hearts = maxHearts; safeT = 3f; Difficulty.Lost("trail"); if (Difficulty.OfferEasy) diffOpen = true; fx.Play("GameOver", 0.6f); Through(BackToPoint); }
        void BackToPoint()
        {
            climbing = false; climbPose?.Set(false, 0f); halfGone = false; swing = -1; toss = null; DropLoad(); if (point.side > 0) { fx.PlayMusic("HollowRun", 0.8f); EnterSide(point.side, point.side == 1 ? 260f : -1f, 0f); Toast(point.side == 1 ? "From the crack again" : "From the lantern again"); return; } while (beasts.Count > 0) Forget(beasts[0]); foreach (var s in greys.shots) s.on = false; float z = point.at.z - TrailRoute.O.z; foreach (var s in foes) if (s.z > z) s.done = false; if (z < 716f) crack = -1f; else StartCrack(); if (point.fly) FlyAt(point.at, point.yaw); else { route.flying = false; StandAt(point.at, point.yaw); } Toast("Nyx has you. Try again from here");
        }
        void Save_(float x, float y, float z, bool fly = false, float yaw = 0f) { if (z <= point.at.z - TrailRoute.O.z + 1f) return; point = new Point_ { at = TL(x, y, z), yaw = yaw, fly = fly }; checkpoint = point.at; checkYaw = yaw; if ((hearts < maxHearts || halfGone) && !fly) { halfGone = false; hearts = maxHearts; heartShake = 0.4f; } }

        // ---------------------------------------------------------------- the order of things

        class Foe { public float z; public Critter kind; public Vector3 at; public bool air, extra, done; } readonly List<Foe> foes = new List<Foe>();
        void Foes(Critter k, float when, params Vector3[] at) { foreach (var p in at) foes.Add(new Foe { kind = k, z = when, at = TrailRoute.O + p, extra = foes.Count % 3 == 2 }); }
        void AirFoes(Critter k, float when, int n) { for (int i = 0; i < n; i++) foes.Add(new Foe { kind = k, z = when, at = new Vector3(i, n, 0f), air = true, extra = i == 2 }); }
        void WakeFoes(float z)
        {
            foreach (var f in foes)
            {
                if (f.done || z < f.z || z > f.z + 60f || beasts.Count > 11) continue; f.done = true; if (f.extra && Difficulty.Level == 0) continue; if (!f.air) { var b = AddBeast(f.kind, f.at, null); if (Sorts[(int)f.kind].way != Way.Air) b.pos.y = b.home.y = solids.Floor(f.at.x, f.at.z, f.at.y + 2f); b.life = 9999f; b.yaw = 180f; b.wait = 0.8f; if (f.kind == Critter.Termite) fx.Burst(b.pos + Vector3.up * 0.4f, new Color(0.8f, 0.6f, 0.4f), 14, 3f, 0.25f, 0.5f); continue; }
                float i = f.at.x, n = f.at.y; var a = AddBeast(f.kind, sim.Position + sim.Forward * 46f + Vector3.up * i, null); a.air = true; a.life = 9f; a.side = n > 2f ? i - 1f : i * 2f - 1f; a.wait = 1.3f + i * 1.1f; if (i == 0f) fx.Play(f.kind == Critter.BabyOwl ? "Hoot" : "Wind", 0.5f);
            }
        }

        void ResetTrail()
        {
            foreach (var f in foes) f.done = false; foreach (var b in bits) b.got = false; crack = -1f; swing = -1; toss = null; film = null; gateT = 0f; foreach (var w in waspNests) { w.down = -1f; w.view.gameObject.SetActive(true); w.view.localPosition = w.home; } foreach (var t in thorns) { t.gone = false; t.view.gameObject.SetActive(true); } foreach (var g in hiddens) { g.got = false; g.view.gameObject.SetActive(true); } ResetTumble(); toldBits = 0; endT = -1f;
            for (int i = looses.Count - 1; i >= 0; i--) if (looses[i].inside) { Destroy(looses[i].view.gameObject); looses.RemoveAt(i); } ResetGate(); ResetNest(); Light(inOut, false);
        }
        int toldBits; bool TellOnce(int bit) { if ((toldBits & 1 << bit) != 0) return false; toldBits |= 1 << bit; return true; }

        void BuildTrail()
        {
            trailRoot = new GameObject("Level 1: Mossy Trail"); trailRoot.transform.SetParent(transform, false); Transform T(string n, Mesh m) { var p = Piece(n, m, still); p.SetParent(trailRoot.transform, false); p.position = TrailRoute.O; return p; }
            T("Valley", TrailGround(-13.8f, 304f, 3.4f, true)); T("Clearing", TrailGround(956.3f, 1029.5f, 3.2f, false)); foreach (var t in route.tubes) if (!t.open) T("Tunnel " + t.name, TunnelWall(t)); T("Nest", NestWall());
            var pond = new Material(water); pond.SetFloat("_Pond", 0.3f); var q = Quad("Mill stream", 230f, pond); q.SetParent(trailRoot.transform, false); q.position = TL(0f, TrailRoute.WaterY, 93.5f); q.localScale = new Vector3(1f, 1f, 0.145f); PlantTrail(); BuildValley(); BuildLog(); BuildSide(); inIn = MakeDoors(TL(0f, 26f, -5.6f), 180f, trailRoot.transform, false); Light(inIn, true); inOut = MakeDoors(TL(0f, 0.6f, TrailRoute.DoorZ), 0f, trailRoot.transform, false);
        }

        void StepTrail(float dt, Vector3 l, bool foot)
        {
            if (sideOn) return; trailTime += dt; save.trailClock = trailTime; save.trailSlips = trailFalls; float z_ = l.z; bool fly = mode == Mode.Fly; route.flying = fly; tuning.cruiseSpeed = FlySpeeds[save.flySpeed] * (z_ > 335f && z_ < 640f ? 0.84f : 1f); Vector3 me = Me; float z = l.z; TrailLight(z < 338f || z > 958f ? 0f : z < 374f ? Mathf.SmoothStep(0f, 1f, (z - 338f) / 36f) : z > 930f ? 1f - Mathf.SmoothStep(0f, 1f, (z - 930f) / 28f) : 1f); if (foot || fly) WakeFoes(z); DrawBits(me, dt); StepPrize(dt); StepTumble(dt, l, foot); StepFinds_(dt, me); StepDanglers(dt, me); if (z < 420f) StepValley(dt, l, foot); else StepLog(dt, l, foot, fly); if (z > 940f) StepClearing(dt, l, foot);
            // The camera turns along the path by itself while he runs on.
            if (lookWait > 0f) lookWait -= dt; if (input.Looking) lookWait = 3f; bool hops = z > 70f && z < 118f || z > 172f && z < 250f || foot && solids.Floor(me.x, me.z, me.y + 0.3f) > solids.Ground(me.x, me.z) + 0.25f;      // never by itself where he jumps from place to place, in the air, or right after you turned the view
            if (foot && lookWait <= 0f && !hops && walk.OnGround && input.Steer.y > 0.35f && Mathf.Abs(input.Steer.x) < 0.6f && !Aiming && toss == null && swing < 0 && !climbing) { Vector3 on = TrailRoute.OnWay(z + 8f) - TrailRoute.OnWay(z - 1f); camYaw = Mathf.MoveTowardsAngle(camYaw, Mathf.Atan2(on.x, on.z) * Mathf.Rad2Deg, 45f * dt); }
            LandingHelp(dt, l, foot);
            if (fly && z > 300f && z < 660f || fly && z > 730f) StepLogFlight(dt, l); if (foot && walk.OnGround && toss == null && swing < 0 && l.y > TrailRoute.Ground(l.x, l.z) - 0.2f) { float g = l.y; if (z > 78f && z < 109f ? g > 9f : z > 177f && z < 245f ? g > 8f : true) { lastDry = walk.Position; dryYaw = camYaw; if (l.y > 19f && z < 124f) foreach (var b in Branches) if (Mathf.Abs(z - b.z) < 6f) { lastDry = TRP(new Vector3(b.x, l.y, Mathf.Clamp(l.z, b.z - 4.5f, b.z + 4.5f))); dryYaw = 0f; } if (z > 78f && z < 109f && l.y > 9f) for (int i = 0; i < Stones.Length; i++) { var s = Stones[i]; if (new Vector2(l.x - s.x, l.z - s.y).magnitude < (s.w == 0f ? 2.3f : 5f) && l.y < 12f) { lastDry = TRP(new Vector3(s.x, s.z, s.y)); Vector3 to = i + 1 < Stones.Length ? new Vector3(Stones[i + 1].x, 0f, Stones[i + 1].y) : TrailRoute.OnWay(114f); dryYaw = Mathf.Atan2(to.x - s.x, to.z - s.y) * Mathf.Rad2Deg; } } } }
        }
        Vector3 lastDry; float dryYaw, lookWait;

        /// <summary>Where a fall costs something: half a heart on Normal, a whole one on Hard, nothing on Easy. False when that was the last one.</summary>
        bool halfGone; int trailFalls;
        bool FallCost()
        {
            save.trailSlips = ++trailFalls; if (noHurt || Difficulty.Level == 0) return true; heartShake = 0.5f; fx.Play("Hurt", 0.6f); if (Difficulty.Level == 1 && !halfGone) { halfGone = true; if (hearts > 1 || true) return true; } halfGone = false; hearts--; save.heartsLost++; if (hearts > 0 || UseGolden()) return true; TrailDown(); return false;
        }

        /// <summary>Over the stumps: a ring shows where he comes down, and close to one he is drawn onto it a little.</summary>
        Transform landRing;
        void LandingHelp(float dt, Vector3 l, bool foot)
        {
            bool on = foot && !walk.OnGround && !climbing && toss == null && l.z > 74f && l.z < 112f && l.y < 18f; if (landRing == null) { landRing = fx.Glow(trailRoot.transform, new Color(0.35f, 1f, 0.65f) * 0.8f, 2.6f).transform; } landRing.gameObject.SetActive(on); if (!on) return;
            Vector3 v = new Vector3(walk.Velocity.x, 0f, walk.Velocity.y); int best = -1; float near = 9f, land_ = 0f; for (int i = 0; i < Stones.Length; i++)
            {
                var s = Stones[i]; float h = l.y - s.z, t = (walk.VY + Mathf.Sqrt(Mathf.Max(0f, walk.VY * walk.VY + 2f * walk.gravity * Mathf.Max(0f, h)))) / walk.gravity; Vector3 p = l + v * t; float dx = Mathf.Max(0f, Mathf.Abs(p.x - s.x) - (s.w == 0f ? 0f : 4f)), d = new Vector2(dx, p.z - s.y).magnitude; if (d < near) { near = d; best = i; land_ = t; }
            }
            if (best < 0) return; var q = Stones[best]; Vector3 want = new Vector3(q.w == 0f ? q.x : Mathf.Clamp(l.x, q.x - 4f, q.x + 4f), q.z, q.y); landRing.position = TRP(near < 3.2f ? want + Vector3.up * 0.12f : new Vector3(l.x + v.x * land_, TrailRoute.WaterY + 0.1f, l.z + v.z * land_)); landRing.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
            LevelFx.SetGlow(landRing.GetComponent<Renderer>(), (near < 3.2f ? new Color(0.35f, 1f, 0.65f) : new Color(1f, 0.45f, 0.35f)) * 0.8f);
            if (near < 3.2f && walk.VY < 3f) { Vector3 to = want - l; to.y = 0f; float pull = (input.Steer.magnitude > 0.2f ? 2.2f : 3.4f) * dt; walk.Position += Vector3.ClampMagnitude(to, pull); if (to.magnitude < 1.4f) walk.Velocity = Vector2.MoveTowards(walk.Velocity, new Vector2(to.x, to.z) * 2f, 14f * dt); }
        }

        // ---------------------------------------------------------------- climbing vines: the joystick goes up and down, JUMP hops up

        bool climbing; float climbT, climbHop; ClimbPose climbPose; const float ClimbTop = 21.5f;
        void StartClimb() { climbing = true; climbT = climbHop = 0f; DropLoad(); walk.VY = 0f; walk.Velocity = Vector2.zero; fx.Play("Flap", 0.4f); flexRig?.Play("Idle", 0.15f); if (climbPose == null && flexRig != null) climbPose = ClimbPose.On(flexRig); if (TellOnce(11)) { tip = "Push the joystick up to climb. JUMP hops up"; tipT = 5f; } }
        void StepClimb(float dt)
        {
            climbT += dt; Vector3 l = walk.Position - TrailRoute.O; float push = input.Steer.magnitude > 0.2f ? Mathf.Clamp(input.Steer.y + (Mathf.Abs(input.Steer.y) < 0.3f ? 0f : Mathf.Abs(input.Steer.x) * 0.3f * Mathf.Sign(input.Steer.y)), -1f, 1f) : 0f; if (trailAuto) push = 1f; if (climbHop > 0f) climbHop -= dt; else if (input.MainPressed) { climbHop = 0.28f; fx.Play("Flap", 0.5f, 0.1f); }
            float up = push * 3.1f + (climbHop > 0f ? 5.4f : 0f); l.y += up * dt; l.x = Mathf.MoveTowards(l.x, Vine.x, 3f * dt); l.z = Mathf.MoveTowards(l.z, Vine.z - 1.25f, 4f * dt); float foot = TrailRoute.Ground(l.x, l.z); walk.Position = TRP(l); walk.Yaw = bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, 0f, 600f * dt); SyncFlex(); climbPose?.Set(true, up);
            if (Mathf.Abs(up) > 0.5f && Mathf.Repeat(climbT, 0.42f) < dt) { fx.Play("Moth", 0.25f, 0.2f); fx.Burst(walk.Position + new Vector3(Random.Range(-0.5f, 0.5f), 1.5f, 0.6f), new Color(0.4f, 0.75f, 0.3f), 4, 1.4f, 0.2f, 0.6f); }
            Follow_(dt); camYaw = Mathf.MoveTowardsAngle(camYaw, 0f, 70f * dt); WalkCamera(dt); PutShadow(walk.Position + Vector3.up * 0.4f, 1.3f);
            if (l.y > ClimbTop - 1.35f) { climbing = false; climbPose?.Set(false, 0f); fx.Play("Flap", 0.6f); Fling(TRP(new Vector3(l.x, ClimbTop, 77.2f)), 0.55f, 0.55f, "Jump"); return; }      // over the edge, from the outside
            if (l.y < foot - 0.02f) { climbing = false; climbPose?.Set(false, 0f); walk.Reset(TRP(new Vector3(l.x, foot, l.z - 0.6f)), 0f); vineWait = 0.8f; }
        }
        float vineWait;

        // ---------------------------------------------------------------- short moves the game makes for him: a vine, a swing's throw

        class Toss_ { public Vector3 from, to; public float high, time, t; public System.Action end; public string clip; public bool spin; } Toss_ toss;
        void Fling(Vector3 to, float high, float time, string clip, System.Action end = null) { toss = new Toss_ { from = walk.Position, to = to, high = high, time = time, clip = clip, end = end }; flexRig?.Restart(clip); }
        /// <summary>True while a throw, a vine or a swing moves him instead of the joystick.</summary>
        bool TrailMoves(float dt)
        {
            if (place != Place.Trail) return false; if (sideOn) { StepSide(dt); return true; } if (climbing) { StepClimb(dt); return true; } if (swing >= 0) { StepSwing(dt); return true; } if (toss == null) return false; var m = toss; m.t += dt; float u = Mathf.Clamp01(m.t / m.time); Vector3 p = Vector3.Lerp(m.from, m.to, u); p.y += m.high * 4f * u * (1f - u); Vector3 go = m.to - m.from; go.y = 0f; if (go.sqrMagnitude > 0.2f) bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, Mathf.Atan2(go.x, go.z) * Mathf.Rad2Deg, 500f * dt); walk.Position = p; walk.Yaw = bodyYaw; SyncFlex(); if (u > 0.55f && m.clip == "DoubleJump") flexRig?.Play("Fall", 0.2f);
            Follow_(dt); camYaw = Mathf.MoveTowardsAngle(camYaw, 0f, 60f * dt); WalkCamera(dt); PutShadow(p + Vector3.up * 0.4f, 1.3f); if (u < 1f) return true; toss = null; walk.Reset(m.to, bodyYaw); fx.Burst(m.to + Vector3.up * 0.1f, new Color(0.5f, 0.8f, 0.4f), 10, 2f, 0.2f, 0.4f); m.end?.Invoke(); return true;
        }
        void Follow_(float dt) { Vector3 want = NyxSpot(); nyxView.position = Vector3.Lerp(nyxView.position, want, 1f - Mathf.Exp(-3.6f * dt)); nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(0f, bodyYaw, 0f), 5f * dt); nyxRig?.Play("Fly", 0.2f); }

        // ---------------------------------------------------------------- treasures and the three hidden carvings

        class Hidden_ { public Vector3 at; public Transform view; public int carving = -1; public int moths; public bool got, heart; } readonly List<Hidden_> hiddens = new List<Hidden_>();
        void AddFind(string model, Vector3 local, float yaw, int moths, int carving = -1, bool heart = false) { var v = In(trailRoot, model, TrailRoute.O + local, Quaternion.Euler(0f, yaw, 0f), 1f).transform; hiddens.Add(new Hidden_ { at = TrailRoute.O + local + Vector3.up * 0.7f, view = v, moths = moths, carving = carving, heart = heart }); var g = fx.Glow(v, new Color(1f, 0.78f, 0.3f) * 0.5f, 2.6f); g.transform.position = TrailRoute.O + local + Vector3.up * 0.9f; }
        void StepFinds_(float dt, Vector3 me)
        {
            foreach (var f in hiddens)
            {
                if (f.got) continue; float d = Vector3.Distance(f.at, me + Vector3.up * (mode == Mode.Fly ? 0f : 0.9f)); if (d > 40f) continue; if (Mathf.Repeat(Time.time + f.at.z, 0.4f) < dt) fx.Mote(f.at + Random.insideUnitSphere * 0.8f, Vector3.up * 0.5f, Gold, 0.3f, 1f); if (d > (mode == Mode.Fly ? 4.6f : 2.1f) || mode == Mode.Rescue) continue; f.got = true; f.view.gameObject.SetActive(false); fx.Burst(f.at, Gold, 60, 6f, 0.4f, 1.1f); fx.Play("MothGold", 0.9f); if (f.moths > 0) Moths(f.moths, f.at); if (f.heart && hearts < maxHearts) Heal("A heart!");
                if (f.carving >= 0) { fx.Play("Star", 0.9f); save.trail |= CarvingBit << f.carving; trailCarvings++; Big("Hidden carving"); Toast($"{Count(save.trail / CarvingBit & 7)} of 3 found"); GameState.Save(); } else if (!f.heart) Toast("Treasure!");
            }
        }

        // ---------------------------------------------------------------- the end

        float endT = -1f; int trailDone; void FinishTrail()
        {
            bool first = !TrailBeaten; save.trail |= TrailWon; save.trail &= ~(TrailSaved | SideBit * 3); if (save.trailBest <= 0f || trailTime < save.trailBest) save.trailBest = trailTime; int time = (int)trailTime, got = bitsGot, moths = 0; comeBack = doorOut.Spot(0f, 0f, -6.5f); comeYaw = doorOut.yaw + 180f; if (first) save.golden++;
            // The three goals. Each gives something once, all three together an outfit.
            goalNow[0] = (save.trail & CarvingBit * 7) == CarvingBit * 7; goalNow[1] = trailTime <= TrailTarget; goalNow[2] = trailFalls == 0; for (int i = 0; i < 3; i++) { goalNew[i] = goalNow[i] && (save.trail & GoalBit << i) == 0; if (goalNew[i]) save.trail |= GoalBit << i; } if (goalNew[0]) moths = 150; if (goalNew[1]) GameState.Data.boosts.infinite++; if (goalNew[2]) save.golden++;
            goalAll = (save.trail & GoalBit * 7) == GoalBit * 7 && (save.trail & GoalBit << 3) == 0; if (goalAll) { save.trail |= GoalBit << 3; var c = GameState.Data.cosmetics; if (!c.flexSkins.Contains("sunbeam")) c.flexSkins.Add("sunbeam"); } if (moths > 0) GameState.AddMoths(moths); GameState.Save();
            Through(() => { LeaveInside(); Light(doorOut, true); doorOut.open = 1f; doorIn.ajar = doorOut.ajar = 0.25f; Vector3 at = comeBack; at.y = land.Height(at.x, at.z); StandAt(at, comeYaw); land.Update(at, true); trailAsk = 4f; fx.PlayMusic(RealmMusic, 1f); fx.Play("LevelClear", 1f); trailPage = 3; pageT = 0f; pageTime = time; pageMoths = got; pageFirst = first; });
        }
        const int GoalBit = 8192; const float TrailTarget = 480f; readonly bool[] goalNow = new bool[3], goalNew = new bool[3]; bool goalAll; int pageTime, pageMoths; float pageT; bool pageFirst; static readonly string[] GoalPrize = { "150 moths", "A Lightning Jar", "A golden heart" };
        static string Clock_(float t) => $"{(int)t / 60}:{(int)t % 60:00}";

        /// <summary>1 and 2: a beaten door asks where you want to go. 3: level 1 is done.</summary>
        void TrailPage(float w, float h)
        {
            GUI.color = new Color(0.01f, 0.06f, 0.05f, 0.80f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool done = trailPage == 3; float x = w * 0.5f, y = Mathf.Max(Top + 4f, h * 0.5f - (done ? 285f : 210f)); big.fontSize = 34; Label(new Rect(0f, y, w, 46f), done ? "Level 1 complete!" : "The carved doors", big, new Color(0.75f, 1f, 0.8f)); y += 48f;
            if (done)
            {
                pageT += Time.unscaledDeltaTime * 0.5f; bool wide = Wide && h < 460f; float cw = Mathf.Min(w - 28f, 360f), cx = wide ? w * 0.5f - cw - 8f : x - cw * 0.5f; Label(new Rect(20f, y, w - 40f, 26f), "Mossy Trail to Hollow Tree Run", mid, new Color(1f, 0.93f, 0.75f)); y += 38f; float top = y;
                for (int i = 0; i < 3; i++)
                {
                    var r = new Rect(cx, y, cw, 62f); bool had = (save.trail & GoalBit << i) != 0, now = goalNow[i], show = pageT > 0.5f + i * 0.45f; Box(r, now && show ? new Color(0.13f, 0.36f, 0.24f) : new Color(0.12f, 0.2f, 0.3f)); TouchHud.Disc(r.x + 31f, r.center.y, 19f, had && show ? new Color(0.95f, 0.7f, 0.15f) : new Color(0.2f, 0.28f, 0.38f), new Color(1f, 1f, 1f, 0.9f)); if (had && show) GoalIcon(3, new Vector2(r.x + 31f, r.center.y), 32f);
                    string name = i == 0 ? $"All 3 carvings:  {Count(save.trail / CarvingBit & 7)} of 3" : i == 1 ? $"Under {Clock_(TrailTarget)}:  {Clock_(pageTime)}" : trailFalls == 0 ? "No falls:  clean!" : $"No falls:  fell {trailFalls} time" + (trailFalls == 1 ? "" : "s"); words.fontSize = 17; words.alignment = TextAnchor.MiddleLeft; Plain(new Rect(r.x + 62f, r.y + 8f, cw - 66f, 24f), name, words, Color.white); note.fontSize = 13; note.alignment = TextAnchor.UpperLeft; Plain(new Rect(r.x + 62f, r.y + 34f, cw - 66f, 20f), goalNew[i] ? "You won: " + GoalPrize[i] : had ? "Prize already won" : "Prize: " + GoalPrize[i], note, goalNew[i] ? new Color(1f, 0.85f, 0.4f) : new Color(0.75f, 0.87f, 0.97f)); y += 69f;
                }
                if (wide) { y = top; x = w * 0.5f + cw * 0.5f + 8f; cx = w * 0.5f + 8f; } { var r = new Rect(cx, y, cw, 62f); bool all = (save.trail & GoalBit << 3) != 0; Box(r, all ? new Color(0.45f, 0.32f, 0.08f) : new Color(0.12f, 0.2f, 0.3f)); TouchHud.Disc(r.x + 31f, r.center.y, 19f, all ? new Color(1f, 0.78f, 0.2f) : new Color(0.2f, 0.28f, 0.38f), Color.white); words.fontSize = 17; words.alignment = TextAnchor.MiddleLeft; Plain(new Rect(r.x + 62f, r.y + 8f, cw - 66f, 24f), "All three marks", words, Color.white); Plain(new Rect(r.x + 62f, r.y + 34f, cw - 66f, 20f), all ? goalAll ? "New outfit: Sunbeam! Look in your Bag" : "You have the Sunbeam outfit" : "Prize: a new outfit for Flex", note, all ? new Color(1f, 0.85f, 0.4f) : new Color(0.75f, 0.87f, 0.97f)); y += 72f; }
                Label(new Rect(cx, y, cw, 24f), $"{pageMoths} moths" + (pageFirst ? "  ·  first time: a golden heart" : $"  ·  best time {Clock_(save.trailBest)}"), mid, new Color(1f, 0.93f, 0.75f)); y += 34f; Label(new Rect(cx, y, cw, 44f), "The doors stay open now. They are a shortcut between the two places.", mid, new Color(0.85f, 0.95f, 0.85f)); y += 58f; if (Btn(x, y, "Back to the forest", new Color(0.27f, 0.7f, 0.4f))) { trailPage = 0; trailAsk = 4f; } return;
            }
            y += 26f; var go = trailPage == 1 ? doorOut : doorIn; { string t = ""; for (int i = 0; i < 3; i++) t += (i > 0 ? "\n" : "") + new[] { $"All 3 carvings ({Count(save.trail / CarvingBit & 7)} of 3)", $"Under {Clock_(TrailTarget)} (best {Clock_(save.trailBest)})", "No falls" }[i] + ((save.trail & GoalBit << i) != 0 ? ":  done" : ":  open"); Label(new Rect(20f, y - 20f, w - 40f, 76f), t, mid, new Color(1f, 0.93f, 0.75f)); y += 66f; } if ((save.trail & (TrailSaved | SideBit * 3)) != 0) { if (Btn(x, y, "Go on where you were", new Color(0.85f, 0.6f, 0.18f))) { trailPage = 0; Through(() => EnterTrail(false)); } y += 62f; } if (Btn(x, y, "Play level 1", new Color(0.27f, 0.7f, 0.4f))) { trailPage = 0; Through(() => EnterTrail(true)); } y += 62f; if (Btn(x, y, trailPage == 1 ? "Shortcut: Hollow Tree Run" : "Shortcut: Mossy Trail", new Color(0.55f, 0.38f, 0.88f))) { trailPage = 0; Through(() => { Vector3 at = go.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); go.open = 1f; StandAt(at, go.yaw + 180f); land.Update(at, true); trailAsk = 4f; }); } y += 62f; if (Btn(x, y, "Stay here", new Color(0.3f, 0.38f, 0.5f))) { trailPage = 0; trailAsk = 5f; Vector3 back = (trailPage == 1 ? doorIn : go == doorIn ? doorOut : doorIn).Spot(0f, 0f, -3f); }
        }
    }
}
