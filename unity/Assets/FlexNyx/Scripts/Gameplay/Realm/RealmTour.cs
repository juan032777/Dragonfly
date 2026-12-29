#if UNITY_EDITOR
using System.IO;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Pictures for checking, only in the editor: reads Builds/shots/tour.txt when F6 is pressed and does what it says, line by line. side x h lantern · foot z x · air x y z ·
    /// go x z · wait s · stick x y s · jump · hold s · fire s · gold · act · shot name · call Method · skip s. Drives the game the way the test player does.
    /// </summary>
    public partial class RealmLevel
    {
        string[] trip; int tripAt; float tripWait; Vector2 tripStick; float tripStickT, tripFire, tripHold, tripItem; bool tripJump, tripAct; int tripSwing;
        /// <summary>A new game from here, without the movies.</summary>
        void FreshStart() { NewRun(); while (save.explored.Count < MapN) save.explored.Add(0); ShowClouds(); introDone = true; welcomeHere = false; Light(doorIn, false); doorIn.ajar = doorIn.open = 0f; Hush(); glance = 0f; diffOpen = false; mapLevel = null; guideOn = false; playT = 0f; teach = null; teachRest = 1f; StandAt(new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z), map.start.yaw); }
        void EndGreys() { foreach (var g in greys.all.ToArray()) if (g.Alive && g.group == WelcomeGroup) HitGrey(g, 99f, Vector3.up, g.Chest, true); }
        /// <summary>The doors scene again, with nothing in the way.</summary>
        void SeeDoors() { teach = null; save.taught = 0xffff; save.welcomed = true; save.doorsSeen = 0; EndGreys(); Light(doorIn, false); doorIn.ajar = doorIn.open = 0f; OpenDoorsScene(levels[0]); }
        void SceneNow() { FillJar(); GoldFilm(() => { }); }
        void NoBoxes() { teach = null; save.taught = 0xffff; }
        void SoulNow() { CountSoul(Me + Vector3.forward * 6f); }
        void TripleNow() { Fill(Charge.Triple, "Triple!", Me + Vector3.forward * 6f); }
        void BarTo90() { Soul_.Bar = 90; }
        void NoScene() { GameState.Data.settings.skipChange = true; }
        void WithScene() { GameState.Data.settings.skipChange = false; }
        void NextBox() { teachT = 1f; NextLesson(); }
        void DoorTwo() { save.welcomed = true; save.trail |= 2; save.doorsSeen &= ~4; save.beach = 0; trailPage = 0; Light(beachIn, false); beachIn.ajar = beachIn.open = 0f; toldDoor2 = false; }
        void AtDoorTwo() { Vector3 p = beachIn.Spot(3f, 0f, -14f); p.y = land.Height(p.x, p.z); StandAt(p, beachIn.yaw - 8f); land.Update(p, true); }
        void AtDoorOut() { Vector3 p = doorOut.Spot(0f, 0f, -6f); p.y = land.Height(p.x, p.z); StandAt(p, doorOut.yaw + 180f); land.Update(p, true); }
        void AtBeachOut() { Vector3 p = beachOut.Spot(2f, 0f, -13f); p.y = land.Height(p.x, p.z); StandAt(p, beachOut.yaw - 6f); land.Update(p, true); }
        void WearEcho() { var c = GameState.Data.cosmetics; if (!c.nyxSkins.Contains("littleecho")) c.nyxSkins.Add("littleecho"); c.nyxSkin = "littleecho"; Outfits.DressAll(); }
        void WearOld() { GameState.Data.cosmetics.nyxSkin = "default"; GameState.Data.cosmetics.nyxSkins.Remove("littleecho"); Outfits.DressAll(); }
        void SaveBits(int bits) { save.beach |= bits; }
        void PageSix() { trailPage = 6; }
        void PageOff() { trailPage = 0; beachAsk = 5f; }
        void Hardness(int n) { Difficulty.Level = n; SetHearts(); }
        void PageNow(int g) { paused = true; settings = howOpen = false; tab = 3; bagPage = GunsPage; gunSel = (Gun)g; }
        void LearnSpin(int told) { FlexNyx.Save.GameState.Data.moves = told == 1 ? 3 : 1; if (told == 1) save.taught |= 1 << 9; if (told == 2) save.taught &= ~(1 << 9); }
        void UpHere() { Vector3 p = Me + Vector3.up * 28f; flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(p, camYaw); flyLook = 0f; Set(Mode.Fly); }
        void ClockTo(int s) { MoveClock(s); }
        void ShootMe() { Vector3 f = sim.Forward; greys.Fire(sim.Position + f * 9f, -f, 22f); greys.Fire(sim.Position + f * 11f + Vector3.up, -f, 22f); }
        void SpinSay() { int b = 0; foreach (var q in greys.shots) if (q.on && q.back) b++; Debug.Log($"[Tour] note spin {Spinning} t {spinT:0.00} safe {safeT:0.00} hearts {hearts} back {b} pos {sim.Position} moves {FlexNyx.Save.GameState.Data.moves} guide {guideOn} {guideName}"); }
        void RackGo(int far) { Vector3 p = rackAt + Dir_(rackYaw) * far; p.y = land.Height(p.x, p.z) + 1f; StandAt(p, rackYaw + 180f); land.Update(p, true); }
        void GunNow(int g) { Know((Gun)g); arms.slot[0] = (Gun)g; arms.ammo[0] = GunInfo.Of((Gun)g).most; arms.slot[1] = Gun.None; arms.Use(1); GunChanged(); }
        /// <summary>Three soldiers in front of him to shoot at: 0 Scouts, 1 Troopers, 2 Shields.</summary>
        void Targets(int k) { foreach (var g in greys.all.ToArray()) if (g.Alive && g.group == 77) HitGrey(g, 99f, Vector3.up, g.Chest, true); welcomeHere = true; save.welcomed = true; for (int i = -1; i <= 1; i++) { var q = Quaternion.Euler(0f, camYaw, 0f); var p = walk.Position + q * new Vector3(i * 2.6f, 0f, 11f); p.y = land.Height(p.x, p.z) + 0.2f; AddGrey((GreyKind)k, p, 77, 30f, false).yaw = camYaw + 180f; } }
        void ToHornet() { var q = picks.Find(k => k.keep); if (q != null) { walk.Position = q.pos - Vector3.up; } for (int i = 0; i < 2; i++) { arms.slot[i] = Gun.None; } arms.Use(0); GunChanged(); }
        void StarsNow() { EchoDo(Echo_.Dizzy); echoTrick = true; }
        /// <summary>The Termite Queen lies on her back beside him.</summary>
        void QueenStars() { queenX = SX + 260f; queenRound = 0; queenHp = QueenHpFull; QueenDo(Queen_.Stun); }
        void ToRack() { Owned.known = 1022; arms.slot[0] = arms.slot[1] = Gun.None; arms.Use(0); GunChanged(); walk.Position = rackAt + Dir_(rackYaw) * 6f; walk.Yaw = camYaw = rackYaw + 180f; }
        void GunNote() { Debug.Log($"[Tour] note gun {arms.Current} ammo {arms.Ammo} heat {gunHeat:0.00} alive {greys.Alive(77)}/{greys.Alive(WelcomeGroup)} known {Owned.known} echo {echoHp:0.0} round {denRound} queen {queenHp:0.0} {queen} ground {picks.FindAll(q => q.kind == PickKind.Ammo && !q.gone).Count}"); }
        void DenGo(int n) { film = null; glance = 0f; gloomStuck = true; if (!gm.map.solids.Contains(gm.gate)) gm.map.solids.Add(gm.gate); ShowEcho(GloomMap.Den0 + 650f, EchoPerch0); denRound = n; echoHp = DenLife; echoRest = 0.5f; swoopT = 1f; EchoDo(Echo_.Listen); }
        /// <summary>Shows for a moment where touching her hurts (red = body).</summary>
        void Balls() { int n = PlaceBalls(); float k = echoView.localScale.x * EchoSkin; for (int i = 0; i < n; i++) fx.Mote(SW(ballAt[i].x, ballAt[i].y, 0.2f), Vector3.zero, echoBalls[i].body ? new Color(1f, 0.2f, 0.2f) : new Color(1f, 0.9f, 0.2f), echoBalls[i].r * 4f * k, 0.4f); Debug.Log("[Tour] balls " + string.Join(" ", System.Array.ConvertAll(ballAt, b => $"{b.x - echoX:0},{b.y - echoH:0}"))); }
        void TourMap() { paused = true; tab = 1; }
        void NoPause() { paused = false; }
        void Card() => mapLevel = mapLevel == null ? levels[0] : null;
        void StepTour(float dt)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current; if (kb != null && kb.f6Key.wasPressedThisFrame && File.Exists("Builds/shots/tour.txt")) { trip = File.ReadAllLines("Builds/shots/tour.txt"); tripAt = 0; tripWait = 0.2f; Debug.Log("[Tour] on"); }
            if (trip == null) return; float real = Time.unscaledDeltaTime; if (tripStickT > 0f) tripStickT -= real; if (tripFire > 0f) tripFire -= real; if (tripHold > 0f) tripHold -= real; if (tripItem > 0f) tripItem -= real; input.Drive(tripStickT > 0f ? tripStick : Vector2.zero, Vector2.zero, tripFire > 0f, tripHold > 0f, tripJump, tripAct, false); input.DriveItem(tripItem > 0f); tripJump = tripAct = false;
            tripWait -= real; int most = 0; while (trip != null && tripWait <= 0f && most++ < 20)
            {
                if (tripAt >= trip.Length) { trip = null; Debug.Log("[Tour] done"); return; } var w = trip[tripAt++].Trim().Split(' '); float F(int i, float or = 0f) => i < w.Length && float.TryParse(w[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : or;
                switch (w[0])
                {
                    case "side": if (place != Place.Trail) { EnterTrail(true); film = null; glance = 0f; } LeaveSide(); hearts = maxHearts; halfGone = false; { int lit = (int)F(3, 1f); point = new Point_ { at = SW(F(1), F(2)), side = lit }; EnterSide(lit, F(1), F(2)); } break;
                    case "foot": if (place != Place.Trail) { EnterTrail(true); film = null; glance = 0f; } LeaveSide(); route.flying = false; route.minZ = -999f; route.maxZ = 9999f; { Vector3 p = TRP(TrailRoute.OnWay(F(1), F(2))); StandAt(p, F(3)); point = new Point_ { at = p }; checkpoint = lastDry = p; } break;
                    case "air": if (place != Place.Trail) { EnterTrail(true); film = null; glance = 0f; } LeaveSide(); point = new Point_ { at = TL(F(1), F(2), F(3)), fly = true }; FlyAt(point.at, 0f); break;
                    case "beach": if (place != Place.Beach) { EnterBeach(true); film = null; glance = 0f; shadow.gameObject.SetActive(true); } { Vector3 p = BP(BeachRoute.On(F(1), F(2))); p.y = solids.Floor(p.x, p.z, p.y + F(4, 12f)); StandAt(p, F(3)); beachDry = p; } break;
                    case "gloom": if (place != Place.Beach) { EnterBeach(true); film = null; glance = 0f; } EnterGloom((int)F(1, 3f), F(2, -1f), F(3)); break;
                    case "castle": { Vector3 p = BP(BeachRoute.InCastle(F(1) * Mathf.Deg2Rad, F(2), F(3) + 0.3f)); if (!shore.gateOpen) ResetShell(true); StandAt(p, F(4)); beachDry = p; } break;
                    case "go": if (place != Place.Out) LeaveInside(); { Vector3 p = new Vector3(F(1), 0f, F(2)); p.y = solids.Floor(p.x, p.z, land.Height(p.x, p.z) + F(4, 3f)); StandAt(p, F(3)); land.Update(p, true); } break;
                    case "wait": tripWait = F(1); break;
                    case "stick": tripStick = new Vector2(F(1), F(2)); tripStickT = F(3); break;
                    case "jump": tripJump = true; tripHold = F(1, 0.15f); tripWait = 0.02f; break;
                    case "hold": tripHold = F(1); break;
                    case "fire": tripFire = F(1); break;
                    case "item": tripItem = F(1, 0.1f); break;
                    case "swing": if (sf == null || sf.SwingOn == null || sf.SwingOn.w <= 0f || sf.SwingOn.th < 0.6f) { if (F(1) <= 0f || tripSwing++ < 400) { tripAt--; tripWait = 0.01f; break; } } tripSwing = 0; tripJump = true; tripWait = 0.02f; break;
                    case "act": tripAct = true; tripWait = 0.02f; break;
                    case "speed": Time.timeScale = F(1, 1f); break;
                    case "safe": noHurt = F(1) > 0f; break;
                    case "shot": ScreenCapture.CaptureScreenshot("Builds/shots/t_" + w[1] + ".png"); tripWait = 0.1f; break;
                    case "note": Debug.Log($"[Tour] {string.Join(" ", w)} side {(sideOn ? SX : 0f):0},{(sideOn ? SH : 0f):0} me {Me} hearts {hearts} mode {mode} film {(film != null ? film.id : glance > 0f ? glanceId : "none")} song {songOn} echo {echo} {echoX:0},{echoH:0} round {denRound} queen {queenHp:0.0} {queen} safe {safeT:0.0}"); break;
                    case "call": { var m = GetType().GetMethod(w[1], System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); if (m == null) { Debug.LogWarning("[Tour] no " + w[1]); break; } var ps = m.GetParameters(); var a = new object[ps.Length]; for (int i = 0; i < a.Length; i++) a[i] = ps[i].ParameterType == typeof(float) ? F(2 + i) : ps[i].ParameterType == typeof(int) ? (int)F(2 + i) : ps[i].ParameterType == typeof(bool) ? F(2 + i) > 0f : ps[i].ParameterType == typeof(string) ? (2 + i < w.Length ? w[2 + i] : null) : ps[i].HasDefaultValue ? ps[i].DefaultValue : null; m.Invoke(this, a); break; }
                    case "set": { var f = GetType().GetField(w[1], System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance); if (f != null) f.SetValue(this, f.FieldType.IsEnum ? System.Enum.ToObject(f.FieldType, (int)F(2)) : f.FieldType == typeof(float) ? F(2) : f.FieldType == typeof(int) ? (int)F(2) : (object)(F(2) > 0f)); break; }
                    case "acorn": sm.acornX = TrailSideMap.PlateX - 40f; sm.acornH = 40f; acornV = 60f; break;
                    case "plug": foreach (var l in sm.lights) if (Mathf.Abs(l.x - F(1)) < 5f) OpenLight(l); break;
                }
            }
        }
    }
}

#endif
