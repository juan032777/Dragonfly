using System.Collections.Generic;
using FlexNyx.Gameplay.Movies;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, the glass tunnel (claude/level-2-remake.md, approved by P on Dec 31): after the flag an old door opens in the court. Nyx can't fit through. Under the sea it is dark; Flex finds three light switches,
    /// one beside the way, one at the end of the side hall with the crabs, one in the dome. The third one lights up two red eyes. The lights burst, the glass cracks, and he runs for the cave with the water behind him.
    /// The plan is in TunnelRoute.cs, the look in RealmTunnelLook.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>How fast the light runs along the hall (metres per second); how fast the water comes, compared with his running (Easy, Normal, Hard), its head start, and how far it falls back after it got him.</summary>
        const float LightPace = 34f, WaterLate = 1.6f, WaterFrom = -9f, WaterBack = 13f; static float WaterPace => Difficulty.Of(0.70f, 0.82f, 0.90f);
        /// <summary>Crabs: which way, bay, metres to the side, bucket (0 none, 1 green, 2 blue, 3 yellow), 1 = only on Normal and Hard.</summary>
        static readonly float[][] TunnelCrabs = { new[] { 0f, 15f, -1f, 0f, 0f }, new[] { 0f, 18f, 1.2f, 1f, 1f }, new[] { 2f, 4f, 0f, 0f, 0f }, new[] { 2f, 7f, 0.6f, 2f, 0f }, new[] { 2f, 10f, -0.6f, 3f, 1f }, new[] { 0f, 31f, 0.8f, 1f, 0f }, new[] { 0f, 34f, -1f, 0f, 1f } };
        /// <summary>At these bays of the main hall the shadow swims over him.</summary>
        static readonly int[] SirenAt = { 7, 21, 33 };

        // ----------------------------------------------------------------

        const int TunnelIn = 4194304, TunnelDark = 8388608, TunnelChestA = 16777216, TunnelChestB = 33554432, TunnelBits = TunnelIn | TunnelDark; bool tunnelOn, runOn, domeLit, tunnelDone; float fleeT, runW, sirenT = 9f, underT; int sirenNext; Vector3 sirenA, sirenB;
        class Switch_ { public Vector3 at; public float yaw, t; public bool on; public Transform lever, bulbOn, bulbOff; } readonly Switch_[] switches = new Switch_[3]; class TunnelBox { public Transform root, lid; public Renderer glow; public bool got; public float t; public int bit, moths; } readonly List<TunnelBox> tunnelBoxes = new List<TunnelBox>();
        bool InTheDome => (BeachMe - TunnelRoute.dome).sqrMagnitude < 81f;
        Vector3 TunnelAim { get { if (runOn) return TP(TunnelRoute.ends[0].End); foreach (var s in switches) if (!s.on) return TP(s.at); return TP(TunnelRoute.dome); } }

        // ---------------------------------------------------------------- the door in the court

        static readonly float CellarAngle = 2.2f; static readonly Vector3 CellarAt = BeachRoute.InCastle(CellarAngle, 13.6f, 0.05f); static readonly float CellarYaw = 90f - CellarAngle * Mathf.Rad2Deg; Transform cellarDoor; float cellarT, rumbleT;
        void BuildCellar()
        {
            BuildTunnelMats(); PutB("TunnelBay", CellarAt, CellarYaw, 0.62f, cellarMat); var s = new Soup(); void Quad_(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int col, float sh) { s.Tri(a, b, c, col, sh); s.Tri(a, c, d, col, sh); }
            Quad_(new Vector3(-2.1f, 0f, 0f), new Vector3(-2.1f, 3.4f, 0f), new Vector3(2.1f, 3.4f, 0f), new Vector3(2.1f, 0f, 0f), 242, 0f); var dark = Piece("Dark way down", s.Bake("Dark way down"), new Material(still)); dark.GetComponent<Renderer>().sharedMaterial.SetColor("_Tint", new Color(0.05f, 0.07f, 0.12f)); dark.SetParent(beachRoot.transform, false); dark.SetPositionAndRotation(BP(CellarAt) + Dir_(CellarYaw) * 2.7f, Quaternion.Euler(0f, CellarYaw, 0f));
            s = new Soup(); for (int i = 0; i < 6; i++) { float x0 = -2.0f + 0.67f * i, x1 = x0 + 0.62f; Quad_(new Vector3(x0, 0f, 0f), new Vector3(x0, 3.25f, 0f), new Vector3(x1, 3.25f, 0f), new Vector3(x1, 0f, 0f), 187, i % 2); } foreach (float y in new[] { 0.6f, 2.3f }) Quad_(new Vector3(-2.05f, y, -0.06f), new Vector3(-2.05f, y + 0.3f, -0.06f), new Vector3(2.05f, y + 0.3f, -0.06f), new Vector3(2.05f, y, -0.06f), 188, 2f);
            cellarDoor = Piece("Old door in the court", s.Bake("Old door"), still); cellarDoor.SetParent(beachRoot.transform, false); ResetCellar();
        }
        Material cellarMat; void BuildTunnelMats() { cellarMat = new Material(beachMat); cellarMat.SetTexture("_BaseMap", Raw("TunnelPalette", 64, 2, TextureFormat.RGBA32)); }
        void ResetCellar() { if (cellarDoor == null) return; cellarT = 0f; cellarDoor.SetPositionAndRotation(BP(CellarAt) + Dir_(CellarYaw) * 0.5f, Quaternion.Euler(0f, CellarYaw, 0f)); }
        bool AtCellar(float r) { Vector3 d = BeachMe - CellarAt - Dir_(CellarYaw) * 0.4f; return Mathf.Abs(d.y) < 2.5f && d.x * d.x + d.z * d.z < r * r; }

        /// <summary>The sea is gone, the wave stands far out: down to the door.</summary>
        void StartCellar()
        {
            waveS = Wave_.Door; waveT = waveSound = 0f; PlaceSea(6.5f); PlaceFront(640f, 1f); StandAt(BP(FlagSpot), 250f); fx.PlayMusic("HollowEscape", 0.4f); fx.Play("Boom", 0.8f); shake = 0.6f; Say("Nyx", "Look! A door opened down in the court!"); Say("Flex", "You won't fit through that."); Say("Nyx", "I'll fly around. Go!"); tip = "Down to the door in the court!"; tipT = 6f;
        }
        void StepCellar(float dt, bool foot)
        {
            waveT += dt; cellarT = Mathf.Min(1f, cellarT + dt * 0.5f); cellarDoor.position = BP(CellarAt) + Dir_(CellarYaw) * 0.5f + Vector3.up * -3.4f * Mathf.SmoothStep(0f, 1f, cellarT); PlaceFront(Mathf.Lerp(640f, 470f, Mathf.Clamp01(waveT / 75f)), 1f); shake = Mathf.Max(shake, 0.05f); waveSound -= dt; if (waveSound <= 0f) { waveSound = 1.4f; fx.Play("Surf", 0.6f, 0.1f); if (Random.value < 0.3f) fx.Play("Boom", 0.25f, 0.2f); }
            Vector3 g = BP(CellarAt) + Vector3.up * 1.2f; if (Mathf.Repeat(waveT, 0.12f) < dt) fx.Mote(g + new Vector3(Random.Range(-1.4f, 1.4f), Random.Range(-1f, 1.2f), 0f), Vector3.up * 0.8f, Gold, 0.35f, 1f); if (foot && walk.OnGround && AtCellar(1.7f) && cellarT > 0.8f) Through(() => EnterTunnel(false));
        }

        // ---------------------------------------------------------------- in and out

        void BuildTunnelPlay()
        {
            Transform Post(string n, Switch_ s, Transform up) { var t = InTunnel(n, s.at, s.yaw, 1f, tunnelMat[1]); return t; }
            Switch_ Sw(Vector3 at, float yaw) { var s = new Switch_ { at = at, yaw = yaw }; Post("SwitchPost", s, null); s.bulbOn = Post("SwitchBulbOn", s, null); s.bulbOff = Post("SwitchBulbOff", s, null); s.lever = new GameObject("lever").transform; s.lever.SetParent(tunnelRoot.transform, false); s.lever.SetPositionAndRotation(TP(at) + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 1.63f, -0.26f), Quaternion.Euler(0f, yaw, 0f)); Part_("SwitchLever", s.lever); return s; }
            void Part_(string n, Transform up) { var t = Spawn(n, Vector3.zero, Quaternion.identity, 1f, tunnelMat[1]).transform; Quaternion q = t.localRotation; Vector3 z = t.localScale; t.SetParent(up, false); t.localPosition = Vector3.zero; t.localRotation = q; t.localScale = z; }
            var a = TunnelRoute.bays[6]; switches[0] = Sw(a.Mid + Quaternion.Euler(0f, a.yaw, 0f) * new Vector3(1.7f, 0f, 0f), a.yaw + 55f); var e = TunnelRoute.ends[2]; switches[1] = Sw(e.End + e.Dir * 0.4f, e.yaw); switches[2] = Sw(TunnelRoute.dome + Quaternion.Euler(0f, TunnelRoute.domeYaw, 0f) * new Vector3(0f, 0f, 3.6f), TunnelRoute.domeYaw);
            TunnelBox Box_(Vector3 at, float yaw, float size, int bit, int moths) { var b = new TunnelBox { bit = bit, moths = moths, root = new GameObject("Chest").transform }; b.root.SetParent(tunnelRoot.transform, false); b.root.SetPositionAndRotation(TP(at), Quaternion.Euler(0f, yaw, 0f)); Part("Chest", b.root, Vector3.zero); b.lid = new GameObject("lid").transform; b.lid.SetParent(b.root, false); b.lid.localPosition = new Vector3(0f, 0.73f, 0.5f); Part("ChestLid", b.lid, Vector3.zero); b.root.localScale = Vector3.one * size; b.glow = fx.Glow(tunnelRoot.transform, Color.black, 3.4f); b.glow.transform.position = b.root.position + Vector3.up; tunnelBoxes.Add(b); return b; }
            var c1 = TunnelRoute.ends[1]; Box_(c1.End + c1.Dir * 0.4f, c1.yaw, 1f, TunnelChestA, 10); Box_(TunnelRoute.dome + Quaternion.Euler(0f, TunnelRoute.domeYaw, 0f) * new Vector3(-4.6f, 0f, 1.6f), TunnelRoute.domeYaw - 60f, 1.35f, TunnelChestB, 30);
            foreach (var q in TunnelCrabs) { TunnelRoute.Bay b = null; foreach (var k in TunnelRoute.bays) if (k.way == (int)q[0] && k.i == (int)q[1]) b = k; string bucket = q[3] > 0f ? BucketNames[(int)q[3] - 1] : null; var crab = new BeachCrab { tunnel = true, bucket = bucket, extra = q[4] > 0f, home = TP(b.Mid + Quaternion.Euler(0f, b.yaw, 0f) * new Vector3(q[2], 0f, 0f)), v = MakeCrab(bucket) }; crab.v.root.gameObject.SetActive(false); shoreCrabs.Add(crab); }
            foreach (int i in new[] { 10, 11, 12 }) AddGlint(TP(TunnelRoute.bays[11].Mid + Quaternion.Euler(0f, TunnelRoute.bays[11].yaw - 90f, 0f) * Vector3.forward * (3f + 3f * (i - 10)) + Vector3.up * 1.2f)); { var b = TunnelRoute.bays[24]; for (int i = 0; i < 3; i++) AddGlint(TP(b.Mid + Quaternion.Euler(0f, b.yaw + 90f, 0f) * Vector3.forward * (3f + 3f * i) + Vector3.up * 1.2f)); b = TunnelRoute.bays[39]; for (int i = 0; i < 3; i++) AddGlint(TP(b.Mid + Quaternion.Euler(0f, b.yaw - 90f, 0f) * Vector3.forward * (3f + 3f * i) + Vector3.up * 1.2f), i == 2); }
            flexLamp = new Lamp { reach = 11f, power = 0.6f, color = new Color(1f, 0.86f, 0.62f) };
        }
        /// <summary>run: from the dome, the lights are out already.</summary>
        void EnterTunnel(bool run)
        {
            EndJar(); DropLoad(); ClearSling(); LeaveGloom(); while (beasts.Count > 0) Forget(beasts[0]); foreach (var s in greys.shots) s.on = false; waveS = Wave_.No; topT = -9999f; waveFront.gameObject.SetActive(false); PlaceSea(0f); shore.runOpen = false; bool first = tunnelRoot == null; tunnelOn = true; if (first) BuildTunnel(); tunnelRoot.SetActive(true); castleNear.SetActive(false); castleFar.SetActive(false); seaView.gameObject.SetActive(false);
            pushHeld = tunnelDone = false; TunnelRoute.doorShut = true; TunnelRoute.backShut = false; runOn = domeLit = false; sirenNext = 0; sirenT = 9f; sirenView.gameObject.SetActive(false); levShape.gameObject.SetActive(false); levEyes.gameObject.SetActive(false); tunnelCrack.gameObject.SetActive(false); tunnelWater.gameObject.SetActive(false); bulkBack.gameObject.SetActive(false); bulkDoor.gameObject.SetActive(true); underT = 0f; boltT = 4f; seaLit = 0f;
            foreach (var v in bayViews) { v.at = -1f; v.look = -1; BayLook(v, 0); } Wear_(domeView, tunnelMat[0]); foreach (var s in switches) { s.on = false; s.t = 0f; PoseSwitch(s); } foreach (var b in tunnelBoxes) { b.got = false; b.t = 0f; b.lid.localRotation = Quaternion.identity; } foreach (var q in bits) if (q.at.z > BeachRoute.O.z + 5000f) q.got = false; lamps.Clear(); lamps.Add(flexLamp); nyxView.gameObject.SetActive(false); job = Job.None; ResetBeachLife();
            save.beach |= BeachTop | TunnelIn; GameState.Save(); if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } if (run) { foreach (var s in switches) { s.on = true; s.t = 1f; PoseSwitch(s); } foreach (var b in tunnelBoxes) { b.got = true; b.t = 2f; b.lid.localRotation = Quaternion.Euler(105f, 0f, 0f); } StartWater(); return; }
            var b0 = TunnelRoute.bays[1]; point = new Point_ { at = TP(b0.at + b0.Dir * 3.4f), yaw = b0.yaw }; checkpoint = beachDry = point.at; StandAt(point.at, b0.yaw); TunnelPicture(0f); fx.PlayMusic("CaveDark", 1.2f); Big("Under the sea"); if (TellOnce(74)) { Say("Flex", "It's really dark down here."); Say("Flex", "There has to be a light switch somewhere."); }
        }
        void LeaveTunnel()
        {
            if (!tunnelOn) return; tunnelOn = runOn = false; tunnelRoot.SetActive(false); lamps.Clear(); seaView.gameObject.SetActive(true); nyxView.gameObject.SetActive(true); sky.gameObject.SetActive(true); foreach (var c in shoreCrabs) if (c.tunnel) { c.s = Crab_.Away; c.gone = 1f; c.v.root.gameObject.SetActive(false); }
        }
        void PoseSwitch(Switch_ s) { s.lever.rotation = Quaternion.Euler(0f, s.yaw, 0f) * Quaternion.Euler(Mathf.Lerp(-40f, 40f, Mathf.SmoothStep(0f, 1f, s.t)), 0f, 0f); bool lit = s.on && !runOn; s.bulbOn.gameObject.SetActive(lit); s.bulbOff.gameObject.SetActive(!lit); }

        // ---------------------------------------------------------------- the loop

        void StepUnder(float dt, Vector3 l, bool foot)
        {
            beachT += dt; underT += dt; save.beachClock = beachT; save.beachSlips = beachFalls; Vector3 me = Me; TunnelPicture(dt); DrawBits(me, dt); if (film != null || inBlack != null) return; int busy = 0; foreach (var c in shoreCrabs) if (c.tunnel && c.s == Crab_.Lift) busy++; if (!runOn) foreach (var c in shoreCrabs) if (c.tunnel) StepBeachCrab(c, dt, foot, ref busy); StepSandBalls(dt, foot);
            // The view follows the bends of the hall while he runs along it.
            if (lookWait > 0f) lookWait -= dt; if (input.Looking) lookWait = 2.5f; if (foot && lookWait <= 0f && !Aiming && walk.Velocity.magnitude > 2f && !InTheDome) { var b = TunnelRoute.Near(l); float way = b.yaw; if (Mathf.Abs(Mathf.DeltaAngle(walk.Yaw, way)) > 90f) way += 180f; if (Mathf.Abs(Mathf.DeltaAngle(walk.Yaw, way)) < 40f && Mathf.Abs(Mathf.DeltaAngle(camYaw, way)) < 120f) camYaw = Mathf.MoveTowardsAngle(camYaw, way, (runOn ? 130f : 70f) * dt); }
            if (runOn && lookWait <= 0f) { TunnelRoute.OnRun(TunnelRoute.RunAt(l) + 5f, out float to); camYaw = Mathf.MoveTowardsAngle(camYaw, to, 150f * dt); }
            LightRuns(dt); for (int i = 0; i < 3; i++) StepSwitch(i, dt, foot); if (film != null) return; foreach (var b in tunnelBoxes) StepTunnelBox(b, dt, foot); StepSiren(dt, l); if (runOn) StepWater(dt, l, foot);
            else if (foot && TunnelRoute.Near(l).way == 0 && TunnelRoute.Near(l).i >= TunnelRoute.Door - 1 && TellOnce(75)) { Say("Flex", "Shut. And no light here either."); Say("Flex", "Maybe the other way."); }
        }
        void StepSwitch(int i, float dt, bool foot)
        {
            var s = switches[i]; if (s.on) { if (s.t < 1f) { s.t = Mathf.Min(1f, s.t + dt * 4f); PoseSwitch(s); } return; } Vector3 p = TP(s.at) + Vector3.up * 1.7f; if ((p - Me).sqrMagnitude < 900f && Mathf.Repeat(Time.time, 0.22f) < dt) fx.Mote(p + Random.insideUnitSphere * 0.5f, Vector3.up * 0.7f, Gold, 0.3f, 0.9f);
            Vector3 d = TP(s.at) - walk.Position; if (!foot || !walk.OnGround || new Vector2(d.x, d.z).magnitude > 1.95f) return; s.on = true; s.t = 0f; bodyYaw = walk.Yaw = Bearing(walk.Position, TP(s.at)); fx.Play("Kong", 0.9f); fx.Play("Snap", 1f); fx.Play("Zap", 0.5f); shake = 0.2f; fx.Burst(p, Gold, 40, 5f, 0.35f, 0.8f);
            point = new Point_ { at = walk.Position, yaw = walk.Yaw + 180f }; checkpoint = point.at; foreach (var v in bayViews) if (v.b.zone == i && !(v.b.way == 0 && v.b.i >= TunnelRoute.Door)) v.at = underT + (TP(v.b.Mid) - p).magnitude / LightPace; if (i == 2) { domeLit = true; Wear_(domeView, tunnelMat[1]); FilmEyes(); return; } if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } Big("Light!"); if (i == 0) { Toast("1 of 3 switches"); if (TellOnce(76)) Say("Flex", "Whoa. We're under the sea!"); } else Toast("2 of 3 switches");
        }
        /// <summary>One lamp after the other, away from the switch.</summary>
        void LightRuns(float dt) { foreach (var v in bayViews) if (v.at > 0f && underT >= v.at) { v.at = -1f; BayLook(v, 1); if (v.root.activeSelf && (v.b.i & 1) == 0) fx.Play("Snap", 0.35f, 0.15f); } }
        void StepTunnelBox(TunnelBox b, float dt, bool foot)
        {
            float T = Time.time; b.glow.enabled = !b.got; if (!b.got) { b.glow.transform.rotation = cam.transform.rotation; LevelFx.SetGlow(b.glow, Gold * (0.34f + 0.14f * Mathf.Sin(T * 2.4f))); if (Mathf.Repeat(T, 0.5f) < dt && (b.root.position - Me).sqrMagnitude < 1600f) fx.Mote(b.root.position + new Vector3(Random.Range(-0.7f, 0.7f), 1f, Random.Range(-0.4f, 0.4f)), Vector3.up * 0.9f, Gold, 0.3f, 1.1f); } else if (b.t < 1.3f) { b.t += dt; float k = Mathf.Clamp01(b.t / 0.45f); b.lid.localRotation = Quaternion.Euler(105f * (1f - (1f - k) * (1f - k)), 0f, 0f); }
            if (b.got || !foot || !walk.OnGround || (walk.Position - b.root.position).magnitude > 2.0f + 0.3f * b.root.localScale.x) return; b.got = true; b.t = 0f; bool first = (save.beach & b.bit) == 0; save.beach |= b.bit; fx.Play("Crack", 0.7f); fx.Play("Treasure", 1f); fx.Burst(b.root.position + Vector3.up * 1.2f, Gold, first ? 60 : 24, 5f, 0.4f, 1.1f); if (first) Fill(Charge.Hidden, "Found!", b.root.position); Big("Treasure!"); Moths(first ? b.moths : 4, b.root.position + Vector3.up * 1.3f); if (hearts < maxHearts) Heal("A heart!"); GameState.Save();
        }

        // ---------------------------------------------------------------- the one who hums: only ever a shadow

        void StepSiren(float dt, Vector3 l)
        {
            if (sirenT < 3.4f) { sirenT += dt; float u = sirenT / 3.4f; Vector3 p = Vector3.Lerp(sirenA, sirenB, u) + Vector3.up * (0.9f * Mathf.Sin(u * 5f)), d = sirenB - sirenA; sirenView.SetPositionAndRotation(p, Quaternion.Euler(4f * Mathf.Cos(u * 5f), Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - 90f, 0f)); if (sirenT >= 3.4f) sirenView.gameObject.SetActive(false); return; }
            if (runOn || sirenNext >= SirenAt.Length) return; var b = TunnelRoute.Near(l); if (b.way != 0 || b.i < SirenAt[sirenNext]) return; int n = sirenNext++; var at = TunnelRoute.bays[Mathf.Min(TunnelRoute.bays.Count - 1, b.i + 5)]; Vector3 side = Quaternion.Euler(0f, at.yaw, 0f) * Vector3.right * (n % 2 == 0 ? 1f : -1f), mid = TP(at.Mid) + Vector3.up * 8.6f; sirenA = mid - side * 34f; sirenB = mid + side * 34f + at.Dir * 8f; sirenT = 0f; sirenView.gameObject.SetActive(true); StartCoroutine(SirenHum()); if (n == 0 && TellOnce(77)) Say("Flex", "Nyx? Is that you humming?");
        }
        System.Collections.IEnumerator SirenHum() { var p = Lullaby.Part(0, 7, 4.2f); float t0 = Time.time; foreach (var n in p) { while (Time.time - t0 < n.at) yield return null; if (!tunnelOn) yield break; fx.Sing("Hum", 0.42f, Mathf.Pow(2f, (n.midi - 69f) / 12f)); } }

        // ---------------------------------------------------------------- two red eyes

        void FilmEyes()
        {
            const float Long = 8.6f; Hush(); fx.StopMusic(0.8f); glance = glanceLong = Long + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); Quaternion q = Quaternion.Euler(0f, TunnelRoute.domeYaw, 0f); Vector3 D(float x, float y, float z) => TP(TunnelRoute.dome + q * new Vector3(x, y, z)); Vector3 f = D(-0.75f, 0f, 1.7f), eye0 = camPos; bool w1 = false, hit = false, dead = false, red = false; Vector3 home = TP(TunnelRoute.dome) + q * new Vector3(0f, 0f, 18f);
            film = new Film { time = Long, fast = false, end = () => { levShape.gameObject.SetActive(false); levEyes.gameObject.SetActive(false); shadow.gameObject.SetActive(true); save.beach |= TunnelDark; GameState.Save(); hearts = maxHearts; halfGone = false; StartWater(); }, step = (t, dt) =>
            {
                switches[2].t = Mathf.Clamp01(t * 3f); if (!dead) PoseSwitch(switches[2]); walk.Position = f; bodyYaw = t < 6.6f ? TunnelRoute.domeYaw : Mathf.LerpAngle(TunnelRoute.domeYaw, TunnelRoute.domeYaw + 180f, S(6.6f, 7.1f, t)); SyncFlex(); flexRig?.SetVisible(true); flexRig?.Play("Idle", 0.2f);
                float eyes = S(1.7f, 2.1f, t), near = S(5.0f, 5.5f, t) * (1f - S(5.6f, 7.4f, t)); if (eyes > 0f && !levEyes.gameObject.activeSelf) { levEyes.gameObject.SetActive(true); fx.Play("Boom", 0.5f); fx.Play("Charge", 0.4f); } if (t > 2.9f && !levShape.gameObject.activeSelf) levShape.gameObject.SetActive(true); Vector3 p = home - q * Vector3.forward * (7.5f * near) + Vector3.up * (0.4f * Mathf.Sin(t * 1.3f) - 5f * (1f - S(2.9f, 4.2f, t)) * 0f) + q * Vector3.forward * 16f * S(6.6f, 8.2f, t); levEyes.position = levShape.position = p;
                if (dt > 0f && !w1 && t > 3.2f) { w1 = true; Say("Flex", "Is that the mythical Leviathan?"); }
                if (dt > 0f && !hit && t > 5.4f) { hit = true; shake = 1.6f; fx.Play("Boom", 1f); fx.Play("Shatter", 1f); fx.Play("Crack", 1f); tunnelCrack.gameObject.SetActive(true); for (int i = 0; i < 6; i++) fx.Burst(D(Random.Range(-4f, 4f), 6f, Random.Range(-3f, 3f)), new Color(1f, 0.85f, 0.5f), 24, 6f, 0.3f, 0.7f); }
                if (hit) tunnelCrack.localScale = crackSize * Mathf.Lerp(0.1f, 1.5f, S(5.4f, 7.4f, t)); if (!dead && t > 5.45f) { dead = true; domeLit = false; Wear_(domeView, tunnelMat[0]); foreach (var v in bayViews) { v.at = -1f; BayLook(v, 0); } foreach (var s in switches) { s.bulbOn.gameObject.SetActive(false); s.bulbOff.gameObject.SetActive(true); } } if (!red && t > 6.3f) { red = true; RedLights(); fx.Play("Alarm", 0.8f); }
                if (hit && dt > 0f && Mathf.Repeat(t, 0.05f) < dt) for (int i = 0; i < 2; i++) fx.Mote(D(Random.Range(-1f, 1f), 3.1f + Random.Range(-1f, 1f), 7f), -(q * Vector3.forward) * 8f + Vector3.up * 2f, new Color(0.75f, 0.95f, 1f), 0.5f, 0.7f);
                // Behind him, looking out; then his face as he turns to run.
                Vector3 e = Vector3.Lerp(eye0, D(-0.1f, 1.5f, -4.4f), S(0f, 1.2f, t)), look = Vector3.Lerp(D(0f, 2.4f, 4f), D(0f, 5.2f, 14f), S(0.6f, 1.9f, t)); if (t > 6.5f) { e = D(-1.3f, 1.9f, -3.2f); look = f + Vector3.up * 1.5f; } Shot(e, look, Mathf.Lerp(50f, 44f, S(2f, 5f, t)));
            } }; crackSize = tunnelCrack.localScale.sqrMagnitude > 0.5f && crackSize == Vector3.zero ? tunnelCrack.localScale : crackSize; film.step(0f, 0f);
        }
        Vector3 crackSize;
        /// <summary>Only red lights show the way now: out of the dome, round the corner, to the cave.</summary>
        void RedLights() { runOn = true; foreach (var v in bayViews) { v.at = -1f; BayLook(v, v.b.way == 3 || v.b.way == 0 && v.b.i >= 38 ? 2 : 0); } Wear_(domeView, tunnelMat[2]); }

        // ---------------------------------------------------------------- run

        void StartWater()
        {
            RedLights(); domeLit = false; TunnelRoute.doorShut = false; TunnelRoute.backShut = true; bulkDoor.gameObject.SetActive(false); bulkBack.gameObject.SetActive(true); if (crackSize == Vector3.zero) crackSize = tunnelCrack.localScale; tunnelCrack.gameObject.SetActive(true); tunnelCrack.localScale = crackSize * 1.5f; foreach (var s in switches) PoseSwitch(s); foreach (var c in shoreCrabs) if (c.tunnel) { c.s = Crab_.Away; c.gone = 1f; c.v.root.gameObject.SetActive(false); }
            fleeT = 0f; runW = WaterFrom; tunnelWater.gameObject.SetActive(true); float yaw = TunnelRoute.domeYaw + 180f; point = new Point_ { at = TP(TunnelRoute.dome + Quaternion.Euler(0f, TunnelRoute.domeYaw, 0f) * new Vector3(-2.6f, 0f, -0.6f)), yaw = yaw }; checkpoint = beachDry = point.at; StandAt(point.at, yaw); PoseWater(); TunnelPicture(0f); fx.PlayMusic("CaveChase", 0.2f); Big("Run!"); fx.Play("LevelStart", 0.7f); safeT = Mathf.Max(safeT, 1.2f); tip = "Follow the red lights! Hold TURBO to go faster"; tipT = 4f;
        }
        void PoseWater() { Vector3 p = TunnelRoute.OnRun(Mathf.Max(0f, runW), out float yaw); if (runW < 0f) p -= Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * -runW; tunnelWater.SetPositionAndRotation(TP(p), Quaternion.Euler(0f, yaw, 5f * Mathf.Sin(Time.time * 9f))); tunnelWater.localScale = Vector3.one * ((runW > 7f && runW < 23f ? 0.75f : 1f) + 0.04f * Mathf.Sin(Time.time * 17f)); }
        void StepWater(float dt, Vector3 l, bool foot)
        {
            if (tunnelDone) return; fleeT += dt; float s = TunnelRoute.RunAt(l), gap = s - runW; if (fleeT > WaterLate) { float pace = walk.runSpeed * WaterPace; if (gap > 24f) pace *= 1.7f; runW += pace * dt; } PoseWater(); shake = Mathf.Max(shake, 0.06f + 0.22f * Mathf.InverseLerp(14f, 3f, gap)); waveSound -= dt; if (waveSound <= 0f) { waveSound = 0.8f; fx.Play("Surf", Mathf.Lerp(1f, 0.45f, gap / 24f), 0.1f); if (Random.value < 0.35f) fx.Play("Crack", 0.4f, 0.2f); }
            Vector3 w = tunnelWater.position; for (int i = 0; i < 2; i++) fx.Mote(w + tunnelWater.rotation * new Vector3(Random.Range(-2.6f, 2.6f), Random.Range(0.2f, 4.2f), 0.4f), tunnelWater.forward * Random.Range(3f, 8f) + Vector3.up, new Color(0.85f, 0.98f, 1f), 0.7f, 0.6f);
            // Panes burst ahead of him and spray.
            if (Mathf.Repeat(fleeT, 0.7f) < dt) { Vector3 q = TP(TunnelRoute.OnRun(Mathf.Min(s + Random.Range(7f, 16f), TunnelRoute.RunLong), out float yaw)); Vector3 side = Quaternion.Euler(0f, yaw, 0f) * Vector3.right * (Random.value < 0.5f ? -1f : 1f); fx.Play("Shatter", 0.35f, 0.2f); for (int i = 0; i < 12; i++) fx.Mote(q + side * 3.2f + Vector3.up * 2.6f, -side * Random.Range(3f, 7f) + Random.insideUnitSphere * 1.5f, new Color(0.8f, 0.96f, 1f), 0.4f, 0.7f); }
            if (foot && gap < 1.2f) { runW = s - WaterBack; walk.Velocity = new Vector2(tunnelWater.forward.x, tunnelWater.forward.z) * 11f; fx.Burst(walk.Position + Vector3.up, new Color(0.8f, 0.97f, 1f), 50, 6f, 0.5f, 0.8f); Hurt("The water has you! Run!"); if (inBlack != null) return; }
            if (s > TunnelRoute.RunLong - 3.5f) { tunnelDone = true; shake = 1.6f; fx.Play("Boom", 1f); fx.Play("Surf", 1f); fx.StopMusic(0.6f); save.beach |= BeachSplit; save.beach &= ~TunnelBits; GameState.Save(); Through(() => { LeaveTunnel(); glowLook = 1; LevelLooks.Wear(GloomLook, ""); EnterGloom(3); fx.Play("Boom", 0.8f); Toast("The rocks came down behind you"); }); }
        }
        /// <summary>All hearts gone.</summary>
        void TunnelBack() { if (runOn) { StartWater(); Toast("Starting from the dome"); return; } ResetBeachLife(); StandAt(point.at, point.yaw); Toast("Try again from here"); }
    }
}
