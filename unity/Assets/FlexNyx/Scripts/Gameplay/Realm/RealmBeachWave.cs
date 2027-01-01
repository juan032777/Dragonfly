using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2: the sea pulls back (the film at the flag), and the flight inside the curl of the giant wave at the very end of the level. What comes at them in there is in RealmWaveRide.cs.
    /// The flight goes along +x in its own place far behind the beach; the joystick moves them left, right, up and down in the tunnel, forward goes by itself.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Seconds at the flag before the sea goes. </summary>
        const float WaveAfter = 5f;
        /// <summary>Flying: forward, sideways, up and down (metres per second), how quickly it answers.</summary>
        const float WaveSpeed = 21f, WaveSide = 12f, WaveUp = 9.5f, WaveAnswer = 60f;

        // ----------------------------------------------------------------

        enum Wave_ { No, Film, Door, Fly, End } Wave_ waveS; float waveT, waveX, waveSound, seaDown, frontZ; Vector2 waveP, waveV; Transform seaView, waveFront, waveRoot; Material waveMat, frontMat, rockMat, mushOn, mushOff; readonly Transform[] tubes = new Transform[8], fish = new Transform[9];
        /// <summary>Its own place: x = along the wave, y = above the sea, z = into the wall (minus = towards the beach).</summary>
        static Vector3 WP(float x, float y, float z) => BeachRoute.O + new Vector3(-240f + x, y, 3000f + z); static readonly Vector3 RunFrom = BeachRoute.InCastle(0f, 15.2f, BeachRoute.Floor3), RunEnd = new Vector3(BeachRoute.CastleX + 17.5f + BeachRoute.RunLong, BeachRoute.CastleY + BeachRoute.Floor3, BeachRoute.CastleZ);

        void BuildWave()
        {
            Material M(string shader, string picture) { var m = new Material(Resources.Load<Shader>("Realm/" + shader)); m.SetTexture("_BaseMap", Raw(picture, 64, 2, TextureFormat.RGBA32)); return m; }
            waveMat = M("RealmWave", "WavePalette"); waveMat.SetFloat("_Lift", 0.10f); waveMat.SetFloat("_Shine", 0.35f); waveMat.SetVector("_Axis", new Vector4(BeachRoute.O.y + 6.8f, WP(0f, 0f, 0f).z, 1f, 0f)); frontMat = new Material(waveMat); frontMat.SetVector("_Axis", new Vector4(BeachRoute.O.y, 0f, 1.2f, 1f / 53f)); rockMat = M("RealmSuit", "WavePalette"); rockMat.SetFloat("_Shine", 0.12f); mushOn = M("RealmSuit", "MushPalette"); mushOff = M("RealmSuit", "MushOffPalette"); mushOff.SetFloat("_Shine", 0.1f);
            waveFront = PutB("WaveFront", Vector3.zero, 0f, 1f, frontMat); waveFront.gameObject.SetActive(false); var r = new System.Random(3); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); for (int i = 0; i < fish.Length; i++) { Vector3 p = new Vector3(R(9f, 20f), 0f, R(436f, 449f)); p.y = BeachRoute.Ground(p.x, p.z) + 0.2f; fish[i] = PutB("WaveFish", p, R(0f, 360f), R(1.1f, 1.8f), rockMat); fish[i].gameObject.SetActive(false); }
            // The tunnel, a sheet of sea, the beach far off on the open side, and the cliff.
            waveRoot = new GameObject("Inside the wave").transform; waveRoot.SetParent(beachRoot.transform, false); Transform W_(string n, Vector3 at, float yaw = 0f, float size = 1f, Material m = null) { var t = Spawn(n, at, Quaternion.Euler(0f, yaw, 0f), size, m).transform; t.SetParent(waveRoot, true); return t; }
            for (int i = 0; i < tubes.Length; i++) tubes[i] = W_("WaveTube", WP(0f, 0f, 0f), 0f, 1f, waveMat);
            { var m = new Mesh { name = "Sea by the wave" }; var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= 6; j++) for (int i = 0; i <= 10; i++) { v.Add(new Vector3(-300f + i * 200f, 0f, -330f + j * 60f)); uv.Add(new Vector2(j == 0 ? 0f : -7f, 0f)); } for (int j = 0; j < 6; j++) for (int i = 0; i < 10; i++) { int a = j * 11 + i; t.Add(a); t.Add(a + 11); t.Add(a + 12); t.Add(a); t.Add(a + 12); t.Add(a + 1); } m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Sea by the wave", m, seaMat); p.SetParent(waveRoot, false); p.position = WP(0f, -0.35f, 0f); }
            {
                float[] zs = { -150f, -168f, -185f, -205f, -235f, -280f, -340f }, ys = { -1.5f, 1.4f, 2.6f, 9f, 24f, 34f, 46f }; var s = new Soup(); Vector3 P(int i, int j) => new Vector3(-320f + i * 26f, ys[j] + (j > 2 ? 7f * Mathf.Sin(i * 0.9f + j) + 4f * Mathf.Sin(i * 2.3f) : 0.3f * Mathf.Sin(i * 1.7f)), zs[j] + 7f * Mathf.Sin(i * 0.7f)); for (int j = 0; j + 1 < zs.Length; j++) for (int i = 0; i < 80; i++) { int c = j < 2 ? r.Next(3) == 0 ? cSand2 : cWhite : r.Next(2) == 0 ? cGrass : cMoss2; Vector3 a = P(i, j), b = P(i + 1, j), d = P(i, j + 1), e = P(i + 1, j + 1); s.Tri(a, d, b, c, 1.9f + 0.6f * (float)r.NextDouble()); s.Tri(b, d, e, c, 1.9f + 0.6f * (float)r.NextDouble()); s.Tri(a, b, d, c, 1.9f); s.Tri(b, e, d, c, 1.9f); } var p = Piece("Beach far away", s.Bake("Beach far away"), still); p.SetParent(waveRoot, false); p.position = WP(0f, 0f, 0f);
            }
            BuildRide(); BuildPod((x0, x1, way, n) => { n = Mathf.Max(2, n / 5); for (int i = 0; i < n; i++) { float x = Mathf.Lerp(x0, x1, i / (n - 1f)); Vector2 q = way(x); AddGlint(WP(x, q.x, q.y)); } });
            waveRoot.gameObject.SetActive(false);
        }
        void ResetWave()
        {
            if (waveRoot == null) return; waveS = Wave_.No; seaDown = 0f; seaView.position = BeachRoute.O; waveFront.gameObject.SetActive(false); waveRoot.gameObject.SetActive(false); foreach (var f in fish) f.gameObject.SetActive(false); shore.runOpen = false; filmFlash = 0f; nyxView.localScale = Vector3.one; spinT = 9f; ClearRide(); ResetPod(); waveHalf = dusk = false;
        }
        void PlaceFront(float z, float high) { frontZ = z; waveFront.gameObject.SetActive(true); waveFront.position = BP(new Vector3(46f, -0.6f, z)); waveFront.localScale = new Vector3(2.05f, 2.05f * high, 2.05f); }
        void PlaceSea(float down) { seaDown = down; seaView.position = BeachRoute.O + Vector3.down * down; }

        // ---------------------------------------------------------------- "Why is the water leaving?"

        void FilmWave()
        {
            waveS = Wave_.Film; bool seen = (save.beach & BeachWaved) != 0, a_ = false, b_ = false, c_ = false; save.beach |= BeachWaved; const float Long = 8.2f; Hush(); fx.StopMusic(0.7f); DropLoad(); glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); Vector3 f = BP(BeachRoute.InCastle(1.30f, 16.1f, BeachRoute.Floor3)), n = f + new Vector3(2.5f, 2.2f, 0.3f);
            film = new Film { time = Long, fast = seen, end = () => { shadow.gameObject.SetActive(true); foreach (var q in fish) q.gameObject.SetActive(false); StartCellar(); }, step = (t, dt) =>
            {
                walk.Position = f; bodyYaw = t < 6.3f ? 4f : Mathf.Lerp(4f, 90f, (t - 6.3f) * 2.4f); SyncFlex(); flexRig?.SetVisible(true); flexRig?.Play("Idle", 0.2f); nyxView.SetPositionAndRotation((t < 5.3f ? n : f + new Vector3(0.9f, 3.0f, -1.3f)) + Vector3.up * 0.14f * Mathf.Sin(t * 2.2f), Quaternion.Euler(0f, 4f, 0f)); nyxRig?.Play("Hover", 0.2f);
                PlaceSea(6.5f * S(0.5f, 3.6f, t)); if (dt > 0f && !a_ && t > 0.4f) { a_ = true; fx.Play("Surf", 1f); Say("Flex", "Nyx? Why is the water leaving?"); } if (dt > 0f && !b_ && t > 5.3f) { b_ = true; Say("Nyx", "Run."); fx.Play("Thunder", 0.8f); } if (t > 3.5f) PlaceFront(Mathf.Lerp(1080f, 640f, (t - 3.5f) / (Long - 3.5f)), Mathf.Lerp(0.22f, 0.95f, S(3.5f, 7f, t)));
                for (int i = 0; i < fish.Length; i++) { fish[i].gameObject.SetActive(t > 1.5f); float hop = Mathf.Abs(Mathf.Sin(t * 7f + i * 1.7f)); Vector3 p = fish[i].position; p.y = BeachRoute.O.y + BeachRoute.Ground(p.x - BeachRoute.O.x, p.z - BeachRoute.O.z) + 0.15f + 0.55f * hop; fish[i].position = p; fish[i].rotation = Quaternion.Euler(80f * Mathf.Sin(t * 9f + i), i * 47f + 20f * Mathf.Sin(t * 5f + i), 24f * Mathf.Sin(t * 14f + i * 2f)); } if (dt > 0f && !c_ && t > 2.1f) { c_ = true; fx.Play("Pop", 0.5f, 0.2f); }
                if (t < 1.8f) Shot(f + new Vector3(-2.6f, 3.0f, -5.2f), f + new Vector3(0.4f, -2.5f, 30f), 50f); else if (t < 3.5f) { float k = S(1.8f, 3.5f, t); Shot(BP(new Vector3(Mathf.Lerp(8f, 11f, k), 3.4f, 429f)), BP(new Vector3(15f, -2.6f, 443f)), 46f); } else if (t < 5.3f) Shot(f + new Vector3(0f, 3.4f, 1.4f), BP(new Vector3(20f, 20f, 800f)), Mathf.Lerp(44f, 26f, S(3.5f, 5.2f, t))); else if (t < 6.9f) Shot(f + new Vector3(0.6f, 2.9f, 5.4f), f + new Vector3(0.45f, 2.1f, 0f), 42f);
                else { Vector3 s = BP(RunFrom), eye = s + new Vector3(-6.0f, 2.8f, 0f); Shot(Vector3.Lerp(f + new Vector3(-5f, 4.5f, -4f), eye, S(6.9f, Long, t)), Vector3.Lerp(BP(new Vector3(40f, 34f, 600f)), s + new Vector3(12f, 1.6f, 0f), S(6.9f, Long - 0.1f, t)), Mathf.Lerp(50f, Fov - (cam.aspect < 1f ? 14f : 0f), S(6.9f, Long, t))); }
            } }; film.step(0f, 0f);
        }

        void StepWave(float dt, bool foot) { if (waveS == Wave_.Door) StepCellar(dt, foot); }

        // ---------------------------------------------------------------- inside the curl

        /// <summary>half: from the save point in the middle, with the dolphins beside her.</summary>
        void StartFlight(bool half)
        {
            if (shaftRoot != null) LeaveShaft(); glowLook = 0; LevelLooks.Wear(""); dusk = true; BeachSky(); ResetPod(); waveHalf = half; waveS = Wave_.Fly; waveT = 0f; waveX = half ? WaveMid : 0f; waveP = half ? PodLine(WaveMid) : new Vector2(5.4f, -0.5f); waveV = Vector2.zero; spinT = 9f; foreach (var s in greys.shots) s.on = false; waveFront.gameObject.SetActive(false); PlaceSea(0f); waveRoot.gameObject.SetActive(true); toldBits &= ~(1L << 55 | 1L << 56 | 1L << 57 | 1L << 58 | 1L << 59); if (half) waveTold |= 1 << 3;
            save.beach |= GloomOut | WaveBit; ReadyRide(); foreach (var q in bits) if (q.at.z > BeachRoute.O.z + 2000f && q.at.z < BeachRoute.O.z + 4000f && q.at.x > WP(waveX, 0f, 0f).x) q.got = false;
            flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(WP(waveX, waveP.x, waveP.y), 90f); flyLook = 0f; camPos = sim.Position + new Vector3(-9f, 2.6f, 0f); Set(Mode.Fly); point = new Point_ { at = sim.Position, yaw = 90f, fly = true }; checkpoint = point.at; Calm(false); calmT = 2.5f; shadow.gameObject.SetActive(false); if (!JarOn) fx.PlayMusic("HollowEscape", 0.6f); if (!half) { Big("Inside the wave"); SpinTalk(); } if (hearts < maxHearts && Difficulty.Level < 2) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; }
        }

        /// <summary>The flight itself: forward by itself, the joystick moves her inside the tunnel. False when she flies the usual way.</summary>
        bool WaveMoves(float dt)
        {
            if (ceFly) return CfMoves(dt); if (riverOn) return RiverMoves(dt); if (shaftOn) return ShaftMoves(dt); if (waveS != Wave_.Fly) return false; waveT += dt; if (calmT > 0f) calmT -= dt; Vector2 st = input.Steer; bool spun = StepSpin(dt, st.x, input.MainPressed); float fast = Golden ? 1.15f : 1f;
            waveX += WaveSpeed * fast * dt; Vector2 want = new Vector2(st.y * WaveUp, -st.x * WaveSide); waveV = Vector2.MoveTowards(waveV, want, WaveAnswer * dt); if (downT > 0f) { downT -= dt; waveV.x = -FallFast; } waveP += waveV * dt; waveP.y -= SpinPush * dt;
            // The room there is: round on the wall's side, open towards the beach.
            waveP.x = Mathf.Clamp(waveP.x, 1.7f, 10.6f); waveP.y = Mathf.Clamp(waveP.y, -8.2f, 5.6f); Vector2 mid = new Vector2(6.6f, 0f), o = waveP - mid; float room = o.y > 0f || o.x > 0f ? 5.0f : 8.4f; if (o.y > 0f && o.magnitude > room) waveP = mid + o.normalized * room; if (o.x > 0f && o.y <= 0f) waveP.x = Mathf.Min(waveP.x, 6.6f + 5.0f * Mathf.Sqrt(Mathf.Max(0f, 1f - o.y * o.y / 90f))); waveP.x = Mathf.Min(waveP.x, UnderLip(waveP.y, 4.2f));
            Vector2 spot = WaveSpot(dt), slope = OverCrest ? (Crest(waveX + 1f) - Crest(waveX - 1f)) * 0.5f * WaveSpeed * crestIn : Vector2.zero; sim.Position = WP(waveX, spot.x, spot.y); sim.Yaw = 90f - (waveV.y + slope.y) * 1.5f; sim.Pitch = Mathf.Clamp(waveV.x * 1.9f + slope.x * 2.2f, -52f, 52f); sim.Bank = Mathf.Clamp((waveV.y + slope.y) * 2.6f, -50f, 50f); sim.Speed = WaveSpeed; Vector3 me = sim.Position; nyxView.SetPositionAndRotation(me, Quaternion.Euler(-sim.Pitch, sim.Yaw, sim.Bank + SpinAngle)); nyxRig?.Play(Mathf.Abs(sim.Pitch) > 8f || Spinning ? "Fly" : "Glide", 0.2f, Spinning ? 2f : 1.2f); rider?.Play("Ride", 0.12f);
            if (Spinning) { safeT = Mathf.Max(safeT, 0.05f); fx.Mote(me + Random.insideUnitSphere * 1.6f, Vector3.left * 5f, spun ? Color.white : Gold, 0.4f, 0.5f); }
            StepTunnel(dt, me); if (waveS != Wave_.Fly) return true; StepPod(dt, me);
            // The view: behind them, a little calmer than they are.
            Vector3 eye = WP(waveX - 8.6f, Mathf.Lerp(5.4f, waveP.x, 0.78f) + 2.0f, Mathf.Lerp(-0.6f, waveP.y, 0.88f)), look = WP(waveX + 13f, Mathf.Lerp(5.2f, waveP.x, 0.72f) + 0.5f, Mathf.Lerp(-0.4f, waveP.y, 0.82f)); if (waveX > CrestAt && waveX < CrestAt + CrestLong + 12f) { float e_ = S(CrestAt, CrestAt + 16f, waveX) * (1f - S(CrestAt + CrestLong - 6f, CrestAt + CrestLong + 12f, waveX)), high = S(12f, 20f, spot.x); Vector2 c_ = Crest(waveX - 8f) + crestOff * 0.8f, d_ = Crest(waveX + 11f) + crestOff * 0.7f; eye = Vector3.Lerp(eye, WP(waveX - 10f, Mathf.Lerp(c_.x, spot.x, 0.4f) + 2.8f, Mathf.Lerp(c_.y, spot.y, 0.7f) + 3f * high), e_); look = Vector3.Lerp(look, WP(waveX + 13f, Mathf.Lerp(d_.x, spot.x, 0.6f) - 1.2f * high, Mathf.Lerp(d_.y, spot.y, 0.6f) - 5.5f * high), e_); } if (!OverCrest) eye.y = Mathf.Min(eye.y, BeachRoute.O.y + UnderLip(eye.z - WP(0f, 0f, 0f).z, 3f)); eye.y = Mathf.Max(eye.y, BeachRoute.O.y + 1.2f); camPos = new Vector3(eye.x, Mathf.Lerp(camPos.y, eye.y, 1f - Mathf.Exp(-8f * dt)), Mathf.Lerp(camPos.z, eye.z, 1f - Mathf.Exp(-8f * dt))); camYaw = 90f; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 4f, 4f * dt);
            cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(0f, Mathf.Sin(Time.time * 53f), Mathf.Sin(Time.time * 61f)) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos)); return true;
        }
        /// <summary>The foam of the lip hangs over the open side: how high she and the camera may be there (z = side), from this far out on.</summary>
        static float UnderLip(float z, float from) => z > -from ? 99f : Mathf.Lerp(9.5f, 4.7f, Mathf.InverseLerp(-from, -from - 2f, z));
        void StepTunnel(float dt, Vector3 me)
        {
            float T = Time.time; int first = Mathf.FloorToInt((waveX - 14f) / 24f); for (int i = 0; i < tubes.Length; i++) { int n = first + ((i - first) % tubes.Length + tubes.Length) % tubes.Length; tubes[i].position = WP(n * 24f, 0.10f * Mathf.Sin(T * 1.3f), 0f); }
            waveSound -= dt; if (waveSound <= 0f) { waveSound = 1.1f; fx.Play("Surf", 0.75f, 0.1f); } if (Mathf.Repeat(waveT, 0.05f) < dt) { fx.Mote(WP(waveX + Random.Range(16f, 34f), Random.Range(1f, 11f), Random.Range(-9f, 3f)), new Vector3(-9f, -1.5f, -1f), new Color(0.86f, 1f, 1f) * 0.8f, 0.32f, 1.4f); fx.Mote(WP(waveX + Random.Range(6f, 40f), 9f, -7.5f + Random.Range(-1f, 0.6f)), new Vector3(0f, -6f, -1f), Color.white, 0.4f, 1.1f); }
            if (waveX > 150f && !waveHalf && TellOnce(56)) { tip = "SPIN, or flick twice"; tipT = 4.5f; }
            StepRideFalls(dt, me); if (waveS != Wave_.Fly || inBlack != null) return; StepSharks(dt, me); if (waveS != Wave_.Fly || inBlack != null) return;
            if (waveX > RideEnd - 62f && TellOnce(55)) Say("Nyx", "There's the sun! Up!"); if (waveX > RideEnd) FilmSunset();
        }

    }
}
