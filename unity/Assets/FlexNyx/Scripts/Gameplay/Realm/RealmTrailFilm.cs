using FlexNyx.Gameplay.Hub;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Level 1's four short films (3 to 8 seconds): through the door, the leap, the log starts to break, out into the sunlight. They use the same Flex and Nyx as
    /// the game, with whatever they wear. The player starts each one, a tap ends it, and after the first time they are shorter.
    /// </summary>
    public partial class RealmLevel
    {
        class Film { public float t, time; public System.Action<float, float> step; public System.Action end; } Film film; const int SeenFilm = 64;
        /// <summary>number: 0 to 3; seen before and it plays faster.</summary>
        void Roll(int number, float time, System.Action<float, float> step, System.Action end) { bool seen = (save.trail & SeenFilm << number) != 0; save.trail |= SeenFilm << number; film = new Film { time = time, step = step, end = end, t = seen && number == 0 ? time * 0.55f : 0f }; glance = glanceLong = time + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); foreach (var b in beasts.ToArray()) Forget(b); step(film.t, 0f); }
        /// <summary>Called instead of the usual glance while a film runs.</summary>
        void StepFilm(float dt)
        {
            var f = film; f.t += dt; glance = 1f; float z = cam.transform.position.z - TrailRoute.O.z; if (!sideOn) TrailLight(z < 338f || z > 958f ? 0f : z < 374f ? Mathf.SmoothStep(0f, 1f, (z - 338f) / 36f) : z > 930f ? 1f - Mathf.SmoothStep(0f, 1f, (z - 930f) / 28f) : 1f); bool skip = input.TalkPressed && f.t > 0.7f || trailAuto && f.t > 1.5f && autoSkips; if (f.t < f.time && !skip) { f.step(f.t, dt); if (film == f) return; }
            f.step(f.time, 0f); glance = 0f; if (film == f) film = null; cam.fieldOfView = Fov; f.end(); if (sideOn) { SideCamera(0f, true); return; } if (mode == Mode.Walk) camPos = WalkCameraWant();
        }
        void Shot(Vector3 eye, Vector3 look, float fov) { cam.transform.SetPositionAndRotation(eye + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 61f), Mathf.Sin(Time.time * 53f), 0f) * 0.14f * shake : Vector3.zero), Quaternion.LookRotation(look - eye)); if (shake > 0f) shake -= Time.deltaTime; cam.fieldOfView = fov + (cam.aspect < 1f ? 14f : 0f); camPos = eye; }
        static float S(float a, float b, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, t));
        /// <summary>Flex sits on Nyx, at this place, looking this way.</summary>
        void PoseRide(Vector3 at, float yaw, float pitch, float bank, string clip, float speed = 1f) { flexView.gameObject.SetActive(false); rider?.SetVisible(true); nyxView.SetPositionAndRotation(at, Quaternion.Euler(-pitch, yaw, bank)); nyxRig?.Play(clip, 0.2f, speed); rider?.Play("Ride", 0.15f); }

        /// <summary>1. The doors close behind them and the valley opens up, with the log far away at the end of it.</summary>
        void FilmValley()
        {
            inIn.open = 1f; Vector3 a = TRP(new Vector3(0f, 26f, -3.4f)), b = TRP(new Vector3(0f, 26f, 2f)); Roll(0, 6.4f, (t, dt) =>
            {
                float u = Mathf.Clamp01(t / 2f); walk.Position = Vector3.Lerp(a, b, u); bodyYaw = 0f; SyncFlex(); flexRig?.SetVisible(true); flexRig?.Play(u < 1f ? "Walk" : "Idle", 0.2f, 1.2f); nyxView.SetPositionAndRotation(walk.Position + new Vector3(2.1f, 2.3f + 0.12f * Mathf.Sin(t * 2.1f), 0.2f), Quaternion.identity); nyxRig?.Play("Hover", 0.2f); if (dt > 0f) StepDoors(inIn, dt, t < 1.4f ? 0f : 99f); inIn.ajar = 0f;
                float k = S(1.2f, 5.6f, t); Shot(TRP(Vector3.Lerp(new Vector3(-2.6f, 27.6f, 7.5f), new Vector3(-1f, 48f, 3f), k)), TRP(Vector3.Lerp(new Vector3(0.6f, 27.4f, 0f), new Vector3(0f, 25f, 200f), S(1.0f, 3.2f, t))), Mathf.Lerp(46f, 38f, k)); if (dt > 0f && Mathf.Repeat(t, 0.1f) < dt) fx.Mote(TRP(new Vector3(Random.Range(-12f, 12f), Random.Range(22f, 34f), Random.Range(8f, 40f))), new Vector3(0.6f, -0.2f, 0f), new Color(1f, 0.95f, 0.6f), 0.35f, 3f);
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
                fx.PlayMusic("HollowRun", 1f); save.trail |= TrailSaved; GameState.Save(); FlyAt(c, 0f); sim.Pitch = 8f; Save_(0f, 20f, 326f, true); hearts = maxHearts; Big("Hollow Tree Run"); Say("Flex", "You were cutting it close."); Say("Nyx", "I was enjoying the view.");
            });
        }

        /// <summary>The squeeze: he pushes through a crack too narrow for Nyx, the view swings round to his side, dark bark slides past, and he runs on.</summary>
        void FilmSqueeze()
        {
            Vector3 a = walk.Position, crackAt = TRP(new Vector3(0f, 4.8f, 551f)), c = TRP(new Vector3(0f, 4.8f, 560f)); DropLoad(); fx.Play("Crack", 0.6f); bool in_ = false; film3 = 0f; Vector3 nyxWas = nyxView.position; Roll(2, 3.3f, (t, dt) =>
            {
                if (t < 1.75f)
                {
                    float u = Mathf.Clamp01(t / 1.0f); walk.Position = u < 1f ? Vector3.Lerp(a, crackAt, u) : Vector3.Lerp(crackAt, c, (t - 1.0f) / 0.75f); bodyYaw = 0f; SyncFlex(); flexRig?.SetVisible(true); flexRig?.Play("Run", 0.12f, 1.7f); nyxView.SetPositionAndRotation(Vector3.Lerp(nyxWas, crackAt + new Vector3(-1.7f, 2.0f, -5.5f), S(0f, 0.9f, t)), Quaternion.Euler(0f, 8f, 0f)); nyxRig?.Play("Hover", 0.2f); float k = S(0.25f, 1.7f, t), ang = Mathf.Lerp(0f, 88f, k), dist = Mathf.Lerp(6.4f, 9f, k); Vector3 look = walk.Position + Vector3.up * 1.2f; Shot(look + Quaternion.Euler(0f, -ang, 0f) * new Vector3(0f, Mathf.Lerp(1.5f, 0.6f, k), -dist), look, Mathf.Lerp(Fov, 50f, k) - (cam.aspect < 1f ? 14f * (1f - k) + 14f * k : 0f)); if (dt > 0f && Mathf.Repeat(t, 0.1f) < dt) fx.Burst(walk.Position + new Vector3(0f, Random.Range(0f, 2f), 0f), new Color(0.7f, 0.5f, 0.3f), 4, 2f, 0.2f, 0.5f);
                }
                else { if (!in_) { in_ = true; EnterSide(1, 40f, 0f); } film3 = t; float u = Mathf.Clamp01((t - 1.75f) / 1.55f); sf.X = Mathf.Lerp(40f, 260f, u); sf.VX = 160f; sf.SafeX = sf.X; SyncSide(dt); flexRig?.Play("Run", 0.12f, 1.7f); SideCamera(dt, dt <= 0f); float z = 1f - S(1.75f, 3.2f, t); cam.fieldOfView = SideFov * (1f - 0.30f * z); SideLight(); SideLook(dt); }
                film3 = t;
            }, () => { if (!in_) EnterSide(1, 260f, 0f); film3 = -1f; sideAcc = 0f; cam.fieldOfView = SideFov; save.trail |= SideBit; point = new Point_ { at = SW(260f, 0f), side = 1 }; GameState.Save(); Big("Inside the Hollow Tree"); });
        }
        float film3 = -1f;
        /// <summary>The dark bark that slides past between the two views.</summary>
        void SqueezeHud(float w, float h) { if (film3 < 1.35f || film3 > 2.2f || film == null) return; float u = (film3 - 1.35f) / 0.85f, x = Mathf.Lerp(w * 1.05f, -w * 2.1f, u); GUI.color = new Color(0.075f, 0.043f, 0.03f, 1f); GUI.DrawTexture(new Rect(x, 0f, w * 2f, h), Texture2D.whiteTexture); for (int i = 0; i < 16; i++) { GUI.color = new Color(0.13f, 0.08f, 0.05f, 1f); GUI.DrawTexture(new Rect(x + w * 2f * (i + 0.3f) / 16f, 0f, w * (0.02f + 0.02f * (i % 3)), h), Texture2D.whiteTexture); } GUI.color = Color.white; }

        /// <summary>The Queen bites through her own wall. The log starts to break, and Nyx bursts in to fetch him.</summary>
        void FilmBreakout()
        {
            const float H = TrailSideMap.TopH; float q0 = queenX, x0 = Mathf.Clamp(SX, 14420f, 14900f), x1 = SX; HashOff(); CloseBossLights(); fx.StopMusic(0.6f); bool bit = false, burst = false, got = false; float qx = 15120f; Vector3 c = TRP(new Vector3(0f, 11f, 736f)); sf.Climb = null; sf.SwingOn = null; float y0 = SH; Roll(4, 7.4f, (t, dt) =>
            {
                queenX = Mathf.Lerp(q0, qx, S(0.2f, 1.2f, t)); queenFace = t < 2.3f ? 1f : t < 4f ? -1f : 1f; queenWalk += dt * (t < 1.2f ? 20f : 0f); queenSoft = t > 2.2f && t < 4f ? 0.7f : 0f; queenOpen = t > 1.2f && t < 1.9f ? 44f * Mathf.Abs(Mathf.Sin((t - 1.2f) * 9f)) : 4f; if (!bit && t > 1.85f && dt > 0f) { bit = true; fx.Play("Crack", 1f); fx.Play("Shatter", 0.8f); shake = 0.8f; fx.Burst(SW(15205f, H + 60f, 1f), DayIn, 50, 7f, 0.5f, 1f); fx.Burst(SW(15205f, H + 60f, 1f), new Color(0.8f, 0.55f, 0.3f), 30, 6f, 0.5f, 1f); }
                if (dt > 0f && t > 2.6f) { shake = Mathf.Max(shake, 0.5f); if (Mathf.Repeat(t, 0.11f) < dt) { Vector3 p = SW(Random.Range(14350f, 15150f), H + Random.Range(200f, 430f), 1f); fx.Burst(p, new Color(0.85f, 0.6f, 0.35f), 12, 5f, 0.5f, 0.9f); Smoke(p, Vector3.down * 3f, 2.6f, 1.2f); } if (Mathf.Repeat(t, 0.7f) < dt) fx.Play("Crack", 0.9f, 0.2f); if (Mathf.Repeat(t, 1.3f) < dt) fx.Play("Boom", 0.6f, 0.2f); }
                float fx_ = Mathf.Lerp(x1, x0, S(0f, 0.8f, t)); if (t < 5.2f) { sf.X = fx_; sf.Y = -Mathf.Lerp(y0, H, S(0f, 0.35f, t)); sf.OnGround = t > 0.35f; sf.VX = t < 0.8f && Mathf.Abs(x1 - x0) > 20f ? 200f * Mathf.Sign(x0 - x1) : 0f; sf.VY = 0f; sf.Face = 1; SyncSide(dt); }
                if (t > 4.3f) { if (!burst && dt > 0f) { burst = true; fx.Play("Boom", 1f); fx.Play("Shatter", 1f); shake = 1.4f; Vector3 p = SW(x0 - 120f, H + 330f, 0.5f); fx.Burst(p, DayIn, 90, 10f, 0.6f, 1.2f); fx.Burst(p, new Color(0.85f, 0.6f, 0.35f), 40, 8f, 0.6f, 1.2f); nyxRig?.Face("Shout", 1.5f); } float u = S(4.3f, 5.2f, t), v = S(5.2f, 7.2f, t); Vector3 from_ = SW(x0 - 260f, H + 520f, -1f), pick = SW(x0, H + 34f), away = SW(x0 + 620f, H + 250f, 4f), p2 = t < 5.2f ? Vector3.Lerp(from_, pick, u) + Vector3.down * 0f : Vector3.Lerp(pick, away, v * v); if (t < 5.2f) { nyxView.SetPositionAndRotation(p2, Quaternion.Euler(24f * (1f - u), 0f, 0f)); nyxRig?.Play("Fly", 0.1f, 1.8f); } else { if (!got) { got = true; fx.Play("Flap", 1f); fx.Play("Star", 0.7f); } PoseRide(p2, 0f, 20f * (1f - v), 0f, "Fly", 1.9f); } }
                else nyxView.position = SideO + Vector3.down * 200f;
                float hx = t < 2.2f ? Mathf.Lerp((x0 + queenX) * 0.5f, 15060f, S(0.6f, 1.4f, t)) : t < 4.2f ? Mathf.Lerp(15060f, 14960f, S(2.2f, 4f, t)) : Mathf.Lerp(14960f, x0 + 60f + 500f * S(5.4f, 7.2f, t), S(4.2f, 4.9f, t)); Vector3 look = SW(hx, H + 95f), eye = look + new Vector3(SideFar, 2.4f, 0f) * (t < 4.2f ? 0.74f : 0.95f); if (shake > 0f) eye += new Vector3(0f, Mathf.Sin(Time.time * 53f), Mathf.Sin(Time.time * 61f)) * 0.16f * shake; if (shake > 0f) shake -= dt; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); cam.fieldOfView = SideFov; SideLight(); SideLook(dt);
            }, () => { LeaveSide(); queen = Queen_.Gone; TrailLight(1f); fx.PlayMusic("HollowEscape", 0.3f); point = new Point_ { at = c, yaw = 0f, fly = true }; checkpoint = c; StartCrack(); FlyAt(c, 0f); Big("Get out!"); tip = "BOOST! The log is closing behind you"; tipT = 4f; Say("Nyx", "What did you do to her house?"); Say("Flex", "She did it herself!"); });
        }
        void HashOff() { foreach (var f in sideFoes.ToArray()) if (beasts.Contains(f.b)) Forget(f.b); sideFoes.Clear(); }

        /// <summary>4. The log splits, they burst out into the sun, and land in the clearing.</summary>
        void FilmSunlight()
        {
            Vector3 a = sim.Position, b = TRP(new Vector3(0f, 13f, 966f)), c = TRP(new Vector3(4f, 21f, 990f)), land_ = TRP(TrailRoute.OnWay(984f)); crack = -1f; fx.Play("Boom", 1f); shake = 1.4f; bool out_ = false; Roll(3, 7.6f, (t, dt) =>
            {
                SplitLog(S(0.2f, 2.6f, t)); if (dt > 0f && t < 3f && Mathf.Repeat(t, 0.08f) < dt) { fx.Burst(TRP(new Vector3(Random.Range(-14f, 14f), Random.Range(-4f, 34f), Random.Range(930f, 962f))), new Color(0.9f, 0.7f, 0.4f), 16, 9f, 0.8f, 1.2f); if (Mathf.Repeat(t, 0.4f) < dt) { fx.Play("Crack", 0.9f, 0.2f); Smoke(TRP(new Vector3(Random.Range(-10f, 10f), 2f, 962f)), new Vector3(0f, 3f, 8f), 7f, 2f); } }
                Vector3 p; float yaw = 0f, pitch, bank = 0f; if (t < 1.8f) { p = Vector3.Lerp(a, b, t / 1.8f); pitch = 4f; } else if (t < 4.6f) { if (!out_ && dt > 0f) { out_ = true; fx.Play("LevelClear", 1f); fx.Burst(b, DayIn, 90, 10f, 0.6f, 1.4f); nyxRig?.Face("Happy", 3f); } float u = (t - 1.8f) / 2.8f; p = Vector3.Lerp(b, c, u) + Vector3.up * 5f * Mathf.Sin(u * Mathf.PI); pitch = 20f - 46f * u; bank = 18f * Mathf.Sin(u * Mathf.PI * 2f); } else { float u = S(4.6f, 6.6f, t); Vector3 park = land_ + Vector3.up * tuning.nyxParkHover; p = Vector3.Lerp(c, park, u); pitch = -26f * (1f - u); yaw = 180f * S(5.2f, 6.6f, t) * 0f; }
                PoseRide(p, yaw, pitch, bank, t < 4.6f ? "Fly" : t < 6.4f ? "Glide" : "Hover", 1.5f); Vector3 wide = TRP(new Vector3(-8f, 8f, 1000f)), near = p + new Vector3(-4.6f, 1.2f, 9.5f), eye = Vector3.Lerp(wide, near, S(1.5f, 3f, t)); if (t < 4.6f) Shot(eye, Vector3.Lerp(TRP(new Vector3(0f, 14f, 962f)), p + Vector3.up * 0.6f, S(0.8f, 1.8f, t)), 46f); else Shot(Vector3.Lerp(c + new Vector3(-4.6f, 1.2f, 9.5f), land_ + new Vector3(-1f, 4f, -8f), S(4.6f, 7.4f, t)), Vector3.Lerp(p, land_ + Vector3.up * 1.3f, S(5.6f, 7f, t)), 50f);
            }, () => { SplitLog(1f); route.flying = false; Vector3 at = land_ + Vector3.right * 0.6f; StandAt(at, 0f); point = new Point_ { at = at, yaw = 0f }; checkpoint = at; fx.PlayMusic("AncientForest", 1.5f); Say("Flex", "Doors on this side too."); Say("Nyx", "Go on. They know you now."); });
        }
    }
}
