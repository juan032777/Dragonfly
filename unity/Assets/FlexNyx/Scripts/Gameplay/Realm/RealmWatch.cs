using FlexNyx.Gameplay.Movies;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The scenes that play in the game itself, for "Movies" on the start screen: how each one begins, and the slider. Going back starts a scene again and runs quickly to the place.</summary>
    public partial class RealmLevel : IMovieScreen
    {
        bool watchOpen;
        public float At => film == null ? 0f : Mathf.Min(film.t, ((IMovieScreen)this).Long);
        public float Long => film == null ? 1f : film.time > 500f ? SongLong : film.time;
        /// <summary>The player finishes the lullaby himself; here it plays at its own pace.</summary>
        static float NoteRest(Lullaby.Note n) => Mathf.Max(0.5f, n.len * 1.1f);
        float SongLong { get { float s = 1f + 5.8f; foreach (var n in Lullaby.Notes) s += NoteRest(n); return s; } }

        /// <summary>Each picture of the show. True: nothing else of the game runs now.</summary>
        bool StepWatch()
        {
            if (film != null) { MovieNight.Screen_ = this; return false; }
            if (MovieNight.Now.film != null) return true; if (watchOpen) { watchOpen = false; if (!MovieNight.Next()) return true; }
            OpenWatch(); watchOpen = true; return film == null;
        }
        void OpenWatch()
        {
            Calm_(); try { BeginScene(MovieNight.Now.live); } catch (System.Exception e) { Debug.LogException(e); film = null; } if (film == null && glance > 0f && glanceTo != null) film = Looked(); string words_ = film != null ? glanceWords : ""; Calm_(); glanceWords = words_; if (film == null) { Debug.LogWarning("[Movies] no scene: " + MovieNight.Now.live); return; } film.fast = false; glance = 1f; MovieNight.Screen_ = this;
        }
        void Calm_() { inBlack = null; black = blackDir = 0f; trailPage = 0; paused = results = diffOpen = false; teach = null; tipT = toastT = bigT = nameT = 0f; shake = 0f; wantGold = false; Hush(); if (Time.timeScale > 0f) Time.timeScale = 1f; }
        /// <summary>The scene is over: it clears up after itself as in the game, only without the fade.</summary>
        void EndWatch(Film f)
        {
            try { f.step(f.time, 0f); if (film == f) film = null; glance = 0f; cam.fieldOfView = Fov; f.end?.Invoke(); } catch (System.Exception e) { Debug.LogException(e); } film = null; glance = 0f; sceneClock = -1f; Calm_();
        }
        public void Seek(float to)
        {
            var f = film; if (f == null) return; quick = true; fx.Quiet = true; try { if (to < f.t) { EndWatch(f); OpenWatch(); f = film; if (f == null) return; } Hush(); float step = Mathf.Max(0.05f, (to - f.t) / 1500f); while (film == f && f.t < to) { f.t = Mathf.Min(to, f.t + step); f.step(f.t, step); } } catch (System.Exception e) { Debug.LogException(e); } finally { quick = false; fx.Quiet = false; } Hush(); shake = 0f;
        }

        /// <summary>The camera looks at something in the open world for a few seconds: as a scene with a slider.</summary>
        Film Looked()
        {
            float all = glanceLong, drift = glanceDrift; var from_ = glanceFrom; var to_ = glanceTo; glanceThen = null; return new Film("") { time = all, step = (t, dt) =>
            {
                Vector3 to = to_(), side = Vector3.Cross(Vector3.up, to - from_).normalized; sceneLook = to; cam.transform.SetPositionAndRotation(from_ + side * (t - all * 0.5f) * drift, Quaternion.LookRotation(to - from_)); cam.fieldOfView = cam.aspect < 1f ? 60f : 44f; if (dt > 0f) { StepShipOut(dt); GiantInGlance(dt); CrabsInGlance(dt); }
            } };
        }
        /// <summary>A clip that plays once follows the slider.</summary>
        static void KeepClip(CharacterRig rig, string clip, float at) { var s = rig?.Anim != null ? rig.Anim[clip] : null; if (s != null && s.enabled && Mathf.Abs(s.time - at) > 0.35f) s.time = Mathf.Min(at, s.length - 0.01f); }
        /// <summary>The look from about 30 m away at him, past the trees.</summary>
        Vector3 GiantEye(float far, float up, float turn) { Vector3 eye = giAt; for (int i = 0; i < 12; i++) { eye = giAt + Dir_(giYaw + (i % 2 == 0 ? 1f : -1f) * i * turn) * far; eye.y = Mathf.Max(land.Height(eye.x, eye.z), giAt.y) + up; if (greys.Clear(eye, giAt + Vector3.up * 12f)) break; } return eye; }
        void GiantScene(bool up)
        {
            OutSide(true); gi = up ? Giant_.Rise : Giant_.Wake; giT = 0f; handSleeps.gameObject.SetActive(false); poolView.gameObject.SetActive(false); giant.gameObject.SetActive(true); string clip = up ? "Rise" : "Wake"; giRig.Restart(clip, 0f); giRig.Anim[clip].speed = up ? 1f : 1.1f; GiantUp(up ? 0f : 1f);
            if (up) Glance(GiantEye(31f, 9f, 15f), () => giAt + Vector3.up * Mathf.Lerp(2f, 13f, Mathf.SmoothStep(0f, 1f, giT / 5f)), 6.5f, "That's not a floor. That's a hand."); else Glance(GiantEye(32f, 10f, 13f), () => giAt + Vector3.up * Mathf.Lerp(16f, 9f, Mathf.SmoothStep(0f, 1f, giT / 4f)), 8.4f, "He sets you down very, very gently.");
            film = Looked(); var look = film.step; film.step = (t, dt) => { look(t, dt); if (up || giT < 4.2f) KeepClip(giRig, clip, giT * (up ? 1f : 1.1f)); }; film.end = () => { gi = Giant_.Sits; GiantUp(1f); giRig.Hold("Sit"); giRig.Play("Sit"); };
        }
        void PaleScene()
        {
            OutSide(true); bool awake = save.awake; save.awake = false; if (cargoShip != null) cargoShip.gameObject.SetActive(true); Pale(PaleStart, -60f); int say = 0; Glance(new Vector3(6f, ShipHigh + 19f, -426f), () => ShipAt - Vector3.up * 5f, 10.5f, ""); film = Looked(); var look = film.step;
            film.step = (t, dt) => { look(t, dt); void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } Line(0, 0.1f, "Nyx", "Do you see how pale the forest is? The Greys took our moths. Every last one."); Line(1, 5.3f, "Nyx", "They're up there, in that ship."); Line(2, 8.1f, "Flex", "Then that's where we're going."); };
            film.end = () => { save.awake = awake; if (cargoShip != null) cargoShip.gameObject.SetActive(!awake); Pale(awake ? 0f : PaleStart, awake ? -100f : -60f); };
        }
        /// <summary>The ship breaks open, the moths fly over the island, and Old Mossback opens his eyes.</summary>
        void MothScene()
        {
            OutSide(); bool awake = save.awake; if (cargoShip != null) cargoShip.gameObject.SetActive(true); OpenEyes(0f); FlyHomeNow(); scene = 0f; glance = glanceLong = SceneEnds + 1f; glanceWords = ""; glanceThen = null; glanceTo = null; cam.fieldOfView = cam.aspect < 1f ? 60f : 46f;
            film = new Film("") { time = SceneEnds, step = (t, dt) => { glanceWords = t > FlyEnds + 4.4f ? "Old Mossback is awake" : ""; if (dt > 0f) { scene = Mathf.Max(0.001f, t - dt); StepScene(dt); } scene = 0f; results = false; }, end = () => { scene = 0f; results = false; glanceWords = ""; swarmOn = false; save.awake = awake; OpenEyes(awake ? 1f : 0f); if (cargoShip != null) cargoShip.gameObject.SetActive(!awake); Pale(awake ? 0f : PaleStart, awake ? -100f : -60f); bubble.gameObject.SetActive(!awake); flexView.gameObject.SetActive(true); rider?.SetVisible(false); if (mossback != null) { var p = mossback.position; p.y = 0f; mossback.position = p; } } };
        }

        // ---------------------------------------------------------------- how each one begins

        const float MorningAt = 400f; void OutSide(bool day = false) { if (place != Place.Out) LeaveInside(); sceneClock = day ? MorningAt : -1f; StandAt(OnGround(new Vector3(map.start.x, 0f, map.start.z)), 0f); }
        void TrailFoot(float z) { EnterTrail(true); film = null; route.flying = false; route.minZ = -999f; route.maxZ = 9999f; Vector3 p = TRP(TrailRoute.OnWay(z, 0f)); StandAt(p, 0f); checkpoint = lastDry = p; }
        void CaveSpot(float x, float h) { film = null; glance = 0f; sf.X = sf.SafeX = x; sf.Y = sf.SafeY = -h; sf.VX = sf.VY = 0f; sf.OnGround = true; sf.Push = sf.Low = 0f; SyncSide(1f); GloomCamera(0f, true); }
        void WoodsSpot(int from, float x) { EnterWoods(from); sf.X = sf.SafeX = x; sf.Y = sf.SafeY = -wm.Floor(x); sf.OnGround = true; SyncWoods(1f); WoodsCamera(0f, true); }
        void BeginScene(string s)
        {
            switch (s)
            {
                case "pale": PaleScene(); break;
                case "doors": { OutSide(true); var l = levels[0]; save.doorsSeen &= ~(1 << l.n); Light(l.doors, false); Vector3 at = l.doors.Spot(3f, 0f, -30f); at.y = land.Height(at.x, at.z); StandAt(at, l.doors.yaw); land.Update(at, true); camPos = WalkCameraWant(); cam.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation(Me + Vector3.up * 1.5f - camPos)); OpenDoorsScene(l); break; }
                case "knock": OutSide(true); while (crabs.Count < 8) { var v = BeastLook(Critter.Crab); v.glow.enabled = false; crabs.Add(v); } CrabsKnock(); film = Looked(); film.end = () => { conga = 4; foreach (var c in crabs) c.root.gameObject.SetActive(false); slab.position = DoorSpot(0f, (save.crab & CrabOpen) != 0 ? -7.4f : 0f, 0.55f); }; break;
                case "atlas1": GiantScene(true); break;
                case "atlas2": GiantScene(false); break;
                case "moths": MothScene(); break;
                case "valley": EnterTrail(true); break;
                case "leap": TrailFoot(289.5f); FilmLeap(); break;
                case "squeeze": TrailFoot(544f); FilmSqueeze(); break;
                case "breakout": TrailFoot(526f); EnterSide(3, 14640f, TrailSideMap.TopH); sf.X = 14640f; if (queenView == null) BuildQueen(); queenView.gameObject.SetActive(true); queen = Queen_.Gulp; queenX = 14860f; queenFace = -1f; FilmBreakout(); break;
                case "sunlight": TrailFoot(526f); FlyAt(TL(0f, 12f, 934f), 0f); FilmSunlight(); break;
                case "hunters": OutSide(); FilmHunters(Me, 0f); break;
                case "beach": save.beach &= ~BeachSeen; EnterBeach(true); break;
                case "wave": save.beach &= ~BeachWaved; EnterBeach(true, 5); FilmWave(); break;
                case "eyes": EnterBeach(true, 9); for (int i = 0; i < 3; i++) { switches[i].on = true; switches[i].t = 0.9f; } foreach (var v in bayViews) BayLook(v, 1); domeLit = true; Wear_(domeView, tunnelMat[1]); StandAt(TP(TunnelRoute.dome) + Quaternion.Euler(0f, TunnelRoute.domeYaw, 0f) * new Vector3(0f, 0f, -4.5f), TunnelRoute.domeYaw); FilmEyes(); break;
                case "giant0": case "giant1": case "giant2": { int k = s[5] - '0'; EnterBeach(true, 18); save.beach &= ~(GiantBit * 7 | HallDone); CaveSpot(GloomMap.Giants[k].x - 90f, GloomMap.Giants[k].y); FilmGiant(k); break; }
                case "song": EnterBeach(true, 20); CaveSpot(GloomMap.HallX + 10f, GloomMap.HallH); FilmSong(); break;
                case "songends": EnterBeach(true, 20); CaveSpot(GloomMap.SongEnd + 70f, 430f); FilmSongEnds(); break;
                case "den": EnterBeach(true, 16); CaveSpot(13440f, GloomMap.DenH); FilmDen(); break;
                case "sulks": EnterBeach(true, 16); CaveSpot(GloomMap.Den0 + 380f, GloomMap.DenH); ShowEcho(GloomMap.Den0 + 650f, GloomMap.DenH + 160f); FilmEchoSulks(); break;
                case "evening": EnterBeach(true, 17); FilmEvening(); break;
                case "sunset": EnterBeach(true, 8); film = null; waveX = RideEnd; FilmSunset(); break;
                case "crash": OutSide(); FilmCrash(Me, 0f); break;
                case "bog": rvCut = true; babyMask = 0; EnterRiverAt(BogFrom, true); break;
                case "fall": rvCut = true; EnterRiverAt(RdEnd + 3f, false); FilmFall(); break;
                case "pullup": rvCut = true; EnterRiverAt(RdFall, false); FilmPullUp(); break;
                case "croak": rvCut = true; EnterRiverAt(RdCove + 30f, false); FilmCroak(); break;
                case "home": rvCut = true; EnterRiverAt(RdCove + 40f, false); FilmHome(); break;
                case "shadow": OutSide(); FilmOwlShadow(Me, 0f); break;
                case "heru1": woodsCut = true; EnterWoodsOpening(); break;
                case "heru2": woodsCut = true; EnterWoods(0); StartRoots(); rootsOn = false; for (int i = 0; i < 3; i++) rootCut[i] = true; FilmWoodsTwo(); break;
                case "toosmall": woodsCut = true; EnterWoods(0); WoodsSpot(2, wm.end - 600f); FilmTooSmall(); break;
                case "tale": woodsCut = true; GoTale(); break;
                case "top": woodsCut = true; EnterWoods(0); WoodsSpot(8, wm.top - 280f); FilmTop(); break;
                case "camp": OutSide(); CampTest(); break;
                case "warm": GoCeibah((int)Ce.Warm); break;
                case "branch": GoCeibah((int)Ce.Branch); break;
                case "bed": GoCeibah((int)Ce.Bed); break;
                case "moon": GoCeibah((int)Ce.Nest); break;
                case "ending": GoCeibah((int)Ce.Ending); break;
                case "lastsong": GoSong(); break;
                case "family": GoFamily(); break;
            }
        }
    }
}
