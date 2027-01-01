using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 5 (claude/level-5-plan.md): from the Ancient Forest up Ceibah to the nest, on foot and on Nyx by turns, and straight into the fight with La Misteriosa. This file: going in and out, the parts and their save points,
    /// and the stretches on foot seen from the side: the forest in the wind, the bark, the little room, the last steps. The plan: CeibahMap.cs. The look: RealmCeibahLook.cs. Flights: RealmCeibahFly.cs. Scenes: RealmCeibahFilm.cs. The fight: RealmNest.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these (30 = a metre)

        /// <summary>The wind in the forest: seconds of calm, of warning, of the gust; how fast a gust carries him back, how much slower he runs in between.</summary>
        static float GustCalm => Difficulty.Of(3.4f, 2.7f, 2.1f); const float GustWarn = 1.0f; static float GustBlows => Difficulty.Of(1.7f, 2.2f, 2.6f); const float GustForce = 135f, HeadWind = 0.80f;
        /// <summary>Behind a trunk: this far to the left of its middle, and this far to the right. On the bark a gust only pushes this fast.</summary>
        const float ShelterLeft = 78f, ShelterRight = 20f, BarkGust = 120f;
        /// <summary>A falling branch: seconds of shadow before it lands, how wide it hits. A ledge that breaks: seconds after he stands on it, seconds until it grows again.</summary>
        const float BranchWarn = 1.0f, BranchHits = 52f, LedgeHolds = 0.85f, LedgeBack = 4f;
        /// <summary>An owlet's acorn: from how far, its speed, seconds between two.</summary>
        const float OwlAcornFrom = 460f; static float OwlAcornPace => Difficulty.Of(130f, 175f, 215f); static float OwlAcornEvery => Difficulty.Of(3.4f, 2.6f, 2.1f);
        /// <summary>A fall on the bark: this far below the highest place he stood, Nyx brings him back (half a heart).</summary>
        const float BarkFall = 420f;

        // ----------------------------------------------------------------

        static readonly Vector3 CeO = new Vector3(-9000f, 900f, 0f);
        /// <summary>The parts, also the save points and the test buttons: see CePart.</summary>
        enum Ce { Forest, Warm, Fly, Branch, Climb, Bed, Storm, Steps, Nest, Nest2, Nest3, Sky, Dive, Catch, Ending } int cePart; bool barkOn, ceCut = true; CeibahMap cm; float ceClock, ceT; int ceLost;
        float cGustT, gustK; int gustS, gustWay = -1; bool gustHit; float barkBest; CeibahMap.Ledge onLedge; class CAcorn { public float x, h, vx, vh, spin; public Transform v; public Mark mark; } readonly List<CAcorn> cAcorns = new List<CAcorn>(); float[] perchT;
        string CeibahLine => cePart == 0 ? "Ancient Forest" : cePart < (int)Ce.Nest ? "Giant Tree Climb" : "La Misteriosa"; bool InCeibah => place == Place.Ceibah;

        void EnterCeibah(int part)
        {
            if (place != Place.Ceibah) { EndJar(); Hush(); if (place == Place.Out) { comeBack = Me; comeYaw = bodyYaw; } else LeaveInside(); place = Place.Ceibah; paused = false; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); foreach (var g in greys.all) { onHold.Add(g); if (views.TryGetValue(g, out var gv)) { gv.root.gameObject.SetActive(false); gv.beam.enabled = false; if (gv.glow != null) gv.glow.enabled = false; } } greys.all.Clear(); ceilingWas = tuning.ceiling; tuning.ceiling = 2400f; SaveGuns(); }
            ClearCeibah(); BuildCeibah(); lamps.Clear(); cePart = part; cm = new CeibahMap(); woodsBlack = 0f; filmFlash = 0f; film = null; glance = 0f; callT = 0f; shadow.gameObject.SetActive(false); nyxView.localScale = flexView.localScale = Vector3.one; if (hearts < maxHearts) hearts = maxHearts; halfGone = false; safeT = 1.5f; Time.timeScale = 1f; SaveCeibah(part); StartPart((Ce)part);
        }
        void StartPart(Ce p)
        {
            switch (p)
            {
                case Ce.Forest: toldBits = 0; SideStart(60f, 0f); fx.StopMusic(1f); Big("Ancient Forest"); tip = "Hide behind a trunk when the wind comes"; tipT = 6f; break;
                case Ce.Warm: FilmWarmBark(); break;
                case Ce.Fly: StartCourse(Course.Round); fx.PlayMusic("CeibahClimb", 1f); tip = "Round the trunk, higher and higher"; tipT = 4f; break;
                case Ce.Branch: FilmBranch(); break;
                case Ce.Climb: SideStart(cm.bark.x + 90f, 0f); leftFoot = 0; fx.PlayMusic("CeibahClimb", 1f); Big("Up the bark"); tip = "Jump twice to reach higher"; tipT = 5f; break;
                case Ce.Bed: FilmBed(); break;
                case Ce.Storm: StartCourse(Course.Storm); fx.PlayMusic("CeibahClimb", 1f); Big("Into the storm"); break;
                case Ce.Steps: SideStart(cm.steps.x + 90f, 0f); leftFoot = 4; fx.PlayMusic("CeibahClimb", 1f); Big("The last steps"); break;
                case Ce.Nest: if (ceSkip) { ceSkip = false; StartNest(0); } else FilmMoon(); break; case Ce.Nest2: StartNest(1); break; case Ce.Nest3: StartNest(2); break; case Ce.Sky: StartSky(); break; case Ce.Dive: StartDive(); break; case Ce.Catch: StartCatch(); break; case Ce.Ending: FilmEnding(); break;
                default: StepOutOfCeibah(); Toast("The next part of level 5 is being built"); break;
            }
        }
        /// <summary>Everything of the part before goes away.</summary>
        void ClearCeibah() { barkOn = sideOn = false; filmFlash = 0f; EndNest(); EndSky(); EndEnding(); foreach (var s in new[] { barkStage, handStage, doorStage, roomStage }) if (s != null) s.gameObject.SetActive(false); if (ceFly) BuildCourse(Course.None); if (moonOwl != null) moonOwl.gameObject.SetActive(false); ClearWoodMarks(); foreach (var a in cAcorns) if (a.v != null) Destroy(a.v.gameObject); cAcorns.Clear(); }
        void LeaveCeibah()
        {
            if (place != Place.Ceibah) return; EndJar(); ceCut = true; ClearCeibah(); ceRoot.gameObject.SetActive(false); film = null; woodsBlack = filmFlash = 0f; SideO = TrailRoute.O + new Vector3(600f, 0f, 0f); flexView.localScale = nyxView.localScale = Vector3.one; nyxView.gameObject.SetActive(true); shadow.gameObject.SetActive(true); rider?.SetVisible(false); cam.fieldOfView = Fov; sky.gameObject.SetActive(true); tuning.ceiling = ceilingWas; foreach (var g in onHold) { greys.all.Add(g); if (views.TryGetValue(g, out var gv)) gv.root.gameObject.SetActive(true); } onHold.Clear(); Time.timeScale = 1f; climbPose?.Hand(0f);
        }
        void StepOutOfCeibah() { Vector3 at = comeBack; float yaw = comeYaw; LeaveInside(); at.y = land.Height(at.x, at.z); StandAt(at, yaw); land.Update(at, true); fx.PlayMusic(RealmMusic, 1f); }
        /// <summary>No hearts left: the same part again, in a moment.</summary>
        void CeibahDown() { RepOver(); if (cePart >= (int)Ce.Nest && cePart < (int)Ce.Ending) { halfGone = false; hearts = maxHearts; safeT = 3f; Difficulty.Lost("ceibah"); fx.Play("GameOver", 0.6f); BossLost(); return; } halfGone = false; hearts = maxHearts; safeT = 3f; Difficulty.Lost("ceibah"); if (Difficulty.OfferEasy) diffOpen = true; fx.Play("GameOver", 0.6f); int p = cePart >= (int)Ce.Sky ? (int)Ce.Sky : cePart >= (int)Ce.Nest ? (int)Ce.Nest : cePart; Through(() => { ceSkip = true; EnterCeibah(p); ceSkip = false; Toast("Try again from here"); }); } bool ceSkip;
        void NextPart(Ce p) { int k = (int)p; EnterCeibah(k); FromBlack(); }
        /// <summary>Saves the way, so that he goes on from this part.</summary>
        void SaveCeibah(int part) { if (ceCut) return; save.ceibah |= CeSaved; save.ceibahAt = part; save.ceibahClock = ceClock; save.bossTries = save.bossTries & 0xffff | ceLost << 16; GameState.Save(); } const int CeSeen = 1, CeWon = 2, CeSaved = 4, CeGoal = 8, BossMet = 64, BossWon = 128, EndSeen = 256;

        // ---------------------------------------------------------------- from the side

        void SideStart(float x, float h)
        {
            SideO = CeO; barkOn = sideOn = true; st ??= new OnFootTuning(); sf = new FlexOnFoot(st); sf.Reset(cm.map); sf.X = x; sf.Y = -h; sf.SafeX = x; sf.SafeY = -h; sf.Flutter = true; sf.Face = 1; sideAcc = 0f; cGustT = 0f; gustS = 0; gustK = 0f; gustWay = -1; barkBest = h; onLedge = firmLedge = null; climbAt = -1; perchT = new float[cm.perches.Count]; point = new Point_ { at = SW(x, h), side = cePart }; checkpoint = point.at; mode = Mode.Walk; modeT = 0f; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); nyxView.gameObject.SetActive(true); chats = null; chat = null;
            foreach (var p in cm.perches) { var q = p; AddWoodMark(new Mark { pos = SW(p.x, p.h + 62f), r = 0.95f, inside = true, foe = true, live = () => barkOn && q.awake, hit = (k, d) => PerchOff(q) }); } lamps.Add(woodLamp); ResetCeibahLook(); nyxView.position = SW(x + 60f, h + 170f); SyncCeibah(); CeibahCamera(0f, true); CeibahLight();
        }
        bool OnForest => barkOn && SX < cm.forestEnd + 700f; CeibahMap.Wall CeWall => !barkOn ? null : SX > cm.steps.x - 100f ? cm.steps : SX > cm.bark.x - 100f && SX < cm.bark.x + 700f ? cm.bark : null; bool InRoom => barkOn && SX > cm.roomX - 400f && SX < cm.roomEnd + 100f;

        void StepCeibahSide(float dt)
        {
            ceT += dt; ceClock += dt; if (inBlack != null) { SyncCeibah(); CeibahCamera(dt, false); return; } Vector2 s = ceAuto ? CeibahPilot() : input.Steer; float ax = Mathf.Abs(s.x) < 0.25f || Mathf.Abs(s.x) < 0.45f * Mathf.Abs(s.y) ? 0f : Mathf.Sign(s.x) * Mathf.Clamp01((Mathf.Abs(s.x) - 0.1f) * 1.5f);
            if (!ceAuto) { if (input.MainPressed && sf.Carry <= 0f) { bool g = sf.OnGround; sf.Press(); fx.Play("Flap", g ? 0.6f : 0.8f, 0.08f); } if (!input.Main && sf.Hold) sf.Release(); }
            sideAcc += dt; int n = 0; while (sideAcc >= 1f / 60f && n++ < 4) { sideAcc -= 1f / 60f; CeibahTick(new Vector2(ax, -s.y), 1f / 60f); if (!barkOn || inBlack != null || film != null) return; } if (sideAcc > 0.1f) sideAcc = 0f;
            SyncCeibah(); CeibahCamera(dt, false); CeibahLight(); DrawCeibah(dt); DrawBits(walk.Position, dt);
        }
        void CeibahTick(Vector2 stick, float dt)
        {
            StepGust(dt); bool open = gustK > 0.5f && !Sheltered_; sf.Push = 0f; var wall = CeWall; if (gustS == 2 && sf.Carry <= 0f) { if (OnForest && open) { sf.Push = gustWay * GustForce * Mathf.Lerp(0.55f, 1f, gustK); gustHit = true; } } float vx = sf.VX; if (OnForest && gustS != 2 && stick.x > 0f) stick.x *= HeadWind; sf.Step(stick); if (wall != null && gustS == 2 && sf.Carry <= 0f) { float dx = gustWay * BarkGust * gustK * dt; if (!cm.Inside(SX + dx + gustWay * 12f, SH + 20f)) sf.X += dx; }
            if (sf.Push != 0f) sf.Face = 1; StepFallers(dt); if (inBlack != null || !barkOn) return; StepPerches(dt); if (inBlack != null || !barkOn) return; if (wall != null) { StepLedges(wall, dt); StepLeftFoot(dt); } if (sf.OnGround) barkBest = Mathf.Max(barkBest, SH);
            if (sf.Carry <= 0f && (wall != null ? SH < barkBest - BarkFall : SH < cm.Floor(SX) - 240f)) { CeibahFall(); if (inBlack != null) return; }
            if (OnForest && SX > cm.forestEnd - 60f && sf.OnGround) EndForest(); else if (wall != null && sf.OnGround && SH > wall.top - 5f) EndWall(wall); else if (InRoom) StepRoom(dt);
        }
        void EndForest() { Through(() => NextPart(Ce.Warm)); } void EndWall(CeibahMap.Wall w) { if (sf.Carry > 0f) return; Through(() => NextPart(w == cm.bark ? Ce.Bed : Ce.Nest)); } /// <summary>The little empty bed: he looks round as long as he likes. He goes on at the right side.</summary>
        void StepRoom(float dt)
        {
            StepHeart(dt, 0.4f, 1.3f); roomT += dt; if (roomSaid == 0 && Mathf.Abs(SX - (cm.roomX + LeafBedAt * 30f)) < 110f) { roomSaid = 1; roomT = 0f; Say("Flex", "Why do I know this place?"); } if (roomSaid == 1 && roomT > 4f && tipT <= 0f) { roomSaid = 2; tip = "Stay as long as you like. The way on is to the right"; tipT = 5f; }
            if (SX > cm.roomEnd - 75f && roomSaid < 3) { roomSaid = 3; roomT = 0f; Say("???", "Not yet."); fx.StopMusic(2f); } if (roomSaid == 3 && roomT > 1.6f) { roomSaid = 4; Through(() => NextPart(Ce.Storm)); }
        }
        int roomSaid; float roomT; const float LeafBedAt = 1.2f;
        void StartRoom() { SideStart(cm.roomX - 6.3f * 30f, 0f); roomSaid = 0; roomT = 0f; BuildRoom(); roomStage.gameObject.SetActive(true); fx.PlayMusic("CeibahClimb", 2f); }
        void CeibahFall()
        {
            fx.Play("Whoosh", 0.8f); ceLost++; if (!noHurt && Difficulty.Level > 0) { heartShake = 0.5f; fx.Play("Hurt", 0.6f); if (Difficulty.Level == 1 && !halfGone) halfGone = true; else { halfGone = false; hearts--; save.heartsLost++; if (hearts <= 0 && !UseGolden()) { CeibahDown(); return; } } }
            if (CeWall == null) foreach (var g in cm.grounds) if (sf.SafeX > g.x0 - 40f && sf.SafeX < g.x1 + 40f) sf.SafeX = Mathf.Clamp(sf.SafeX, g.x0 + 45f, g.x1 - 45f); if (CeWall != null && firmLedge != null) { sf.SafeX = firmLedge.x + firmLedge.w * 0.5f; sf.SafeY = -firmLedge.y; foreach (var l in CeWall.ledges) if (l.kind != 0 && !l.gone) l.t = -1f; } sf.Respawn(); safeT = Mathf.Max(safeT, 2.2f); Toast(TellOnce(1) ? "Nyx catches you" : "Got you again");
        }

        // ---------------------------------------------------------------- the wind

        /// <summary>Calm, a warning you see and hear, then the gust. gustK: how strong it blows now.</summary>
        void StepGust(float dt)
        {
            bool windy = OnForest && SX > 200f || CeWall != null && SH > 300f; if (!windy || film != null) { gustS = 0; cGustT = 0f; gustK = Mathf.MoveTowards(gustK, 0f, dt * 2f); return; } cGustT += dt; float calm = CeWall == cm.steps ? GustCalm * 1.1f : CeWall != null ? GustCalm * 1.7f : GustCalm;
            if (gustS == 0) { gustK = Mathf.MoveTowards(gustK, 0f, dt * 2.5f); if (cGustT > calm) { gustS = 1; cGustT = 0f; gustHit = false; if (CeWall != null) gustWay = Random.value < 0.5f ? -1 : 1; fx.Play("Wind", 0.7f, 0.05f); } } else if (gustS == 1) { gustK = Mathf.MoveTowards(gustK, 0.3f, dt * 0.5f); if (cGustT > GustWarn) { gustS = 2; cGustT = 0f; fx.Play("Whoosh", 1f, 0.1f); fx.Play("Wind", 1f, 0.05f); } } else { gustK = Mathf.MoveTowards(gustK, 1f, dt * 5f); shake = Mathf.Max(shake, 0.08f); if (cGustT > GustBlows * (CeWall != null ? 0.7f : 1f)) { gustS = 0; cGustT = 0f; if (!gustHit && OnForest && Sheltered_ && TellOnce(2)) Say("Nyx", "Behind the trunk! Good!"); } }
        }
        bool Sheltered_ { get { if (!OnForest) return false; foreach (var t in cm.trunks) if (SX > t.x - ShelterLeft && SX < t.x + ShelterRight && SH < t.h + 200f) return true; return false; } }

        // ---------------------------------------------------------------- what falls and what rolls

        void StepFallers(float dt)
        {
            foreach (var f in cm.fallers) { if (f.done) continue; if (f.t < 0f) { if (Mathf.Abs(f.x - SX) < 210f) { f.t = 0f; fx.Play("Crack", 0.8f, 0.1f); } continue; } float was = f.t; f.t += dt; if (was < BranchWarn && f.t >= BranchWarn) { shake = Mathf.Max(shake, 0.5f); fx.Play("Boom", 0.8f, 0.1f); fx.Burst(SW(f.x, f.h + 10f, 0.4f), new Color(0.6f, 0.6f, 0.72f), 26, 5f, 0.45f, 0.9f); if (Mathf.Abs(SX - f.x) < BranchHits && SH < f.h + 60f) SideNip(); } if (f.t > BranchWarn + 2.4f) f.done = true; }
        }
        void StepPerches(float dt)
        {
            for (int i = 0; i < cm.perches.Count; i++) { var p = cm.perches[i]; float d = p.x - SX; if (!p.awake) continue; if (d < OwlAcornFrom && d > 40f) { perchT[i] += dt; if (perchT[i] > OwlAcornEvery) { perchT[i] = 0f; NewAcorn(p.x - 20f, p.h + 64f, -OwlAcornPace * (gustS == 2 ? 1.6f : 1f)); fx.Play("Fid2", 0.5f, 0.2f); } } }
            for (int i = cAcorns.Count - 1; i >= 0; i--)
            {
                var a = cAcorns[i]; a.vx = Mathf.MoveTowards(a.vx, a.vx < 0f ? -OwlAcornPace * (gustS == 2 ? 1.6f : 1f) : a.vx, 200f * dt); a.x += a.vx * dt; a.vh -= 1300f * dt; a.h += a.vh * dt; float g = cm.Floor(a.x) + 15f; if (!cm.Pit(a.x) && a.h < g) { a.h = g; a.vh = Mathf.Abs(a.vh) > 120f ? Mathf.Abs(a.vh) * 0.4f : 0f; } a.spin += a.vx * dt * 3.8f; a.v.SetPositionAndRotation(SW(a.x, a.h), Quaternion.Euler(a.spin, 0f, 0f)); a.mark.pos = a.v.position; bool root = false; foreach (var r in cm.roots) if (Mathf.Abs(r.x - a.x) < 30f && a.h < r.h + 50f) root = true;
                if (sf.Carry <= 0f && Mathf.Abs(SX - a.x) < 25f && SH < a.h + 14f && SH + 54f > a.h - 14f) { PopAcorn(a); SideNip(); if (inBlack != null) return; continue; } if (root || a.h < g - 400f || a.x < SX - 900f) PopAcorn(a);
            }
        }
        void NewAcorn(float x, float h, float vx) { var a = new CAcorn { x = x, h = h, vx = vx, vh = 120f, v = InCe("WoodAcorn", SW(x, h), 0f, 0.95f, woodsMat_) }; InkNew(a.v); a.mark = new Mark { pos = a.v.position, r = 0.8f, inside = true, foe = true, live = () => barkOn && cAcorns.Contains(a), hit = (p, d) => { PopAcorn(a); Fill(Charge.Soul, null, SW(a.x, a.h)); } }; AddWoodMark(a.mark); cAcorns.Add(a); }
        void PopAcorn(CAcorn a) { if (!cAcorns.Remove(a)) return; marks.Remove(a.mark); woodMarks.Remove(a.mark); fx.Play("Crack", 0.7f, 0.1f); fx.Burst(a.v.position, new Color(0.75f, 0.5f, 0.28f), 18, 5f, 0.32f, 0.6f); Destroy(a.v.gameObject); }
        /// <summary>The owlet tumbles off, more surprised than hurt.</summary>
        void PerchOff(CeibahMap.Perch p) { if (!p.awake) return; p.awake = false; fx.Play("Fid5", 0.8f, 0.1f); fx.Burst(SW(p.x, p.h + 70f, 0.4f), new Color(0.8f, 0.7f, 0.95f), 20, 4f, 0.3f, 0.8f); Fill(Charge.Soul, null, SW(p.x, p.h + 70f)); OwletGone(p); }

        // ---------------------------------------------------------------- the ledges of the bark

        void StepLedges(CeibahMap.Wall w, float dt)
        {
            foreach (var l in w.ledges)
            {
                bool on = sf.OnGround && Mathf.Abs(SH - l.y) < 3f && SX > l.x - 12f && SX < l.x + l.w + 12f && !l.gone; if (on && onLedge != l) { onLedge = l; if (l.kind == 0) firmLedge = l; Landed_(w, l); } if (l.kind == 0) continue; if (l.gone) { l.t += dt; if (l.t > LedgeBack) LedgeBack_(l); continue; } if (on && l.t < 0f && (l.kind == 1 || l.kind == 2 && leftFoot > 2)) { l.t = 0f; fx.Play("Crack", 0.5f, 0.2f); } if (l.t < 0f) continue; l.t += dt; if (Mathf.Repeat(l.t, 0.12f) < dt) fx.Burst(SW(l.x + Random.value * l.w, l.y - 6f, 0.5f), new Color(0.6f, 0.58f, 0.68f), 2, 1.5f, 0.2f, 0.5f); if (l.t > LedgeHolds) { l.gone = true; l.t = 0f; cm.map.oneWays.Remove(l.o); fx.Play("Crack", 1f, 0.1f); shake = Mathf.Max(shake, 0.25f); fx.Burst(SW(l.x + l.w * 0.5f, l.y - 8f, 0.4f), new Color(0.6f, 0.58f, 0.68f), 30, 4f, 0.4f, 0.9f); }
            }
        }
        int leftFoot; float leftT; CeibahMap.Ledge firmLedge;
        /// <summary>He lands on a ledge: the first number, and the piece she warns him about.</summary>
        void Landed_(CeibahMap.Wall w, CeibahMap.Ledge l)
        {
            if (w != cm.bark) return; if (l.i == CeibahMap.Number2 && TellOnce(5)) { Say("Flex", "Two?! Out of WHAT?"); return; } if (l.kind != 2 || leftFoot != 0) return; leftFoot = 1; leftT = 0f; fx.Play("Crack", 0.35f, 0.2f); Say("???", "Left foot.");
        }
        void StepLeftFoot(float dt)
        {
            if (leftFoot == 0 || leftFoot == 4) return; leftT += dt; if (leftFoot == 1 && leftT > 2.3f) { leftFoot = 2; foreach (var l in cm.bark.ledges) if (l.kind == 2) { l.t = LedgeHolds - 0.35f; fx.Play("Crack", 0.8f, 0.1f); } leftT = 0f; } else if (leftFoot == 2 && leftT > 1.3f && sf.OnGround) { leftFoot = 3; leftT = 0f; Say("Flex", "...Thanks."); } else if (leftFoot == 3 && leftT > 1.8f) { leftFoot = 4; Say("Nyx", "You're welcome? For what?"); }
        }
        void LedgeBack_(CeibahMap.Ledge l) { if (!l.gone) return; l.gone = false; l.t = -1f; cm.map.oneWays.Add(l.o); }

        // ---------------------------------------------------------------- where everybody is in the picture

        void SyncCeibah()
        {
            walk.Puppet(SW(SX, SH), sf.OnGround, -sf.VY / 30f); float want = sf.Face > 0 ? 6f : 174f; if (Aiming && Target) want = aimDir.z >= 0f ? 6f : 174f; bodyYaw = Mathf.Clamp(Mathf.MoveTowards(bodyYaw < -20f || bodyYaw > 200f ? 6f : bodyYaw, want, 900f * Time.deltaTime), 4f, 176f); walk.Yaw = want < 90f ? 0f : 180f; SyncFlex(); FlexClips(); woodLamp.pos = SW(SX, SH + 75f, 2.4f); woodLamp.reach = 7f; flexView.localScale = Vector3.one; if (sf.Push < 0f && sf.OnGround) flexView.rotation *= Quaternion.Euler(14f, 0f, 0f);
        }
        void CeibahCamera(float dt, bool now)
        {
            bool up = cam.aspect < 1f; var w = CeWall; float want = InRoom ? up ? 40f : 24f : w != null ? up ? 48f : 30f : up ? 43f : 27f; sideFov = now || sideFov < 1f ? want : Mathf.Lerp(sideFov, want, 1f - Mathf.Exp(-2.2f * dt)); float half = SideFar * Mathf.Tan(sideFov * 0.5f * Mathf.Deg2Rad), wide = half * cam.aspect; Vector2 me = new Vector2(SX, SH) / 30f, go; if (w != null) { float mid = w.x / 30f + CeibahMap.WallWide * 0.5f, lim = Mathf.Max(0f, CeibahMap.WallWide * 0.5f + 1.5f - wide); go = new Vector2(Mathf.Clamp(me.x, mid - lim, mid + lim), me.y + (up ? 3.6f : 3f)); } else { float v = Mathf.Clamp(sf.VX / 200f, -1f, 1f); sideLead = now ? 0f : Mathf.Lerp(sideLead, Mathf.Max(v, 0.3f) * wide * 0.4f, 1f - Mathf.Exp(-2f * dt)); float floor = cm.Floor(SX) / 30f; go = new Vector2(me.x + sideLead, (sf.OnGround ? me.y : Mathf.Max(floor, Mathf.Min(me.y, floor + 1.6f))) + (up ? 3.2f : 2.6f)); }
            sideCam = now ? go : new Vector2(Mathf.Lerp(sideCam.x, go.x, 1f - Mathf.Exp(-6f * dt)), Mathf.Lerp(sideCam.y, go.y, 1f - Mathf.Exp(-3.4f * dt))); sideCam.y = Mathf.Clamp(sideCam.y, me.y - half * 0.5f, me.y + half * 0.62f); Vector3 look = SideO + new Vector3(0f, sideCam.y, sideCam.x), eye = look + new Vector3(SideFar, 2.2f, w != null ? 0f : -3.2f); if (shake > 0f) { eye += new Vector3(0f, Mathf.Sin(Time.time * 53f + 1f), Mathf.Sin(Time.time * 61f)) * 0.16f * shake; shake -= Time.deltaTime; } cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); cam.fieldOfView = sideFov; camPos = eye; camYaw = 270f;
        }

        // ---------------------------------------------------------------- test buttons, and looks for the picture tour

        static readonly (string, int)[] CeTests = { ("5: forest", 0), ("5: warm bark", 1), ("5: flight 1", 2), ("5: the branch", 3), ("5: climb", 4), ("5: little bed", 5), ("5: storm flight", 6), ("5: last steps", 7), ("5: moon goes out", 8), ("5: boss round 1", 108), ("5: boss round 2", 9), ("5: boss round 3", 10), ("5: boss sky", 11), ("5: boss dive", 12), ("5: boss catch", 13), ("5: ENDING", 14) };
        /// <summary>The third row of test buttons on the pause screen.</summary>
        bool CeibahTests(float x, ref float foot, float pw)
        {
            int rows = (CeTests.Length + 6) / 7; for (int k = rows - 1; k >= 0; k--) { int a = k * 7, n = Mathf.Min(7, CeTests.Length - a); float w = (pw - 6f * 6f) / 7f; for (int i = 0; i < n; i++) { var q = new Rect(x + i * (w + 6f), foot, w, 44f); Box(q, new Color(0.20f, 0.42f, 0.34f), 22f); button.fontSize = Wide ? 13 : 9; Label(q, CeTests[a + i].Item1, button, Color.white); if (Tap(q)) { int part = CeTests[a + i].Item2; paused = false; ceCut = true; Through(() => { ceSkip = part >= 100; EnterCeibah(part % 100); ceSkip = false; }); return true; } } foot -= 50f; } return false;
        }
        bool ceAuto; Vector2 CeibahPilot()
        {
            if (film != null || sf.Carry > 0f) return Vector2.zero; bool g = sf.OnGround; if (OnForest) { if (gustS > 0 && Sheltered_) return Vector2.zero; if (gustS == 1) { foreach (var t in cm.trunks) if (SX < t.x - 20f && t.x - SX < 230f) return Vector2.right; } bool jump = false; foreach (var r in cm.roots) if (r.x - SX > 0f && r.x - SX < 75f) jump = true; if (cm.Pit(SX + 45f)) jump = true; foreach (var a in cAcorns) if (a.x - SX > 0f && a.x - SX < 95f && a.h < SH + 40f) jump = true; if (cm.Floor(SX + 40f) > SH + 10f) jump = true; if (jump && g) sf.Press(); if (!g && sf.VY > 100f && sf.Flutter && cm.Pit(SX)) sf.Press(); foreach (var f in cm.fallers) if (f.t >= 0f && f.t < BranchWarn && Mathf.Abs(f.x - SX) < 120f && SX < f.x) return Vector2.left; return Vector2.right; }
            var w = CeWall; if (w != null) { int at = onLedge != null && g && Mathf.Abs(SH - onLedge.y) < 4f ? onLedge.i : climbAt; if (g) climbAt = at; if (SH < 5f) climbAt = -1; var to = w.ledges[Mathf.Min(climbAt + 1, w.ledges.Count - 1)]; if (to.gone) return Vector2.zero; float mid = to.x + to.w * 0.5f, side = mid - SX; if (g) { bool near = Mathf.Abs(side) < 170f; if (near) sf.Press(); return new Vector2(Mathf.Sign(side), 0f); } if (sf.VY > -60f && SH < to.y + 14f && sf.Flutter) sf.Press(); return Mathf.Abs(side) < 14f ? Vector2.zero : new Vector2(Mathf.Sign(side), 0f); }
            return Vector2.zero;
        }
        int climbAt = -1; void ClimbPut(int i) { var w = CeWall ?? cm.bark; var l = w.ledges[i]; sf.X = l.x + l.w * 0.5f; sf.Y = -l.y; sf.VX = sf.VY = 0f; barkBest = l.y; climbAt = i; CeibahCamera(0f, true); }
        void GoCeibah(int p) { ceCut = true; ceSkip = p >= 100; EnterCeibah(p % 100); ceSkip = false; } void CeibahPut(float metres) { sf.X = metres * 30f; sf.Y = -cm.Floor(sf.X); sf.VX = 0f; CeibahCamera(0f, true); } void GustNow() { gustS = 1; cGustT = 0f; }
        void CeibahNote() { Debug.Log($"[Tour] ceibah part {(Ce)cePart} at {SX / 30f:0} h {SH / 30f:0.0} hearts {hearts} lost {ceLost} gust {gustS} {gustK:0.0} t {ceClock:0} forest {cm.forestEnd / 30f:0} bark {cm.bark.x / 30f:0} top {cm.bark.top / 30f:0} room {cm.roomX / 30f:0} steps {cm.steps.x / 30f:0} top {cm.steps.top / 30f:0}"); }
    }
}
