using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Old Echo, huge, blind and very grumpy (level 2, build parts 8 and 11). She goes where the noise is. In her three rooms: make noise somewhere else and run. In her hall: make noise under a hanging
    /// stone and get away; she crashes into it, the stone comes down, and while she sees stars she can be hit. Three rounds. She isn't hurt: at the end she covers her ears and turns her back on them.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Seconds of running before she hears his feet (Easy, Normal, Hard); how far ahead of him she aims (seconds).</summary>
        static float HearsFeet => Difficulty.Of(1.7f, 1.15f, 0.9f); const float EchoLead = 0.50f;
        /// <summary>Flying to a noise (units per second, 30 = a metre); the warning with shadow, hiss and dust; how long she sits on a mushroom, and where she hit nothing.</summary>
        const float EchoFast = 760f; static float EchoWarn => Difficulty.Of(1.15f, 0.9f, 0.75f); const float EchoSits = 3.3f, EchoMissed = 0.9f, EchoWide = 105f;
        /// <summary>Room 3: this long after he has left a cap she is there. The cap is gone for a while.</summary>
        const float EchoCapWarn = 0.50f, CapAway = 5f;
        /// <summary>Her hall: hits for a round, seconds she sees stars.</summary>
        static float DenLife => Difficulty.Of(8f, 13f, 16f); static float DenStars => Difficulty.Of(7f, 5.4f, 4.4f);

        // ----------------------------------------------------------------

        enum Echo_ { Away, Listen, Go, Warn, Strike, Stay, Dizzy, Rise, Leave } Echo_ echo; float echoX, echoH, echoT, echoFeet, echoAt, echoLand, echoLong, echoRest, echoHurt, echoHp, denDark; bool echoAwake, echoTrick; GloomMap.Singer echoSinger; GloomMap.Cap echoCap; int denRound; Mark echoMark; Transform echoView; CharacterRig echoRig; Renderer echoShade, echoEyes; Material echoMat; readonly float[] spikeK = new float[4]; readonly Transform[] spikeViews = new Transform[4], chunkViews = new Transform[4]; readonly float[] spikeFall = { 9f, 9f, 9f, 9f };
        static readonly int[][] DenSpikes = { new[] { 0, 3 }, new[] { 1, 2 }, new[] { 2 } }; bool Den => denRound > 0; float EchoPerch => Den ? GloomMap.DenH + 350f : GloomMap.HuntH + 400f;
        void EchoDo(Echo_ e) { echo = e; echoT = 0f; }

        void ResetHunt() { echo = Echo_.Away; echoAwake = false; echoFeet = echoRest = 0f; echoSinger = null; echoCap = null; HideEcho(); AddGloomMark(echoMark = new Mark { r = 2.6f, foe = true, inside = true, live = () => gloomOn && echo == Echo_.Dizzy, hit = (p, d) => HitEcho(p) }); }
        void HideEcho() { if (echoView != null) echoView.gameObject.SetActive(false); }
        void ShowEcho(float x, float h) { if (echoView == null) BuildEcho(); echoView.gameObject.SetActive(true); echoX = x; echoH = h; }
        void BuildEcho()
        {
            echoView = new GameObject("Old Echo").transform; echoView.SetParent(gloomRoot, false); echoRig = CharacterRig.SpawnBig(echoView, 6); echoMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); echoMat.SetTexture("_BaseMap", Raw("EchoPalette", 64, 2, TextureFormat.RGBA32)); echoMat.SetFloat("_Lift", 0.10f); echoMat.SetFloat("_Shine", 0.1f); if (echoRig != null) foreach (var r in echoRig.Renderers) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) m[i] = echoMat; r.sharedMaterials = m; r.receiveShadows = false; } echoEyes = fx.Glow(gloomRoot, Color.black, 1f);
        }

        /// <summary>A mushroom sang here.</summary>
        void EchoHears(float x, GloomMap.Singer s)
        {
            if (!echoAwake && !Den || echo == Echo_.Dizzy || echo == Echo_.Strike || echo == Echo_.Stay && echoT < 0.4f || echo == Echo_.Leave) return; echoSinger = s; echoCap = null; echoAt = x; echoLand = gm.FloorAt(x, s.h + 20f); EchoDo(Echo_.Go); echoFeet = 0f; fx.Play("Hiss", 0.4f);
        }
        void EchoCap(GloomMap.Cap c) { if (!echoAwake) return; echoSinger = null; echoCap = c; echoAt = c.x; echoLand = c.Top; EchoDo(Echo_.Warn); echoLong = EchoCapWarn; fx.Play("Hiss", 0.6f); }

        void StepHunt(float dt)
        {
            if (Den) return; bool zone = SX > GloomMap.HuntA && SX < GloomMap.HuntB && gloomLit < 5; if (zone && !echoAwake) { echoAwake = true; ShowEcho(SX + 520f, EchoPerch + 160f); EchoDo(Echo_.Listen); fx.Play("Screech", 0.35f); shake = 0.3f; if (TellOnce(30)) Big("Shhh..."); }
            if (!zone && echoAwake) { echoAwake = false; EchoDo(Echo_.Leave); } if (echo == Echo_.Away) return; StepEcho(dt);
        }
        void StepEcho(float dt)
        {
            echoT += dt; if (echoHurt > 0f) echoHurt -= dt; if (echoRest > 0f) echoRest -= dt; echoMark.pos = SW(echoX, echoH + 20f, 0.6f); bool caps = !Den && SX > GloomMap.Room3; float quick = Den ? 1f + 0.13f * (denRound - 1) : 1f; switch (echo)
            {
                case Echo_.Listen:
                {
                    float want = caps ? SX - 260f : Den ? Mathf.Lerp(GloomMap.Den0 + 640f, SX, 0.35f) : SX + 150f * Mathf.Sin(Time.time * 0.5f); echoX = Mathf.MoveTowards(echoX, want, (Mathf.Abs(want - echoX) > 500f ? 520f : 150f) * dt); echoH = Mathf.Lerp(echoH, EchoPerch + 14f * Mathf.Sin(Time.time * 1.7f), 1f - Mathf.Exp(-2.5f * dt));
                    // Her ears are on his feet: standing still is silent, running isn't.
                    bool loud = sf.OnGround && Mathf.Abs(sf.VX) > 90f && sf.Carry <= 0f; echoFeet = Mathf.Max(0f, echoFeet + (loud ? dt : -1.6f * dt)); if (!caps && echoRest <= 0f && echoFeet > HearsFeet && echoT > 0.5f) { echoFeet = 0f; echoSinger = null; echoCap = null; echoAt = SX + sf.VX * EchoLead; echoLand = Den ? GloomMap.DenH : GloomMap.HuntH; EchoDo(Echo_.Go); if (TellOnce(31)) { tip = "She heard your feet! Stop, or make noise elsewhere"; tipT = 4.5f; } } break;
                }
                case Echo_.Go: echoX = Mathf.MoveTowards(echoX, echoAt, EchoFast * quick * dt); echoH = Mathf.Lerp(echoH, Mathf.Max(EchoPerch, echoLand + 260f), 1f - Mathf.Exp(-4f * dt)); if (Mathf.Abs(echoX - echoAt) < 4f) { EchoDo(Echo_.Warn); echoLong = EchoWarn / quick; fx.Play("Hiss", 0.9f, 0.05f); } break;
                case Echo_.Warn: echoX = Mathf.MoveTowards(echoX, echoAt, 1500f * dt); if (Mathf.Repeat(echoT, 0.07f) < dt) { fx.Burst(SW(echoAt + Random.Range(-60f, 60f), echoLand + 300f, 0.4f), new Color(0.55f, 0.5f, 0.75f), 3, 1.5f, 0.2f, 0.7f); } if (echoT > echoLong) { EchoDo(Echo_.Strike); fx.Play("Whoosh", 1f); } break;
                case Echo_.Strike:
                    echoH = Mathf.MoveTowards(echoH, echoLand + 95f, 2600f * dt); if (echoH > echoLand + 97f) break; shake = 0.9f; fx.Play("Boom", 0.9f); for (int i = 0; i < 4; i++) Smoke(SW(echoX + Random.Range(-90f, 90f), echoLand + 10f, 0.8f), Vector3.up, 2.2f, 1f); if (echoCap != null) { echoCap.gone = CapAway; fx.Play("Pop", 0.8f); }
                    if (sf.Carry <= 0f && flingS == 0 && Mathf.Abs(SX - echoX) < EchoWide && SH < echoLand + 150f && SH > echoLand - 50f) { EchoHitsHim(); if (inBlack != null) return; } int spike = Den && echoSinger != null ? SpikeAt(echoX) : -1; if (spike >= 0) { spikeFall[spike] = 0f; EchoDo(Echo_.Dizzy); echoTrick = true; echoHp = Mathf.Max(echoHp, 0.1f); break; } EchoDo(Echo_.Stay); if (Den && echoSinger != null && TellOnce(32)) { tip = "Nothing hangs over that one. Try another!"; tipT = 4f; } break;
                case Echo_.Stay: if (echoSinger != null) echoSinger.lit = Mathf.Min(echoSinger.lit, 1.5f); if (echoT > (echoSinger != null ? Den ? 1.6f : EchoSits : echoCap != null ? 0.35f : EchoMissed)) { echoSinger = null; echoCap = null; echoRest = 0.8f; EchoDo(Echo_.Listen); } break;
                case Echo_.Dizzy: echoH = Mathf.MoveTowards(echoH, GloomMap.DenH + 84f, 300f * dt); if (echoT > 0.22f && echoT - dt <= 0.22f) { shake = 1.2f; fx.Play("Shatter", 1f); fx.Play("Crack", 1f); fx.Play("Kong", 0.8f); fx.Burst(SW(echoX, echoH + 90f, 0.8f), new Color(0.6f, 0.55f, 0.85f), 50, 7f, 0.5f, 1f); Big("Tricked her!"); if (TellOnce(33)) { tip = "Now! Shoot!"; tipT = 3f; } } if (Mathf.Repeat(echoT, 0.14f) < dt) fx.Mote(SW(echoX + 70f * Mathf.Sin(echoT * 4.6f), echoH + 150f, 0.5f + 1.6f * Mathf.Cos(echoT * 4.6f)), Vector3.zero, Gold, 0.55f, 0.45f); if (echoT > DenStars) { echoTrick = false; echoRest = 1f; EchoDo(Echo_.Rise); fx.Play("Screech", 0.5f); shake = 0.5f; if (TellOnce(34)) { tip = "She's up again. Trick her once more!"; tipT = 4f; } } break;
                case Echo_.Rise: echoH = Mathf.Lerp(echoH, EchoPerch, 1f - Mathf.Exp(-3f * dt)); if (echoT > 1.1f) EchoDo(Echo_.Listen); break;
                case Echo_.Leave: echoH += 260f * dt; echoX += (SX > echoX ? -200f : 200f) * dt; if (echoT > 2.2f) { echo = Echo_.Away; HideEcho(); } break;
            }
        }
        /// <summary>Half a heart, a push, and she is gone again for a moment.</summary>
        void EchoHitsHim() { if (safeT > 0f || noHurt) return; float side = SX >= echoX ? 1f : -1f; SideNip(); sf.VX = side * 260f; sf.VY = -330f; sf.OnGround = false; echoRest = 2.5f; Toast("She heard you!"); }

        // ---------------------------------------------------------------- her hall

        void ResetDen(int from) { denRound = 0; denDark = 0f; echoTrick = false; for (int i = 0; i < 4; i++) { spikeK[i] = 0f; spikeFall[i] = 9f; } gloomStuck = false; }
        int SpikeAt(float x) { for (int i = 0; i < 4; i++) if (spikeK[i] > 0.8f && spikeFall[i] > 8f && Mathf.Abs(DenSinger(i).x - x) < 60f) return i; return -1; } GloomMap.Singer DenSinger(int i) => gm.singers[gm.singers.Count - 4 + i];
        bool SpikeOver(Vector3 p) { for (int i = 0; i < 4; i++) if (spikeK[i] > 0.5f && spikeFall[i] > 8f && Mathf.Abs(SW(DenSinger(i).x, 0f).z - p.z) < 1f) return true; return false; }
        void StepDen(float dt)
        {
            if (denRound == 0) { if (SX > 13420f && SH > GloomMap.DenH - 30f && sf.OnGround && gloomLit >= 5 && !gloomStuck) FilmDen(); return; } denDark = Mathf.MoveTowards(denDark, denRound == 3 ? 1f : 0f, dt * 0.7f); StepEcho(dt); if (inBlack != null || film != null) return;
            for (int i = 0; i < 4; i++)
            {
                var s = DenSinger(i); bool wants = System.Array.IndexOf(DenSpikes[denRound - 1], i) >= 0; s.off = denRound == 3 && i != 2 && echo != Echo_.Dizzy; if (s.off) s.lit = 0f; if (spikeFall[i] < 8f) { spikeFall[i] += dt; if (spikeFall[i] > 3f && echo != Echo_.Dizzy) { spikeFall[i] = 9f; spikeK[i] = 0f; } } else spikeK[i] = Mathf.MoveTowards(spikeK[i], wants ? 1f : 0f, dt * 0.9f);
                // Round 2: the mushrooms walk about.
                float go = denRound == 2 && echo != Echo_.Strike && echo != Echo_.Dizzy ? 70f * Mathf.Sin(gloomT * 0.8f + i * 1.7f) : 0f; s.slide = Mathf.MoveTowards(s.slide, go, 60f * dt); s.x = s.home + s.slide; gloomMarks[s.id].pos = SW(s.x, s.h + 100f, -0.4f);
            }
            if (denRound == 3 && echo == Echo_.Listen) { denHum -= dt; if (denHum <= 0f) { denHum = 4.5f; HumPart(3); var s = DenSinger(2); for (int i = 0; i < 6; i++) fx.Mote(Vector3.Lerp(nyxView.position, SW(s.x, s.h + 100f), i / 6f), Vector3.up * 0.3f, new Color(0.6f, 1f, 0.95f), 0.5f, 1.2f); } }
        }
        float denHum;
        void HitEcho(float power)
        {
            if (echo != Echo_.Dizzy || echoHp <= 0f) return; echoHp -= power; echoHurt = 0.14f; fx.Play("Pop", 0.5f, 0.15f, 0.05f); fx.Burst(echoMark.pos + new Vector3(1.4f, Random.Range(-0.6f, 1.2f), Random.Range(-1.4f, 1.4f)), Gold, 8, 3f, 0.25f, 0.35f); if (echoHp > 0f) return;
            fx.Play("Star", 1f); shake = 1f; fx.Burst(echoMark.pos, Gold, 70, 7f, 0.45f, 1f); Moths(10, echoMark.pos); if (denRound >= 3) { Fill(Charge.Boss, null, echoMark.pos); FilmEchoSulks(); return; } denRound++; echoHp = DenLife; echoTrick = false; echoRest = 1.4f; EchoDo(Echo_.Rise); fx.Play("Screech", 0.9f); shake = 0.9f; Big(denRound == 2 ? "Two more!" : "One more!"); if (hearts < maxHearts) Heal("A heart!"); if (denRound == 3) { Say("Flex", "Who turned off the light?"); Say("Nyx", "Listen to me. I'll hum where it is."); }
        }

        /// <summary>She hangs there asleep, he steps on something, she wakes up.</summary>
        void FilmDen()
        {
            gloomStuck = true; seaOn = false; float x0 = SX; ShowEcho(GloomMap.Den0 + 650f, GloomMap.DenH + 330f); bool wake = false, cry = false; Hush(); fx.StopMusic(0.8f); glance = glanceLong = 9f; glanceWords = ""; glanceThen = null; for (int i = 0; i < 4; i++) spikeK[i] = System.Array.IndexOf(DenSpikes[0], i) >= 0 ? 1f : 0f;
            film = new Film { time = 5.4f, step = (t, dt) =>
            {
                sf.VX = 0f; SyncSide(dt); GloomPicture(dt); StepNyxFilm(dt, SW(SX - 60f, SH + 125f, -1.2f), 15f); echo = Echo_.Away; echoView.gameObject.SetActive(true); float turn = S(2.0f, 2.7f, t); echoRig?.Play(t < 2.0f ? "Hang" : t < 2.9f ? "Listen" : "Screech", 0.25f); echoView.SetPositionAndRotation(SW(echoX, Mathf.Lerp(echoH + 40f, EchoPerch0, turn), -0.8f), Quaternion.Euler(0f, 90f, 0f)); echoView.localScale = Vector3.one * EchoSize; if (dt > 0f && !wake && t > 1.5f) { wake = true; fx.Play("Ting", 1f); fx.Play("Hiss", 0.7f); } if (dt > 0f && !cry && t > 3.1f) { cry = true; fx.Play("Screech", 1f); shake = 1.1f; Big("Old Echo"); gm.map.solids.Add(gm.gate); fx.Play("Boom", 0.6f); }
                float k = S(0.2f, 1.6f, t) * (1f - S(4.4f, 5.4f, t)); Vector3 a = SW(x0, SH + 80f), b = SW(echoX, EchoPerch0 - 10f), look = Vector3.Lerp(a, b, k); Shot(look + new Vector3(Mathf.Lerp(26f, 21f, k), 1.2f, 0f), look, Mathf.Lerp(26f, 30f, k));
            }, end = () => { denRound = 1; echoHp = DenLife; EchoDo(Echo_.Listen); echoH = EchoPerch0; echoRest = 1.2f; fx.PlayMusic("CaveChase", 0.4f); GloomCamera(0f, true); tip = "Make noise under a hanging stone, then get away!"; tipT = 7f; } }; film.step(0f, 0f);
        }
        const float EchoSize = 0.62f; static float EchoPerch0 => GloomMap.DenH + 350f;
        void StepNyxFilm(float dt, Vector3 at, float yaw) { nyxView.gameObject.SetActive(true); nyxView.position = Vector3.Lerp(nyxView.position, at + Vector3.up * 0.15f * Mathf.Sin(Time.time * 2.2f), 1f - Mathf.Exp(-3f * dt)); nyxView.rotation = Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(0f, yaw, 0f), 1f - Mathf.Exp(-6f * dt)); nyxRig?.Play("Hover", 0.2f); }

        /// <summary>Last hit in slow motion; she covers her ears, grumbles, hangs herself up and turns her back on them. Her grumbling brings down the roof, and they fly.</summary>
        void FilmEchoSulks()
        {
            float ex = echoX, x0 = SX; int say = 0; bool up = false, on = false; denRound = 0; gloomStuck = true; EchoDo(Echo_.Away); Hush(); fx.StopMusic(0.5f); fx.Play("SlowMo", 1f); glance = glanceLong = 20f; glanceWords = ""; glanceThen = null; save.beach |= GloomOut; GameState.Save(); Big("Echo beaten!"); for (int i = 0; i < 4; i++) spikeK[i] = 0f; foreach (var s in gm.singers) if (s.x > 13000f) { s.off = false; s.lit = 30f; s.always = true; }
            film = new Film { time = 13.4f, step = (t, dt) =>
            {
                Time.timeScale = t < 0.7f ? 0.35f : 1f; sf.VX = 0f; denDark = Mathf.MoveTowards(denDark, 0f, dt); echoView.gameObject.SetActive(true); float rise = S(4.0f, 5.6f, t); string clip = t < 0.8f ? "Hit" : t < 1.8f ? "Dizzy" : t < 4.2f ? "CoverEars" : t < 5.4f ? "Hover" : t < 7.0f ? "Hang" : "Sulk"; echoRig?.Play(clip, 0.25f); echoView.SetPositionAndRotation(SW(ex, Mathf.Lerp(GloomMap.DenH + 90f, GloomMap.DenH + 420f, rise), -0.6f), Quaternion.Euler(0f, 90f, 0f)); echoView.localScale = Vector3.one * EchoSize;
                bool run = t > 9.4f; if (!run) { SyncSide(dt); climbPose?.Cheer(t < 3.2f ? S(0.6f, 1.0f, t) * (1f - S(2.6f, 3.2f, t)) : 0f); } GloomPicture(dt); if (!run) StepNyxFilm(dt, SW(x0 - 70f, GloomMap.DenH + 130f, -0.8f), 20f);
                if (dt > 0f && say == 0 && t > 2.2f) { say++; fx.Play("Ghost", 0.6f); } if (dt > 0f && say == 1 && t > 7.2f) { say++; Say("Nyx", "Sorry!"); } if (dt > 0f && t > 8.2f && Mathf.Repeat(t, 0.28f) < dt) { shake = 0.8f; fx.Play("Boom", 0.5f, 0.2f); Vector3 p = SW(x0 + Random.Range(-300f, 300f), GloomMap.DenH + 700f, Random.Range(-1f, 2f)); fx.Burst(p, new Color(0.55f, 0.5f, 0.75f), 22, 5f, 0.6f, 1.6f); Smoke(p, Vector3.down * 4f, 3f, 1.4f); } if (dt > 0f && !up && t > 8.4f) { up = true; Say("Flex", "Is that the roof?"); Say("Nyx", "It WAS the roof. Hop on!"); }
                if (run)
                {
                    // He runs three steps, jumps, and she is there. No cut: they go straight up.
                    float u = Mathf.Clamp01((t - 9.4f) / 1.3f), v = Mathf.Clamp01((t - 10.7f) / 2.7f); Vector3 a = SW(x0, GloomMap.DenH), b = SW(x0 + 200f, GloomMap.DenH), c = SW(x0 + 300f, GloomMap.DenH + 130f); if (u < 1f) { Vector3 p = u < 0.62f ? Vector3.Lerp(a, b, u / 0.62f) : Vector3.Lerp(b, c, (u - 0.62f) / 0.38f) + Vector3.up * 1.6f * Mathf.Sin((u - 0.62f) / 0.38f * Mathf.PI); walk.Position = p; flexView.gameObject.SetActive(true); flexView.SetPositionAndRotation(p, Quaternion.Euler(0f, 6f, 0f)); flexRig?.Play(u < 0.62f ? "Run" : "Jump", 0.12f, 1.6f); nyxView.SetPositionAndRotation(Vector3.Lerp(SW(x0 - 70f, GloomMap.DenH + 130f, -0.8f), c - Vector3.up * 1.0f, S(0f, 1f, u)), Quaternion.Euler(0f, 6f, 0f)); nyxRig?.Play("Fly", 0.1f, 1.5f); }
                    else { if (!on && dt > 0f) { on = true; fx.Play("Flap", 1f); fx.Play("Star", 0.8f); fx.Burst(c, Gold, 50, 6f, 0.4f, 1f); } Vector3 p = Vector3.Lerp(c, SW(x0 + 420f, GloomMap.DenH + 1500f), v * v); PoseRide(p, 6f, Mathf.Lerp(10f, 78f, S(0f, 0.5f, v)), 0f, "Fly", 1.7f); filmFlash = S(0.8f, 1f, v); }
                }
                Vector3 look = t < 3.4f ? Vector3.Lerp(SW((ex + x0) * 0.5f, GloomMap.DenH + 130f), SW(ex, GloomMap.DenH + 130f), 0.5f) : t < 8.2f ? SW(ex, GloomMap.DenH + Mathf.Lerp(130f, 400f, S(4f, 5.4f, t))) : (run ? (t > 10.7f ? nyxView.position : walk.Position + Vector3.up * 2f) : SW(x0, GloomMap.DenH + 110f)); splitLook = t < 0.05f ? look : Vector3.Lerp(splitLook, look, 1f - Mathf.Exp(-6f * dt)); Shot(splitLook + new Vector3(24f, 1.5f, 0f), splitLook, cam.aspect < 1f ? 30f : 27f);
            }, end = () => { Time.timeScale = 1f; climbPose?.Cheer(0f); filmFlash = 0f; StartShaft(false); } }; film.step(0f, 0f);
        }
        Vector3 splitLook;

        // ---------------------------------------------------------------- how she looks right now

        void PoseEcho(float dt)
        {
            if (echoView == null) return; if (film != null) { if (echoShade != null) echoShade.enabled = false; echoEyes.enabled = false; return; } bool on = echo != Echo_.Away; echoView.gameObject.SetActive(on); echoShade ??= DarkSpot(); echoShade.enabled = on && (echo == Echo_.Warn || echo == Echo_.Go && Mathf.Abs(echoX - echoAt) < 260f); echoEyes.enabled = false; if (!on) return; echoView.localScale = Vector3.one * (Den ? EchoSize : 0.52f); float yaw = 90f; if (echo == Echo_.Go) yaw = echoAt > echoX ? 40f : 140f; echoView.position = SW(echoX, echoH, echo == Echo_.Dizzy ? -0.2f : -0.9f); echoView.rotation = Quaternion.Slerp(echoView.rotation, Quaternion.Euler(0f, yaw, echoHurt > 0f ? 5f * Mathf.Sin(echoT * 60f) : 0f), 1f - Mathf.Exp(-7f * dt)); echoMat.SetFloat("_Flash", echoHurt > 0f ? 0.45f : 0f);
            if (echoRig?.Anim != null && echoRig.Anim["Strike"] != null)
            {
                float len = echoRig.Anim["Strike"].length; switch (echo) { case Echo_.Listen: echoRig.Play("Listen", 0.3f, 1.1f); break; case Echo_.Go: echoRig.Play("Fly", 0.15f, 1.6f); break; case Echo_.Warn: if (echoT <= dt * 1.5f) echoRig.Restart("Strike"); echoRig.Play("Strike", 0.1f, len * 24f / 46f / Mathf.Max(0.2f, echoLong)); break; case Echo_.Strike: echoRig.Play("Strike", 0.1f, 1.8f); break; case Echo_.Stay: echoRig.Play("Hover", 0.35f); break; case Echo_.Dizzy: echoRig.Play("Dizzy", 0.2f); break; default: echoRig.Play("Hover", 0.3f, 1.2f); break; }
            }
            if (echoShade.enabled) { float k = echo == Echo_.Warn ? 0.6f + 0.4f * Mathf.Clamp01(echoT / Mathf.Max(0.1f, echoLong)) : 0.4f; echoShade.transform.SetPositionAndRotation(SW(echoAt, echoLand + 5f, 0.3f), Quaternion.Euler(90f, 0f, 0f)); echoShade.transform.localScale = new Vector3(3.2f, 7.4f, 1f) * k; echoShade.sharedMaterial.color = new Color(0.02f, 0f, 0.05f, 0.75f * k); }
            if (denDark > 0.05f || !Den && echo == Echo_.Listen) { echoEyes.enabled = true; echoEyes.transform.SetPositionAndRotation(echoView.position + new Vector3(1.6f, 0.7f, 0f), ToEye); echoEyes.transform.localScale = new Vector3(4.6f, 2f, 1f); LevelFx.SetGlow(echoEyes, new Color(0.75f, 0.85f, 1f) * (0.25f + 0.4f * denDark)); }
        }
        Renderer DarkSpot() { var r = fx.Glow(gloomRoot, Color.black, 1f); r.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = SoftDisc(), renderQueue = 3040 }; return r; }
    }
}
