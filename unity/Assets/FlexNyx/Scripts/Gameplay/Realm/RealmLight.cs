using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The realm's light: a handful of colours every realm shader reads. Four sets of them (day, sunset, night, sunrise) are blended by the clock
    /// (RealmTime.cs), and a Light Drop mixes in its own. Night is blue moonlight, bright enough to play outdoors on a phone.
    /// </summary>
    public static class RealmLight
    {
        public static readonly Quaternion SunTurn = Quaternion.Euler(48f, -35f, 0f);   // Tools/realm/paint.py painted the shade for this sun; the moon stands in the same place

        struct Look
        {
            public Color sun, sky, ground, horizon, zenith, lamp, ambient; public float power, dark, stars, clouds;
            public static Look Mix(Look a, Look b, float k) => new Look { sun = Color.Lerp(a.sun, b.sun, k), sky = Color.Lerp(a.sky, b.sky, k), ground = Color.Lerp(a.ground, b.ground, k), horizon = Color.Lerp(a.horizon, b.horizon, k), zenith = Color.Lerp(a.zenith, b.zenith, k), lamp = Color.Lerp(a.lamp, b.lamp, k), ambient = Color.Lerp(a.ambient, b.ambient, k), power = Mathf.Lerp(a.power, b.power, k), dark = Mathf.Lerp(a.dark, b.dark, k), stars = Mathf.Lerp(a.stars, b.stars, k), clouds = Mathf.Lerp(a.clouds, b.clouds, k) };
        }
        static readonly Look DayLook = new Look { sun = new Color(1f, 0.93f, 0.78f) * 0.66f, sky = new Color(0.47f, 0.55f, 0.66f), ground = new Color(0.31f, 0.35f, 0.32f), horizon = new Color(0.74f, 0.88f, 0.97f), zenith = new Color(0.20f, 0.52f, 0.92f), lamp = new Color(1f, 0.93f, 0.78f), ambient = new Color(0.6f, 0.66f, 0.7f), power = 1.25f, clouds = 1f };
        static readonly Look SunsetLook = new Look { sun = new Color(0.86f, 0.46f, 0.26f) * 0.72f, sky = new Color(0.50f, 0.42f, 0.56f), ground = new Color(0.34f, 0.27f, 0.33f), horizon = new Color(1f, 0.62f, 0.42f), zenith = new Color(0.30f, 0.28f, 0.62f), lamp = new Color(1f, 0.66f, 0.42f), ambient = new Color(0.58f, 0.50f, 0.58f), power = 1.15f, dark = 0.35f, stars = 0.12f, clouds = 0.72f };
        static readonly Look NightLook = new Look { sun = new Color(0.50f, 0.66f, 1f) * 0.40f, sky = new Color(0.26f, 0.36f, 0.62f), ground = new Color(0.16f, 0.19f, 0.37f), horizon = new Color(0.17f, 0.30f, 0.58f), zenith = new Color(0.035f, 0.06f, 0.20f), lamp = new Color(0.62f, 0.76f, 1f), ambient = new Color(0.36f, 0.44f, 0.68f), power = 0.95f, dark = 1f, stars = 1f, clouds = 0.16f };
        static readonly Look SunriseLook = new Look { sun = new Color(1f, 0.70f, 0.56f) * 0.58f, sky = new Color(0.50f, 0.48f, 0.62f), ground = new Color(0.33f, 0.30f, 0.37f), horizon = new Color(1f, 0.76f, 0.68f), zenith = new Color(0.34f, 0.46f, 0.80f), lamp = new Color(1f, 0.80f, 0.68f), ambient = new Color(0.56f, 0.54f, 0.62f), power = 1.1f, dark = 0.3f, stars = 0.1f, clouds = 0.85f };
        static readonly Look DropLook = new Look { sun = new Color(1f, 0.93f, 0.78f) * 0.26f, sky = new Color(0.33f, 0.45f, 0.47f), ground = new Color(0.31f, 0.35f, 0.32f), horizon = new Color(0.30f, 0.46f, 0.46f), zenith = new Color(0.06f, 0.17f, 0.24f), lamp = new Color(1f, 0.93f, 0.78f), ambient = new Color(0.6f, 0.66f, 0.7f), power = 1.25f, clouds = 0.6f };
        static readonly Look StormDay = new Look { sun = new Color(0.80f, 0.88f, 1f) * 0.24f, sky = new Color(0.40f, 0.47f, 0.57f), ground = new Color(0.25f, 0.30f, 0.33f), horizon = new Color(0.42f, 0.53f, 0.64f), zenith = new Color(0.13f, 0.19f, 0.30f), lamp = new Color(0.80f, 0.90f, 1f), ambient = new Color(0.50f, 0.57f, 0.66f), power = 0.85f, clouds = 0.35f };
        static readonly Look StormNight = new Look { sun = new Color(0.50f, 0.66f, 1f) * 0.24f, sky = new Color(0.27f, 0.36f, 0.58f), ground = new Color(0.16f, 0.20f, 0.35f), horizon = new Color(0.16f, 0.25f, 0.44f), zenith = new Color(0.05f, 0.08f, 0.19f), lamp = new Color(0.62f, 0.76f, 1f), ambient = new Color(0.36f, 0.44f, 0.66f), power = 0.85f, dark = 1f, clouds = 0.12f };
        /// <summary>How much storm is in the sky (0-1), and the light of a lightning bolt (0-1). Set by RealmStorm.cs.</summary>
        public static float Storm, Flash;
        static Look now = DayLook; static float clock;
        /// <summary>0 = day, 1 = full night.</summary>
        public static float Dark => now.dark;

        public static void Day(Camera cam, Light sun)
        {
            Shader.SetGlobalVector("_RealmSunDir", -(SunTurn * Vector3.forward)); RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 260f; RenderSettings.fogEndDistance = 1500f; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.nearClipPlane = 0.25f; cam.farClipPlane = 1700f; sunLight = sun; sun.type = LightType.Directional; sun.shadows = LightShadows.None; sun.transform.rotation = SunTurn;   // Flex and Nyx use Unity's own light
            Clock(0f); Mood(cam, 0f);
        }

        /// <summary>The colours for this second of the 40 minutes (0 = morning, 1200 = night). Mood puts them on the screen.</summary>
        public static void Clock(float c)
        {
            clock = c; float K(float a, float b) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, c));
            now = c < 1080f ? DayLook : c < 1140f ? Look.Mix(DayLook, SunsetLook, K(1080f, 1140f)) : c < 1200f ? Look.Mix(SunsetLook, NightLook, K(1140f, 1200f)) : c < 2280f ? NightLook : c < 2340f ? Look.Mix(NightLook, SunriseLook, K(2280f, 2340f)) : Look.Mix(SunriseLook, DayLook, K(2340f, 2400f));
        }

        /// <summary>k = 1: the sky goes dim and greenish (a Light Drop). 0 = just the time of day.</summary>
        public static void Mood(Camera cam, float k)
        {
            var l = Storm <= 0f ? now : Look.Mix(now, Look.Mix(StormDay, StormNight, now.dark), Storm); if (k > 0f) l = Look.Mix(l, DropLook, k * (1f - 0.55f * now.dark)); if (Flash > 0f) { l.sky += new Color(0.34f, 0.42f, 0.55f) * Flash; l.horizon += new Color(0.20f, 0.26f, 0.34f) * Flash; l.ambient += new Color(0.3f, 0.36f, 0.45f) * Flash; l.power += 0.6f * Flash; } Set("_RealmSun", l.sun); Set("_RealmSkyLight", l.sky); Set("_RealmGroundLight", l.ground); Set("_RealmHorizon", l.horizon); Set("_RealmZenith", l.zenith); RenderSettings.fogColor = l.horizon; cam.backgroundColor = l.horizon; RenderSettings.ambientLight = l.ambient; if (sunLight != null) { sunLight.color = l.lamp; sunLight.intensity = l.power; }
            // The sun goes down in the west and comes up in the east. The moon crosses the sky slowly from east to west, low enough to be in the picture.
            bool moon = clock > 1172f && clock < 2318f; float low = clock < 1200f ? Mathf.InverseLerp(1185f, 1040f, clock) : Mathf.InverseLerp(2310f, 2400f, clock), side = clock < 1200f ? 1f : -1f, u = Mathf.InverseLerp(1172f, 2318f, clock); low = Mathf.SmoothStep(0f, 1f, low);
            var disc = moon ? Quaternion.Euler(-4f + 18.5f * Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.42f), Mathf.Lerp(-95f, 95f, u), 0f) : Quaternion.Euler(Mathf.Lerp(-6f, 48f, low), -35f + side * (side > 0f ? 118f : 58f) * (1f - low), 0f); Shader.SetGlobalVector("_RealmDisc", -(disc * Vector3.forward)); Shader.SetGlobalVector("_RealmNight", new Vector4(l.dark, l.stars * (1f - k), l.clouds, moon ? 1f : 0f));
        }

        static Light sunLight;
        public static void Fog(float from, float to) { RenderSettings.fogStartDistance = from; RenderSettings.fogEndDistance = to; }
        /// <summary>Inside a cave or a ship: no sun, soft light from everywhere, fog in the dark. Lamps do the rest (RealmInside.cs).</summary>
        public static void Inside(Camera cam, Color above, Color below, Color dark, float from, float to, float sun) { Set("_RealmSun", Color.black); Set("_RealmSkyLight", above); Set("_RealmGroundLight", below); Set("_RealmHorizon", dark); RenderSettings.fogColor = dark; cam.backgroundColor = dark; Fog(from, to); if (sunLight != null) { sunLight.intensity = sun; sunLight.color = DayLook.lamp; } RenderSettings.ambientLight = DayLook.ambient * Mathf.Lerp(0.45f, 1f, sun / 1.25f); }

        static void Set(string name, Color c) => Shader.SetGlobalColor(name, c);
    }
}
