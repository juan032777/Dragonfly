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
            sun.type = LightType.Directional; sun.color = warm; sun.intensity = 1.25f; sun.shadows = LightShadows.None; sun.transform.rotation = SunTurn;   // Flex and Nyx use Unity's own light
        }

        static void Set(string name, Color c) => Shader.SetGlobalColor(name, c);
    }
}
