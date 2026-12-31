using System;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Day and night in the open world: 40 real minutes, 20 of day and 20 of night, the last two of each a sunset or a sunrise. The clock is the
    /// phone's own clock counted from when this forest's first morning began, so it keeps running while the game is closed. Resting at a lit lantern
    /// moves that first morning back, straight to the next sunset or sunrise.
    /// </summary>
    public partial class RealmLevel
    {
        const float DayLong = 2400f, SunsetAt = 1080f, NightAt = 1200f, SunriseAt = 2280f, HalfTurn = 60f;      // seconds; the creatures swap in the middle of the sunset and the sunrise (HalfTurn)
        static double Now => (DateTime.UtcNow - new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        /// <summary>0 = morning, 1200 = full night.</summary>
        float Clock { get { double t = (Now - save.dayStart) % DayLong; return (float)(t < 0 ? t + DayLong : t); } }
        bool NightAtClock(float c) => c >= SunsetAt + HalfTurn && c < SunriseAt + HalfTurn;
        /// <summary>True from the middle of the sunset to the middle of the sunrise: the night creatures are out.</summary>
        bool Night { get; set; }
        /// <summary>Counts the nights, so things can happen once in each.</summary>
        int NightNumber => (int)Math.Floor((Now - save.dayStart) / DayLong);
        string RealmMusic => Night ? "NightForest" : "AncientForest"; bool musicTurn;

        void SetUpTime() { if (save.dayStart <= 0.0) { save.dayStart = Now; GameState.MarkDirty(); } Night = NightAtClock(Clock); MakeSkyIcons(); RealmLight.Clock(Clock); foreach (var l in lanterns) outLamps.Add(new Lamp { pos = new Vector3(l.area.lx, l.area.ly + 2f, l.area.lz), reach = 17f, color = new Color(1f, 0.66f, 0.3f), power = 0f }); outLamps.Add(meLamp); }
        void MoveClock(float to) { float c = Clock, on = to - c; if (on < 0f) on += DayLong; save.dayStart -= on; GameState.MarkDirty(); }

        void StepTime(float dt)
        {
            float c = Clock; if (place == Place.Out) { RealmLight.Clock(sceneClock >= 0f ? sceneClock : c); RealmLight.Mood(cam, mood); float g = 1f + 0.55f * RealmLight.Dark; still.SetFloat("_Glow", g); sway.SetFloat("_Glow", g); bob.SetFloat("_Glow", g); glowMat.SetFloat("_Glow", 1.1f + 0.1f * RealmLight.Dark); }
            for (int i = 0; i < lanterns.Count; i++) outLamps[i].power = lanterns[i].lit ? 0.34f * RealmLight.Dark : 0f; meLamp.pos = Me + Vector3.up * 2.2f; meLamp.power = 0.13f * RealmLight.Dark;
            bool quiet = drop == DropState.Off || drop == DropState.Leave, free = place == Place.Out && scene <= 0f && !results && quiet && bird == Bird.Off;
            float before = NightAtClock(c) ? SunriseAt + HalfTurn - c : SunsetAt + HalfTurn - c; if (free && !musicTurn && before > 0f && before < 7f) { musicTurn = true; fx.StopMusic(6f); }
            bool n = NightAtClock(c); if (n == Night) return; Night = n; musicTurn = false; if (free) fx.PlayMusic(RealmMusic, 5f); NightTurns();
        }
        /// <summary>The moment the day creatures go to sleep and the night ones wake, or the other way round.</summary>
        void NightTurns()
        {
            GameState.MarkDirty(); ShiftChange(); if (place != Place.Out || scene > 0f || results) return; if (Night) { fx.Play("Hoot", 0.5f); if (!save.sawNight) { save.sawNight = true; if (!Talking) { Say("Nyx", "It's getting dark. Listen... the forest isn't going to sleep. It's changing shifts."); Say("Flex", "Are those lights moving?"); } } else Toast("Night falls"); } else { fx.Play("Chime", 0.5f); Toast("Good morning"); }
        }

        // ---------------------------------------------------------------- resting at a lantern

        bool RestShown { get { if (playT < 10f || BeatOn || mode != Mode.Walk || place != Place.Out || fightT > 0f || Talking || drop != DropState.Off || inBlack != null || Loaded || walk.Velocity.magnitude > 0.6f || !walk.OnGround) return false; foreach (var l in lanterns) if (l.lit && (walk.Position - new Vector3(l.area.lx, l.area.ly, l.area.lz)).sqrMagnitude < 4.2f * 4.2f) return true; return false; } }
        bool ToSunset => Clock < SunsetAt || Clock >= SunriseAt;
        Rect RestBox => new Rect(W * 0.5f - 110f, H * (Wide ? 0.66f : 0.63f), 220f, 44f);
        void StepRest() { if (input.RestPressed && RestShown) Rest(); }
        void Rest()
        {
            bool evening = ToSunset; fx.Play("Chime", 0.6f); fx.StopMusic(0.4f); Through(() => { MoveClock((evening ? SunsetAt : SunriseAt) + HalfTurn - 12f); musicTurn = true; hearts = maxHearts; while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } SaveGuns(); GameState.Save(); Toast(evening ? "The sun is going down" : "The sun is coming up"); });
        }
        void RestHud() { if (!RestShown) return; var r = RestBox; bool e = ToSunset; Box(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), new Color(1f, 1f, 1f, 0.9f), 24f); Box(r, e ? new Color(0.30f, 0.28f, 0.62f, 0.97f) : new Color(0.86f, 0.52f, 0.2f, 0.97f), 22f); SkyIcon(e, new Vector2(r.x + 25f, r.center.y), 28f); button.fontSize = 15; Label(new Rect(r.x + 42f, r.y, r.width - 50f, r.height), e ? "Rest until sunset" : "Rest until sunrise", button, Color.white); }

        // ---------------------------------------------------------------- the small sun or moon that walks along the compass

        Texture2D sunPic, moonPic;
        void MakeSkyIcons()
        {
            const int N = 64; Texture2D T() => new Texture2D(N, N, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave }; sunPic = T(); moonPic = T(); var q = new Vector2(N / 2f, N / 2f);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - q; float d = p.magnitude, a = Mathf.Atan2(p.y, p.x), ray = 21f + 9f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 4f)), 1.6f); float s = Mathf.Clamp01(ray - d + 0.5f); sunPic.SetPixel(x, y, new Color(1f, Mathf.Lerp(0.66f, 0.88f, Mathf.Clamp01(19f - d)), Mathf.Lerp(0.18f, 0.42f, Mathf.Clamp01(19f - d)), s));
                float m = Mathf.Clamp01(27f - d + 0.5f) * Mathf.Clamp01((p - new Vector2(12f, 7f)).magnitude - 21f + 0.5f); moonPic.SetPixel(x, y, new Color(1f, 0.96f, 0.78f, m));
            }
            sunPic.Apply(); moonPic.Apply();
        }
        void SkyIcon(bool moon, Vector2 at, float size) { GUI.color = Color.white; GUI.DrawTexture(new Rect(at.x - size / 2f, at.y - size / 2f, size, size), moon ? moonPic : sunPic); }
        /// <summary>A thin line under the compass is the day or the night from beginning to end; the sun or moon stands where it is now.</summary>
        void SkyClock(Rect r)
        {
            float c = Clock; bool night = c >= NightAt; float k = (night ? c - NightAt : c) / NightAt, x0 = r.x + 13f, w = r.width - 26f, y = r.yMax - 1f; Box(new Rect(x0, y - 1.5f, w, 3f), new Color(1f, 1f, 1f, 0.28f), 2f); Color col = night ? new Color(0.72f, 0.78f, 1f, 0.9f) : new Color(1f, 0.8f, 0.35f, 0.9f); if (k > 0.02f) Box(new Rect(x0, y - 1.5f, w * k, 3f), col, 2f);
            var at = new Vector2(x0 + w * k, y); TouchHud.Disc(at.x, at.y, 8.5f, night ? new Color(0.13f, 0.16f, 0.36f, 0.95f) : new Color(0.35f, 0.6f, 0.9f, 0.95f), new Color(1f, 1f, 1f, 0f)); SkyIcon(night, at, night ? 13f : 16f);
        }

        // ---------------------------------------------------------------- warm light round lanterns and other night places

        /// <summary>Lamps in the open world; they only shine at night.</summary>
        readonly System.Collections.Generic.List<Lamp> outLamps = new System.Collections.Generic.List<Lamp>(); readonly Lamp meLamp = new Lamp { reach = 15f, color = new Color(0.72f, 0.86f, 1f) };
    }
}
