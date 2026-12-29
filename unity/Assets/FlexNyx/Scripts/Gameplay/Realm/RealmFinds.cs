using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Things to find: ten treasure chests (five with a light, five hidden), three frogs in cages at the alien camps who sing in the village
    /// once they are free, a ring race through the floating islands, and Gerald the owlet, who copies Flex's jumps and falls off things.
    /// The places come from Tools/realm/life.py and places.py.
    /// </summary>
    public partial class RealmLevel
    {
        void SetUpFinds() { SetUpChests(); SetUpFrogs(); SetUpRace(); SetUpGerald(); }
        void StepFinds(float dt) { Vector3 me = Me + (mode == Mode.Walk ? Vector3.up * 0.9f : Vector3.zero); StepChests(dt, me); StepFrogs(dt, me); StepFrogPuzzles(dt, me); StepRace(dt); StepGerald(dt, me); }
        void NewFinds() { save.chests = save.frogs = save.gerald = save.raceMedal = 0; save.raceBest = 0f; }
        static readonly Color Gold = new Color(1f, 0.82f, 0.35f);

        // ---------------------------------------------------------------- treasure chests

        class Chest { public int i; public Vector3 pos; public Transform view, lid, beam; public Renderer look; public bool hidden, open, told; public float t; }
        readonly List<Chest> chests = new List<Chest>();

        void SetUpChests()
        {
            if (map.chests != null) foreach (var c in map.chests)
            {
                var at = new Vector3(c.x, c.y, c.z); at.y = solids.Floor(c.x, c.z, c.y + 0.6f); var h = new Chest { i = chests.Count, pos = at, hidden = c.hidden != 0, open = (save.chests & 1 << chests.Count) != 0, view = new GameObject("Chest").transform }; h.view.SetParent(transform, false); h.view.SetPositionAndRotation(at, Quaternion.Euler(0f, c.yaw, 0f));
                Part("Chest", h.view, Vector3.zero); h.lid = new GameObject("lid").transform; h.lid.SetParent(h.view, false); h.lid.localPosition = new Vector3(0f, 0.73f, 0.5f); Part("ChestLid", h.lid, Vector3.zero);
                if (!h.hidden) { h.beam = Beam("Chest light", 0.5f, 30f, Gold, out h.look); h.beam.position = at; h.beam.gameObject.SetActive(!h.open); } if (h.open) h.lid.localRotation = Quaternion.Euler(105f, 0f, 0f); chests.Add(h);
            }
        }
        /// <summary>One of the realm's models as a child, in its own right pose.</summary>
        GameObject Part(string name, Transform parent, Vector3 at, float size = 1f, Material m = null) { var g = Spawn(name, Vector3.zero, Quaternion.identity, size, m); if (g == null) return null; var turn = g.transform.localRotation; g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localRotation = turn; return g; }

        void StepChests(float dt, Vector3 me)
        {
            foreach (var c in chests)
            {
                float d = Vector3.Distance(c.pos + Vector3.up * 0.5f, me); if (c.open) { if (c.t < 1.2f) { c.t += dt; float k = Mathf.Clamp01(c.t / 0.45f); c.lid.localRotation = Quaternion.Euler(105f * (1f - (1f - k) * (1f - k)) + Mathf.Sin(Mathf.Clamp01(c.t - 0.45f) * 14f) * 6f * Mathf.Clamp01(1.2f - c.t), 0f, 0f); } continue; }
                if (c.beam != null) { float eye = Vector3.Distance(c.pos, cam.transform.position); bool lit = eye < 260f; if (c.look.enabled != lit) c.look.enabled = lit; if (lit) { float wide = Mathf.Max(0.45f, eye * 0.009f); c.beam.localScale = new Vector3(wide, 30f, wide); c.look.sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.25f, 0.8f, eye / 90f)); } }
                else if (d < 42f)
                {
                    // Hidden ones only glitter, and Nyx notices.
                    if ((int)(Time.time * 1.6f + c.i) != (int)((Time.time - dt) * 1.6f + c.i)) fx.Burst(c.pos + Vector3.up * Random.Range(0.5f, 1.6f) + Random.insideUnitSphere * 0.7f, Gold, 4, 1.2f, 0.32f, 0.9f); if (!c.told && toastT <= 0f && !Racing) { c.told = true; Toast("Something glitters nearby..."); fx.Play("Chime", 0.4f); nyxRig?.Face("Happy", 1f); }
                }
                if (mode == Mode.Fly && d < 9f && toastT <= 0f && !Racing) Toast("Land to open the chest"); if (mode != Mode.Walk || d > 2.1f) continue;
                c.open = true; c.t = 0f; save.chests |= 1 << c.i; Fill(Charge.Hidden, "Found!", c.pos); int n = Count(save.chests); if (c.beam != null) c.beam.gameObject.SetActive(false); fx.Play("Crack", 0.7f); fx.Play("MothGold", 0.9f); fx.Burst(c.pos + Vector3.up, Gold, 60, 5f, 0.4f, 1.1f); nyxRig?.Face("Happy", 1.5f);
                Moths(c.hidden ? 50 : 30, c.pos + Vector3.up * 1.2f); if (c.hidden) { save.golden++; soulFlash = 1.6f; Big("Golden heart!"); fx.Play("LevelClear", 0.8f); } else { Drop(PickKind.Heart, Gun.None, 0, c.pos + Vector3.up * 1.4f + c.view.rotation * new Vector3(1.3f, 0f, -1.2f)); Big("Treasure!"); fx.Play("Star", 0.8f); }
                GiveItem(c.i % 4); if (n == chests.Count) Toast(n == chests.Count ? "That was the last chest. You found them all!" : $"Chest {n} of {chests.Count}"); GameState.Save();
            }
        }

        // ---------------------------------------------------------------- three caged frogs

        class Prisoner { public int i; public Vector3 pos, from; public Transform cage, frog; public Post camp; public float t, croak, yaw; public int state; }
        readonly List<Prisoner> prisoners = new List<Prisoner>(); readonly Transform[] singers = new Transform[3]; float choirT;

        Transform NewFrog(float size) { var v = new GameObject("Frog").transform; v.SetParent(transform, false); var p = PropSet.Load("ancientforest")?.Get("Frog"); if (p != null) { var g = Instantiate(p, v); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * p.transform.localRotation; g.transform.localScale = p.transform.localScale * size; foreach (var q in g.GetComponentsInChildren<Renderer>()) { q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; q.receiveShadows = false; } } return v; }

        // 0: in the camp in the Ancient Forest (a fight). 1: buried in one of five sand heaps on the beach (listen for the croak). 2: by the pool in Crab Cove, locked by three lamps you have to put out together.
        class Heap { public Vector3 pos; public Transform view; public bool gone; public float t; public RealmLayout.Deck deck; } readonly List<Heap> heaps = new List<Heap>(); int croakHeap; float heapCroak = 1f; bool toldHeap;
        class PinkLight { public Vector3 pos; public Transform ball; public Renderer glow; public float off; } readonly List<PinkLight> pinkLights = new List<PinkLight>(); float lampTick; bool toldLamps; const float LampOff = 22f;
        Vector3 FrogPlace(int i) => i == 1 ? HeapMid : i < 2 ? Spot3(map.cages[0]) : Spot3(map.cages[1]); Vector3 Spot3(RealmLayout.Spot s) => new Vector3(s.x, land.Height(s.x, s.z), s.z); Vector3 HeapMid { get { Vector3 m = Vector3.zero; foreach (var h in map.heaps) m += Spot3(h) / map.heaps.Length; return m; } }

        void SetUpFrogs()
        {
            for (int i = 0; i < 3; i++)
            {
                if ((save.frogs & 1 << i) != 0) { AddSinger(i); continue; } if (i == 1) continue; var at = FrogPlace(i); var p = new Prisoner { i = i, pos = at, camp = i == 0 ? posts[3] : null, cage = Spawn("Cage", at, Quaternion.Euler(0f, 25f + i * 70f, 0f), 1.15f)?.transform, frog = NewFrog(1.35f), croak = i }; p.frog.position = at + Vector3.up * 0.3f; prisoners.Add(p);
            }
            if ((save.frogs & 2) == 0) { croakHeap = Random.Range(0, map.heaps.Length); foreach (var s in map.heaps) { var h = new Heap { pos = Spot3(s) }; h.view = Spawn("SandHeap", h.pos, Quaternion.Euler(0f, s.x * 50f, 0f), 1.1f).transform; h.deck = Block(h.pos, 1.05f, 1.2f, 1f, true); heaps.Add(h); marks.Add(new Mark { pos = h.pos + Vector3.up * 0.7f, r = 1.35f, live = () => !h.gone, hit = (pw, d) => OpenHeap(h) }); } }
            foreach (var s in map.lamps) { var at = Spot3(s); Spawn("PinkLamp", at, Quaternion.identity, 2.5f); Block(at, 1.0f, 0.72f, 1f, true); Block(at, 0.34f, 9f, 1f, true); var q = new PinkLight { pos = at + Vector3.up * 10.25f }; q.ball = Spawn("LampBall", at, Quaternion.identity, 2.5f, glowMat).transform; q.glow = fx.Glow(transform, Pink * 0.8f, 11f); q.glow.transform.SetParent(q.ball, true); q.glow.transform.position = q.pos; var up = Beam("Lamp light", 0.7f, 45f, Pink, out var ul); ul.sharedMaterial.SetFloat("_Power", 0.4f); up.position = q.pos; up.SetParent(q.ball, true); if ((save.frogs & 4) != 0) q.ball.gameObject.SetActive(false); pinkLights.Add(q); marks.Add(new Mark { pos = q.pos, r = 2.3f, live = () => q.off <= 0f && (save.frogs & 4) == 0, hit = (pw, d) => LampOut(q) }); }
        }
        void OpenHeap(Heap h)
        {
            h.gone = true; solids.Remove(h.deck); h.view.gameObject.SetActive(false); fx.Play("Pop", 0.8f); fx.Burst(h.pos + Vector3.up * 0.6f, new Color(0.95f, 0.82f, 0.55f), 50, 5f, 0.4f, 0.9f); int k = heaps.IndexOf(h);
            if (k != croakHeap) { var b = AddBeast(Critter.Crab, h.pos, null); b.yaw = Bearing(h.pos, Me); b.life = 60f; Toast("A crab! Listen for the croak"); return; }
            var p = new Prisoner { i = 1, pos = h.pos, frog = NewFrog(1.35f), state = 1, from = h.pos }; p.frog.position = h.pos; prisoners.Add(p); Freed(p);
        }
        void LampOut(PinkLight q)
        {
            q.off = LampOff; q.ball.gameObject.SetActive(false); fx.Play("Shatter", 0.7f); fx.Burst(q.pos, Pink, 40, 5f, 0.4f, 0.8f); int n = 0; foreach (var l in pinkLights) if (l.off > 0f) n++; if (n < 3) { Big(n + " of 3 lamps"); if (!toldLamps) { toldLamps = true; tip = "Put out all three before they light up again"; tipT = 5f; } return; }
            foreach (var p in prisoners) if (p.i == 2 && p.state == 0) { p.state = 1; p.t = 0f; p.from = p.pos + Vector3.up * 0.3f; if (p.cage != null) Destroy(p.cage.gameObject); foreach (var l in pinkLights) l.off = 99999f; Freed(p); break; }
        }
        /// <summary>One more frog is free.</summary>
        void Freed(Prisoner p)
        {
            save.frogs |= 1 << p.i; fx.Play("Crack", 1f); fx.Play("Shatter", 0.6f); fx.Burst(p.pos + Vector3.up * 1.2f, new Color(0.7f, 1f, 0.8f), 50, 5f, 0.35f, 0.8f); int n = Count(save.frogs); Big("Free!"); Toast(n < 3 ? $"Frog {n} of 3 hops home to the village" : "The frog choir is complete!"); fx.Play("LevelClear", 0.7f); nyxRig?.Face("Happy", 1.5f); Moths(20, p.pos + Vector3.up); if (n == 3) { save.golden++; soulFlash = 1.6f; Say("Nyx", "They gave us their whistle! Blow it, and the whole choir sings a lullaby. Nobody stays awake through that."); GoalFinished(Frogs); } SaveNear(p.pos); GameState.Save();
        }
        void StepFrogPuzzles(float dt, Vector3 me)
        {
            if (heaps.Count > 0 && (save.frogs & 2) == 0) { float d = Vector3.Distance(HeapMid, me); if (d < 45f) { var h = heaps[croakHeap]; heapCroak -= dt; h.t += dt; if (heapCroak <= 0f) { heapCroak = Random.Range(1.5f, 2.6f); h.t = 0f; float n = Vector3.Distance(h.pos, me); fx.Play("Croak", Mathf.Lerp(0.8f, 0.12f, n / 40f), 0.05f); fx.Burst(h.pos + Vector3.up * 1.1f, new Color(0.95f, 0.82f, 0.55f), 7, 1.6f, 0.22f, 0.5f); } float k = h.t < 0.4f ? Mathf.Sin(h.t / 0.4f * Mathf.PI) * 0.09f : 0f; h.view.position = h.pos + Vector3.up * k; if (!toldHeap && d < 20f && mode == Mode.Walk && !Talking) { toldHeap = true; Say("Flex", "Did that sand just croak?"); Say("Nyx", "One of these heaps is a frog. Listen!"); } } }
            foreach (var q in pinkLights) if (q.ball.gameObject.activeSelf) q.glow.transform.rotation = cam.transform.rotation;
            bool any = false; float left_ = 0f; foreach (var q in pinkLights) { if (q.off <= 0f || q.off > 9999f) continue; q.off -= dt; any = true; left_ = Mathf.Max(left_, 1f); if (q.off <= 0f) { q.ball.gameObject.SetActive(true); fx.Play("Zap", 0.5f); fx.Burst(q.pos, Pink, 20, 3f, 0.3f, 0.5f); if ((q.pos - me).sqrMagnitude < 160f * 160f) Toast("A lamp lit up again"); } }
            if (any && Vector3.Distance(pinkLights[0].pos, me) < 170f) { lampTick -= dt; float low = 99f; foreach (var q in pinkLights) if (q.off > 0f && q.off < low) low = q.off; if (lampTick <= 0f) { lampTick = low < 5f ? 0.4f : 0.9f; fx.Play("Ting", 0.3f, 0f); } }
        }
        void AddSinger(int i) { if (singers[i] != null) return; float a = (200f + i * 26f) * Mathf.Deg2Rad; var at = new Vector3(-98f + Mathf.Sin(a) * 14.5f, 0f, -470f + Mathf.Cos(a) * 14.5f); at.y = land.Height(at.x, at.z); singers[i] = NewFrog(1.5f - i * 0.17f); singers[i].SetPositionAndRotation(at, Quaternion.Euler(0f, Bearing(at, new Vector3(-98f, 0f, -487f)), 0f)); }
        bool Guarded(Prisoner p) => p.camp == null || p.camp.away <= 0f && !(p.camp.here && greys.Alive(p.camp.group) == 0);

        void StepFrogs(float dt, Vector3 me)
        {
            for (int k = prisoners.Count - 1; k >= 0; k--)
            {
                var p = prisoners[k]; p.t += dt; float d = Vector3.Distance(p.pos + Vector3.up, me); if (p.state == 0)
                {
                    if (d > 120f) continue; p.yaw = Mathf.MoveTowardsAngle(p.yaw, Bearing(p.pos, me), 200f * dt); float hop = Mathf.Abs(Mathf.Sin(p.t * 3.2f)) * (d < 25f ? 0.28f : 0.08f); p.frog.SetPositionAndRotation(p.pos + Vector3.up * (0.3f + hop), Quaternion.Euler(0f, p.yaw, 0f)); p.croak -= dt; if (d < 32f && p.croak <= 0f) { p.croak = Random.Range(2.6f, 4.5f); fx.Play("Croak", 0.5f, 0.12f); }
                    if (mode != Mode.Walk || d > 2.9f) continue; if (Guarded(p)) { if (toastT <= 0f) { Toast(p.i == 2 ? "Three red lamps keep it locked" : "Beat the camp, then free the frog"); fx.Play("Ting", 0.4f); } continue; }
                    p.state = 1; p.t = 0f; p.from = p.pos + Vector3.up * 0.3f; if (p.cage != null) Destroy(p.cage.gameObject); Freed(p); continue;
                }
                // Off he goes, in five happy hops.
                float u = p.t / 0.62f; int step = (int)u; if (step >= 6) { fx.Burst(p.frog.position + Vector3.up * 0.4f, new Color(0.6f, 1f, 0.5f), 26, 3f, 0.3f, 0.7f); fx.Play("Pop", 0.6f); Destroy(p.frog.gameObject); prisoners.RemoveAt(k); AddSinger(p.i); continue; }
                float home = Bearing(p.pos, new Vector3(-98f, 0f, -470f)), f = u - step; Vector3 go = Quaternion.Euler(0f, home, 0f) * Vector3.forward, a0 = p.pos + go * (step * 2.6f - (step == 0 ? 0f : 0f)), a1 = p.pos + go * ((step + 1) * 2.6f); a0.y = step == 0 ? p.from.y : solids.Floor(a0.x, a0.z, p.pos.y + 3f); a1.y = solids.Floor(a1.x, a1.z, p.pos.y + 3f); if ((int)((p.t - dt) / 0.62f) != step) fx.Play("Croak", 0.5f, 0.25f); p.frog.SetPositionAndRotation(Vector3.Lerp(a0, a1, f) + Vector3.up * Mathf.Sin(f * Mathf.PI) * 1.7f, Quaternion.Euler(-30f * Mathf.Cos(f * Mathf.PI), home, 0f));
            }
            // The choir by the village pond.
            int here = Count(save.frogs); if (here == 0 || (me - new Vector3(-98f, 9f, -470f)).sqrMagnitude > 45f * 45f) return; choirT += dt;
            for (int i = 0; i < 3; i++)
            {
                var s = singers[i]; if (s == null) continue; float beat = Mathf.Repeat(choirT - i * 0.45f, 1.8f); float puff = beat < 0.4f ? Mathf.Sin(beat / 0.4f * Mathf.PI) : 0f; s.localScale = new Vector3(1f + 0.14f * puff, 1f + 0.2f * puff, 1f + 0.14f * puff); var q = s.position; q.y = land.Height(q.x, q.z) + 0.25f * puff; s.position = q;
                if (beat < dt) { fx.Play("Croak", 0.35f, 0f, 0.05f); fx.Mote(s.position + Vector3.up * 1.5f, new Vector3(Random.Range(-0.4f, 0.4f), 1.6f, 0f), i == 0 ? new Color(1f, 0.8f, 0.3f) : i == 1 ? new Color(0.4f, 0.9f, 1f) : new Color(1f, 0.5f, 0.8f), 0.55f, 1.5f); }
            }
        }

        // ---------------------------------------------------------------- the ring race

        readonly List<Vector3> rings = new List<Vector3>(); readonly List<Transform> ringViews = new List<Transform>(); int ringNext = -1; float raceT, raceLen, raceAgain; Material ringMat; bool Racing => ringNext > 0;
        static readonly string[] Medals = { "", "Bronze", "Silver", "Gold" }; static readonly int[] MedalMoths = { 0, 20, 40, 80 }; const float RingPass = 6.6f;
        /// <summary>Flat-out time for the speed Nyx is set to, times a little more for each medal.</summary>
        float MedalTime(int medal) => raceLen / (tuning.cruiseSpeed * tuning.boostMultiplier) * (medal == 3 ? 1.22f : medal == 2 ? 1.5f : 2.1f);

        void SetUpRace()
        {
            if (map.rings == null) return; ringMat = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); ringMat.color = new Color(1f, 0.72f, 0.12f); ringMat.SetColor("_BaseColor", ringMat.color); ringMat.SetColor("_EmissionColor", new Color(1.15f, 0.62f, 0.05f)); for (int i = 0; i + 2 < map.rings.Length; i += 3) rings.Add(new Vector3(map.rings[i], map.rings[i + 1], map.rings[i + 2]));
            for (int i = 0; i < rings.Count; i++) { if (i > 0) raceLen += Vector3.Distance(rings[i - 1], rings[i]); Vector3 d = rings[Mathf.Min(i + 1, rings.Count - 1)] - rings[Mathf.Max(i - 1, 0)]; d.y *= 0.4f; var v = Spawn("RaceRing", rings[i], Quaternion.LookRotation(d), i == 0 ? 1.15f : 1f); ringViews.Add(v != null ? v.transform : new GameObject("Ring").transform); }
            PaintRings();
        }
        void PaintRings() { for (int i = 0; i < ringViews.Count; i++) { bool next = Racing ? i == ringNext : i == 0; ringViews[i].gameObject.SetActive(!Racing || i >= ringNext); foreach (var r in ringViews[i].GetComponentsInChildren<Renderer>()) r.sharedMaterial = next ? ringMat : still; } }

        void StepRace(float dt)
        {
            if (rings.Count < 3) return; if (raceAgain > 0f) raceAgain -= dt; Vector3 p = sim.Position; if (Racing) { airWait = Mathf.Max(airWait, 5f); raceT += dt; }
            int want = Racing ? ringNext : 0; if (ringViews[want].gameObject.activeSelf) ringViews[want].localScale = ringViews[want].localScale.normalized * ringBase(want) * (1f + 0.05f * Mathf.Sin(Time.time * 5f));
            if (!Racing) { if (mode != Mode.Fly || raceAgain > 0f || drop == DropState.Warn || drop == DropState.Fight || Vector3.Distance(p, rings[0]) > RingPass) return; ringNext = 1; raceT = 0f; Big("GO!"); fx.Play("Star", 1f); fx.Burst(rings[0], Gold, 40, 7f, 0.5f, 0.8f); tip = "Fly through every ring. Hold BOOST!"; tipT = 4f; PaintRings(); return; }
            if (mode != Mode.Fly && mode != Mode.Landing || mode == Mode.Landing) { StopRace("Race over: you landed"); return; } if (raceT > MedalTime(1) * 1.7f) { StopRace("Race over: out of time"); return; }
            if (Vector3.Distance(p, rings[ringNext]) > RingPass) return; fx.Play("Chime", 0.7f, 0f); fx.Burst(rings[ringNext], Gold, 26, 6f, 0.45f, 0.6f); ringNext++; if (ringNext < rings.Count) { PaintRings(); return; }
            float t = raceT; int medal = t <= MedalTime(3) ? 3 : t <= MedalTime(2) ? 2 : t <= MedalTime(1) ? 1 : 0; bool best = save.raceBest <= 0f || t < save.raceBest; if (best) save.raceBest = t; int pay = 0; for (int m = save.raceMedal + 1; m <= medal; m++) pay += MedalMoths[m]; if (medal == 3 && save.raceMedal < 3) { save.golden++; soulFlash = 1.6f; } bool first = save.raceMedal == 0 && medal > 0; if (medal > save.raceMedal) Fill(Charge.Medal, "Medal!", Me); save.raceMedal = Mathf.Max(save.raceMedal, medal); if (first) { Say("Nyx", "Look! The wind left me a feather. I could hold still in a storm with this."); GoalFinished(Race); }
            ringNext = -1; raceAgain = 4f; PaintRings(); Big(medal > 0 ? Medals[medal] + "!" : "Finished!"); Toast($"{t:0.0} seconds" + (best ? ", your best yet" : "") + (medal < 3 ? $". {Medals[medal + 1]} is {MedalTime(medal + 1):0}" : "")); fx.Play("LevelClear", 1f); nyxRig?.Face("Happy", 2f); fx.Burst(p, Gold, 70, 8f, 0.5f, 1.2f); if (pay > 0) Moths(pay, p); GameState.Save();
        }
        readonly Dictionary<int, float> ringSizes = new Dictionary<int, float>(); float ringBase(int i) { if (!ringSizes.TryGetValue(i, out var s)) ringSizes[i] = s = ringViews[i].localScale.magnitude; return s; }
        void StopRace(string why) { ringNext = -1; raceAgain = 4f; Toast(why); fx.Play("Ting", 0.6f); PaintRings(); }

        // ---------------------------------------------------------------- Gerald

        class Owlet { public Vector3 top, pos, side; public OwletView view; public int state, copies, i; public float t, yaw, up; public bool met; }
        readonly List<Owlet> geralds = new List<Owlet>(); const float GeraldSize = 1.15f;

        void SetUpGerald()
        {
            if (map.gerald != null) foreach (var g in map.gerald)
            {
                var at = new Vector3(g.x, land.Height(g.x, g.z), g.z); Spawn("Stump", at, Quaternion.Euler(0f, g.x * 31f, 0f), 1.1f); var o = new Owlet { i = geralds.Count, top = at + Vector3.up * 1.05f, view = new OwletView(transform, true, fx) }; o.pos = o.top; Dress_(o.view); o.view.root.name = "Tumble"; o.view.root.gameObject.SetActive(false); geralds.Add(o);
            }
        }

        void StepGerald(float dt, Vector3 me)
        {
            foreach (var g in geralds)
            {
                float d = Vector3.Distance(g.top, me); bool near = d < 90f; if (g.view.root.gameObject.activeSelf != near) g.view.root.gameObject.SetActive(near); if (!near) continue; bool foot = mode == Mode.Walk; g.t += dt; float lift = 0f, squash = 1f, roll = 0f, pitch = 0f; if (g.state <= 1) g.yaw = Mathf.MoveTowardsAngle(g.yaw, Bearing(g.top, me), 260f * dt);
                if (foot && d < 11f && !g.met) { g.met = true; tip = "That's Tumble. He copies everything Flex does. Try jumping!"; tipT = 5f; fx.Play("Hoot", 0.7f); }
                switch (g.state)
                {
                    case 0:      // watching
                        squash = 1f + 0.025f * Mathf.Sin(g.t * 3f); if (foot && d < 16f && (walk.JustJumped || walk.JustDoubled)) { g.state = 1; g.t = 0f; } break;
                    case 1: squash = Mathf.Lerp(1f, 0.68f, g.t / 0.32f); if (g.t > 0.36f) { g.state = 2; g.t = 0f; g.up = 6.4f; fx.Play("Flap", 0.5f, 0.2f); } break;      // here goes...
                    case 2: g.up -= 15f * dt; g.pos.y += g.up * dt; lift = 48f * Mathf.Sin(g.t * 42f); squash = 1.08f; if (g.up < 0f && g.pos.y <= g.top.y) { g.pos = g.top; g.state = 3; g.t = 0f; fx.Play("Pop", 0.4f); } break;
                    case 3:      // nearly...
                        roll = Mathf.Sin(g.t * 13f) * 26f * Mathf.Clamp01(g.t * 2f); lift = 40f * Mathf.Sin(g.t * 34f); if (g.t > 0.95f) { g.state = 4; g.t = 0f; g.side = Quaternion.Euler(0f, g.yaw, 0f) * Vector3.right * (g.copies % 2 == 0 ? 1f : -1f); fx.Play("Hoot", 0.8f, 0.2f); } break;
                    case 4:      // ...and off
                        { float k = Mathf.Clamp01(g.t / 0.5f); Vector3 low = g.top + g.side * 1.75f; low.y = land.Height(low.x, low.z) + 0.22f; g.pos = Vector3.Lerp(g.top, low, k); g.pos.y = Mathf.Lerp(g.top.y, low.y, k * k) + Mathf.Sin(k * Mathf.PI) * 0.35f; roll = -(g.copies % 2 == 0 ? 1f : -1f) * 95f * k; lift = 60f; if (k >= 1f) { g.state = 5; g.t = 0f; g.copies++; fx.Play("Pop", 0.8f, 0.1f); fx.Burst(low, new Color(1f, 0.95f, 0.6f), 12, 2.4f, 0.28f, 0.6f); if (g.copies == 3 && (save.gerald & 1 << g.i) == 0) { save.gerald |= 1 << g.i; Toast("Tumble is very proud of himself"); Moths(15, low + Vector3.up); fx.Play("Star", 0.7f); GameState.MarkDirty(); } } break; }
                    case 5: roll = -((g.copies - 1) % 2 == 0 ? 1f : -1f) * 95f; lift = 55f + 5f * Mathf.Sin(g.t * 9f); if ((int)(g.t * 5f) != (int)((g.t - dt) * 5f)) fx.Mote(g.pos + new Vector3(Mathf.Sin(g.t * 7f) * 0.5f, 0.9f, Mathf.Cos(g.t * 7f) * 0.5f), Vector3.up * 0.2f, Gold, 0.35f, 0.5f); if (g.t > 1.5f) { g.state = 6; g.t = 0f; g.side = g.pos; fx.Play("Flap", 0.4f, 0.2f); } break;      // seeing stars
                    case 6: { float k = Mathf.Clamp01(g.t / 0.7f); g.pos = Vector3.Lerp(g.side, g.top, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 1.1f; lift = 50f * Mathf.Sin(g.t * 40f); if (k >= 1f) { g.pos = g.top; g.state = 0; g.t = 0f; } break; }
                }
                g.view.Pose(g.pos, GeraldSize, 0f, 0f, lift, squash); g.view.root.rotation = Quaternion.Euler(0f, g.yaw, 0f) * Quaternion.Euler(pitch, 0f, roll) * Quaternion.Euler(0f, 180f, 0f);
            }
        }

        // ---------------------------------------------------------------- screen

        void FindSigns(Vector3 me, float w, float h)
        {
            if (Racing) { Sign(rings[ringNext], me, new Color(0.9f, 0.62f, 0.12f, 0.95f), -1, (ringNext + 1).ToString(), w, h, 9f); return; }
            if (mode == Mode.Fly && save.raceMedal < 3 && rings.Count > 2 && (Vector3.Distance(rings[0], me) < 230f || me.y > 80f && Vector3.Distance(rings[0], me) < 420f)) Sign(rings[0], me, new Color(0.9f, 0.62f, 0.12f, 0.95f), -1, "GO", w, h, 12f);
        }
        void RaceHud(float w)
        {
            if (!Racing) return; bool wide = Screen.width > Screen.height; float y = wide ? Top + 28f : HeartsY + 80f; int medal = raceT <= MedalTime(3) ? 3 : raceT <= MedalTime(2) ? 2 : raceT <= MedalTime(1) ? 1 : 0; big.fontSize = 32; Label(new Rect(0f, y, w, 40f), $"{raceT:0.0}", big, medal == 3 ? new Color(1f, 0.86f, 0.35f) : medal == 2 ? new Color(0.9f, 0.94f, 1f) : medal == 1 ? new Color(0.95f, 0.65f, 0.4f) : Color.white);
            button.fontSize = 14; Label(new Rect(0f, y + 37f, w, 22f), $"Ring {ringNext + 1} of {rings.Count}" + (medal > 0 ? $"  ·  {Medals[medal]} until {MedalTime(medal):0}" : ""), button, Color.white);
        }
    }
}
