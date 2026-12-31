using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2's cave, the middle (claude/level-2-remake.md; P, Dec 31: "Cave with the three giant mushrooms, Old Echo hunting, closer camera: YES"): a hall with a big door and three ways out of it, in any order.
    /// At the end of each a giant mushroom sleeps; three shots wake it. All three awake: the door opens. Old Echo gets bolder with every one: first she only looks, then she comes for every mushroom that sings,
    /// then she hunts him too. And the roll (claude/safe-houses-and-scope.md, step 4c), for now only here: a tap on ROLL, he rolls through shots, under low stones and out of her way.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>The roll: seconds, units per second (30 = a metre), seconds nothing hurts him, seconds until the next one, how low he is. A cap that throws sideways keeps its push this long.</summary>
        const float RollTime = 0.45f, RollPace = 310f, RollSafe = 0.36f, RollRest = 0.60f, RollLow = 27f, KickTime = 0.78f;
        const int GiantHits = 3;

        // ---------------------------------------------------------------- the roll

        float curlT = 9f, kickT; int rollWay = 1; bool rollHeld; bool Rolling => curlT < RollTime; bool CanRoll => gloomOn && film == null && inBlack == null && sf != null && sf.Carry <= 0f && flingS == 0;
        void RollPress() { bool now = input.Turbo && !input.Main || input.TurboPadPressed; if (now && !rollHeld) StartRoll(input.Steer.x); rollHeld = input.Turbo; }
        void StartRoll(float x)
        {
            if (!CanRoll || curlT < RollRest || !sf.OnGround) return; curlT = 0f; rollWay = Mathf.Abs(x) > 0.25f ? (int)Mathf.Sign(x) : sf.Face; sf.Low = RollLow; sf.Push = rollWay * RollPace; kickT = 0f; rollSafe = RollSafe; fx.Play("Whoosh", 0.7f, 0.08f); fx.Burst(walk.Position + Vector3.up * 0.15f, new Color(0.55f, 0.52f, 0.8f), 9, 2.4f, 0.26f, 0.4f);
        }
        float rollSafe;
        void EndRoll() { if (curlT < 9f) curlT = Mathf.Max(curlT, RollTime); if (kickT <= 0f) sf.Push = 0f; sf.Low = 0f; }
        void StepRoll(ref Vector2 stick, float dt)
        {
            if (rollSafe > 0f) { rollSafe -= dt; safeT = Mathf.Max(safeT, 0.03f); } if (kickT > 0f) { kickT -= dt; if (kickT <= 0f || sf.OnGround && kickT < KickTime - 0.1f) { kickT = 0f; sf.Push = 0f; } } if (curlT >= 9f) return; curlT += dt; if (sf.Low <= 0f) { if (curlT > RollRest) curlT = 9f; return; }
            // Never over an edge; and under a low stone he goes on until he can stand.
            if (sf.OnGround && gm.FloorAt(SX + rollWay * 20f, SH + 6f) < SH - 24f) { sf.Push = 0f; sf.VX = 0f; stick = Vector2.zero; } else if (curlT < RollTime || !sf.CanStand) sf.Push = rollWay * RollPace; if (Mathf.Abs(sf.VX) > 100f && Mathf.Repeat(curlT, 0.07f) < dt) fx.Mote(walk.Position + Vector3.up * 0.1f, new Vector3(0f, 0.6f, -rollWay * 1.5f), new Color(0.55f, 0.52f, 0.8f), 0.35f, 0.35f);
            if (curlT >= RollTime && sf.CanStand || !sf.OnGround && sf.CanStand) EndRoll();
        }
        /// <summary>He curls up small like a beetle and goes over once.</summary>
        void PoseRoll()
        {
            if (sf.Low <= 0f) { if (rollSize < 1f) { rollSize = 1f; flexView.localScale = Vector3.one; } return; } float u = curlT / RollTime; rollSize = Mathf.Lerp(1f, 0.62f, Mathf.Clamp01(u * 6f)); Vector3 at = SW(SX, SH), mid = Vector3.up * 0.98f; Quaternion q = Quaternion.Euler(rollWay * 360f * u, 0f, 0f) * Quaternion.Euler(0f, rollWay > 0 ? 6f : 174f, 0f); flexView.localScale = Vector3.one * rollSize; flexView.SetPositionAndRotation(at + Vector3.up * 0.55f - q * mid * rollSize, q); flexRig?.Play("Fall", 0.05f);
        }
        float rollSize = 1f;

        // ---------------------------------------------------------------- hall and ways

        /// <summary>0 the hall, 1 forest, 2 lake, 3 crystals, -1 anywhere else in the cave.</summary>
        int WayAt => sf == null || SX < 19000f ? -1 : SX < 21500f ? 0 : SX < 25070f ? 1 : SX < 28460f ? 2 : 3; int Woken => Count(save.beach / GiantBit & 7); bool GiantUp(int k) => (save.beach & GiantBit << k) != 0;
        float WayLow => SX > 21500f && SX < 25070f ? 120f : SX > GloomMap.LakeA && SX < GloomMap.LakeB ? LakeNow - 16f : SX > 28460f ? 160f : -400f;
        float LakeNow => GloomMap.LakeH + GloomMap.LakeUp * Mathf.Sin(gloomT * 2f * Mathf.PI / GloomMap.LakeTime);
        readonly int[] giantHp = new int[3]; readonly Mark[] giantMarks = new Mark[3]; float bigHallT, bigDoorT = -1f, peekEcho = -1f; int hallNew = -1; bool peeked;

        void ResetWays()
        {
            curlT = 9f; kickT = 0f; rollSafe = 0f; rollSize = 1f; bigHallT = 0f; bigDoorT = -1f; peekEcho = -1f; peeked = false; for (int i = 0; i < 3; i++) { int k = i; giantHp[i] = GiantHits; Vector2 g = GloomMap.Giants[i]; AddGloomMark(giantMarks[i] = new Mark { pos = SW(g.x, g.y + 190f, 0f), r = 3.2f, inside = true, live = () => gloomOn && !GiantUp(k) && giantHp[k] > 0, hit = (p, d) => HitGiant(k) }); } if (GiantUp(1)) LidOn();
            if ((save.beach & HallDone) != 0) gm.map.solids.Remove(gm.hallGate); foreach (var s in gm.singers) if (s.x > 19000f && s.id > 0) s.lit = 0f;
        }
        void LidOn() { if (!gm.map.solids.Contains(gm.holeLid)) gm.map.solids.Add(gm.holeLid); }
        /// <summary>Through a dark opening.</summary>
        void GoTo(float x, float h, int face, System.Action then = null)
        {
            fx.Play("Whoosh", 0.5f); Through(() => { sf.X = sf.SafeX = x; sf.Y = sf.SafeY = -h; sf.VX = sf.VY = 0f; sf.Face = face; sf.OnGround = true; EndRoll(); echoAwake = false; echo = Echo_.Away; HideEcho(); peeked = false; peekEcho = -1f; SyncSide(1f); GloomCamera(0f, true); GloomPicture(0f); then?.Invoke(); });
        }
        void ToHall(int fresh = -1) { hallNew = fresh; GoTo(20325f, GloomMap.HallFloor, -1, () => { bigHallT = 0f; point = new Point_ { at = SW(SX, SH), side = 8 }; checkpoint = point.at; if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } if (fresh < 0 && Woken == 0) { Big("Three sleeping giants"); if (TellOnce(78)) { Say("Flex", "A door. And it's not opening."); Say("Nyx", "Three mushrooms over it. All asleep."); } } }); }

        void StepWays(float dt)
        {
            if (sf.Carry > 0f) return; if (SX > 6390f && SX < 6500f && SH < 480f && (save.beach & HallDone) == 0) { ToHall(); return; } int w = WayAt; if (w < 0) return;
            if (w == 0)
            {
                bigHallT += dt; if (hallNew >= 0 && bigHallT > 1.0f) { Vector3 p = DoorLamp(hallNew); fx.Play("Chime", 1f); fx.Burst(p, new Color(0.4f, 1f, 0.95f), 44, 5f, 0.4f, 1f); Toast($"{Woken} of 3 giants are awake"); hallNew = -1; if (Woken == 3) bigDoorT = 0f; } if (Woken == 3 && bigDoorT < 0f && hallNew < 0 && gm.map.solids.Contains(gm.hallGate)) bigDoorT = 0f;
                if (bigDoorT >= 0f && bigDoorT < 3f) { float was = bigDoorT; bigDoorT += dt; if (was < 1.2f && bigDoorT >= 1.2f) { gm.map.solids.Remove(gm.hallGate); fx.Play("Boom", 1f); fx.Play("Crack", 0.8f); shake = 0.9f; Big("The door opens!"); for (int i = 0; i < 4; i++) Smoke(SW(GloomMap.BigDoor + 20f, GloomMap.HallFloor + 60f * i, 0.8f), Vector3.up, 2.4f, 1.2f); } }
                // The three openings, and the door.
                if (SX < GloomMap.Hall0 + 24f && SH > GloomMap.HallShelf - 20f && SH < GloomMap.HallHigh - 60f && sf.OnGround) { Enter(0, GloomMap.WayF + 90f, 360f); return; } if (SH < GloomMap.HallFloor - 90f) { Enter(1, GloomMap.WayL + 90f, 520f); return; } if (SX < GloomMap.Hall0 + 24f && SH > GloomMap.HallHigh - 20f && sf.OnGround) { Enter(2, GloomMap.WayC + 90f, 400f); return; }
                if (SX > GloomMap.Hall1 - 40f) { save.beach |= HallDone; GameState.Save(); GoTo(GloomMap.HuntA + 40f, GloomMap.HuntH, 1, () => { point = new Point_ { at = SW(SX, SH), side = 4 }; checkpoint = point.at; }); } return;
            }
            float x0 = w == 1 ? GloomMap.WayF : w == 2 ? GloomMap.WayL : GloomMap.WayC; if (SX < x0 + 24f && sf.OnGround && sf.Face < 0) { ToHall(); return; }
            if (w == 2 && sf.OnGround && SX > GloomMap.LakeA && SX < GloomMap.LakeB && SH < LakeNow - 8f) GloomFall();
            // Nobody is awake yet: she only looks, once, and takes a light away.
            if (!peeked && Woken == 0 && SX > (w == 1 ? 23180f : w == 2 ? 26500f : 30040f) && sf.OnGround) { peeked = true; peekEcho = 0f; ShowEcho(SX + 700f, SH + 330f); fx.Play("Hiss", 0.6f); if (TellOnce(79)) { Say("Flex", "Something big just flew past."); } }
            if (peekEcho >= 0f) { float was = peekEcho; peekEcho += dt; if (was < 1.6f && peekEcho >= 1.6f) { GloomMap.Singer s = null; foreach (var q in gm.singers) if (q.lit > 0f && !q.always && Mathf.Abs(q.x - SX) < 700f && (s == null || Mathf.Abs(q.x - SX) < Mathf.Abs(s.x - SX))) s = q; if (s != null) { s.lit = 0f; fx.Play("Pop", 0.6f); } } if (peekEcho > 3.4f) { peekEcho = -1f; if (echo == Echo_.Away) HideEcho(); } }
        }
        void Enter(int k, float x, float h)
        {
            if (GiantUp(k)) { if (toastT <= 0f) Toast("That one is awake already"); sf.X += 8f; return; } string[] names = { "The mushroom forest", "The underground lake", "The crystal halls" }; GoTo(x, h, 1, () => { giantHp[k] = GiantHits; Big(names[k]); if (k == 0 && TellOnce(80)) { tip = "Bounce! Some throw you sideways"; tipT = 4f; } if (k == 1 && TellOnce(81)) { tip = "ROLL under low stones. Watch the water!"; tipT = 5f; } if (k == 2 && TellOnce(82)) { tip = "Shoot a mushroom, then run while it shines"; tipT = 5f; } if (Woken == 2 && TellOnce(83)) Say("Flex", "She's listening for my feet now."); });
        }
        void HitGiant(int k)
        {
            if (GiantUp(k) || giantHp[k] <= 0 || film != null || inBlack != null) return; giantHp[k]--; giantRing = 0f; fx.Sing("Bloom", 1f, 0.5f + 0.12f * (GiantHits - giantHp[k])); shake = 0.4f; Vector2 g = GloomMap.Giants[k]; fx.Burst(SW(g.x, g.y + 220f, 1f), new Color(0.4f, 1f, 0.95f), 34, 6f, 0.4f, 1f); if (giantHp[k] > 0) return; FilmGiant(k);
        }
        float giantRing = 9f;
        /// <summary>It wakes: light runs through the whole cave, it hums the start of the song, and he is back in the hall.</summary>
        void FilmGiant(int k)
        {
            save.beach |= GiantBit << k; GameState.Save(); if (k == 1) LidOn(); Vector2 g = GloomMap.Giants[k]; float x0 = SX, h0 = SH; bool boom = false; Hush(); echoAwake = false; echo = Echo_.Away; HideEcho(); glance = glanceLong = 9f; glanceWords = ""; glanceThen = null;
            film = new Film { time = 4.4f, step = (t, dt) =>
            {
                sf.VX = 0f; SyncSide(dt); GloomPicture(dt); wakeAll = S(0.7f, 1.2f, t); if (dt > 0f && !boom && t > 0.7f) { boom = true; giantRing = 0f; shake = 1f; fx.Play("Boom", 1f); fx.Play("Star", 0.8f); HumPart(4); Big("BOOM"); for (int i = 0; i < 3; i++) fx.Burst(SW(g.x, g.y + 200f + 60f * i, 1f), i % 2 == 0 ? new Color(0.4f, 1f, 0.95f) : Gold, 60, 9f, 0.5f, 1.5f); Moths(6, SW(g.x, g.y + 300f)); foreach (var s in gm.singers) if (Mathf.Abs(s.x - g.x) < 1500f) { s.lit = 6f; s.ring = 0f; } }
                float z = S(0f, 0.8f, t); Vector3 a = SW(x0, h0 + 90f), look = Vector3.Lerp(a, SW(g.x, g.y + 170f), z * 0.8f); Shot(look + new Vector3(SideFar, 2.2f, 0f), look, cam.aspect < 1f ? 32f : 27f);
            }, end = () => { wakeAll = 0f; Fill(Charge.Hidden, null, walk.Position); ToHall(k); } }; film.step(0f, 0f);
        }

        // ---------------------------------------------------------------- how it looks

        readonly Transform[] giantViews = new Transform[3], doorLamps = new Transform[3]; readonly Lamp[] giantLamps = new Lamp[3]; readonly Renderer[] giantGlow = new Renderer[3], openGlow = new Renderer[3], doorGlow = new Renderer[3]; Vector3 giantSize; Transform hallDoorView, lidView, lakeView, denWallView, bigMush; readonly List<Transform> slabViews = new List<Transform>(); Material crystalMat; readonly Lamp[] openLamps = new Lamp[3];
        static readonly Color[] WayGlow = { new Color(0.45f, 1f, 0.45f), new Color(0.35f, 0.65f, 1f), new Color(0.80f, 0.45f, 1f) };
        Vector3 DoorLamp(int k) => SW(20345f + 55f * k, GloomMap.HallFloor + 452f, -0.4f); static readonly Vector2[] OpenAt = { new Vector2(GloomMap.Hall0 + 6f, GloomMap.HallShelf + 60f), new Vector2((GloomMap.HoleA + GloomMap.HoleB) * 0.5f, GloomMap.HallFloor - 60f), new Vector2(GloomMap.Hall0 + 6f, GloomMap.HallHigh + 60f) };
        void BuildWays(GloomMap m)
        {
            crystalMat = new Material(gloomMat); crystalMat.SetColor("_Tint", new Color(1.35f, 0.95f, 2.3f)); crystalMat.SetFloat("_Lift", 0.55f); crystalMat.SetFloat("_Shine", 0.8f);
            for (int k = 0; k < 3; k++)
            {
                Vector2 g = GloomMap.Giants[k]; giantViews[k] = InG("MushSinger", SW(g.x, g.y, -2.2f), 40f * k, 2.9f, mushOff); giantGlow[k] = fx.Glow(gloomRoot, Color.black, 26f); gloomLamps.Add(giantLamps[k] = new Lamp { pos = SW(g.x, g.y + 250f, 2.4f), reach = 22f, color = new Color(0.40f, 1f, 0.95f) }); doorLamps[k] = InG("MushTiny", DoorLamp(k), 60f * k, 3.2f, mushOff); doorGlow[k] = fx.Glow(gloomRoot, Color.black, 3.6f); openGlow[k] = fx.Glow(gloomRoot, Color.black, 7f); gloomLamps.Add(openLamps[k] = new Lamp { pos = SW(OpenAt[k].x, OpenAt[k].y, 1f), reach = 8f, power = 0.6f, color = WayGlow[k] });
                gloomLamps.Add(new Lamp { pos = SW(20080f + 160f * k, GloomMap.HallFloor + 230f, 1.8f), reach = 11f, power = 0.62f, color = new Color(0.7f, 0.75f, 1f) });
            } giantSize = giantViews[0].localScale;
            { var w = new Stone_(51); w.Block(-0.66f, 0.66f, 0f, 14f, -3.2f, 1.3f, 3); hallDoorView = StonePiece("The big door", w); hallDoorView.position = SW(GloomMap.BigDoor + 20f, GloomMap.HallFloor); for (int i = 0; i < 5; i++) { var c = InG("CaveSpikeUp", SW(GloomMap.BigDoor + 20f, GloomMap.HallFloor + 60f + 70f * i, 1.2f), 40f * i, 0.32f, crystalMat); c.SetParent(hallDoorView, true); } }
            { var w = new Stone_(52); w.Block(GloomMap.HoleA / 30f, GloomMap.HoleB / 30f, (GloomMap.HallFloor - 60f) / 30f, GloomMap.HallFloor / 30f, -3.6f, 1.3f, 1); lidView = StonePiece("Shut hole", w); }
            // The lake, one sheet that goes up and down.
            { var w = new Stone_(53); float a0 = (GloomMap.LakeA - 6f) / 30f, a1 = (GloomMap.LakeB + 6f) / 30f; int n = 40; for (int i = 0; i < n; i++) { float a = Mathf.Lerp(a0, a1, i / (float)n), b = Mathf.Lerp(a0, a1, (i + 1f) / n); w.Quad(new Vector3(-7f, 0f, a), new Vector3(-7f, 0f, b), new Vector3(1.4f, 0f, b), new Vector3(1.4f, 0f, a), Vector3.up, () => w.R() < 0.6f ? kWater + 1 : kWater + 2); w.Quad(new Vector3(1.4f, -0.16f, a), new Vector3(1.4f, -0.16f, b), new Vector3(1.4f, 0.02f, b), new Vector3(1.4f, 0.02f, a), Vector3.right, () => kFoam); for (int j = 0; j < 9; j++) { float t = -0.16f - j * 2.2f, u = t - 2.2f; int c = Mathf.Max(0, 2 - j); w.Quad(new Vector3(1.4f, u, a), new Vector3(1.4f, u, b), new Vector3(1.4f, t, b), new Vector3(1.4f, t, a), Vector3.right, () => w.R() < 0.7f ? c : Mathf.Max(0, c - 1)); } } lakeView = StonePiece("The lake", w, seaBoxMat); }
            for (float x = 25560f; x < GloomMap.LakeB - 40f; x += 215f) { var j = InG("CaveJelly", SW(x, 330f, -2.6f), x, 1f, gloomMat); lakeJellies.Add(j); gloomLamps.Add(new Lamp { pos = SW(x, 470f, 0.4f), reach = 8.5f, power = 0.42f, color = new Color(0.35f, 0.75f, 1f) }); }
            // Each way its own light and shapes: green and pink caps, blue water, violet crystals.
            var r = new System.Random(77); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); for (float x = GloomMap.WayF + 60f; x < 24950f; x += 170f) { float h = x > 24260f ? R(900f, 1900f) : R(420f, 1250f); var b = InG(r.Next(3) == 0 ? "MushSinger" : "MushBounce", SW(x, h, -6.4f), x, R(0.9f, 2.3f), r.Next(3) == 0 ? mushOn : mushOff); gloomLamps.Add(new Lamp { pos = SW(x, h + 90f, -3f), reach = 11f, power = 0.42f, color = r.Next(2) == 0 ? new Color(0.45f, 1f, 0.5f) : new Color(1f, 0.5f, 0.85f) }); }
            for (float x = GloomMap.WayC + 50f; x < GloomMap.WayEnd - 30f; x += R(80f, 150f)) { bool up = r.Next(3) > 0; float f = Mathf.Max(m.FloorAt(x, 1500f), 300f); if (f > 1200f) f = 420f; InG(up ? "CaveSpikeUp" : "CaveSpike", SW(x, up ? f - 10f : f + R(420f, 620f), R(-5.6f, -3.4f)), x * 3f, R(0.7f, 1.7f), crystalMat); if (r.Next(3) == 0) gloomLamps.Add(new Lamp { pos = SW(x, f + 120f, -2f), reach = 6f, power = 0.20f, color = new Color(0.75f, 0.45f, 1f) }); }
            // Round two and three of her hall: crystals at both ends, the wall that breaks, the floors that fall, the last big mushroom.
            foreach (float x in new[] { GloomMap.Den0 + 62f, GloomMap.Den0 + 100f, GloomMap.Den1 - 40f, GloomMap.Den1 + 4f }) for (int i = 0; i < 2; i++) denCrystals.Add(InG("CaveSpikeUp", SW(x + 12f * i, GloomMap.DenH - 8f, 0.4f - 1.5f * i), x + 80f * i, 0.75f + 0.35f * i, crystalMat)); foreach (float x in new[] { GloomMap.Den0 + 80f, GloomMap.Den1 - 20f }) gloomLamps.Add(new Lamp { pos = SW(x, GloomMap.DenH + 90f, 1.4f), reach = 7f, power = 0.5f, color = new Color(0.8f, 0.5f, 1f) });
            { var w = new Stone_(54); w.Block(GloomMap.RunA / 30f, (GloomMap.RunA + 50f) / 30f, GloomMap.DenH / 30f, (GloomMap.DenH + 700f) / 30f, -3.6f, 1.4f, 3); denWallView = StonePiece("The wall she breaks", w); } foreach (var q in m.slabs) { var w = new Stone_((int)q.s.x); w.Block(q.s.x / 30f, (q.s.x + q.s.w) / 30f, (-q.s.y - q.s.h) / 30f, -q.s.y / 30f, -3.6f, 1.5f, 1); slabViews.Add(StonePiece("Floor that falls", w)); } bigMush = InG("MushSinger", SW(GloomMap.BigMush, GloomMap.DenH, -1.9f), 0f, 2.3f, mushOff); bigSize = bigMush.localScale; gloomLamps.Add(bigLamp = new Lamp { pos = SW(GloomMap.BigMush, GloomMap.DenH + 200f, 2f), reach = 20f, power = 0.3f, color = new Color(0.40f, 1f, 0.95f) }); for (float x = GloomMap.RunA + 100f; x < GloomMap.RunB; x += 260f) gloomLamps.Add(new Lamp { pos = SW(x, GloomMap.DenH + 190f, 1.2f), reach = 9f, power = 0.40f, color = new Color(0.75f, 0.6f, 1f) });
            sonarRing = fx.Glow(gloomRoot, Color.black, 1f); sonarRing.sharedMaterial.mainTexture = RingPicture(); if (sonarRing.sharedMaterial.HasProperty("_BaseMap")) sonarRing.sharedMaterial.SetTexture("_BaseMap", RingPicture());
            for (int i = 0; i < babies.Length; i++) { var v = BeastLook(Critter.GlowBat); v.root.SetParent(gloomRoot, true); v.root.gameObject.SetActive(false); babies[i] = new Baby { view = v }; }
        }
        readonly List<Transform> lakeJellies = new List<Transform>(), denCrystals = new List<Transform>(); Vector3 bigSize; Lamp bigLamp; Renderer sonarRing;
        void WaysPicture(float dt)
        {
            float T = Time.time; bool here = SX > 19000f && SX < 32500f, den = SX > 12900f && SX < 19000f; if (giantRing < 9f) giantRing += dt; float ring = Mathf.Exp(-giantRing * 3f) * Mathf.Sin(giantRing * 22f);
            for (int k = 0; k < 3; k++)
            {
                Vector2 g = GloomMap.Giants[k]; bool near = here && Mathf.Abs(SX - g.x) < 1100f, lit = GiantUp(k); giantViews[k].gameObject.SetActive(near); giantGlow[k].enabled = near; giantLamps[k].power = near ? lit ? 1.5f : 0.30f + 0.14f * (GiantHits - giantHp[k]) : 0f; if (near) { Paint_(giantViews[k], lit || giantHp[k] < GiantHits && Mathf.Repeat(T, 0.5f) < 0.12f * (GiantHits - giantHp[k])); float b = lit ? 0f : 0.02f * Mathf.Sin(T * 1.5f); giantViews[k].localScale = giantSize * 1f; giantViews[k].localScale = Vector3.Scale(giantSize, new Vector3(1f + 0.09f * ring - b, 1f - 0.11f * ring + b, 1f + 0.09f * ring - b)); giantGlow[k].transform.SetPositionAndRotation(SW(g.x, g.y + 230f, -4.5f), ToEye); LevelFx.SetGlow(giantGlow[k], (lit ? new Color(0.30f, 0.95f, 0.95f) * 0.75f : new Color(0.12f, 0.30f, 0.52f) * 0.5f)); if (!lit && Mathf.Repeat(T, 1.6f) < dt && near) fx.Mote(SW(g.x + 30f, g.y + 330f, 1f), new Vector3(0f, 0.9f, 0.5f), new Color(0.75f, 0.85f, 1f), 0.4f, 1.6f); }
                bool hall = here && WayAt == 0; doorLamps[k].gameObject.SetActive(hall); doorGlow[k].enabled = hall; openGlow[k].enabled = hall; openLamps[k].power = hall ? GiantUp(k) ? 0.15f : 0.75f + 0.15f * Mathf.Sin(T * 2.2f + k) : 0f; if (!hall) continue; bool shown = lit && hallNew != k; Paint_(doorLamps[k], shown); doorGlow[k].transform.SetPositionAndRotation(DoorLamp(k) + new Vector3(0.6f, 0.9f, 0f), ToEye); LevelFx.SetGlow(doorGlow[k], shown ? new Color(0.35f, 1f, 0.95f) * 0.8f : Color.black); openGlow[k].transform.SetPositionAndRotation(SW(OpenAt[k].x, OpenAt[k].y, 0.8f), ToEye); LevelFx.SetGlow(openGlow[k], WayGlow[k] * (GiantUp(k) ? 0.12f : 0.42f + 0.10f * Mathf.Sin(T * 2.2f + k)));
                if (!GiantUp(k) && Mathf.Repeat(T + k * 0.1f, 0.22f) < dt) { Vector2 o = OpenAt[k]; Vector2 far = k == 0 ? new Vector2(o.x + 120f, o.y) : k == 1 ? new Vector2(o.x + Random.Range(-40f, 40f), o.y + 150f) : new Vector2(o.x + 120f, o.y); Vector3 a = SW(far.x, far.y + Random.Range(-30f, 30f), 1f), b = SW(o.x, o.y, 1f); fx.Mote(a, (b - a) / 1.1f, WayGlow[k], 0.34f, 1f); }
            }
            bool gate = gm.map.solids.Contains(gm.hallGate); hallDoorView.position = SW(GloomMap.BigDoor + 20f, GloomMap.HallFloor + (gate ? 0f : -430f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((bigDoorT < 0f ? 9f : bigDoorT - 1.2f) / 1.4f)))); lidView.gameObject.SetActive(gm.map.solids.Contains(gm.holeLid));
            bool lake = here && SX > 25000f && SX < 28500f; lakeView.gameObject.SetActive(lake); if (lake) { float y = LakeNow; lakeView.position = SW(0f, y + 3f * Mathf.Sin(T * 2.1f)); for (int i = 0; i < lakeJellies.Count; i++) lakeJellies[i].position = SW(25560f + 215f * i + 14f * Mathf.Sin(T * 0.4f + i), y + 46f + 14f * Mathf.Sin(T * 1.1f + i * 2f), -2.6f); if (Mathf.Repeat(T, 0.1f) < dt) fx.Mote(SW(SX + Random.Range(-260f, 260f), y + 4f, Random.Range(-2f, 1.6f)), Vector3.up * 0.7f, new Color(0.6f, 0.9f, 1f) * 0.8f, 0.24f, 0.8f); }
            if (den) DenPicture(dt); else { sonarRing.enabled = false; foreach (var b in babies) if (b.view.root.gameObject.activeSelf) b.view.root.gameObject.SetActive(false); }
        }
        /// <summary>When she only flies past: high in the background, from right to left.</summary>
        bool PosePeek() { if (peekEcho < 0f || echoView == null) return false; float u = peekEcho / 3.4f; echoView.gameObject.SetActive(true); echoView.localScale = Vector3.one * 0.50f; echoView.SetPositionAndRotation(SW(echoX - 1500f * u, echoH + 60f * Mathf.Sin(u * 5f), -4.6f), Quaternion.Euler(0f, 150f, 0f)); echoRig?.Play("Fly", 0.2f, 1.3f); echoEyes.enabled = true; echoEyes.transform.SetPositionAndRotation(echoView.position + new Vector3(1.6f, 0.7f, 0f), ToEye); echoEyes.transform.localScale = new Vector3(4.6f, 2f, 1f); LevelFx.SetGlow(echoEyes, new Color(0.75f, 0.85f, 1f) * 0.6f); return true; }
    }
}
