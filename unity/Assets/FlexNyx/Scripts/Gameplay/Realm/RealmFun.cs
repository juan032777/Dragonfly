using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The funny ones: the crab conga, surfing the giant wave, teaching Gerald to fly, and the frog concert. The conga and the concert share one tap-to-the-beat game.</summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- tap to the beat (JUMP)

        readonly List<float> beats = new List<float>(); readonly List<int> beatWas = new List<int>(); float beatT; int beatHits, beatNext; System.Action<int> beatEnd; bool BeatOn => beatEnd != null; float beatFlash; bool songAuto; const float BeatOk = 0.19f;
        void StartBeats(int n, float every, float lead, System.Random r, System.Action<int> end) { beats.Clear(); beatWas.Clear(); float t = lead; for (int i = 0; i < n; i++) { beats.Add(t); beatWas.Add(0); t += r.Next(5) == 0 ? every * 0.5f : r.Next(6) == 0 ? every * 2f : every; } beatT = 0f; beatHits = beatNext = 0; beatEnd = end; }
        void StepBeats(float dt)
        {
            if (!BeatOn) return; beatT += dt; if (beatFlash > 0f) beatFlash -= dt * 4f; bool press = input.MainPressed || (bot || beatNotes != null && songAuto) && beatNext < beats.Count && beatT >= beats[beatNext]; if (press) { int best = -1; float near = BeatOk * Difficulty.Of(1.35f, 1f, 0.8f); for (int i = beatNext; i < beats.Count; i++) if (beatWas[i] == 0 && Mathf.Abs(beats[i] - beatT) < near) { near = Mathf.Abs(beats[i] - beatT); best = i; } if (best >= 0) { beatWas[best] = 1; beatHits++; beatFlash = 1f; if (beatNotes != null) KingNote(beatNotes[best], 0.95f); else fx.Play("Chime", 0.6f, 0.02f * best); } else fx.Play("Ting", 0.25f); }
            while (beatNext < beats.Count && beatT > beats[beatNext] + BeatOk * 1.35f) { if (beatWas[beatNext] == 0) beatWas[beatNext] = -1; beatNext++; } if (beatNext >= beats.Count && beatT > beats[beats.Count - 1] + 0.8f) { var e = beatEnd; beatEnd = null; e(beatHits); }
        }
        void BeatHud(float w, float h)
        {
            if (!BeatOn) return; float y = h * (place == Place.Crab ? 0.27f : 0.44f), x0 = w * 0.24f; Box(new Rect(16f, y - 24f, w - 32f, 48f), new Color(0.05f, 0.08f, 0.18f, 0.72f), 24f); TouchHud.Disc(x0, y, 21f + 5f * Mathf.Max(0f, beatFlash), new Color(0.25f, 0.55f, 0.92f, 0.45f + 0.5f * Mathf.Max(0f, beatFlash)), Color.white); for (int i = beatNext; i < beats.Count; i++) { float x = x0 + (beats[i] - beatT) * w * 0.42f; if (x > w - 34f || x < 28f || beatWas[i] == 1) continue; TouchHud.Disc(x, y, 12f, i % 2 == 0 ? new Color(1f, 0.75f, 0.25f) : new Color(1f, 0.45f, 0.6f), Color.white); } button.fontSize = 14; Label(new Rect(0f, y + 27f, w, 20f), $"JUMP on the beat   {beatHits}/{beats.Count}", button, Color.white);
        }

        // ---------------------------------------------------------------- the crab conga

        class Conga_ { public Transform view; public float lag; } readonly List<BeastView> crabs = new List<BeastView>(); Vector3 cove; float congaT, congaWait = 20f, congaS; int conga; bool congaTest; bool toldConga; Vector3 crabCave; Mark crabMark;
        void SetUpFun()
        {
            cove = OpenNear(470f, -318f, 60f); SetUpCrabDoor(); crabMark = new Mark { r = 3f, live = () => conga > 0 && crabs.Count > 0, hit = (p, d) => Scatter() }; marks.Add(crabMark); SetUpSurf(); SetUpGeraldFlight();
        }
        Vector3 CongaAt(float s) { float a = s / 9f; Vector3 p = conga < 3 ? cove + new Vector3(Mathf.Sin(a) * 9f, 0f, Mathf.Cos(a) * 9f) : Vector3.MoveTowards(congaFrom, crabCave, s); p.y = Mathf.Max(solids.Ground(p.x, p.z), 0f); return p; } Vector3 congaFrom;
        void Scatter() { if (conga == 0) return; if (conga < 4) fx.Play("Pop", 0.8f); foreach (var c in crabs) { fx.Burst(c.root.position + Vector3.up * 0.5f, new Color(1f, 0.5f, 0.3f), 10, 4f, 0.3f, 0.5f); c.root.gameObject.SetActive(false); if (!spareBeasts.TryGetValue(c.kind, out var s)) spareBeasts[c.kind] = s = new Stack<BeastView>(); s.Push(c); } crabs.Clear(); if (conga < 4) Toast("The crabs scatter. They only wanted to dance"); conga = 0; congaWait = 60f; beatEnd = null; }
        void StepConga(float dt, Vector3 me)
        {
            float d = Vector3.Distance(me, cove); if (conga == 0) { if (d > 95f || !Quiet) return; congaWait -= dt; if (congaWait > 0f) return; conga = 1; congaT = congaS = 0f; for (int i = 0; i < 8; i++) { var v = BeastLook(Critter.Crab); v.glow.enabled = false; crabs.Add(v); } if (!toldConga) { toldConga = true; Toast("The tide is out... are those crabs dancing?"); } fx.Play("Chime", 0.5f); return; }
            congaT += dt; if (d > 160f) { conga = 4; Scatter(); return; } float beat = congaT * 2f; congaS += (conga == 3 ? 5.5f : 3.4f) * dt; for (int i = 0; i < crabs.Count; i++) { float s = congaS - i * 1.7f + (conga == 3 ? 14f : 0f); Vector3 p = CongaAt(s), q = CongaAt(s + 0.4f); float hop = Mathf.Abs(Mathf.Sin((beat + i * 0.5f) * Mathf.PI)); crabs[i].root.gameObject.SetActive(true); crabs[i].root.SetPositionAndRotation(p + Vector3.up * hop * 0.35f, Quaternion.Euler(0f, Bearing(p, q) + 25f * Mathf.Sin(beat * Mathf.PI), 14f * Mathf.Sin((beat + i) * Mathf.PI))); } crabMark.pos = crabs[crabs.Count / 2].root.position + Vector3.up * 0.5f;
            if (conga == 1) { Vector3 tail = CongaAt(congaS - 8 * 1.7f - 0.6f); if (congaTest) { congaTest = false; walk.Position = tail; } if (d < 24f && toastT <= 0f) Toast("Get in line behind the last crab"); if (mode == Mode.Walk && Vector3.Distance(walk.Position, tail) < 3f) { conga = 2; Big("Conga!"); fx.PlayMusic("Infinite", 0.4f); StartBeats(14, 0.5f, 1.6f, new System.Random(4), n => { if (n >= Difficulty.Of(5, 8, 10)) { conga = 3; congaFrom = CongaAt(congaS - 8f); congaS = 0f; Big("They like you!"); Toast("Follow the crabs"); fx.Play("LevelClear", 0.8f); } else { fx.PlayMusic(RealmMusic, 1f); Toast("Not quite. The crabs will be back"); conga = 4; Scatter(); } }); } }
            else if (conga == 2) { Vector3 p = CongaAt(congaS - 8 * 1.7f - 0.6f); walk.Position = Vector3.Lerp(walk.Position, p, 1f - Mathf.Exp(-8f * dt)); if (walk.OnGround == false) walk.VY = 0f; bodyYaw = Bearing(CongaAt(congaS - 14.6f), CongaAt(congaS - 13.8f)); }
            else if (conga == 3 && Vector3.Distance(CongaAt(congaS), crabCave) < 0.7f && (save.crab & CrabOpen) == 0) { if (d < 160f && Vector3.Distance(me, crabCave) < 26f && mode == Mode.Walk) CrabsKnock(); else if (toastT <= 0f) Toast("The crabs are waiting by the rocks"); }
            else if (conga == 3 && Vector3.Distance(CongaAt(congaS), crabCave) < 0.7f) { fx.PlayMusic(RealmMusic, 1f); Moths(20, crabCave + Vector3.up); conga = 4; Scatter(); Toast("They dance off home. The door is open");  }
        }

        // ---------------------------------------------------------------- the giant wave

        class SandWall { public RealmLayout.Deck deck; public Vector3 pos; public Transform view; public float hp = 5f; } readonly List<SandWall> walls_ = new List<SandWall>(); Transform bell; Vector3 bellAt; float bellT; bool toldBell;
        void SetUpSurf()
        {
            bellAt = FlatNear(new Vector3(-406f, 3f, -400f), 26f, 40f, new Vector3(-430f, 0f, -350f)); var post = Spawn("BellPost", bellAt, Quaternion.Euler(0f, Bearing(bellAt, Vector3.zero), 0f), 1.2f); bell = new GameObject("Bell").transform; bell.SetParent(transform, false); bell.SetPositionAndRotation(bellAt + Vector3.up * 2.2f, Quaternion.Euler(0f, Bearing(bellAt, Vector3.zero), 0f)); Part("Bell", bell, Vector3.zero, 1.15f); marks.Add(new Mark { pos = bellAt + Vector3.up * 2.9f, r = 1.2f, live = () => walls_.Count == 0 && bellT <= 0f && ride == null, hit = (p, d) => RingBell() });
            if (save.waveMedal > 0) return; for (int i = 0; i < 4; i++) { var at = bellAt + Dir_(i * 90f + 45f) * 2.9f; at.y = land.Height(at.x, at.z) - 0.2f; var w = new SandWall { pos = at, view = Spawn("SandHeap", at, Quaternion.Euler(0f, i * 90f, 0f), 2.1f).transform }; w.deck = Block(at, 1.75f, 2.35f, 1f, true); walls_.Add(w); marks.Add(new Mark { pos = at + Vector3.up * 1.3f, r = 1.9f, live = () => walls_.Contains(w), hit = (p, d) => { w.hp -= p; fx.Play("Pop", 0.4f, 0.2f); fx.Burst(w.pos + Vector3.up * 1.3f, new Color(0.95f, 0.82f, 0.55f), 12, 4f, 0.3f, 0.5f); if (w.hp > 0f) return; walls_.Remove(w); solids.Remove(w.deck); Destroy(w.view.gameObject); fx.Play("Crack", 0.8f); fx.Burst(w.pos + Vector3.up, new Color(0.95f, 0.82f, 0.55f), 60, 7f, 0.5f, 0.9f); Toast(walls_.Count > 0 ? $"{walls_.Count} sand walls left" : "Now ring the bell!"); } }); }
        }
        void StepSurf(float dt, Vector3 me) { if (bellT > 0f) { bellT -= dt; bell.localRotation = Quaternion.Euler(28f * Mathf.Sin(bellT * 9f) * Mathf.Clamp01(bellT), bell.eulerAngles.y, 0f); } if (!toldBell && mode == Mode.Walk && Vector3.Distance(me, bellAt) < 18f && toastT <= 0f) { toldBell = true; Toast(walls_.Count > 0 ? "A bell behind walls of sand. Blast it free!" : "Shoot the bell to call the wave"); } }
        void RingBell()
        {
            bellT = 6f; fx.Play("Chime", 1f, 0f); fx.Play("Thunder", 0.4f); shake = 0.6f; Vector3 eye = bellAt + new Vector3(6f, 9f, 6f), sea = bellAt * 1.6f; sea.y = 4f; Glance(eye, () => sea, 3.2f, "The sea pulls back... and something rises", () => Through(() => { Hush(); LeaveInside(); DropRide(); StartRide(RideKind.Wave, () => { Vector3 at = new Vector3(bellAt.x, bellAt.y + 14f, bellAt.z); OutFlying(at, Bearing(at, Vector3.zero)); fx.PlayMusic(RealmMusic, 1f); int need = 75, medal = rideMoths >= need ? 3 : rideMoths >= need * 0.6f ? 2 : rideMoths >= need * 0.28f ? 1 : 0; bool better = medal > save.waveMedal; Big(medal > 0 ? Medals[medal] + "!" : "What a ride!"); Toast(rideMoths + " moths on the wave" + (medal < 3 ? $". Gold is {need}" : "")); if (better) { if (save.waveMedal == 0) save.golden++; save.waveMedal = medal; Done(Big_.Wave); Moths(20 * medal, at); fx.Play("LevelClear", 1f); } GameState.Save(); }); }));
        }

        // ---------------------------------------------------------------- teaching Gerald to fly

        OwletView flyer; int lesson; float lessonT, lessonWait; Vector3 lessonAt, lessonTo; Vector3 GeraldNest => Tree + new Vector3(5.1f, 19.2f, 14.1f); bool toldLesson;
        void SetUpGeraldFlight() { if (Did(Big_.Gerald)) MakeFlyer(); }
        void MakeFlyer() { if (flyer != null) return; flyer = new OwletView(transform, true, fx); Dress_(flyer); flyer.root.name = "Tumble, flying"; lessonAt = Tree; }
        void StepLessons(float dt, Vector3 me)
        {
            if (Did(Big_.Gerald) && lesson == 0) { MakeFlyer(); bool show = place == Place.Out && ride == null; if (flyer.root.gameObject.activeSelf != show) flyer.root.gameObject.SetActive(show); if (!show) return; Vector3 want = nyxView.position - nyxView.forward * 2.4f + nyxView.right * 1.5f * Mathf.Sin(Time.time * 0.6f) + Vector3.up * (0.6f + 0.4f * Mathf.Sin(Time.time * 2f)); if ((lessonAt - want).sqrMagnitude > 2500f) lessonAt = want; Vector3 was = lessonAt; lessonAt = Vector3.Lerp(lessonAt, want, 1f - Mathf.Exp(-3.4f * dt)); Vector3 go = lessonAt - was; flyer.Pose(lessonAt, 0.42f, 0f, 0f, 45f * Mathf.Sin(Time.time * 16f), 1f); flyer.root.rotation = Quaternion.Euler(0f, (go.sqrMagnitude > 1e-4f ? Mathf.Atan2(go.x, go.z) * Mathf.Rad2Deg : nyxView.eulerAngles.y) + 180f, 0f); return; }
            if (lesson == 0)
            {
                bool foot = mode == Mode.Walk; if (!foot || Talking || !Quiet && treeAt < 0) return; if (lessonWait > 0f) { lessonWait -= dt; return; }
                if (save.geraldFlights < 2) { foreach (var g in geralds) if ((save.gerald & 1 << g.i) != 0 && g.state == 0 && (save.geraldFlights & 1) == (g.i > 0 ? 1 : 0) && Vector3.Distance(g.top, me) < 7f && walk.JustDoubled) { lesson = 1; lessonT = 0f; lessonAt = g.top; g.state = 9; g.t = 0f; lessonOwl = g; Say("Flex", save.geraldFlights == 0 ? "All right, Tumble. Lesson one. Flap!" : "Lesson two. Flap, and then keep flapping."); return; } }
                else if (Vector3.Distance(me, GeraldNest) < 60f) { MakeFlyer(); Vector3 p = GeraldNest + new Vector3(1.6f, 0f, 0.6f); flyer.root.gameObject.SetActive(true); flyer.Pose(p, 0.95f, 0f, 0f, 6f, 1f + 0.03f * Mathf.Sin(Time.time * 4f)); flyer.root.rotation = Quaternion.Euler(0f, Bearing(p, me) + 180f, 0f); if (Vector3.Distance(me, p) < 5.5f) { if (!toldLesson) { toldLesson = true; Say("Flex", "Lesson three, Tumble. The real thing."); Say("Nyx", "He followed you all the way up here. Jump, and he'll jump."); } if (walk.JustJumped && !Talking) { lesson = 3; lessonT = 0f; lessonAt = p; lessonTo = (p - Tree); lessonTo.y = 0f; lessonTo = lessonTo.normalized; } } }
                return;
            }
            lessonT += dt; float lift = 60f * Mathf.Sin(lessonT * 30f);
            if (lesson == 1) { MakeFlyer(); flyer.root.gameObject.SetActive(true); lessonOwl.view.root.gameObject.SetActive(false); float k = Mathf.Clamp01(lessonT / 2.6f); Vector3 head = walk.Position + Vector3.up * 1.75f, p = Vector3.Lerp(lessonOwl.top, head, k * k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 5f + new Vector3(Mathf.Sin(lessonT * 7f), 0f, Mathf.Cos(lessonT * 7f)) * 1.6f * Mathf.Sin(k * Mathf.PI); flyer.Pose(p, 1.0f, 0f, 0f, lift, 1f); flyer.root.rotation = Quaternion.Euler(40f * Mathf.Sin(lessonT * 5f) * (1f - k), lessonT * 700f * (1f - k) + bodyYaw + 180f, 50f * Mathf.Sin(lessonT * 6f) * (1f - k)); if (k >= 1f) { lesson = 2; lessonT = 0f; fx.Play("Pop", 1f); fx.Play("Hoot", 0.9f); fx.Burst(head, Gold, 24, 3f, 0.3f, 0.7f); } }
            else if (lesson == 2) { flyer.Pose(walk.Position + Vector3.up * 1.72f, 1.0f, 0f, 0f, 20f, 0.86f + 0.05f * Mathf.Sin(lessonT * 9f)); flyer.root.rotation = Quaternion.Euler(0f, bodyYaw + 180f, 10f * Mathf.Sin(lessonT * 3f)); if (lessonT > 3.2f) { lesson = 0; lessonWait = 4f; save.geraldFlights++; lessonOwl.state = 0; lessonOwl.view.root.gameObject.SetActive(true); flyer.root.gameObject.SetActive(false); Toast($"Flying lesson {save.geraldFlights} of 3. " + (save.geraldFlights == 1 ? "The next one is at another stump" : "The last one is up in the Giant Tree")); Moths(15, walk.Position + Vector3.up * 2f); GameState.Save(); } }
            else { float t = lessonT; Vector3 p; if (t < 1.0f) p = lessonAt + lessonTo * t * 3.4f + Vector3.up * (2.6f * t - 2.2f * t * t); else if (t < 2.6f) { float u = t - 1f; p = lessonAt + lessonTo * 3.4f + Vector3.up * (0.4f - 9f * u * u * 0.5f) + lessonTo * u; } else { float u = t - 2.6f, a = u * 1.5f; p = lessonAt + lessonTo * (5f + 6f * Mathf.Sin(a)) + Vector3.Cross(Vector3.up, lessonTo) * 9f * (1f - Mathf.Cos(a)) * 0.6f + Vector3.up * (-11.1f + u * 5.2f); if (t - dt < 2.6f) { fx.Play("LevelClear", 1f); Big("Tumble is flying!"); fx.Burst(p, Gold, 60, 6f, 0.4f, 1.2f); } fx.Mote(p, Vector3.zero, Gold, 0.4f, 0.8f); } if (t > 1.2f && t - dt <= 1.2f) { fx.Play("Hoot", 1f); Say("Nyx", "He's falling. He's falling! He's..."); } flyer.Pose(p, 0.95f, 0f, 0f, t < 2.6f ? 60f * Mathf.Sin(t * 40f) : 45f * Mathf.Sin(t * 16f), 1f); flyer.root.rotation = Quaternion.Euler(t < 2.6f ? 50f : 0f, t * (t < 2.6f ? 300f : 86f), 0f); if (t > 7.5f) { lesson = 0; lessonAt = p; save.golden++; Done(Big_.Gerald); Say("Flex", "THAT'S MY GERALD!"); Say("Nyx", "He'll never let us hear the end of it. Come along, then."); } }
        }
        Owlet lessonOwl;

        // ---------------------------------------------------------------- the frog concert

        bool concert; float concertT, concertWait; Vector3 stageAt; bool toldConcert; Vector3 giantWas; bool giantMoved; bool ConcertTime => Clock > SunsetAt - 60f && Clock < SunsetAt + 150f;
        void StepConcert(float dt, Vector3 me)
        {
            if (concertWait > 0f) concertWait -= dt; Vector3 mid_ = new Vector3(-98f, 9f, -470f); float d = Vector3.Distance(me, mid_); if (concert) { concertT += dt; if (mode != Mode.Walk || d > 60f) EndConcert(-1); else { walk.Velocity = Vector2.zero; bodyYaw = Bearing(walk.Position, stageAt); camYaw = Mathf.MoveTowardsAngle(camYaw, bodyYaw, 60f * dt); if (Mathf.Repeat(concertT, 1f) < dt) foreach (var s in singers) if (s != null) fx.Mote(s.position + Vector3.up * 1.4f, new Vector3(Random.Range(-1f, 1f), 2f, 0f), Random.value < 0.5f ? Gold : new Color(0.6f, 1f, 0.8f), 0.5f, 1.6f); if (giantMoved) giRig.Play("Sit"); } return; }
            if (!GoalDone(Frogs) || concertWait > 0f || Talking || fightT > 0f || Racing || BeatOn || horde > 0 || mode != Mode.Walk || d > 22f || singers[1] == null) return; if (!ConcertTime) { if (!toldConcert && !Did(Big_.Concert) && toastT <= 0f && Clock < SunsetAt) { toldConcert = true; Toast("The frogs are practising for sunset. Rest at the lantern?"); } return; }
            stageAt = singers[1].position; if (Vector3.Distance(me, stageAt) > 9f) { if (toastT <= 0f) Toast("The concert is starting! Go to the frogs"); return; }
            concert = true; concertT = 0f; fx.PlayMusic("BoltsLullaby", 0.8f); Big("The frog concert"); tip = "Tap JUMP along with the song"; tipT = 4f; if (Did(Big_.Giant)) { giantMoved = true; giantWas = giant.position; Vector3 back = stageAt + (stageAt - walk.Position).normalized * 62f; back.y = land.Height(back.x, back.z) - 3f; giant.SetPositionAndRotation(back, Quaternion.Euler(0f, Bearing(back, stageAt), 0f)); giant.gameObject.SetActive(true); } StartBeats(30, 0.62f, 2.2f, new System.Random(9), EndConcert);
        }
        void EndConcert(int hits)
        {
            concert = false; beatEnd = null; concertWait = 90f; fx.PlayMusic(RealmMusic, 2f); if (giantMoved) { giantMoved = false; giant.SetPositionAndRotation(giantWas, Quaternion.Euler(0f, giYaw, 0f)); } if (hits < 0) return; bool first = !Did(Big_.Concert); int stars = hits >= 26 ? 3 : hits >= 19 ? 2 : hits >= 10 ? 1 : 0; Big(stars == 3 ? "Encore!" : stars > 0 ? "Bravo!" : "They clap anyway"); fx.Play("LevelClear", 0.9f); for (int i = 0; i < 5; i++) fx.Burst(stageAt + new Vector3(Random.Range(-6f, 6f), 3f + i, Random.Range(-6f, 6f)), i % 2 == 0 ? Gold : new Color(0.7f, 0.6f, 1f), 40, 6f, 0.4f, 1.4f); Moths(10 + stars * 15, stageAt + Vector3.up * 2f); if (first) { save.golden++; Done(Big_.Concert); Say("Nyx", "Look round. That's everyone you helped."); Say("Flex", "...I've got something in my eye. It's a moth. It's a very sad moth."); }
        }
    }
}
