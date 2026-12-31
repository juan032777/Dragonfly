using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The tropical start of level 2 (claude/level-2-remake.md, first part; models: Tools/art/concepts/level-2-tropical/MODELS.md): palms that lean over the path, coconut trees that drop their cocoNuts when you shoot
    /// or bump them (they bonk whoever stands below), pineapples that pop open with moths, and the duck troopers: down on parachutes, marching in a line, slingshots. Hit the leader and the rest crash into him.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The squads: where (z), how many. The first one of every other squad is a captain. On Easy one duck less.</summary>
        static readonly float[][] DuckSpots = { new[] { 46f, 3f }, new[] { 90f, 4f }, new[] { 126f, 4f }, new[] { 160f, 5f } };
        /// <summary>How near he comes before they drop, seconds they float, metres from one to the next, how fast they march, seconds between two shots, seconds a dizzy duck sits.</summary>
        const float DuckComes = 30f, DuckFloats = 3.4f, DuckGap = 1.75f, DuckPace = 2.3f, DuckDizzy = 4.0f; static float DuckRest => Difficulty.Of(3.6f, 2.6f, 1.9f);
        /// <summary>A coconut in the air: seconds at least, more for every metre; how near it hurts.</summary>
        const float NutTime = 0.95f, NutMore = 0.028f, NutHurts = 1.15f;
        /// <summary>Coconut trees: z, side (minus = the sea), 1 = leans over the path. Pineapples: z, side.</summary>
        static readonly float[][] NutTrees = { new[] { 18f, 8.6f, 1f }, new[] { 30f, -7.6f, 1f }, new[] { 41f, 7f, 0f }, new[] { 53f, -8f, 0f }, new[] { 78f, 9.4f, 1f }, new[] { 86f, -7f, 0f }, new[] { 97f, 8f, 0f }, new[] { 121f, -6.8f, 1f }, new[] { 130f, 7f, 0f }, new[] { 152f, 8f, 1f }, new[] { 163f, -7f, 0f }, new[] { 170f, 7f, 0f } }, Pineapples = { new[] { 14f, 4.4f }, new[] { 15.6f, 5.4f }, new[] { 27f, -5f }, new[] { 38f, 6.2f }, new[] { 59f, -6f }, new[] { 76f, 5f }, new[] { 92f, -6.4f }, new[] { 118f, 6f }, new[] { 136f, -6f }, new[] { 137.5f, -5f }, new[] { 155f, -6f }, new[] { 172f, 4.4f } };

        // ----------------------------------------------------------------

        enum Dk { Away, Float, Land, March, Shoot, PickUp, Throw, Bump, Bonk, Dizzy, Out } class Duck { public Transform root, chute, held; public CharacterRig rig; public Transform hand; public Dk s; public Vector3 at, to, fling; public float yaw, t, wait; public int i; public bool captain, shot; public Squad squad; public Nut_ nut; }
        class Squad { public float z, t, rest; public int n; public bool here, done; public readonly List<Duck> ducks = new List<Duck>(); public readonly List<Vector3> trail = new List<Vector3>(); }
        /// <summary>state: 0 on the tree, 1 falling, 2 on the sand, 3 in a duck's hands, 4 flying at Flex, 5 shot back, 6 gone.</summary>
        class Nut_ { public Transform view; public Vector3 home, at, from, to; public float t, time, vy; public int state; public NutTree tree; public Duck aim; public Renderer ring; public bool spare; } class NutTree { public Vector3 foot, top; public Transform view; public float shake; public bool dropped; public Mark mark; } class Pine_ { public Transform shut, open, lid; public Vector3 at; public float t; public bool popped; }
        readonly List<Squad> squads = new List<Squad>(); readonly List<Nut_> cocoNuts = new List<Nut_>(); readonly List<NutTree> nutTrees = new List<NutTree>(); readonly List<Pine_> pines = new List<Pine_>(); Material duckMat; float quackT; int duckTold; bool DuckOnce(int bit) { if ((duckTold & bit) != 0) return false; duckTold |= bit; return true; }
        Material DuckMat { get { if (duckMat == null) { duckMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); duckMat.SetTexture("_BaseMap", Raw("DuckPalette", 64, 2, TextureFormat.RGBA32)); duckMat.SetFloat("_Lift", 0.14f); duckMat.SetFloat("_Shine", 0.12f); } return duckMat; } }

        void BuildTropic()
        {
            foreach (var q in NutTrees)
            {
                bool lean = q[2] > 0f; Vector3 p = BeachRoute.On(q[0], q[1], -0.15f); float yaw = q[1] > 0f ? 180f : 0f; if (!lean) yaw += (q[0] * 37f) % 80f - 40f; var v = PutB(lean ? "CoconutPalmLean" : "CoconutPalm", p, yaw, 1f, DuckMat); Vector3 top = BP(p) + Quaternion.Euler(0f, yaw, 0f) * (lean ? new Vector3(4.2f, 6.4f, 0f) : new Vector3(1.5f, 7.2f, 0.2f)); var tr = new NutTree { foot = BP(p), top = top, view = v }; nutTrees.Add(tr); solids.Add(new RealmLayout.Deck { kind = "disc", x = tr.foot.x, z = tr.foot.z, y = tr.foot.y + 5f, y2 = tr.foot.y + 5f, a = 0.42f, b = 0.42f, thick = 7f });
                for (int i = 0; i < 3; i++) { float a = i * 2.094f + q[0]; AddNut(top + new Vector3(Mathf.Cos(a) * 0.42f, -0.42f, Mathf.Sin(a) * 0.42f), tr); }
            }
            for (int i = 0; i < 8; i++) AddNut(Vector3.zero, null); foreach (var q in Pineapples) { Vector3 p = BeachRoute.On(q[0], q[1], -0.05f); float yaw = q[0] * 53f; pines.Add(new Pine_ { at = BP(p), shut = PutB("PineapplePlant", p, yaw, 1f, DuckMat), open = PutB("PineappleOpen", p, yaw, 1f, DuckMat), lid = PutB("PineappleTop", p + Vector3.up * 1.26f, yaw, 1f, DuckMat) }); }
            string[] silk = { "DuckChuteRed", "DuckChuteYellow", "DuckChuteTeal" }; int k = 0; foreach (var q in DuckSpots) { var s = new Squad { z = q[0], n = (int)q[1] }; for (int i = 0; i < s.n; i++) { var d = new Duck { i = i, squad = s, captain = i == 0 && k % 2 == 1, root = new GameObject("Duck trooper").transform }; d.root.SetParent(beachRoot.transform, false); d.rig = CharacterRig.SpawnBig(d.root, d.captain ? 17 : 16); if (d.rig != null) { Dress(d.rig, DuckMat); foreach (var c in new[] { "Idle", "March", "Float", "Dizzy" }) Loop_(d.rig, c); d.hand = d.rig.Bone("coco"); } d.chute = PutB(silk[(k + i) % 3], Vector3.zero, 0f, 1f, DuckMat); d.held = PutB("BeachCoconut", Vector3.zero, 0f, 1f, DuckMat); d.chute.gameObject.SetActive(false); d.held.gameObject.SetActive(false); d.root.gameObject.SetActive(false); s.ducks.Add(d); } squads.Add(s); k++; }
        }
        void AddNut(Vector3 at, NutTree tree) { var n = new Nut_ { home = at, at = at, tree = tree, spare = tree == null, state = tree == null ? 6 : 0, view = PutB("BeachCoconut", Vector3.zero, 0f, 1f, DuckMat), ring = fx.Glow(beachRoot.transform, Color.black, 1f) }; n.view.position = at; n.view.gameObject.SetActive(tree != null); n.ring.enabled = false; cocoNuts.Add(n); }

        void ResetTropic(float from)
        {
            marks.RemoveAll(m => m.view != null && (m.view.name == "Duck trooper" || m.view.name == "BeachCoconut" || m.view.name == "PineapplePlant" || m.view.name.StartsWith("CoconutPalm"))); bool late = tunnelOn || topLamp;
            foreach (var n in cocoNuts) { n.state = n.spare || late ? 6 : 0; n.at = n.home; n.view.position = n.home; n.view.rotation = Quaternion.identity; n.view.gameObject.SetActive(n.state == 0); n.ring.enabled = false; var k = n; marks.Add(new Mark { r = 0.75f, inside = true, foe = true, pos = n.at, view = n.view, live = () => k.state == 4, hit = (p, d) => NutBack(k) }); }
            foreach (var tr in nutTrees) { tr.dropped = late; tr.shake = 0f; var k = tr; marks.Add(new Mark { r = 1.0f, inside = true, pos = tr.top + Vector3.down * 0.4f, view = tr.view, live = () => !k.dropped, hit = (p, d) => DropNuts(k) }); marks.Add(new Mark { r = 0.55f, inside = true, pos = tr.foot + Vector3.up * 1.4f, view = tr.view, live = () => !k.dropped, hit = (p, d) => DropNuts(k) }); }
            foreach (var q in pines) { q.popped = false; q.t = 0f; q.shut.gameObject.SetActive(true); q.open.gameObject.SetActive(false); q.lid.gameObject.SetActive(false); var k = q; marks.Add(new Mark { r = 0.95f, inside = true, pos = q.at + Vector3.up * 0.9f, view = q.shut, live = () => !k.popped, hit = (p, d) => PopPine(k) }); }
            foreach (var s in squads) { s.here = false; s.done = late || beachLamp && s.z < from; s.t = 0f; s.trail.Clear(); foreach (var d in s.ducks) { d.s = Dk.Away; d.root.gameObject.SetActive(false); d.chute.gameObject.SetActive(false); d.held.gameObject.SetActive(false); d.nut = null; var k = d; marks.Add(new Mark { r = 0.85f, inside = true, foe = true, pos = d.at, view = d.root, live = () => k.s != Dk.Away && k.s != Dk.Out, hit = (p, dir) => HitDuck(k, dir) }); } }
        }

        // ---------------------------------------------------------------- pineapples and coconuts

        void PopPine(Pine_ q) { if (q.popped) return; q.popped = true; q.t = 0f; q.shut.gameObject.SetActive(false); q.open.gameObject.SetActive(true); q.lid.gameObject.SetActive(true); fx.Play("Pop", 1f, 0.1f); fx.Play("Boing", 0.4f, 0.2f); fx.Burst(q.at + Vector3.up * 1.4f, new Color(1f, 0.85f, 0.25f), 34, 5f, 0.36f, 0.7f); Moths(4, q.at + Vector3.up * 1.6f); }
        void DropNuts(NutTree tr) { if (tr.dropped) return; tr.dropped = true; tr.shake = 0.7f; fx.Play("Crack", 0.4f, 0.2f); fx.Play("Boing", 0.5f, 0.15f); fx.Burst(tr.top, new Color(0.35f, 0.75f, 0.35f), 16, 3f, 0.3f, 0.7f); int i = 0; foreach (var n in cocoNuts) if (n.tree == tr && n.state == 0) { n.state = 1; n.t = -0.10f * i++; n.vy = 0f; } }
        void NutBack(Nut_ n)
        {
            if (n.state != 4) return; Duck best = null; float near = 1e9f; foreach (var s in squads) foreach (var d in s.ducks) { if (d.s == Dk.Away || d.s == Dk.Out || d.s == Dk.Float) continue; float q = (d.at - n.at).sqrMagnitude; if (q < near) { near = q; best = d; } } n.state = 5; n.t = 0f; n.from = n.at; n.aim = best; n.to = best != null ? best.at + Vector3.up * 0.9f : n.at + Vector3.up * 12f + Vector3.forward * 14f; n.time = Mathf.Clamp((n.to - n.from).magnitude / 24f, 0.2f, 0.8f); n.ring.enabled = false; fx.Play("Ting", 0.9f); fx.Play("Kong", 0.5f, 0.1f); fx.Burst(n.at, Gold, 18, 5f, 0.3f, 0.4f); if (DuckOnce(2)) Toast("Back to sender!");
        }
        float SandAt(Vector3 p) => BeachRoute.O.y + BeachRoute.Ground(p.x - BeachRoute.O.x, p.z - BeachRoute.O.z);
        void GoneNut(Nut_ n) { n.state = 6; n.view.gameObject.SetActive(false); n.ring.enabled = false; fx.Burst(n.at, new Color(0.55f, 0.36f, 0.2f), 16, 4f, 0.3f, 0.5f); fx.Burst(n.at, Color.white, 8, 3f, 0.25f, 0.4f); }
        bool BonkBelow(Vector3 p) { foreach (var s in squads) foreach (var d in s.ducks) if (d.s != Dk.Away && d.s != Dk.Out && d.s != Dk.Float && new Vector2(d.at.x - p.x, d.at.z - p.z).magnitude < 1.15f && Mathf.Abs(p.y - d.at.y) < 1.9f) { HitDuck(d, Vector3.down); return true; } foreach (var c in shoreCrabs) if (c.s != Crab_.Away && c.s != Crab_.Out && new Vector2(c.at.x - p.x, c.at.z - p.z).magnitude < 1.15f && Mathf.Abs(p.y - c.at.y) < 1.6f) { HitCrab(c, Vector3.down); return true; } return false; }
        void StepNuts(float dt, bool foot)
        {
            foreach (var n in cocoNuts)
            {
                if (n.state == 0 || n.state == 6 || n.state == 3) continue; foreach (var m in marks) if (m.view == n.view) { m.pos = n.at; break; }
                if (n.state == 1) { n.t += dt; if (n.t < 0f) continue; n.vy -= 17f * dt; n.at.y += n.vy * dt; n.at += new Vector3(Mathf.Sin(n.home.x * 9f), 0f, Mathf.Cos(n.home.z * 7f)) * 0.7f * dt; n.view.Rotate(200f * dt, 90f * dt, 0f); float g = SandAt(n.at) + 0.2f; if (n.vy < -2f && BonkBelow(n.at)) { fx.Play("Kong", 1f, 0.1f); GoneNut(n); continue; } if (n.at.y < g) { n.at.y = g; if (n.vy < -4f) { n.vy *= -0.3f; fx.Play("Pop", 0.4f, 0.3f); fx.Burst(n.at, new Color(0.96f, 0.86f, 0.6f), 10, 2.4f, 0.28f, 0.4f); } else { n.state = 2; } } }
                else if (n.state == 4 || n.state == 5)
                {
                    n.t += dt; if (n.state == 5 && n.aim != null) n.to = n.aim.at + Vector3.up * 0.9f; float u = Mathf.Clamp01(n.t / n.time); n.at = Vector3.Lerp(n.from, n.to, u) + Vector3.up * (n.state == 4 ? 2.6f : 0.8f) * 4f * u * (1f - u); n.view.Rotate(500f * dt, 260f * dt, 0f); if (Mathf.Repeat(n.t, 0.05f) < dt) fx.Mote(n.at, Vector3.zero, n.state == 5 ? Gold : new Color(0.95f, 0.9f, 0.8f), 0.3f, 0.35f);
                    if (n.state == 4) { n.ring.enabled = true; n.ring.transform.SetPositionAndRotation(n.to + Vector3.up * 0.12f, Quaternion.LookRotation(Vector3.down, Vector3.forward)); n.ring.transform.localScale = Vector3.one * Mathf.Lerp(4.2f, 2.6f, u); LevelFx.SetGlow(n.ring, new Color(1f, 0.38f, 0.22f) * (0.55f + 0.5f * u)); }
                    if (u >= 1f) { if (n.state == 5) { fx.Play("Kong", 1f, 0.1f); if (n.aim != null) HitDuck(n.aim, (n.to - n.from).normalized); GoneNut(n); continue; } Vector3 d = Me - n.to; if (foot && mode == Mode.Walk && !noHurt && safeT <= 0f && new Vector2(d.x, d.z).magnitude < NutHurts && d.y < 1.1f && d.y > -1.5f) { fx.Play("Kong", 0.8f); Hurt("Bonk!"); } else fx.Play("Pop", 0.5f, 0.25f); fx.Burst(n.to + Vector3.up * 0.2f, new Color(0.96f, 0.84f, 0.55f), 18, 3.6f, 0.32f, 0.5f); if (n.spare) GoneNut(n); else { n.state = 2; n.ring.enabled = false; n.at = n.to + Vector3.up * 0.2f; } }
                }
                n.view.position = n.at;
            }
        }

        // ---------------------------------------------------------------- the duck troopers

        void Quack(float loud, float high = 1f) { if (quackT > 0f) return; quackT = 0.12f; fx.Sing("Croak", loud, 2.3f * high * Random.Range(0.94f, 1.08f)); }
        /// <summary>In a line: a shot at the leader stops him, and the rest crash into him. Anybody else, or a dizzy one, goes flying.</summary>
        void HitDuck(Duck d, Vector3 dir)
        {
            if (d.s == Dk.Away || d.s == Dk.Out) return; fightT = 4f; CountHit(d, d.at); var s = d.squad; bool leader = d == Leader(s) && d.s != Dk.Dizzy && d.s != Dk.Bonk && d.s != Dk.Float && Up(s) > 1; LoseNut(d);
            if (leader) { d.s = Dk.Bonk; d.t = 0f; d.rig?.Restart("Bonk", 0.04f); fx.Play("Kong", 0.9f, 0.08f); fx.Burst(d.at + Vector3.up * 1.4f, Gold, 18, 4f, 0.3f, 0.5f); Quack(0.9f, 1.2f); int k = 0; foreach (var q in s.ducks) if (q != d && q.s != Dk.Away && q.s != Dk.Out && q.s != Dk.Float && q.s != Dk.Dizzy) { LoseNut(q); q.s = Dk.Bump; q.t = -0.22f * ++k; q.shot = false; q.to = d.at - Quaternion.Euler(0f, d.yaw, 0f) * Vector3.forward * (0.55f * k); } if (DuckOnce(4)) Say("Flex", "They all fell over him!"); return; }
            d.s = Dk.Out; d.t = 0f; dir.y = 0f; d.fling = (dir.sqrMagnitude > 0.01f ? dir.normalized : -(Quaternion.Euler(0f, d.yaw, 0f) * Vector3.forward)) * 6f; d.chute.gameObject.SetActive(false); d.rig?.Play("Dizzy", 0.05f); save.creatures++; AmmoBit(d.at + Vector3.up); CountWin(d.at); if (JarOn) Longer(); AddSoul(d.at + Vector3.up * 0.9f, false, false); Moths(d.captain ? 6 : 2, d.at + Vector3.up); fx.Play("Pop", 0.9f, 0.12f); Quack(1f, 1.35f); for (int i = 0; i < 2; i++) fx.Burst(d.at + Vector3.up, i == 0 ? Color.white : new Color(1f, 0.85f, 0.35f), 18, 4.5f, 0.34f, 0.8f); sinceHeart++; if (hearts < maxHearts && sinceHeart >= 5) { sinceHeart = 0; Drop(PickKind.Heart, Gun.None, 0, d.at + Vector3.up * 0.8f); }
        }
        static Duck Leader(Squad s) { foreach (var d in s.ducks) if (d.s != Dk.Away && d.s != Dk.Out) return d; return null; } static int Up(Squad s) { int n = 0; foreach (var d in s.ducks) if (d.s != Dk.Away && d.s != Dk.Out) n++; return n; }
        void LoseNut(Duck d) { d.held.gameObject.SetActive(false); if (d.nut != null) { d.nut.state = 1; d.nut.t = 0f; d.nut.vy = 0f; d.nut.at = d.at + Vector3.up; d.nut.view.gameObject.SetActive(true); d.nut = null; } }

        void StepTropic(float dt, Vector3 l, bool foot)
        {
            quackT -= dt; if (squads.Count == 0 || l.z > 240f || l.z < -40f) return; Vector3 me = Me;
            foreach (var tr in nutTrees) { if (tr.shake > 0f) { tr.shake -= dt; tr.view.position = tr.foot + new Vector3(Mathf.Sin(tr.shake * 60f), 0f, Mathf.Cos(tr.shake * 47f)) * 0.05f * Mathf.Max(0f, tr.shake); } if (!tr.dropped && foot && new Vector2(me.x - tr.foot.x, me.z - tr.foot.z).magnitude < 1.05f && Mathf.Abs(me.y - tr.foot.y) < 2.5f && walk.Velocity.magnitude > 3f) DropNuts(tr); }
            foreach (var q in pines) { if (!q.popped) { if (foot && (me - q.at).magnitude < 1.25f) PopPine(q); continue; } if (q.t > 3f) continue; q.t += dt; float u = q.t; q.lid.position = q.at + new Vector3(0.9f * u, 1.26f + 7.5f * u - 7f * u * u, 0.6f * u); q.lid.Rotate(320f * dt, 200f * dt, 90f * dt); if (q.lid.position.y < q.at.y - 0.2f || u > 2.6f) { q.lid.gameObject.SetActive(false); q.t = 9f; } }
            StepNuts(dt, foot); foreach (var s in squads) StepSquad(s, dt, foot, me);
        }
        void StepSquad(Squad s, float dt, bool foot, Vector3 me)
        {
            float mz = me.z - BeachRoute.O.z; if (!s.here)
            {
                if (s.done || !foot || Talking || mz < s.z - DuckComes || mz > s.z + 12f) return; s.here = true; s.t = 0f; s.rest = 2.4f; s.trail.Clear(); fx.Play("Gull", 0.6f, 0.1f); Quack(0.8f); if (DuckOnce(1)) { Say("Flex", "Ducks? With PARACHUTES?"); Say("Nyx", "And helmets. They're so CUTE."); } int n = Difficulty.Level == 0 ? s.n - 1 : s.n; for (int i = 0; i < s.n; i++) { var d = s.ducks[i]; if (i >= n) { d.s = Dk.Away; continue; } d.s = Dk.Float; d.t = -0.45f * i; d.to = BP(BeachRoute.On(s.z + DuckGap * (i - n * 0.5f), 1.2f * (i % 2 == 0 ? -1f : 1f))); d.to.y = SandAt(d.to); d.at = d.to + Vector3.up * 17f; d.yaw = Bearing(d.to, me); d.shot = false; d.nut = null; d.wait = 0f; }
            }
            s.t += dt; s.rest -= dt; var lead = Leader(s); if (lead == null) { s.here = false; s.done = true; return; } if (Mathf.Abs(mz - s.z) > 62f) { s.here = false; foreach (var d in s.ducks) { d.s = Dk.Away; LoseNut(d); d.root.gameObject.SetActive(false); d.chute.gameObject.SetActive(false); } return; }
            // The leader's way: a big oval over the path. Where he was, the others go.
            bool marching = lead.s == Dk.March, busy = false; foreach (var d in s.ducks) if (d.s == Dk.Shoot || d.s == Dk.PickUp || d.s == Dk.Throw || d.s == Dk.Float || d.s == Dk.Land) busy = true; if (marching && !busy) { lead.wait += dt * DuckPace / 4.6f; Vector3 c = BeachRoute.On(s.z), g = BP(new Vector3(c.x + 5.0f * Mathf.Sin(lead.wait), 0f, s.z + 4.2f * Mathf.Sin(lead.wait * 2f) * 0.6f)); Vector3 step = g - lead.at; step.y = 0f; if (step.magnitude > 0.02f) { Vector3 go = Vector3.ClampMagnitude(step, DuckPace * 1.5f * dt), next = lead.at + go; next.y = SandAt(next); solids.Push(ref next, 0.6f, 1f); lead.at = next; lead.yaw = Mathf.MoveTowardsAngle(lead.yaw, Mathf.Atan2(step.x, step.z) * Mathf.Rad2Deg, 420f * dt); } if (s.trail.Count == 0 || (s.trail[0] - lead.at).magnitude > 0.2f) { s.trail.Insert(0, lead.at); if (s.trail.Count > 90) s.trail.RemoveAt(90); } }
            // One of them stops and shoots; with a coconut at his feet he picks it up and throws it.
            float far = new Vector2(me.x - lead.at.x, me.z - lead.at.z).magnitude; if (marching && !busy && s.rest <= 0f && foot && far < 21f && safeT <= 0.3f) { s.rest = DuckRest; int n = Up(s), pick = Random.Range(0, n); foreach (var d in s.ducks) { if (d.s == Dk.Away || d.s == Dk.Out) continue; if (pick-- > 0) continue; if (d.s != Dk.March) break; Nut_ by = null; foreach (var q in cocoNuts) if (q.state == 2 && (q.at - d.at).magnitude < 3.2f) { by = q; break; } d.t = 0f; d.shot = false; if (by != null) { d.s = Dk.PickUp; d.nut = by; d.rig?.Restart("PickUp", 0.1f); } else { d.s = Dk.Shoot; d.rig?.Restart("Shoot", 0.1f); d.held.gameObject.SetActive(true); } Quack(0.6f); break; } }
            int line = 0; foreach (var d in s.ducks) { if (d.s == Dk.Away) continue; StepDuck(s, d, line, dt, foot, me, busy); if (d.s != Dk.Out) line++; }
        }
        void ThrowNut(Duck d, Vector3 me, bool own)
        {
            Nut_ n = own ? d.nut : null; d.nut = null; d.held.gameObject.SetActive(false); if (n == null) foreach (var q in cocoNuts) if (q.spare && q.state == 6) { n = q; break; } if (n == null) return; Vector3 to = me + new Vector3(walk.Velocity.x, 0f, walk.Velocity.y) * 0.35f; to.y = solids.Floor(to.x, to.z, me.y + 0.5f); n.state = 4; n.t = 0f; n.from = d.hand != null ? d.hand.position : d.at + Vector3.up; n.at = n.from; n.to = to; n.time = NutTime + NutMore * (to - n.from).magnitude; n.view.gameObject.SetActive(true); n.view.position = n.at; fx.Play("Whoosh", 0.55f, 0.15f); fx.Play("Snap", 0.4f, 0.2f);
        }
        void StepDuck(Squad s, Duck d, int line, float dt, bool foot, Vector3 me, bool halt)
        {
            const float F = 1f / 24f; float was = d.t; d.t += dt; if (!d.root.gameObject.activeSelf) d.root.gameObject.SetActive(true); Quaternion turn = Quaternion.Euler(0f, d.yaw, 0f);
            switch (d.s)
            {
                case Dk.Float: { d.rig?.Play("Float", 0.1f); float u = Mathf.Clamp01(d.t / DuckFloats); d.at = d.to + new Vector3(0.9f * Mathf.Sin(d.t * 1.7f + d.i), 17f * (1f - u), 0.4f * Mathf.Cos(d.t * 1.3f + d.i)) * 1f; if (u >= 1f) d.at = d.to; d.chute.gameObject.SetActive(true); turn = Quaternion.Euler(0f, d.yaw, 7f * Mathf.Sin(d.t * 1.7f + d.i)); if (u >= 1f) { d.s = Dk.Land; d.t = 0f; d.rig?.Restart("Land", 0.05f); d.chute.gameObject.SetActive(false); fx.Play("Pop", 0.4f, 0.2f); fx.Burst(d.at + Vector3.up * 2.4f, new Color(1f, 0.9f, 0.7f), 14, 3f, 0.4f, 0.6f); fx.Burst(d.at, new Color(0.96f, 0.86f, 0.6f), 14, 3f, 0.3f, 0.5f); Quack(0.6f); } break; }
                case Dk.Land: if (d.t > 20f * F) { d.s = Dk.March; d.t = 0f; } break;
                case Dk.March:
                    if (line > 0 && s.trail.Count > 0 && !halt) { int k = Mathf.Min(s.trail.Count - 1, Mathf.RoundToInt(line * DuckGap / 0.2f)); Vector3 step = s.trail[k] - d.at; step.y = 0f; if (step.magnitude > 0.08f) { Vector3 next = d.at + Vector3.ClampMagnitude(step, DuckPace * 1.7f * dt); next.y = SandAt(next); solids.Push(ref next, 0.6f, 1f); d.at = next; d.yaw = Mathf.MoveTowardsAngle(d.yaw, Mathf.Atan2(step.x, step.z) * Mathf.Rad2Deg, 480f * dt); } } if (halt) d.yaw = Mathf.MoveTowardsAngle(d.yaw, Bearing(d.at, me), 300f * dt); d.rig?.Play(halt ? "Idle" : "March", 0.12f, 1.1f); if (line == 0 && !halt && Mathf.Repeat(d.t, 0.5f) < dt) fx.Play("Pop", 0.10f, 0.1f, 0f); break;
                case Dk.Shoot: d.yaw = Mathf.MoveTowardsAngle(d.yaw, Bearing(d.at, me), 400f * dt); if (was < 8f * F && d.t >= 8f * F) fx.Play("Snap", 0.4f, 0.1f); if (!d.shot && d.t > 30f * F) { d.shot = true; ThrowNut(d, me, false); } if (d.t > 44f * F) { d.s = Dk.March; d.t = 0f; } break;
                case Dk.PickUp: if (d.nut != null) { if (d.t < 10f * F) { Vector3 to = d.nut.at - turn * Vector3.forward * 0.5f; to.y = d.at.y; d.at = Vector3.MoveTowards(d.at, to, 7f * dt); d.at.y = SandAt(d.at); } else if (d.t > 18f * F && d.nut.state != 3) { d.nut.state = 3; d.nut.view.gameObject.SetActive(false); d.held.gameObject.SetActive(true); fx.Play("Pop", 0.4f); } } if (d.t > 34f * F) { d.s = Dk.Throw; d.t = 0f; d.shot = false; d.rig?.Restart("Throw", 0.03f); } break;
                case Dk.Throw: d.yaw = Mathf.MoveTowardsAngle(d.yaw, Bearing(d.at, me), 500f * dt); if (!d.shot && d.t > 14f * F) { d.shot = true; ThrowNut(d, me, true); } if (d.t > 28f * F) { d.s = Dk.March; d.t = 0f; } break;
                case Dk.Bump: if (d.t < 0f) { d.rig?.Play("March", 0.1f, 1.6f); Vector3 q = Vector3.MoveTowards(d.at, d.to, 7f * dt); q.y = SandAt(q); d.at = q; break; } if (!d.shot) { d.shot = true; d.at = new Vector3(d.to.x, SandAt(d.to), d.to.z); d.rig?.Restart("Bump", 0.03f); fx.Play("Kong", 0.6f, 0.2f); fx.Play("Boing", 0.3f, 0.3f); Quack(0.7f, 1.1f); fx.Burst(d.at + Vector3.up * 1.2f, Gold, 10, 3f, 0.26f, 0.4f); } if (d.t > 20f * F) { d.s = Dk.Dizzy; d.t = 0f; } break;
                case Dk.Bonk: if (d.t > 26f * F) { d.s = Dk.Dizzy; d.t = -0.3f; } break;
                case Dk.Dizzy: d.rig?.Play("Dizzy", 0.1f); if (Mathf.Repeat(d.t, 0.22f) < dt) { float a = d.t * 5f; fx.Mote(d.at + new Vector3(Mathf.Cos(a) * 0.5f, 1.55f, Mathf.Sin(a) * 0.5f), Vector3.zero, Gold, 0.34f, 0.5f); } if (d.t > DuckDizzy) { d.s = Dk.March; d.t = 0f; } break;
                case Dk.Out: { float u = d.t; Vector3 p = d.at + d.fling * u + Vector3.up * (9f * u - 9f * u * u); d.root.SetPositionAndRotation(p, turn * Quaternion.Euler(-500f * u, 0f, 0f)); if (u > 1.15f) { fx.Burst(p, Color.white, 16, 3f, 0.3f, 0.6f); d.s = Dk.Away; d.root.gameObject.SetActive(false); d.at = Vector3.down * 999f; } return; }
            }
            d.root.SetPositionAndRotation(d.at, turn); if (d.chute.gameObject.activeSelf) d.chute.SetPositionAndRotation(d.at, turn); if (d.held.gameObject.activeSelf && d.hand != null) { d.held.position = d.hand.position; d.held.localScale = Vector3.one * (d.s == Dk.Shoot ? 0.75f : 1f); } foreach (var m in marks) if (m.view == d.root) { m.pos = d.at + Vector3.up * 0.85f; break; }
            // On him from above sends him flying; from the side he is solid.
            Vector3 q_ = me - d.at; float far = new Vector2(q_.x, q_.z).magnitude; if (d.s == Dk.Float || !foot || mode != Mode.Walk || far > 1.2f || Mathf.Abs(q_.y) > 2f) return; if (!walk.OnGround && walk.VY < -1f && q_.y > 0.8f) { walk.Launch(9.5f); HitDuck(d, Vector3.down); return; } if (q_.y < 1.2f && far < 0.95f) { Vector3 o = far > 0.05f ? new Vector3(q_.x, 0f, q_.z) / far : Vector3.back; walk.Position += o * (0.95f - far); }
        }
    }
}
