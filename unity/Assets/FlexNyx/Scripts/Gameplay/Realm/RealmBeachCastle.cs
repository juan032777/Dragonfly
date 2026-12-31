using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, build part 4, second half: inside the sandcastle. A court and two rings, open to the sky, half a round per floor; an umbrella bounces him up through each gap. Crabs with buckets for helmets,
    /// guards with spades, a wall with cracks and the first hidden shell behind it, a quick way up outside for good players, and at the top the flag, the view and the second lantern.
    /// The floors and walls themselves are in BeachRoute.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The umbrellas: angle in degrees (0 = towards +x, 90 = the sea), distance from the middle, floor height, colour, how strong.</summary>
        static readonly float[][] CastleBrollies = { new[] { 175f, 14.4f, 0f, 2f, 17.5f }, new[] { -5f, 15.0f, 6f, 1f, 17.5f }, new[] { 173f, 15.0f, 12f, 0f, 17.5f } };
        /// <summary>The crabs: angle, floor height, 1 = guard with a spade, bucket (0 green, 1 blue, 2 yellow), 1 = only on Normal and Hard. Two more wait on the way up (z, side, bucket).</summary>
        static readonly float[][] CastleCrabs = { new[] { 205f, 0f, 0f, 0f, 0f }, new[] { 120f, 0f, 0f, 1f, 0f }, new[] { -62f, 0f, 0f, 2f, 1f }, new[] { 82f, 6f, 1f, 1f, 0f }, new[] { 50f, 6f, 0f, 2f, 1f }, new[] { -95f, 6f, 0f, 0f, 0f }, new[] { 95f, 12f, 0f, 2f, 0f }, new[] { 135f, 12f, 1f, 0f, 1f }, new[] { -100f, 12f, 1f, 1f, 0f } }, RoadCrabs = { new[] { 306f, -2.5f, 0f }, new[] { 328f, -3f, 1f } };
        /// <summary>The cracked wall on the second floor, and the quick way outside: height of the first stick and from one to the next.</summary>
        const float CrackAngle = 115f, StickFirst = 1.5f, StickUp = 1.65f;

        // ----------------------------------------------------------------

        static readonly string[] BucketNames = { "Green", "Blue", "Yellow" }; const float FlagAngle = 1.47f; Transform topLight, sandCrack, sandRubble, shellOne; Mark sandMark; RealmLayout.Deck sandDeck; Material castleMat; bool topLamp, sandOpen, shellGot; float topT, shellPop; static readonly Vector3 TopLampAt = BeachRoute.InCastle(FlagAngle - 0.14f, 16.3f, BeachRoute.Floor3), FlagSpot = BeachRoute.InCastle(FlagAngle + 0.10f, 15.2f, BeachRoute.Floor3);
        bool InTheCastle { get { if (place != Place.Beach) return false; Vector3 l = BeachMe; float x = l.x - BeachRoute.CastleX, z = l.z - BeachRoute.CastleZ; return l.z > 340f && (x * x + z * z < 19f * 19f || l.y > BeachRoute.CastleY + 1.2f); } }
        /// <summary>What the compass points at: along the shore, then the gate, then the flag.</summary>
        Vector3 BeachAim => waveS == Wave_.Run ? BP(RunEnd) : waveS == Wave_.Fly ? WP(HoleAt, 3f, 0f) : InTheCastle ? BP(BeachRoute.InCastle(FlagAngle, 16f, BeachRoute.Floor3)) : BeachMe.z > 306f ? BP(new Vector3(BeachRoute.CastleX, BeachRoute.CastleY, BeachRoute.CastleZ - 17f)) : BP(BeachRoute.On(Mathf.Min(BeachMe.z + 45f, BeachRoute.EndZ)));

        void BuildCastle()
        {
            Vector3 c = new Vector3(BeachRoute.CastleX, BeachRoute.CastleY, BeachRoute.CastleZ); PutB("CastleDeck", c + Vector3.up * BeachRoute.Floor3, 0f, 1f, castleMat); string[] look = { "UmbrellaBlue", "UmbrellaYellow", "UmbrellaRed" };
            foreach (var q in CastleBrollies) { Vector3 p = BeachRoute.InCastle(q[0] * Mathf.Deg2Rad, q[1], q[2]), top = BP(p) + Vector3.up * BrollyTop; var v = PutB(look[(int)q[3]], p + Vector3.up * (BrollyTop - 3.5f), q[0]); var pivot = new GameObject("Umbrella").transform; pivot.SetParent(beachRoot.transform, false); pivot.position = BP(p); v.SetParent(pivot, true); brollies.Add(new Brolly { at = top, view = pivot, up = q[4] }); cloths.Add((v.GetComponentInChildren<Renderer>(), top - Vector3.up * 0.3f, 2.2f)); solids.Add(new RealmLayout.Deck { kind = "disc", x = top.x, z = top.z, y = top.y, y2 = top.y, a = BrollyWide, b = BrollyWide, thick = 0.4f, bounce = q[4], soft = true }); }
            // Four towers stand in the wall; from the ring you go round them.
            for (int i = 0; i < 4; i++) { Vector3 t = BP(BeachRoute.InCastle((45f + 90f * i) * Mathf.Deg2Rad, 19.4f, 0f)); solids.Add(new RealmLayout.Deck { kind = "disc", x = t.x, z = t.z, y = t.y + 24f, y2 = t.y + 24f, a = 3.95f, b = 3.95f, thick = 26f }); }
            // The quick way: sticks along the wall and round the front tower, up to the walk on top.
            Vector3 tower = BeachRoute.InCastle(-Mathf.PI * 0.25f, 19.4f, 0f); for (int i = 0; i < 11; i++) { float yaw; Vector3 p; if (i < 3) { float a = (-77f + 6.8f * i) * Mathf.Deg2Rad; p = BeachRoute.InCastle(a, 19.9f, 0f); yaw = Bearing(c, p); } else { float a = (-120f + 22f * (i - 3)) * Mathf.Deg2Rad; p = tower + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 5.35f; yaw = Bearing(tower, p); } p.y = BeachRoute.CastleY + StickFirst + StickUp * i; PutB("CastleStick", p, yaw, 1f, castleMat); solids.Add(new RealmLayout.Deck { kind = "box", x = BP(p).x, z = BP(p).z, y = BP(p).y, y2 = BP(p).y, a = 0.72f, b = 1.45f, yaw = yaw, thick = 0.25f, soft = true }); if (i % 2 == 1) bits.Add(new Glint { at = BP(p) + Vector3.up * 1.2f }); }
            foreach (var q in CastleCrabs) { float a = q[0] * Mathf.Deg2Rad, rad = q[1] > 1f ? 15.1f : 8f; string b = BucketNames[(int)q[3]]; shoreCrabs.Add(new BeachCrab { castle = true, guard = q[2] > 0f, bucket = b, a0 = a, a = a, rad = rad, floor = q[1] > 1f ? q[1] : 0.08f, extra = q[4] > 0f, home = BP(BeachRoute.InCastle(a, rad, q[1])), v = MakeCrab(b, q[2] > 0f) }); }
            foreach (var q in RoadCrabs) { string b = BucketNames[(int)q[2]]; shoreCrabs.Add(new BeachCrab { bucket = b, home = BP(BeachRoute.On(q[0], q[1])), v = MakeCrab(b) }); } foreach (var k in shoreCrabs) k.v.root.gameObject.SetActive(false);
            // The wall with cracks, and what is behind it.
            float w = CrackAngle * Mathf.Deg2Rad; Vector3 at = BeachRoute.InCastle(w, 16.45f, BeachRoute.Floor1); float out_ = Bearing(c, new Vector3(at.x, c.y, at.z)); sandCrack = PutB("CastleCrack", at, out_, 1f, castleMat); sandRubble = PutB("CastleRubble", BeachRoute.InCastle(w, 16.6f, BeachRoute.Floor1), out_, 1f, castleMat); sandDeck = new RealmLayout.Deck { kind = "box", x = BP(at).x, z = BP(at).z, y = BP(at).y + 3.4f, y2 = BP(at).y + 3.4f, a = 1.7f, b = 0.5f, yaw = out_, thick = 3.6f };
            shellOne = new GameObject("Hidden shell").transform; shellOne.SetParent(beachRoot.transform, false); shellOne.position = BP(BeachRoute.InCastle(w, 16.8f, BeachRoute.Floor1)) + Vector3.up * 1.25f; { var s = Spawn("RollShell", Vector3.zero, Quaternion.identity, 0.21f, shellMat).transform; Quaternion q = s.localRotation; Vector3 z = s.localScale; s.SetParent(shellOne, false); s.localPosition = Vector3.zero; s.localRotation = q; s.localScale = z; var g = fx.Glow(shellOne, new Color(1f, 0.80f, 0.40f) * 0.8f, 3.2f); g.transform.localPosition = Vector3.zero; g.gameObject.name = "ShellGlow"; }
            // The top: flag, lantern, and moths that show the way.
            PutB("Lantern", TopLampAt, 180f); LampPost(BP(TopLampAt)); topLight = In(beachRoot, "LanternLight", BP(TopLampAt), Quaternion.Euler(0f, 180f, 0f), 1f, glowMat).transform; { var g = fx.Glow(topLight, new Color(1f, 0.72f, 0.3f) * 0.8f, 4f); g.transform.position = BP(TopLampAt) + new Vector3(0f, 1.95f, -0.5f); } topLight.gameObject.SetActive(false);
            void Arc_(float a0, float a1, float r, float y, int n) { for (int i = 0; i < n; i++) bits.Add(new Glint { at = BP(BeachRoute.InCastle(Mathf.Lerp(a0, a1, i / (n - 1f)) * Mathf.Deg2Rad, r, y + 1.2f)) }); } Arc_(155f, 128f, 14.6f, 6f, 4); Arc_(100f, 30f, 14.2f, 6f, 8); Arc_(-155f, -60f, 14.6f, 6f, 7); Arc_(30f, 150f, 14.4f, 12f, 9); Arc_(-30f, -150f, 14.4f, 12f, 7); Arc_(152f, 95f, 15.2f, 18f, 7); foreach (var q in CastleBrollies) for (int i = 0; i < 3; i++) bits.Add(new Glint { at = BP(BeachRoute.InCastle(q[0] * Mathf.Deg2Rad, q[1], q[2] + BrollyTop + 2f + 1.5f * i)) }); for (int i = 0; i < 12; i++) bits.Add(new Glint { at = BP(BeachRoute.On(Mathf.Lerp(271f, 338f, i / 11f), -1.5f + 1.5f * Mathf.Sin(i * 1.1f), 1.2f)) });
        }
        void ResetCastle()
        {
            if (sandCrack == null) return; sandOpen = shellGot = false; topT = 0f; shellPop = 0f; sandCrack.gameObject.SetActive(true); sandRubble.gameObject.SetActive(false); shellOne.gameObject.SetActive(true); shellOne.localScale = Vector3.one; solids.Remove(sandDeck); solids.Add(sandDeck); marks.Remove(sandMark);
            marks.Add(sandMark = new Mark { pos = BP(BeachRoute.InCastle(CrackAngle * Mathf.Deg2Rad, 16.1f, BeachRoute.Floor1)) + Vector3.up * 1.7f, r = 1.6f, inside = true, live = () => !sandOpen && Mathf.Abs(Me.y - BeachRoute.O.y - BeachRoute.CastleY - BeachRoute.Floor1) < 3f, hit = (p, d) => { sandOpen = true; solids.Remove(sandDeck); sandCrack.gameObject.SetActive(false); sandRubble.gameObject.SetActive(true); Vector3 at = sandMark.pos; fx.Play("Shatter", 1f); fx.Play("Crack", 0.9f); shake = 0.5f; for (int i = 0; i < 3; i++) fx.Burst(at + Random.insideUnitSphere, new Color(0.92f, 0.72f, 0.42f), 30, 6f, 0.45f, 0.9f); Smoke(at, Vector3.up, 2.6f, 1.2f); fx.Play("MothGold", 0.6f); } });
        }
        void StartAtTop() { topLamp = true; topLight.gameObject.SetActive(true); ResetShell(true); point = new Point_ { at = BP(FlagSpot), yaw = 90f }; ResetBeachLife(); checkpoint = beachDry = point.at; StandAt(point.at, 60f); Toast("On from the flag"); }

        void StepCastle(float dt, Vector3 l, bool foot)
        {
            if (l.z < 300f) return; float T = Time.time; if (foot && InTheCastle && walk.VY > 0f && shore.Solid(l + Vector3.up * 1.8f)) walk.VY = 0f;      // his head on a floor from below
            if (InTheCastle && foot && walk.OnGround) beachDry = walk.Position; if (InTheCastle && foot && l.y < BeachRoute.CastleY + 2f && l.z > 357f && TellOnce(54)) { tip = "Up to the flag!"; tipT = 4f; }
            if (!shellGot)
            {
                bool had = (save.beach & ShellBit) != 0; shellOne.rotation = Quaternion.Euler(12f * Mathf.Sin(T * 1.7f), T * 70f, 0f); if (sandOpen && Mathf.Repeat(T, 0.25f) < dt) fx.Mote(shellOne.position + Random.insideUnitSphere * 0.8f, Vector3.up * 0.5f, Gold, 0.32f, 0.9f);
                if (sandOpen && foot && (walk.Position + Vector3.up - shellOne.position).magnitude < 1.7f) { shellGot = true; shellPop = 0.001f; FindShell(0, shellOne.position, had); }
            }
            else if (shellPop > 0f && shellPop < 1f) { shellPop += dt * 1.1f; shellOne.position += Vector3.up * 1.8f * dt; shellOne.Rotate(0f, 700f * dt, 0f); shellOne.localScale = Vector3.one * Mathf.Clamp01(1.5f - shellPop * 1.5f); if (shellPop >= 1f) { shellOne.gameObject.SetActive(false); float w = CrackAngle * Mathf.Deg2Rad; shellOne.position = BP(BeachRoute.InCastle(w, 16.8f, BeachRoute.Floor1)) + Vector3.up * 1.25f; } }
            StepShellNotes(dt);
            if (!topLamp && foot && l.y > BeachRoute.CastleY + BeachRoute.Floor3 - 0.6f && Vector3.Distance(walk.Position, BP(TopLampAt)) < 4.6f)
            {
                topLamp = true; topT = 0f; topLight.gameObject.SetActive(true); fx.Play("Chime", 1f); fx.Play("LevelClear", 0.7f); fx.Burst(BP(TopLampAt) + Vector3.up * 1.8f, new Color(1f, 0.75f, 0.35f), 60, 6f, 0.4f, 1.1f); Big("The castle is yours!"); point = new Point_ { at = BP(FlagSpot), yaw = 90f }; checkpoint = point.at; if (hearts < maxHearts || halfGone) { halfGone = false; hearts = maxHearts; heartShake = 0.4f; } save.beach |= BeachTop; GameState.Save(); Say("Flex", "You can see everything from up here."); Say("Nyx", "Look how flat the sea is today.");
            }
            if (topLamp) { topT += dt; if (waveS == Wave_.No && topT > WaveAfter && !Talking && foot && walk.OnGround && inBlack == null) FilmWave(); }
        }

        // ---------------------------------------------------------------- the hidden shells: three notes each

        static readonly int[][] ShellTunes = { new[] { 0, 4, 7 }, new[] { 7, 4, 9 }, new[] { 4, 7, 12 } }; int noteOf = -1, noteAt; float noteT;
        void FindShell(int i, Vector3 at, bool had)
        {
            save.beach |= ShellBit << i; GameState.Save(); noteOf = i; noteAt = 0; noteT = 0f; fx.Burst(at, Gold, 60, 6f, 0.4f, 1.1f); if (!had) Fill(Charge.Hidden, "Found!", at); Moths(had ? 5 : 15, at); Big("Hidden shell"); Toast($"{Count(save.beach / ShellBit & 7)} of 3 found");
        }
        void StepShellNotes(float dt) { if (noteOf < 0) return; noteT -= dt; if (noteT > 0f) return; noteT = 0.30f; fx.Sing("Ting", 0.9f, Mathf.Pow(2f, ShellTunes[noteOf][noteAt] / 12f) * 0.75f); if (++noteAt >= 3) noteOf = -1; }
    }
}
