using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 4, "Heru, the Mythical Starlight" (claude/level-4-plan.md): a run level seen from the side, on the back of Heru the fox. Run, jump, duck, and a dash that smashes through thorns, logs and enemies.
    /// Nyx can't come down into the woods: she flies over the trees and calls what comes. A hit throws Flex off and Heru runs away scared: catch him, or go on on foot until you find him.
    /// The plan is in WoodsMap.cs, the look in RealmWoodsLook.cs, who lives there in RealmWoodsFoes.cs. Flex and Heru move with the same code as level 1's tree (FlexOnFoot.cs).
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these (30 = a metre)

        /// <summary>Heru: how fast he runs, how high he jumps, how quickly he gets going; his height standing and ducking.</summary>
        const float HeruRun = 335f, HeruJump = 545f, HeruPull = 1100f, HeruTall = 96f, HeruLow = 56f, HeruWide = 62f;
        /// <summary>The dash: seconds, speed, seconds until the next one, how far in front of him things break.</summary>
        const float DashTime = 0.62f, DashPace = 640f, DashRest = 0.45f, DashReach = 62f;
        /// <summary>Thrown off: seconds to catch him, how fast he runs away meanwhile (Flex runs 230), how near is caught; then he waits this far ahead at least.</summary>
        static float CatchTime => Difficulty.Of(8f, 6f, 5f); const float HeruAway = 160f, HeruBolt = 440f, CatchNear = 62f, WaitAhead = 1500f;
        /// <summary>Nyx calls this many seconds before he is there, but at least this far before; the arrow goes this far after it.</summary>
        static float CallSoon => Difficulty.Of(2.1f, 1.75f, 1.55f); const float CallNear = 420f;

        // ----------------------------------------------------------------

        static readonly Vector3 WoodsO = new Vector3(-6000f, 900f, 0f); bool woodsOn; WoodsMap wm; OnFootTuning heruSt; FlexOnFoot flexBody, heruBody; enum Heru_ { None, Ride, Loose, Waits, Film } Heru_ heru_; Transform heruView; CharacterRig heruRig; Transform heruSeat; Renderer heruHalo, heruHalo2;
        float woodsT, dashT = 9f, looseT, looseX, looseH, heruH, heruLandT = 9f, hitT = 9f, seatLean, woodsDim = 1f, dashPuff; bool dashHeld, heruAir, dashAir; int woodsFrom, woodsLost; readonly List<Mark> woodMarks = new List<Mark>(); WoodsMap.Thing callFor; string callWords = ""; int callKind; float callT;
        bool OnHeru => heru_ == Heru_.Ride; bool Dashing => OnHeru && dashT < DashTime; bool CanDash => woodsOn && OnHeru && film == null && inBlack == null && sf.Carry <= 0f;

        /// <summary>from: 0 the beginning of the ride, 1, 2 ... the lanterns.</summary>
        const float WoodsLeft = 14f; // the same as in OnFootTuning: st is shared with the other side-view levels
        void EnterWoods(int from)
        {
            if (place != Place.Woods) { EndJar(); Hush(); if (place == Place.Out) { comeBack = Me; comeYaw = bodyYaw; } else LeaveInside(); place = Place.Woods; paused = false; DropLoad(); DropRide(); greys.shots.ForEach(s => s.on = false); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } while (souls.Count > 0) RemoveSoul(souls[0]); lamps.Clear(); foreach (var g in greys.all) { onHold.Add(g); if (views.TryGetValue(g, out var gv)) { gv.root.gameObject.SetActive(false); gv.beam.enabled = false; if (gv.glow != null) gv.glow.enabled = false; } } greys.all.Clear(); SaveGuns(); }
            lamps.Clear(); rootsOn = false; ClearWoodMarks(); SideO = WoodsO; woodsOn = sideOn = true; woodsFrom = from; bool fresh = woodsRoot == null; if (fresh) BuildWoods(); woodsRoot.gameObject.SetActive(true); wm = new WoodsMap(); ResetWoodsLook(); heruSt ??= new OnFootTuning { runSpeed = HeruRun, groundAccel = HeruPull, airAccel = 800f, jumpSpeed = HeruJump, bodyWidth = HeruWide, bodyHeight = HeruTall, releaseCut = 0.5f }; st ??= new OnFootTuning(); st.leftWallX = WoodsLeft; flexBody = new FlexOnFoot(st); flexBody.Reset(wm.map); heruBody = new FlexOnFoot(heruSt); heruBody.Reset(wm.map); sf = heruBody;
            float x = from == 0 ? 130f : wm.lamps[Mathf.Min(from, wm.lamps.Count) - 1].x + 30f; sf.X = x; sf.Y = -wm.Floor(x); sf.SafeX = sf.X; sf.SafeY = sf.Y; bool walks = from >= wm.footFrom && from < wm.chaseFrom; heru_ = walks ? Heru_.None : Heru_.Ride; if (walks) { flexBody.X = sf.X; flexBody.Y = sf.Y; flexBody.SafeX = sf.X; flexBody.SafeY = sf.Y; flexBody.Flutter = true; flexBody.Face = 1; sf = flexBody; } heruView.gameObject.SetActive(!walks); heruHalo.gameObject.SetActive(!walks); heruHalo2.gameObject.SetActive(!walks); ResetPuzzles(Mathf.Min(from, wm.chaseFrom - 1)); ResetChase(); dashT = looseT = heruLandT = hitT = 9f; woodsDim = 1f; callFor = null; callT = 0f; sideAcc = 0f; toldBits = from == 0 ? 0 : toldBits; chats = null; chat = null; foreach (var q in wm.secrets) if ((woodsChests & 1 << q.i) != 0) q.got = true; foreach (var t in wm.things) { t.called = t.x < x - 30f; if (t.k != WoodsMap.K.Thorns && t.k != WoodsMap.K.Low) continue; var q = t; AddWoodMark(new Mark { pos = SW(t.x + t.w * 0.5f, t.h + (t.k == WoodsMap.K.Low ? 20f : 55f)), r = t.k == WoodsMap.K.Low ? 0.9f : 1.5f, inside = true, live = () => woodsOn && !q.broken && !OnHeru, hit = (p, d) => { q.hp -= 1f; fx.Play("Crack", 0.5f, 0.15f); fx.Burst(SW(q.x + q.w * 0.5f, q.h + 50f, 0.8f), new Color(0.6f, 0.45f, 0.75f), 8, 3f, 0.25f, 0.4f); if (q.hp <= 0f) Smash(q); } }); }
            point = new Point_ { at = SW(SX, SH), side = from }; checkpoint = point.at; mode = Mode.Walk; modeT = 0f; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); nyxView.gameObject.SetActive(true); nyxView.localScale = Vector3.one; shadow.gameObject.SetActive(false); if (hearts < maxHearts) { hearts = maxHearts; halfGone = false; } ResetFoes(); SyncWoods(1f); lamps.Add(heruLamp); lamps.Add(woodLamp); WoodsCamera(0f, true); WoodsLight(); DrawWoods(); fx.PlayMusic(Chased ? "HeruRun" : "HeruStarlight", 1f); if (from == wm.chaseFrom) Big("Run!"); if (from == 0) { Big("Enchanted Forest"); tip = input.OnPad ? "Stick down ducks. The left stick button dashes" : "Stick down: duck. DASH breaks things"; tipT = 6f; }
        }
        void AddWoodMark(Mark m) { marks.Add(m); woodMarks.Add(m); } void ClearWoodMarks() { foreach (var m in woodMarks) marks.Remove(m); woodMarks.Clear(); }
        void LeaveWoods()
        {
            if (!woodsOn) return; st.leftWallX = WoodsLeft; woodsCut = true; woodsOn = sideOn = false; rootsOn = false; woodsBlack = 0f; film = null; ClearWoodMarks(); ClearFoes(); woodsRoot.gameObject.SetActive(false); SideO = TrailRoute.O + new Vector3(600f, 0f, 0f); climbPose?.Set(false, 0f); flexView.localScale = nyxView.localScale = Vector3.one; nyxView.gameObject.SetActive(true); shadow.gameObject.SetActive(true); cam.fieldOfView = Fov; sky.gameObject.SetActive(true); chats = null; chat = null; foreach (var g in onHold) { greys.all.Add(g); if (views.TryGetValue(g, out var gv)) gv.root.gameObject.SetActive(true); } onHold.Clear(); Time.timeScale = 1f;
        }
        void WoodsDown() { RepOver(); halfGone = false; hearts = maxHearts; safeT = 3f; Difficulty.Lost("woods"); if (Difficulty.OfferEasy) diffOpen = true; fx.Play("GameOver", 0.6f); int from = woodsFrom; Through(() => { EnterWoods(from); Toast(from == 0 ? "Try again" : "Starting from the lantern"); }); }
        void StepOutOfWoods() { Vector3 at = comeBack; float yaw = comeYaw; LeaveInside(); at.y = land.Height(at.x, at.z); StandAt(at, yaw); land.Update(at, true); fx.PlayMusic(RealmMusic, 1f); Toast("That's as far as level 4 goes for now"); }

        // ---------------------------------------------------------------- the loop

        void StepWoods(float dt)
        {
            woodsT += dt; StepWoodsClock(dt); if (inBlack != null) { SyncWoods(dt); WoodsCamera(dt, false); DrawWoods(); return; } Vector2 s = woodsAuto ? WoodsPilot() : input.Steer; float ax = Mathf.Abs(s.x) < 0.25f || Mathf.Abs(s.x) < 0.45f * Mathf.Abs(s.y) ? 0f : Mathf.Sign(s.x) * Mathf.Clamp01((Mathf.Abs(s.x) - 0.1f) * 1.5f); if (OnHeru && ax == 0f && s.y < -0.5f && Mathf.Abs(s.x) > 0.15f) ax = Mathf.Sign(s.x); var stick = new Vector2(ax, -s.y); if (Chased && OnHeru) { stick.x = s.y < -0.5f && Mathf.Abs(s.x) < 0.5f ? 1f : Mathf.Max(ax, 0.86f); }
            if (!woodsAuto) { if (input.MainPressed && sf.Carry <= 0f) WoodsJump(); if (!input.Main && sf.Hold) sf.Release(); bool now = input.Turbo && !input.Main || input.TurboPadPressed; if (now && !dashHeld) Dash(); dashHeld = input.Turbo; }
            sideAcc += dt; int n = 0; while (sideAcc >= 1f / 60f && n++ < 4) { sideAcc -= 1f / 60f; WoodsTick(stick, 1f / 60f); if (!woodsOn || inBlack != null || film != null) return; } if (sideAcc > 0.1f) sideAcc = 0f;
            StepCalls(dt); StepPuzzles(dt); StepMud(dt); SyncWoods(dt); WoodsCamera(dt, false); DrawWoods(); DrawBits(walk.Position, dt); WoodsLight();
        }
        void WoodsJump() { bool g = sf.OnGround; if (OnHeru && !g) return; sf.Press(); if (g) { fx.Play(OnHeru ? "Whoosh" : "Flap", OnHeru ? 0.45f : 0.6f, 0.08f); if (OnHeru) { heruRig?.Restart("Jump", 0.05f); Sparks(6); } } else fx.Play("Flap", 0.8f, 0.06f); }
        void Dash() { if (!CanDash || dashT < DashTime + DashRest || dashAir) return; dashT = 0f; dashAir = !sf.OnGround; sf.Low = 0f; fx.Play("Whoosh", 1f, 0.05f); fx.Play("Comet", 0.35f, 0.1f); shake = Mathf.Max(shake, 0.18f); heruRig?.Restart("Dash", 0.05f); Sparks(22); foreach (var q in wm.secrets) if (!q.shown && SX > q.x - 420f && SX < q.x + 560f && Mathf.Abs(SH - q.h) < 420f) ShowSecret(q); BurnMoths(); }
        void Sparks(int n) { for (int i = 0; i < n; i++) fx.Mote(SW(SX - Random.Range(0f, 70f) * sf.Face, SH + Random.Range(6f, 80f), Random.Range(-0.8f, 0.8f)), new Vector3(0f, Random.Range(-0.5f, 2.2f), -sf.Face * Random.Range(1f, 6f)), Gold, Random.Range(0.18f, 0.42f), Random.Range(0.5f, 1.1f)); }

        void WoodsTick(Vector2 stick, float dt)
        {
            dashT += dt; heruLandT += dt; hitT += dt; bool ground = sf.OnGround; float vy = sf.VY, prev = SH; if (OnHeru)
            {
                // Duck: as long as the stick is down, and while there is no room to stand up.
                bool duck = stick.y > 0.5f && sf.OnGround && !Dashing || sf.Low > 0f && !sf.CanStand; sf.Low = duck ? HeruLow : 0f; sf.Push = Dashing ? sf.Face * DashPace : 0f; if (Dashing) { if (sf.VY > 0f && dashAir) sf.VY = 0f; for (int i = 0; i < wm.things.Count; i++) { var t = wm.things[i]; if (!t.broken && InReach(t)) Smash(t); } } sf.Flutter = false;
            }
            sf.Step(stick); if (OnHeru) sf.Flutter = false; if (sf.OnGround) dashAir = false; if (sf.OnGround && !ground) { heruLandT = 0f; if (OnHeru && vy > 200f) { fx.Play("Pop", 0.25f, 0.2f); fx.Burst(SW(SX, SH + 3f, 0.4f), new Color(0.6f, 0.55f, 0.85f), 8, 2.2f, 0.28f, 0.4f); } }
            StepWoodsChase(dt); if (!woodsOn || inBlack != null) return; StepThorns(); if (inBlack != null) return; StepHidden(dt); StepFoes(dt, prev); if (!woodsOn || inBlack != null) return; StepHeru(dt); if (sf.Carry <= 0f && SH < wm.Floor(SX) - 260f) WoodsFall(); if (inBlack != null) return;
            foreach (var l in wm.lamps) if (l.i + 1 > woodsFrom && Mathf.Abs(SX - l.x) < 70f) { woodsFrom = l.i + 1; SaveWoods(woodsFrom); point = new Point_ { at = SW(SX, SH), side = woodsFrom }; fx.Play("Chime", 1f); fx.Burst(SW(l.x, l.h + 60f, -1.2f), new Color(1f, 0.75f, 0.3f), 40, 4f, 0.4f, 1f); if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } Toast("Lantern lit. You start from here now"); }
            // While he shoots the roots the camera stays on Heru, so he stays inside the picture, and not behind Heru's bright tail.
            if (rootsOn) { float see = (SideFar * Mathf.Tan(sideFov * 0.5f * Mathf.Deg2Rad) * cam.aspect - 0.7f) * 30f, mid = (HeruZ - 2.6f) * 30f, far = Mathf.Min(mid + see, RedRoots[1] * 30f); if (sf.X < mid - see) { sf.X = mid - see; sf.VX = Mathf.Max(0f, sf.VX); } else if (sf.X > far) { sf.X = far; sf.VX = Mathf.Min(0f, sf.VX); } return; }
            if (Chased && SX > wm.top - 300f && sf.OnGround) { FilmTop(); return; } if (OnHeru && SX > wm.end - 620f && SX < wm.end + 300f && sf.OnGround) FilmTooSmall(); else if (!OnHeru && !Inner && SX > wm.end - 260f) sf.X = wm.end - 260f;
        }
        bool InReach(WoodsMap.Thing t)
        {
            if (t.k != WoodsMap.K.Log && t.k != WoodsMap.K.Thorns && t.k != WoodsMap.K.Low) return false; float a = sf.Face > 0 ? SX : SX - DashReach, b = sf.Face > 0 ? SX + DashReach : SX; float high = t.k == WoodsMap.K.Log ? 52f : t.k == WoodsMap.K.Thorns ? WoodsMap.WallHigh * 30f : WoodsMap.LowThorns * 30f; return b > t.x && a < t.x + t.w && SH < t.h + high - 2f && SH > t.h - 60f;
        }
        void Smash(WoodsMap.Thing t)
        {
            if (t.broken) return; wm.Break(t); ThingGone(t); Vector3 p = SW(t.x + t.w * 0.5f, t.h + 40f, 0.3f); bool wood = t.k == WoodsMap.K.Log; fx.Play("Crack", 1f, 0.1f); fx.Play(wood ? "Boom" : "Shatter", 0.5f, 0.15f); shake = Mathf.Max(shake, 0.4f); fx.Burst(p, wood ? new Color(0.62f, 0.45f, 0.72f) : new Color(0.55f, 0.35f, 0.65f), 34, 8f, 0.42f, 0.9f); fx.Burst(p + Vector3.up, Gold, 16, 6f, 0.32f, 0.7f); Fill(Charge.Soul, null, p);
        }
        void StepThorns()
        {
            if (Dashing || sf.Carry > 0f || safeT > 0f) return; foreach (var t in wm.things) { if (t.broken || t.k != WoodsMap.K.Thorns && t.k != WoodsMap.K.Low) continue; float half = OnHeru ? 26f : 9f, high = (t.k == WoodsMap.K.Thorns ? WoodsMap.WallHigh : WoodsMap.LowThorns) * 30f - 8f; if (SX + half < t.x + 6f || SX - half > t.x + t.w - 6f || SH > t.h + high || SH < t.h - 40f) continue; float side = SX < t.x + t.w * 0.5f ? -1f : 1f; WoodsHit("Thorns! Dash through them", side); if (inBlack != null) return; sf.X = side < 0f ? Mathf.Min(sf.X, t.x - half - 30f) : Mathf.Max(sf.X, t.x + t.w + half + 30f); return; }
        }
        /// <summary>A hit. On Heru it costs no heart: it throws Flex off and Heru runs away. On foot it's a heart as everywhere.</summary>
        void WoodsHit(string words, float push)
        {
            if (safeT > 0f || noHurt || sf.Carry > 0f) return; if (!OnHeru) { SideHurt(words, push); return; } if (Chased) { ChaseHit(words); return; } woodsLost++; fx.Play("BirdCry", 0.5f, 0.1f); fx.Play("Hurt", 0.5f); shake = 0.6f; Sparks(30); safeT = 1.5f; heru_ = Heru_.Loose; looseT = 0f; hitT = 0f; looseX = SX; looseH = heruH = SH; heruRig?.Restart("Hit", 0.04f); float x = SX, h = SH; sf = flexBody; sf.Reset(wm.map); sf.X = x - 20f; sf.Y = -h - 60f; sf.SafeX = x + push * 60f; sf.SafeY = -wm.Floor(x); sf.VY = -430f; sf.VX = push * 230f; sf.OnGround = false; sf.Flutter = true; sf.Face = 1; callFor = null; callT = 0f; Toast(words); if (TellOnce(1)) { Say("Nyx", "He's scared! Catch him!"); } else { callWords = "Catch him!"; callKind = 0; callT = 2.5f; }
        }
        void WoodsFall()
        {
            fx.Play("Whoosh", 0.8f); woodsFell++; if (!noHurt && Difficulty.Level > 0) { heartShake = 0.5f; fx.Play("Hurt", 0.6f); if (Difficulty.Level == 1 && !halfGone) halfGone = true; else { halfGone = false; hearts--; save.heartsLost++; if (hearts <= 0 && !UseGolden()) { WoodsDown(); return; } } }
            foreach (var g in wm.grounds) if (sf.SafeX > g.x0 - 40f && sf.SafeX < g.x1 + 40f) sf.SafeX = Mathf.Clamp(sf.SafeX, g.x0 + 45f, g.x1 - 45f); sf.Respawn(); safeT = Mathf.Max(safeT, 2.2f); Toast("The little moths lift you back up");
        }
        int woodsFell;

        // ---------------------------------------------------------------- Heru alone: he runs away, or waits

        void StepHeru(float dt)
        {
            if (heru_ == Heru_.Film || heru_ == Heru_.None) return;             if (heru_ == Heru_.Loose)
            {
                looseT += dt; if (looseT < 0.45f) return; bool gone = looseT > CatchTime; looseX += (gone ? 560f : looseT < 1.25f ? HeruBolt : HeruAway) * dt; float want = wm.Pit(looseX) ? Mathf.Max(looseH, wm.Floor(looseX)) : wm.Floor(looseX); foreach (var t in wm.things) if (!t.broken && t.k != WoodsMap.K.Branch && t.k != WoodsMap.K.Pit && looseX > t.x - 90f && looseX < t.x + t.w + 60f && (t.k == WoodsMap.K.Log || t.k == WoodsMap.K.Low || t.k == WoodsMap.K.Thorns)) want = t.h + (t.k == WoodsMap.K.Thorns ? 150f : 75f); looseH = Mathf.MoveTowards(looseH, want, (want > looseH ? 520f : 360f) * dt);
                if (!gone && Mathf.Abs(SX - looseX) < CatchNear && Mathf.Abs(SH - looseH) < 95f) { Mount("Got you!"); return; }
                if (looseX > SX + 900f || looseT > CatchTime + 2.5f) { float x = SX + WaitAhead; Vector2 den = new Vector2(wm.end - 900f, wm.Floor(wm.end - 900f)); foreach (var d in wm.dens) if (d.x > x) { den = d; break; } looseX = den.x; looseH = den.y; heru_ = Heru_.Waits; if (TellOnce(2)) Say("Nyx", "He's hiding. I can see his sparks, farther on!"); }
            }
            else if (heru_ == Heru_.Waits)
            {
                if (SX > looseX + 500f) { looseX = SX; } if (Mathf.Repeat(woodsT, 0.16f) < dt) fx.Mote(SW(Mathf.Lerp(SX + 200f, looseX, Random.value), SH + Random.Range(30f, 200f), Random.Range(-1f, 1f)), new Vector3(0f, 0.3f, 2.5f), Gold, 0.3f, 1.2f); if (Mathf.Abs(SX - looseX) < CatchNear + 25f && Mathf.Abs(SH - looseH) < 110f) Mount("There you are!");
            }
        }
        void Mount(string words)
        {
            float x = heru_ == Heru_.Waits ? looseX : Mathf.Max(SX, looseX - 20f); var g = flexBody; sf = heruBody; sf.Reset(wm.map); sf.X = x; sf.Y = -Mathf.Max(looseH, wm.Floor(x)); sf.SafeX = x; sf.SafeY = -wm.Floor(x); sf.VX = 120f; sf.Face = 1; heru_ = Heru_.Ride; dashT = 9f; dashAir = false; safeT = Mathf.Max(safeT, 1f); fx.Play("Star", 0.7f); fx.Play("Chime", 0.7f); Sparks(30); if (TellOnce(3)) Say("Flex", words);
        }

        // ---------------------------------------------------------------- secrets: the gold sparks of the dash show the steps

        void ShowSecret(WoodsMap.Secret q) { q.shown = true; foreach (var o in new[] { q.a, q.b, q.top }) { wm.map.oneWays.Add(o); for (int i = 0; i < 12; i++) fx.Burst(SW(o.x + o.w * i / 11f, -o.y, 0.3f), Gold, 4, 2f, 0.3f, 0.9f); } fx.Play("Treasure", 0.5f); if (TellOnce(4)) { tip = "The gold sparks show a hidden way!"; tipT = 4f; } }
        void StepHidden(float dt) { foreach (var q in wm.secrets) { if (!q.shown || q.got) continue; float cx = q.top.x + q.top.w * 0.6f; if (Mathf.Abs(SX - cx) < 60f && Mathf.Abs(SH + q.top.y) < 40f) { q.got = true; woodsChests |= 1 << q.i; GotSecret(q); } } }

        // ---------------------------------------------------------------- Nyx's calls: words, and an arrow for playing without sound

        void StepCalls(float dt)
        {
            if (Inner) { callT = 0f; return; } if (callT > 0f) callT -= dt; if (callFor != null && (callFor.broken || SX > callFor.x + callFor.w + 20f || SX < callFor.x - 1100f)) { if (callFor.broken || SX > callFor.x) callT = Mathf.Min(callT, 0.2f); callFor = null; } if (callFor != null || sf.Carry > 0f) return; float reach = Mathf.Max(CallNear, Mathf.Abs(sf.VX) * (Chased ? ChaseCall : CallSoon));
            foreach (var t in wm.things)
            {
                if (t.broken || t.called || t.x < SX - 20f) continue; if (t.x - SX > reach) break; string w = Call(t, out int kind); t.called = true; if (w == "") continue; callFor = t; if (Chased && wm.Kind(SX) == 2 && OnHeru) { int k = t.k == WoodsMap.K.Log ? 0 : t.k == WoodsMap.K.Branch ? 1 : t.k == WoodsMap.K.Thorns ? 2 : t.k == WoodsMap.K.Pit ? 3 : t.k == WoodsMap.K.Step ? 4 : t.k == WoodsMap.K.Hand ? 5 : -1; if (k >= 0) w = Worried[k]; } callWords = w; callKind = kind; callT = 3.2f; fx.Play("Moth", 0.5f, 0.12f); nyxRig?.Face("Happy", 1f); return;
            }
        }
        /// <summary>kind: 1 up, 2 down, 3 dash, 0 no arrow.</summary>
        string Call(WoodsMap.Thing t, out int kind)
        {
            kind = 0; if (!OnHeru) { if (t.k == WoodsMap.K.Thorns) return "Thorns! Shoot them!"; if (t.k == WoodsMap.K.Log || t.k == WoodsMap.K.Low || t.k == WoodsMap.K.Pit) { kind = 1; return "Jump!"; } return FoeCall(t, ref kind); }
            switch (t.k) { case WoodsMap.K.Log: kind = 1; return "Tree! Jump!"; case WoodsMap.K.Branch: kind = 2; return "Branch! Duck!"; case WoodsMap.K.Thorns: kind = 3; return "Thorns! DASH!"; case WoodsMap.K.Low: kind = 1; return "Thorns! Jump!"; case WoodsMap.K.Pit: kind = 1; return "Hole! Jump!"; case WoodsMap.K.Step: kind = 1; return "Up! Jump!"; } return FoeCall(t, ref kind);
        }

        // ---------------------------------------------------------------- where everybody is in the picture

        void SyncWoods(float dt)
        {
            bool on = OnHeru; float x = on ? SX : looseX, h = on ? SH : looseH; if (heru_ == Heru_.Ride) heruH = h; Vector3 at = SW(SX, SH); walk.Puppet(on ? at + Vector3.up * 1.5f : at, sf.OnGround, -sf.VY / 30f); float face = on ? sf.Face > 0 ? 8f : 172f : 8f; if (!on) { float want = sf.Face > 0 ? 6f : 174f; if (Aiming && Target) want = aimDir.z >= 0f ? 6f : 174f; bodyYaw = Mathf.Clamp(Mathf.MoveTowards(bodyYaw < -20f || bodyYaw > 200f ? 6f : bodyYaw, want, 900f * dt), 4f, 176f); walk.Yaw = want < 90f ? 0f : 180f; SyncFlex(); FlexClips(); }
            woodLamp.pos = SW(SX, SH + 75f, 2.4f); woodLamp.reach = OnHeru ? 0.1f : 6.5f; if (flexHalo == null) flexHalo = fx.Glow(woodsRoot, Color.black, 5f); flexHalo.enabled = !OnHeru; flexHalo.transform.SetPositionAndRotation(SW(SX, SH + 32f, -0.7f), cam.transform.rotation); LevelFx.SetGlow(flexHalo, new Color(0.34f, 0.40f, 0.52f) * 0.9f); if (heru_ == Heru_.None) { heruLamp.pos = woodLamp.pos; heruLamp.reach = 0.1f; flexView.localScale = Vector3.one; return; } if (heru_ == Heru_.Film) { HeruAt(heruView.position, heruYaw, "Trapped"); flexView.localScale = Vector3.one; return; } heruYaw = Mathf.MoveTowards(heruYaw, heru_ == Heru_.Waits ? SX < looseX ? 150f : 20f : face, 620f * dt); PoseHeru(x, h, on, dt);
            if (on) { heruSeat ??= heruRig?.Bone("seat"); float lean = Dashing ? 32f : sf.Low > 0f ? 30f : sf.OnGround ? 6f : sf.VY < 0f ? 14f : -4f; seatLean = Mathf.MoveTowards(seatLean, lean, 220f * dt); bodyYaw = heruYaw; walk.Yaw = sf.Face > 0 ? 0f : 180f; SeatFlex(); }
            else flexView.localScale = Vector3.one;
        }
        float heruYaw = 8f; Renderer flexHalo; readonly Lamp woodLamp = new Lamp { reach = 6f, color = new Color(0.95f, 0.9f, 1f) }; readonly Lamp heruLamp = new Lamp { reach = 9f, color = new Color(1f, 0.95f, 0.8f) }; static readonly Vector3 SeatOff = new Vector3(0f, -0.02f, 0f);
        void SeatFlex() { if (heruSeat == null) return; flexView.localScale = Vector3.one * 1.12f; flexView.SetPositionAndRotation(heruSeat.position + heruView.rotation * SeatOff, Quaternion.Euler(0f, heruYaw, 0f) * Quaternion.Euler(seatLean, 0f, 0f)); bool show = safeT <= 0f || Mathf.Repeat(safeT * 7f, 1f) < 0.6f; flexRig?.SetVisible(show); flexShown = show; flexRig?.Play("Ride", 0.12f); }
        void FlexClips()
        {
            if (flexRig == null) return; float v = Mathf.Abs(sf.VX); bool ground = sf.OnGround; if (sf.Carry > 0f) flexRig.Play("Fall", 0.2f); else if (ground) { if (v > 25f) flexRig.Play("Run", 0.1f, Mathf.Clamp(v / st.runSpeed * 1.9f, 0.7f, 2.1f)); else flexRig.Play("Idle", 0.15f); } else if (!sideAir && sf.VY < 0f) flexRig.Restart("Jump"); else if (sideAir && sf.VY < sideVy - 250f) flexRig.Restart("DoubleJump"); else if (sf.VY > 80f) flexRig.Play("Fall", 0.2f); sideAir = !ground; sideVy = sf.VY;
        }
        void PoseHeru(float x, float h, bool on, float dt)
        {
            heruView.SetPositionAndRotation(SW(x, h) + Vector3.forward * (Mathf.Cos(heruYaw * Mathf.Deg2Rad) * -0.3f), Quaternion.Euler(0f, heruYaw, 0f)); float v = on ? Mathf.Abs(sf.VX) : 0f; if (on)
            {
                bool air = !sf.OnGround; if (Dashing) heruRig?.Play("Dash", 0.06f, 1.3f); else if (sf.Carry > 0f) heruRig?.Play("Air", 0.2f); else if (air) { if (!heruAir && sf.VY >= 0f || sf.VY > -260f) heruRig?.Play("Air", 0.12f); } else if (sf.Low > 0f) heruRig?.Play("Duck", 0.08f, Mathf.Max(0.3f, v / 190f)); else if (heruLandT < 0.12f && v < 60f) heruRig?.Play("Land", 0.05f); else if (v > 130f) heruRig?.Play("Gallop", 0.1f, v / 165f); else if (v > 14f) heruRig?.Play("Walk", 0.15f, Mathf.Max(0.8f, v / 60f)); else heruRig?.Play("Idle", 0.25f); heruAir = air; if (v > 200f && !air && Mathf.Repeat(woodsT, 0.10f) < dt) Sparks(1);
            }
            else if (heru_ == Heru_.Loose) { if (looseT >= 0.45f) heruRig?.Play(Mathf.Abs(looseH - wm.Floor(looseX)) > 20f ? "Air" : "Scared", 0.1f, looseT > CatchTime ? 2.4f : 1.2f); if (Mathf.Repeat(woodsT, 0.09f) < dt) fx.Mote(SW(looseX, looseH + Random.Range(10f, 70f)), Vector3.back * 2f, Gold, 0.3f, 0.7f); } else heruRig?.Play("Idle", 0.3f);
            heruLamp.pos = SW(x, h + 100f, 3.2f); heruLamp.reach = Mathf.Lerp(4f, 9f, woodsDim);
            // He glows; shadow moths make his light small.
            Vector3 c = SW(x, h + 45f, -0.4f); float beat = 0.92f + 0.08f * Mathf.Sin(woodsT * 2.1f); heruHalo.transform.SetPositionAndRotation(c, cam.transform.rotation); heruHalo.transform.localScale = Vector3.one * Mathf.Lerp(6f, 15f, woodsDim); LevelFx.SetGlow(heruHalo, new Color(0.34f, 0.30f, 0.16f) * (woodsDim * beat * (Dashing ? 1.5f : 1f))); heruHalo2.transform.SetPositionAndRotation(SW(x, h + 6f, -0.2f), cam.transform.rotation); heruHalo2.transform.localScale = new Vector3(13f * woodsDim, 3.4f, 1f); LevelFx.SetGlow(heruHalo2, new Color(0.30f, 0.27f, 0.20f) * (woodsDim * beat));
        }

        // ---------------------------------------------------------------- the camera: upright it looks a little ahead along the way

        void WoodsCamera(float dt, bool now)
        {
            bool up = cam.aspect < 1f; float want = (up ? OnHeru ? 52f : 41f : OnHeru ? 30f : 27f) + (Dashing ? 3f : 0f); sideFov = now || sideFov < 1f ? want : Mathf.Lerp(sideFov, want, 1f - Mathf.Exp(-2.2f * dt)); if (rootsOn && up) want = 44f; float half = SideFar * Mathf.Tan(sideFov * 0.5f * Mathf.Deg2Rad), wide = half * cam.aspect, go = Mathf.Clamp(sf.VX / 200f, -1f, 1f); if (OnHeru && go > -0.1f) go = Mathf.Max(go, 0.75f); sideLead = now ? wide * 0.5f : Mathf.Lerp(sideLead, go * wide * (up ? Chased ? 0.36f : 0.6f : Chased ? 0.36f : 0.5f), 1f - Mathf.Exp(-2.4f * dt)); Vector2 me = new Vector2(SX, SH) / 30f; if (rootsOn) sideLead = HeruZ - 2.6f - me.x; float floor = wm.Floor(SX) / 30f, hy = sf.OnGround || SH / 30f > floor + 7.5f ? me.y : Mathf.Max(floor, Mathf.Min(me.y, floor + 1.2f)); Vector2 w = new Vector2(me.x + sideLead, hy + (up ? 3.4f : 3.0f)); sideCam = now ? w : new Vector2(Mathf.Lerp(sideCam.x, w.x, 1f - Mathf.Exp(-7f * dt)), Mathf.Lerp(sideCam.y, w.y, 1f - Mathf.Exp(-3.2f * dt))); sideCam.y = Mathf.Clamp(sideCam.y, me.y - half * 0.62f, me.y + half * 0.6f); PlaceWoodsCamera();
        }
        void PlaceWoodsCamera()
        {
            bool up = cam.aspect < 1f; float turn = (up ? 20f : 9f) * Mathf.Deg2Rad; Vector3 look = SideO + new Vector3(0f, sideCam.y, sideCam.x), eye = look + new Vector3(SideFar * Mathf.Cos(turn), 2.8f, -SideFar * Mathf.Sin(turn)); if (shake > 0f) { eye += new Vector3(0f, Mathf.Sin(Time.time * 53f + 1f), Mathf.Sin(Time.time * 61f)) * 0.16f * shake; shake -= Time.deltaTime; } cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); cam.fieldOfView = sideFov; camPos = eye; camYaw = 270f;
        }
        /// <summary>Night in the deep woods. dim: Heru's light, 1 = full.</summary>
        void WoodsLight()
        {
            float d = Inner ? 0.80f : Mathf.Lerp(0.48f, 1f, woodsDim); sky.gameObject.SetActive(false); cam.farClipPlane = 140f; RealmLight.Clock(330f); RealmLight.Mood(cam, 0f); RealmLight.Inside(cam, new Color(0.66f, 0.68f, 1.05f) * d, new Color(0.44f, 0.38f, 0.66f) * d, new Color(0.105f, 0.155f, 0.32f) * Mathf.Lerp(0.6f, 1f, d), 38f, 84f, 1.3f * d); Shader.SetGlobalColor("_RealmSun", Color.black); still.SetFloat("_Glow", 1f); glowMat.SetFloat("_Glow", 1.1f);
        }

        // ---------------------------------------------------------------- what FIRE leans toward; the call on the screen

        void WoodsTarget(Vector3 at, float range)
        {
            aimGrey = null; aimBeast = null; aimBreak = null; aimShip = aimBird = false; aimMark = null; range = Mathf.Min(range, 15f); float f = walk.Yaw < 90f ? 1f : -1f, best = 1e9f; foreach (var m in woodMarks) { if (!m.live()) continue; Vector3 d = m.pos - at; d.x = 0f; if (d.magnitude > range || d.z * f < -0.5f) continue; float score = d.magnitude * (m.foe ? 0.7f : 1f); if (score < best) { best = score; aimMark = m; } }
        }
        static Texture2D arrowPic; void WoodsHud(float w, float h)
        {
            if (!woodsOn || film != null || callT <= 0f || callWords == "") return; if (arrowPic == null) arrowPic = MakeArrow(); float a = Mathf.Clamp01(callT * 4f), beat = 1f + 0.07f * Mathf.Sin(Time.unscaledTime * 12f); words.fontSize = 22; words.alignment = TextAnchor.MiddleCenter; words.wordWrap = false; float tw = words.CalcSize(new GUIContent(callWords)).x + 34f; var r = new Rect((w - tw) * 0.5f, sayT > 0f ? TalkBox.yMax + 8f : Wide ? Top + 8f : h * 0.187f, tw, 40f); Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(0.62f, 0.42f, 0.95f, a), 20f); Box(r, new Color(0.97f, 0.97f, 0.92f, a), 18f); Plain(r, callWords, words, new Color(0.16f, 0.08f, 0.30f, a));
            if (callKind == 0 || callFor == null) return; Vector3 v = cam.WorldToViewportPoint(SW(callFor.x + callFor.w * 0.5f, callFor.h + (callKind == 2 ? 22f : callKind == 1 ? 110f : 165f))); float size = 66f * beat; Vector2 p = new Vector2(Mathf.Clamp(v.x * w, 50f, w - 46f), Mathf.Clamp((1f - v.y) * h, h * 0.26f, h * 0.62f)); var m = GUI.matrix; GUI.color = new Color(1f, 1f, 1f, a); if (callKind == 3) { for (int i = 0; i < 2; i++) { var q = new Vector2(p.x + (i - 0.5f) * 30f, p.y); GUIUtility.RotateAroundPivot(90f, q); GUI.DrawTexture(new Rect(q.x - size * 0.42f, q.y - size * 0.42f, size * 0.84f, size * 0.84f), arrowPic); GUI.matrix = m; } } else { if (callKind == 2) GUIUtility.RotateAroundPivot(180f, p); GUI.DrawTexture(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), arrowPic); GUI.matrix = m; } GUI.color = Color.white;
        }
        static Texture2D MakeArrow()
        {
            const int N = 96; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "Arrow" }; float Out(float x, float y) { /* distance to the arrow's edge, inside is negative */ float head = Mathf.Max(Mathf.Abs(x) * 0.72f + (y - 0.40f) * 0.70f, -(y + 0.02f)), shaft = Mathf.Max(Mathf.Abs(x) - 0.15f, Mathf.Max(-(y + 0.40f), y - 0.05f)); return Mathf.Min(head, shaft); } for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float d = Out((i + 0.5f) / N - 0.5f, (j + 0.5f) / N - 0.5f); Color c = d < 0f ? new Color(1f, 0.82f, 0.22f) : new Color(0.16f, 0.08f, 0.28f); c.a = Mathf.Clamp01((0.055f - d) * 60f); t.SetPixel(i, j, c); } t.Apply(false); return t;
        }

        // ---------------------------------------------------------------- for the test tour: he rides by himself

        /// <summary>The test buttons of level 4 (RealmPause.cs, TestPage).</summary>
        static readonly (string, int)[] WoodsTests = { ("4: opening", -1), ("Level 4", 0), ("4: lantern 1", 1), ("4: lantern 2", 2), ("4: on foot", 3), ("4: flowers", 4), ("4: sneeze", 5), ("4: moon door", 6), ("4: story", 100), ("4: chase", 7), ("4: canopy", 8), ("4: campfire", -2) };

        void GoWoods(int from) => EnterWoods(from); void GoTale() { EnterWoods(6); FilmTale(); }
        void WoodsPut(float metres) { sf.X = metres * 30f; sf.Y = -wm.Floor(sf.X); sf.VX = 0f; WoodsCamera(0f, true); }
        void WoodsThrow() { bool was = noHurt; noHurt = false; safeT = 0f; WoodsHit("Test", -1f); noHurt = was; }
        void WoodsNote() { Debug.Log($"[Tour] woods {heru_} at {SX / 30f:0} of {wm.end / 30f:0} m, h {SH / 30f:0.0}, v {sf.VX:0}, hearts {hearts}, lost {woodsLost}, fell {woodsFell}, lantern {woodsFrom}, t {woodsT:0}, things {wm.things.Count}"); }
        bool woodsAuto; Vector2 WoodsPilot()
        {
            if (film != null) return Vector2.zero; if (OnHeru) foreach (var f in wFoes) { float q = f.x - SX; if (q < -10f || q > 130f) { if (f.k == W_.Moth && f.s == 1 && f.t > 1.5f) Dash(); continue; } if (f.k == W_.Beetle && f.s == 0 || f.k == W_.Owlet && f.s < 3) Dash(); else if (f.k == W_.Acorn && f.s == 1 && q < 110f || f.k == W_.Hand && (f.s == 2 || f.s == 3)) { if (sf.OnGround) WoodsJump(); } } WoodsMap.Thing n = null; foreach (var t in wm.things) if (!t.broken && t.x + t.w > SX - 30f && t.k <= WoodsMap.K.Step) { n = t; break; } Vector2 go = new Vector2(1f, 0f); float d = n == null ? 1e9f : n.x - SX; bool g = sf.OnGround; if (n != null) { if (n.k == WoodsMap.K.Branch && OnHeru) { if (d < 130f) go.y = -1f; } else if (n.k == WoodsMap.K.Thorns) { if (OnHeru) { if (d < 190f && d > 0f) Dash(); } else if (d < 130f) go.x = 0f; } else if (d < (n.k == WoodsMap.K.Step ? 75f : 100f) && d > -10f && g) { WoodsJump(); } } if (!OnHeru && !g && sf.VY > 150f && sf.Flutter) WoodsJump(); if (OnHeru && !g && sf.Hold && sf.VY > -200f) sf.Release(); if (heru_ == Heru_.Waits && Mathf.Abs(SX - looseX) < 40f) go.x = 0f; return go;
        }
    }
}
