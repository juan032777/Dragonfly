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
        /// <summary>Is there a way for his feet along the road of this level? Says where all lanes are shut, or how many are open.</summary>
        void RoadCheck(int to)
        {
            int shut = 0, few = 0; string where = ""; for (float z = 2f; z < to; z += 0.5f)
            {
                int open = 0; for (float s = -5f; s <= 5f; s += 0.5f) { Vector3 p = place == Place.Beach ? BP(BeachRoute.On(z, s)) : TRP(TrailRoute.OnWay(z, s)); p.y = solids.Floor(p.x, p.z, p.y + 0.6f) + 0.05f; var q = p; if (!solids.Push(ref q, RealmWalk.Radius, RealmWalk.Height)) open++; } if (open == 0) { shut++; if (where.Length < 200) where += $" {z:0}"; } else if (open < 5) few++;
            }
            Debug.Log($"[Tour] road {place} to {to}: shut {shut} at{where}, narrow {few}");
        }
        /// <summary>Can he stand next to everything he has to reach in the open world?</summary>
        void ReachCheck()
        {
            int all = 0; foreach (var m in marks.ConvertAll(k => k.pos)) One("mark", m); foreach (var l in lanterns) One("lantern " + l.area.name, LanternSpot(l)); foreach (var s in secrets) if (!s.side) One("stone " + s.i, s.stone - Quaternion.Euler(0f, s.yaw, 0f) * Vector3.forward * 1.6f); foreach (var t in talkers) One("talker", t.pos); foreach (var k in picks) One("gun", k.pos); foreach (var c in chests) One("chest", c.pos); foreach (var p in prisoners) One("frog", p.pos); One("rack", rackAt); foreach (var s in sketches) One("drawing", s.at); foreach (var l in looks) One("lookout", l.at); One("doors 1", doorIn.Spot(0f, 0f, -5f)); One("doors 2", beachIn.Spot(0f, 0f, -5f)); Debug.Log($"[Tour] reach: looked at {all}");
            void One(string n, Vector3 at) { all++; int free = 0; for (int i = 0; i < 16; i++) { Vector3 p = at + Dir_(i * 22.5f) * 2f; p.y = solids.Floor(p.x, p.z, at.y + 1f) + 0.05f; var q = p; if (!solids.Push(ref q, RealmWalk.Radius, RealmWalk.Height)) free++; } if (free < 5) Debug.Log($"[Tour] reach: {n} {at:0} only {free} of 16 free"); }
        }
        void NyxNote() { Vector3 p = nyxView.position, b = p - Vector3.up * 0.8f, q = b; bool in_ = solids.Push(ref q, 0.8f, 1.4f); Debug.Log($"[Tour] nyx {p:0.0} from him {(p - Me).magnitude:0.0} touches {in_} shell {(bigShell != null ? (bigShell.position - p).magnitude : 0f):0.0} {shellS} at {shellAt:0} me {Me:0.0} turbo {Turbo}"); }
        void MothNote()
        {
            int g = 0, air = 0, gone = 0; foreach (var m in wild) { if (m.gold) g++; if (m.air) air++; if (m.gone) gone++; } int left = 0, gl = 0; float first = 0f; foreach (var b in bits) { if (!b.got) left++; if (b.gold) gl++; if ((b.at - BeachRoute.O).magnitude < 110f) first++; }
            Debug.Log($"[Tour] moths wild {wild.Count} golden {g} air {air} gone {gone} | in the levels {bits.Count} golden {gl} left {left}, beach first part {first} | wallet {GameState.Data.wallet.moths} to the next heart {save.mothSum} golden hearts {save.golden} drawn {mothSets[0].n} {mothSets[1].n} full {mothSets[2].n} {mothSets[3].n}");
        }
        void ToMoth(int i) { WildMoth m = wild[Mathf.Min(i, wild.Count - 1)], q = wild[Mathf.Min(i + 1, wild.Count - 1)]; Vector3 d = m.at - q.at; d.y = 0f; Vector3 p = q.at + (q.at - m.at).normalized * 7f; if (m.air) { flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); Set(Mode.Fly); land.Update(p, true); return; } p.y = solids.Floor(p.x, p.z, q.at.y + 2f); StandAt(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); land.Update(p, true); }
        void AtTanks() { LeaveInside(); save.shipDown = true; LandShip(); GoInside(Place.Ship, new Vector3(0f, 0f, 66f), 0f); stage = 1; SendAway(GuardGroup); SendAway(HallGroup); SendAway(HoldGroup); }
        void RideNow(int k) { Hush(); LeaveInside(); StartRide((RideKind)k, () => OutFlying(new Vector3(0f, 60f, -300f), 0f)); }
        /// <summary>The cartoon look on or off, with a line round the things here (P, Dec 31: first only as a try at the start of level 2).</summary>
        void ToonNow(float on) { toonTry = on > 0f; Toon.Set(on > 0f); if (on > 0f) Debug.Log("[Tour] lines round " + Toon.InkAll(transform, Toon.Bare) + " things"); }
        void SeeFlex(float turn) => Glance(Me + Dir_(flexView.eulerAngles.y + turn) * 2.7f + Vector3.up * 1.7f, () => Me + Vector3.up * 1.05f, 2.2f, "");
        void FlyHere() { Vector3 at = new Vector3(map.start.x, 0f, map.start.z); at.y = land.Height(at.x, at.z) + 45f; OutFlying(at, map.start.yaw); }
        void SeeRide(float turn) { var n = nyxView; Glance(n.position + Dir_(sim.Yaw + turn) * 4.6f + Vector3.up * 1.7f, () => nyxView.position + Vector3.up * 0.55f, 3f, ""); }
        void GiveGun(int g) { arms.Take((Gun)g, 120, true); arms.Use(1); for (int i = 0; i < 3 && arms.Current != (Gun)g; i++) arms.Next(); GunChanged(false); }
        void ScopeLook(float yaw, float pitch) { if (!scopeOn) OpenScope(); scopeYaw = yaw; scopePitch = pitch; }
        /// <summary>Turns the scope to the nearest thing: 0 creature that is awake, 1 chest, 2 camp, 3 sleeping nest far away.</summary>
        void ScopeAtThing(int what)
        {
            if (!scopeOn) OpenScope(); Vector3 at = Vector3.zero; float best = 1e9f; void T(Vector3 p, float low) { float d = Vector3.Distance(p, Me); if (d > low && d < best && Clear(ScopeEye, Vector3.MoveTowards(p, ScopeEye, 3f))) { best = d; at = p; } }
            if (what == 0) foreach (var b in beasts) T(b.Mid, 15f); if (what == 0) foreach (var g in greys.all) if (g.Alive) T(g.Chest, 15f); if (what == 1) foreach (var c in chests) T(c.pos + Vector3.up, 20f); if (what == 2) foreach (var p in posts) T(p.at + Vector3.up * 4f, 20f); if (what == 3) foreach (var n in nests) if (!n.here) T(n.at + Vector3.up, 95f);
            if (best > 1e8f) { Debug.Log("[Tour] nothing to look at " + what); return; } Vector3 v = at - ScopeEye; scopeYaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; scopePitch = -Mathf.Asin(v.normalized.y) * Mathf.Rad2Deg; Debug.Log($"[Tour] scope {what} at {best:0} m, far figures {farOnes.Count}");
        }
        void ToLookout(int i) { var l = looks[i % looks.Count]; save.looks |= 1 << i; Vector3 p = l.at + Vector3.forward * 1.6f; p.y = solids.Floor(p.x, p.z, l.at.y + 3f); StandAt(p, 0f); land.Update(p, true); teach = null; }
        /// <summary>Behind the big shell, looking at it.</summary>
        void PushSpot(float s) { ResetShell(false); shellAt = Mathf.Max(-PushLong, s); shellS = Big_Shell.Push; pushMark = shellAt; PoseShell(); Vector3 p = bigShell.position - bigShell.forward * 5f; p.y = solids.Floor(p.x, p.z, p.y); StandAt(p, PushYaw); }
        void PushNote() { Debug.Log($"[Tour] shell {shellS} at {shellAt:0.0} v {shellV:0.0} wave {pushWaves} wet {pushWet:0.0} held {pushHeld} hearts {hearts} me {BeachMe}"); }
        void Local(float x, float z, float yaw) { Vector3 p = new Vector3(x, 0f, z); p.y = BeachRoute.Ground(x, z); p = BP(p); p.y = solids.Floor(p.x, p.z, p.y + 1f); StandAt(p, yaw); beachDry = p; teach = null; }
        /// <summary>The glass tunnel: way, bay; switches already on: how many.</summary>
        void UnderAt(int way, int i) { TunnelRoute.Bay b = null; foreach (var k in TunnelRoute.bays) if (k.way == way && k.i == i) b = k; StandAt(TP(b.Mid), b.yaw); teach = null; }
        void UnderLight(int n) { for (int i = 0; i < n; i++) { switches[i].on = true; switches[i].t = 0.9f; } foreach (var v in bayViews) if (v.b.zone < n) BayLook(v, 1); }
        void UnderDome() { StandAt(TP(TunnelRoute.dome) + Quaternion.Euler(0f, TunnelRoute.domeYaw, 0f) * new Vector3(0f, 0f, -4.5f), TunnelRoute.domeYaw); }
        void TurnBack() { camYaw += 180f; lookWait = 60f; camPos = WalkCameraWant(); }
        void UnderNote() { Debug.Log($"[Tour] under run {runOn} t {fleeT:0.0} water {runW:0.0} me {(TunnelRoute.run.Count > 0 ? TunnelRoute.RunAt(BeachMe) : 0f):0.0} of {TunnelRoute.RunLong:0} hearts {hearts} on {switches[0]?.on}{switches[1]?.on}{switches[2]?.on} at {BeachMe} cellar {cellarT:0.0} wave {waveS} gloom {gloomOn}"); }
        void AtTop() { StartAtTop(); }
        void CaveAt(int x, int h) { film = null; glance = 0f; sf.X = sf.SafeX = x; sf.Y = sf.SafeY = -h; sf.VX = sf.VY = 0f; sf.OnGround = true; sf.Push = sf.Low = 0f; GloomCamera(0f, true); }
        void Giants(int n) { save.beach &= ~(GiantBit * 7 | HallDone); save.beach |= GiantBit * n; }
        void Ring_() { GloomMap.Singer s = null; foreach (var q in gm.singers) if (s == null || Mathf.Abs(q.x - SX) < Mathf.Abs(s.x - SX)) s = q; Ring(s, true); }
        void Wake(int k) { for (int i = 0; i < 3; i++) HitGiant(k); }
        void RollNow() { StartRoll(1f); }
        void CaveNote() { Debug.Log($"[Tour] cave at {SX:0} {SH:0} way {WayAt} woken {Woken} lake {LakeNow:0} echo {echo} {echoX:0} {echoH:0} hp {echoHp:0} round {denRound} hearts {hearts} half {halfGone} low {sf.Low} stand {sf.CanStand} ground {sf.OnGround}"); }
        void ScopeFire() { ShootScope(); }
        void ScopeNote() { Debug.Log($"[Tour] scope on {scopeOn} spy {spyNow} chests {save.spyChests} camps {save.spyCamps} seen {save.gunSeen} far {farOnes.Count} beasts {beasts.Count} greys {AliveGreys} ammo {arms.Ammo} fps {fps:0}"); }
        void SwarmNow() { swarmOn = true; swarmCount = 160; swarmAt = Me + Vector3.up * 4f; }
        void GiveMoths(int n) { Moths(n, Me); }
        void TurboNow(int on) { holdTurbo = on == 1; }
        /// <summary>Everything he can see near the ground that he can walk through.</summary>
        void SoftThings()
        {
            Debug.Log($"[Tour] bodies {bodiesOn} on, {bodiesOff} taken away"); var seen = new System.Collections.Generic.Dictionary<string, (int n, Vector3 at, Vector3 size)>(); int all = 0;
            foreach (var r in GetComponentsInChildren<MeshRenderer>())
            {
                if (!r.enabled || r.transform.IsChildOf(nyxView) || r.transform.IsChildOf(flexView)) continue; var b = r.bounds; if (b.size.y < 0.5f || b.extents.x > 7f || b.extents.z > 7f) continue; Vector3 c = b.center; float g = solids.Ground(c.x, c.z); if (Mathf.Abs(b.min.y - g) > 0.9f || b.max.y - g < 0.45f) continue; all++;
                Vector3 p = new Vector3(c.x, g + 0.1f, c.z), q = p; if (solids.Push(ref q, 0.35f, 1.5f) || solids.Floor(c.x, c.z, b.max.y) > g + 0.3f) continue; string n = r.name; var t = r.transform; while (t.parent != null && t.parent != transform && n.Length < 40) { t = t.parent; n = t.name + "/" + n; } seen.TryGetValue(n, out var k); seen[n] = (k.n + 1, c, b.size);
            }
            Debug.Log($"[Tour] looked at {all}"); foreach (var k in seen) Debug.Log($"[Tour] soft {k.Value.n}x {k.Key} {k.Value.at:0} size {k.Value.size:0.0}");
        }
        void ModelRow(int from)
        {
            string[] n = { "RollShell", "ShellHermit", "ShellPeg", "ShellPegBroken", "CastleGate", "CastleGateSmashed", "CastleStick", "GullBody", "CrabLegs", "CrabArm", "CrabSpade", "WaveWood", "WaveFish", "CaveSpike", "CaveSpikeUp", "CaveJelly", "CastleDeck", "CastleRun" };
            foreach (Transform t in transform) if (t.name == "Row") Destroy(t.gameObject); Vector3 a = cam.transform.position, f = cam.transform.forward, s = cam.transform.right;
            for (int i = from; i < from + 6 && i < n.Length; i++) { var g = Spawn(n[i], Vector3.zero, Quaternion.Euler(0f, 35f, 0f), 1f, i < 4 ? shellMat : i == 11 || i == 12 ? rockMat : i > 12 && i < 16 ? gloomMat : i == 6 || i > 15 ? castleMat : beachMat); if (g == null) continue; var b = g.GetComponentInChildren<Renderer>().bounds; float k = 1.5f / b.size.magnitude; g.transform.localScale *= k; int j = i - from; Vector3 at = a + f * 5f + s * ((j % 2 - 0.5f) * 1.7f) + cam.transform.up * ((1 - j / 2) * 1.6f); g.transform.position = at - b.center * k; g.name = "Row"; }
        }
        void UpHere() { Vector3 p = Me + Vector3.up * 28f; flexView.gameObject.SetActive(false); rider?.SetVisible(true); sim.Reset(p, camYaw); flyLook = 0f; Set(Mode.Fly); }
        void ClockTo(int s) { MoveClock(s); }
        void ShootMe() { Vector3 f = sim.Forward; greys.Fire(sim.Position + f * 9f, -f, 22f); greys.Fire(sim.Position + f * 11f + Vector3.up, -f, 22f); }
        void SpinSay() { int b = 0; foreach (var q in greys.shots) if (q.on && q.back) b++; Debug.Log($"[Tour] note spin {Spinning} t {spinT:0.00} safe {safeT:0.00} hearts {hearts} back {b} pos {sim.Position} moves {FlexNyx.Save.GameState.Data.moves} guide {guideOn} {guideName}"); }
        void RackGo(int far) { Vector3 p = rackAt + Dir_(rackYaw) * far; p.y = land.Height(p.x, p.z) + 1f; StandAt(p, rackYaw + 180f); land.Update(p, true); }
        void StopNow(int on) { sim.Stopped = on != 0; }
        void HavenSay(int i) { int n = 0; float close = 999f; foreach (var l in new[] { dayNests, nightNests }) foreach (var q in l) { float d = -HavenDeep(q.at); if (d < close) close = d; n++; } float pat = 999f; foreach (var p in patrols) foreach (var w in p.way) pat = Mathf.Min(pat, -HavenDeep(w)); float now = 999f; foreach (var b in beasts) now = Mathf.Min(now, Vector3.Distance(b.pos, Me)); float al = 999f; foreach (var g in greys.all) al = Mathf.Min(al, Vector3.Distance(g.pos, Me)); Debug.Log($"[Tour] note haven nests {n} nearest nest outside by {close:0.0} patrol {pat:0.0} sheltered {Sheltered} deep {HavenDeep(Me):0} beast {now:0} alien {al:0} hearts {hearts} fight {fightT:0.0} me {Me} speed {sim.Speed:0.0} stop {sim.Stopped} yaw {sim.Yaw:0} sound {!fx.Quiet}"); }
        void LampGo(int i) { save.lantern = i; var l = lanterns[i]; StandAt(LanternSpot(l), Bearing(LanternSpot(l), Vector3.zero)); land.Update(walk.Position, true); Shelter(walk.Position); }
        void Unteach(int i) { save.taught &= ~(1 << i); teachRest = 0f; }
        void ToStone(int i) { var s = secrets.Find(q => q.i == i); walk.Yaw = Bearing(walk.Position, s.stone); camYaw = walk.Yaw; }
        void HurtNow(int n) { hearts = 1; sheltered = false; safeT = 0f; Hurt("test"); }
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
        void TourPause(int p) { paused = true; if (p < 0) { home = settings = howOpen = false; testOpen = true; } else if (p == 7) { OpenPage(6); howOpen = true; } else if (p == 8) { OpenPage(5); goalSeg = 1; } else OpenPage(p); }
        void NoPause() { paused = false; }
        void Card() => mapLevel = mapLevel == null ? levels[0] : null;
        /// <summary>The flight in the wave from this many metres on; the end of the way out; the last film.</summary>
        void WaveAt(float x) { if (place != Place.Beach) EnterBeach(true, 8); film = null; glance = 0f; Hush(); if (waveS != Wave_.Fly) StartFlight(false); waveX = x; waveP = new Vector2(5.4f, -0.5f); ReadyRide(); calmT = 0f; }
        void WaveNote() { Debug.Log($"[Tour] wave {waveX:0} {waveP} hearts {hearts} half {halfGone} state {waveS} film {(film != null ? film.id + " " + film.t.ToString("0.0") : "none")} shark {string.Join(" ", sharks.ConvertAll(q => q.t < 0f || q.gone ? "-" : (q.at - Me).ToString("0")))}"); }
        void ShaftAt(float x) { if (place != Place.Beach) EnterBeach(true, 17); film = null; glance = 0f; if (!shaftOn) StartShaft(false); shaftX = x; ResetHall(); }
        void SunsetNow() { WaveAt(RideEnd - 2f); }
        /// <summary>How long a frame takes here, over two seconds, without waiting for the screen.</summary>
        int meterN; float meterT = -1f; string meterName; void Meter(string name) { meterName = name; meterT = 0f; meterN = 0; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; }
        void StepMeter() { if (meterT < 0f) return; meterT += Time.unscaledDeltaTime; meterN++; if (meterT < 2f) return; Debug.Log($"[Meter] {meterName}: {1000f * meterT / meterN:0.00} ms"); meterT = -1f; }
        void SceneAt(int n, float t) { LeaveInside(); if (n == 1) FilmHunters(Me, 0f); else FilmCrash(Me, 0f); film.t = t; }
        void SeeAuntie() { foreach (var p in folk) if (p.who == Granny) { Vector3 at = p.pos + Vector3.up * 0.9f; Debug.Log($"[Tour] Auntie {p.pos} clip"); Peek(at.x, at.y, at.z, 3.2f, p.yaw + 180f); } }
        void SeeBogDoors(float which) { var d = which < 1f ? bogIn : bogOut; if (place != Place.Out) LeaveInside(); Light(d, true); Vector3 p = d.Spot(0f, 0f, -17f); p.y = land.Height(p.x, p.z); bogAsk = 9f; StandAt(p, d.yaw); land.Update(p, true); Debug.Log($"[Tour] doors at {d.at} yaw {d.yaw:0}"); }
        void DuckNote() { foreach (var s in squads) { string q = ""; foreach (var d in s.ducks) q += d.s + " "; Debug.Log($"[Tour] squad {s.z:0} here {s.here} done {s.done} rest {s.rest:0.0}: {q}"); } }
        void HitLeader(float k) { foreach (var s in squads) if (s.here && Leader(s) != null) { HitDuck(Leader(s), Vector3.forward); return; } }
        void ShakeTree(float i) => DropNuts(nutTrees[(int)i]);
        void BabyNote() { Debug.Log($"[Tour] babies {BabyCount} mask {babyMask} log {rvLogZ:0} blue {blueTry} z {rvZ:0}"); }
        void WhereAmI() { Debug.Log($"[Tour] at {Me} floor {solids.Floor(Me.x, Me.z, Me.y):0.00} ground {walk.OnGround}"); }
        void FolkNight() { save.folkFriend = true; Vector3 b = bowlAt; Debug.Log($"[Tour] bowl {b} folk {FolkSpot} night {Night}"); bowlSeen = true; }
        void BowlLook() { StandAt(bowlAt + Vector3.back * 2.2f, 0f); }
        void AuntieLook() { foreach (var p in folk) if (p.who == Granny) { StandAt(p.pos + Dir_(p.yaw) * 2.4f, p.yaw + 180f); p.told = false; } }
        void MovieFrom(float film, float before) { FlexNyx.Gameplay.Movies.MoviePlayer.StartAt = (int)film; FlexNyx.Gameplay.Movies.MoviePlayer.Before = before; StoryFlow.Watch("intro", "Test_Realm"); }
        void RiverAt(float z) { if (!riverOn) EnterRiver(false); rvZ = z; calmT = 0f; foreach (var q in rvThings) if (q.z < z) q.done = true; }
        void RiverNote() { int[] n = new int[5]; foreach (var q in rvThings) n[(int)q.kind]++; Debug.Log($"[Tour] river {rvZ:0} {rvP} fall {fallOn} {fallAt:0} pink {pinkGap:0} heron {fhT:0.0} {fhBonk} cove {coveOn} {cvRound} {cvState} {cvT:0.0} done {cvDone} back {cvBack:0.0} t {rvT:0.0} hearts {hearts} hits {rvHits} rings {rvRings.FindAll(g => g.got).Count}/{rvRings.Count} things rock {n[0]} log {n[1]} root {n[2]} fish {n[3]} gate {n[4]}"); }
        void StepTour(float dt)
        {
            StepMeter(); var kb = UnityEngine.InputSystem.Keyboard.current; if (kb != null && kb.f6Key.wasPressedThisFrame && File.Exists("Builds/shots/tour.txt")) { trip = File.ReadAllLines("Builds/shots/tour.txt"); tripAt = 0; tripWait = 0.2f; Debug.Log("[Tour] on"); }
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
