using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The finished Earth levels' own enemies, living in the areas named after those levels, and packs that meet you in the air (wasps, baby
    /// owlets, alien drones). About 300 nests are spread over the land; only the nearest few are awake. Every attack is announced: they stop and
    /// glow, or crouch, first. Shoot them, or jump on the ones that walk.
    /// </summary>
    public partial class RealmLevel
    {
        enum Critter { Beetle, Wasp, Frog, HopOwl, BabyOwl, Crab, Spider, Wisp, Drone, GlowBat, NightOwl, Termite, Soldier }
        enum Way { Walk, Hop, Air }
        class Sort { public string set, model; public Way way; public float size, hp, speed, turn, tall; }
        static readonly Sort[] Sorts =
        {
            new Sort { set = "ancientforest", model = "Beetle", way = Way.Walk, size = 1.8f, hp = 1f, speed = 7f, turn = 90f, tall = 0.7f },
            new Sort { set = "ancientforest", model = "Wasp", way = Way.Air, size = 1.5f, hp = 0.5f, speed = 15f, turn = 90f, tall = 0.8f },
            new Sort { set = "ancientforest", model = "Frog", way = Way.Hop, size = 1.8f, hp = 1f, speed = 7.5f, turn = 90f, tall = 0.9f },
            new Sort { way = Way.Hop, size = 1.5f, hp = 1f, speed = 6.5f, turn = 180f, tall = 1.2f },
            new Sort { way = Way.Air, size = 1.5f, hp = 0.5f, speed = 14f, turn = 180f, tall = 0.9f },
            new Sort { set = "mossytrail", model = "Crab", way = Way.Walk, size = 1.7f, hp = 1.5f, speed = 6f, turn = 90f, tall = 0.7f },
            new Sort { set = "mossytrail", model = "Spider", way = Way.Walk, size = 1.5f, hp = 1f, speed = 6.5f, turn = 90f, tall = 0.8f },
            new Sort { set = "mossytrail", model = "Wisp", way = Way.Air, size = 1.4f, hp = 0.5f, speed = 11f, turn = 90f, tall = 0.8f },
            new Sort { way = Way.Air, size = 0.075f, hp = 1.5f, speed = 15f, turn = 0f, tall = 0.8f },
            new Sort { way = Way.Air, size = 0.85f, hp = 0.5f, speed = 13f, turn = 0f, tall = 0.8f },
            new Sort { way = Way.Air, size = 2.3f, hp = 1.5f, speed = 17f, turn = 180f, tall = 1.2f },
            new Sort { model = "Termite", way = Way.Walk, size = 1.5f, hp = 1f, speed = 6.5f, turn = -90f, tall = 0.7f },
            new Sort { model = "TermiteSoldier", way = Way.Walk, size = 1.5f, hp = 1f, speed = 6.5f, turn = -90f, tall = 0.7f },
        };
        /// <summary>Who lives where: the same creatures as in the finished level with that name.</summary>
        static readonly Dictionary<string, Critter[]> Locals = new Dictionary<string, Critter[]>
        {
            { "Mossy Trail", new[] { Critter.Beetle, Critter.HopOwl, Critter.Wasp } }, { "Frog Bog", new[] { Critter.Frog, Critter.Frog, Critter.Wasp } }, { "Glowshroom Caves", new[] { Critter.Beetle, Critter.Spider, Critter.Wasp } },
            { "Enchanted Forest", new[] { Critter.Wisp, Critter.Beetle, Critter.HopOwl } }, { "Jungle Canopy", new[] { Critter.Wasp, Critter.Beetle, Critter.BabyOwl } }, { "Giant Tree Climb", new[] { Critter.BabyOwl, Critter.HopOwl, Critter.Wasp } },
            { "Ancient Forest", new[] { Critter.Wasp, Critter.Beetle, Critter.Frog, Critter.BabyOwl } }, { "Tropical Beach", new[] { Critter.Crab, Critter.Crab, Critter.BabyOwl } }, { "Crab Cove", new[] { Critter.Crab } }, { "Old Mossback", new[] { Critter.HopOwl, Critter.Beetle } },
        };

        /// <summary>And who is out at night, on the same land.</summary>
        static readonly Dictionary<string, Critter[]> NightLocals = new Dictionary<string, Critter[]>
        {
            { "Mossy Trail", new[] { Critter.GlowBat, Critter.Spider, Critter.Wisp } }, { "Frog Bog", new[] { Critter.Wisp, Critter.GlowBat } }, { "Glowshroom Caves", new[] { Critter.GlowBat, Critter.GlowBat, Critter.Spider } },
            { "Enchanted Forest", new[] { Critter.Wisp, Critter.Wisp, Critter.NightOwl } }, { "Jungle Canopy", new[] { Critter.Spider, Critter.GlowBat, Critter.NightOwl } }, { "Giant Tree Climb", new[] { Critter.NightOwl, Critter.GlowBat } },
            { "Ancient Forest", new[] { Critter.Spider, Critter.NightOwl, Critter.GlowBat } }, { "Tropical Beach", new[] { Critter.GlowBat, Critter.Wisp } }, { "Crab Cove", new[] { Critter.Spider, Critter.Wisp } }, { "Old Mossback", new[] { Critter.NightOwl, Critter.Wisp } },
        };

        enum Doing { Calm, Warn, Attack, Back, Leave }
        class Beast { public object side_; public Critter kind; public Doing doing; public Vector3 pos, home, vel; public float yaw, hp, t, wait, side, hurtT, hop, age, life; public Nest nest; public BeastView view; public bool air, asleep, grounded = true; public Vector3 Mid => pos + Vector3.up * (Sorts[(int)kind].way == Way.Air ? 0f : Sorts[(int)kind].tall * 0.5f); }
        class BeastView { public Critter kind; public Transform root, body, wingL, wingR; public OwletView owl; public Renderer glow; public TermiteView chewer; }
        class Nest { public Vector3 at; public Critter kind; public int count; public float away; public bool here, asleep; }
        readonly List<Beast> beasts = new List<Beast>(); readonly List<Nest> dayNests = new List<Nest>(), nightNests = new List<Nest>(); List<Nest> nests => Night ? nightNests : dayNests; readonly Dictionary<Critter, Stack<BeastView>> spareBeasts = new Dictionary<Critter, Stack<BeastView>>(); Beast aimBeast; float airWait = 9f; int airPack;
        /// <summary>Most creatures awake at once, together with the aliens (for the phone).</summary>
        const int MostAlive = 10; const float WarnTime = 0.7f;

        void SetUpBeasts() { FillNests(dayNests, Locals, 77); FillNests(nightNests, NightLocals, 78); }
        /// <summary>One nest in every 44 m square of dry, open ground. At night one in five is a day creature, asleep.</summary>
        void FillNests(List<Nest> list, Dictionary<string, Critter[]> locals, int seed)
        {
            var r = new System.Random(seed); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); var village = new Vector2(-98f, -470f);
            for (float gx = -620f; gx <= 620f; gx += 44f) for (float gz = -620f; gz <= 620f; gz += 44f)
            {
                for (int tries = 0; tries < 5; tries++)
                {
                    float x = gx + R(-15f, 15f), z = gz + R(-15f, 15f), y = solids.Ground(x, z); if (y < 0.6f || HavenDeep(new Vector3(x, y, z)) > -3f || Vector2.Distance(village, new Vector2(x, z)) < 48f || land.Slope(x, z, out _) > 0.45f) continue; var p = new Vector3(x, y, z); var q = p; if (solids.Push(ref q, 1.2f, 1.5f)) continue;
                    bool taken = false; foreach (var s in posts) if (Vector3.Distance(s.at, p) < 30f) taken = true; if (map.night != null && locals == NightLocals && (Vector2.Distance(new Vector2(x, z), new Vector2(map.night.folk.x, map.night.folk.z)) < 42f || Vector2.Distance(new Vector2(x, z), new Vector2(map.night.cliff.x, map.night.cliff.z)) < 55f)) taken = true; if (taken) break;
                    RealmLayout.Area near = null; float best = 9f; foreach (var a in map.areas) { if (a.minY > 0f) continue; float d = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(x, z)) / a.r; if (d < best) { best = d; near = a; } }
                    if (near == null || !locals.TryGetValue(near.name, out var who)) break; bool sleeper = locals == NightLocals && r.Next(5) == 0; if (sleeper) who = Locals[near.name]; var kind = who[r.Next(who.Length)]; if (sleeper && Sorts[(int)kind].way == Way.Air) { kind = Critter.Beetle; } list.Add(new Nest { at = p, kind = kind, asleep = sleeper, count = kind == Critter.NightOwl || sleeper ? 1 : kind == Critter.Wasp || kind == Critter.Beetle || kind == Critter.GlowBat ? 2 + r.Next(2) : 1 + r.Next(2) }); break;
                }
            }
        }

        BeastView BeastLook(Critter k)
        {
            if (spareBeasts.TryGetValue(k, out var s) && s.Count > 0) { var o = s.Pop(); o.root.gameObject.SetActive(true); InkNew(o.root); return o; }
            var so = Sorts[(int)k]; var v = new BeastView { kind = k };
            if (k == Critter.HopOwl || k == Critter.BabyOwl || k == Critter.NightOwl) { v.owl = new OwletView(transform, k == Critter.HopOwl, fx); v.root = v.owl.root; }
            else
            {
                v.root = new GameObject("Creature " + k).transform; v.root.SetParent(transform, false); v.body = new GameObject("body").transform; v.body.SetParent(v.root, false);
                if (k == Critter.GlowBat) { Part("BatBody", v.body, Vector3.zero, so.size, glowMat); Transform Wing(float s) { var w = new GameObject("wing").transform; w.SetParent(v.body, false); w.localPosition = new Vector3(s * 0.18f, 0.08f, 0.02f) * so.size; var f = new GameObject("flip").transform; f.SetParent(w, false); f.localScale = new Vector3(s, 1f, 1f); Part("BatWing", f, Vector3.zero, so.size, glowMat); return w; } v.wingL = Wing(-1f); v.wingR = Wing(1f); }
                else if (k == Critter.Drone) { var g = Spawn("GreyShip", Vector3.zero, Quaternion.identity, so.size); if (g != null) { var turn = g.transform.localRotation; g.transform.SetParent(v.body, false); g.transform.localPosition = Vector3.zero; g.transform.localRotation = turn; } }
                else if (k == Critter.Termite || k == Critter.Soldier) { var turn = new GameObject("turn").transform; turn.SetParent(v.body, false); turn.localRotation = Quaternion.Euler(0f, so.turn, 0f); v.chewer = new TermiteView(this, turn, k == Critter.Soldier, so.size); }
                else { var p = PropSet.Load(so.set)?.Get(so.model); if (p != null) { var g = Instantiate(p, v.body); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.Euler(0f, so.turn, 0f) * p.transform.localRotation; g.transform.localScale = p.transform.localScale * so.size; foreach (var q in g.GetComponentsInChildren<Renderer>()) { q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; q.receiveShadows = false; } } }
            }
            v.glow = fx.Glow(transform, Pink, 0.2f); v.glow.enabled = false; InkNew(v.root); return v;
        }
        void Forget(Beast b) { b.view.root.gameObject.SetActive(false); if (b.view.body != null) b.view.body.localScale = Vector3.one; b.view.glow.enabled = false; if (!spareBeasts.TryGetValue(b.kind, out var s)) spareBeasts[b.kind] = s = new Stack<BeastView>(); s.Push(b.view); beasts.Remove(b); }
        Beast AddBeast(Critter k, Vector3 at, Nest n) { var b = new Beast { kind = k, pos = at, home = at, nest = n, hp = Sorts[(int)k].hp, yaw = Random.Range(0f, 360f), side = Random.value < 0.5f ? -1f : 1f, wait = Random.Range(0.8f, 2.4f), view = BeastLook(k), life = 22f }; beasts.Add(b); return b; }
        int AliveGreys { get { int n = 0; foreach (var g in greys.all) if (g.Alive) n++; return n; } }

        void StepBeasts(float dt)
        {
            bool foot = mode == Mode.Walk, fly = mode == Mode.Fly, calmed = prank > Prank.Come || foxState == FoxDoes.Lead, there = (foot || fly) && !calmed && !Ghosted && !InHaven(Me), quiet = InHaven(Me); Vector3 me = foot ? walk.Position + Vector3.up * 0.9f : Me, go = fly ? sim.Forward * sim.Speed : foot ? new Vector3(walk.Velocity.x, 0f, walk.Velocity.y) : Vector3.zero; int room = MostAlive - AliveGreys - beasts.Count;
            // The nearest sleeping nest wakes up; far ones go back to sleep.
            Nest pick = null; float near = 999f, most = fly || scopeOn ? 85f : 60f; Vector3 ahead = fly ? sim.Forward : Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward; bool busy = drop == DropState.Warn || drop == DropState.Fight || calmed;
            foreach (var n in nests) { if (n.away > 0f) n.away -= dt; if (n.here || n.away > 0f || busy) continue; float d = Vector3.Distance(n.at, me); if (d > most) continue; d *= 1.35f - 0.35f * Vector3.Dot((n.at - me).normalized, ahead); if (scopeOn && Vector3.Angle(ahead, n.at - me) < 14f) d *= 0.2f; /* through the scope: what he looks at wakes up first */ if (d < near) { near = d; pick = n; } }
            if (pick != null && pick.kind == Critter.Crab && CoveFriend && Vector3.Distance(pick.at, cove) < 170f) pick = null;
            if (pick != null && room >= pick.count) { pick.here = true; for (int i = 0; i < pick.count; i++) { float a = i * 2.4f; Vector3 at = pick.at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (i == 0 ? 0f : 3f); at.y = solids.Floor(at.x, at.z, at.y + 2f); if (at.y < 0.2f) at = pick.at; if (Sorts[(int)pick.kind].way == Way.Air) at.y += 2.4f + i * 0.6f; AddBeast(pick.kind, at, pick).asleep = pick.asleep; } }
            // Up in the air something comes to meet you.
            bool pack = place != Place.Out || tractorPull; foreach (var b in beasts) if (b.air) pack = true; if (fly && !busy && !pack && !quiet) { airWait -= dt; if (airWait <= 0f && room >= 2 && sim.Position.y - Mathf.Max(0f, land.Height(sim.Position.x, sim.Position.z)) > 5f) SendPack(); }
            for (int i = beasts.Count - 1; i >= 0; i--)
            {
                var b = beasts[i]; if (b.side_ != null) continue; b.t += dt; b.age += dt; if (b.hurtT > 0f) b.hurtT -= dt; float d = Vector3.Distance(b.pos, me); if (b.air && quiet && b.doing != Doing.Leave) { b.doing = Doing.Leave; b.t = 0f; }
                if (b.air ? d > 95f || b.doing == Doing.Leave && b.t > 2.5f : d > 105f || place == Place.Out && d > 34f && b.doing == Doing.Calm && Vector3.Dot((b.pos - me).normalized, ahead) < -0.2f) { if (b.nest != null) b.nest.here = false; bool last = true; foreach (var q in beasts) if (q != b && q.nest == b.nest && b.nest != null) last = false; if (!last && b.nest != null) b.nest.here = true; Forget(b); continue; }
                if (b.asleep) { if (Sorts[(int)b.kind].way != Way.Air) b.pos.y = Mathf.MoveTowards(b.pos.y, solids.Floor(b.pos.x, b.pos.z, b.pos.y + 0.3f), 6f * dt); b.doing = Doing.Calm; b.grounded = true; if (d < 30f) Zzz(b.pos + Vector3.up * (Sorts[(int)b.kind].tall + 0.5f), dt, b.home.x); Show(b, dt); continue; }
                if (Sorts[(int)b.kind].way == Way.Air) StepFlyer(b, dt, me, go, there, fly); else StepWalker(b, dt, me, there && foot);
                Touch(b, me, foot, fly); if (beasts.Contains(b)) Show(b, dt);
            }
        }

        void SendPack()
        {
            airWait = Random.Range(13f, 19f); bool inWoods = here != null && Locals.TryGetValue(here.name, out _); var kind = airPack++ % 3 == 0 ? Critter.Drone : airPack % 3 == 2 ? Night ? Critter.GlowBat : Critter.Wasp : Night ? Critter.NightOwl : Critter.BabyOwl; int n = kind == Critter.Wasp || kind == Critter.GlowBat ? 3 : 2;
            Vector3 f = HubFlight.Dir(sim.Yaw, 0f), s = Vector3.Cross(Vector3.up, f); for (int i = 0; i < n; i++) { var b = AddBeast(kind, sim.Position + f * 62f + s * (i - (n - 1) * 0.5f) * 9f + Vector3.up * (7f + i * 1.5f), null); b.air = true; b.side = n == 3 ? i - 1 : i * 2 - 1; b.wait = 1.6f + i * 1.3f; }
            fx.Play(kind == Critter.Drone ? "Alarm" : kind == Critter.BabyOwl || kind == Critter.NightOwl ? "Hoot" : "Wind", 0.5f); if (kind == Critter.Drone) Toast("Alien drones!");
        }

        /// <summary>Hovers in front of you, glows, then darts straight at where you were going. Drones shoot instead.</summary>
        void StepFlyer(Beast b, float dt, Vector3 me, Vector3 go, bool there, bool fly)
        {
            var so = Sorts[(int)b.kind]; Vector3 to = me - b.pos; float d = to.magnitude; bool see = there && (b.air || d < (fly ? 34f : 17f));
            switch (b.doing)
            {
                case Doing.Calm:
                    Vector3 want; float quick = so.speed;
                    if (b.air) { Vector3 f = go.sqrMagnitude > 1f ? go.normalized : fly ? sim.Forward : Vector3.forward, s = Vector3.Cross(Vector3.up, f).normalized; want = me + f * (15f + 2f * Mathf.Abs(b.side)) + s * b.side * 5.5f + Vector3.up * (1.4f + Mathf.Sin(b.age * 1.7f + b.side) * 1.6f); quick = 15f + go.magnitude; if (b.age > b.life) { b.doing = Doing.Leave; b.t = 0f; } }
                    else if (see) { Vector3 away = b.pos - me; away.y = 0f; away = away.sqrMagnitude > 0.1f ? away.normalized : Vector3.forward; want = me + Quaternion.Euler(0f, b.side * 22f, 0f) * away * 7.5f + Vector3.up * (1.5f + Mathf.Sin(b.age * 2.3f) * 0.5f); quick = 6.5f; }
                    else { want = b.home + new Vector3(Mathf.Sin(b.age * 0.8f + b.side), 0.3f * Mathf.Sin(b.age * 2.1f), Mathf.Cos(b.age * 0.8f + b.side)) * 2.4f; quick = 3.2f; }
                    b.pos = Vector3.MoveTowards(b.pos, want, Mathf.Min(quick, Vector3.Distance(b.pos, want) * 3.5f) * dt); if (see) b.yaw = Bearing(b.pos, me); else b.yaw += 60f * dt;
                    if (see && d < (b.air ? 24f : 13f)) { b.wait -= dt; if (b.wait <= 0f) { b.doing = Doing.Warn; b.t = 0f; fx.Play(b.kind == Critter.BabyOwl || b.kind == Critter.NightOwl ? "Hoot" : "Charge", 0.4f, 0.1f, 0.1f); } } break;
                case Doing.Warn:
                    if (b.air) b.pos += go * dt; b.yaw = Bearing(b.pos, me); if (b.t < WarnTime) break;
                    if (b.kind == Critter.Drone) { float time = d / (24f + Mathf.Max(0f, -Vector3.Dot(go, to.normalized))); greys.Fire(b.pos, me + go * time - b.pos, 24f); fx.Play("Zap", 0.5f, 0.1f); b.doing = Doing.Calm; b.wait = Random.Range(1.8f, 2.8f); break; }
                    { float time = Mathf.Clamp(d / so.speed, 0.45f, 1.1f); b.vel = (me + go * time - b.pos) / time; b.doing = Doing.Attack; b.t = 0f; fx.Play("Whoosh", 0.35f, 0.15f, 0.1f); } break;
                case Doing.Attack: b.pos += b.vel * dt; if (b.vel.sqrMagnitude > 1f) b.yaw = Mathf.Atan2(b.vel.x, b.vel.z) * Mathf.Rad2Deg; if (b.t > 1.35f) { b.doing = Doing.Calm; b.wait = Random.Range(1.6f, 3f); b.side = -b.side; } break;
                case Doing.Back: b.pos += b.vel * dt; b.vel *= 1f - 3f * dt; if (b.t > 0.6f) { b.doing = Doing.Calm; b.wait = 1.2f; } break;
                case Doing.Leave: b.pos += (Vector3.up * 14f + go * 0.5f) * dt; break;
            }
            float floor = Mathf.Max(solids.Ground(b.pos.x, b.pos.z), 0f) + 0.8f; if (b.pos.y < floor) b.pos.y = floor; if (!b.air) { solids.Push(ref b.pos, 0.4f, 0.6f); if (HavensOn) foreach (var h in Havens) { Vector2 o = new Vector2(b.pos.x, b.pos.z) - h; float m = o.magnitude; if (m >= HavenR || m < 0.1f) continue; o *= Mathf.Min(HavenR, m + 14f * dt) / m; b.pos.x = h.x + o.x; b.pos.z = h.y + o.y; } }
        }

        /// <summary>Walkers crouch, then run at you; hoppers come closer in hops.</summary>
        void StepWalker(Beast b, float dt, Vector3 me, bool there)
        {
            var so = Sorts[(int)b.kind]; Vector3 to = me - b.pos; to.y = 0f; float d = to.magnitude; bool see = there && d < 16f && Mathf.Abs(me.y - b.pos.y) < 5f;
            if (so.way == Way.Hop)
            {
                if (b.hop > 0f || !b.grounded) { b.hop -= dt; b.vel.y -= 19f * dt; MoveBeast(b, new Vector3(b.vel.x, 0f, b.vel.z) * dt); b.pos.y += b.vel.y * dt; float y = solids.Floor(b.pos.x, b.pos.z, b.pos.y + 0.3f); if (b.pos.y <= y && b.vel.y < 0f) { b.pos.y = y; b.grounded = true; b.hop = 0f; b.vel = Vector3.zero; b.wait = see ? Random.Range(0.55f, 1.0f) : Random.Range(1.5f, 3.5f); b.doing = Doing.Calm; b.t = 0f; } return; }
                float turnTo = see ? Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg : b.yaw; b.yaw = Mathf.MoveTowardsAngle(b.yaw, turnTo, 420f * dt); b.wait -= dt; b.doing = b.wait < 0.3f && see ? Doing.Warn : Doing.Calm; if (b.wait > 0f) return;
                if (!see) { Vector3 h = b.home - b.pos; b.yaw = h.magnitude > 6f ? Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg : Random.Range(0f, 360f); } Vector3 f = Quaternion.Euler(0f, b.yaw, 0f) * Vector3.forward; float far = see ? Mathf.Min(so.speed, d * 1.6f) : 3f; b.vel = f * far; b.vel.y = 6.2f; b.hop = 0.1f; b.grounded = false; b.doing = Doing.Attack; if (d < 25f) fx.Play(b.kind == Critter.Frog ? "Croak" : "Flap", 0.25f, 0.15f, 0.2f); return;
            }
            switch (b.doing)
            {
                case Doing.Calm:
                    b.wait -= dt; if (see && b.wait <= 0f) { b.doing = Doing.Warn; b.t = 0f; fx.Play("Charge", 0.25f, 0.2f, 0.15f); break; }
                    if (see) { b.yaw = Mathf.MoveTowardsAngle(b.yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 300f * dt); break; }
                    if (b.t > 3f) { b.t = 0f; Vector3 h = b.home - b.pos; b.yaw = h.magnitude > 5f ? Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg : b.yaw + Random.Range(60f, 200f); } if (b.t < 1.9f) MoveBeast(b, Quaternion.Euler(0f, b.yaw, 0f) * Vector3.forward * 1.6f * dt); break;
                case Doing.Warn: b.yaw = Mathf.MoveTowardsAngle(b.yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 420f * dt); if (b.t > WarnTime) { b.doing = Doing.Attack; b.t = 0f; } break;
                case Doing.Attack: MoveBeast(b, Quaternion.Euler(0f, b.yaw, 0f) * Vector3.forward * so.speed * dt); if (b.t > 1.3f) { b.doing = Doing.Calm; b.t = 0f; b.wait = Random.Range(1f, 1.9f); } break;
                default: b.doing = Doing.Calm; b.t = 0f; b.wait = 0.8f; break;
            }
            float fl = solids.Floor(b.pos.x, b.pos.z, b.pos.y); b.pos.y = Mathf.MoveTowards(b.pos.y, fl, 12f * dt);
        }
        void MoveBeast(Beast b, Vector3 by) { Vector3 p = b.pos + by; float y = solids.Floor(p.x, p.z, b.pos.y + 0.2f); if (y < 0.15f && b.kind != Critter.Crab && b.kind != Critter.Frog || y < -0.6f || y - b.pos.y > 1f || b.grounded && b.pos.y - y > 1.2f || NoGo(b.pos, p)) return; solids.Push(ref p, 0.4f, 0.8f); b.pos.x = p.x; b.pos.z = p.z; }

        /// <summary>Bumping into you, or being jumped on.</summary>
        void Touch(Beast b, Vector3 me, bool foot, bool fly)
        {
            if (!foot && !fly || b.doing == Doing.Leave) return; Vector3 d = b.Mid - me; float reach = foot ? 0.95f : 1.7f; if (new Vector2(d.x, d.z).sqrMagnitude > reach * reach || Mathf.Abs(d.y) > (foot ? 1.35f : 1.5f)) return;
            if (foot && !walk.OnGround && walk.VY < -1f && walk.Position.y > b.Mid.y - 0.1f) { walk.Launch(9.5f); fx.Play("Pop", 0.8f, 0.1f); HitBeast(b, 99f, Vector3.down); return; }
            if (safeT > 0f || noHurt || Sheltered) return; fightT = 6f; Vector3 off = d; off.y = 0f; b.vel = (off.sqrMagnitude > 0.01f ? off.normalized : Vector3.forward) * 6f + Vector3.up * 2f; if (Sorts[(int)b.kind].way == Way.Air) { b.doing = Doing.Back; b.t = 0f; } else { b.doing = Doing.Calm; b.wait = 1.4f; } if (fly) sim.Speed *= 0.65f; fx.Burst(me, new Color(1f, 0.8f, 0.4f), 14, 3f, 0.25f, 0.35f); Hurt(null); if (foot && mode == Mode.Walk) { walk.Velocity = new Vector2(-off.x, -off.z).normalized * 9f; } if (fly) { safeT = Mathf.Max(safeT, 2.6f); foreach (var q in beasts) if (q.air) { q.wait = Mathf.Max(q.wait, 2.4f); if (q == b && q.kind != Critter.Drone) { q.doing = Doing.Leave; q.t = 0f; } } }     // one bump, then room to breathe
        }

        void HitBeast(Beast b, float power, Vector3 dir)
        {
            if (b.side_ != null && !SideHit(b, power)) return; if (b.nest != null && (b.pos - Me).sqrMagnitude > 900f) { Vector3 to = b.pos - Me; to.y = 0f; foreach (var q in beasts) if (q.nest == b.nest) { q.home = Me + to.normalized * 10f; q.home.y = Mathf.Max(solids.Ground(q.home.x, q.home.z), 0f); } }      // hit from far away: the group comes looking for him
            if (b.asleep) { b.asleep = false; b.wait = 1.6f; b.hurtT = 0.14f; fx.Play("Pop", 0.6f); fx.Burst(b.Mid, new Color(1f, 0.95f, 0.7f), 8, 2.4f, 0.2f, 0.3f); return; }      // that only wakes it up
            fightT = 6f; CountHit(b, b.Mid); b.hp -= power; b.hurtT = 0.14f; if (b.hp > 0.001f) { fx.Play("Armor", 0.4f, 0.12f, 0.05f); fx.Burst(b.Mid, new Color(1f, 0.95f, 0.7f), 6, 2.2f, 0.2f, 0.25f); if (b.doing == Doing.Warn) { b.doing = Doing.Calm; b.wait = 0.9f; } return; }
            save.creatures++; AmmoBit(b.Mid); CountWin(b.Mid); if (JarOn) Longer(); AddSoul(b.Mid, b.kind == Critter.Drone, b.air); bool drone = b.kind == Critter.Drone; fx.Play(drone ? "Boom" : "Pop", drone ? 0.5f : 0.7f, 0.12f); fx.Burst(b.Mid, drone ? BeamGreen : new Color(1f, 0.85f, 0.45f), 20, 3.4f, 0.3f, 0.55f); Moths(2, b.Mid); sinceHeart++; if (hearts < maxHearts && (sinceHeart >= 6 || Random.value < 0.08f)) { sinceHeart = 0; if (b.air) Heal("A heart!"); else Drop(PickKind.Heart, Gun.None, 0, b.Mid + Vector3.up * 0.5f); }
            bool last = b.nest != null; foreach (var q in beasts) if (q != b && q.nest == b.nest) last = false; if (last) { b.nest.here = false; b.nest.away = 150f; } Forget(b);
        }

        /// <summary>Is something standing between the camera and Flex on foot? Then it isn't drawn, so Flex is never hidden.</summary>
        bool InTheWay(Vector3 at, float r)
        {
            if (mode != Mode.Walk || walk == null) return false; Vector3 a = cam.transform.position, d = walk.Position + Vector3.up - a; float n = d.magnitude; if (n < 0.5f) return false; d /= n; float k = Vector3.Dot(at + Vector3.up * 0.6f - a, d); return k > -1f && k < n - 0.45f && (at + Vector3.up * 0.6f - a - d * k).magnitude < r + 0.4f;
        }

        void Show(Beast b, float dt)
        {
            var so = Sorts[(int)b.kind]; var v = b.view; float warn = b.doing == Doing.Warn ? Mathf.Clamp01(b.t / WarnTime) : 0f, pop = b.hurtT > 0f ? 1.18f : 1f; bool air = so.way == Way.Air, moving = b.doing == Doing.Attack;
            // Never on top of Flex: while he can't be hurt, or once it has had its go, it slides off to 1.5 m.
            if (mode == Mode.Walk && !air && (safeT > 0f || noHurt || b.doing == Doing.Calm)) { Vector3 o = b.pos - walk.Position; float up = o.y; o.y = 0f; if (o.sqrMagnitude < 2.25f && Mathf.Abs(up) < 1.6f && walk.OnGround) { Vector3 way = o.sqrMagnitude > 0.02f ? o.normalized : cam.transform.right; b.pos += way * Mathf.Min(9f * dt, 1.5f - o.magnitude); } }
            if (InTheWay(b.pos, 1.0f)) { Vector3 side = cam.transform.right, off = b.pos - walk.Position; b.pos += side * (Vector3.Dot(off, side) < 0f ? -5f : 5f) * dt; }      // steps out of the picture's way
            bool see = !InTheWay(b.pos, 0.35f); var skin = v.body != null ? v.body : v.root; if (skin.gameObject.activeSelf != see) skin.gameObject.SetActive(see);
            if (v.owl != null) { float flap = air ? Mathf.Sin(b.age * (moving ? 9f : 17f)) * 38f + (moving ? 24f : 0f) : b.grounded ? 0f : 45f * Mathf.Sin(b.age * 30f); if (b.kind == Critter.NightOwl) flap = Mathf.Sin(b.age * (moving ? 5f : 8.5f)) * 34f + (moving ? 30f : 4f); v.owl.Pose(b.pos, so.size * pop, 0f, 0f, flap, b.asleep ? 0.8f + 0.05f * Mathf.Sin(b.age * 1.8f) : b.doing == Doing.Warn && !air ? 0.8f : 1f, b.kind == Critter.NightOwl ? Mathf.Max(0.35f, warn) : warn); v.root.rotation = Quaternion.Euler(moving && air ? 25f : 0f, b.yaw, 0f) * Quaternion.Euler(0f, 180f, 0f); return; }
            if (v.wingL != null) { float f = Mathf.Sin(b.age * (moving ? 13f : 21f)) * 42f - 6f; v.wingR.localRotation = Quaternion.Euler(0f, moving ? 18f : 0f, f); v.wingL.localRotation = Quaternion.Euler(0f, moving ? -18f : 0f, -f); }
            v.root.position = b.pos; float lean = b.kind == Critter.Drone ? 0f : air ? moving ? 24f : 6f + 4f * Mathf.Sin(b.age * 5f) : 0f, shake = b.doing == Doing.Warn ? Mathf.Sin(b.age * 60f) * 5f : so.way == Way.Walk ? Mathf.Sin(b.age * (moving ? 34f : 12f)) * (moving ? 6f : 2.5f) : air && b.kind != Critter.GlowBat ? Mathf.Sin(b.age * 38f) * 5f : 0f; if (b.asleep) { lean = 0f; shake = 0f; }
            v.root.rotation = Quaternion.Euler(lean, b.yaw, shake); float squash = so.way == Way.Hop ? b.grounded ? b.doing == Doing.Warn ? 0.72f : 1f : 1.15f : b.doing == Doing.Warn ? 0.86f : 1f; if (b.asleep) squash = 0.80f + 0.05f * Mathf.Sin(b.age * 1.8f); v.body.localScale = new Vector3(2f - squash, squash, 2f - squash) * pop; v.chewer?.Step(dt, b.doing == Doing.Warn, false); if (b.kind == Critter.Drone) v.body.localRotation = Quaternion.Euler(0f, b.age * 200f, 0f);
            bool lit = air && b.doing == Doing.Warn; v.glow.enabled = lit; if (lit) { v.glow.transform.SetPositionAndRotation(b.pos, cam.transform.rotation); v.glow.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, 2.6f, warn); LevelFx.SetGlow(v.glow, (b.kind == Critter.Drone ? Pink : new Color(1f, 0.6f, 0.15f)) * Mathf.Lerp(0.3f, 1.1f, warn)); }
        }
    }
}
