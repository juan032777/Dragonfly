using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 3, part 5 (claude/level-3-final-plan.md): the cove, the fight with the giant heron, over the open sea at sunset. Three rounds: the beak (he bites into a rock), out of the sun (he dives into the sea),
    /// through the arches (he's right behind them, the camera looks back at their faces). The Volley takes his glowing feathers whenever he is stuck. He isn't evil, only hungry.
    /// It has its own place far in front of the river. Nyx stays where she is; the sea moves past her.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Metres per second over the sea; how far to the side and how high she can fly; the Dive's pull down.</summary>
        const float CvSpeed = 24f, CvSide = 13.5f, CvUp = 10.5f, CvDive = 19f, CvRoom = 13f, CvLow = 1.2f, CvHigh = 14f;
        /// <summary>How often he has to get stuck in rounds 1 and 2; how many arches in round 3 and how wide each one is (the model's size).</summary>
        const int CvBites = 3, CvPlunges = 3; static readonly float[] ArchSize = { 0.80f, 0.68f, 0.56f, 0.46f }; static readonly float[] ArchX = { -3f, 4f, -2f, 0f };
        /// <summary>Seconds he pulls his neck back; between two stabs; how near the beak hits; seconds he is stuck; seconds the shadow follows her, then stands still.</summary>
        static float CvPull => Difficulty.Of(2f, 1.2f, 1f); const float CvStab = 1.0f, CvNear = 2.4f; static float CvStuck => Difficulty.Of(9f, 7f, 6f); static float CvTrack => Difficulty.Of(2.6f, 2.0f, 1.6f); const float CvLock = 0.65f;
        /// <summary>Behind them: seconds until the next arch, a bite this often, seconds the camera needs for the arch.</summary>
        const float ChaseLong = 7.2f, ChaseBite = 2.2f, ArchLong = 3.8f;

        // ----------------------------------------------------------------

        enum Cv { Come, Bite, Stuck, Free, Climb, Shadow, Plunge, Legs, Chase, Arch, Knot, Home } const float RdCove = RdFall + 100f; static readonly Vector3 CoveO = RiverO + new Vector3(0f, 0f, 7000f); static Vector3 CV(float x, float y, float d) => CoveO + new Vector3(-x, y, -d);
        class CvProp { public float s, loop; public Transform t; public Vector3 at; } readonly List<CvProp> cvProps = new List<CvProp>(); class CvFeather { public Transform t; public float x, y, d; public bool on, hit; } readonly List<CvFeather> cvFeathers = new List<CvFeather>(); readonly VTarget[] glows = new VTarget[6]; readonly bool[] glowGone = new bool[6];
        GameObject coveRoot; Transform coveLines, cvRock, cvArch, cvCrab, cvFish, cvLeaf; bool coveOn, cvBitten, cvSpun; Cv cvState; int cvRound, cvDone, cvStabs; float cvT, cvS, cvV, cvSide = 1f, cvBack, cvArchS, cvRockS, cvPurpleT; Vector2 cvAim; Vector3 cvAt; Quaternion cvTurn = Quaternion.identity;

        void BuildCove()
        {
            coveRoot = new GameObject("Level 3: the cove"); coveRoot.transform.SetParent(transform, false); coveRoot.transform.position = CoveO; var rnd = new System.Random(77); float Rnd(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
            { const int G = 28; float At(int i) { float u = i / (float)G * 2f - 1f; return 1400f * u * u * u * 0.96f + 56f * u; } var v = new Vector3[(G + 1) * (G + 1)]; var n = new Vector3[v.Length]; var uv = new Vector2[v.Length]; var t = new List<int>(); for (int i = 0; i <= G; i++) for (int j = 0; j <= G; j++) { int k = i * (G + 1) + j; v[k] = new Vector3(At(i), 0f, At(j)); n[k] = Vector3.up; uv[k] = RvUv(4); if (i < G && j < G) t.AddRange(new[] { k, k + 1, k + G + 1, k + 1, k + G + 2, k + G + 1 }); } var m = new Mesh { name = "Open sea" }; m.vertices = v; m.normals = n; m.uv = uv; m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Open sea", m, riverFlat); p.SetParent(coveRoot.transform, false); }
            // Thin lines that rush past, and the sun's strip on the water.
            coveLines = new GameObject("Lines").transform; coveLines.SetParent(coveRoot.transform, false); { var v = new List<Vector3>(); var uv = new List<Vector2>(); var n = new List<Vector3>(); var t = new List<int>(); void L(float x, float d, float half, float wide, int c, float y) { int k = v.Count; v.Add(new Vector3(-x - half, y, -d)); v.Add(new Vector3(-x, y, -d - wide)); v.Add(new Vector3(-x + half, y, -d)); v.Add(new Vector3(-x, y, -d + wide)); for (int i = 0; i < 4; i++) { uv.Add(RvUv(c)); n.Add(Vector3.up); } t.AddRange(new[] { k, k + 2, k + 1, k, k + 3, k + 2, k, k + 1, k + 2, k, k + 2, k + 3 }); } var r = new System.Random(3); for (int i = 0; i < 90; i++) { float x = -70f + 140f * (float)r.NextDouble(), d = 100f * (float)r.NextDouble(), h = 1.2f + 4f * (float)r.NextDouble(); for (int rep = -1; rep < 5; rep++) L(x, d + rep * 100f, h, 0.22f, i % 9 == 0 ? 8 : 5, 0.06f); } var m = new Mesh { name = "Lines on the sea", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Lines on the sea", m, riverFlat); p.SetParent(coveLines, false); }
            for (int i = 0; i < 26; i++) { float s = i * 36f, side = i % 2 == 0 ? 1f : -1f; bool arch = i % 7 == 3; float x = side * (arch ? Rnd(52f, 80f) : Rnd(24f, 75f)), size = arch ? Rnd(0.9f, 1.4f) : Rnd(1.2f, 3.4f); var g = Prop(arch ? "SeaArch" : rnd.NextDouble() < 0.5 ? "RiverRock" : "RiverRock2", size, Rnd(0f, 360f)); if (g != null) cvProps.Add(new CvProp { s = s, loop = 936f, t = g, at = new Vector3(x, 0f, 0f) }); }
            cvRock = Prop("RiverRock2", 1.45f, 30f); cvArch = Prop("SeaArch", 1f, 0f); cvRock.gameObject.SetActive(false); cvArch.gameObject.SetActive(false); Transform Prop(string name, float size, float turn) { var g = Spawn(name, Vector3.zero, Quaternion.Euler(0f, turn, 0f), size, riverMat); if (g == null) return null; g.transform.SetParent(coveRoot.transform, true); return g.transform; }
            for (int i = 0; i < 14; i++) { var g = Spawn("SkyFeather", Vector3.zero, Quaternion.identity, 1f); if (g == null) break; g.transform.SetParent(coveRoot.transform, true); g.SetActive(false); cvFeathers.Add(new CvFeather { t = g.transform }); }
            var crab = PropSet.Load("mossytrail")?.Get("Crab"); if (crab != null) { cvCrab = new GameObject("The crab on his beak").transform; cvCrab.SetParent(coveRoot.transform, false); var g = Instantiate(crab, cvCrab); g.transform.localPosition = Vector3.zero; foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; cvCrab.gameObject.SetActive(false); } cvFish = Prop("RiverFish", 1.0f, 0f); cvFish?.gameObject.SetActive(false); cvLeaf = Spawn("JungleLeaf", Vector3.zero, Quaternion.identity, 0.3f)?.transform; if (cvLeaf != null) { cvLeaf.SetParent(coveRoot.transform, true); cvLeaf.gameObject.SetActive(false); } coveRoot.SetActive(false);
        }

        void StartCove(int round)
        {
            if (coveRoot == null) BuildCove(); LeaveFall(); riverRoot.SetActive(false); coveRoot.SetActive(true); coveOn = true; cvLoose = false; cvRound = round; rvFrom = RdCove + round * 10f; cvS = 0f; cvV = CvSpeed; cvBack = 0f; rvP = new Vector2(0f, 5f); rvV = Vector2.zero; rdK = 0f; spinT = 9f; ClearVolley(); for (int i = 0; i < 6; i++) { int k = i; glows[i] = Target_(() => GlowHit(k)); glowGone[i] = false; } foreach (var f in cvFeathers) { f.on = false; f.t.gameObject.SetActive(false); }
            heron.SetParent(coveRoot.transform, true); heron.localScale = Vector3.one; heron.gameObject.SetActive(true); heronRig?.Play("Fly", 0f); cvRock.gameObject.SetActive(false); cvArch.gameObject.SetActive(false); cvCrab?.gameObject.SetActive(round > 1); cvFish?.gameObject.SetActive(round > 2); cvLeaf?.gameObject.SetActive(false); if (round < 4) { Wild(Purple_, "Croak"); var b = BabyOf(Purple_); b.root.SetParent(coveRoot.transform, false); b.root.localScale = Vector3.one * 1.6f; } else { cvLoose = true; if (OnBack(Purple_) == null) SeatBaby(Purple_, true); cvFish?.gameObject.SetActive(false); } cvAt = CV(0f, 14f, -14f); cvTurn = Quaternion.Euler(0f, 180f, 0f); NewRound(); if (round < 4) fx.PlayMusic("Thunderbird", 0.6f); camPos = CV(0f, 7f, -8.8f); CoveCamera(99f); CoveLook();
        }
        void NewRound() { cvDone = 0; cvSide = 1f; for (int i = 0; i < 6; i++) glowGone[i] = false; Go(cvRound == 1 ? Cv.Come : cvRound == 2 ? Cv.Climb : cvRound == 3 ? Cv.Chase : Cv.Home); if (cvRound > 3) return; Big(cvRound == 1 ? "The giant heron!" : cvRound == 2 ? "He's up in the sun!" : "He's right behind you!"); if (cvRound == 1) { tip = "SPIN when he stabs"; tipT = 6f; } }
        void LeaveCove() { if (!coveOn) return; coveOn = false; cvBack = 0f; if (coveRoot != null) { heron.gameObject.SetActive(false); heron.localScale = Vector3.one; heron.SetParent(riverRoot.transform, true); coveRoot.SetActive(false); } var b = babies_[Purple_]; if (b != null && b.seat < 0) { b.root.SetParent(transform, false); b.root.gameObject.SetActive(false); } }
        void Go(Cv s) { cvState = s; cvT = 0f; cvStabs = 0; cvBitten = cvSpun = false; }
        /// <summary>What the line under the hearts says here.</summary>
        string CoveLine => cvState == Cv.Home ? "The way home" : $"Crab Cove   Round {Mathf.Clamp(cvRound, 1, 3)} of 3";

        // ---------------------------------------------------------------- the flight

        Vector2 CovePilot()
        {
            foreach (var g in glows) if (g.on && !g.locked && !g.going) { Vector3 p = g.at - CoveO; Vector2 to = new Vector2(-p.x, p.y) - rvP; if (cvBack > 0.5f) to.x = -to.x; return Vector2.ClampMagnitude(to * 0.9f, 1f); }
            if (cvState == Cv.Bite) return new Vector2(rvP.x * cvSide > 6f ? -cvSide : cvAim.x > rvP.x ? -1f : 1f, 0f); if (cvState == Cv.Shadow || cvState == Cv.Plunge) return new Vector2(0f, -1f); if (cvState == Cv.Arch) { int a = Mathf.Min(cvDone, 3); Vector2 to = new Vector2(ArchX[a], a == 3 ? 2f : 5f) - rvP; return Vector2.ClampMagnitude(to, 1f); } if (cvState == Cv.Chase) return new Vector2(Mathf.Sin(cvT * 1.4f), rvP.y < 5f ? 0.5f : -0.2f); return Vector2.ClampMagnitude((new Vector2(0f, 6f) - rvP) * 0.3f, 1f);
        }
        void CoveLook() { RiverLook(); RealmLight.Fog(140f, 620f); }
        bool CoveMoves(float dt)
        {
            CoveLook(); rvT += dt; cvT += dt; if (calmT > 0f) calmT -= dt; if (shake > 0f) shake -= dt; Vector2 st = rvAuto ? CovePilot() : input.Steer; bool bot_ = rvAuto && cvState == Cv.Bite && cvStabs >= Stabs - 1 && cvT > CvPull + (Stabs - 1) * CvStab + 0.55f; StepSpin(dt, st.x, input.MainPressed || bot_); if (cvBack > 0.5f) st.x = -st.x; bool dive = st.y < -0.72f && rvP.y > CvLow + 0.6f; Vector2 want = new Vector2(st.x * CvSide, dive ? -CvDive : st.y * CvUp); rvV = Vector2.MoveTowards(rvV, want, 58f * dt); rvP += rvV * dt; rvP.x = Mathf.Clamp(rvP.x + SpinPush * dt, -CvRoom, CvRoom); rvP.y = Mathf.Clamp(rvP.y, CvLow, CvHigh); if (Spinning) safeT = Mathf.Max(safeT, 0.05f);
            float go = cvState == Cv.Stuck || cvState == Cv.Legs || cvState == Cv.Knot ? 0f : cvState == Cv.Home ? 15f : CvSpeed; cvV = Mathf.MoveTowards(cvV, go, 40f * dt); cvS += cvV * dt; PlaceCove(); Vector3 me = CV(rvP.x, rvP.y, 0f); sim.Position = me; sim.Yaw = 180f + rvV.x * 1.4f; sim.Speed = cvV; float still_ = 1f - cvV / CvSpeed; nyxView.SetPositionAndRotation(me + Vector3.up * (0.35f * hicBump + 0.25f * still_ * Mathf.Sin(rvT * 2.4f)), Quaternion.Euler(-rvV.y * (dive ? 3f : 1.9f) - 6f * hicBump, sim.Yaw, -rvV.x * 2.5f + SpinAngle)); nyxRig?.Play(dive ? "Dive" : still_ > 0.6f ? "Hover" : Spinning || Mathf.Abs(rvV.y) > 3f ? "Fly" : "Glide", 0.2f, Spinning ? 2f : 1.2f); rider?.Play("Ride", 0.12f);
            if (rvP.y < 1.9f && cvV > 8f && Mathf.Repeat(rvT, 0.05f) < dt) fx.Mote(CV(rvP.x + Random.Range(-1.2f, 1.2f), 0.15f, -1f), new Vector3(Random.Range(-1f, 1f), 2.6f, 6f), Color.white, 0.45f, 0.5f); if ((rvSound -= dt) <= 0f) { rvSound = 1.9f; fx.Play("Surf", 0.22f, 0.15f); }
            StepVolley(dt, cvBack > 0.5f ? CV(rvP.x, rvP.y, -14f) : CV(rvP.x, rvP.y * 0.9f + 0.4f, 40f)); StepHeronFight(dt, me); if (!coveOn || inBlack != null || film != null) return true; StepCvFeathers(dt, me); if (!coveOn || inBlack != null) return true;
            float danger = cvState == Cv.Bite ? Mathf.Repeat(cvT - CvPull, CvStab) > 0.1f ? 0.4f : 9f : cvState == Cv.Shadow ? CvTrack + CvLock - cvT : cvState == Cv.Chase ? 0.8f : 9f; StepBabies(dt, st.x, danger, dive); CoveCamera(dt); return true;
        }
        /// <summary>The sea and the rocks move past.</summary>
        void PlaceCove()
        {
            coveLines.localPosition = new Vector3(0f, 0f, Mathf.Repeat(cvS, 100f)); foreach (var p in cvProps) { float d = Mathf.Repeat(p.s - cvS + 60f, p.loop) - 60f; p.t.position = CV(p.at.x, -0.2f, d); bool on = d < 560f; if (p.t.gameObject.activeSelf != on) p.t.gameObject.SetActive(on); } if (cvRock.gameObject.activeSelf) { float d = cvRockS - cvS; cvRock.position = CV(cvRockX, -0.4f, d); if (d < -40f) cvRock.gameObject.SetActive(false); } if (cvArch.gameObject.activeSelf) { float d = cvArchS - cvS; cvArch.position = CV(cvArchX, -0.3f, d); if (d < -60f) cvArch.gameObject.SetActive(false); }
        }
        float cvRockX, cvArchX; bool cvLoose;
        void CoveCamera(float dt)
        {
            Vector3 eye = CV(rvP.x * 0.90f, Mathf.Max(2.2f, rvP.y * 0.84f + 2.5f), -8.8f), look = CV(rvP.x * 0.74f, rvP.y * 0.66f + 1.6f, 14f); float k = 1f - Mathf.Exp(-9f * dt); camPos = new Vector3(Mathf.Lerp(camPos.x, eye.x, k), Mathf.Lerp(camPos.y, eye.y, k), eye.z); eye = camPos; float field = Fov + 3f;
            if (cvBack > 0f) { float a = Mathf.SmoothStep(0f, 1f, cvBack) * Mathf.PI; Vector3 round = CV(rvP.x * 0.86f + 9.6f * Mathf.Sin(a), Mathf.Max(2.2f, rvP.y * 0.9f + 1.9f), -9.2f * Mathf.Cos(a)), back = CV(rvP.x * 0.92f, rvP.y * 0.8f + 1.7f, -8f); eye = Vector3.Lerp(eye, round, Mathf.Clamp01(cvBack * 3f)); look = Vector3.Slerp(look - eye, back - eye, Mathf.SmoothStep(0f, 1f, cvBack)) + eye; field += 4f * cvBack; }
            camYaw = 180f; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, field, 4f * dt); cam.transform.SetPositionAndRotation(eye + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - eye));
        }

        // ---------------------------------------------------------------- the heron

        static readonly Vector2[] GlowAt = { new Vector2(-5.2f, 1.0f), new Vector2(-3.0f, 2.2f), new Vector2(-1.0f, 0.3f), new Vector2(1.0f, 0.3f), new Vector2(3.0f, 2.2f), new Vector2(5.2f, 1.0f) }, GlowLegs = { new Vector2(-2.4f, 1.0f), new Vector2(-1.4f, 2.6f), new Vector2(-0.6f, 4.4f), new Vector2(0.6f, 4.4f), new Vector2(1.4f, 2.6f), new Vector2(2.4f, 1.0f) };
        void Glows(bool on, bool legs = false) { for (int i = 0; i < 6; i++) { bool there = on && !glowGone[i]; glows[i].on = there; if (!there) continue; Vector2 o = (legs ? GlowLegs : GlowAt)[i]; glows[i].at = cvAt + new Vector3(-o.x, o.y, cvBack > 0.5f ? -1.2f : 1.2f); fx.Mote(glows[i].at + Random.insideUnitSphere * 0.25f, Vector3.up * 0.6f, Gold, 0.7f, 0.18f); } }
        void GlowHit(int i) { glowGone[i] = true; fx.Play("Snap", 0.5f, 0.1f); for (int k = 0; k < 5; k++) fx.Mote(glows[i].at, Random.insideUnitSphere * 5f, new Color(0.62f, 0.68f, 0.9f), 0.5f, 0.9f); }
        bool AllGone { get { foreach (var g in glowGone) if (!g) return false; return true; } }
        void HeronTo(Vector3 at, Quaternion turn, float quick, float dt) { float k = 1f - Mathf.Exp(-quick * dt); cvAt = Vector3.Lerp(cvAt, at, k); cvTurn = Quaternion.Slerp(cvTurn, turn, k); heron.SetPositionAndRotation(cvAt, cvTurn); HeronCargo(dt); }
        /// <summary>Purple in his beak, slapping him all the time; the crab; the fish hat.</summary>
        void HeronCargo(float dt)
        {
            var head = heronRig?.Bone("head"); if (head == null) return; Vector3 beak = head.position + (heron.forward * 1.5f + Vector3.down * 0.15f) * heron.localScale.x; var b = babies_[Purple_]; if (!cvLoose && b != null && b.seat < 0 && b.root.gameObject.activeSelf) { cvPurpleT += dt; b.root.SetPositionAndRotation(beak + Vector3.down * 0.35f, Quaternion.LookRotation(-heron.forward, Vector3.up) * Quaternion.Euler(0f, 0f, 22f * Mathf.Sin(cvPurpleT * 9f))); if (cvPurpleT > 2.4f) { cvPurpleT = 0f; Once(b, "Croak", 0.5f); fx.Sing("Pop", 0.35f, 1.5f); } }
            if (cvCrab != null && cvCrab.gameObject.activeSelf) { cvCrab.position = beak + heron.forward * 0.9f * heron.localScale.x + Vector3.up * 0.1f; cvCrab.rotation = Quaternion.LookRotation(cam.transform.position - cvCrab.position, Vector3.up) * Quaternion.Euler(0f, 0f, 16f * Mathf.Sin(Time.time * 7f)); cvCrab.localScale = Vector3.one * 0.95f * heron.localScale.x; } if (cvFish != null && cvFish.gameObject.activeSelf) cvFish.SetPositionAndRotation(head.position + Vector3.up * 0.8f * heron.localScale.x, Quaternion.Euler(0f, 90f + 8f * Mathf.Sin(Time.time * 5f), 0f));
        }
        void RedRing(Vector3 at, float r, bool flat) { for (int i = 0; i < 3; i++) { float a = Time.time * 7f + i * 2.094f; fx.Mote(at + (flat ? new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r) : new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f)), Vector3.zero, new Color(1f, 0.30f, 0.18f), 0.6f, 0.22f); } }
        bool Bitten(Vector3 me, string words) { if (Spinning || safeT > 0f || noHurt) return false; RvHurt(me, words); return true; }

        void StepHeronFight(float dt, Vector3 me)
        {
            float was = cvT - dt; Quaternion on = Quaternion.Euler(0f, 180f, 0f); bool back = cvState == Cv.Chase || cvState == Cv.Knot; cvBack = Mathf.MoveTowards(cvBack, back ? 1f : 0f, dt / 0.75f);
            switch (cvState)
            {
                // Round 1: beside them, neck back, his eye glows; three stabs; the last one bites into the rock.
                case Cv.Come:
                    heronRig?.Play("Fly", 0.2f); HeronTo(CV(cvSide * 8.5f, rvP.y * 0.6f + 3.2f, 13f), on * Quaternion.Euler(0f, 0f, cvSide * 10f), 2.6f, dt); if (cvDone > 0 && was < 1.2f && cvT >= 1.2f) ThrowFeathers(cvDone); if (cvT > (cvDone > 0 ? 3.6f : 2.4f)) { Go(Cv.Bite); cvRockX = -cvSide * 4.5f; cvRockS = cvS + CvSpeed * (CvPull + (Stabs - 1) * CvStab + 0.8f) + 20f; cvRock.gameObject.SetActive(true); fx.Play("Hiss", 0.8f); } break;
                case Cv.Bite:
                {
                    float t = cvT - CvPull; Vector3 side = CV(cvSide * 8.2f, rvP.y * 0.7f + 2.6f, 11f); var h = heronRig?.Bone("head"); if (h != null && t < CvStab * Stabs) fx.Mote(h.position, Vector3.zero, new Color(1f, 0.25f, 0.15f), 0.9f, 0.12f); int k = Mathf.FloorToInt(t / CvStab); float u = t - k * CvStab; if (t < 0f) { cvAim = rvP; RedRing(me, 2.3f - 0.6f * cvT / CvPull, false); HeronTo(side, Look3(side, me), 5f, dt); if (was < CvPull - 0.2f && cvT >= CvPull - 0.2f) heronRig?.Restart("Stab", 0.12f); break; }
                    if (k >= Stabs) break; bool last = k == Stabs - 1; if (u < 0.45f) cvAim = Vector2.MoveTowards(cvAim, rvP, 40f * dt); Vector3 aim = CV(cvAim.x, cvAim.y, 0f); if (u < 0.6f) RedRing(aim, 1.7f, false); if (u - dt < 0.02f && k > 0) heronRig?.Restart("Stab", 0.05f); float hitAt = 0.62f, lunge = Mathf.Exp(-Mathf.Pow((u - hitAt) * 6f, 2f)); HeronTo(Vector3.Lerp(side, aim + (side - aim).normalized * 5.2f, lunge), Look3(cvAt, aim), 16f, dt);
                    if (u - dt < hitAt && u >= hitAt) { cvStabs = k + 1; fx.Play("Whoosh", 0.9f, 0.1f); fx.Play("Snap", 0.8f, 0.1f); if ((rvP - cvAim).magnitude < CvNear) { if (Bitten(me, "SPIN when he stabs")) { cvBitten = last; if (!coveOn || inBlack != null) return; } else if (Spinning) { fx.Play("Ting", 0.8f); fx.Burst(me, Gold, 20, 5f, 0.35f, 0.5f); } } }
                    if (last && u > 0.72f) { if (cvBitten) { cvSide = -cvSide; Go(Cv.Come); break; } Go(Cv.Stuck); cvRockS = Mathf.Max(cvRockS, cvS + 17f); fx.Play("Crack", 1f); fx.Play("Boing", 0.9f); shake = 0.6f; heronRig?.Play("Stuck", 0.08f); if (RvOnce(29)) { Say("Flex", "He's stuck!"); tip = "Hold FIRE, sweep over the feathers, let go!"; tipT = 6f; } } break;
                }
                case Cv.Stuck:
                {
                    float d = cvRockS - cvS; if (d < 17f) { cvRockS = cvS + 17f; cvV = Mathf.Min(cvV, 6f); } Vector3 rock = CV(cvRockX, 5.2f, d); Vector3 at = rock + new Vector3(-cvSide * 5.4f, 0.8f + 0.5f * Mathf.Sin(cvT * 9f), 2.6f); HeronTo(at, Quaternion.LookRotation(rock - at) * Quaternion.Euler(8f * Mathf.Sin(cvT * 13f), 0f, 0f), 14f, dt); Glows(cvT > 0.4f); if (AllGone && volley.Count == 0) { Won(); break; } if (cvT > CvStuck) { Glows(false); Go(Cv.Free); } break;
                }
                case Cv.Free:
                    if (was <= 0.02f) { fx.Play("Pop", 1f); fx.Play("Screech", 0.6f); heronRig?.Restart("Hit", 0.05f); fx.Burst(cvAt, Color.white, 26, 7f, 0.5f, 0.7f); } HeronTo(CV(cvSide * 6f, 13f, 20f), on, 2.4f, dt); if (cvT > 0.8f) heronRig?.Play("Fly", 0.2f); if (cvT < 2.0f) break; if (cvNext) { cvNext = false; cvRound++; rvFrom = RdCove + cvRound * 10f; Toast("You start from here now"); fx.Play("Chime", 0.9f); if (hearts < maxHearts) Heal("A heart!"); NewRound(); } else { cvSide = -cvSide; Go(cvRound == 1 ? Cv.Come : Cv.Climb); } break;

                // Round 2: up into the sun; only a shadow on the water; dive under him, and he goes into the sea head first.
                case Cv.Climb: { heronRig?.Play("Climb", 0.2f); float u = cvT / 2.4f; HeronTo(CV(-8f * u, 8f + 46f * u, 16f + 90f * u), on * Quaternion.Euler(-38f, 0f, 0f), 6f, dt); if (cvDone > 0 && was < 0.5f && cvT >= 0.5f) ThrowFeathers(cvDone + 1); if (cvT > 2.4f + (cvDone > 0 ? 1.2f : 0f)) { heron.gameObject.SetActive(false); CargoShown(false); Go(Cv.Shadow); cvAim = rvP; fx.Play("Hiss", 0.6f); tip = "Stick down: DIVE under him!"; tipT = 4f; } break; }
                case Cv.Shadow: { if (cvT < CvTrack) cvAim = Vector2.MoveTowards(cvAim, rvP, 11f * dt); float grow = 0.35f + 0.65f * Mathf.Clamp01(cvT / (CvTrack + CvLock)); cvShadow.gameObject.SetActive(true); cvShadow.position = CV(cvAim.x, 0.12f, 1f); cvShadow.localScale = Vector3.one * grow; RedRing(CV(cvAim.x, 0.3f, 1f), 5.6f * grow, true); if (was < CvTrack && cvT >= CvTrack) fx.Play("Screech", 0.9f); if (cvT > CvTrack + CvLock) { Go(Cv.Plunge); heron.gameObject.SetActive(true); CargoShown(true); heronRig?.Play("Dive", 0f); cvAt = CV(cvAim.x - 4f, 44f, 42f); fx.Play("Whoosh", 1f); } break; }
                case Cv.Plunge: { float u = Mathf.Clamp01(cvT / 0.55f); Vector3 a = CV(cvAim.x - 4f, 44f, 42f), b = CV(cvAim.x, 5f, 3f); cvAt = Vector3.Lerp(a, b, u); cvTurn = Quaternion.LookRotation(b - a); heron.SetPositionAndRotation(cvAt, cvTurn); HeronCargo(dt); if (u < 1f) break; cvShadow.gameObject.SetActive(false); bool under = rvP.y < 3.6f, aside = Mathf.Abs(rvP.x - cvAim.x) > 4.2f; if (!under && !aside && Bitten(me, "Dive under him!")) { if (!coveOn || inBlack != null) return; } else if (under) { fx.Play("Ting", 0.6f); } Go(Cv.Legs); shake = 0.9f; fx.Play("Boom", 0.7f); fx.Play("Surf", 1f, 0.05f, 0f); for (int i = 0; i < 4; i++) fx.Burst(CV(cvAim.x * 0.6f, 0.6f, 17f), Color.white, 50, 13f + 2f * i, 0.9f, 1.3f); CargoShown(false); heronRig?.Play("Stuck", 0f); if (RvOnce(30)) Say("Nyx", "Head first! Quick, his feathers!"); break; }
                case Cv.Legs: { cvAt = CV(cvAim.x * 0.6f, 0.4f, 17f); cvTurn = Quaternion.Euler(90f + 7f * Mathf.Sin(cvT * 11f), 180f, 8f * Mathf.Sin(cvT * 8f)); heron.SetPositionAndRotation(cvAt + Vector3.down * 1.2f, cvTurn); if (Mathf.Repeat(cvT, 0.1f) < dt) fx.Mote(cvAt + new Vector3(Random.Range(-3f, 3f), 0f, 1f), Vector3.up * 3f, Color.white, 0.6f, 0.6f); Glows(cvT > 0.3f, true); if (AllGone && volley.Count == 0) { CargoShown(true); Won(); break; } if (cvT > CvStuck) { Glows(false); CargoShown(true); Go(Cv.Free); } break; }

                // Round 3: right behind them. Then the arch: each one is tighter.
                case Cv.Chase:
                {
                    if (was <= 0.02f) { heronRig?.Play("Chase", 0.1f); cvAt = CV(rvP.x, 10f, -30f); } float bite = Mathf.Repeat(cvT, ChaseBite), hitAt = ChaseBite - 0.15f; bool may = cvT > 0.9f; if (bite < hitAt - 0.42f) cvAim = Vector2.MoveTowards(cvAim, rvP, 60f * dt); if (may && bite > hitAt - 1.25f && bite < hitAt) RedRing(CV(cvAim.x, cvAim.y, 0f), 2.4f * (1f - 0.35f * (bite - hitAt + 1.25f)), false); if (may && bite - dt < hitAt - 0.72f && bite >= hitAt - 0.72f) heronRig?.Restart("Stab", 0.1f); if (bite - dt < 0.3f && bite >= 0.3f && cvT > 1f) heronRig?.Play("Chase", 0.15f); float near = may ? Mathf.Exp(-Mathf.Pow((bite - hitAt) * 5f, 2f)) : 0f; HeronTo(CV(cvAim.x * 0.8f, cvAim.y * 0.7f + 3.2f - 1.4f * near, -11.5f + 5f * near), on, 7f, dt);
                    if (may && bite - dt < hitAt && bite >= hitAt) { fx.Play("Snap", 0.9f, 0.1f); shake = 0.25f; if ((rvP - cvAim).magnitude < CvNear + 0.2f && Bitten(me, "Away from the circle!")) { if (!coveOn || inBlack != null) return; } else { var o = OnBack(Orange_); if (o != null) { Once(o, "Croak", 0.7f); fx.Sing("Boing", 0.5f, 1.3f); } } }
                    if (cvT > ChaseLong) { Go(Cv.Arch); cvArchX = ArchX[Mathf.Min(cvDone, 3)]; float size = ArchSize[Mathf.Min(cvDone, 3)]; cvArch.localScale = Vector3.one * size; cvArchS = cvS + CvSpeed * ArchLong; cvArch.gameObject.SetActive(true); if (cvDone == 3) { tip = "Fold your wings: DIVE through!"; tipT = 4f; Say("Flex", "That's a very small hole."); } else { tip = "Through the arch!"; tipT = 2.5f; } } break;
                }
                case Cv.Arch:
                {
                    int a = Mathf.Min(cvDone, 3); float size = ArchSize[a], d = cvArchS - cvS; heronRig?.Play("Chase", 0.2f); HeronTo(CV(rvP.x * 0.7f, 9f, -17f), on, 5f, dt); if (d > 0f && Mathf.Repeat(cvT, 0.05f) < dt) for (int i = 0; i < 3; i++) { float q = Time.time * 5f + i * 2.094f, r = 3.4f * size + 0.4f; fx.Mote(CV(cvArchX + Mathf.Cos(q) * r, (a == 3 ? 2.6f : 5.2f) + Mathf.Sin(q) * r * (a == 3 ? 0.6f : 1f), d), Vector3.back * 0f, Gold, 0.8f, 0.3f); }
                    if (!cvSpun && d <= 0f) { cvSpun = true; bool ok = Mathf.Abs(rvP.x - cvArchX) < 8.6f * size - 0.4f && rvP.y < (a == 3 ? 4.4f : 16f * size); if (!ok && !Spinning && safeT <= 0f && !noHurt) { RvNip(me); if (!coveOn || inBlack != null) return; } else { fx.Play("Whoosh", 1f); fx.Burst(me, Gold, 26, 7f, 0.4f, 0.6f); } }
                    if (d > -9f) break; cvDone++; if (cvDone < ArchSize.Length) { Go(Cv.Chase); break; } Go(Cv.Knot); cvArchS = cvS - 13f; fx.Play("Crack", 1f); fx.Play("Boing", 1f); fx.Sing("Pop", 1f, 0.5f); shake = 1f; heronRig?.Play("Knot", 0.1f); Say("Nyx", "He's in a KNOT!"); tip = "One last Volley!"; tipT = 5f; break;
                }
                case Cv.Home: StepHome(dt); break;
                case Cv.Knot: { cvArchS = Mathf.Max(cvArchS, cvS - 14f); HeronTo(CV(cvArchX, 4.6f + 0.2f * Mathf.Sin(cvT * 5f), cvArchS - cvS + 1.5f), on, 12f, dt); Glows(cvT > 1f); if (AllGone && volley.Count == 0) FilmCroak(); break; }
            }
        }
        bool cvNext; Quaternion Look3(Vector3 from, Vector3 to) { Vector3 q = to - from; q.y *= 0.6f; return Quaternion.LookRotation(q.sqrMagnitude > 0.1f ? q : Vector3.back); }
        void CargoShown(bool on) { var b = babies_[Purple_]; if (b != null && b.seat < 0) b.root.gameObject.SetActive(on); cvCrab?.gameObject.SetActive(on && cvRound > 1); cvFish?.gameObject.SetActive(on && cvRound > 2); }
        /// <summary>All six feathers of this time. After the last time of a round he has something funny on him.</summary>
        void Won()
        {
            Glows(false); for (int i = 0; i < 6; i++) glowGone[i] = false; cvDone++; cvNext = cvDone >= (cvRound == 1 ? CvBites : CvPlunges); Go(Cv.Free); if (!cvNext) return; if (cvRound == 1) { cvCrab?.gameObject.SetActive(true); Say("Flex", "He's got a crab on his beak."); Say("Nyx", "It's waving! Hi!"); } else if (cvRound == 2) { cvFish?.gameObject.SetActive(true); Say("Flex", "Nice hat."); }
        }
        Transform cvShadow_; Transform cvShadow { get { if (cvShadow_ == null) { cvShadow_ = Instantiate(heronDisc.gameObject, coveRoot.transform).transform; cvShadow_.gameObject.SetActive(false); cvShadow_.rotation = Quaternion.Euler(0f, 180f, 0f); } return cvShadow_; } }

        /// <summary>He shakes loose a fan of feathers: a wall with one gap. Half a heart.</summary>
        void ThrowFeathers(int many) { int gap = Random.Range(1, 6), i = 0; float y = Mathf.Clamp(rvP.y, 3f, 9f); fx.Play("Whoosh", 0.8f); for (int row = 0; row < Mathf.Min(2, many); row++) for (int k = 0; k < 7; k++) { if (k == gap || k == gap + (row == 0 ? 0 : 1) || i >= cvFeathers.Count) continue; var f = cvFeathers[i++]; f.on = true; f.hit = false; f.x = (k - 3) * 4.1f; f.y = y + 0.8f * Mathf.Sin(k * 2f); f.d = 58f + row * 26f; f.t.gameObject.SetActive(true); } }
        void StepCvFeathers(float dt, Vector3 me)
        {
            foreach (var f in cvFeathers) { if (!f.on) continue; f.d -= 27f * dt; f.y = Mathf.MoveTowards(f.y, Mathf.Clamp(rvP.y, 2f, 10f), (f.d > 24f ? 2.5f : 0f) * dt); f.t.position = CV(f.x, f.y, f.d); f.t.rotation = Quaternion.Euler(0f, 0f, 90f) * Quaternion.Euler(Time.time * 500f, 0f, 0f); if (Random.value < dt * 14f) fx.Mote(f.t.position, Vector3.forward * 4f, new Color(0.7f, 0.76f, 1f), 0.35f, 0.4f); if (f.d < -12f) { f.on = false; f.t.gameObject.SetActive(false); continue; } if (f.hit || Mathf.Abs(f.d) > 1.1f || Mathf.Abs(f.x - rvP.x) > 1.7f || Mathf.Abs(f.y - rvP.y) > 2.2f) continue; f.hit = true; if (Spinning) { f.on = false; f.t.gameObject.SetActive(false); fx.Play("Ting", 0.7f); continue; } if (safeT > 0f || noHurt) continue; RvNip(me); if (!coveOn || inBlack != null) return; }
        }

        // ---------------------------------------------------------------- Purple's big croak, and what comes after

        void FilmCroak()
        {
            EndJar(); Hush(); Glows(false); const float Long = 33f; glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; fx.StopMusic(0.8f); int say = 0, beat = 0; var purple = BabyOf(Purple_); Vector2 p0 = rvP; Vector3 h0 = cvAt, fall0 = Vector3.zero; tipT = 0f; cvV = 0f; bool Beat(int n, float at, float t, float dt) { if (dt > 0f && beat == n && t >= at) { beat++; return true; } return false; }
            film = new Film { time = Long, end = () => { filmFlash = 0f; glance = 0f; film = null; if (OnBack(Purple_) == null) SeatBaby(Purple_, true); AfterHeron(); }, step = (t, dt) =>
            {
                CoveLook(); PlaceCove(); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } Vector3 nyx = CV(Mathf.Lerp(p0.x, 0f, S(0f, 1.5f, t)), Mathf.Lerp(p0.y, 6f, S(0f, 1.5f, t)) + 0.25f * Mathf.Sin(t * 2.2f), 0f); float yaw = 0f; var head = heronRig?.Bone("head"); Vector3 beak = head != null ? head.position + heron.forward * 1.5f : cvAt;
                if (t < 7.6f) { heron.SetPositionAndRotation(h0 + Vector3.down * 9f * Mathf.Max(0f, t - 5.2f) * Mathf.Max(0f, t - 5.2f), Quaternion.Euler(0f, 180f, 25f * S(5f, 6.4f, t))); cvLoose = t >= 5f; HeronCargo(dt); }
                // His beak opens. The biggest breath of his life.
                if (Beat(0, 1.2f, t, dt)) { purple.rig?.Play("Sit", 0.1f); fx.Play("Hiss", 0.7f); } if (t > 1.2f && t < 3f) purple.root.localScale = Vector3.one * (1.6f + 1.5f * S(1.2f, 2.9f, t)); if (Beat(1, 3f, t, dt)) { purple.rig?.Restart("Croak", 0.03f); fx.Sing("Croak", 1f, 0.42f); fx.Play("Kong", 1f); fx.Play("Boom", 0.8f); shake = 1.6f; Say("Baby frog", "CROOOOAK!"); for (int i = 0; i < 5; i++) fx.Burst(beak, Color.HSVToRGB(0.72f + 0.04f * i, 0.5f, 1f), 50, 12f + 4f * i, 0.8f, 1.4f); } if (t > 3f && t < 4.4f) { shake = Mathf.Max(shake, 0.6f); purple.root.localScale = Vector3.one * Mathf.Lerp(3.1f, 1.6f, S(3.3f, 4.4f, t)); } if (Beat(2, 4.4f, t, dt)) { heronRig?.Restart("Faint", 0.1f); fx.Sing("Screech", 0.6f, 0.6f); }
                // Purple falls. Slow. Everybody looks. She dives.
                if (Beat(3, 5.2f, t, dt)) { fall0 = purple.root.position; purple.rig?.Play("Tumble", 0.1f); foreach (var q in babies_) if (q != null && q.seat >= 0) Once(q, "Peek", 2.5f); } if (t >= 5.2f && OnBack(Purple_) == null) { float u = t - 5.2f; Vector3 f = fall0 + new Vector3(0f, 1.8f * u - 0.9f * u * u, 0f); purple.root.position = f; float k = S(6.0f, 8.1f, t); nyx = Vector3.Lerp(nyx, f + Vector3.down * 1.5f + Vector3.back * 1.0f, k); yaw = 180f * S(5.8f, 6.8f, t); if (t > 8.1f && dt > 0f) { SeatBaby(Purple_); fx.Play("Star", 1f); fx.Play("LevelClear", 0.7f); p5 = nyx; } } else if (t > 8.1f) { nyx = Vector3.Lerp(p5, CV(0f, 5.5f, -6f), S(8.1f, 11f, t)) + Vector3.up * 0.2f * Mathf.Sin(t * 2f); yaw = 180f - 180f * S(8.4f, 10f, t); } if (Beat(4, 8.12f, t, dt)) { } Line(0, 9.2f, "Nyx", "Five."); Line(1, 11.4f, "Flex", "All of them, Wings.");
                PoseRide(nyx, 180f + yaw, t > 6f && t < 7.8f ? -30f : 0f, 0f, t > 6f && t < 7.8f ? "Dive" : "Hover", 1f); StepBabies(dt, 0f, 9f, false);
                // He isn't evil, only hungry. A small rock, a very small heron.
                if (t >= 13.5f) { Vector3 rock = CV(0f, 0f, 15f); cvArch.gameObject.SetActive(false); cvRock.gameObject.SetActive(true); cvRock.position = rock + Vector3.down * 7f; heron.gameObject.SetActive(true); heron.localScale = Vector3.one * 0.62f; heron.SetPositionAndRotation(rock + Vector3.up * 11.0f, Quaternion.identity); heronRig?.Play("Sad", 0f); if (cvCrab != null) HeronCargo(dt); nyx = CV(-4.6f, 9.6f + 0.2f * Mathf.Sin(t * 2f), 10.5f); PoseRide(nyx, 160f, 0f, 0f, "Hover", 1f); if (Beat(5, 13.6f, t, dt)) fx.PlayMusic("BoltsLullaby", 1f); if (cvLeaf != null) { cvLeaf.gameObject.SetActive(t > 19f); float u = S(20.5f, 22.4f, t); var o = OnBack(Orange_); Vector3 a = o != null ? o.root.position + Vector3.up * 0.6f : nyx, b = beak + Vector3.down * 0.3f; cvLeaf.position = Vector3.Lerp(a, b, u) + Vector3.up * 1.6f * Mathf.Sin(u * Mathf.PI); cvLeaf.rotation = Quaternion.Euler(20f, t * 60f, 10f); if (t > 24f) cvLeaf.gameObject.SetActive(false); } if (Beat(6, 24f, t, dt)) { fx.Play("Snap", 0.6f); fx.Play("Pop", 0.4f); } if (t > 25f && dt > 0f && Mathf.Repeat(t, 0.12f) < dt && head != null) for (int s = -1; s < 2; s += 2) fx.Mote(head.position + heron.right * s * 0.4f, new Vector3(s * 1.4f, 1.5f, 1f), new Color(0.6f, 0.9f, 1f), 0.4f, 0.9f); }
                Line(2, 14.6f, "Flex", "He's just... hungry."); Line(3, 17.4f, "Nyx", "Orange? Would you...?"); Line(4, 22.8f, "Nyx", "Half his sandwich. That's a big deal, you know."); Line(5, 27f, "Flex", "Is he crying?"); Line(6, 29.4f, "Nyx", "He's never had a sandwich.");
                if (t < 2.9f) Shot(CV(h0.x * 0f + cvArchX * 0.4f, 6.5f, 2f - 0.8f * t), beak, 40f); else if (t < 5.2f) Shot(CV(cvArchX * 0.4f + 3f, 6f, 8f), h0 + Vector3.up, 52f); else if (t < 8.3f) Shot(CV(9f, 5f, -4f), Vector3.Lerp(purple.root.position, nyx, S(6.4f, 7.6f, t)), 46f); else if (t < 13.5f) Shot(CV(4.4f - 0.2f * (t - 8.3f), nyx.y - CoveO.y + 2.0f, 6.4f - (8.1f < t ? 0f : 0f)), nyx + Vector3.up * 0.4f, 46f); else if (t < 24.5f) Shot(CV(-1.6f + 0.06f * (t - 13.5f), 11.4f, -1.5f), CV(-1.6f, 11.6f, 13f), 48f); else Shot(CV(-1.2f, 12.8f, 4.2f - 0.1f * (t - 24.5f)), CV(0f, 13.0f, 15f), 44f); filmFlash = t > 13.1f && t < 13.9f ? 1f - Mathf.Abs(t - 13.5f) / 0.4f : S(Long - 0.7f, Long - 0.05f, t);
            } }; film.step(0f, 0f);
        }
        Vector3 p5;
        /// <summary>The way home (part 6, RealmHomeward.cs).</summary>
        void AfterHeron() { heron.localScale = Vector3.one; EnterRiverAt(RdCove + 40f, false); }
    }
}
