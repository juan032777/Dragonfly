using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, part 1 (claude/level-3-final-plan.md): the bog. Old Gulp shows his five babies, the giant heron scatters them, Nyx goes after them: mosquitoes for the Volley, frog tongues, the old mangroves
    /// where everybody whispers, and Green on a spinning lily pad. It lies in front of the river on the same way (z below 0), so there is no cut. Also here: the heron's two attacks on the river and the log dam.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Along the way (metres): where the bog begins, the mangroves from and to, Green's lily pad, the log dam; the heron comes at these two places and needs this much room.</summary>
        const float BogFrom = -1750f, RootsFrom = -800f, RootsTo = -300f, GreenAt = -52f, RvDam = 1765f, HeronOne = 560f, HeronTwo = 1095f, HeronRoom = 205f;
        /// <summary>Mosquito clouds: where, how many, seconds until they sting, 1 = they split.</summary>
        static readonly float[] Clouds = { -1640, 4, 10, 0, -1400, 6, 8.5f, 0, -1130, 6, 8f, 1, -985, 6, 7.5f, 1 };
        /// <summary>Frogs with tongues: where, how far from the middle.</summary>
        static readonly float[] Tongues = { -1525, -3, -1492, 2.6f, -1460, -1, -1290, 0, -1260, 3, -1228, -3.4f, -1196, 0.8f };
        const float TongueWarn = 1.9f, TongueUp = 0.85f, TongueHigh = 8.4f, TongueNear = 1.6f;
        /// <summary>The heron: seconds of warning before each stab, how near the beak hits, how many stabs.</summary>
        static float StabWarn => Difficulty.Of(1.9f, 1.45f, 1.1f); static int Stabs => Difficulty.Level >= 2 ? 4 : 3; const float StabNear = 2.7f;
        const float FloodPush = 1.30f, FleePush = 1.32f;

        // ---------------------------------------------------------------- mosquitoes

        class Mozzi { public Transform root, wl, wr; public VTarget aim; public Vector2 slot; public float t, dive; public bool gone; } class Cloud_ { public float z, stay, t; public bool split, on, done; public readonly List<Mozzi> all = new List<Mozzi>(); } readonly List<Cloud_> clouds_ = new List<Cloud_>(); class Tong { public float z, x, t = -1f; public Transform frog, tongue; public CharacterRig rig; public bool done, thanks; } readonly List<Tong> tongs = new List<Tong>();
        Transform gulp3, heron, heronDisc, damView, foamRoll, bogPad, thanksBug; CharacterRig gulpRig, heronRig; readonly VTarget[] pegs = new VTarget[6]; readonly Transform[] pegViews = new Transform[6]; bool damGone; float damT, rvRush = 1f, rvRushTo = 1f, heronT = -1f, fleeT3 = -1f, padZ; int heronStage, greenTry; Vector2 stabAt; readonly List<(Transform t, Vector3 v, Vector3 spin)> flying3 = new List<(Transform, Vector3, Vector3)>();
        static float RvWide(float z) => z > RvArch ? Mathf.Lerp(11f, 46f, Mathf.SmoothStep(0f, 1f, (z - RvArch - 4f) / 40f)) : Mathf.Lerp(62f, 11f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-130f, 6f, z))) + 1.2f * Mathf.Sin(z * 0.21f); static float RvRoomX(float z) => Mathf.Lerp(11.5f, RiverRoom, Mathf.InverseLerp(RootsFrom - 120f, RootsFrom - 20f, z));

        delegate Transform ViewAt(string n, float x, float y, float z, float turn, float size);
        Mozzi NewMozzi()
        {
            var m = new Mozzi { root = new GameObject("Mosquito").transform }; m.root.SetParent(riverRoot.transform, false); var b = Spawn("MosquitoBody", Vector3.zero, Quaternion.identity, 1f, HeronMat); if (b != null) b.transform.SetParent(m.root, false); Transform W(float s) { var w = Spawn("MosquitoWing", Vector3.zero, Quaternion.identity, 1f, HeronMat); if (w == null) return null; var h = new GameObject("Wing").transform; h.SetParent(m.root, false); h.localPosition = new Vector3(0.05f * s, 0.13f, 0f); h.localScale = new Vector3(s, 1f, 1f); w.transform.SetParent(h, false); return h; } m.wr = W(1f); m.wl = W(-1f); m.root.localScale = Vector3.one * 1.9f; m.root.gameObject.SetActive(false); return m;
        }
        void BuildBog(System.Random rnd, ViewAt view)
        {
            float Rnd(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
            // Lily pads, reeds and mangroves in the wide water; the way in the middle stays free.
            for (float z = BogFrom - 120f; z < -40f; z += 9f) { float s = rnd.NextDouble() < 0.5 ? -1f : 1f; view(rnd.NextDouble() < 0.4 ? "BogLilyFlower" : "BogLily", s * Rnd(3f, 26f), 0.02f, z, Rnd(0f, 360f), Rnd(0.9f, 1.7f)); if (rnd.NextDouble() < 0.6) view("ReedWall", -s * Rnd(17f, 44f), -0.4f, z + 3f, Rnd(0f, 360f), Rnd(0.8f, 1.2f)); }
            for (float z = BogFrom - 140f; z < -60f; z += 24f) for (int s = -1; s < 2; s += 2) { bool deep = z > RootsFrom - 40f && z < RootsTo + 40f; view("BogTree", s * Rnd(deep ? 11f : 24f, deep ? 17f : 50f), -0.6f, z + Rnd(-8f, 8f), Rnd(0f, 360f), Rnd(1f, 1.7f)); if (deep) view("BogTree", s * Rnd(20f, 34f), -0.6f, z + 12f, Rnd(0f, 360f), Rnd(1.2f, 1.8f)); }
            for (int i = 0; i < Clouds.Length; i += 4) { var c = new Cloud_ { z = Clouds[i], stay = Clouds[i + 2], split = Clouds[i + 3] > 0f }; int n = (int)Clouds[i + 1]; for (int k = 0; k < n; k++) { var m = NewMozzi(); float a = k * 6.28318f / n; m.slot = new Vector2(Mathf.Cos(a) * (n > 4 ? 3.6f : 3f), 5f + Mathf.Sin(a) * 2.2f); c.all.Add(m); } clouds_.Add(c); }
            for (int i = 0; i < Tongues.Length; i += 2) { var q = new Tong { z = Tongues[i], x = Tongues[i + 1], thanks = i == 4 }; q.frog = new GameObject("Hungry frog").transform; q.frog.SetParent(riverRoot.transform, false); q.frog.SetPositionAndRotation(RV(q.x, 0.05f, q.z), Quaternion.identity); q.frog.localScale = Vector3.one * 0.20f; q.rig = Big_Rig(2, q.frog, "Idle"); view("BogLily", q.x, 0.02f, q.z, 0f, 1.5f); q.tongue = Spawn("FrogTongue", RV(q.x, 1.2f, q.z), Quaternion.Euler(-90f, 0f, 0f), 1f, HeronMat)?.transform; if (q.tongue != null) { q.tongue.SetParent(riverRoot.transform, true); q.tongue.gameObject.SetActive(false); } q.frog.gameObject.SetActive(false); tongs.Add(q); }
            gulp3 = new GameObject("Old Gulp").transform; gulp3.SetParent(riverRoot.transform, false); gulp3.SetPositionAndRotation(RV(0f, 0.1f, BogFrom + 34f), Quaternion.identity); gulp3.localScale = Vector3.one * 0.8f; gulpRig = Big_Rig(2, gulp3, "Idle"); gulp3.gameObject.SetActive(false);
            heron = new GameObject("The giant heron").transform; heron.SetParent(riverRoot.transform, false); heronRig = HeronRig(heron, 10); foreach (var c in new[] { "Fly", "Glide", "Stuck", "Climb", "Dive", "Chase", "Knot", "Sad" }) Loop_(heronRig, c); heron.gameObject.SetActive(false);
            { var v = new List<Vector3> { Vector3.zero }; var t = new List<int>(); for (int i = 0; i <= 28; i++) { float a = i * 6.28318f / 28f, w = Mathf.Abs(Mathf.Cos(a)); v.Add(new Vector3(Mathf.Cos(a) * 7.6f, 0f, Mathf.Sin(a) * (1.7f + 1.9f * (1f - w)))); if (i < 28) t.AddRange(new[] { 0, i + 2, i + 1 }); } var n = new List<Vector3>(); foreach (var _ in v) n.Add(Vector3.up); var m = new Mesh { name = "Heron's shadow" }; m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds(); heronDisc = Piece("Heron's shadow", m, ShadowMat); heronDisc.SetParent(riverRoot.transform, false); heronDisc.gameObject.SetActive(false); }
            damView = Spawn("LogDam", RV(0f, -0.4f, RvDam), Quaternion.Euler(0f, 0f, 0f), 1f, HeronMat)?.transform; if (damView != null) { damView.SetParent(riverRoot.transform, true); for (int i = 0; i < 6; i++) { float px = (i % 3 - 1) * 5.5f, py = i < 3 ? 1.4f : 4.2f; var p = Spawn("DamPeg", damView.TransformPoint(new Vector3(px, py, 0f)), Quaternion.identity, 1f, HeronMat).transform; p.position = RV(-px, py - 0.4f, RvDam - 1.1f); p.SetParent(riverRoot.transform, true); pegViews[i] = p; } }
            foamRoll = new GameObject("The flood").transform; foamRoll.SetParent(riverRoot.transform, false); for (int i = 0; i < 11; i++) { var f = Spawn("WaveFoam", Vector3.zero, Quaternion.Euler(0f, i * 57f, 0f), 1.9f + 0.4f * (i % 3), waveFoamMat3); if (f == null) continue; f.transform.SetParent(foamRoll, false); f.transform.localPosition = new Vector3((i - 5) * 2.3f, 0f, 0.5f * (i % 2)); } foamRoll.gameObject.SetActive(false);
            bogPad = view("BogLilyFlower", 1.5f, 0.05f, GreenAt, 0f, 1.5f); rvViews.RemoveAt(rvViews.Count - 1); thanksBug = Spawn("MosquitoBody", Vector3.zero, Quaternion.identity, 1.5f, HeronMat)?.transform; if (thanksBug != null) { thanksBug.SetParent(riverRoot.transform, true); thanksBug.gameObject.SetActive(false); }
        }
        static Texture2D Plain(Color c) { var p = new Texture2D(2, 2) { name = "Plain" }; p.SetPixels(new[] { c, c, c, c }); p.Apply(false); return p; }
        Material shadowMat3; Material ShadowMat { get { if (shadowMat3 == null) { shadowMat3 = new Material(riverFlat); shadowMat3.SetTexture("_BaseMap", Plain(new Color(0.07f, 0.17f, 0.27f, 0f))); } return shadowMat3; } }
        Material waveFoamMat_; Material waveFoamMat3 { get { if (waveFoamMat_ == null) { waveFoamMat_ = new Material(riverFlat); waveFoamMat_.SetTexture("_BaseMap", Plain(new Color(0.92f, 0.99f, 1f, 0f))); } return waveFoamMat_; } }

        /// <summary>Everything alive on the way starts over from here.</summary>
        void ResetBog(float from)
        {
            ClearVolley(); foreach (var c in clouds_) { c.on = false; c.t = 0f; c.done = c.z < from + 40f; foreach (var m in c.all) { m.gone = false; m.t = m.dive = 0f; m.root.gameObject.SetActive(false); var k = m; m.aim = Target_(() => { k.gone = true; k.root.gameObject.SetActive(false); }); } } foreach (var q in tongs) { q.t = -1f; q.done = q.z < from; q.frog.gameObject.SetActive(false); q.tongue?.gameObject.SetActive(false); }
            heronT = -1f; heronStage = from > HeronTwo ? 2 : from > HeronOne ? 1 : 0; heron.gameObject.SetActive(false); heronDisc.gameObject.SetActive(false); fleeT3 = -1f; greenTry = 0; padZ = GreenAt; rvRush = rvRushTo = 1f; damT = 0f; damGone = from > RvDam; if (damView != null) damView.gameObject.SetActive(!damGone); for (int i = 0; i < 6; i++) { int k = i; if (pegViews[i] == null) continue; pegViews[i].gameObject.SetActive(!damGone); pegs[i] = Target_(() => { pegViews[k].gameObject.SetActive(false); fx.Play("Crack", 0.8f); }); pegs[i].at = pegViews[i].position; } foamRoll.gameObject.SetActive(false); foreach (var f in flying3) if (f.t != null) Destroy(f.t.gameObject); flying3.Clear(); gulp3.gameObject.SetActive(from < BogFrom + 200f); thanksBug?.gameObject.SetActive(false);
        }
        /// <summary>A sting, a tongue, wind: always half a heart.</summary>
        void RvNip(Vector3 me) { rvHits++; if (rvAuto) Debug.Log($"[Tour] river nip at {rvZ:0}"); BounceBabies(); shake = 0.45f; fx.Burst(me, Color.white, 22, 5f, 0.4f, 0.6f); fx.Play("Pop", 0.8f); SideNip(); }

        void StepBog(float dt, float v)
        {
            Vector3 me = RV(rvP.x, rvP.y, rvZ); rvRush = Mathf.MoveTowards(rvRush, rvRushTo, dt * 1.1f); StepVolley(dt, ReedsOn ? RV(0f, rvP.y, rvZ + 11f) : RV(rvP.x, rvP.y * 0.9f + 0.4f, rvZ + 40f)); StepClouds(dt, me); if (!riverOn || inBlack != null) return; StepTongues(dt, v, me); if (!riverOn || inBlack != null) return; StepRoots(dt); StepHeron(dt, v, me); if (!riverOn || inBlack != null) return; StepDam(dt); if (gulp3.gameObject.activeSelf && rvZ > BogFrom + 90f) gulp3.gameObject.SetActive(false);
            for (int i = flying3.Count - 1; i >= 0; i--) { var f = flying3[i]; f.t.position += f.v * dt; f.t.Rotate(f.spin * dt); f.v += Vector3.down * 14f * dt; flying3[i] = f; if (f.t.position.y < RiverO.y - 6f) { Destroy(f.t.gameObject); flying3.RemoveAt(i); } }
        }
        void StepClouds(float dt, Vector3 me)
        {
            foreach (var c in clouds_)
            {
                if (c.done) continue; if (!c.on) { if (rvZ < c.z) continue; c.on = true; c.t = 0f; foreach (var m in c.all) { m.root.gameObject.SetActive(true); m.aim.on = true; } fx.Play("Hiss", 0.5f); if (RvOnce(16)) { tip = "Hold FIRE, sweep over them, let go!"; tipT = 7f; Say("Nyx", "Mosquitoes! Mark them all, then let go!"); } }
                c.t += dt; int left = 0, i = 0; if (Mathf.Repeat(c.t, 0.34f) < dt) fx.Sing("Hum", 0.10f, 3.1f + 0.3f * Mathf.Sin(c.t * 5f)); foreach (var m in c.all)
                {
                    i++; if (m.gone) continue; left++; m.t += dt; float come = Mathf.SmoothStep(0f, 1f, c.t / 1.6f), apart = c.split ? Mathf.SmoothStep(0f, 1f, (c.t - 2.6f) / 1.2f) * 5.2f * (i % 2 == 0 ? 1f : -1f) : 0f, slow = c.all.Count > 4 ? 1f : 0.55f; Vector2 p = m.slot + new Vector2(apart + 1.1f * Mathf.Sin(m.t * 1.7f * slow + i * 1.9f), 0.8f * Mathf.Sin(m.t * 2.3f * slow + i)); p.y = Mathf.Lerp(-2f, p.y, come); float d = Mathf.Lerp(62f, 21f, come);
                    if (c.t > c.stay + 0.55f * i) { m.dive += dt / 1.25f; d = Mathf.Lerp(21f, -3f, m.dive); p = Vector2.Lerp(p, rvP, Mathf.Clamp01(m.dive * 1.25f)); if (d < 1.4f) { m.gone = true; m.aim.on = false; m.root.gameObject.SetActive(false); if (Spinning) fx.Burst(me, Gold, 14, 5f, 0.3f, 0.5f); else if (safeT <= 0f && !noHurt) { RvNip(me); if (!riverOn || inBlack != null) return; } continue; } }
                    // Green's hiccup is a bubble: it pushes the near ones away.
                    if (hicBump > 0.4f && OnBack(Green_) != null && m.dive > 0f) m.dive = Mathf.Max(0f, m.dive - dt * 3f); Vector3 at = RV(p.x, p.y, rvZ + d); m.root.SetPositionAndRotation(at, Quaternion.Euler(6f * Mathf.Sin(m.t * 5f), 0f, 8f * Mathf.Sin(m.t * 3f + i))); float beat = 38f * Mathf.Sin(m.t * 70f); if (m.wr != null) m.wr.localRotation = Quaternion.Euler(0f, 0f, beat); if (m.wl != null) m.wl.localRotation = Quaternion.Euler(0f, 0f, -beat); m.aim.at = at;
                }
                if (left == 0) { c.done = true; c.on = false; }
            }
        }
        void StepTongues(float dt, float v, Vector3 me)
        {
            foreach (var q in tongs)
            {
                float d = q.z - rvZ; bool see = d < 130f && d > -14f; if (q.frog.gameObject.activeSelf != see) { q.frog.gameObject.SetActive(see); if (see) q.rig?.Play("Idle", 0f); } if (!see) { if (q.tongue != null && q.tongue.gameObject.activeSelf) q.tongue.gameObject.SetActive(false); continue; } if (q.done && q.t < 0f) continue; float soon = d / v;
                if (q.t < 0f) { if (soon < TongueWarn + TongueUp * 0.4f && Mathf.Repeat(rvT, 0.07f) < dt) fx.Mote(RV(q.x + Random.Range(-0.8f, 0.8f), 1.6f, q.z), Vector3.up * Random.Range(4f, 7f), new Color(0.75f, 1f, 0.95f), 0.4f, 1.0f); if (soon < TongueUp * 0.45f + 0.1f) { q.t = 0f; q.done = true; q.tongue?.gameObject.SetActive(true); fx.Play("Boing", 0.6f, 0.25f); fx.Play("Croak", 0.6f, 0.2f); } else if (soon < 3f && RvOnce(17)) { tip = "Bubbles! Fly around the tongues"; tipT = 4f; } continue; }
                q.t += dt; float u = q.t / TongueUp, long_ = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) * TongueHigh; if (q.tongue != null) { q.tongue.SetPositionAndRotation(RV(q.x, 1.2f, q.z - 0.6f), Quaternion.Euler(-90f, 0f, 0f)); q.tongue.localScale = new Vector3(1.6f, 1.6f, Mathf.Max(0.05f, long_ - 1.2f)); }
                if (q.thanks && thanksBug != null) { bool on = u < 1f; thanksBug.gameObject.SetActive(on); thanksBug.position = RV(q.x, Mathf.Max(1.6f, long_ + 0.2f), q.z - 0.6f); if (u >= 1f && RvOnce(18)) { fx.Play("Pop", 0.7f); Say("Flex", "...Thank you?"); } } if (u >= 1f) { q.tongue?.gameObject.SetActive(false); q.t = -1f; continue; }
                if (Mathf.Abs(d) < 1.1f && Mathf.Abs(rvP.x - q.x) < TongueNear && rvP.y < long_ + 0.6f && safeT <= 0f && !Spinning && !noHurt) { rvV = new Vector2(rvV.x * 0.3f, -11f); RvNip(me); if (!riverOn || inBlack != null) return; }
            }
        }
        /// <summary>The old mangroves: everybody whispers, the heron's shadow slides over the leaves. Then: hic.</summary>
        void StepRoots(float dt)
        {
            if (rvZ > RootsFrom - 60f && rvZ < RootsTo) { if (RvOnce(19)) { fx.StopMusic(1.5f); Say("Nyx", "Shh. He's right over us."); Say("Flex", "I'm whispering."); } heronDisc.gameObject.SetActive(true); float t = rvT * 0.30f; heronDisc.SetPositionAndRotation(RV(15f * Mathf.Sin(t), 0.09f, rvZ + 34f + 12f * Mathf.Cos(t * 1.7f)), Quaternion.Euler(0f, 180f + 60f * Mathf.Cos(t), 0f)); if (Mathf.Repeat(rvT, 0.1f) < dt) { Vector2 p = RvSafe(rvZ + 24f); fx.Mote(RV(p.x, p.y, rvZ + 24f) + Random.insideUnitSphere * 0.6f, Vector3.up * 0.7f, new Color(0.7f, 1f, 0.92f), 0.5f, 1.6f); } }
            else if (rvZ >= RootsTo && rvZ < RootsTo + 60f && fleeT3 < 0f) { fleeT3 = 0f; fx.Sing("Pop", 1f, 1.7f); fx.Sing("Croak", 0.6f, 2.1f); Toast("HIC!"); fx.PlayMusic("HollowEscape", 0.3f); Say("Nyx", "...Run!"); }
            if (fleeT3 < 0f) return; float was = fleeT3; fleeT3 += dt; rvRushTo = fleeT3 < 6.4f ? FleePush : 1f; if (was < 1f && fleeT3 >= 1f) { fx.Play("Screech", 1f); shake = 0.4f; }
            if (fleeT3 < 7f) { float back = Mathf.Lerp(30f, 3f, Mathf.Clamp01(fleeT3 / 2.4f)) - (fleeT3 > 4.6f ? 22f * (fleeT3 - 4.6f) : 0f); heronDisc.gameObject.SetActive(true); heronDisc.SetPositionAndRotation(RV(rvP.x * 0.6f, 0.09f, rvZ + 6f - back + 6f * Mathf.Sin(fleeT3 * 2f)), Quaternion.Euler(0f, 180f, 0f)); if (Mathf.Repeat(fleeT3, 0.05f) < dt) fx.Mote(RV(Random.Range(-10f, 10f), Random.Range(1f, 9f), rvZ + 20f), Vector3.forward * 26f, Color.white, 0.3f, 0.5f); } else if (was < 7f) { heronDisc.gameObject.SetActive(false); fx.PlayMusic("HollowRun", 1f); }
        }

        // ---------------------------------------------------------------- the heron over the river: a shadow first, then left, right, left

        void StepHeron(float dt, float v, Vector3 me)
        {
            if (heronT < 0f) { if (heronStage < 2 && rvZ > (heronStage == 0 ? HeronOne : HeronTwo) && rvZ < (heronStage == 0 ? HeronOne : HeronTwo) + 60f) { heronT = 0f; heronStage++; fx.Play("Screech", 0.9f); if (RvOnce(20)) { Say("Nyx", "The heron! Watch the circle!"); tip = "Fly away from the circle, or SPIN"; tipT = 5f; } } else return; }
            float was = heronT; heronT += dt; const float In = 2.6f; float one = StabWarn + 0.75f, end = In + one * Stabs; int k = Mathf.FloorToInt((heronT - In) / one); float u = (heronT - In) - k * one; if (heronT > 1.2f && !heron.gameObject.activeSelf && heronT < end + 3f) { heron.gameObject.SetActive(true); heronRig?.Play("Fly", 0f); }
            heronDisc.gameObject.SetActive(heronT < In + 0.4f); if (heronT < In + 0.4f) heronDisc.SetPositionAndRotation(RV(rvP.x * 0.5f, 0.09f, rvZ + Mathf.Lerp(-14f, 17f, heronT / In)), Quaternion.Euler(0f, 180f, 0f));
            if (k >= 0 && k < Stabs)
            {
                float side = k % 2 == 0 ? -1f : 1f; if (heronT - dt < In + k * one) { stabAt = new Vector2(side * 3.4f, 0f); heronRig?.Play("Fly", 0.1f); fx.Play("Hiss", 0.6f); } if (u < StabWarn) { stabAt.x = Mathf.MoveTowards(stabAt.x, Mathf.Clamp(rvP.x, -5.5f, 4.5f), 1.6f * dt); float r = 2.4f * (1f - 0.35f * u / StabWarn); for (int i = 0; i < 3; i++) { float a = Time.time * 6f + i * 2.094f; fx.Mote(RV(stabAt.x + Mathf.Cos(a) * r, 0.2f, rvZ + 13f + Mathf.Sin(a) * r), Vector3.up * 0.8f, new Color(1f, 0.35f, 0.2f), 0.55f, 0.35f); } }
                float hitAt = StabWarn; if (u - dt < hitAt - 0.62f && u >= hitAt - 0.62f && heronRig != null) heronRig.Restart("Stab", 0.12f); float down = Mathf.Exp(-Mathf.Pow((u - hitAt) * 5f, 2f)); heron.SetPositionAndRotation(Vector3.Lerp(heron.position, RV(stabAt.x * 0.9f, 9.6f - 3.6f * down, rvZ + 17f), 1f - Mathf.Exp(-9f * dt)), Quaternion.Euler(12f + 26f * down, 180f, side * -9f));
                if (u - dt < hitAt && u >= hitAt) { fx.Play("Boom", 0.5f); fx.Play("Surf", 0.8f, 0.1f, 0.2f); shake = 0.45f; fx.Burst(RV(stabAt.x, 0.4f, rvZ + 14f), Color.white, 60, 10f, 0.6f, 0.9f); foreach (var b in babies_) if (b != null && b.seat >= 0) Once(b, "Hide", 0.6f); if (Mathf.Abs(rvP.x - stabAt.x) < StabNear && !Spinning && safeT <= 0f && !noHurt) { RvHurt(me, "Away from the circle!"); if (!riverOn || inBlack != null) return; } }
            }
            else if (heronT < In) { heron.SetPositionAndRotation(RV(rvP.x * 0.5f - 2f, 11.5f, rvZ + Mathf.Lerp(-16f, 17f, Mathf.SmoothStep(0f, 1f, (heronT - 1.2f) / (In - 1.2f)))), Quaternion.Euler(8f, 180f, 0f)); }
            else
            {
                // He's got a fish by mistake, looks at it, spits it at them.
                float t = heronT - end; if (was < end) { heronRig?.Play("Glide", 0.2f); } if (was < end + 1.1f && heronT >= end + 1.1f) { fx.Play("Boing", 0.6f, 0.3f); var f = Spawn("RiverFish", heron.position + Vector3.down * 1f, Quaternion.identity, 1.2f, riverMat); if (f != null) { f.transform.SetParent(riverRoot.transform, true); flying3.Add((f.transform, new Vector3(1.0f, 8f, -v + 19f), new Vector3(300f, 80f, 0f))); } if (heronStage == 1) Say("Flex", "Did he just spit a FISH at us?"); else Say("Nyx", "Again with the fish!"); }
                heron.SetPositionAndRotation(RV(stabAt.x * 0.5f, 9.6f + 4.5f * t * t * 0.5f, rvZ + 17f + 5f * t), Quaternion.Euler(-14f * Mathf.Clamp01(t), 180f, 0f)); if (t > 3.2f) { heron.gameObject.SetActive(false); heronT = -1f; }
            }
        }

        // ---------------------------------------------------------------- the log dam and the flood

        void StepDam(float dt)
        {
            if (damView == null) return; float d = RvDam - rvZ; if (!damGone)
            {
                if (d > 95f) return; bool any = false; for (int i = 0; i < 6; i++) { bool there = pegViews[i].gameObject.activeSelf; any |= there; pegs[i].on = there; } damT += dt; if (RvOnce(21)) { Say("Flex", "Dead end! Logs everywhere!"); Say("Nyx", "Six pegs hold it. Mark them all!"); tip = "Hold FIRE, sweep over the pegs, let go!"; tipT = 6f; }
                rvRushTo = any ? Mathf.Clamp((d - 24f) / 40f, 0f, 1f) : 0f; if (rvRush > rvRushTo) rvRush = Mathf.MoveTowards(rvRush, rvRushTo, dt * 1.6f); if (d < 25f) rvRush = 0f; if (any || volley.Count > 0) return;
                damGone = true; damT = 0f; damView.gameObject.SetActive(false); fx.Play("Boom", 1f); fx.Play("Shatter", 0.8f); shake = 1f; filmFlash = 0f; for (int i = 0; i < 9; i++) { var g = Spawn("RiverLog", RV((i - 4) * 2.6f, 1f + i % 3 * 2.2f, RvDam), Quaternion.Euler(0f, i * 40f, i * 25f), 0.30f, riverMat); if (g == null) continue; g.transform.SetParent(riverRoot.transform, true); flying3.Add((g.transform, new Vector3((4 - i) * 3f, 9f + i % 4 * 3f, -10f - i % 3 * 6f), new Vector3(120f, 90f + 20f * i, 60f))); } fx.Burst(RV(0f, 3f, RvDam), Color.white, 120, 16f, 0.9f, 1.4f); Big("FLOOD!"); Say("Nyx", "Hold ON!"); rvRushTo = FloodPush; rvRush = 0.6f; foreach (var b in babies_) if (b != null && b.seat >= 0) Once(b, b.who == Blue_ ? "Hide" : "Cheer", 2.5f); return;
            }
            if (rvZ > RvArch - 20f || rvZ < RvDam - 30f) { if (foamRoll.gameObject.activeSelf && rvZ > RvArch + 40f) foamRoll.gameObject.SetActive(false); return; }
            // The flood rolls right behind her; she surfs in front of it.
            damT += dt; rvRushTo = FloodPush; foamRoll.gameObject.SetActive(true); float near = Mathf.Lerp(-16f, -5.4f, Mathf.Clamp01(damT / 1.6f)); foamRoll.SetPositionAndRotation(RV(0f, -0.1f + 0.4f * Mathf.Sin(damT * 7f), rvZ + near), Quaternion.Euler(damT * 300f % 24f - 12f, 0f, 0f)); shake = Mathf.Max(shake, 0.10f); if (Mathf.Repeat(damT, 0.03f) < dt) for (int s = -1; s < 2; s += 2) fx.Mote(RV(s * Random.Range(6f, 11f), 0.6f, rvZ + Random.Range(-4f, 6f)), new Vector3(0f, Random.Range(3f, 7f), -v3), Color.white, 0.8f, 0.7f); if (Mathf.Repeat(damT, 0.9f) < dt) fx.Play("Surf", 0.6f, 0.15f, 0.1f); rvP.y = Mathf.Max(rvP.y, 2.3f);
        }
        const float v3 = 14f;

        // ---------------------------------------------------------------- Green, and Old Gulp's film

        void StepGreen(float dt, float v)
        {
            if (OnBack(Green_) != null || rvZ < GreenAt - 200f) return; float d = padZ - rvZ, x = greenTry == 0 ? 1.5f : -1f; bogPad.gameObject.SetActive(d > -20f && d < 220f); Quaternion spin = Quaternion.Euler(0f, rvT * 420f, 0f); bogPad.SetPositionAndRotation(RV(x, 0.08f, padZ), spin); var b = BabyOf(Green_); if (!b.root.gameObject.activeSelf || b.root.parent != riverRoot.transform) Wild(Green_, "Tumble"); b.root.SetPositionAndRotation(RV(x, 0.45f, padZ), spin); BabyBeam(b.root.position, dt); if (Mathf.Repeat(rvT, 2.2f) < dt && d < 90f) { fx.Sing("Pop", 0.8f, 1.7f); fx.Mote(b.root.position + Vector3.up, Vector3.up * 2f, new Color(0.7f, 1f, 0.9f), 0.7f, 1f); }
            if (d < 100f && RvOnce(22)) { Say("Nyx", "There! On the lily pad! He's SPINNING!"); tip = "Fly close to him!"; tipT = 4f; } if (Mathf.Abs(d) < 2.4f && (new Vector2(x, 1.2f) - rvP).magnitude < 3.0f + 0.8f * greenTry) { SeatBaby(Green_); Say("Nyx", "One! Four to go."); hicT = 2.5f; bogPad.gameObject.SetActive(false); } else if (d < -4f) { greenTry++; padZ = rvZ + 85f; }
        }
        /// <summary>A thin line of golden sparks over a baby she still has to fetch: seen from far.</summary>
        void BabyBeam(Vector3 at, float dt) { if (Mathf.Repeat(rvT, 0.07f) < dt) fx.Mote(at + Vector3.up * Random.Range(1.5f, 7f) + Random.insideUnitSphere * 0.3f, Vector3.up * 1.2f, Gold, 0.45f, 0.8f); }
        void FilmBog()
        {
            const float Long = 25f; Hush(); calmT = 0f; glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; fx.StopMusic(1f); gulp3.gameObject.SetActive(true); float gz = BogFrom + 34f; int say = 0; bool gone = false, scream = false; var kids = new Transform[5]; for (int i = 0; i < 5; i++) { Wild(i, "Sit"); kids[i] = BabyOf(i).root; kids[i].localScale = Vector3.one * 2.1f; } var out_ = new[] { new Vector3(-9f, 13f, 6f), new Vector3(7f, 15f, 2f), new Vector3(-4f, 17f, -8f), new Vector3(11f, 12f, -5f), new Vector3(1.5f, 14f, 13f) };
            film = new Film { time = Long, end = () => { filmFlash = 0f; heron.gameObject.SetActive(false); heronDisc.gameObject.SetActive(false); for (int i = 0; i < 5; i++) if (OnBack(i) == null) BabyOf(i).root.gameObject.SetActive(false); glance = 0f; StartBog(); }, step = (t, dt) =>
            {
                RiverLook(); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } foreach (var w in rvViews) { float dz = w.z - (gz - 10f); bool on = dz > -90f && dz < 220f; if (w.t.gameObject.activeSelf != on) w.t.gameObject.SetActive(on); }
                // Nyx flies in low over the pads and stops in front of them.
                float k = S(0f, 5f, t); PoseRide(RV(3.4f - 6.6f * S(2f, 5f, t), Mathf.Lerp(2.0f, 3.4f, k) + 0.2f * Mathf.Sin(t * 2f), Mathf.Lerp(gz - 74f, gz - 16f, k)), 180f + 14f * S(4f, 5.4f, t), 0f, 0f, t < 4.4f ? "Glide" : "Hover", 1f);
                gulpRig?.Play(t > 5f && t < 12.6f ? "Party" : "Idle", 0.3f); for (int i = 0; i < 5; i++) { if (gone) break; float hop = t - 5.4f - i * 0.75f; Vector3 at = RV((i - 2) * 1.75f, 0.9f + (hop > 0f && hop < 0.5f ? 0.9f * Mathf.Sin(hop * 6.28f) : 0f), gz - 8.4f + 0.35f * Mathf.Abs(i - 2)); kids[i].SetPositionAndRotation(at, Quaternion.Euler(0f, 6f * (2 - i), 0f)); if (dt > 0f && hop > 0f && hop - dt <= 0f) { Once(BabyOf(i), "Croak", 0.8f); fx.Sing("Croak", 0.8f, 1.4f + 0.12f * i); } }
                Line(0, 8.6f, "Nyx", "They're so TINY. That one's Gerald."); Line(1, 11.0f, "Flex", "You already have a Gerald."); Line(2, 13.0f, "Nyx", "Gerald TWO.");
                // The light goes. A shadow. Then the splash.
                if (t > 14.2f && t < 17.4f) { heronDisc.gameObject.SetActive(true); heronDisc.localScale = Vector3.one * 1.5f; heronDisc.SetPositionAndRotation(RV(0f, 0.12f, Mathf.Lerp(gz + 46f, gz - 9f, (t - 14.2f) / 2.8f)), Quaternion.identity); if (dt > 0f && t - dt < 14.6f && t >= 14.6f) for (int i = 0; i < 5; i++) BabyOf(i).rig?.Play("Hide", 0.15f); } else { heronDisc.localScale = Vector3.one; heronDisc.gameObject.SetActive(false); }
                if (!scream && t > 15.6f && dt > 0f) { scream = true; fx.Play("Screech", 1f); heron.gameObject.SetActive(true); heronRig?.Play("Dive", 0f); } if (t > 15.6f && t < 20f) { float u = (t - 15.6f) / 1.5f; Vector3 a = RV(-3f, 30f, gz + 52f), m = RV(0f, 2.8f, gz - 8f), c = RV(9f, 26f, gz - 66f); Vector3 p = u < 1f ? Vector3.Lerp(a, m, u * u) : Vector3.Lerp(m, c, (u - 1f) / 1.1f), q = u < 1f ? m - a : c - m; heron.SetPositionAndRotation(p, Quaternion.LookRotation(q)); if (u > 1f) heronRig?.Play("Fly", 0.1f); }
                if (!gone && t > 17.05f) { gone = true; fx.Play("Boom", 1f); fx.Play("Surf", 1f, 0.1f, 0.1f); fx.Play("Boing", 0.9f); shake = 1f; for (int i = 0; i < 6; i++) fx.Burst(RV(Random.Range(-7f, 7f), 0.6f, gz - 9f), Color.white, 60, 15f, 1.0f, 1.3f); for (int i = 0; i < 5; i++) BabyOf(i).rig?.Play("Tumble", 0.05f); } filmFlash = t > 17.05f && t < 17.6f ? 0.75f * (1f - (t - 17.05f) / 0.55f) : 0f;
                if (gone) { float u = t - 17.05f; for (int i = 0; i < 5; i++) { kids[i].position = RV((i - 2) * 1.75f, 0.9f, gz - 8.4f) + out_[i] * u + Vector3.down * 5.5f * u * u; kids[i].Rotate(new Vector3(260f, 90f, 40f) * dt); bool see = u < 2.7f; if (kids[i].gameObject.activeSelf != see) kids[i].gameObject.SetActive(see); } }
                if (t > 19.4f) { shake = Mathf.Max(shake, 0.12f); if (dt > 0f && Mathf.Repeat(t, 0.06f) < dt) for (int s = -1; s < 2; s += 2) fx.Mote(gulp3.position + new Vector3(s * 2.6f, 6.2f, -3f), new Vector3(s * Random.Range(1f, 3f), Random.Range(2f, 5f), -2f), new Color(0.6f, 0.9f, 1f), 0.8f, 1.2f); if (dt > 0f && t - dt < 19.4f) fx.Sing("Croak", 1f, 0.55f); if (dt > 0f && t - dt < 21f && t >= 21f) fx.Sing("Croak", 1f, 0.5f); } Line(3, 21.0f, "Nyx", "Hold on. I'll get them. ALL of them.");
                if (t < 5f) Shot(RV(5f - 3f * k, 4.4f, Mathf.Lerp(gz - 88f, gz - 27f, k)), RV(0f, 3.6f, gz - 4f), 50f); else if (t < 14.2f) Shot(RV(0.8f - 0.12f * (t - 5f), 2.5f, gz - 16.5f), RV(0f, 2.9f, gz - 4f), 52f); else if (t < 19.2f) Shot(RV(-2f, 2.2f, gz - 22f), RV(0f, 4.4f, gz), 58f); else Shot(RV(-5.4f + 0.2f * (t - 19.2f), 4.4f, gz - 21f), RV(-0.6f, 4.0f, gz - 6f), 50f);
            } }; film.step(0f, 0f);
        }
        void StartBog() { film = null; EnterRiverAt(BogFrom, false); if (rvTold == 0) Big("The bog"); }
    }
}
