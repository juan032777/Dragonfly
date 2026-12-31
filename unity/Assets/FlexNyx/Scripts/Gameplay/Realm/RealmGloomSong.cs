using System.Collections.Generic;
using FlexNyx.Gameplay.Movies;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The cave sings (level 2, build part 9): a black hall and no way on, until Nyx hums the lullaby (the player's own tune if there is one) and the whole cave answers her. She is back.
    /// Then he plays it: the gold steps open and close in two groups, four beats each, on the clock of the music itself. It works with the sound off, and out of time too.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Beats a minute of CaveSong.ogg (Tools/audio/cave.py: keep both the same); beats a group stays open; how much earlier it opens and later it closes (seconds; the rest is for phones whose sound comes late).</summary>
        const float SongBpm = 120f, SongOpen = 4f, SongEarly = 0.30f; static float SongLate => Difficulty.Of(0.75f, 0.42f, 0.30f);
        /// <summary>The first few steps stay open this much longer (seconds; Easy, Normal, Hard), so he can learn the beat. And after three falls at one place all steps do, a bit more each time, at most SongKindMost.</summary>
        const int SongEasyFirst = 3; static float SongFirst => Difficulty.Of(0.9f, 0.9f, 0f); const float SongKind = 0.3f, SongKindMost = 1.0f;

        // ----------------------------------------------------------------

        bool songOn, songDone; float songT, songWas, songPulse; int songNote; List<Lullaby.Note> songNotes;
        void ResetSong(int from) { songOn = false; songDone = from == 5 || from == 6; wakeAll = 0f; songT = 0f; songNote = 0; songNotes = null; songPulse = 0f; LevelLooks.Pulse(1f); }
        float SongBeat => songT * SongBpm / 60f; bool OnBeat { get { float b = Mathf.Repeat(SongBeat, 1f); return b < 0.24f || b > 0.80f; } }
        readonly Dictionary<int, int> songFell = new Dictionary<int, int>(); float SongMore(float x) { int most = 0; foreach (var n in songFell.Values) most = Mathf.Max(most, n); return Mathf.Min(1.3f, (x < 9800f + 152f * SongEasyFirst - 60f ? SongFirst : 0f) + Mathf.Min(SongKindMost, Mathf.Max(0, most - 2) * SongKind)); }
        bool BeatOpen(int group, float more = 0f) { if (songDone) return true; if (!songOn) return false; float bar = SongOpen * 2f, sec = 60f / SongBpm, b = Mathf.Repeat(SongBeat - group * SongOpen + SongEarly / sec, bar); return b < SongOpen + (SongEarly + Mathf.Min(SongLate + more, 1.45f)) / sec; }
        /// <summary>1 on the last beat before a group closes: it blinks once.</summary>
        float BeatBlink(int group, float more = 0f) { if (!songOn || songDone) return 0f; float b = Mathf.Repeat(SongBeat - group * SongOpen - more * SongBpm / 60f, SongOpen * 2f); return b > SongOpen - 1f && b < SongOpen - 0.45f ? 1f : 0f; }

        void StepSong(float dt)
        {
            songPulse = Mathf.MoveTowards(songPulse, 0f, dt * 2.6f); if (!songOn && !songDone && gloomLit < 5 && SX < 13000f && SX > GloomMap.HallX && sf.OnGround) { FilmSong(); return; } if (!songOn) return;
            // The clock of the music; if it can't be heard or is late to start, the game's own.
            float m = fx.MusicTime; songWas = songT; songT += dt; if (m >= 0f) { float len = 16f, off = Mathf.Repeat(m - songT + len * 0.5f, len) - len * 0.5f; if (Mathf.Abs(off) < 1.5f) songT += Mathf.Clamp(off, -0.5f * dt, 0.5f * dt) + (Mathf.Abs(off) > 0.12f ? off * Mathf.Min(1f, dt * 4f) : 0f); }
            if (Mathf.Floor(songT * SongBpm / 60f) != Mathf.Floor(songWas * SongBpm / 60f)) { songPulse = 1f; if ((int)SongBeat % 4 == 0) foreach (var s in gm.singers) if (s.x > 9800f && s.x < 11800f && (s.id + (int)SongBeat / 4) % 2 == 0) { s.lit = 2.2f; s.ring = 0f; } }
            if (songNotes == null) songNotes = Lullaby.Part(0, 14, 14.5f); float loop = Mathf.Repeat(songT, 16f), was = Mathf.Repeat(songWas, 16f); if (loop < was) songNote = 0; while (songNote < songNotes.Count && songNotes[songNote].at <= loop) { fx.Sing("Hum", 0.8f, Mathf.Pow(2f, (songNotes[songNote].midi - 69f) / 12f)); songPulse = 1.4f; if (nyxView != null) fx.Mote(nyxView.position + Vector3.up * 0.8f, new Vector3(0f, 1.6f, 0.4f), new Color(1f, 0.7f, 0.95f), 0.5f, 1.2f); songNote++; }
            if (SX > GloomMap.SongEnd + 60f && sf.OnGround) FilmSongEnds();
        }
        /// <summary>The first few notes, on their own.</summary>
        void HumPart(int n) { var p = Lullaby.Part(0, 7, 5f); StartCoroutine(HumNotes(p, n)); }
        System.Collections.IEnumerator HumNotes(List<Lullaby.Note> p, int n) { float t0 = Time.time; for (int i = 0; i < Mathf.Min(n, p.Count); i++) { while (Time.time - t0 < p[i].at) yield return null; if (!gloomOn) yield break; fx.Sing("Hum", 0.75f, Mathf.Pow(2f, (p[i].midi - 69f) / 12f)); songPulse = 1.2f; } }

        void FilmSong()
        {
            Hush(); fx.StopMusic(0.8f); foreach (var s in gm.singers) if (s.x > 9000f) s.lit = 0f; int n1 = 0, say = 0; bool in_ = false; var tune = Lullaby.Part(0, 14, 9.5f); glance = glanceLong = 20f; glanceWords = ""; glanceThen = null; float x0 = SX; nyxView.gameObject.SetActive(false); fx.PlayMusic("", 0.6f); const float Song0 = 1.4f, Dive = 8.2f;
            film = new Film { time = 14.6f, step = (t, dt) =>
            {
                sf.VX = 0f; SyncSide(dt); while (dt > 0f && n1 < tune.Count && t > Song0 + tune[n1].at) { fx.Sing("Hum", 0.35f + 0.5f * Mathf.Clamp01(n1 / 6f), Mathf.Pow(2f, (tune[n1].midi - 69f) / 12f)); songPulse = 1.3f; n1++; }
                // One mushroom answers her. Then ten. Then the whole cave.
                for (int i = 0; i < gm.singers.Count; i++) { var s = gm.singers[i]; if (s.x < 9200f || s.x > 11800f) continue; float at = s.x < 9400f ? 3.2f : 4.6f + (s.x - 9900f) / 900f; if (dt > 0f && t > at && t - dt <= at) { s.lit = 30f; s.ring = 0f; fx.Sing("Bloom", 0.8f, Mathf.Pow(2f, s.pitch / 12f)); fx.Burst(SW(s.x, s.h + 100f, 0.5f), new Color(0.4f, 1f, 0.95f), 26, 6f, 0.35f, 1f); } } wakeAll = S(5.2f, 7.6f, t);
                Vector3 beside = SW(x0 - 66f, SH + 128f, -1.0f); if (t > Dive) { if (!in_) { in_ = true; nyxBack = true; nyxView.gameObject.SetActive(true); fx.Play("Whoosh", 0.9f); fx.Play("Flap", 0.9f); LevelLooks.Wear(GloomLook, GloomLook); lookFlash = save.softFlash ? 0.12f : 0.35f; } float u = Mathf.Clamp01((t - Dive) / 1.5f), k = 1f - (1f - u) * (1f - u); Vector3 a = SW(x0 + 330f, SH + 720f, -3f), p = Vector3.Lerp(a, beside, k) + new Vector3(0f, -2.4f * Mathf.Sin(u * Mathf.PI), 0f), v = beside - a; nyxView.position = p + (u >= 1f ? Vector3.up * 0.15f * Mathf.Sin(t * 2.2f) : Vector3.zero); nyxView.rotation = u < 1f ? Quaternion.LookRotation(v) : Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(0f, 18f, 0f), 1f - Mathf.Exp(-6f * dt)); nyxRig?.Play(u < 1f ? "Fly" : "Hover", 0.2f, 1.4f); if (dt > 0f && u < 1f) for (int i = 0; i < 2; i++) fx.Mote(p + Random.insideUnitSphere * 0.6f, Vector3.up * 0.4f, new Color(0.6f, 1f, 0.95f), 0.4f, 1f); }
                if (dt > 0f && say == 0 && t > 10.0f) { say = 1; nyxRig?.Face("Happy", 3f); Say("Flex", "Took you long enough."); Say("Nyx", "I stopped for a snack."); } bodyYaw = t < 8f ? 6f : Mathf.Lerp(6f, 120f, S(9.4f, 9.9f, t)); flexView.rotation = Quaternion.Euler(0f, bodyYaw, 0f); GloomPicture(dt);
                float wide = S(4.4f, 7.4f, t) * (1f - S(8.4f, 9.8f, t)); Vector3 look = SW(x0 + Mathf.Lerp(t > Dive ? -28f : 30f, 420f, wide), SH + Mathf.Lerp(95f, 190f, wide)); Shot(look + new Vector3(Mathf.Lerp(20f, 34f, wide), 1.6f, 0f), look, 30f);
            }, end = () => { save.beach |= GloomSong; GameState.Save(); point = new Point_ { at = SW(SX, SH), side = 7 }; checkpoint = point.at; if (hearts < maxHearts || halfGone) { hearts = maxHearts; halfGone = false; heartShake = 0.4f; } StartSong(); GloomCamera(0f, true); tip = "The gold steps open in time. Go with the beat!"; tipT = 6f; Big("The cave sings"); } }; film.step(0f, 0f);
        }
        void StartSong() { songOn = true; songDone = false; songT = songWas = 0f; songNote = 0; wakeAll = 1f; foreach (var s in gm.singers) if (s.x > 9200f && s.x < 11800f) s.lit = 3f; fx.PlayMusic("CaveSong", 0.05f); }
        float wakeAll;

        /// <summary>The last note: everything lit at once, a shower of moths. Then, from the dark, a long angry screech, and the wall cracks.</summary>
        void FilmSongEnds()
        {
            songOn = false; songDone = true; songFell.Clear(); Hush(); fx.StopMusic(1.2f); glance = glanceLong = 12f; glanceWords = ""; glanceThen = null; bool cry = false, crack = false; foreach (var s in gm.singers) if (s.x > 9200f && s.x < 11900f) { s.lit = 12f; s.ring = 0f; fx.Sing("Bloom", 0.5f, Mathf.Pow(2f, s.pitch / 12f)); } for (int i = 0; i < 3; i++) fx.Burst(SW(SX - 200f + i * 160f, SH + 260f, 0f), new Color(0.9f, 0.8f, 1f), 50, 8f, 0.4f, 2f); Moths(20, walk.Position + Vector3.up * 4f); fx.Play("MothGold", 1f); GloomLantern(5, GloomFive); float x0 = SX;
            film = new Film { time = 6.6f, step = (t, dt) =>
            {
                sf.VX = 0f; wakeAll = 1f - S(2.6f, 3.2f, t); SyncSide(dt); GloomPicture(dt); StepNyxFilm(dt, SW(x0 - 60f, SH + 126f, -1.2f), 20f); if (dt > 0f && !cry && t > 2.6f) { cry = true; fx.Play("Screech", 1f); shake = 1.4f; foreach (var s in gm.singers) if (s.x > 9200f && s.x < 11900f) s.lit = 0.3f; Say("Nyx", "Somebody doesn't like music."); } if (dt > 0f && !crack && t > 4.6f) { crack = true; fx.Play("Crack", 1f); fx.Play("Boom", 1f); fx.Play("Surf", 1f); shake = 1.4f; Say("Flex", "Is that the sea?"); for (int i = 0; i < 5; i++) fx.Burst(SW(12500f, 480f + 40f * i, 0f), new Color(0.5f, 0.85f, 1f), 26, 7f, 0.5f, 1f); }
                float k = S(4.2f, 5.0f, t); Vector3 look = Vector3.Lerp(SW(x0 + 40f, SH + 110f), SW(12400f, 640f), k); Shot(look + new Vector3(Mathf.Lerp(24f, 32f, k), 1.6f, 0f), look, 30f);
            }, end = () => { StartSea(); GloomCamera(0f, true); } }; film.step(0f, 0f);
        }
    }
}
