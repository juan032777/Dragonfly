using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Light for Flex, Nyx and the guns: a small painted sky for metal to reflect, a soft light from behind that follows the camera, and a
    /// bloom so glowing things glow. The bloom switches itself off if the phone gets slow.
    /// </summary>
    public class RealmShine
    {
        readonly Camera cam; readonly Light rim; readonly Volume volume; readonly UniversalAdditionalCameraData data; float slow; bool wanted = true;
        /// <summary>Turned off by itself because the game was running slowly.</summary>
        public bool TooSlow { get; private set; }
        public bool Glow { get => wanted && !TooSlow; set { wanted = value; TooSlow = false; slow = 0f; Apply(); } }

        public RealmShine(Camera cam, Transform parent, bool glow)
        {
            this.cam = cam; data = cam.GetUniversalAdditionalCameraData(); cam.allowHDR = true;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = Sky(); RenderSettings.reflectionIntensity = 1f;
            rim = new GameObject("Light from behind").AddComponent<Light>(); rim.transform.SetParent(parent, false); rim.type = LightType.Directional; rim.color = new Color(0.80f, 0.94f, 1f); rim.intensity = 1.5f; rim.shadows = LightShadows.None; rim.renderMode = LightRenderMode.ForcePixel;
            var go = new GameObject("Bloom"); go.transform.SetParent(parent, false); volume = go.AddComponent<Volume>(); volume.isGlobal = true; var p = ScriptableObject.CreateInstance<VolumeProfile>(); var b = p.Add<Bloom>(true);
            b.threshold.Override(1.2f); b.intensity.Override(0.55f); b.scatter.Override(0.6f); b.highQualityFiltering.Override(false); b.downscale.Override(BloomDownscaleMode.Quarter); b.maxIterations.Override(4); volume.sharedProfile = p; wanted = glow; Apply();
        }
        void Apply() { data.renderPostProcessing = Glow; volume.enabled = Glow; }

        /// <summary>Once a frame, after the camera has moved.</summary>
        public void Step(float fps, float mood, float dark)
        {
            var e = cam.transform.eulerAngles; rim.transform.rotation = Quaternion.Euler(28f, e.y + 162f, 0f); rim.intensity = Mathf.Lerp(Mathf.Lerp(1.5f, 1.35f, dark), 1.1f, mood); rim.color = Color.Lerp(Color.Lerp(new Color(0.80f, 0.94f, 1f), new Color(0.50f, 0.68f, 1f), dark), new Color(0.45f, 1f, 0.65f), mood); RenderSettings.reflectionIntensity = Mathf.Lerp(Mathf.Lerp(1f, 0.6f, dark), 0.55f, mood);
            if (!Glow || Time.timeSinceLevelLoad < 8f) return; slow = fps < 42f ? slow + Time.unscaledDeltaTime : Mathf.Max(0f, slow - Time.unscaledDeltaTime); if (slow > 4f) { TooSlow = true; Apply(); }
        }

        /// <summary>The sky as metal sees it: bright above, white at the horizon, a warm sun, green ground.</summary>
        static Cubemap Sky()
        {
            const int N = 64; var c = new Cubemap(N, TextureFormat.RGBA32, true) { name = "Realm reflections", filterMode = FilterMode.Trilinear }; Vector3 sun = -(RealmLight.SunTurn * Vector3.forward); var px = new Color[N * N];
            for (int f = 0; f < 6; f++)
            {
                for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
                {
                    float u = 2f * (x + 0.5f) / N - 1f, v = 1f - 2f * (y + 0.5f) / N; Vector3 d = f == 0 ? new Vector3(1f, v, -u) : f == 1 ? new Vector3(-1f, v, u) : f == 2 ? new Vector3(u, 1f, -v) : f == 3 ? new Vector3(u, -1f, v) : f == 4 ? new Vector3(u, v, 1f) : new Vector3(-u, v, -1f); d.Normalize();
                    Color sky = Color.Lerp(new Color(0.93f, 0.97f, 1f), new Color(0.22f, 0.50f, 0.88f), Mathf.Pow(Mathf.Clamp01(d.y), 0.55f)), land = Color.Lerp(new Color(0.42f, 0.50f, 0.30f), new Color(0.13f, 0.20f, 0.10f), Mathf.Clamp01(-d.y * 1.6f)); var q = Color.Lerp(land, sky, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.05f, 0.05f, d.y)));
                    // A tree line and two soft clouds, so there is something to see sliding over the armour.
                    float a = Mathf.Atan2(d.x, d.z), trees = 0.05f + 0.06f * Mathf.Abs(Mathf.Sin(a * 5f) * Mathf.Sin(a * 3f + 1f)); if (d.y > 0f && d.y < trees) q = Color.Lerp(new Color(0.12f, 0.24f, 0.12f), q, Mathf.InverseLerp(trees - 0.03f, trees, d.y)); float cloud = Mathf.Exp(-Mathf.Pow((d.y - 0.38f) / 0.10f, 2f)) * Mathf.Clamp01(Mathf.Sin(a * 2f + 0.6f) * 1.4f); q = Color.Lerp(q, Color.white, cloud * 0.8f);
                    float s = Vector3.Dot(d, sun); q = Color.Lerp(q, new Color(1f, 0.96f, 0.82f), Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.86f, 0.97f, s))); q.a = 1f; px[y * N + x] = q;
                }
                c.SetPixels(px, (CubemapFace)f);
            }
            c.Apply(true, true); return c;
        }
    }
}
