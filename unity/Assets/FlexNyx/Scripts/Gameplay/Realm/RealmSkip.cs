using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Three taps skip a scene, but only one that has played to its end before on this phone (claude/fix-list-dec-28.md, number 1). The first time taps do nothing.
    /// And after losing all hearts, a scene he has already seen on this run through a level doesn't play again: he starts right behind it.
    /// The story movies and Nyx's change have the same three taps in Movies/MoviePlay.cs.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these
        /// <summary>Seconds for all three taps; how long at the start of a scene they don't count; how long "Tap 3 times to skip" stays.</summary>
        const float TapsIn = 1.1f, TapsWait = 0.5f, TapHint = 2f;
        // ----------------------------------------------------------------

        string skipId = "", glanceId = ""; int skipN, skipKind; float skipAt, skipHint; bool quick; readonly HashSet<string> runSeen = new HashSet<string>();
        static bool SeenScene(string id) => PlayerPrefs.GetInt("Seen:" + id, 0) == 1;
        void MarkScene(string id) { if (id == "" || Movies.MovieNight.On) return; runSeen.Add(id); if (SeenScene(id)) return; PlayerPrefs.SetInt("Seen:" + id, 1); PlayerPrefs.Save(); }
        /// <summary>Has he just asked to skip this scene? t: how long it has been running.</summary>
        bool SkipAsked(string id, float t)
        {
            if (Movies.MovieNight.On) return false;
            if (skipId != id) { skipId = id; skipN = 0; skipHint = 0f; } if (skipHint > 0f) skipHint -= Time.unscaledDeltaTime; int kind = input.TalkPressed ? 1 : input.MainPressed ? 2 : input.FirePressed ? 3 : input.ActionPressed ? 4 : 0; if (kind == 0 || t < TapsWait || !SeenScene(id)) return false;
            float now = Time.unscaledTime; if (skipN == 0 || kind != skipKind || now - skipAt > TapsIn) { skipN = 0; skipAt = now; skipKind = kind; } if (++skipN == 1) skipHint = TapHint; if (skipN < 3) return false; skipN = 0; skipHint = 0f; input.Swallow(0.4f); return true;
        }
        /// <summary>The rest of the scene at once and without a sound: everything stands where it would at the end.</summary>
        void SkipFilm()
        {
            var f = film; if (f == null) return; quick = true; fx.Quiet = true; int n = 0; try { while (film == f && f.t < f.time && n++ < 1600) { f.t += 0.05f; f.step(Mathf.Min(f.t, f.time), 0.05f); } } catch (System.Exception e) { Debug.LogException(e); f.t = f.time; } finally { quick = false; fx.Quiet = false; }      // a mistake in a scene must never leave the sound off
            Hush(); shake = 0f; if (Time.timeScale < 1f) Time.timeScale = 1f; if (film == f) EndFilm(f);
        }
        void EndFilm(Film f) { if (Movies.MovieNight.On) { EndWatch(f); return; } f.step(f.time, 0f); MarkScene(f.id); glance = 0f; if (film == f) film = null; cam.fieldOfView = Fov; f.end(); if (film != null) return; if (barkOn) { CeibahCamera(0f, true); return; } if (woodsOn) { WoodsCamera(0f, true); return; } if (gloomOn) { GloomCamera(0f, true); return; } if (sideOn) { SideCamera(0f, true); return; } if (mode == Mode.Walk) camPos = WalkCameraWant(); }
        /// <summary>A scene that has just begun although he saw it on this run (he lost all his hearts behind it): straight on.</summary>
        void SkipRepeats()
        {
            if (place != Place.Trail && place != Place.Beach || trailAuto) return; for (int i = 0; i < 4 && film != null && film.t <= 0f && runSeen.Contains(film.id); i++) SkipFilm();
            if (film == null && glance > 0f && glance >= glanceLong && runSeen.Contains(glanceId)) { glance = 0f; Hush(); var a = glanceThen; glanceThen = null; a?.Invoke(); if (glance <= 0f && mode == Mode.Walk) camPos = WalkCameraWant(); }
        }
        void SkipHud(float w, float h) { if (skipHint <= 0f) return; Label(new Rect(20f, h * 0.885f, w - 40f, 26f), "Tap 3 times to skip", mid, Color.white, Mathf.Clamp01(skipHint * 3f) * 0.95f); }
        /// <summary>Scenes seen in older versions, which didn't write it down.</summary>
        void OldScenes()
        {
            if (PlayerPrefs.GetInt("SeenAsked", 0) == 1) return; PlayerPrefs.SetInt("SeenAsked", 1); void Had(bool yes, params string[] ids) { if (yes) foreach (var i in ids) PlayerPrefs.SetInt("Seen:" + i, 1); } for (int i = 0; i < 6; i++) Had((save.trail & SeenFilm << i) != 0, "Roll" + i); bool all = (save.beach & BeachWon) != 0; Had((save.beach & BeachSeen) != 0, "FilmBeach"); Had((save.beach & BeachWaved) != 0, "FilmWave"); Had(all || (save.beach & GloomBits) != 0, "FilmSwing", "FilmSplit"); Had(all || (save.beach & (GloomFive | GloomDen | GloomOut)) != 0, "FilmSong", "FilmSongEnds"); Had(all || (save.beach & GloomOut) != 0, "FilmDen", "FilmEchoSulks"); Had(all, "FilmEvening"); Had(Soul_.sawInfinite, "10_infinite"); Had(save.awake, "StepScene"); PlayerPrefs.Save();
        }
    }
}
