using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The opening of the game (claude/opening-and-logo.md): the logo film, the live title screen and the main menu, all in one small piece of forest.
    /// This file has the forest, Nyx, the camera and the order of things; the buttons and pages are in TitleMenu.cs. Layout and colours come from the
    /// approved picture (Tools/art/opening/title.jpg and title_scripts/bg.py: the same hill, path and tree places).
    /// </summary>
    public partial class TitleScreen : MonoBehaviour
    {
        /// <summary>The logo film plays once each time the game is opened, not when coming back here.</summary>
        static bool opened;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetForPlay() { opened = false; }
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int FlexFilmDone(); [System.Runtime.InteropServices.DllImport("__Internal")] static extern void FlexTitleReady(); [System.Runtime.InteropServices.DllImport("__Internal")] static extern float FlexSafeTop();
#else
        static float FlexSafeTop() => Mathf.Max(0f, Screen.height - Screen.safeArea.yMax);
#endif
        enum Step { Film, Title, Menu, Leaving } Step step; float t, menuK, shineT = 9f, black = 1f, safeTop, safeNext; bool landed; int drawn; System.Action leaveTo; string leaveScene;
        Camera cam; LevelFx fx; RealmShine shine; PropSet props; Material still, sway, bob, skyMat, letterMat; Transform nyxView, letters, skyBall; CharacterRig nyx, rider, flexBig; Transform flexStand; float fps = 60f; Vector3 leaveFrom; float leaveYaw;
#if !UNITY_WEBGL || UNITY_EDITOR
        OpeningFilm film;
#endif

        static float Hill(float x, float z) => 0.55f * (Mathf.Sin(x * 0.17f + z * 0.11f) + 0.6f * Mathf.Sin(x * 0.31f - z * 0.23f + 2f)) * Mathf.Clamp01((z - 4f) / 14f) + 0.06f * Mathf.Sin(x * 1.3f + z * 1.7f) + Mathf.Max(0f, Mathf.Abs(x) - 3f) * 0.10f;
        static float PathX(float z) => 1.6f * Mathf.Sin(z * 0.12f);
        static bool Wide => Screen.width > Screen.height;

        void Awake()
        {
            Application.targetFrameRate = 60; Time.timeScale = 1f; SaveOnPause.InMenu = true; fx = gameObject.AddComponent<LevelFx>(); cam = Camera.main; if (cam == null) { var g = new GameObject("Main Camera") { tag = "MainCamera" }; cam = g.AddComponent<Camera>(); g.AddComponent<AudioListener>(); }
            Texture2D Raw(string name, TextureFormat f, int size, FilterMode filter, TextureWrapMode wrap) { var x = new Texture2D(size, size, f, false, f == TextureFormat.R8) { filterMode = filter, wrapMode = wrap }; x.LoadRawTextureData(Resources.Load<TextAsset>("Realm/" + name).bytes); x.Apply(false); return x; }
            var pal = Raw("Palette", TextureFormat.RGBA32, 32, FilterMode.Point, TextureWrapMode.Clamp); var glow = Raw("PaletteGlow", TextureFormat.RGBA32, 32, FilterMode.Point, TextureWrapMode.Clamp); Material Lit(float a, float b) { var m = new Material(Resources.Load<Material>("Realm/RealmLit")) { enableInstancing = true }; m.SetTexture("_BaseMap", pal); m.SetTexture("_GlowMap", glow); m.SetFloat("_Sway", a); m.SetFloat("_Bob", b); m.SetFloat("_Glow", 1.3f); return m; }
            still = Lit(0f, 0f); sway = Lit(1f, 0f); bob = Lit(0f, 1f); props = PropSet.Load("realm");
            var sun = new GameObject("Dusk light").AddComponent<Light>(); sun.transform.SetParent(transform, false); RealmLight.Day(cam, sun); RealmLight.Storm = RealmLight.Flash = 0f; var haze = new Color(0.52f, 0.33f, 0.56f); RealmLight.Inside(cam, new Color(0.52f, 0.46f, 0.72f), new Color(0.30f, 0.27f, 0.36f), haze, 14f, 92f, 1f); Shader.SetGlobalColor("_RealmSun", new Color(1f, 0.62f, 0.38f) * 0.42f); Shader.SetGlobalVector("_RealmSunDir", new Vector3(-0.35f, 0.62f, -0.70f)); Shader.SetGlobalVector("_RealmFade", Vector4.zero); Shader.SetGlobalVector("_RealmStorm", Vector4.zero); Shader.SetGlobalVector("_RealmOut", Vector4.zero); Shader.SetGlobalFloat("_RealmLamps", 4f);
            sun.color = new Color(1f, 0.88f, 0.74f); sun.intensity = 1.25f; sun.transform.rotation = Quaternion.Euler(34f, 22f, 0f); RenderSettings.ambientLight = new Color(0.44f, 0.40f, 0.58f);
            var at = new[] { new Vector4(PathX(20f), 2.5f, 20f, 1f / 16f), new Vector4(-4.6f, 2.2f, 4f, 1f / 8f), new Vector4(5f, 2.2f, 6f, 1f / 8f), new Vector4(0.4f, 1.2f, -8f, 1f / 6f), Vector4.zero, Vector4.zero }; var col = new Vector4[] { new Color(1f, 0.72f, 0.36f) * 1.7f, new Color(0.35f, 0.95f, 1f) * 1.2f, new Color(0.35f, 0.95f, 1f) * 1.2f, new Color(0.75f, 0.55f, 1f) * 0.8f, Vector4.zero, Vector4.zero }; Shader.SetGlobalVectorArray("_RealmLamp", at); Shader.SetGlobalVectorArray("_RealmLampColor", col);
            shine = new RealmShine(cam, transform, true); BuildForest(); BuildSky(); BuildRiders(); foreach (var p in new[] { "Pop", "Boom", "Flap", "Whoosh", "Star" }) fx.Play(p, 0f);
            Place(); if (opened) Begin(); else { opened = true; step = Step.Film;
#if !UNITY_WEBGL || UNITY_EDITOR
                film = gameObject.AddComponent<OpeningFilm>();
#endif
            }
        }
        void OnDestroy() { SaveOnPause.InMenu = false; Shader.SetGlobalFloat("_RealmLamps", 0f); Shader.SetGlobalVector("_RealmSunDir", -(RealmLight.SunTurn * Vector3.forward)); GameState.SaveIfDirty(); }

        // ---------------------------------------------------------------- the forest

        class Many { public Mesh mesh; public Matrix4x4 local; public Material m; public readonly List<Matrix4x4> at = new List<Matrix4x4>(); public Matrix4x4[] all, wide; } readonly Dictionary<string, Many> many = new Dictionary<string, Many>();
        void Put(string model, float x, float y, float z, float yaw, float size, Material m) { if (!many.TryGetValue(model, out var k)) { k = new Many { m = m }; if (!RealmPlants.Get(props, model, out k.mesh, out k.local)) return; many[model] = k; } k.at.Add(Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(0f, yaw, 0f), Vector3.one * size) * k.local); }
        void BuildForest()
        {
            var r = new System.Random(9); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); string Pick(params string[] s) => s[r.Next(s.Length)];
            // The ground: grass green, and a path of trodden earth with flat stones.
            var s_ = new RealmLevel.Soup(); var zs = new List<float>(); for (float z = -15f; z < 95f; z += z < 12f ? 0.9f : z < 35f ? 2f : 5f) zs.Add(z); var xs = new List<float>(); for (float x = -70f; x <= 70.1f; x += Mathf.Abs(x) < 9.5f ? 1.05f : 6f) xs.Add(x);
            for (int j = 0; j + 1 < zs.Count; j++) for (int i = 0; i + 1 < xs.Count; i++) { Vector3 P(int a, int b) => new Vector3(xs[a], Hill(xs[a], zs[b]), zs[b]); int c = R(0f, 1f) < 0.5f ? 31 : 32; float sh = R(0.6f, 1.6f); s_.Tri(P(i, j), P(i, j + 1), P(i + 1, j + 1), c, sh); s_.Tri(P(i, j), P(i + 1, j + 1), P(i + 1, j), c, sh); }
            float W(float z, float o) => 1.05f + 0.16f * Mathf.Sin(z * 0.9f + o) + 0.08f * Mathf.Sin(z * 2.3f + o); for (float z = -13f; z < 34f; z += 0.5f) for (int k = 0; k < 4; k++) { Vector3 P(int q, float zz) { float f = (q - 2) * 0.5f, x = PathX(zz) + f * W(zz, f < 0f ? 0f : 9f); return new Vector3(x, Hill(x, zz) + (q == 0 || q == 4 ? 0.02f : 0.07f), zz); } int c = 80; float sh = R(0.6f, 1.45f); s_.Tri(P(k, z), P(k, z + 0.5f), P(k + 1, z + 0.5f), c, sh); s_.Tri(P(k, z), P(k + 1, z + 0.5f), P(k + 1, z), c, sh); }
            for (int i = 0; i < 60; i++) { float z = -10.6f + i * 0.55f, x = PathX(z) + R(-0.7f, 0.7f), q = R(0.14f, 0.30f), y = Hill(x, z) + 0.06f, turn = R(0f, 6f); for (int k = 0; k < 7; k++) { float a = turn + k * 0.8976f, b = a + 0.8976f; Vector3 A = new Vector3(x + Mathf.Cos(a) * q, y + 0.07f, z + Mathf.Sin(a) * q), B = new Vector3(x + Mathf.Cos(b) * q, y + 0.07f, z + Mathf.Sin(b) * q); s_.Tri(new Vector3(x, y + 0.075f, z), B, A, 58, 1.4f); s_.Tri(A, B, new Vector3(B.x * 1.0f, y - 0.05f, B.z), 56, 1f); s_.Tri(A, new Vector3(B.x, y - 0.05f, B.z), new Vector3(A.x, y - 0.05f, A.z), 56, 1f); } }
            var g = new GameObject("Forest floor"); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = s_.Bake("Forest floor"); g.AddComponent<MeshRenderer>().sharedMaterial = still;
            for (int i = 0; i < 1500; i++) { float z = i < 900 ? R(-10.5f, 8f) : R(6f, 30f), x = R(-9f - Mathf.Max(0f, z) * 0.3f, 9f + Mathf.Max(0f, z) * 0.3f); if (Mathf.Abs(x - PathX(z)) > 1.15f) Put("Grass", x, Hill(x, z) - 0.03f, z, R(0f, 360f), R(0.5f, 1.2f), sway); }
            for (int i = 0; i < 130; i++) { float z = R(-9f, 24f), x = R(-9f, 9f); string n = Pick("Flowers", "Fern", "GlowCluster", "GlowCluster", "Fern"); if (Mathf.Abs(x - PathX(z)) > 1.5f) Put(n, x, Hill(x, z) - 0.03f, z, R(0f, 360f), R(0.6f, 1.1f), n == "GlowCluster" ? still : sway); }
            foreach (var p in new[] { new Vector3(-2.5f, 0f, -7.6f), new Vector3(2.7f, 0f, -7.0f), new Vector3(-2.2f, 0f, -4.4f), new Vector3(3.1f, 0f, -3.2f) }) Put("GlowCluster", p.x, Hill(p.x, p.z) - 0.03f, p.z, p.x * 90f, 1.1f, still);
            foreach (var p in new[] { new Vector3(-8.5f, 1.25f, 9f), new Vector3(8.7f, 1.3f, 8f), new Vector3(-10f, 1.5f, 16f), new Vector3(10.5f, 1.5f, 17f), new Vector3(-13f, 1.7f, 25f), new Vector3(13f, 1.8f, 27f), new Vector3(-14f, 1.4f, 6f), new Vector3(15f, 1.5f, 5f), new Vector3(-19f, 1.6f, 13f), new Vector3(20f, 1.6f, 14f) }) Put(p.x < 0f ? "Oak" : "Pine", p.x, Hill(p.x, p.z) - 0.4f, p.z, p.x * 47f, p.y, still);
            for (int i = 0; i < 130; i++) { float z = R(30f, 78f), x = R(-60f, 60f); if (Mathf.Abs(x) > 4f + z * 0.05f) Put(Pick("Oak_Far", "Pine_Far", "Pine_Far", "MoonPurple_Far", "MoonBlue_Far"), x, Hill(x, z) - 0.6f, z, R(0f, 360f), R(0.9f, 1.6f), still); }
            foreach (var p in new[] { new Vector3(-4.6f, 0f, 5f), new Vector3(5.0f, 0f, 7f), new Vector3(-6f, 0f, 13f), new Vector3(9.5f, 0f, 3f) }) Put("ShroomCyan", p.x, Hill(p.x, p.z) - 0.2f, p.z, p.x * 40f, 0.45f, still); var mothy = new Material(bob) { enableInstancing = true }; mothy.SetTexture("_BaseMap", RealmLevel.MothColours(0)); mothy.SetTexture("_GlowMap", RealmLevel.MothColours(1)); for (int i = 0; i < 9; i++) { float z = R(-6f, 12f); Put("MothTiny", PathX(z) + R(-5f, 5f), R(1.2f, 4.2f), z, R(0f, 360f), 0.5f, mothy); }
            foreach (var k in many.Values) { k.all = k.at.ToArray(); k.wide = k.all; } /* sideways the moon stands on the right: the near pines there step out of its way */ if (many.TryGetValue("Pine", out var pines)) pines.wide = System.Array.FindAll(pines.all, a => { Vector4 c = a.GetColumn(3); return c.x > 17f || c.z > 40f; });
        }
        void DrawForest() { var box = new Bounds(Vector3.zero, Vector3.one * 500f); foreach (var k in many.Values) { var all = Wide ? k.wide : k.all; for (int i = 0; i < all.Length; i += 500) Graphics.RenderMeshInstanced(new RenderParams(k.m) { worldBounds = box, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, k.mesh, 0, all, Mathf.Min(500, all.Length - i), i); } }

        void BuildSky()
        {
            var noise = new Texture2D(256, 256, TextureFormat.R8, false, true) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat }; noise.LoadRawTextureData(Resources.Load<TextAsset>("Realm/Noise").bytes); noise.Apply(false); skyMat = new Material(Resources.Load<Shader>("Realm/TitleSky")); skyMat.SetTexture("_Noise", noise);
            skyBall = new GameObject("Sky").transform; skyBall.SetParent(transform, false); skyBall.gameObject.AddComponent<MeshFilter>().sharedMesh = Hub.HubArt.LowSphere(20, 12); skyBall.gameObject.AddComponent<MeshRenderer>().sharedMaterial = skyMat; skyBall.localScale = Vector3.one * 600f; cam.farClipPlane = 800f;
            var pic = new Texture2D(2, 2, TextureFormat.RGBA32, true); pic.LoadImage(Resources.Load<TextAsset>("Realm/TitleLetters").bytes); pic.wrapMode = TextureWrapMode.Clamp; pic.filterMode = FilterMode.Trilinear; letterMat = new Material(Resources.Load<Shader>("Realm/TitleLetters")); letterMat.SetTexture("_MainTex", pic); letters = new GameObject("Letters").transform; letters.SetParent(cam.transform, false);
            float a = 681f / 1080f / 2f; var m = new Mesh { vertices = new[] { new Vector3(-0.5f, -a, 0f), new Vector3(-0.5f, a, 0f), new Vector3(0.5f, a, 0f), new Vector3(0.5f, -a, 0f) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; m.bounds = new Bounds(Vector3.zero, Vector3.one * 4f); letters.gameObject.AddComponent<MeshFilter>().sharedMesh = m; letters.gameObject.AddComponent<MeshRenderer>().sharedMaterial = letterMat; letters.gameObject.SetActive(false);
        }

        const float Long = 3.53f, Span = 4.05f;
        void BuildRiders()
        {
            nyxView = new GameObject("Nyx and Flex").transform; nyxView.SetParent(transform, false); nyx = CharacterRig.SpawnNyx(nyxView, Long, Vector3.forward, true); if (nyx != null) { rider = CharacterRig.SeatRider(nyx, true); nyx.Play("Hover", 0f); } nyx?.Brighten(1.35f); rider?.Brighten(1.7f);
            flexStand = new GameObject("Flex, for his outfits").transform; flexStand.SetParent(transform, false); flexBig = CharacterRig.SpawnFlex(flexStand, 2f, Vector3.forward, true); flexBig?.Brighten(1.7f); flexBig?.Play("Idle", 0f); flexStand.gameObject.SetActive(false);
        }

        // ---------------------------------------------------------------- where everything stands on the screen

        /// <summary>u, v: 0 to 1 from the left and from the top. wide: as a share of the picture's width.</summary>
        struct Spot { public Vector2 at; public float wide; public static Spot Mix(Spot a, Spot b, float k) => new Spot { at = Vector2.Lerp(a.at, b.at, k), wide = Mathf.Lerp(a.wide, b.wide, k) }; }
        static Spot S_(float u, float v, float w) => new Spot { at = new Vector2(u, v), wide = w };
        float Tall => Screen.height / (float)Screen.width;
        void Spots(out Spot nyxAt, out Spot lettersAt, out Spot moonAt)
        {
            float k = Mathf.SmoothStep(0f, 1f, menuK); if (Wide)
            {
                float a = 1f / Tall; lettersAt = Spot.Mix(S_(0.275f, 0.46f, Mathf.Min(0.50f, 1.18f / a)), S_(0.25f, 0.17f, Mathf.Min(0.27f, 0.56f / a)), k); nyxAt = Spot.Mix(S_(0.755f, 0.42f, Mathf.Min(0.46f, 1.05f / a)), S_(0.78f, 0.43f, Mathf.Min(0.42f, 0.95f / a)), k); moonAt = Spot.Mix(S_(0.755f, 0.42f, 0.74f / a), S_(0.78f, 0.42f, 0.74f / a), k);
            }
            else
            {
                float h = Tall, down = 0.03f + 0.32f * Mathf.Max(0f, h - 1.778f), n = Mathf.Max(0f, safeTop / Screen.width - 0.10f) + down; lettersAt = Spot.Mix(S_(0.5f, (0.86f + n) / h, 0.97f), S_(0.5f, (0.235f + n) / h, 0.60f), k); nyxAt = Spot.Mix(S_(0.5f, (0.485f + n) / h, 0.92f), S_(0.5f, (0.70f + n) / h, 0.74f), k); moonAt = Spot.Mix(S_(0.5f, (0.385f + n) / h, 0.556f), S_(0.5f, (0.66f + n) / h, 0.60f), k);
            }
        }
        float HalfW => Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Tall;
        Vector3 On(Vector2 uv, float far) { float hw = HalfW, hh = hw * Tall; return cam.transform.TransformPoint(new Vector3((uv.x * 2f - 1f) * hw * far, (1f - uv.y * 2f) * hh * far, far)); }

        void Place()
        {
            // The camera: upright it always sees as wide as the picture (45.7 degrees), sideways as high as looks good.
            cam.fieldOfView = Wide ? 50f : 2f * Mathf.Atan(0.4219f * Tall) * Mathf.Rad2Deg; float k = Mathf.SmoothStep(0f, 1f, menuK), sway_ = Mathf.Sin(Time.time * 0.23f); Vector3 eye = new Vector3(0.12f * sway_, 2.1f - 0.15f * k, -12f + 1.6f * k), look = new Vector3(0f, Wide ? 7.0f : 9.4f, 20f); if (step == Step.Leaving) { LeaveCamera(ref eye, ref look); }
            cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); skyBall.position = eye;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f); fps = Mathf.Lerp(fps, 1f / Mathf.Max(0.001f, Time.unscaledDeltaTime), 0.04f); if (Time.unscaledTime > safeNext) { safeNext = Time.unscaledTime + 1f; safeTop = FlexSafeTop(); } t += dt; drawn++;
            if (step == Step.Film) { bool done;
#if UNITY_WEBGL && !UNITY_EDITOR
                if (drawn == 6) FlexTitleReady(); done = drawn > 6 && FlexFilmDone() != 0;
#else
                done = film.Done;
#endif
                if (done) Begin(); }
            if (step == Step.Title && t > 2.6f && Tapped()) ToMenu(); menuK = Mathf.MoveTowards(menuK, step == Step.Menu || step == Step.Leaving ? 1f : 0f, dt / 0.9f); black = step == Step.Leaving ? Mathf.InverseLerp(1.7f, 2.5f, t) : step == Step.Film ? 1f : Mathf.Max(0f, 1f - t / 0.7f);
            Place(); StepRiders(dt); StepLetters(dt); if (Mathf.Repeat(Time.time, 0.09f) < dt) fx.Mote(new Vector3(Random.Range(-9f, 9f), Random.Range(0.3f, 8f), Random.Range(-7f, 22f)), new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.05f, 0.25f), 0f), new Color(1f, 0.82f, 0.42f), Random.Range(0.10f, 0.22f), 4f);
            DrawForest(); shine.Step(fps, 0f, 0.6f); if (step == Step.Leaving && t > 2.6f && leaveTo != null) { var go = leaveTo; leaveTo = null; go(); }
        }
        void Begin() { if (Movies.MovieNight.BackToList) { Movies.MovieNight.BackToList = false; landed = true; letters.gameObject.SetActive(true); step = Step.Menu; menuK = 1f; page = Page.Movies; pageT = 0f; t = 9f; fx.PlayMusic("BoltsLullaby", 0.4f); return; } step = Step.Title; t = 0f; landed = false; fx.PlayMusic("BoltsLullaby", 0.4f); }
        void ToMenu() { step = Step.Menu; page = Page.Main; pageT = 0f; fx.Play("Chime", 0.6f); nyx?.Face("Happy", 1f); if (!landed) { landed = true; letters.gameObject.SetActive(true); } }
        static bool Tapped() { foreach (var q in Touchscreen.current != null ? Touchscreen.current.touches : default) if (q.press.wasPressedThisFrame) return true; return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame) || Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.startButton.wasPressedThisFrame); }

        // ---------------------------------------------------------------- Nyx and Flex

        void StepRiders(float dt)
        {
            Spots(out var n, out _, out var moon); float hw = HalfW; Vector3 m = (On(moon.at, 100f) - cam.transform.position).normalized; if (step != Step.Leaving) skyMat.SetVector("_Moon", new Vector4(m.x, m.y, m.z, moon.wide * hw * Mathf.Abs(Vector3.Dot(cam.transform.forward, m))));
            bool looks = step == Step.Menu && page == Page.Outfits; if (flexStand.gameObject.activeSelf != (looks && outfitFlex)) { flexStand.gameObject.SetActive(looks && outfitFlex); flexBig?.Play("Idle", 0f); } bool ride = !(looks && outfitFlex); if (nyxView.gameObject.activeSelf != ride) { nyxView.gameObject.SetActive(ride); nyx?.Play("Hover", 0f); rider?.Play("Ride", 0f); }
            if (looks) { rider?.SetVisible(false); var at = Wide ? new Vector2(0.78f, 0.52f) : new Vector2(0.5f, 0.30f); spin += 32f * dt; if (outfitFlex) { float high = Wide ? 0.66f : 0.33f, far = 2f / (high * 2f * hw * Tall); flexStand.SetPositionAndRotation(On(at, far) - cam.transform.up * 1.0f, Quaternion.Euler(0f, 180f + spin, 0f)); } else { float far = 4.4f / ((Wide ? 0.42f : 0.95f) * 2f * hw); nyxView.SetPositionAndRotation(On(at, far) + Vector3.up * 0.08f * Mathf.Sin(Time.time * 1.7f), Quaternion.Euler(-4f, 180f + spin, 0f)); } return; }
            rider?.SetVisible(true); float d = Span / (n.wide * 2f * hw), b = Time.time; Vector3 spot = On(n.at, d) + cam.transform.up * (0.13f * Mathf.Sin(b * 1.5f)) + cam.transform.right * (0.10f * Mathf.Sin(b * 0.8f)); Quaternion face = Quaternion.LookRotation(cam.transform.position - spot, cam.transform.up) * Quaternion.Euler(-7f + 2.5f * Mathf.Sin(b * 1.5f + 1f), 4f * Mathf.Sin(b * 0.6f), 3f * Mathf.Sin(b * 0.8f + 0.5f));
            if (step == Step.Film) { nyxView.position = Vector3.up * -90f; return; }
            if (step == Step.Leaving) { float u = Mathf.SmoothStep(0f, 1f, t / 0.8f), v = Mathf.Max(0f, t - 0.35f); Vector3 go = leaveFrom + Vector3.up * (1.2f * v) + new Vector3(PathX(leaveFrom.z + 11f * v * v) - PathX(leaveFrom.z), 0f, 11f * v * v); nyxView.SetPositionAndRotation(go, Quaternion.Euler(-10f * u, Mathf.Lerp(leaveYaw, leaveYaw - 180f, u), 24f * Mathf.Sin(u * Mathf.PI))); nyx?.Play("Fly", 0.2f, 1.6f); return; }
            // The way in: she comes from the top right, where she left the film, swings round behind and stops in front of the moon.
            float w = Mathf.Clamp01(t / 1.9f), e = 1f - Mathf.Pow(1f - w, 3f); if (w < 1f && step == Step.Title) { Vector3 from = On(new Vector2(1.45f, -0.25f), d * 0.75f), by = On(new Vector2(0.15f, 0.05f), d * 1.9f); Vector3 p = (1f - e) * (1f - e) * from + 2f * e * (1f - e) * by + e * e * spot; nyxView.SetPositionAndRotation(p, Quaternion.Slerp(Quaternion.LookRotation(by - from) * Quaternion.Euler(0f, 0f, 40f), face, Mathf.SmoothStep(0f, 1f, (w - 0.25f) / 0.6f))); nyx?.Play("Fly", 0.1f, 1.7f); if (t - dt < 0.05f) fx.Play("Whoosh", 0.8f); if (Mathf.Repeat(t, 0.03f) < dt) fx.Mote(p + Random.insideUnitSphere * 0.7f, Vector3.zero, Random.value < 0.5f ? new Color(1f, 0.8f, 0.4f) : new Color(0.7f, 0.5f, 1f), 0.3f, 0.9f); }
            else { nyxView.SetPositionAndRotation(spot, face); nyx?.Play("Hover", 0.35f); } rider?.Play("Ride", 0.12f);
        }

        // ---------------------------------------------------------------- the letters

        void StepLetters(float dt)
        {
            Spots(out _, out var l, out _); float at = 1.55f, drop = Mathf.Clamp01((t - at) / 0.38f); bool on = step == Step.Menu || step == Step.Leaving || step == Step.Title && t > at; if (letters.gameObject.activeSelf != on) letters.gameObject.SetActive(on); if (!on) return;
            if (step == Step.Title && !landed && drop >= 1f) { landed = true; shineT = 0f; fx.Play("Boom", 0.35f, 0f); fx.Play("Pop", 0.5f); nyx?.Face("Happy", 0.8f); for (int i = 0; i < 26; i++) fx.Mote(On(l.at + new Vector2(Random.Range(-0.45f, 0.45f) * l.wide, 0.31f * l.wide / Tall), 5f), new Vector3(Random.Range(-1f, 1f), Random.Range(-0.2f, 0.8f), 0f), new Color(1f, 0.82f, 0.5f), 0.12f, 1.1f); }
            shineT += dt; if (shineT > 8f) shineT = 0f; letterMat.SetFloat("_Shine", landed ? Mathf.Lerp(-0.2f, 1.6f, shineT / 1.3f) : -1f); float fall = 1f - drop, hit = landed && step == Step.Title ? Mathf.Exp(-(t - at - 0.38f) * 7f) * Mathf.Sin((t - at - 0.38f) * 26f) : 0f; Vector2 p = l.at - new Vector2(0f, fall * fall * 0.75f); float hw = HalfW, far = 1.2f, size = l.wide * 2f * hw * far;
            bool small = step == Step.Menu && page != Page.Main && !Wide; letterK = Mathf.MoveTowards(letterK, small || step == Step.Leaving ? 0f : 1f, dt * 4f); letterMat.SetFloat("_Alpha", Mathf.Clamp01(drop * 2f) * letterK); letters.position = On(p, far); letters.rotation = cam.transform.rotation; letters.localScale = new Vector3(size * (1f + 0.02f * hit), size * (1f - 0.05f * hit), 1f);
        }
        float letterK = 1f;

        // ---------------------------------------------------------------- going in

        /// <summary>Nyx turns, the camera follows her down the path, and it fades into what comes next.</summary>
        void Leave(System.Action then) { if (step == Step.Leaving) return; leaveTo = then; leaveFrom = nyxView.position; leaveYaw = nyxView.eulerAngles.y; if (!nyxView.gameObject.activeSelf) nyxView.gameObject.SetActive(true); rider?.SetVisible(true); step = Step.Leaving; t = 0f; fx.Play("Flap", 0.9f); fx.Play("Whoosh", 0.7f); fx.StopMusic(2.4f); }
        void LeaveCamera(ref Vector3 eye, ref Vector3 look) { float u = Mathf.Clamp01(t / 2.5f), z = Mathf.Lerp(eye.z, 15f, u * u), k = Mathf.SmoothStep(0f, 1f, t / 1.1f); Vector3 a = new Vector3(PathX(z) * Mathf.Clamp01(u * 2f), Mathf.Lerp(eye.y, Hill(PathX(z), z) + 2.2f, u), z), ahead = new Vector3(PathX(z + 14f), Hill(PathX(z + 14f), z + 14f) + 3.4f, z + 14f); look = a + Vector3.Slerp((look - eye).normalized, (ahead - a).normalized, k); eye = a; }
    }
}
