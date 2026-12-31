using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, Tropical Beach (claude/level-2-final-plan.md; built in the parts of claude/level-2-build-parts.md). Build part 2 is here: the driftwood doors in the open world and
    /// the scene that opens them after level 1, going in and out, and the beach up to the first lantern.
    /// The shape is in BeachRoute.cs, the look in RealmBeachLook.cs, crabs, gulls and Tumble's ring in RealmBeachLife.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Seconds of the first view; how strong an umbrella throws him (14 = about 5 m, 6 with JUMP held); how high its top stands over the sand; how wide it is.</summary>
        const float BeachFilm = 5.6f, BrollyUp = 14f, BrollyTop = 1.7f, BrollyWide = 2.7f;
        /// <summary>The umbrellas: z, metres to the side of the middle, colour (0 blue, 1 yellow, 2 red), how strong, on a ledge this high (0 = on the sand).</summary>
        static readonly float[][] Brollies = { new[] { 57f, 4.5f, 1f, 14f, 0f }, new[] { 70.5f, 9.6f, 0f, 14.5f, 1f }, new[] { 106.2f, 1.5f, 2f, 14.5f, 0f }, new[] { 143f, -1f, 1f, 16f, 0f } };
        /// <summary>The ledges beside the path: z, side, height of the top above the sand there, size, turned.</summary>
        static readonly float[][] Ledges = { new[] { 67f, 10f, 5.2f, 1.05f, 0f }, new[] { 82f, 10.5f, 10.2f, 0.95f, 40f } };

        // ---------------------------------------------------------------- the doors in the open world

        const int BeachSaved = 1, BeachWon = 2, BeachSeen = 64, BeachPlayed = 128, BeachTop = 256, BeachSplit = 512, BeachWaved = 1024, ShellBit = 4; Doors beachIn, beachBack; float beachAsk; bool toldDoor2; bool BeachOpen => TrailBeaten && (save.doorsSeen & 4) != 0;
        void SetUpBeach()
        {
            // A spot looked up on the map: flat, no palm in front of it, a few steps from the beach's lantern, the sea behind.
            Vector3 at = new Vector3(-358f, 0f, -406f); at.y = land.Height(at.x, at.z); beachIn = MakeDoors(at, 195f, null, true, "Beach"); foreach (var b in breaks.ToArray()) { Vector3 l = Quaternion.Euler(0f, -beachIn.yaw, 0f) * (b.mid - at); if (Mathf.Abs(l.x) < 10f && l.z > -14f && l.z < 5f) { plants.Show(b.item, false); breaks.Remove(b); } } Light(beachIn, BeachOpen); SetUpBeachOut();
        }
        void StepBeachDoors(float dt, Vector3 me)
        {
            // Level 1 is beaten: once, as soon as they are outside again and nothing else is going on, the driftwood doors wake up.
            if (TrailBeaten && !beachIn.lit && (save.doorsSeen & 4) == 0 && doorsSoon <= 0f && trailPage == 0 && !changeBack && !Talking && fightT <= 0f && film == null && !Racing && ride == null && mount == null && trailAsk < 3.4f) { doorsNext = 1; doorsSoon = 1.4f; }
            float n0 = Vector3.Distance(me, beachIn.at), n1 = Vector3.Distance(me, beachOut.at), n = Mathf.Min(n0, n1); StepDoors(beachIn, dt, n0); StepDoors(beachOut, dt, n1); var d = n0 < n1 ? beachIn : beachOut; if (n > 26f) { beachAsk = 0f; return; } if (beachAsk > 0f) beachAsk -= dt; if (!d.lit) { if (n < 9f && toastT <= 0f && mode == Mode.Walk) Toast(d == beachOut ? "Driftwood doors, here? Something opens them from the inside" : "Kelp and sand hold these doors shut"); return; }
            if (n < 22f && !toldDoor2 && d == beachIn && !Talking) { toldDoor2 = true; Toast("Level 2: Tropical Beach. The doors are open"); } if (mode == Mode.Fly && n < 10f && toastT <= 0f) Toast("Land to go in"); if (mode != Mode.Walk || mount != null || beachAsk > 0f) return;
            Vector3 l = Quaternion.Euler(0f, -d.yaw, 0f) * (me - d.at); if (l.z < 0.2f || l.z > 4f || Mathf.Abs(l.x) > 3.2f || l.y < -2f || l.y > 4f) return; if ((save.beach & BeachWon) != 0) { trailPage = d == beachIn ? 6 : 7; return; } Through(() => EnterBeach(false));
        }
        /// <summary>What they say when level 2 opens (drafts).</summary>
        void StoryAfterBeachDoors() { Say("Flex", "Doors made of driftwood?"); Say("Nyx", "And I can smell the sea."); }

        // ---------------------------------------------------------------- going in and out

        GameObject beachRoot; BeachRoute shore; int beachFalls; bool beachLamp; Transform beachLight; Vector3 beachDry; float beachDryYaw, beachT; Vector3 BP(Vector3 local) => BeachRoute.O + local; Vector3 BeachMe => Me - BeachRoute.O;
        /// <summary>Started somewhere in the middle with a test button: the time and the falls don't count.</summary>
        bool beachCut;
        void EnterBeach(bool fresh, int part = 0)
        {
            beachCut = part > 0; teach = null; EndJar(); if (fresh) runSeen.Clear(); songFell.Clear(); Hush(); if (place != Place.Out) LeaveInside(); if (gunner != null) OffCannon(); place = Place.Beach; paused = false; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); foreach (var v in pals) PutAway(v); pals.Clear(); lamps.Clear();
            foreach (var g in greys.all) { onHold.Add(g); if (views.TryGetValue(g, out var gv)) { gv.root.gameObject.SetActive(false); gv.beam.enabled = false; if (gv.glow != null) gv.glow.enabled = false; } } greys.all.Clear(); comeBack = beachIn.Spot(0f, 0f, -7f); comeYaw = beachIn.yaw + 180f; if (shore == null) shore = new BeachRoute(); solids.beach = shore; ceilingWas = tuning.ceiling; tuning.ceiling = 1400f; if (beachRoot == null) BuildBeach(); beachRoot.SetActive(true); ResetBeach(); SaveGuns(); BeachSky(); fx.PlayMusic("BeachDay", 1f);
            if (part == 0 && fresh) save.beach &= ~(GloomBits | TunnelBits); if (part == 9) { save.beach = save.beach & ~(BeachSaved | GloomBits | TunnelBits) | BeachTop; beachT = 0f; beachFalls = 0; LightBeachLamp(false); StartAtTop(); EnterTunnel(false); return; } if (part >= 13) { save.beach = save.beach & ~(BeachSaved | BeachTop | GloomBits) | BeachSplit; beachT = 0f; beachFalls = 0; LightBeachLamp(false); glowLook = 1; if (part == 17) StartShaft(false); else if (part == 18) EnterGloom(8); else if (part == 20) EnterGloom(4, GloomMap.HallX - 240f, GloomMap.HallH); else EnterGloom(part - 10); return; }
            if (part == 8) { save.beach = save.beach & ~BeachSaved | BeachTop; beachT = 0f; beachFalls = 0; LightBeachLamp(false); StartAtTop(); StartFlight(false); return; }
            // Going on: from the last lantern, the way out, or the split.
            if (!fresh && part == 0 && (save.beach & GloomBits) != 0) { beachT = save.beachClock; beachFalls = save.beachSlips; LightBeachLamp(false); int b_ = save.beach; if ((b_ & WaveBit) != 0) StartFlight(false); else if ((b_ & GloomOut) != 0) StartShaft(false); else { glowLook = 1; EnterGloom((b_ & GloomDen) != 0 ? 6 : (b_ & GloomFive) != 0 ? 5 : (b_ & GloomSong) != 0 ? 7 : (b_ & GiantBit * 7) != 0 && (b_ & HallDone) == 0 ? 8 : (b_ & GloomFour) != 0 ? 4 : 3); } Toast("Starting from the lantern"); return; }
            if (!fresh && part == 0 && (save.beach & TunnelIn) != 0) { beachT = save.beachClock; beachFalls = save.beachSlips; LightBeachLamp(false); StartAtTop(); EnterTunnel((save.beach & TunnelDark) != 0); return; }
            if (part == 3) { save.beach &= ~BeachSaved; beachT = 0f; beachFalls = 0; LightBeachLamp(false); point = new Point_ { at = BP(BeachRoute.On(LampZ + 1f)) }; ResetBeachLife(); checkpoint = beachDry = BP(BeachRoute.On(RocksFrom)); StandAt(checkpoint, 0f); Toast("Level 2: from the rocks"); return; }
            if (part == 4) { save.beach &= ~(BeachSaved | BeachTop); beachT = 0f; beachFalls = 0; LightBeachLamp(false); point = new Point_ { at = BP(ShoreSpot) }; ResetBeachLife(); checkpoint = beachDry = point.at; StandAt(checkpoint, 0f); Toast("Level 2: from the far shore"); return; }
            if (part == 5) { save.beach = save.beach & ~BeachSaved | BeachTop; beachT = 0f; beachFalls = 0; LightBeachLamp(false); StartAtTop(); topT = WaveAfter - 1.5f; return; }
            if (!fresh && (save.beach & BeachTop) != 0) { beachT = save.beachClock; beachFalls = save.beachSlips; LightBeachLamp(false); StartAtTop(); return; }
            bool later = !fresh && (save.beach & BeachSaved) != 0; if (!later) save.beach &= ~(BeachSaved | BeachTop); beachT = later ? save.beachClock : 0f; beachFalls = later ? save.beachSlips : 0; if (later) { LightBeachLamp(false); point = new Point_ { at = BP(BeachRoute.On(LampZ + 1f)), yaw = 0f }; ResetBeachLife(); checkpoint = beachDry = point.at; StandAt(point.at, 0f); Toast("Starting from the lantern"); } else { point = new Point_ { at = BP(BeachRoute.On(2f)), yaw = 0f }; checkpoint = beachDry = point.at; StandAt(point.at, 0f); FilmBeach(); }
        }
        void LeaveBeach()
        {
            if (beachRoot == null || solids.beach == null) return; EndJar(); LeaveTunnel(); LeaveGloom(); LeaveShaft(); glowLook = 0; if (!byDoor) LevelLooks.Wear(""); foreach (var g in onHold) { greys.all.Add(g); if (views.TryGetValue(g, out var gv)) gv.root.gameObject.SetActive(true); } onHold.Clear(); solids.beach = null; ClearSling(); ResetWave(); rider?.SetVisible(false); sky.gameObject.SetActive(true); tuning.ceiling = ceilingWas; ClearBeachLife(); beachRoot.SetActive(false); film = null; toss = null; walk.runSpeed = RunSpeeds[save.runSpeed]; flexView.gameObject.SetActive(true); Clock_();
        }
        void ResetBeach() { foreach (var b in bits) b.got = false; foreach (var g in hiddens) { g.got = false; g.view.gameObject.SetActive(true); } film = null; toss = null; swing = -1; climbing = false; halfGone = false; beachLamp = false; beachLight.gameObject.SetActive(false); foreach (var b in brollies) b.t = 9f; ResetWave(); topLamp = false; if (topLight != null) topLight.gameObject.SetActive(false); ResetShell(false); ShutCastleChest(); ResetBack(); ResetCellar(); ResetBeachLife(); }

        // ---------------------------------------------------------------- the order of things

        const float LampZ = 168f;
        void StepBeach(float dt, Vector3 l, bool foot)
        {
            if (tunnelOn) { StepUnder(dt, l, foot); return; } if (gloomOn || shaftOn || eveningRoot != null && eveningRoot.gameObject.activeSelf) return; beachT += dt; save.beachClock = beachT; save.beachSlips = beachFalls; Vector3 me = Me; BeachSky(); DrawBits(me, dt); StepFinds_(dt, me); StepPrize(dt); StepBrollies(dt, me); StepBeachLife(dt, l, foot); StepSand(dt, me, foot); StepRocks(dt, l, foot); StepSlings(dt); StepShell(dt, l, foot); StepCastle(dt, l, foot); StepWave(dt, foot);
            // The camera turns along the beach by itself while he runs on; never while he's in the air or right after you turned the view.
            if (lookWait > 0f) lookWait -= dt; if (input.Looking) lookWait = 3f; if (foot && lookWait <= 0f && walk.OnGround && input.Steer.y > 0.35f && Mathf.Abs(input.Steer.x) < 0.6f && !Aiming && (l.z < 197f || l.z > 262f && l.z < 350f)) { Vector3 on = l.z > 326f ? new Vector3(BeachRoute.CastleX, 0f, BeachRoute.CastleZ - 14f) - l : BeachRoute.On(l.z + 12f) - BeachRoute.On(l.z - 1f); camYaw = Mathf.MoveTowardsAngle(camYaw, Mathf.Atan2(on.x, on.z) * Mathf.Rad2Deg, 45f * dt); }
            if (foot && walk.OnGround && l.y > 0.25f) { BeachRoute.Way(l.z, out float cx, out _, out float w); if (l.x > cx - w - 2f && (l.z < 186f || l.z > 258f)) { beachDry = walk.Position; beachDryYaw = camYaw; } }
            StepBack(dt, l, foot); if (foot && !Slinging && film == null && inBlack == null && Bob(dt, BeachRoute.O.y, beachDry, "Splash! Nyx pulls you out")) return;      // no heart lost in the water (P, Dec 31)
            if (foot && l.z > 97f && l.z < 111f && walk.OnGround && TellOnce(40)) { tip = "Jump on the umbrella!"; tipT = 4f; }
            if (!beachLamp && Vector3.Distance(me, BP(LampAt)) < 7f) { LightBeachLamp(true); point = new Point_ { at = BP(BeachRoute.On(LampZ + 1f)), yaw = 0f }; checkpoint = point.at; if (hearts < maxHearts || halfGone) { halfGone = false; hearts = maxHearts; heartShake = 0.4f; } save.beach |= BeachSaved; GameState.Save(); Say("Nyx", "See the castle? Somebody lives there."); Say("Flex", "Somebody with a lot of buckets."); }
        }
        static readonly Vector3 LampAt = BeachRoute.On(LampZ, 5.5f);
        void LightBeachLamp(bool show) { beachLamp = true; beachLight.gameObject.SetActive(true); if (!show) return; fx.Play("Chime", 1f); fx.Play("Star", 0.6f); fx.Burst(BP(LampAt) + Vector3.up * 1.8f, new Color(1f, 0.75f, 0.35f), 50, 5f, 0.35f, 1f); Toast("Lantern lit. You go on from here"); }
        /// <summary>Into the deep water: half a heart on Normal, a whole one on Hard, nothing on Easy. False when that was the last one.</summary>
        bool BeachFall()
        {
            save.beachSlips = ++beachFalls; RepFall(!noHurt && Difficulty.Level > 0); if (noHurt || Difficulty.Level == 0) return true; heartShake = 0.5f; fx.Play("Hurt", 0.6f); if (Difficulty.Level == 1 && !halfGone) { halfGone = true; return true; } halfGone = false; hearts--; save.heartsLost++; if (hearts > 0 || UseGolden()) return true; BeachDown(); return false;
        }
        void BeachDown() { RepOver(); halfGone = false; hearts = maxHearts; safeT = 3f; Difficulty.Lost("beach"); if (Difficulty.OfferEasy) diffOpen = true; fx.Play("GameOver", 0.6f); Through(() => { if (shaftOn) { StartShaft(shaftHalf); Toast("Nyx caught you. Try again from here"); return; } if (gloomOn) { GloomBack(); return; } if (tunnelOn) { TunnelBack(); return; } if (waveS == Wave_.Fly) { StartFlight(waveHalf); Toast("Nyx caught you. Try again from here"); return; } pushKeep = shellS == Big_Shell.Push ? shellAt - 4f : shellS == Big_Shell.Dash ? -1f : -999f; ResetShell(point.at.z - BeachRoute.O.z > 340f); ResetBeachLife(); StandAt(point.at, point.yaw); beachDry = point.at; Toast("Nyx caught you. Try again from here"); }); }

        // ---------------------------------------------------------------- umbrellas

        class Brolly { public Vector3 at; public Transform view; public float t = 9f, up; } readonly List<Brolly> brollies = new List<Brolly>();
        void StepBrollies(float dt, Vector3 me)
        {
            foreach (var b in brollies)
            {
                if (walk.JustBounced && mode == Mode.Walk && b.t > 0.2f && new Vector2(me.x - b.at.x, me.z - b.at.z).magnitude < BrollyWide + 0.6f && Mathf.Abs(me.y - b.at.y) < 1.6f) { b.t = 0f; fx.Play("Pop", 0.9f, 0.05f, 0f); fx.Play("Flap", 0.7f); fx.Burst(b.at, new Color(1f, 0.95f, 0.8f), 16, 3.5f, 0.3f, 0.5f); }
                if (b.t > 1.6f) continue; b.t += dt; float k = Mathf.Exp(-b.t * 4f) * Mathf.Cos(b.t * 21f); b.view.localScale = new Vector3(1f + 0.16f * k, 1f - 0.30f * k, 1f + 0.16f * k);
            }
        }

        // ---------------------------------------------------------------- the first view

        /// <summary>The driftwood doors open on white sand and a bright sea; far away the sandcastle with its flag; then the camera settles behind him.</summary>
        void FilmBeach()
        {
            beachBack.open = 1f; Vector3 a = BP(BeachRoute.On(-3.4f)), b = BP(BeachRoute.On(2f)); bool seen = (save.beach & BeachSeen) != 0, bird = false; save.beach |= BeachSeen; glance = glanceLong = BeachFilm + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); Vector3 castle = BP(new Vector3(BeachRoute.CastleX, BeachRoute.CastleY + 13f, BeachRoute.CastleZ)); Vector3 end = b + Vector3.up * 1.35f - Quaternion.Euler(14f, 0f, 0f) * Vector3.forward * 6f + Vector3.up * 0.5f;
            film = new Film { time = BeachFilm, fast = seen, end = () => { Big("Tropical Beach"); fx.Play("LevelStart", 0.6f); StandAt(b, 0f); shadow.gameObject.SetActive(true); }, step = (t, dt) =>
            {
                float u = Mathf.Clamp01(t / 1.7f); walk.Position = Vector3.Lerp(a, b, u); bodyYaw = 0f; SyncFlex(); flexRig?.SetVisible(true); flexRig?.Play(u < 1f ? "Walk" : "Idle", 0.2f, 1.2f); nyxView.SetPositionAndRotation(walk.Position + new Vector3(2.0f, 2.4f + 0.12f * Mathf.Sin(t * 2.1f), 0.4f), Quaternion.identity); nyxRig?.Play("Hover", 0.2f); beachBack.ajar = 0f; if (dt > 0f) { StepDoors(beachBack, dt, t < 1.5f ? 0f : 99f); StepBeachLife(dt, walk.Position - BeachRoute.O, false); }
                if (dt > 0f && !bird && t > 1.5f) { bird = true; fx.Play("Gull", 0.5f); }
                // From in front of the doors, up and round to the castle, and back down behind him.
                float k = S(1.4f, 3.0f, t), home = S(4.0f, BeachFilm, t); Vector3 eye = Vector3.Lerp(BP(new Vector3(-2.6f, 4.9f, 13f)), BP(new Vector3(-7f, 9.5f, 6f)), k), look = Vector3.Lerp(walk.Position + new Vector3(0.3f, 2.4f, 0f), castle, S(1.4f, 2.7f, t)); Shot(Vector3.Lerp(eye, end, home), Vector3.Lerp(look, b + new Vector3(0f, 1.6f, 30f), home), Mathf.Lerp(Mathf.Lerp(46f, 19f, S(1.7f, 3.3f, t)), Fov - (cam.aspect < 1f ? 14f : 0f), home));
            } }; film.step(0f, 0f);
        }
    }
}
