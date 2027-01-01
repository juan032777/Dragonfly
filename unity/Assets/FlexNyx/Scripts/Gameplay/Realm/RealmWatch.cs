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
            Calm_(); try { BeginScene(MovieNight.Now.live); } catch (System.Exception e) { Debug.LogException(e); film = null; } Calm_(); if (film == null) { Debug.LogWarning("[Movies] no scene: " + MovieNight.Now.live); return; } film.fast = false; glance = 1f; MovieNight.Screen_ = this;
        }
        void Calm_() { inBlack = null; black = blackDir = 0f; trailPage = 0; paused = results = diffOpen = false; teach = null; tipT = toastT = bigT = nameT = 0f; shake = 0f; wantGold = false; Hush(); if (Time.timeScale > 0f) Time.timeScale = 1f; }
        /// <summary>The scene is over: it clears up after itself as in the game, only without the fade.</summary>
        void EndWatch(Film f)
        {
            try { f.step(f.time, 0f); if (film == f) film = null; glance = 0f; cam.fieldOfView = Fov; f.end?.Invoke(); } catch (System.Exception e) { Debug.LogException(e); } film = null; glance = 0f; Calm_();
        }
        public void Seek(float to)
        {
            var f = film; if (f == null) return; quick = true; fx.Quiet = true; try { if (to < f.t) { EndWatch(f); OpenWatch(); f = film; if (f == null) return; } Hush(); float step = Mathf.Max(0.05f, (to - f.t) / 1500f); while (film == f && f.t < to) { f.t = Mathf.Min(to, f.t + step); f.step(f.t, step); } } catch (System.Exception e) { Debug.LogException(e); } finally { quick = false; fx.Quiet = false; } Hush(); shake = 0f;
        }

        // ---------------------------------------------------------------- how each one begins

        void OutSide() { if (place != Place.Out) LeaveInside(); StandAt(OnGround(new Vector3(map.start.x, 0f, map.start.z)), 0f); }
        void TrailFoot(float z) { EnterTrail(true); film = null; route.flying = false; route.minZ = -999f; route.maxZ = 9999f; Vector3 p = TRP(TrailRoute.OnWay(z, 0f)); StandAt(p, 0f); checkpoint = lastDry = p; }
        void CaveSpot(float x, float h) { film = null; glance = 0f; sf.X = sf.SafeX = x; sf.Y = sf.SafeY = -h; sf.VX = sf.VY = 0f; sf.OnGround = true; sf.Push = sf.Low = 0f; SyncSide(1f); GloomCamera(0f, true); }
        void WoodsSpot(int from, float x) { EnterWoods(from); sf.X = sf.SafeX = x; sf.Y = sf.SafeY = -wm.Floor(x); sf.OnGround = true; SyncWoods(1f); WoodsCamera(0f, true); }
        void BeginScene(string s)
        {
            switch (s)
            {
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
