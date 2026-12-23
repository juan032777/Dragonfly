using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>The realm's daylight: a handful of colours every realm shader reads. Night will be another set of the same numbers.</summary>
    public static class RealmLight
    {
        public static readonly Quaternion SunTurn = Quaternion.Euler(48f, -35f, 0f);   // Tools/realm/paint.py painted the shade for this sun

        public static void Day(Camera cam, Light sun)
        {
            Color horizon = new Color(0.74f, 0.88f, 0.97f), zenith = new Color(0.20f, 0.52f, 0.92f), warm = new Color(1f, 0.93f, 0.78f);
            Set("_RealmSun", warm * 0.66f); Set("_RealmSkyLight", new Color(0.47f, 0.55f, 0.66f)); Set("_RealmGroundLight", new Color(0.31f, 0.35f, 0.32f)); Set("_RealmHorizon", horizon); Set("_RealmZenith", zenith);
            Vector3 d = -(SunTurn * Vector3.forward); Shader.SetGlobalVector("_RealmSunDir", d);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = horizon; RenderSettings.fogStartDistance = 260f; RenderSettings.fogEndDistance = 1500f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.6f, 0.66f, 0.7f);
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = horizon; cam.nearClipPlane = 0.25f; cam.farClipPlane = 1700f;
            sunLight = sun; sun.type = LightType.Directional; sun.color = warm; sun.intensity = 1.25f; sun.shadows = LightShadows.None; sun.transform.rotation = SunTurn;   // Flex and Nyx use Unity's own light
        }

        /// <summary>k = 1: the sky goes dim and greenish (a Light Drop). 0 = the normal day.</summary>
        public static void Mood(Camera cam, float k)
        {
            Color horizon = Color.Lerp(new Color(0.74f, 0.88f, 0.97f), new Color(0.30f, 0.46f, 0.46f), k); Set("_RealmGroundLight", new Color(0.31f, 0.35f, 0.32f)); Set("_RealmSun", new Color(1f, 0.93f, 0.78f) * Mathf.Lerp(0.66f, 0.26f, k)); Set("_RealmSkyLight", Color.Lerp(new Color(0.47f, 0.55f, 0.66f), new Color(0.33f, 0.45f, 0.47f), k)); Set("_RealmHorizon", horizon); Set("_RealmZenith", Color.Lerp(new Color(0.20f, 0.52f, 0.92f), new Color(0.06f, 0.17f, 0.24f), k)); RenderSettings.fogColor = horizon; cam.backgroundColor = horizon;
        }

        static Light sunLight;
        public static void Fog(float from, float to) { RenderSettings.fogStartDistance = from; RenderSettings.fogEndDistance = to; }
        public static void SunPower(float p) { if (sunLight != null) sunLight.intensity = p; RenderSettings.ambientLight = new Color(0.6f, 0.66f, 0.7f) * Mathf.Lerp(0.45f, 1f, p / 1.25f); }
        /// <summary>Inside a cave or a ship: no sun, soft light from everywhere, fog in the dark. Lamps do the rest (RealmInside.cs).</summary>
        public static void Inside(Camera cam, Color above, Color below, Color dark, float from, float to, float sun) { Set("_RealmSun", Color.black); Set("_RealmSkyLight", above); Set("_RealmGroundLight", below); Set("_RealmHorizon", dark); RenderSettings.fogColor = dark; cam.backgroundColor = dark; Fog(from, to); SunPower(sun); }

        static void Set(string name, Color c) => Shader.SetGlobalColor(name, c);
    }
}
