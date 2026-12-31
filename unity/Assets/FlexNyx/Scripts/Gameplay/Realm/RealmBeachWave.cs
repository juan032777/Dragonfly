using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, build parts 5 and 6: the sea pulls back, he runs along the castle wall, Nyx catches him with the biggest Sling, they fly inside the curl of the wave, learn the Spin (RealmSpin.cs),
    /// and go through a hole in the cliff. Then the split: rocks come down between them, he touches a mushroom. Lantern 3.
    /// The flight goes along +x in its own place far behind the beach; the joystick moves them left, right, up and down in the tunnel, forward goes by itself.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Seconds at the flag before the sea goes. If he stands still on the wall this long, or takes longer than the second number, he runs by himself.</summary>
        const float WaveAfter = 5f, RunIdle = 1.6f, RunMost = 9f;
        /// <summary>Flying: forward, sideways, up and down (metres per second), how quickly it answers.</summary>
        const float WaveSpeed = 21f, WaveSide = 12f, WaveUp = 9.5f, WaveAnswer = 60f;
        /// <summary>Along the way (metres): the seaweed, the three bursts, where the tunnel starts to close, the hole in the cliff (a multiple of 24 plus 24).</summary>
        const float WeedAt = 92f, MouthAt = 864f, HoleAt = 888f; static readonly float[] BurstAt = { 190f, 285f, 752f };
        /// <summary>Where each burst comes up: height and side (minus = the open side, right). There is always a gap to steer through.</summary>
        static readonly float[][] Bursts = { new[] { 2.6f, 4f, 6.2f, 4.2f, 2.6f, 0.6f, 6.2f, 0.6f, 9.4f, 1.4f }, new[] { 2.6f, -6.6f, 6.2f, -6.6f, 2.6f, -3.2f, 6.2f, -3.2f, 9.3f, -3f }, new[] { 2.6f, 4f, 6.4f, 4.6f, 9.8f, 1f, 9.4f, -4f, 6.2f, -7f, 2.6f, -6.4f, 2.0f, -1.4f } };
        /// <summary>Metres ahead: the shimmer, and when it shoots up. How near it hits, and how near the Spin breaks it.</summary>
        const float BurstWarn = 52f, BurstUp = 31f, BurstHits = 1.75f, SpinHits = 3.1f;

        // ----------------------------------------------------------------

        enum Wave_ { No, Film, Door, Run, Fly, End } Wave_ waveS; float waveT, waveIdle, waveX, waveSound, seaDown, frontZ, weedT, splitX; Vector2 waveP, waveV; Transform seaView, waveFront, waveRoot, weed, mouthPiece, splitMush, splitLight; Material waveMat, frontMat, rockMat, mushOn, mushOff; Renderer splitGlow; readonly Transform[] tubes = new Transform[8], fish = new Transform[9], splitRocks = new Transform[9]; readonly Vector3[] rockTo = new Vector3[9]; GameObject splitRoot; Sling waveSling;
        class Burst_ { public float x, y, z, t = -1f; public int group; public bool gone; public Transform view; public Renderer glow; public Mark mark; } readonly List<Burst_> bursts = new List<Burst_>(); readonly List<Material> mushRs = new List<Material>();
        /// <summary>Its own place: x = along the wave, y = above the sea, z = into the wall (minus = towards the beach).</summary>
        static Vector3 WP(float x, float y, float z) => BeachRoute.O + new Vector3(-240f + x, y, 3000f + z); static Vector3 CP(float x, float y, float z) => BeachRoute.O + new Vector3(x, y, 4300f + z); static readonly Vector3 RunFrom = BeachRoute.InCastle(0f, 15.2f, BeachRoute.Floor3), RunEnd = new Vector3(BeachRoute.CastleX + 17.5f + BeachRoute.RunLong, BeachRoute.CastleY + BeachRoute.Floor3, BeachRoute.CastleZ);

        void BuildWave()
        {
            Material M(string shader, string picture) { var m = new Material(Resources.Load<Shader>("Realm/" + shader)); m.SetTexture("_BaseMap", Raw(picture, 64, 2, TextureFormat.RGBA32)); return m; }
            waveMat = M("RealmWave", "WavePalette"); waveMat.SetFloat("_Lift", 0.10f); waveMat.SetFloat("_Shine", 0.35f); waveMat.SetVector("_Axis", new Vector4(BeachRoute.O.y + 6.8f, WP(0f, 0f, 0f).z, 1f, 0f)); frontMat = new Material(waveMat); frontMat.SetVector("_Axis", new Vector4(BeachRoute.O.y, 0f, 1.2f, 1f / 53f)); rockMat = M("RealmSuit", "WavePalette"); rockMat.SetFloat("_Shine", 0.12f); mushOn = M("RealmSuit", "MushPalette"); mushOff = M("RealmSuit", "MushOffPalette"); mushOff.SetFloat("_Shine", 0.1f);
            waveFront = PutB("WaveFront", Vector3.zero, 0f, 1f, frontMat); waveFront.gameObject.SetActive(false); var r = new System.Random(3); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); for (int i = 0; i < fish.Length; i++) { Vector3 p = new Vector3(R(9f, 20f), 0f, R(436f, 449f)); p.y = BeachRoute.Ground(p.x, p.z) + 0.2f; fish[i] = PutB("WaveFish", p, R(0f, 360f), R(1.1f, 1.8f), rockMat); fish[i].gameObject.SetActive(false); }
            // The tunnel, a sheet of sea, the beach far off on the open side, and the cliff.
            waveRoot = new GameObject("Inside the wave").transform; waveRoot.SetParent(beachRoot.transform, false); Transform W_(string n, Vector3 at, float yaw = 0f, float size = 1f, Material m = null) { var t = Spawn(n, at, Quaternion.Euler(0f, yaw, 0f), size, m).transform; t.SetParent(waveRoot, true); return t; }
            for (int i = 0; i < tubes.Length; i++) tubes[i] = W_("WaveTube", WP(0f, 0f, 0f), 0f, 1f, waveMat); mouthPiece = W_("WaveMouth", WP(MouthAt, 0f, 0f), 0f, 1f, waveMat); W_("SeaCliff", WP(HoleAt - 0.5f, 2.7f, 0f), 0f, 1f, rockMat); weed = W_("WaveWeed", WP(WeedAt, 0f, 0f), 0f, 1f, rockMat);
            { var m = new Mesh { name = "Sea by the wave" }; var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= 6; j++) for (int i = 0; i <= 8; i++) { v.Add(new Vector3(-300f + i * 200f, 0f, -330f + j * 60f)); uv.Add(new Vector2(j == 0 ? 0f : -7f, 0f)); } for (int j = 0; j < 6; j++) for (int i = 0; i < 8; i++) { int a = j * 9 + i; t.Add(a); t.Add(a + 9); t.Add(a + 10); t.Add(a); t.Add(a + 10); t.Add(a + 1); } m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); var p = Piece("Sea by the wave", m, seaMat); p.SetParent(waveRoot, false); p.position = WP(0f, -0.35f, 0f); }
            {
                float[] zs = { -150f, -168f, -185f, -205f, -235f, -280f, -340f }, ys = { -1.5f, 1.4f, 2.6f, 9f, 24f, 34f, 46f }; var s = new Soup(); Vector3 P(int i, int j) => new Vector3(-320f + i * 26f, ys[j] + (j > 2 ? 7f * Mathf.Sin(i * 0.9f + j) + 4f * Mathf.Sin(i * 2.3f) : 0.3f * Mathf.Sin(i * 1.7f)), zs[j] + 7f * Mathf.Sin(i * 0.7f)); for (int j = 0; j + 1 < zs.Length; j++) for (int i = 0; i < 64; i++) { int c = j < 2 ? r.Next(3) == 0 ? cSand2 : cWhite : r.Next(2) == 0 ? cGrass : cMoss2; Vector3 a = P(i, j), b = P(i + 1, j), d = P(i, j + 1), e = P(i + 1, j + 1); s.Tri(a, d, b, c, 1.9f + 0.6f * (float)r.NextDouble()); s.Tri(b, d, e, c, 1.9f + 0.6f * (float)r.NextDouble()); s.Tri(a, b, d, c, 1.9f); s.Tri(b, e, d, c, 1.9f); } var p = Piece("Beach far away", s.Bake("Beach far away"), still); p.SetParent(waveRoot, false); p.position = WP(0f, 0f, 0f);
            }
            for (int g = 0; g < Bursts.Length; g++) for (int i = 0; i + 1 < Bursts[g].Length; i += 2) { var b = new Burst_ { x = BurstAt[g] + 1.2f * (i % 4), y = Bursts[g][i], z = Bursts[g][i + 1], group = g }; b.view = W_(i % 4 == 0 ? "WaveWood" : "WaveFoam", WP(b.x, -8f, b.z), 70f + 40f * i, i % 4 == 0 ? 1.05f : 1.5f, rockMat); if (i % 4 != 0) { var w = W_("WaveWood", b.view.position + Vector3.up * 0.3f, 20f * i, 0.8f, rockMat); w.SetParent(b.view, true); } b.glow = fx.Glow(waveRoot, Color.black, 4.6f); b.glow.enabled = false; bursts.Add(b); }
            void Row(float x0, float x1, Vector2 a, Vector2 b, int n) { bool gold = n > 10; n = n > 10 ? 4 : n > 6 ? 3 : 2; for (int i = 0; i < n; i++) { float u = i / (n - 1f), k = u * u * (3f - 2f * u); AddGlint(WP(Mathf.Lerp(x0, x1, u), Mathf.Lerp(a.x, b.x, k), Mathf.Lerp(a.y, b.y, k)), gold && i == n - 1); } } Row(36f, 76f, new Vector2(5f, 0f), new Vector2(5f, 3f), 8); Row(112f, 150f, new Vector2(5f, 3f), new Vector2(7f, -1f), 7); Row(158f, 206f, new Vector2(6f, -2f), new Vector2(5f, -5f), 8); Row(222f, 262f, new Vector2(4f, -5f), new Vector2(8f, 0f), 7); Row(264f, 302f, new Vector2(7f, 2f), new Vector2(5f, 3.4f), 7); Row(706f, 730f, new Vector2(5.2f, -5f), new Vector2(6f, -1.2f), 5); Row(736f, 768f, new Vector2(6f, -1.2f), new Vector2(6f, -1.2f), 6); Row(782f, 822f, new Vector2(6f, -1f), new Vector2(7f, 1.5f), 7); Row(828f, 858f, new Vector2(6.6f, 1f), new Vector2(4.5f, 0f), 6); BuildPod((x0, x1, way, n) => { n = Mathf.Max(2, n / 3); for (int i = 0; i < n; i++) { float x = Mathf.Lerp(x0, x1, i / (n - 1f)); Vector2 q = way(x); AddGlint(WP(x, q.x, q.y)); } });
            waveRoot.gameObject.SetActive(false); BuildSplit(R);
            waveSling = new Sling { at = BP(RunEnd + new Vector3(3.7f, 1.7f, 0f)), home = BP(RunFrom), spots = new[] { new SlingSpot { at = BP(RunEnd + new Vector3(31f, -4f, 0f)), r = 2.5f } }, ready = () => waveS == Wave_.Run, landed = s => { walk.Position = slingTo; FilmSwing(); } }; slings.Add(waveSling);
        }
        void ResetWave()
        {
            if (waveRoot == null) return; waveS = Wave_.No; seaDown = 0f; seaView.position = BeachRoute.O; waveFront.gameObject.SetActive(false); waveRoot.gameObject.SetActive(false); splitRoot.SetActive(false); foreach (var f in fish) f.gameObject.SetActive(false); shore.runOpen = false; filmFlash = 0f; nyxView.localScale = Vector3.one; spinT = 9f; ClearBursts(); ResetPod(); waveHalf = false;
        }
        void ClearBursts() { foreach (var b in bursts) { if (b.mark != null) marks.Remove(b.mark); b.mark = null; b.t = -1f; b.gone = false; b.view.gameObject.SetActive(false); b.glow.enabled = false; } }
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

        // ---------------------------------------------------------------- along the wall

        void StartRun() { waveS = Wave_.Run; waveT = waveIdle = waveSound = 0f; shore.runOpen = true; PlaceSea(6.5f); PlaceFront(560f, 1f); StandAt(BP(RunFrom), 90f); Big("Run!"); fx.PlayMusic("HollowEscape", 0.2f); fx.Play("LevelStart", 0.7f); safeT = 0.05f; tip = "Run, and jump to Nyx!"; tipT = 4f; }
        /// <summary>Standing still is no way to end a level: after a moment he runs by himself.</summary>
        Vector2 WaveSteer(Vector2 s)
        {
            if (waveS != Wave_.Run) return s; if (s.magnitude > 0.3f) waveIdle = 0f; else waveIdle += Time.deltaTime; if (waveIdle < RunIdle && waveT < RunMost) return s; Vector3 l = BeachMe, to = l.x < BeachRoute.CastleX + 17f ? new Vector3(BeachRoute.CastleX + 19f, 0f, BeachRoute.CastleZ) : RunEnd + Vector3.right * 6f; to -= l; camYaw = Mathf.MoveTowardsAngle(camYaw, 90f, 120f * Time.deltaTime); Vector3 d = Quaternion.Euler(0f, -camYaw, 0f) * new Vector3(to.x, 0f, to.z).normalized; return new Vector2(d.x, d.z);
        }
        void StepWave(float dt, Vector3 l, bool foot)
        {
            if (waveS == Wave_.Door) { StepCellar(dt, foot); return; } if (waveS != Wave_.Run) return; waveT += dt; safeT = Mathf.Max(safeT, 0.05f); frontZ = Mathf.MoveTowards(frontZ, Mathf.Lerp(470f, 414f, Mathf.InverseLerp(BeachRoute.CastleX + 16f, RunEnd.x, l.x)), 26f * dt); PlaceFront(frontZ, 1f); shake = Mathf.Max(shake, 0.10f + 0.25f * Mathf.InverseLerp(520f, 414f, frontZ)); waveSound -= dt; if (waveSound <= 0f) { waveSound = 0.9f; fx.Play("Surf", 0.9f, 0.1f); if (Random.value < 0.4f) fx.Play("Boom", 0.35f, 0.2f); }
            if (Mathf.Repeat(waveT, 0.05f) < dt) fx.Mote(Me + new Vector3(Random.Range(-4f, 22f), Random.Range(6f, 14f), Random.Range(4f, 14f)), new Vector3(0f, -4f, -7f), new Color(0.85f, 0.97f, 1f), 0.5f, 1.3f); if (foot && walk.OnGround && !Slinging && lookWait <= 0f && l.x > BeachRoute.CastleX + 14f) camYaw = Mathf.MoveTowardsAngle(camYaw, 90f, 70f * dt);
        }

        /// <summary>She has flung him up and dives in under him: he lands on her back, the wave closes over them.</summary>
        void FilmSwing()
        {
            Vector3 a = walk.Position, low = a + new Vector3(9f, -5.5f, 2f), c = a + new Vector3(34f, -9f, 17f), her = nyxView.position; bool on = false; const float Long = 2.7f; waveS = Wave_.Film; glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); fx.Play("SlowMo", 0.7f); Vector3 eye0 = camPos;
            film = new Film { time = Long, end = () => { filmFlash = 0f; StartFlight(false); }, step = (t, dt) =>
            {
                float u = Mathf.Clamp01(t / 0.85f), k = Mathf.Clamp01((t - 0.85f) / 1.85f); PlaceFront(Mathf.Lerp(414f, 392f, S(0f, Long, t)), 1f); Vector3 see;
                if (u < 1f) { Vector3 p = Vector3.Lerp(a, low, u) + Vector3.up * 2.6f * Mathf.Sin(u * Mathf.PI); see = p; flexView.gameObject.SetActive(true); flexView.SetPositionAndRotation(p, Quaternion.Euler(16f * u, 90f, 0f)); walk.Position = p; flexRig?.SetVisible(true); flexRig?.Play("Fall", 0.2f); Vector3 n = Vector3.Lerp(her, low - Vector3.up * 1.1f, S(0f, 1f, u)) + Vector3.back * 3f * Mathf.Sin(u * Mathf.PI); nyxView.SetPositionAndRotation(n, Quaternion.Euler(18f * (1f - u), 90f, 0f)); nyxRig?.Play("Fly", 0.15f, 1.7f); }
                else { if (!on && dt > 0f) { on = true; fx.Play("Flap", 1f); fx.Play("Star", 0.9f); fx.Burst(low, Gold, 60, 6f, 0.4f, 1f); nyxRig?.Face("Happy", 2f); Say("Nyx", "Hold on!"); } see = Vector3.Lerp(low, c, k * k * 0.4f + k * 0.6f) + Vector3.down * 2.5f * Mathf.Sin(k * Mathf.PI); PoseRide(see, Mathf.Lerp(90f, 62f, S(0f, 0.6f, k)) + 28f * S(0.6f, 1f, k), Mathf.Lerp(-14f, 8f, k), 22f * Mathf.Sin(k * Mathf.PI), "Fly", 1.6f); }
                Shot(Vector3.Lerp(eye0, see + new Vector3(-7.5f, 1.6f, -6.5f), S(0f, 1.1f, t)), see + new Vector3(2.5f, 2.2f, 3f), 54f); if (dt > 0f && Mathf.Repeat(t, 0.04f) < dt) fx.Mote(see + new Vector3(Random.Range(-3f, 14f), Random.Range(0f, 8f), Random.Range(-4f, 6f)), new Vector3(-6f, -3f, -4f), Color.white, 0.6f, 0.9f); filmFlash = S(2.0f, 2.6f, t); if (dt > 0f && t > 2.0f && t - dt <= 2.0f) { fx.Play("Surf", 1f); fx.Play("Whoosh", 1f); }
            } }; film.step(0f, 0f);
        }

        // ---------------------------------------------------------------- inside the curl

        /// <summary>half: from the save point in the middle, with the dolphins beside her.</summary>
        void StartFlight(bool half)
        {
            ResetPod(); waveHalf = half; waveS = Wave_.Fly; waveT = 0f; waveX = half ? WaveMid : 0f; waveP = half ? PodLine(WaveMid) : new Vector2(5.4f, -0.5f); waveV = Vector2.zero; weedT = -1f; spinT = 9f; ClearBursts(); foreach (var s in greys.shots) s.on = false; waveFront.gameObject.SetActive(false); PlaceSea(0f); waveRoot.gameObject.SetActive(true); weed.gameObject.SetActive(true); weed.localScale = Vector3.one; toldBits &= ~(1L << 55 | 1L << 56 | 1L << 57 | 1L << 60); if (half) { weedT = 9f; weed.gameObject.SetActive(false); waveTold |= 1 << 3; }
            foreach (var b in bursts) { var k = b; b.mark = new Mark { r = 1.7f, inside = true, foe = true, pos = WP(b.x, b.y, b.z), live = () => k.t >= 0f && !k.gone, hit = (p, d) => BreakBurst(k) }; marks.Add(b.mark); } foreach (var b in bursts) if (b.x < waveX) b.gone = true; foreach (var q in bits) if (q.at.z > BeachRoute.O.z + 2000f && q.at.z < BeachRoute.O.z + 4000f && q.at.x > WP(waveX, 0f, 0f).x) q.got = false;
            flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(WP(waveX, waveP.x, waveP.y), 90f); flyLook = 0f; camPos = sim.Position + new Vector3(-9f, 2.6f, 0f); Set(Mode.Fly); point = new Point_ { at = sim.Position, yaw = 90f, fly = true }; checkpoint = point.at; Calm(false); calmT = 2.5f; shadow.gameObject.SetActive(false); if (!JarOn) fx.PlayMusic("HollowEscape", 0.6f); if (!half) Big("Inside the wave"); if (hearts < maxHearts && Difficulty.Level < 2) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; }
        }
        void BreakBurst(Burst_ b) { if (b.gone) return; b.gone = true; b.view.gameObject.SetActive(false); b.glow.enabled = false; Vector3 p = WP(b.x, b.y, b.z); fx.Play("Pop", 0.9f, 0.12f); fx.Play("Crack", 0.5f, 0.1f); fx.Burst(p, Color.white, 26, 6f, 0.45f, 0.8f); Moths(3, p); Fill(Charge.Soul, null, p); }

        /// <summary>The flight itself: forward by itself, the joystick moves her inside the tunnel. False when she flies the usual way.</summary>
        bool WaveMoves(float dt)
        {
            if (shaftOn) return ShaftMoves(dt); if (waveS != Wave_.Fly) return false; waveT += dt; if (calmT > 0f) calmT -= dt; Vector2 st = input.Steer; bool spun = StepSpin(dt, st.x, input.MainPressed); float slow = weedT >= 0f && weedT < 0.7f ? 0.55f : 1f; if (weedT >= 0f) weedT += dt; float fast = Golden ? 1.15f : 1f, close = Mathf.InverseLerp(MouthAt - 40f, HoleAt - 4f, waveX);
            waveX += WaveSpeed * slow * fast * dt; Vector2 want = new Vector2(st.y * WaveUp, -st.x * WaveSide) * (1f - close); waveV = Vector2.MoveTowards(waveV, want, WaveAnswer * dt); waveP += waveV * dt; waveP.y -= SpinPush * (1f - close) * dt;
            // The room there is: round on the wall's side, open towards the beach, and it gets narrower at the end.
            waveP.x = Mathf.Clamp(waveP.x, 1.7f, 10.6f); waveP.y = Mathf.Clamp(waveP.y, -8.2f, 5.6f); Vector2 mid = new Vector2(6.6f, 0f), o = waveP - mid; float room = o.y > 0f || o.x > 0f ? 5.0f : 8.4f; if (o.y > 0f && o.magnitude > room) waveP = mid + o.normalized * room; if (o.x > 0f && o.y <= 0f) waveP.x = Mathf.Min(waveP.x, 6.6f + 5.0f * Mathf.Sqrt(Mathf.Max(0f, 1f - o.y * o.y / 90f))); waveP.x = Mathf.Min(waveP.x, UnderLip(waveP.y, 4.2f)); if (close > 0f) waveP = Vector2.Lerp(waveP, new Vector2(2.7f, 0f), 1f - Mathf.Exp(-close * 7f * dt));
            Vector2 spot = WaveSpot(dt), slope = OverCrest ? (Crest(waveX + 1f) - Crest(waveX - 1f)) * 0.5f * WaveSpeed * crestIn : Vector2.zero; sim.Position = WP(waveX, spot.x, spot.y); sim.Yaw = 90f - (waveV.y + slope.y) * 1.5f; sim.Pitch = Mathf.Clamp(waveV.x * 1.9f + slope.x * 2.2f, -52f, 52f); sim.Bank = Mathf.Clamp((waveV.y + slope.y) * 2.6f, -50f, 50f); sim.Speed = WaveSpeed; Vector3 me = sim.Position; nyxView.SetPositionAndRotation(me, Quaternion.Euler(-sim.Pitch, sim.Yaw, sim.Bank + SpinAngle)); nyxRig?.Play(Mathf.Abs(sim.Pitch) > 8f || Spinning ? "Fly" : "Glide", 0.2f, Spinning ? 2f : 1.2f); rider?.Play("Ride", 0.12f);
            if (Spinning) { safeT = Mathf.Max(safeT, 0.05f); fx.Mote(me + Random.insideUnitSphere * 1.6f, Vector3.left * 5f, spun ? Color.white : Gold, 0.4f, 0.5f); }
            StepTunnel(dt, me); if (waveS != Wave_.Fly) return true; StepPod(dt, me);
            // The view: behind them, a little calmer than they are.
            Vector3 eye = WP(waveX - 8.6f, Mathf.Lerp(5.4f, waveP.x, 0.78f) + 2.0f * (1f - 0.7f * close), Mathf.Lerp(-0.6f, waveP.y, 0.88f)), look = WP(waveX + 13f, Mathf.Lerp(5.2f, waveP.x, 0.72f) + 0.5f, Mathf.Lerp(-0.4f, waveP.y, 0.82f)); if (waveX > CrestAt && waveX < CrestAt + CrestLong + 12f) { float e_ = S(CrestAt, CrestAt + 16f, waveX) * (1f - S(CrestAt + CrestLong - 6f, CrestAt + CrestLong + 12f, waveX)), high = S(12f, 20f, spot.x); Vector2 c_ = Crest(waveX - 8f) + crestOff * 0.8f, d_ = Crest(waveX + 11f) + crestOff * 0.7f; eye = Vector3.Lerp(eye, WP(waveX - 10f, Mathf.Lerp(c_.x, spot.x, 0.4f) + 2.8f, Mathf.Lerp(c_.y, spot.y, 0.7f) + 3f * high), e_); look = Vector3.Lerp(look, WP(waveX + 13f, Mathf.Lerp(d_.x, spot.x, 0.6f) - 1.2f * high, Mathf.Lerp(d_.y, spot.y, 0.6f) - 5.5f * high), e_); } if (!OverCrest) eye.y = Mathf.Min(eye.y, BeachRoute.O.y + UnderLip(eye.z - WP(0f, 0f, 0f).z, 3f)); eye.y = Mathf.Max(eye.y, BeachRoute.O.y + 1.2f); camPos = new Vector3(eye.x, Mathf.Lerp(camPos.y, eye.y, 1f - Mathf.Exp(-8f * dt)), Mathf.Lerp(camPos.z, eye.z, 1f - Mathf.Exp(-8f * dt))); camYaw = 90f; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fov + 4f, 4f * dt);
            cam.transform.SetPositionAndRotation(camPos + (shake > 0f ? new Vector3(0f, Mathf.Sin(Time.time * 53f), Mathf.Sin(Time.time * 61f)) * 0.12f * shake : Vector3.zero), Quaternion.LookRotation(look - camPos)); return true;
        }
        /// <summary>The foam of the lip hangs over the open side: how high she and the camera may be there (z = side), from this far out on.</summary>
        static float UnderLip(float z, float from) => z > -from ? 99f : Mathf.Lerp(9.5f, 4.7f, Mathf.InverseLerp(-from, -from - 2f, z));
        void StepTunnel(float dt, Vector3 me)
        {
            float T = Time.time; int first = Mathf.FloorToInt((waveX - 14f) / 24f); for (int i = 0; i < tubes.Length; i++) { int n = first + ((i - first) % tubes.Length + tubes.Length) % tubes.Length; bool show = n * 24f < MouthAt - 1f; if (tubes[i].gameObject.activeSelf != show) tubes[i].gameObject.SetActive(show); tubes[i].position = WP(n * 24f, 0.10f * Mathf.Sin(T * 1.3f), 0f); }
            waveSound -= dt; if (waveSound <= 0f) { waveSound = 1.1f; fx.Play("Surf", 0.75f, 0.1f); } if (Mathf.Repeat(waveT, 0.05f) < dt) { fx.Mote(WP(waveX + Random.Range(16f, 34f), Random.Range(1f, 11f), Random.Range(-9f, 3f)), new Vector3(-9f, -1.5f, -1f), new Color(0.86f, 1f, 1f) * 0.8f, 0.32f, 1.4f); fx.Mote(WP(waveX + Random.Range(6f, 40f), 9f, -7.5f + Random.Range(-1f, 0.6f)), new Vector3(0f, -6f, -1f), Color.white, 0.4f, 1.1f); }
            // Learning it: seaweed over half of the way. Without the Spin it only slaps them.
            if (waveX > WeedAt - 48f && waveX < WeedAt && TellOnce(56)) { tip = SpinButton ? "Flick twice to spin!  (or SPIN)" : "Flick twice to spin!"; tipT = 4.5f; }
            if (weedT < 0f) { weed.rotation = Quaternion.Euler(0f, 0f, 2.5f * Mathf.Sin(T * 1.9f)); bool there = waveP.y > -1.3f, near = Mathf.Abs(waveX - WeedAt) < 1.4f; if (there && Mathf.Abs(waveX - WeedAt) < 5f && Spinning) { weedT = 9f; weed.gameObject.SetActive(false); for (int i = 0; i < 4; i++) fx.Burst(WP(WeedAt, 3f + 2.4f * i, 2.5f), new Color(0.36f, 0.80f, 0.34f), 26, 6f, 0.5f, 1f); fx.Play("Shatter", 0.6f); fx.Play("MothGold", 0.8f); Moths(8, me); Big("Spin!"); } else if (near && there) { weedT = 0f; fx.Play("Pop", 0.8f); fx.Play("Whoosh", 0.7f); shake = 0.5f; fx.Burst(me, new Color(0.36f, 0.80f, 0.34f), 40, 5f, 0.45f, 0.9f); nyxRig?.Face("Sad", 0.8f); if (TellOnce(57)) Say("Nyx", "Pfff! Seaweed!"); } }
            foreach (var b in bursts)
            {
                float d = b.x - waveX; Vector3 p = WP(b.x, b.y, b.z); if (b.gone || d < -14f) { if (b.t >= 0f && d < -14f) { b.view.gameObject.SetActive(false); b.gone = true; } continue; } if (d > BurstWarn) continue;
                if (d > BurstUp) { if (!b.glow.enabled) { b.glow.enabled = true; if (TellOnce(58 + b.group)) { fx.Play("Snap", 0.7f); fx.Play("Whoosh", 0.8f); } } b.glow.transform.SetPositionAndRotation(p, cam.transform.rotation); LevelFx.SetGlow(b.glow, new Color(1f, 0.55f, 0.30f) * (0.5f + 0.35f * Mathf.Sin(T * 20f))); fx.Mote(p + Random.insideUnitSphere * 1.4f, Vector3.up * 2f, Color.white, 0.4f, 0.4f); continue; }
                if (b.t < 0f) { b.t = 0f; b.view.gameObject.SetActive(true); fx.Play("Surf", 0.6f, 0.15f, 0.1f); } b.t += dt; float u = Mathf.Clamp01(b.t / 0.42f), rise = 1f - (1f - u) * (1f - u); LevelFx.SetGlow(b.glow, new Color(1f, 0.55f, 0.30f) * 0.5f * (1f - u)); if (u >= 1f) b.glow.enabled = false; Vector3 at = WP(b.x, Mathf.Lerp(-3f, b.y, rise) + 0.25f * Mathf.Sin(T * 3f + b.z), b.z); b.view.position = at; b.view.Rotate(40f * dt, 70f * dt, 30f * dt); if (u < 1f || Mathf.Repeat(b.t, 0.09f) < dt) fx.Mote(at - Vector3.up * 0.8f + Random.insideUnitSphere, Vector3.down * 3f, Color.white, 0.5f, 0.6f);
                if (Mathf.Abs(d) > 3f) continue; float side = new Vector2(at.y - me.y, at.z - me.z).magnitude; if ((Spinning || Golden) && side < SpinHits && Mathf.Abs(d) < 2.4f) { BreakBurst(b); continue; } if (Mathf.Abs(d) < 1.0f && side < BurstHits && safeT <= 0f && !noHurt) { BreakBurstHurt(b, p); if (waveS != Wave_.Fly || inBlack != null) return; }
            }
            if (waveX > MouthAt - 34f && TellOnce(55)) Say("Nyx", "There! A hole!"); if (waveX > HoleAt - 13f) FilmSplit();
        }
        void BreakBurstHurt(Burst_ b, Vector3 p) { b.gone = true; b.view.gameObject.SetActive(false); fx.Burst(p, Color.white, 40, 6f, 0.5f, 0.9f); fx.Play("Pop", 1f); shake = 0.6f; Hurt("Spin or steer round it!"); }

        // ---------------------------------------------------------------- the split

        void BuildSplit(System.Func<float, float, float> R)
        {
            splitRoot = new GameObject("Where they are torn apart"); splitRoot.transform.SetParent(beachRoot.transform, false); Transform C(string n, Vector3 at, float yaw, float size, Material m) { var t = Spawn(n, at, Quaternion.Euler(0f, yaw, 0f), size, m).transform; t.SetParent(splitRoot.transform, true); return t; }
            C("SplitCave", CP(0f, 0f, 0f), 0f, 1f, rockMat); float[] at = { -6.6f, 1.2f, 1.1f, -4.2f, 1.2f, 0.6f, -5.4f, 1.3f, -2.4f, -5.9f, 3.9f, 0.4f, -4.4f, 4.1f, 1.8f, -5.2f, 6.5f, 0.9f, -6.3f, 8.9f, 1.4f, -4.7f, 9.3f, 0.6f, -5.4f, 11.5f, 1.2f }; for (int i = 0; i < splitRocks.Length; i++) { rockTo[i] = CP(at[i * 3], at[i * 3 + 1], at[i * 3 + 2]); splitRocks[i] = C("SplitRock", rockTo[i], i * 67f, 1.0f + 0.12f * (i % 3), rockMat); }
            splitMush = C("MushSinger", CP(8.6f, 0f, 1.6f), 0f, 1f, mushOff); foreach (var q in new[] { new Vector3(4.6f, 0f, 3.6f), new Vector3(13.5f, 0f, 2.6f), new Vector3(12.2f, 0f, 3.8f), new Vector3(-10f, 0f, 3.7f), new Vector3(17f, 0f, 1f) }) C("MushTiny", CP(q.x, q.y, q.z), q.x * 40f, 1.3f, mushOff);
            C("Lantern", CP(4.2f, 0f, 1.7f), 0f, 1f, null); splitLight = C("LanternLight", CP(4.2f, 0f, 1.7f), 0f, 1f, glowMat); { var g = fx.Glow(splitLight, new Color(1f, 0.72f, 0.3f) * 0.8f, 4f); g.transform.position = CP(4.2f, 1.95f, 0.8f); } splitGlow = fx.Glow(splitRoot.transform, new Color(0.25f, 0.85f, 0.9f) * 0.5f, 17f); splitGlow.transform.position = CP(8.6f, 3.4f, 3.2f); splitRoot.SetActive(false);
        }
        void Mush(bool lit) { foreach (var t in splitRoot.GetComponentsInChildren<Renderer>(true)) if (t.sharedMaterial == mushOn || t.sharedMaterial == mushOff) t.sharedMaterial = lit ? mushOn : mushOff; }

        void FilmSplit()
        {
            EndJar(); waveS = Wave_.End; ClearBursts(); const float In_ = 1.7f; float x0 = waveX, y0 = waveP.x, z0 = waveP.y, boomAt = -1f; bool cave = false, slam = false, w1 = false; int fell = 0; Hush(); glance = glanceLong = 99f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); fx.StopMusic(1.2f); Vector3 eye0 = camPos; Quaternion turn0 = cam.transform.rotation;
            film = new Film { time = 40f, end = EndSplit, step = (t, dt) =>
            {
                if (t < In_)
                {
                    float x = x0 + WaveSpeed * 1.1f * t; Vector3 p = WP(x, Mathf.Lerp(y0, 2.7f, S(0f, 0.5f, t)), Mathf.Lerp(z0, 0f, S(0f, 0.5f, t))); PoseRide(p, 90f, 0f, 0f, "Fly", 1.7f); Vector3 e = new Vector3(Mathf.Min(eye0.x + WaveSpeed * 0.9f * t, WP(HoleAt - 7f, 0f, 0f).x), Mathf.Lerp(eye0.y, BeachRoute.O.y + 3.3f, S(0f, 0.7f, t)), Mathf.Lerp(eye0.z, WP(0f, 0f, 0f).z, S(0f, 0.7f, t))); Shot(e, WP(HoleAt + 12f, 2.8f, 0f), 56f); if (dt > 0f && !slam && t > 1.0f) { slam = true; shake = 1.5f; fx.Play("Boom", 1f); fx.Play("Surf", 1f); fx.Play("Thunder", 0.7f); for (int i = 0; i < 5; i++) fx.Burst(e + new Vector3(5f, Random.Range(-2f, 3f), Random.Range(-3f, 3f)), Color.white, 40, 9f, 0.8f, 1f); } filmFlash = S(1.05f, 1.45f, t); return;
                }
                if (!cave) { cave = true; splitRoot.SetActive(true); waveRoot.gameObject.SetActive(false); Mush(false); splitLight.gameObject.SetActive(false); splitGlow.enabled = false; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); sky.gameObject.SetActive(false); }
                float s = t - In_, lit = boomAt < 0f ? 0f : S(0f, 0.25f, t - boomAt); filmFlash = Mathf.Max(1f - s / 0.5f, boomAt < 0f ? 0f : 0.75f * (1f - (t - boomAt) / 0.45f)); CaveLight(lit);
                // He comes washed through at the bottom, over and over; then the roof comes down behind him.
                float u = Mathf.Clamp01(s / 1.5f), out_ = 1f - (1f - u) * (1f - u); Vector3 f = Vector3.Lerp(CP(-17f, 0.8f, -0.6f), CP(1.2f, 0f, -0.4f), out_); f.y += 0.7f * Mathf.Abs(Mathf.Sin(u * 7f)) * (1f - u); float walkOn = S(8.6f, 9.8f, s); f.x = Mathf.Lerp(f.x, CP(6.0f, 0f, 0f).x, walkOn); walk.Position = f; bodyYaw = s < 2.4f ? 90f : s < 8.4f ? Mathf.LerpAngle(90f, 268f, S(2.9f, 3.3f, s)) : 90f; { Quaternion q = Quaternion.Euler(0f, bodyYaw, 0f) * Quaternion.Euler(u < 1f ? 720f * out_ : 0f, 0f, 0f); flexView.SetPositionAndRotation(f + Vector3.up * 0.9f - q * Vector3.up * 0.9f, q); } flexRig?.Play(u < 1f ? "Fall" : walkOn > 0f && walkOn < 1f ? "Walk" : "Idle", 0.2f, walkOn > 0f ? 1.3f : 1f);
                if (dt > 0f && u < 1f) for (int i = 0; i < 3; i++) fx.Mote(f + new Vector3(Random.Range(-7f, 3f), Random.Range(0f, 1.6f), Random.Range(-1.5f, 1.5f)), new Vector3(7f, 1f, 0f), new Color(0.75f, 0.93f, 1f), 0.8f, 0.6f);
                for (int i = 0; i < splitRocks.Length; i++) { float g = Mathf.Clamp01((s - 1.15f - i * 0.10f) / 0.34f); splitRocks[i].position = rockTo[i] + Vector3.up * 14f * (1f - g * g); splitRocks[i].gameObject.SetActive(g > 0f); if (g >= 1f && fell == i && dt > 0f) { fell++; fx.Play("Boom", 0.8f, 0.2f, 0f); shake = 0.7f; Smoke(rockTo[i], Vector3.up, 2.6f, 1.1f); } }
                Vector3 n = Vector3.Lerp(CP(-24f, 5f, -0.4f), CP(-10.6f, 3.2f, -0.6f), S(0.7f, 2.0f, s)); if (s > 2.6f) n += new Vector3(0.7f * Mathf.Sin(s * 5f) * Mathf.Exp(-(s - 2.6f)), 0.2f * Mathf.Sin(s * 2.2f), 0f); float up = S(8.2f, 9.8f, s); n += new Vector3(-7f * up, 5f * up, 0f); nyxView.SetPositionAndRotation(n, Quaternion.Euler(0f, up > 0f ? 270f : 90f, 0f)); nyxRig?.Play(s < 2f || up > 0f ? "Fly" : "Hover", 0.2f, 1.2f);
                if (dt > 0f && !w1 && s > 2.7f) { w1 = true; Say("Nyx", "Flex? Say something!"); Say("Flex", "...Something."); Say("Nyx", "I'll find a way in. Don't touch anything!"); }
                if (boomAt < 0f && s > 10.2f && dt > 0f)
                {
                    boomAt = t; glowLook = 1; LevelLooks.Wear(GloomLook, ""); Mush(true); splitGlow.enabled = true; splitLight.gameObject.SetActive(true); shake = 0.6f; fx.Play("Boom", 0.8f); fx.Sing("Ting", 1f, 0.5f); fx.Sing("Ting", 0.9f, 0.75f); fx.Play("Chime", 1f); fx.Burst(CP(8.6f, 3.4f, 0f), new Color(0.4f, 1f, 0.95f), 70, 8f, 0.5f, 1.4f); Big("BOOM"); Moths(5, CP(8.6f, 4f, 0f)); save.beach |= BeachSplit; GameState.Save(); Toast("Lantern lit. You go on from here"); film.time = t + 3.2f;
                }
                float ring = boomAt < 0f ? 0f : Mathf.Exp(-(t - boomAt) * 3f) * Mathf.Sin((t - boomAt) * 24f); splitMush.localScale = new Vector3(1f + 0.10f * ring, 1f - 0.12f * ring, 1f + 0.10f * ring);
                // Upright the picture is narrow: it goes to whoever speaks. Sideways both are in it.
                bool tall = cam.aspect < 1f; float to = s < 2.4f ? Mathf.Lerp(-5f, 0.6f, S(0f, 1.5f, s)) : s > 8.6f ? tall ? 6.8f : 5.2f : !tall ? -4.6f : sayT > 0f && saying.who == "Nyx" ? -9.8f : 0.4f; splitX = s < 0.1f ? to : Mathf.Lerp(splitX, to, 1f - Mathf.Exp(-5.5f * dt)); float close = S(8.6f, 10f, s); Shot(CP(splitX, 3.3f + 0.6f * close, tall ? -10.5f - 2.5f * close : -11.5f), CP(splitX, 2.7f + 0.8f * close, 0f), 46f);
            } };
        }
        /// <summary>Dark violet, and blue when the mushroom shines.</summary>
        void CaveLight(float lit) { RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); Color C(float a, float b, float c, float d, float e, float f) => Color.Lerp(new Color(a, b, c), new Color(d, e, f), lit); RealmLight.Inside(cam, C(0.62f, 0.60f, 0.86f, 0.95f, 1.25f, 1.45f), C(0.40f, 0.38f, 0.62f, 0.70f, 0.85f, 1.15f), new Color(0.06f, 0.05f, 0.16f), 26f, 90f, Mathf.Lerp(0.5f, 0.9f, lit)); }
        void EndSplit() { filmFlash = 0f; Through(() => { ResetWave(); EnterGloom(3); }); }
    }
}
