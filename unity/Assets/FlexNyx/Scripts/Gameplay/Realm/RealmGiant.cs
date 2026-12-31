using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Enchanted Forest: three stone faces by a round pool beside the temple. Shoot one and it turns, and so does the next one. With all three looking at
    /// the pool the water runs out, and its floor turns out to be a hand. The stone giant stands up, asleep; Flex climbs him on mossy ledges, holds still
    /// when he shakes, and lights three moon marks. Awake again he sits down by the temple for good. Gives the Moon Shot: hold FIRE.
    /// </summary>
    public partial class RealmLevel
    {
        class Ledge { public Vector3 at; public RealmLayout.Deck deck; public Transform view; }
        class Face_ { public Transform view; public bool on; public float yaw, turn; public Vector3 pos; } readonly List<Face_> faces = new List<Face_>();
        class MoonM { public Vector3 pos; public bool lit; public Transform view; public float need; public string bone; public Vector3 at; } readonly List<MoonM> moonMarks = new List<MoonM>();
        enum Giant_ { Pool, Rise, Climb, Wake, Sits } Giant_ gi; float giT, poolLow, poolWant, shakeWait = 9f, shakeNow = -1f; Vector3 poolAt, giAt; float giYaw; Transform giant, poolView, handSleeps; CharacterRig giRig; readonly List<Ledge> giLedges = new List<Ledge>(); int giBest = -1; RealmLayout.Deck palmDeck, seatDeck; bool toldFaces, toldShake; const float PoolR = 9f; readonly List<RealmLayout.Deck> giSolid = new List<RealmLayout.Deck>();

        void SetUpGiant()
        {
            poolAt = FlatNear(new Vector3(460f, 3.8f, -76f), 40f, 58f, new Vector3(454f, 0f, -117f)); poolAt.y = land.Height(poolAt.x, poolAt.z); giAt = poolAt; giYaw = Bearing(poolAt, new Vector3(460f, 0f, -76f));
            giant = new GameObject("Stone giant").transform; giant.SetParent(transform, false); giant.SetPositionAndRotation(giAt, Quaternion.Euler(0f, giYaw, 0f)); giRig = Big_Rig(1, giant, "Sit");
            if (Did(Big_.Giant)) { gi = Giant_.Sits; giRig.Hold("Sit"); GiantSolids(); giRig.Play("Sit"); return; }
            giant.gameObject.SetActive(false); handSleeps = new GameObject("The hand").transform; handSleeps.SetParent(transform, false); handSleeps.SetPositionAndRotation(poolAt - Vector3.up * 0.35f, Quaternion.Euler(0f, giYaw, 0f)); Part("GiantHand", handSleeps, Vector3.zero, 1.15f); var rim = 14; for (int i = 0; i < rim; i++) { float a = i * Mathf.PI * 2f / rim; var p = poolAt + new Vector3(Mathf.Sin(a) * PoolR, 0f, Mathf.Cos(a) * PoolR); p.y = land.Height(p.x, p.z) - 0.4f; var b = Spawn("Boulder", p, Quaternion.Euler(0f, i * 57f, 0f), 0.95f); b?.transform.SetParent(handSleeps, true); }
            var m = new Material(water); m.SetFloat("_Pond", 0.3f); poolView = Quad("Giant's pool", PoolR * 1.86f, m); poolView.position = poolAt + Vector3.up * 1.0f;
            for (int i = 0; i < 3; i++) { float a = giYaw + 180f + (i - 1) * 62f; var p = poolAt + Dir_(a) * (PoolR + 4.6f); p.y = land.Height(p.x, p.z) - 0.1f; var f = new Face_ { pos = p, view = new GameObject("Stone face").transform, on = i == 1 }; f.view.SetParent(transform, false); f.yaw = f.turn = Bearing(p, poolAt) + (f.on ? 0f : 180f); f.view.SetPositionAndRotation(p, Quaternion.Euler(0f, f.yaw, 0f)); Part("StoneFace", f.view, Vector3.zero, 1.1f); Pillar(p, 0.95f, 2.8f); faces.Add(f); int k = i; marks.Add(new Mark { pos = p + Vector3.up * 1.7f, r = 1.25f, live = () => gi == Giant_.Pool && Mathf.Abs(Mathf.DeltaAngle(f.yaw, f.turn)) < 4f, hit = (pw, d) => TurnFace(k) }); }
        }
        void TurnFace(int k)
        {
            foreach (int i in new[] { k, (k + 1) % 3 }) { var f = faces[i]; f.on = !f.on; f.turn = Bearing(f.pos, poolAt) + (f.on ? 0f : 180f); fx.Burst(f.pos + Vector3.up * 1.6f, f.on ? new Color(0.5f, 0.8f, 1f) : new Color(0.7f, 0.65f, 0.6f), 16, 3f, 0.3f, 0.5f); } fx.Play("Boom", 0.35f, 0.1f); int n = faces.FindAll(f => f.on).Count; poolWant = n / 3f; Toast(n == 3 ? "The water is running out..." : n + " of 3 look at the pool"); if (n == 3) { fx.Play("Whoosh", 1f); fx.Play("Chime", 0.8f); }
        }

        void StepGiant(float dt)
        {
            Vector3 me = Me; float d = Vector3.Distance(me, poolAt); bool foot = mode == Mode.Walk; giT += dt; if (gi == Giant_.Sits) { bool show = d < 520f; if (giant.gameObject.activeSelf != show) giant.gameObject.SetActive(show); return; } if (d > 240f && gi == Giant_.Pool) return;
            if (gi == Giant_.Pool)
            {
                foreach (var f in faces) { f.yaw = Mathf.MoveTowardsAngle(f.yaw, f.turn, 220f * dt); f.view.rotation = Quaternion.Euler(0f, f.yaw, 0f); } poolLow = Mathf.MoveTowards(poolLow, poolWant, dt * 0.35f); poolView.position = poolAt + Vector3.up * Mathf.Lerp(1.0f, -1.1f, poolLow); if (d < 24f && foot && !toldFaces) { toldFaces = true; Say("Flex", "These stone faces turn when I shoot them."); Say("Nyx", "And the water moves! What happens when they all look at it?"); }
                if (poolLow < 0.999f || !foot || Talking) return; gi = Giant_.Rise; giT = 0f; fx.StopMusic(0.8f); fx.Play("Boom", 0.8f); shake = 1f; handSleeps.gameObject.SetActive(false); poolView.gameObject.SetActive(false); giant.gameObject.SetActive(true); giRig.Restart("Rise", 0f); GiantUp(0f); Vector3 away = me - poolAt; away.y = 0f; if (away.magnitude < 15f) { away = (away.sqrMagnitude > 0.1f ? away.normalized : -Dir_(giYaw)) * 16f; var p = poolAt + away; p.y = land.Height(p.x, p.z); StandAt(p, Bearing(p, poolAt), true); }
                Vector3 eye = poolAt; for (int i = 0; i < 12; i++) { eye = poolAt + Dir_(giYaw + (i % 2 == 0 ? 1f : -1f) * i * 15f) * 31f; eye.y = Mathf.Max(land.Height(eye.x, eye.z), poolAt.y) + 9f; if (greys.Clear(eye, poolAt + Vector3.up * 12f)) break; } Glance(eye, () => giAt + Vector3.up * Mathf.Lerp(2f, 13f, Mathf.SmoothStep(0f, 1f, giT / 5f)), 6.5f, "That's not a floor. That's a hand.", () => { gi = Giant_.Climb; giT = 0f; GiantUp(1f); giRig.Hold("Shake"); giRig.Anim["Shake"].speed = 0f; BuildLedges(); fx.PlayMusic("SirenSong", 1f); Big("Atlas!"); Say("Nyx", "Look at him! Boulders with stilts!"); Say("Nyx", "And he's asleep. He's walking about in his sleep! Climb up and wake him gently."); Say("Flex", "Gently. He's a mountain."); tip = "Climb the mossy ledges. Stand still when he shakes. FIRE at the moon marks"; tipT = 8f; }); return;
            }
            if (gi == Giant_.Rise) return;
            if (gi == Giant_.Climb)
            {
                if (d > 130f) { EndClimb(); return; } fightT = Mathf.Max(fightT, 0f); airWait = 5f; for (int i = 0; i < giLedges.Count; i++) if (foot && walk.OnGround && Vector3.Distance(walk.Position, giLedges[i].at) < 1.9f) giBest = i;
                if (foot && giBest >= 0 && walk.Position.y < giLedges[giBest].at.y - 6f && walk.Position.y > poolAt.y + 1f && walk.VY < -8f) { fx.Play("Flap", 0.9f); Toast("Nyx carries you back up"); StartRescue(giLedges[giBest].at + Vector3.up * 0.1f); return; }
                bool on = foot && giBest >= 0 && walk.Position.y > poolAt.y + 2.5f; if (on) { shakeWait -= dt; if (shakeWait <= 0f) { shakeWait = Random.Range(9f, 13f); shakeNow = 0f; giRig.Restart("Shake", 0.05f); giRig.Anim["Shake"].speed = 0.95f; fx.Play("Boom", 0.5f); Big("Stand still!"); } } if (shakeNow >= 0f) { shakeNow += dt; shake = Mathf.Max(shake, shakeNow > 1.1f ? 1.0f : 0.4f); if (shakeNow > 1.25f * Mathf.Lerp(1f, Difficulty.Room, 0.5f) && shakeNow < 2.7f && on && (input.Steer.magnitude > 0.25f || !walk.OnGround)) { shakeNow = 9f; Vector3 off = walk.Position - giAt; off.y = 0f; off.Normalize(); walk.Velocity = new Vector2(off.x, off.z) * 13f; walk.Launch(5f); Toast("He shook you off! Stand still when he shakes"); } if (shakeNow > 3.2f) shakeNow = -1f; }
                int lit = moonMarks.FindAll(q => q.lit).Count; foreach (var q in moonMarks) if (!q.lit && Mathf.Repeat(Time.time, 0.5f) < dt && Vector3.Distance(q.pos, me) < 30f) fx.Mote(q.pos + Random.insideUnitSphere * 0.8f, Vector3.up * 0.6f, new Color(0.7f, 0.9f, 1f), 0.3f, 1f); if (lit < 3) return;
                gi = Giant_.Wake; giT = 0f; giRig.Restart("Wake", 0.2f); giRig.Anim["Wake"].speed = 1.1f; fx.StopMusic(0.4f); fx.Play("LevelClear", 1f); shakeNow = -1f; foreach (var l in giLedges) { solids.Remove(l.deck); } giLedges.Clear(); { float side = giYaw; var p = giAt + Dir_(side) * 24f; p.y = land.Height(p.x, p.z); if (foot) StandAt(p, side + 180f, true); }
                foreach (var s in giSolid) solids.Remove(s); giSolid.Clear(); Vector3 look = giAt; for (int i = 0; i < 12; i++) { look = giAt + Dir_(giYaw + (i % 2 == 0 ? 1f : -1f) * i * 13f) * 32f; look.y = Mathf.Max(land.Height(look.x, look.z), giAt.y) + 10f; if (greys.Clear(look, giAt + Vector3.up * 12f)) break; } Glance(look, () => giAt + Vector3.up * Mathf.Lerp(16f, 9f, Mathf.SmoothStep(0f, 1f, giT / 4f)), 8.4f, "He sets you down very, very gently.", () => { gi = Giant_.Sits; giRig.Hold("Sit"); GiantSolids(); giRig.Play("Sit"); Done(Big_.Giant); fx.PlayMusic(RealmMusic, 2f); Big("Moon Shot!"); fx.Play("MothGold", 1f); Moths(40, Me + Vector3.up); Say("Flex", "He says sorry. I think. It took a while."); Say("Nyx", "And Boulders gave your blaster a bit of moonlight. Hold FIRE and see."); tip = "Hold FIRE: a big moon shot that goes through everything"; tipT = 8f; }); return;
            }
            if (gi == Giant_.Wake) return;
        }
        /// <summary>Runs while the camera watches him stand up or sit down.</summary>
        void GiantInGlance(float dt) { if (gi == Giant_.Rise) { giT += dt; GiantUp(Mathf.SmoothStep(0f, 1f, giT / 3.6f)); if (giT < 5f) { shake = 0.8f; if (Mathf.Repeat(giT, 0.25f) < dt) { Smoke(giAt + new Vector3(Random.Range(-8f, 8f), 1f, Random.Range(-8f, 8f)), Vector3.up * 2f, 4f, 2f); fx.Play("Boom", 0.4f, 0.2f, 0.4f); } } } else if (gi == Giant_.Wake) { giT += dt; if (giT > 4.2f && giT - dt <= 4.2f) giRig.Play("Sit", 1.6f); if (giT > 5.4f && giT - dt <= 5.4f) { fx.Play("Boom", 0.9f); shake = 1.2f; for (int i = 0; i < 8; i++) Smoke(giAt + new Vector3(Random.Range(-8f, 8f), 1f, Random.Range(-4f, 9f)), Vector3.up * 2f, 4f, 2f); } } }
        void GiantUp(float k) => giant.position = giAt + Vector3.up * Mathf.Lerp(-15f, 0f, k);
        /// <summary>The three moon marks: bone, place (standing, his own space), size.</summary>
        static readonly (string, Vector3, float)[] MoonSpots = { ("shin_n", new Vector3(2.8f, 5.95f, 2.1f), 0.9f), ("chest", new Vector3(0f, 14.9f, -3.3f), 1.5f), ("arm_p", new Vector3(-5.9f, 16.6f, 2.6f), 1.1f) };
        /// <summary>A lit moon over one of the marks, moving with him.</summary>
        void LitMoon(string bone, Vector3 at, float r) { var b = giRig.Bone(bone); if (b == null) return; var v = new GameObject("Lit moon").transform; v.SetParent(giant, false); v.localPosition = at; v.localRotation = Quaternion.Euler(0f, at.z < 0f ? 180f : 0f, 0f); Part("MoonLit", v, Vector3.zero, r, glowMat); var g = fx.Glow(v, new Color(0.6f, 0.85f, 1f), 3.4f * r); g.transform.localPosition = new Vector3(0f, 0f, 0.4f); if (gi != Giant_.Sits) v.SetParent(b, true); }
        void EndClimb() { foreach (var l in giLedges) { solids.Remove(l.deck); } giLedges.Clear(); foreach (var q in moonMarks) if (q.view != null) Destroy(q.view.gameObject); moonMarks.Clear(); foreach (var s in giSolid) solids.Remove(s); giSolid.Clear(); giBest = -1; gi = Giant_.Pool; giant.gameObject.SetActive(false); handSleeps.gameObject.SetActive(true); poolView.gameObject.SetActive(true); poolLow = poolWant = 1f / 3f; for (int i = 0; i < 3; i++) { faces[i].on = i == 1; faces[i].turn = Bearing(faces[i].pos, poolAt) + (faces[i].on ? 0f : 180f); } fx.PlayMusic(RealmMusic, 1.5f); }

        void GiantSolids()
        {
            Quaternion q = Quaternion.Euler(0f, giYaw, 0f); void B_(float x, float z, float a, float b, float top) { var p = giAt + q * new Vector3(x, 0f, z); solids.Add(new RealmLayout.Deck { kind = "box", x = p.x, z = p.z, y = giAt.y + top, y2 = giAt.y + top, a = a, b = b, yaw = giYaw, thick = top + 2f }); } B_(0f, 0f, 4.6f, 2.6f, 10.6f); foreach (float x in new[] { -2.9f, 2.9f }) B_(x, 5.4f, 1.6f, 4.2f, 3.6f);
            var h = giRig.Bone("hand_n"); Vector3 palm = h != null ? h.position + q * new Vector3(0f, 0.2f, 1.4f) : giAt + q * new Vector3(7f, 4f, 6f); solids.Add(new RealmLayout.Deck { kind = "disc", x = palm.x, z = palm.z, y = palm.y + 0.9f, y2 = palm.y + 0.9f, a = 2.0f, b = 2.0f, thick = 0.6f }); for (int i = 0; i < 3; i++) { var s = palm + q * new Vector3(2.6f + i * 1.7f, 0f, 1f - i * 1.0f); float g = land.Height(s.x, s.z), y = Mathf.Lerp(g, palm.y + 0.9f, 0.75f - i * 0.25f); if (y < g + 0.3f) continue; Spawn("Perch", new Vector3(s.x, y, s.z), Quaternion.Euler(0f, giYaw + 90f, 0f), 1f); solids.Add(new RealmLayout.Deck { kind = "disc", x = s.x, z = s.z, y = y, y2 = y, a = 1.3f, b = 1.3f, thick = 0.4f }); }
        }

        void BuildLedges()
        {
            giLedges.Clear(); giBest = -1; Quaternion q = Quaternion.Euler(0f, giYaw, 0f); void Body(float x, float z, float a, float b, float y0, float y1) { var p = giAt + q * new Vector3(x, 0f, z); var d = new RealmLayout.Deck { kind = "box", x = p.x, z = p.z, y = giAt.y + y1, y2 = giAt.y + y1, a = a, b = b, yaw = giYaw, thick = y1 - y0 }; giSolid.Add(d); solids.Add(d); } Body(-2.9f, 0f, 1.4f, 1.5f, -2f, 9f); Body(2.9f, 0f, 1.4f, 1.5f, -2f, 9f); Body(0f, 0f, 3.3f, 2.2f, 8.4f, 13f); Body(0f, 0f, 4.4f, 2.3f, 13f, 17.2f); Body(0f, 0f, 7.6f, 1.9f, 15.6f, 17.9f); Body(0f, 1f, 2.1f, 2.0f, 17.9f, 23f);
            // The mossy slabs modelled on him: up his right leg, along his side and over his back to the shoulders.
            float[,] L = { { 4.45f, 2.95f, 0.4f }, { 4.4f, 4.65f, -0.9f }, { 4.35f, 6.85f, 0.2f }, { 4.1f, 8.85f, -1.0f }, { 3.6f, 10.65f, -1.9f }, { 2.3f, 12.15f, -2.6f }, { 0.5f, 13.25f, -2.9f }, { -2.2f, 14.45f, -2.9f }, { -3.6f, 16.25f, -2.7f }, { -1.6f, 17.45f, -2.6f } };
            for (int i = 0; i < L.GetLength(0); i++) { var at = giAt + q * new Vector3(L[i, 0], L[i, 1], L[i, 2]); Vector3 o = at - giAt; o.y = 0f; var l = new Ledge { at = at, deck = new RealmLayout.Deck { kind = "disc", x = at.x, z = at.z, y = at.y, y2 = at.y, a = 1.35f, b = 1.35f, thick = 0.4f } }; solids.Add(l.deck); giLedges.Add(l); }
            moonMarks.Clear(); foreach (var (bone, p0, r) in MoonSpots) { var m = new MoonM { pos = giAt + q * (p0 + new Vector3(0f, bone == "arm_p" ? 0.5f : 0f, bone == "arm_p" ? 0.9f : 0f)), bone = bone, at = p0, need = r }; moonMarks.Add(m); marks.Add(new Mark { pos = m.pos, r = 1.7f, foe = true, live = () => gi == Giant_.Climb && !m.lit && moonMarks.Contains(m), hit = (pw, d) => LightMoon(m) }); }
        }
        void LightMoon(MoonM m) { m.lit = true; LitMoon(m.bone, m.at, m.need); int n = moonMarks.FindAll(q => q.lit).Count; fx.Play("Chime", 1f); fx.Play("Star", 0.8f); fx.Burst(m.pos, new Color(0.75f, 0.92f, 1f), 60, 6f, 0.4f, 1f); Big($"{n} of 3 moons"); }

        // ---------------------------------------------------------------- the Moon Shot

        class Moon_ { public Vector3 pos, dir; public float left; public Transform view; public readonly HashSet<object> hit = new HashSet<object>(); } readonly List<Moon_> moonShots = new List<Moon_>(); float moonT; Renderer moonGlow;
        void StepMoonShot(float dt, bool can, Vector3 at)
        {
            bool has = Did(Big_.Giant) && can && input.Fire && !ringOpen && !Loaded; moonT = has ? moonT + dt : 0f; if (moonGlow == null) { moonGlow = fx.Glow(transform, new Color(0.6f, 0.85f, 1f), 1f); moonGlow.enabled = false; } moonGlow.enabled = has && moonT > 0.35f; if (moonGlow.enabled) { moonGlow.transform.SetPositionAndRotation(at + aimDir * 1.0f, cam.transform.rotation); moonGlow.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1.7f, moonT / 1.5f); }
            if (moonT > 1.5f) { moonT = 0f; var m = new Moon_ { pos = at + aimDir, dir = aimDir * 46f, left = 1.5f, view = Piece("Moon shot", Hub.HubArt.LowSphere(14, 10), glowMat != null ? boltBlue : boltBlue) }; m.view.localScale = Vector3.one * 1.5f; var g = fx.Glow(m.view, new Color(0.65f, 0.88f, 1f), 3f); g.transform.localPosition = Vector3.zero; moonShots.Add(m); fx.Play("Comet", 0.9f); fx.Play("Chime", 0.4f); kick = 1f; shake = Mathf.Max(shake, 0.2f); }
            for (int i = moonShots.Count - 1; i >= 0; i--) { var m = moonShots[i]; m.left -= dt; m.pos += m.dir * dt; m.view.position = m.pos; if (Mathf.Repeat(m.left, 0.05f) < dt) fx.Mote(m.pos, Vector3.zero, new Color(0.6f, 0.85f, 1f), 0.7f, 0.4f); foreach (var g in greys.all.ToArray()) if (g.Alive && !m.hit.Contains(g) && (g.Chest - m.pos).sqrMagnitude < 3.2f) { m.hit.Add(g); HitGrey(g, 5f, m.dir, g.Chest, true); } for (int b = beasts.Count - 1; b >= 0; b--) if (b < beasts.Count && !m.hit.Contains(beasts[b]) && (beasts[b].Mid - m.pos).sqrMagnitude < 4f) { m.hit.Add(beasts[b]); HitBeast(beasts[b], 5f, m.dir); } if (InBird(m.pos) && m.hit.Add(this)) HitBird(4f, m.pos); bool stop = m.left <= 0f || solids.Inside(m.pos, 0.6f) && !HitMark(m.pos, 4f, m.dir, false) || HitMark(m.pos, 4f, m.dir, false); if (!stop) continue; fx.Burst(m.pos, new Color(0.7f, 0.9f, 1f), 30, 5f, 0.4f, 0.6f); Destroy(m.view.gameObject); moonShots.RemoveAt(i); }
        }
    }
}
