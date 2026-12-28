using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 1's four short films (3 to 8 seconds): through the door, the leap, the log starts to break, out into the sunlight. They use the same Flex and Nyx as
    /// the game, with whatever they wear. The player starts each one; taps don't end them (P was still hitting FIRE and never saw the one after the Queen).
    /// </summary>
    public partial class RealmLevel
    {
        class Film { public float t, time; public bool fast; public System.Action<float, float> step; public System.Action end; } Film film; const int SeenFilm = 64;
        /// <summary>number: 0 to 3; seen before and the first one shows them changing, then hurries over the valley.</summary>
        void Roll(int number, float time, System.Action<float, float> step, System.Action end) { bool seen = (save.trail & SeenFilm << number) != 0; save.trail |= SeenFilm << number; film = new Film { time = time, step = step, end = end, fast = seen && number == 0 }; glance = glanceLong = time + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); foreach (var b in beasts.ToArray()) Forget(b); step(film.t, 0f); }
        /// <summary>Called instead of the usual glance while a film runs.</summary>
        void StepFilm(float dt)
        {
            var f = film; f.t += dt * (f.fast && f.t > 2.2f ? 2.4f : 1f); glance = 1f; float z = cam.transform.position.z - TrailRoute.O.z; if (!sideOn && place == Place.Trail) TrailLight(z < 338f || z > 958f ? 0f : z < 374f ? Mathf.SmoothStep(0f, 1f, (z - 338f) / 36f) : z > 930f ? 1f - Mathf.SmoothStep(0f, 1f, (z - 930f) / 28f) : 1f); bool skip = trailAuto && f.t > 1.5f && autoSkips; if (f.t < f.time && !skip) { f.step(f.t, dt); if (film == f) return; }
            f.step(f.time, 0f); glance = 0f; if (film == f) film = null; cam.fieldOfView = Fov; f.end(); if (gloomOn) { GloomCamera(0f, true); return; } if (sideOn) { SideCamera(0f, true); return; } if (mode == Mode.Walk) camPos = WalkCameraWant();
        }
        void Shot(Vector3 eye, Vector3 look, float fov) { cam.transform.SetPositionAndRotation(eye + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * 0.14f * shake : Vector3.zero), Quaternion.LookRotation(look - eye)); if (shake > 0f) shake -= Time.deltaTime; cam.fieldOfView = fov + (cam.aspect < 1f ? 14f : 0f); camPos = eye; }
        static float S(float a, float b, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, t));
        /// <summary>Flex sits on Nyx, at this place, looking this way.</summary>
        void PoseRide(Vector3 at, float yaw, float pitch, float bank, string clip, float speed = 1f) { flexView.gameObject.SetActive(false); rider?.SetVisible(true); nyxView.SetPositionAndRotation(at, Quaternion.Euler(-pitch, yaw, bank)); nyxRig?.Play(clip, 0.2f, speed); rider?.Play("Ride", 0.15f); }

        /// <summary>1. The doors close behind them and the valley opens up, with the log far away at the end of it.</summary>
        void FilmValley()
        {
            inIn.open = 1f; Vector3 a = TRP(new Vector3(0f, 26f, -3.4f)), b = TRP(new Vector3(0f, 26f, 2f)); Roll(0, 7.4f, (t, dt) =>
            {
                float u = Mathf.Clamp01(t / 2f); walk.Position = Vector3.Lerp(a, b, u); bodyYaw = 0f; SyncFlex(); if (t > 0.95f) ChangeInto(TrailLook); flexRig?.SetVisible(true); flexRig?.Play(u < 1f ? "Walk" : "Idle", 0.2f, 1.2f); nyxView.SetPositionAndRotation(walk.Position + new Vector3(2.1f, 2.3f + 0.12f * Mathf.Sin(t * 2.1f), 0.2f), Quaternion.identity); nyxRig?.Play("Hover", 0.2f); if (dt > 0f) StepDoors(inIn, dt, t < 1.4f ? 0f : 99f); inIn.ajar = 0f;
                float k = S(2.3f, 6.7f, t); Shot(TRP(Vector3.Lerp(new Vector3(-2.6f, 27.6f, 7.5f), new Vector3(-1f, 48f, 3f), k)), TRP(Vector3.Lerp(new Vector3(0.6f, 27.4f, 0f), new Vector3(0f, 25f, 200f), S(2.2f, 4.4f, t))), Mathf.Lerp(46f, 38f, k)); if (dt > 0f && Mathf.Repeat(t, 0.1f) < dt) fx.Mote(TRP(new Vector3(Random.Range(-12f, 12f), Random.Range(22f, 34f), Random.Range(8f, 40f))), new Vector3(0.6f, -0.2f, 0f), new Color(1f, 0.95f, 0.6f), 0.35f, 3f);
            }, () => { Big("Mossy Trail"); fx.Play("LevelStart", 0.6f); StandAt(b, 0f); });
        }

        /// <summary>2. The leap: he jumps, everything goes slow, and she is there.</summary>
        void FilmLeap()
        {
            Vector3 a = walk.Position, top = TRP(new Vector3(0f, 27.5f, 308f)), low = TRP(new Vector3(0f, 17f, 318f)), c = TRP(new Vector3(0f, 20f, 332f)); fx.Play("SlowMo", 0.9f); fx.Play("Flap", 0.8f); bool caught = false; walk.VY = 0f; DropLoad(); Roll(1, 6.2f, (t, dt) =>
            {
                float s = t < 0.5f ? t * 1.1f : t < 2.9f ? 0.55f + (t - 0.5f) * 0.36f : 1.414f + (t - 2.9f) * 1.0f; float u = Mathf.Clamp01(s / 1.95f); Vector3 p = (1f - u) * (1f - u) * a + 2f * u * (1f - u) * (top + Vector3.up * 5f) + u * u * low; bool her = u >= 1f; float after = Mathf.Max(0f, t - 3.44f);
                if (!her) { walk.Position = p; bodyYaw = 0f; flexView.gameObject.SetActive(true); rider?.SetVisible(false); flexView.SetPositionAndRotation(p, Quaternion.Euler(14f * u, 0f, 6f * Mathf.Sin(t * 2f))); flexRig?.SetVisible(true); flexRig?.Play(u < 0.45f ? "Glide" : "Fall", 0.35f); Vector3 n = Vector3.Lerp(TRP(new Vector3(9f, 8f, 286f)), low - Vector3.up * 1.1f, S(0.25f, 1f, u)); nyxView.SetPositionAndRotation(n, Quaternion.LookRotation(low + Vector3.forward * 6f - n + Vector3.up * 2f)); nyxRig?.Play("Fly", 0.2f, 1.5f); }
                else { if (!caught && dt > 0f) { caught = true; fx.Play("Flap", 1f); fx.Play("Star", 0.9f); fx.Burst(low, Gold, 60, 6f, 0.4f, 1f); nyxRig?.Face("Happy", 2f); } float k = Mathf.Clamp01(after / 2.7f); PoseRide(Vector3.Lerp(low, c, k) + Vector3.down * 2.4f * Mathf.Sin(k * Mathf.PI), 0f, Mathf.Lerp(-16f, 16f, k), 14f * Mathf.Sin(k * Mathf.PI), "Fly", 1.5f); }
                Vector3 see = her ? nyxView.position : p + Vector3.up * 0.9f; if (t < 3.3f) Shot(TRP(Vector3.Lerp(new Vector3(-9f, 24f, 312f), new Vector3(-7f, 20f, 322f), S(0f, 3.3f, t))), see, 48f); else Shot(Vector3.Lerp(TRP(new Vector3(-7f, 20f, 322f)), c - Vector3.forward * 8f + Vector3.up * 3f, S(4f, 6.2f, t)), see + Vector3.forward * 5f * S(4.4f, 6.2f, t), Mathf.Lerp(48f, Fov - (cam.aspect < 1f ? 14f : 0f), S(4.4f, 6.2f, t)));
            }, () =>
            {
                fx.PlayMusic("HollowRun", 1f); save.trail |= TrailSaved; GameState.Save(); FlyAt(c, 0f); sim.Pitch = 8f; Save_(0f, 20f, 326f, true); hearts = maxHearts; Calm(false); Big("Hollow Tree Run"); Say("Flex", "You were cutting it close."); Say("Nyx", "I was enjoying the view.");
            });
        }

        /// <summary>The squeeze: he pushes through a crack too narrow for Nyx, the view swings round to his side, dark bark slides past, and he runs on.</summary>
        void FilmSqueeze()
        {
            const float Cut = 5.0f, Late = Cut - 1.75f; Vector3 a = walk.Position, crackAt = TRP(new Vector3(0f, 4.8f, 551f)), c = TRP(new Vector3(0f, 4.8f, 560f)); DropLoad(); fx.Play("Crack", 0.6f); bool in_ = false, hit = false, pop = false; var gap = SqueezeGap(crackAt); film3 = 0f; Vector3 nyxWas = nyxView.position, wait = crackAt + new Vector3(-1.7f, 2.0f, -6.5f), stuck = crackAt + new Vector3(0f, 1.55f, -0.9f); Roll(2, 6.6f, (t, dt) =>
            {
                if (t < Cut)
                {
                    // He slips through. She tries: head in, shoulders stuck, she pushes and wriggles, pops out again, shakes her head and flies up over the tree.
                    float u = Mathf.Clamp01(t / 1.0f); walk.Position = u < 1f ? Vector3.Lerp(a, crackAt, u) : Vector3.Lerp(crackAt + Vector3.right * 0.35f * S(1f, 1.3f, t), c + Vector3.right * 0.35f, (t - 1.0f) / 0.9f); bodyYaw = 0f; SyncFlex(); gap.SetActive(t > 1.15f); flexRig?.SetVisible(t < 1.9f); flexRig?.Play("Run", 0.12f, 1.5f);
                    float push = S(1.55f, 2.0f, t), back = S(3.25f, 3.5f, t), up = S(4.3f, 5.0f, t); Vector3 n = Vector3.Lerp(Vector3.Lerp(nyxWas, wait, S(0f, 0.9f, t)), stuck, push); float strain = push * (1f - back) * (t > 2f ? 1f : 0f); n += new Vector3(0.07f * Mathf.Sin(t * 41f), 0.05f * Mathf.Sin(t * 33f), 0.22f * Mathf.Max(0f, Mathf.Sin(t * 9f))) * strain; n = Vector3.Lerp(n, wait + new Vector3(1.3f, -0.1f, 0.6f), back) + new Vector3(0f, 1.2f * up, -16f * up * up); float no = t > 3.65f && t < 4.35f ? 24f * Mathf.Sin((t - 3.65f) * 18f) : 0f;
                    nyxView.SetPositionAndRotation(n, Quaternion.Euler(8f * push * (1f - back) - 8f * up, 6f * Mathf.Sin(t * 17f) * strain + no + 180f * S(4.2f, 4.6f, t), 15f * Mathf.Sin(t * 13f) * strain)); nyxRig?.Play(strain > 0f ? "Fly" : "Hover", 0.12f, strain > 0f ? 2.2f : 1.1f); if (dt > 0f && t > 2f && !hit) { hit = true; fx.Play("Boom", 0.5f, 0.1f); fx.Play("Crack", 0.7f); shake = 0.45f; nyxRig?.Face("Shout", 0.8f); fx.Burst(stuck + Vector3.forward * 1.2f, new Color(0.7f, 0.5f, 0.3f), 24, 4f, 0.3f, 0.7f); } if (dt > 0f && t > 3.25f && !pop) { pop = true; fx.Play("Pop", 0.9f); nyxRig?.Face("Sad", 1.0f); fx.Burst(stuck + Vector3.forward, new Color(0.7f, 0.5f, 0.3f), 14, 3f, 0.25f, 0.6f); } if (dt > 0f && strain > 0f && Mathf.Repeat(t, 0.16f) < dt) { fx.Play("Crack", 0.3f, 0.3f); fx.Burst(stuck + new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(-0.6f, 1f), 1f), new Color(0.7f, 0.5f, 0.3f), 5, 2.4f, 0.2f, 0.5f); }
                    if (t < 1.15f) { float k = S(0.1f, 1.15f, t); Vector3 look = walk.Position + Vector3.up * 1.4f; Shot(look + new Vector3(0.7f * k, 1.4f - 0.5f * k, -6.2f + 1.2f * k), look + Vector3.forward * 2f, Fov); } else { float k = S(1.8f, 3.2f, t); Shot(crackAt + new Vector3(-0.35f, 1.55f, Mathf.Lerp(6.2f, 5.0f, k)), crackAt + new Vector3(0.05f, 1.45f, -2f), 44f); } if (dt > 0f && t < 1.9f && Mathf.Repeat(t, 0.1f) < dt) fx.Burst(walk.Position + new Vector3(0f, Random.Range(0f, 2f), 0f), new Color(0.7f, 0.5f, 0.3f), 4, 2f, 0.2f, 0.5f);
                }
                else { if (!in_) { in_ = true; gap.SetActive(false); flexRig?.SetVisible(true); EnterSide(1, 40f, 0f); } film3 = t - Late; float u = Mathf.Clamp01((t - Cut) / 1.6f); sf.X = Mathf.Lerp(40f, 260f, u); sf.VX = 160f; sf.SafeX = sf.X; SyncSide(dt); flexRig?.Play("Run", 0.12f, 1.7f); SideCamera(dt, dt <= 0f); float z = 1f - S(Cut, Cut + 1.45f, t); cam.fieldOfView = SideFov * (1f - 0.30f * z); SideLight(); SideLook(dt); }
                film3 = t - Late;
            }, () => { gap.SetActive(false); flexRig?.SetVisible(true); if (!in_) EnterSide(1, 260f, 0f); film3 = -1f; sideAcc = 0f; cam.fieldOfView = SideFov; save.trail |= SideBit; point = new Point_ { at = SW(260f, 0f), side = 1 }; GameState.Save(); Big("Inside the Hollow Tree"); });
        }
        GameObject squeezeGap;
        /// <summary>The crack, seen from inside: old wood left and right, and just room enough for one frog.</summary>
        GameObject SqueezeGap(Vector3 at)
        {
            if (squeezeGap != null) return squeezeGap; var w = new Wood_(77); for (int s = -1; s < 2; s += 2) for (int j = 0; j < 6; j++) { float y = -0.3f + j * 1.0f, e = 0.62f + 0.16f * Mathf.Sin(j * 2.3f + s) + (j > 3 ? -0.28f * (j - 3) : 0f), a = s < 0 ? -5f : e, b = s < 0 ? -e : 5f; w.Block(a, b, y, y + 1.05f, -0.5f, 0.35f + 0.15f * Mathf.Sin(j * 1.7f + s * 2f), 2); } w.Block(-5f, 5f, 5.6f, 9f, -0.5f, 0.5f, 2);
            var t = Piece("Squeeze", w.s.Bake("Squeeze"), still); t.SetParent(trailRoot.transform, false); t.SetPositionAndRotation(at + Vector3.forward * 0.2f, Quaternion.Euler(0f, -90f, 0f)); return squeezeGap = t.gameObject;
        }
        float film3 = -1f;
        /// <summary>The dark bark that slides past between the two views.</summary>
        void SqueezeHud(float w, float h) { if (film != null) LookFlash(w, h); if (film != null && filmWordT > 0f) { big.fontSize = 34; Label(new Rect(0f, h * 0.16f, w, 50f), filmWord, big, new Color(1f, 0.93f, 0.6f), Mathf.Clamp01(filmWordT * 2f) * Mathf.Clamp01((2.2f - filmWordT) * 6f)); } if (film != null && filmFlash > 0f) { GUI.color = new Color(1f, 0.95f, 0.80f, filmFlash * (save.softFlash ? 0.7f : 0.95f)); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; } if (film3 < 1.35f || film3 > 2.2f || film == null) return; float u = (film3 - 1.35f) / 0.85f, x = Mathf.Lerp(w * 1.05f, -w * 2.1f, u); GUI.color = new Color(0.075f, 0.043f, 0.03f, 1f); GUI.DrawTexture(new Rect(x, 0f, w * 2f, h), Texture2D.whiteTexture); for (int i = 0; i < 16; i++) { GUI.color = new Color(0.13f, 0.08f, 0.05f, 1f); GUI.DrawTexture(new Rect(x + w * 2f * (i + 0.3f) / 16f, 0f, w * (0.02f + 0.02f * (i % 3)), h), Texture2D.whiteTexture); } GUI.color = Color.white; }

        /// <summary>After the last hit: slow motion, his fist goes up, the Queen bites through her own wall and is gone, the tree breaks, Nyx smashes in, he runs, jumps, and out they go. It ends right behind them.</summary>
        void FilmBreakout()
        {
            const float H = TrailSideMap.TopH, Out = 7.6f; float q0 = queenX, x1 = SX, y0 = SH, xs = Mathf.Clamp(x1, 14610f, 14690f), was = Time.timeScale; HashOff(); CloseBossLights(); fx.StopMusic(0.15f); sf.Climb = null; sf.SwingOn = null; chat = null; bool slow = false, won = false, bit = false, burst = false, got = false, out_ = false; int fell = 0; Vector3 c = TRP(new Vector3(0f, 11f, 734f)); if (biteA == null) BuildBite(); biteA.SetActive(false); biteB.SetActive(false); float swing_ = 0f; Hush();
            Roll(4, 8.8f, (t, dt) =>
            {
                if (dt > 0f && !slow) { slow = true; Time.timeScale = was * 0.3f; } if (t > 0.45f && slow && !won) { won = true; Time.timeScale = was; fx.Play("LevelClear", 1f); filmWord = "Queen beaten!"; filmWordT = 2.2f; for (int i = 0; i < 3; i++) fx.Burst(SW(q0, H + 60f + 40f * i, 0.6f), i == 1 ? new Color(0.85f, 0.75f, 1f) : Gold, 40, 7f, 0.4f, 1.3f); Moths(20, SW(q0, H + 80f)); } if (filmWordT > 0f) filmWordT -= dt;
                climbPose?.Cheer(t > 0.5f && t < 1.75f ? 1f : 0f); if (dt > 0f && t > 0.5f && t < 1.6f) for (int i = 0; i < 2; i++) fx.Mote(SW(q0 + Random.Range(-60f, 60f), H + Random.Range(20f, 160f), Random.Range(-1f, 1.5f)), new Vector3(Random.Range(-1f, 1f), Random.Range(1.5f, 4f), Random.Range(-2f, 2f)), new Color(0.88f, 0.8f, 1f), 0.45f, 1.4f);
                if (t < Out)
                {
                    // The Queen wakes up, runs into her own wall and through it.
                    queenX = t < 2.5f ? Mathf.Lerp(q0, 15120f, S(1.7f, 2.5f, t)) : Mathf.Lerp(15120f, 15480f, S(3.05f, 3.75f, t)); queenFace = t < 1.6f ? queenFace : 1f; if (t > 1.7f && t < 2.5f || t > 3.05f && t < 3.75f) queenWalk += dt * 22f; queenSoft = t < 1.6f ? 1.25f : 0f; queenOpen = t > 2.45f && t < 3.1f ? 46f * Mathf.Abs(Mathf.Sin((t - 2.45f) * 10f)) : 6f; if (t > 3.8f) HideQueen(); if (dt > 0f && t > 2.45f && t < 3.05f && Mathf.Repeat(t, 0.13f) < dt) { fx.Play("Crack", 0.8f, 0.2f); fx.Burst(SW(15205f, H + Random.Range(30f, 150f), 1.4f), new Color(0.8f, 0.55f, 0.3f), 12, 5f, 0.4f, 0.8f); }
                    if (!bit && t > 3.05f && dt > 0f) { bit = true; biteA.SetActive(true); biteB.SetActive(true); fx.Play("Shatter", 0.9f); fx.Play("Boom", 0.8f); shake = 0.9f; fx.Burst(SW(15260f, H + 110f, 2f), DayIn, 60, 8f, 0.5f, 1f); fx.Burst(SW(15230f, H + 110f, 2f), new Color(0.8f, 0.55f, 0.3f), 40, 7f, 0.6f, 1.1f); if (sm.map.solids.Remove(sm.arena[7])) Crumble_(sm.arena[7]); }
                    if (dt > 0f && t > 3.2f) { shake = Mathf.Max(shake, 0.4f); if (Mathf.Repeat(t, 0.11f) < dt) { Vector3 p = SW(Random.Range(14350f, 15150f), H + Random.Range(200f, 430f), 1f); fx.Burst(p, new Color(0.85f, 0.6f, 0.35f), 12, 5f, 0.5f, 0.9f); Smoke(p, Vector3.down * 3f, 2.6f, 1.2f); } if (Mathf.Repeat(t, 0.7f) < dt) fx.Play("Crack", 0.9f, 0.2f); if (Mathf.Repeat(t, 1.3f) < dt) fx.Play("Boom", 0.6f, 0.2f); }
                    // Flex: a fist, then he sees it all, then he runs, and the floor goes behind him.
                    float run = Mathf.Clamp01((t - 5.0f) / 1.1f), jump = Mathf.Clamp01((t - 6.1f) / 0.65f), back = S(1.75f, 2.5f, t); if (jump < 1f) { sf.X = t < 5f ? Mathf.Lerp(x1, xs, back) : run < 1f ? Mathf.Lerp(xs, 14892f, run) : Mathf.Lerp(14892f, 15035f, jump); sf.Y = -(run < 1f ? Mathf.Lerp(y0, H, S(0f, 0.25f, t)) : H + 250f * jump * (1f - jump) - 6f * jump); sf.OnGround = t > 0.25f && run < 1f; sf.VX = t > 5f && run < 1f ? 260f : t > 1.8f && t < 2.45f && Mathf.Abs(x1 - xs) > 25f ? 210f * Mathf.Sign(xs - x1) : 0f; sf.VY = jump > 0f ? -500f + 1000f * jump : 0f; sf.Face = t > 1.8f && t < 2.45f && x1 > xs + 25f ? -1 : 1; if (t > 0.6f && t < 1.3f) sf.Y -= 34f * Mathf.Sin((t - 0.6f) / 0.7f * Mathf.PI); SyncSide(dt); if (t > 0.35f && t < 1.8f) flexView.rotation = Quaternion.Euler(0f, 78f * S(0.35f, 0.6f, t) * (1f - S(1.55f, 1.8f, t)), 0f); }
                    int gone = t > 5.55f ? t > 5.95f ? t > 6.35f ? 3 : 2 : 1 : 0; while (dt > 0f && fell < gone) { var s = sm.arena[3 + fell++]; if (sm.map.solids.Remove(s)) Crumble_(s); }
                    // Nyx: in through the hole, turns round, he lands on her, she dips and pulls up.
                    Vector3 n; if (t < 3.85f) nyxView.position = SideO + Vector3.down * 200f;
                    else if (jump < 1f)
                    {
                        if (!burst && dt > 0f) { burst = true; fx.Play("Boom", 1f); fx.Play("Shatter", 1f); fx.Play("Flap", 1f); shake = 1.3f; Vector3 p = SW(15215f, H + 130f, 1.6f); fx.Burst(p, DayIn, 90, 10f, 0.6f, 1.2f); fx.Burst(p, new Color(0.85f, 0.6f, 0.35f), 50, 9f, 0.6f, 1.2f); nyxRig?.Face("Shout", 1.6f); }
                        float come = S(3.85f, 4.55f, t), turn = S(5.5f, 6.4f, t), low = S(5.6f, 6.75f, t); n = Vector3.Lerp(SW(15400f, H + 150f), SW(14965f, H + 172f, 0.6f), come); n = Vector3.Lerp(n, SW(15035f, H - 40f), low) + Vector3.up * 0.12f * Mathf.Sin(t * 5f); nyxView.localScale = Vector3.one; nyxView.gameObject.SetActive(true); nyxView.SetPositionAndRotation(n, Quaternion.Euler(10f * (1f - come), 180f - 180f * turn, 0f)); nyxRig?.Play(come < 1f ? "Fly" : "Hover", 0.15f, 1.7f); if (dt > 0f && t > 4.5f && t - dt <= 4.5f) { Say("Nyx", "Flex! Come on!"); }
                    }
                    else { if (!got) { got = true; fx.Play("Flap", 1f); fx.Play("Star", 0.8f); fx.Burst(SW(15035f, H - 20f), Gold, 40, 5f, 0.4f, 0.8f); nyxRig?.Face("Happy", 1.5f); } float u = Mathf.Clamp01((t - 6.75f) / 0.85f); Vector3 p0 = SW(15035f, H - 40f), p1 = SW(15110f, H - 200f), p2 = SW(15230f, H + 135f); n = (1f - u) * (1f - u) * p0 + 2f * u * (1f - u) * p1 + u * u * p2; Vector3 d = (1f - u) * (p1 - p0) + u * (p2 - p1); PoseRide(n, 0f, Mathf.Clamp(Mathf.Atan2(d.y, d.z) * Mathf.Rad2Deg, -30f, 40f) * (1f - 0.7f * S(0.8f, 1f, u)), 0f, "Fly", 1.9f); }
                    // The camera: from the side, and at the end round behind them.
                    float hx = t < 1.8f ? Mathf.Lerp(x1, (x1 + q0) * 0.5f, 0.2f) : t < 4.0f ? Mathf.Lerp(Mathf.Lerp(x1, (x1 + q0) * 0.5f, 0.2f), 15075f, S(1.8f, 2.5f, t)) : Mathf.Lerp(15075f, Mathf.Lerp((xs + 14985f) * 0.5f, 15010f, S(5.3f, 6.7f, t)), S(4.35f, 5.0f, t)), far_ = t < 1.8f ? 0.5f : Mathf.Lerp(0.5f, 1.06f, S(1.8f, 2.5f, t)), up_ = Mathf.Lerp(70f, 105f, S(1.8f, 2.4f, t)); swing_ = S(6.72f, 7.5f, t); Vector3 look = SW(hx, H + up_), eye; if (swing_ > 0f) { look = Vector3.Lerp(look, nyxView.position + new Vector3(0f, 0.6f, 6f), swing_); float ang = swing_ * Mathf.PI * 0.5f, dist = Mathf.Lerp(SideFar, 8.9f, swing_); eye = Vector3.Lerp(SW(hx, H + up_), nyxView.position, swing_) + new Vector3(Mathf.Cos(ang) * dist, Mathf.Lerp(2.4f, 3.1f, swing_), -Mathf.Sin(ang) * dist); } else eye = look + new Vector3(SideFar * far_, 2.4f * far_, 0f);
                    if (shake > 0f) { eye += new Vector3(0f, Mathf.Sin(Time.time * 53f), Mathf.Sin(Time.time * 61f)) * 0.14f * shake; shake -= dt; } cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); camPos = eye; cam.fieldOfView = Mathf.Lerp(cam.aspect < 1f ? 48f : 27f, Fov, swing_); SideLight(); SideLook(dt); filmFlash = Mathf.Clamp01((t - 7.36f) / 0.22f); return;
                }
                // Out through the hole and into the breaking log, still right behind them.
                if (!out_) { out_ = true; Time.timeScale = was; LeaveSide(); queen = Queen_.Gone; nyxView.localScale = Vector3.one; TrailLight(1f); fx.PlayMusic("HollowEscape", 0.3f); } { float u = (t - Out) / (8.8f - Out); Vector3 n = Vector3.Lerp(c - Vector3.forward * 13f, c, u); sim.Reset(n, 0f); walk.Position = n; PoseRide(n, 0f, 6f * (1f - u), 0f, "Fly", 1.6f); Vector3 eye = n + new Vector3(0f, 3.0f, -8.4f); eye.z = Mathf.Max(eye.z, TrailRoute.O.z + 717.5f); Vector3 look = n + new Vector3(0f, 0.6f, 6f); cam.transform.SetPositionAndRotation(eye + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * 0.1f * shake : Vector3.zero), Quaternion.LookRotation(look - eye)); camPos = eye; cam.fieldOfView = Fov; filmFlash = 1f - Mathf.Clamp01((t - Out) / 0.4f); }
            }, () => { Vector3 eye = camPos; Time.timeScale = was; climbPose?.Cheer(0f); filmFlash = filmWordT = 0f; if (!out_) { LeaveSide(); queen = Queen_.Gone; TrailLight(1f); fx.PlayMusic("HollowEscape", 0.3f); } point = new Point_ { at = c, yaw = 0f, fly = true }; checkpoint = c; FlyAt(c, 0f); if (out_) camPos = eye; Calm(true); });
        }
        float filmFlash, filmWordT; string filmWord = ""; GameObject biteA, biteB;
        /// <summary>The hole she bites into her wall: once seen from the side, once from where he stands.</summary>
        void BuildBite()
        {
            const float H = TrailSideMap.TopH; biteA = Bite(SW(15285f, H + 118f, 1.95f), Vector3.right, 1.9f, 3.3f); biteB = Bite(SW(15196f, H + 128f, -0.6f), Vector3.back, 2.1f, 3.4f);
            GameObject Bite(Vector3 at, Vector3 see, float wide, float high)
            {
                var w = new Wood_(500 + (int)see.x); const int N = 18; Vector3 side = Vector3.Cross(Vector3.up, see); Vector3 On(int i, float r, float d) { i %= N; float a = i * Mathf.PI * 2f / N, q = r * (1f + 0.13f * Mathf.Sin(i * 2.6f) + 0.07f * Mathf.Sin(i * 5.3f)); return side * (Mathf.Cos(a) * wide * q) + Vector3.up * (Mathf.Sin(a) * high * q) + see * d; }
                for (int i = 0; i < N; i++) w.Quad(On(i, 1.5f, -0.1f), On(i + 1, 1.5f, -0.1f), On(i + 1, 0.98f, 0.45f), On(i, 0.98f, 0.45f), see, () => i % 3 == 0 ? cRing : w.R() < 0.5f ? cRing2 : cIn, 2f); var t = Piece("Bite", w.s.Bake("Bite"), still); t.SetParent(sideRoot, false); t.position = at; var g = fx.Glow(t, Color.black, 1f); var dot = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float e = Mathf.Clamp01((31f - Mathf.Sqrt((x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f))) * 0.7f); dot.SetPixel(x, y, new Color(e, e, e, e)); } dot.Apply(); g.sharedMaterial.mainTexture = dot; if (g.sharedMaterial.HasProperty("_BaseMap")) g.sharedMaterial.SetTexture("_BaseMap", dot); g.transform.SetPositionAndRotation(at + see * 0.05f, Quaternion.LookRotation(-see)); g.transform.localScale = new Vector3(wide * 2.45f, high * 2.45f, 1f); LevelFx.SetGlow(g, new Color(1f, 0.90f, 0.66f) * 0.95f); return t.gameObject;
            }
        }
        /// <summary>From his feet onto her back: a few seconds in which nothing happens, and the buttons come up slowly.</summary>
        float calmT; bool calmLog; const float CalmLong = 2.5f;
        void Calm(bool log) { calmT = CalmLong; calmLog = log; safeT = Mathf.Max(safeT, CalmLong + 0.5f); }
        void StepCalm(float dt) { if (calmT <= 0f) return; calmT -= dt; if (calmT > 0f || !calmLog) return; calmLog = false; StartCrack(); Big("Get out!"); tip = "BOOST! The log is closing behind you"; tipT = 4f; shake = 0.8f; fx.Play("Boom", 0.9f); fx.Play("Crack", 1f); }
        void HashOff() { foreach (var f in sideFoes.ToArray()) if (beasts.Contains(f.b)) Forget(f.b); sideFoes.Clear(); }

        /// <summary>4. The log splits, they burst out into the sun, and land in the clearing.</summary>
        void FilmSunlight()
        {
            Vector3 a = sim.Position, b = TRP(new Vector3(0f, 13f, 966f)), c = TRP(new Vector3(4f, 21f, 990f)), land_ = TRP(TrailRoute.OnWay(984f)); crack = -1f; fx.Play("Boom", 1f); shake = 1.4f; bool out_ = false; Roll(3, 7.6f, (t, dt) =>
            {
                SplitLog(S(0.2f, 2.6f, t)); if (dt > 0f && t < 3f && Mathf.Repeat(t, 0.08f) < dt) { fx.Burst(TRP(new Vector3(Random.Range(-14f, 14f), Random.Range(-4f, 34f), Random.Range(930f, 962f))), new Color(0.9f, 0.7f, 0.4f), 16, 9f, 0.8f, 1.2f); if (Mathf.Repeat(t, 0.4f) < dt) { fx.Play("Crack", 0.9f, 0.2f); Smoke(TRP(new Vector3(Random.Range(-10f, 10f), 2f, 962f)), new Vector3(0f, 3f, 8f), 7f, 2f); } }
                Vector3 p; float yaw = 0f, pitch, bank = 0f; if (t < 1.8f) { p = Vector3.Lerp(a, b, t / 1.8f); pitch = 4f; } else if (t < 4.6f) { if (!out_ && dt > 0f) { out_ = true; fx.Play("LevelClear", 1f); fx.Burst(b, DayIn, 90, 10f, 0.6f, 1.4f); nyxRig?.Face("Happy", 3f); } float u = (t - 1.8f) / 2.8f; p = Vector3.Lerp(b, c, u) + Vector3.up * 5f * Mathf.Sin(u * Mathf.PI); pitch = 20f - 46f * u; bank = 18f * Mathf.Sin(u * Mathf.PI * 2f); } else { float u = S(4.6f, 6.6f, t); Vector3 park = land_ + Vector3.up * tuning.nyxParkHover; p = Vector3.Lerp(c, park, u); pitch = -26f * (1f - u); yaw = 180f * S(5.2f, 6.6f, t) * 0f; }
                PoseRide(p, yaw, pitch, bank, t < 4.6f ? "Fly" : t < 6.4f ? "Glide" : "Hover", 1.5f); Vector3 wide = TRP(new Vector3(-8f, 8f, 1000f)), near = p + new Vector3(-4.6f, 1.2f, 9.5f), eye = Vector3.Lerp(wide, near, S(1.5f, 3f, t)); if (t < 4.6f) Shot(eye, Vector3.Lerp(TRP(new Vector3(0f, 14f, 962f)), p + Vector3.up * 0.6f, S(0.8f, 1.8f, t)), 46f); else Shot(Vector3.Lerp(c + new Vector3(-4.6f, 1.2f, 9.5f), land_ + new Vector3(-1f, 4f, -8f), S(4.6f, 7.4f, t)), Vector3.Lerp(p, land_ + Vector3.up * 1.3f, S(5.6f, 7f, t)), 50f);
            }, () => { SplitLog(1f); route.flying = false; Vector3 at = land_ + Vector3.right * 0.6f; StandAt(at, 0f); point = new Point_ { at = at, yaw = 0f }; checkpoint = at; fx.PlayMusic("AncientForest", 1.5f); Say("Nyx", "What did you do to her house?"); Say("Flex", "She did it herself!"); Say("Flex", "Doors on this side too."); Say("Nyx", "Go on. They know you now."); });
        }
    }
}
