using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 2, second half (build parts 7 to 11): the dark cave seen from the side. Flex moves with the same on-foot code as inside the Hollow Tree, through the plan in GloomMap.cs. One toy, always the
    /// same rules: a blue mushroom sings when he shoots it or lands on it, gives light, and the gold steps round it open; the pink ones throw him up. The dark never hurts.
    /// The look is in RealmGloomLook.cs, Old Echo in RealmGloomEcho.cs, the song in RealmGloomSong.cs, the rising sea in RealmGloomSea.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Seconds a mushroom shines and its steps stay (Easy, Normal, Hard); it blinks this long before they close.</summary>
        static float SingTime => Difficulty.Of(7.5f, 5.5f, 4.6f); const float SingBlink = 1.1f;
        /// <summary>How hard a pink cap throws him, and in time with the song.</summary>
        const float CapThrow = 1150f, CapInTime = 1290f;
        /// <summary>Spiders: how fast over the roof, seconds of warning, how fast down.</summary>
        const float SpiderPace = 74f, SpiderWarn = 0.5f, SpiderDrop = 560f;

        // ----------------------------------------------------------------

        const int GloomFour = 2048, GloomFive = 4096, GloomDen = 8192, GloomOut = 16384, GloomSong = 524288, HallDone = 67108864, GiantBit = 134217728, GloomBits = WaveBit | HallDone | GiantBit * 7 | BeachSplit | GloomFour | GloomFive | GloomDen | GloomOut | GloomSong; const string GloomLook = "Glowshroom";
        static readonly Vector3 GloomO = BeachRoute.O + new Vector3(2500f, 0f, 0f); bool gloomOn, nyxBack, gloomStuck; GloomMap gm; float gloomFov, capPitch, gloomT; int gloomLit; Mark gloomCrack; readonly List<Mark> gloomMarks = new List<Mark>();
        bool GloomTold(int bit) => (toldBits & 1L << bit) != 0;

        /// <summary>from: 3 the split, 4 before Old Echo's rooms, 5 after the song, 6 at her hall, 7 in the song: Nyx is there and the cave sings already.</summary>
        void EnterGloom(int from, float x = -1f, float h = 0f)
        {
            EndJar(); DropLoad(); LeaveTunnel(); LeaveShaft(); ClearGloomMarks(); while (beasts.Count > 0) Forget(beasts[0]); foreach (var s in greys.shots) s.on = false; ClearSling(); SideO = GloomO; if (gloomRoot == null) BuildGloom(); bool hall = from == 8; glowLook = from >= 5 && !hall ? 2 : 1; gloomOn = sideOn = true; gloomRoot.gameObject.SetActive(true); gm = new GloomMap(); st ??= new OnFootTuning(); sf = new FlexOnFoot(st); sf.Reset(gm.map); sf.X = x >= 0f ? x : from == 3 ? 180f : from == 4 ? GloomMap.Lamp4 + 40f : from == 5 ? GloomMap.Lamp5 + 60f : from == 7 ? GloomMap.HallX + 20f : hall ? 20325f : 13080f; sf.Y = -(x >= 0f ? h : from == 3 ? 0f : from == 4 ? GloomMap.HuntH : from == 5 || from == 7 ? GloomMap.HallH : hall ? GloomMap.HallFloor : GloomMap.SeaTop); sf.SafeX = sf.X; sf.SafeY = sf.Y;
            gloomLit = from == 7 || hall ? 4 : Mathf.Min(from, 5); nyxBack = from >= 5 && !hall; sideAcc = sideDark = 0f; toldBits = 0; chats = null; chat = null; chatRest = from == 3 ? 3f : 1f; point = new Point_ { at = SW(SX, SH), side = from }; checkpoint = point.at; lamps.Clear(); lamps.AddRange(gloomLamps); gloomT = 0f; foreach (var s in gm.singers) { s.lit = s.id == 0 && from == 3 ? 6f : 0f; if (s.noHat && s.x > 13000f) s.off = false; }
            foreach (var s in gm.singers) { var q = s; AddGloomMark(new Mark { pos = SW(s.x, s.h + 100f, -0.4f), r = 2.1f, inside = true, live = () => gloomOn && !q.off && q.gone <= 0f && q.lit < SingTime - 0.8f && echo != Echo_.Dizzy, hit = (p, d) => Ring(q, true) }); } foreach (var s in gm.spiders) { var q = s; AddGloomMark(new Mark { r = 0.95f, foe = true, inside = true, live = () => gloomOn && !q.out_ && q.doing < 9 && gm.Lit(q.x, q.h), hit = (p, d) => BeatSpider(q) }); }
            AddGloomMark(gloomCrack = new Mark { pos = SW(5760f, 1452f), r = 2.3f, inside = true, live = () => gloomOn && gm.map.solids.Contains(gm.cracked), hit = (p, d) => { gm.map.solids.Remove(gm.cracked); fx.Play("Shatter", 1f); fx.Play("Crack", 0.9f); shake = 0.5f; for (int i = 0; i < 4; i++) { fx.Burst(gloomCrack.pos + Random.insideUnitSphere, new Color(0.45f, 0.42f, 0.70f), 24, 5f, 0.4f, 0.9f); Smoke(gloomCrack.pos + Random.insideUnitSphere, Vector3.up, 2f, 1f); } } });
            ResetHunt(); ResetWays(); ResetSong(from); ResetSea(from); ResetDen(from); mode = Mode.Walk; modeT = 0f; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); nyxView.gameObject.SetActive(nyxBack); nyxView.localScale = Vector3.one; if (nyxBack) nyxView.position = NyxInGloom(); LevelLooks.Wear(GloomLook, nyxBack ? GloomLook : ""); sideFov = -1f; SyncSide(1f); GloomCamera(0f, true); GloomLight(); if (from == 7) StartSong(); else fx.PlayMusic("CaveDark", 1.2f); SecretMarks();
        }
        void AddGloomMark(Mark m) { marks.Add(m); gloomMarks.Add(m); } void ClearGloomMarks() { foreach (var m in gloomMarks) marks.Remove(m); gloomMarks.Clear(); }
        void LeaveGloom()
        {
            if (!gloomOn) return; gloomOn = sideOn = false; ClearGloomMarks(); gloomRoot.gameObject.SetActive(false); lamps.Clear(); SideO = TrailRoute.O + new Vector3(600f, 0f, 0f); chats = null; chat = null; nyxView.gameObject.SetActive(true); nyxView.localScale = flexView.localScale = Vector3.one; climbPose?.Set(false, 0f); climbPose?.Hang(0f); shadow.gameObject.SetActive(true); cam.fieldOfView = Fov; sky.gameObject.SetActive(true); HideEcho(); Time.timeScale = 1f;
        }
        /// <summary>All hearts gone: back to the last lantern.</summary>
        void GloomBack() { int from = point.side; EnterGloom(from); Toast(from == 8 ? "Starting from the hall" : from == 6 ? "Starting from her door" : from == 7 ? "Again, with the beat" : "From the lantern again"); }

        // ---------------------------------------------------------------- the loop

        void StepGloom(float dt)
        {
            beachT += dt; gloomT += dt; save.beachClock = beachT; save.beachSlips = beachFalls; if (inBlack != null) { SyncSide(dt); GloomCamera(dt, false); GloomPicture(dt); return; } Vector2 s = input.Steer; float ax = Mathf.Abs(s.x) < 0.25f || Mathf.Abs(s.x) < 0.45f * Mathf.Abs(s.y) ? 0f : Mathf.Sign(s.x) * Mathf.Clamp01((Mathf.Abs(s.x) - 0.1f) * 1.5f); var stick = new Vector2(ax, -s.y);
            if (!beachAuto) { if (input.MainPressed && sf.Carry <= 0f) { if (flingS > 0) LetFly(); else SidePress(); } if (!input.Main && sf.Hold) sf.Release(); }
            RollPress(); sideAcc += dt; int n = 0, most = beachAuto ? 8 : 4; while (sideAcc >= 1f / 60f && n++ < most) { sideAcc -= 1f / 60f; if (beachAuto) GloomBot(ref stick); GloomTick(stick, 1f / 60f); if (!gloomOn || inBlack != null || film != null) return; } if (sideAcc > 0.1f) sideAcc = 0f;
            SyncSide(dt); if (flingS > 0) PoseFling(dt); GloomCamera(dt, false); GloomPicture(dt); DrawBits(walk.Position, dt); GloomFinds(dt); StepShellNotes(dt); StepChat(dt);
        }
        void GloomTick(Vector2 stick, float dt)
        {
            foreach (var s in gm.singers) { if (s.ring < 9f) s.ring += dt; if (s.lit > 0f && !s.always) { s.lit -= dt; if (s.lit <= 0f) fx.Play("Pop", 0.2f, 0.2f); } } StepBroken(dt); StepSteps(dt); StepSong(dt); if (film != null) return; bool ground = sf.OnGround; float vy = sf.VY, prev = SH; StepRoll(ref stick, dt); if (flingS > 0) StepFling(stick, dt); else sf.Step(stick);
            if (sf.OnGround && !ground) { if (vy > 260f) fx.Burst(walk.Position + Vector3.up * 0.1f, new Color(0.45f, 0.45f, 0.8f), 6, 1.6f, 0.2f, 0.35f); foreach (var s in gm.singers) if (!s.noHat && !s.off && s.gone <= 0f && Mathf.Abs(s.x - SX) < 66f && Mathf.Abs(SH - s.h - GloomMap.HatTall) < 5f) Ring(s, false); }
            StepCaps(dt, prev); StepWays(dt); if (inBlack != null || film != null) return; StepSpiders(dt, prev); StepHunt(dt); StepSea(dt); StepDen(dt); if (!gloomOn || inBlack != null || film != null) return; float low = SX > 19000f ? WayLow : SX > GloomMap.RunA ? GloomMap.DenH - 330f : SX > 12080f && SX < 12960f ? 100f : SX > 12960f ? GloomMap.DenH - 400f : SX > 9700f ? 180f : SX > 8940f ? 0f : SX > 8080f ? 20f : SX > 4150f ? 160f : SX > 3130f ? 200f : SX > 2480f ? -110f : -160f; if (SH < low && sf.Carry <= 0f) GloomFall();
            if (gloomLit < 4 && Mathf.Abs(SX - GloomMap.Lamp4) < 80f && SH < 400f) GloomLantern(4, GloomFour); if (gloomLit >= 5 && point.side < 6 && SX > 13000f && SH > GloomMap.SeaTop - 20f && sf.OnGround) { point = new Point_ { at = SW(SX, SH), side = 6 }; save.beach |= GloomDen; GameState.Save(); Toast("You start from here now"); if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } } GloomWords();
        }
        void GloomLantern(int i, int bit) { gloomLit = i; point = new Point_ { at = SW(SX, SH), side = i }; save.beach |= bit; GameState.Save(); fx.Play("Chime", 1f); fx.Burst(SW(i == 4 ? GloomMap.Lamp4 : GloomMap.Lamp5, (i == 4 ? GloomMap.HuntH : GloomMap.HallH) + 60f, -1.2f), new Color(1f, 0.75f, 0.3f), 40, 4f, 0.4f, 1f); if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } Toast("Lantern lit. You start from here now"); }
        void GloomFall() { if (songOn) { int at = Mathf.RoundToInt((sf.SafeX - 9800f) / 152f); songFell.TryGetValue(at, out int n); songFell[at] = n + 1; } fx.Play("Whoosh", 0.8f); fx.Burst(walk.Position, new Color(0.4f, 0.8f, 1f), 24, 4f, 0.4f, 0.7f); if (!BeachFall()) return; sf.Respawn(); safeT = Mathf.Max(safeT, 2.2f); Toast(TellOnce(21) ? "The little moths lift you back up" : "The moths have you"); }

        // ---------------------------------------------------------------- the blue ones, the gold ones, the pink ones

        void Ring(GloomMap.Singer s, bool shot)
        {
            if (s.off || s.gone > 0f || s.lit > SingTime - 0.5f && !shot) return; s.lit = SingTime; s.ring = 0f; fx.Sing("Bloom", shot ? 1f : 0.85f, Mathf.Pow(2f, s.pitch / 12f)); Vector3 p = SW(s.x, s.h + 105f, 0.6f); fx.Burst(p, new Color(0.4f, 1f, 0.95f), 34, 6f, 0.35f, 1f); shake = Mathf.Max(shake, 0.18f); EchoHears(s.x, s); foreach (var q in gm.steps) if (q.by == s.id) fx.Burst(SW(q.x, q.h, 0.3f), Gold, 8, 2.4f, 0.25f, 0.6f);
        }
        void StepSteps(float dt)
        {
            foreach (var q in gm.steps)
            {
                bool want = q.always || (q.by >= 0 ? gm.singers[q.by].lit > 0f : BeatOpen(q.group, SongMore(q.x))); q.k = Mathf.MoveTowards(q.k, want ? 1f : 0f, dt * (want ? 6f : 5f)); if (want == q.open) continue; q.open = want; if (want) gm.map.oneWays.Add(q.o); else { gm.map.oneWays.Remove(q.o); if (q.by >= 0 && Mathf.Abs(q.x - SX) < 700f) fx.Play("Pop", 0.25f, 0.2f, 0.1f); }
            }
        }
        void StepCaps(float dt, float prev)
        {
            foreach (var c in gm.caps)
            {
                if (c.sq < 9f) c.sq += dt; if (c.lit > 0f) c.lit -= dt; if (c.gone > 0f) { c.gone -= dt; continue; } if (sf.Carry > 0f || flingS > 0 || Mathf.Abs(SX - c.x) > 62f || sf.VY < 0f || prev < c.Top - 3f || SH > c.Top) continue;
                bool beat = songOn && OnBeat; sf.Y = -c.Top; sf.VY = -(beat ? CapInTime : CapThrow); sf.OnGround = false; sf.Flutter = true; sf.CanCut = false; sf.HoldT = 9f; sf.PressT = 0f; sf.SafeX = c.chase ? sf.SafeX : sf.SafeX; c.sq = 0f; c.lit = 3.2f; fx.Play("Boing", 0.8f, 0.05f); fx.Sing("Bloom", 0.45f, Mathf.Pow(2f, (12 + capPitch) / 12f)); capPitch = capPitch >= 7f ? 0f : capPitch + (capPitch == 0f ? 4f : 3f); fx.Burst(SW(c.x, c.Top, 0.4f), new Color(1f, 0.55f, 0.85f), 20, 4f, 0.3f, 0.6f); flexRig?.Restart("DoubleJump"); EndRoll(); if (c.kick != 0f) { sf.Push = c.kick; kickT = KickTime; } if (c.chase) EchoCap(c);
                // The next one lights up, so he knows where to go.
                GloomMap.Cap next = null; foreach (var q in gm.caps) if (q.x > c.x + 20f && q.x < c.x + 330f && (next == null || q.x < next.x)) next = q; if (next != null && c.x < 9000f) next.lit = Mathf.Max(next.lit, 2.6f);
            }
        }

        // ---------------------------------------------------------------- spiders

        void StepSpiders(float dt, float prev)
        {
            int k = 0; foreach (var s in gm.spiders)
            {
                var mark = gloomMarks[gm.singers.Count + k++]; mark.pos = SW(s.x, s.h, 0.1f); if (s.out_ || s.extra && Difficulty.Level == 0) continue; float dx = SX - s.x; if (Mathf.Abs(dx) > 900f) continue; bool lit = gm.Lit(s.x, s.h); s.t += dt; if (lit) { if (s.t < 100f) { s.t += 100f; if (Mathf.Abs(dx) < 420f && TellOnce(26)) { tip = "They freeze in the light. Shoot!"; tipT = 4f; } } } else { if (s.t >= 100f) s.t -= Mathf.Floor(s.t / 100f) * 100f; s.t = Mathf.Min(s.t, 60f); }
                if (!lit) switch (s.doing)
                {
                    case 0: { float top = s.roof - 22f; s.h = Mathf.MoveTowards(s.h, top, 170f * dt); bool near = Mathf.Abs(dx) < 420f && SH < s.roof - 40f && SH > s.roof - 480f && sf.Carry <= 0f; if (near) s.x = Mathf.Clamp(Mathf.MoveTowards(s.x, SX, SpiderPace * Difficulty.Of(0.7f, 1f, 1.2f) * dt), s.x0, s.x1); if (near && s.h > top - 4f && Mathf.Abs(SX - s.x) < 46f) { s.doing = 1; s.t = 0f; fx.Play("Charge", 0.35f, 0.2f); } break; }
                    case 1: if (s.t > SpiderWarn) { s.doing = 2; s.t = 0f; fx.Play("Whoosh", 0.35f, 0.2f); } break;
                    case 2: { float f = Mathf.Max(gm.FloorAt(s.x, s.roof - 100f) + 26f, s.roof - 380f); s.h = Mathf.MoveTowards(s.h, f, SpiderDrop * dt); if (s.t > 1.3f) { s.doing = 0; s.t = 0f; } break; }
                }
                if (sf.Carry > 0f || flingS > 0 || Mathf.Abs(dx) > 34f || SH > s.h + 26f || SH + 56f < s.h - 14f) continue; if (sf.VY > 60f && prev > s.h + 8f) { sf.Bounce(); fx.Play("Pop", 0.8f, 0.1f); BeatSpider(s); continue; } if (!lit && safeT <= 0f) { lostTo = "spider"; SideHurt("Ouch!", dx >= 0f ? 1f : -1f); if (inBlack != null) return; }
            }
        }
        void BeatSpider(GloomMap.Spider s) { if (s.out_) return; s.out_ = true; Vector3 p = SW(s.x, s.h, 0.2f); save.creatures++; fightT = 3f; CountWin(p); fx.Play("Pop", 0.9f, 0.1f); fx.Burst(p, new Color(0.8f, 0.6f, 1f), 24, 4f, 0.3f, 0.6f); AddSoul(p, false, false); Moths(2, p); sinceHeart++; if (hearts < maxHearts && sinceHeart >= 4) { sinceHeart = 0; Heal("A heart!"); } }

        // ---------------------------------------------------------------- what FIRE leans toward

        void GloomTarget(Vector3 at, float range)
        {
            aimGrey = null; aimBeast = null; aimBreak = null; aimShip = aimBird = false; aimMark = null; range = Mathf.Min(range, 16f); float f = walk.Yaw < 90f ? 1f : -1f, best = 1e9f; foreach (var m in gloomMarks) { if (!m.live()) continue; Vector3 d = m.pos - at; d.x = 0f; if (d.magnitude > range + (m == echoMark ? 8f : 0f) || d.z * f < (m.foe ? 0.2f : -4f)) continue; float score = d.magnitude * (m.foe ? 0.6f : 1f) + (d.z * f < 0f ? 6f : 0f); if (denRound > 0 && !m.foe && m != gloomCrack) score += SpikeOver(m.pos) ? -9f : 0f; if (m == echoMark) score -= 40f; if (score < best) { best = score; aimMark = m; } }     // while she sees stars every shot goes to her, not into a mushroom beside him
        }

        // ---------------------------------------------------------------- finds, words, talk

        void GloomFinds(float dt)
        {
            for (int i = 0; i < gm.finds.Count; i++)
            {
                var f = gm.finds[i]; var v = findViews[i]; if (!v.gameObject.activeSelf) continue; Vector3 at = SW(f.x, f.h + 32f); if (f.shell >= 0) { v.rotation = Quaternion.Euler(12f * Mathf.Sin(Time.time * 1.7f), Time.time * 70f, 0f); } if (Mathf.Abs(f.x - SX) < 600f && Mathf.Repeat(Time.time + i, 0.35f) < dt) fx.Mote(at + Random.insideUnitSphere * 0.8f, Vector3.up * 0.5f, Gold, 0.3f, 1f); if ((walk.Position + Vector3.up - at).magnitude > 1.8f || sf.Carry > 0f) continue; v.gameObject.SetActive(false);
                if (f.shell >= 0) FindShell(f.shell, at, (save.beach & ShellBit << f.shell) != 0); else { fx.Burst(at, Gold, 50, 6f, 0.4f, 1.1f); fx.Play("Treasure", 1f); if (f.moths > 0) { Moths(f.moths, at); Toast("Treasure!"); } if (f.heart) { if (hearts < maxHearts) Heal("A heart!"); else Moths(8, at); } }
            }
        }
        void GloomWords()
        {
            void Tell(int bit, bool when, string s, float t = 5f) { if (when && TellOnce(bit)) { tip = s; tipT = t; } } Tell(1, SX > 380f && SX < 900f && SH < 60f, "Shoot the blue mushroom", 6f); Tell(2, SX > 2160f && SX < 2480f, "Bounce on the pink ones", 5f); Tell(3, SX > 3950f && SX < 4150f && SH > 600f, "Two roads: jump down, or bounce on", 5f); Tell(4, SX > GloomMap.HuntA - 180f && SX < 7000f && SH < 400f, "She hears everything. Make noise somewhere else!", 6f); Tell(5, SX > 7230f && SX < 7560f && SH < 400f, "Which one is out of your way?", 5f);
        }
        bool GloomCalm { get { if (!sf.OnGround || sf.Carry > 0f || flingS > 0 || film != null || inBlack != null || echoAwake || seaOn || denRound > 0) return false; foreach (var s in gm.spiders) if (!s.out_ && Mathf.Abs(s.x - SX) < 300f && s.doing > 0) return false; return true; } }
        void GloomChats()
        {
            bool In(float a, float b, float low = -100f, float high = 9999f) => SX > a && SX < b && SH > low && SH < high; chats = new List<Chat_>
            {
                new Chat_ { bit = 40, when = () => In(900f, 1270f, 200f), lines = new[] { "FThe mushrooms are singing at me.", "NWhat are they singing?", "FOne note. Really loud." } },
                new Chat_ { bit = 41, when = () => In(3130f, 3330f, 600f), lines = new[] { "NI found a hole!", "FAnd?", "NIt's a very small hole." } },
                new Chat_ { bit = 42, when = () => In(5790f, 6050f, 0f, 400f), lines = new[] { "FThere's a bat here. He's asleep standing up.", "NDon't stare. He knows." } },
                new Chat_ { bit = 43, when = () => In(6100f, 6420f, 0f, 400f), lines = new[] { "FSomething big just moved up there.", "NBig like Tumble or big like a house?", "FStop asking me that." } },
                new Chat_ { bit = 44, when = () => In(12960f, 13160f, 2700f), lines = new[] { "NHer bedroom?", "FHer bedroom." } },
            };
        }

        // ---------------------------------------------------------------- Nyx beside him, once she is back

        Vector3 NyxInGloom() { float t = Time.time; return flingNext != null && flingS == 0 ? SW(flingNext.x, flingNext.h + 6f * Mathf.Sin(t * 2.1f), -0.4f) : SW(SX - sf.Face * 62f, SH + 128f + 5f * Mathf.Sin(t * 2.1f), -1.3f); }
        void StepNyxInGloom(float dt)
        {
            if (!nyxBack || film != null) return; if (!nyxView.gameObject.activeSelf) nyxView.gameObject.SetActive(true); if (flingS > 0) return; Vector3 was = nyxView.position, want = NyxInGloom(); if ((want - was).sqrMagnitude > 2500f) was = want; nyxView.position = Vector3.Lerp(was, want, 1f - Mathf.Exp(-3.4f * dt)); Vector3 go = nyxView.position - was; float sp = go.magnitude / Mathf.Max(dt, 1e-4f); float yaw = sp > 1.5f ? go.z >= 0f ? 12f : 168f : sf.Face > 0 ? 20f : 160f; nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(sp > 2f ? Mathf.Clamp(-go.y / Mathf.Max(dt, 1e-4f) * 4f, -25f, 25f) : 0f, yaw, 0f), 1f - Mathf.Exp(-6f * dt)); nyxRig?.Play(sp > 2.5f ? "Fly" : "Hover", 0.2f, 1.1f);
        }
    }
}
