using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>
    /// Plays the story movies live: sets, characters with the player's skins, lights, camera, effects, words and sounds, all by the clock.
    /// The numbers are the films' own (claude/story-movies-build.md). No skipping the first time; once the whole opening has been seen on this phone there is a small Skip button.
    /// </summary>
    public partial class MoviePlayer : MonoBehaviour
    {
        public static int Layer;
        /// <summary>For the test tour: begin with this film, this many seconds before its end.</summary>
        public static int StartAt; public static float Before;
        /// <summary>The movies of each story, in order. "run" is played by the player; the opening goes without it since Dec 31 (P), World 3 will use it.</summary>
        static readonly Dictionary<string, string[]> Stories = new Dictionary<string, string[]> { { "intro", new[] { "01_the_ambush", "02_the_lullaby", "03_the_alien_ship", "05_goodbye_bolt", "06_the_fall", "07_the_spark", "08_the_voice_in_the_water", "09_half_a_song" } }, { "movies", new[] { "01_the_ambush" } }, { "before_e7", new[] { "owl_before" } }, { "after_e7", new[] { "owl_after" } }, { "owls", new[] { "owl_before", "owl_after" } } };
        public static bool Plays(string story) => story != null && Stories.ContainsKey(story);

        string[] list; int now = -1; System.Action finished; MovieData d; float t; bool playing, over; Camera cam, screen; Material solid, skyMat, fxMat, fireMat, orbMat, postMat, picMat; Mesh quad, tri; Shader solidShader; AudioSource sound; Transform stage;
        readonly Dictionary<int, GameObject> things = new Dictionary<int, GameObject>(); readonly Dictionary<int, MovieActor> actors = new Dictionary<int, MovieActor>(); MovieEgg egg; MovieFx fx, fx2; GameObject sky, picture;
        readonly float[] a = new float[40], b2 = new float[40], c3 = new float[40]; readonly List<Vector4> lampP = new List<Vector4>(), lampC = new List<Vector4>(); readonly Vector4[] lp = new Vector4[10], lc = new Vector4[10], lights = new Vector4[6];
        float black = 1f, dt; float viewTan, filmTan; Vector4 post = new Vector4(1.1f, 0.35f, 0f, 0f), flash, shut, wake; float focusOver, lensK;

        public void Begin(string story, System.Action whenOver)
        {
            finished = whenOver; list = Stories[story]; Application.targetFrameRate = 60; RenderSettings.fog = false; Build(); StartCoroutine(Run());
        }

        // ---------------------------------------------------------------- the machine

        static readonly string Dir = "Movies/";
        void Build()
        {
            stage = new GameObject("Stage").transform; stage.SetParent(transform, false); solidShader = Resources.Load<Shader>(Dir + "Movie"); solid = new Material(solidShader); skyMat = new Material(Resources.Load<Shader>(Dir + "MovieSky")); fxMat = new Material(Resources.Load<Shader>(Dir + "MovieFx")); fireMat = new Material(Resources.Load<Shader>(Dir + "MovieFire")); orbMat = new Material(Heartglow.Look); postMat = new Material(Resources.Load<Shader>(Dir + "MoviePost")); picMat = new Material(Resources.Load<Shader>(Dir + "MoviePic"));
            orbMat.SetFloat("_Lin", 1f); orbMat.SetFloat("_ZT", (float)CompareFunction.Always); skyMat.SetTexture("_Cloud", Clouds()); quad = Heartglow.Quad; tri = new Mesh { name = "Whole picture", vertices = new[] { new Vector3(-1, -1, 0), new Vector3(3, -1, 0), new Vector3(-1, 3, 0) }, triangles = new[] { 0, 1, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one * 9999f) };
            foreach (var old in FindObjectsByType<Camera>(FindObjectsSortMode.None)) if (old.gameObject != gameObject) old.gameObject.SetActive(false);
            cam = new GameObject("Movie camera").AddComponent<Camera>(); cam.transform.SetParent(transform, false); cam.nearClipPlane = 0.2f; cam.farClipPlane = 900f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, 1); cam.allowHDR = true; cam.allowMSAA = true; cam.gameObject.AddComponent<AudioListener>(); var u = cam.GetUniversalAdditionalCameraData(); u.renderPostProcessing = false; u.renderShadows = false; u.requiresColorOption = CameraOverrideOption.Off; u.requiresDepthOption = CameraOverrideOption.Off;
            screen = new GameObject("Screen").AddComponent<Camera>(); screen.transform.SetParent(transform, false); screen.cullingMask = 0; screen.clearFlags = CameraClearFlags.SolidColor; screen.backgroundColor = Color.black; screen.depth = 5; screen.allowHDR = false; screen.allowMSAA = false; var v = screen.GetUniversalAdditionalCameraData(); v.renderPostProcessing = false; v.renderShadows = false;
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
            var sm = new Mesh { name = "Sky", vertices = new[] { new Vector3(-1, -1, 0), new Vector3(3, -1, 0), new Vector3(-1, 3, 0) }, triangles = new[] { 0, 1, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one * 5000f) }; sky = Thing("Sky", sm, skyMat, false);
            fx = new MovieFx(); fx2 = new MovieFx(); sound = gameObject.AddComponent<AudioSource>(); sound.playOnAwake = false; RenderPipelineManager.beginCameraRendering += Shade; RenderPipelineManager.endCameraRendering += Finish; SongStart();
        }
        GameObject Thing(string n, Mesh m, Material mat, bool shadow) { var g = new GameObject(n); g.layer = Layer; g.transform.SetParent(stage, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; if (shadow) casters.Add(r); return g; }

        void OnDestroy() { InfClose(); RenderPipelineManager.beginCameraRendering -= Shade; RenderPipelineManager.endCameraRendering -= Finish; if (shade != null) shade.Release(); foreach (var r in new[] { main, half, half2, quarter, quarter2, sharp, eighth, eighth2, small, small2, done }) if (r != null) r.Release(); Time.timeScale = 1f; }

        /// <summary>A soft noise picture for the clouds; it repeats every 8 steps.</summary>
        static Texture2D Clouds()
        {
            const int N = 384; var tex = new Texture2D(N, N, TextureFormat.RGBAHalf, true, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear }; var px = new Color[N * N]; var h = new float[128 * 128 * 2]; var rnd = new System.Random(5); for (int i = 0; i < h.Length; i++) h[i] = (float)rnd.NextDouble();
            float Vn(float x, float y, int wrap, int o) { int i = (int)x, j = (int)y; float fx_ = x - i, fy = y - j; fx_ = fx_ * fx_ * fx_ * (fx_ * (fx_ * 6 - 15) + 10); fy = fy * fy * fy * (fy * (fy * 6 - 15) + 10); int i1 = (i + 1) % wrap, j1 = (j + 1) % wrap; i %= wrap; j %= wrap; return Mathf.Lerp(Mathf.Lerp(h[o + j * 128 + i], h[o + j * 128 + i1], fx_), Mathf.Lerp(h[o + j1 * 128 + i], h[o + j1 * 128 + i1], fx_), fy); }
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = x * 8f / N, v = y * 8f / N, s = 0, a = 0.5f, n = 0; int w = 8; for (int k = 0; k < 5; k++) { s += a * Vn(u, v, w, 0); n += a; a *= 0.52f; u *= 2; v *= 2; w *= 2; } u = x * 8f / N; v = y * 8f / N; float s2 = 0, n2 = 0; a = 0.5f; w = 8; for (int k = 0; k < 3; k++) { s2 += a * Vn(u, v, w, 16384); n2 += a; a *= 0.52f; u *= 2; v *= 2; w *= 2; }
                px[y * N + x] = new Color(s / n, s2 / n2, 0f, 1f);
            }
            tex.SetPixels(px); tex.Apply(true, true); return tex;
        }

        // ---------------------------------------------------------------- one movie after the other

        IEnumerator Run()
        {
#if UNITY_EDITOR
            string todo = "Builds/shots/movie.txt"; if (System.IO.File.Exists(todo)) { yield return Pictures(System.IO.File.ReadAllLines(todo)); yield break; }
#endif
            if (MovieNight.On) { yield return Watch(); yield break; }
            for (int i = StartAt; i < list.Length && !skipAll; i++)
            {
                now = i; if (list[i] == "run") { yield return RunGame(); continue; }
                yield return Load(list[i]); StartCoroutine(Ahead(i + 1)); Open(list[i]); if (Before > 0f && d != null) { t = Mathf.Max(0f, d.end - Before); if (sound.clip != null) sound.time = Mathf.Min(t, sound.clip.length - 0.1f); Before = 0f; StartAt = 0; } while (playing) yield return null;
            }
            if (!skipAll && !jumped && !overlay && list[0].StartsWith("01")) { PlayerPrefs.SetInt(StorySeen, 1); PlayerPrefs.Save(); } if (!skipAll && !jumped) { PlayerPrefs.SetInt("Seen:" + list[0], 1); PlayerPrefs.Save(); } over = true; black = overlay && jumped ? 0f : 1f; if (sound != null) sound.Stop(); yield return null; finished?.Invoke();
        }
        IEnumerator Load(string n)
        {
            if (!MovieFiles.Has(n)) { wait = 0f; yield return MovieFiles.Fetch(n); } var raw = MovieFiles.Get(n); if (raw == null) { d = null; yield break; }
            Close(); d = new MovieData(raw); var need = new HashSet<string>(d.Needs()); if (n == InfFilm) need.Add("InfShell"); if (n == RunFilm) { need.Remove("m_Hall"); need.Add("m_HallRun"); need.Add("m_MyShip"); need.Add("m_AimScout"); } MovieMesh.KeepOnly(need); foreach (var f in need) if (!Made(f)) yield return MovieFiles.Fetch(f);
            foreach (var x in d.fx) if (x.kind == 9 && (x.name == "year" || x.name == "doors")) yield return Painted(x.name);
            var ask = Resources.LoadAsync<AudioClip>(Dir + n); yield return ask; sound.clip = ask.asset as AudioClip; if (sound.clip != null && sound.clip.loadState != AudioDataLoadState.Loaded) { sound.clip.LoadAudioData(); float w = 0f; while (sound.clip.loadState == AudioDataLoadState.Loading && w < 4f) { w += Time.unscaledDeltaTime; yield return null; } }
        }
        static bool Made(string f) => f.StartsWith("c_") && MovieCast.Ready(f.Substring(2));
        /// <summary>Fetches the next movie while this one plays, so there is no waiting between them.</summary>
        IEnumerator Ahead(int i)
        {
            if (i < list.Length && list[i] == "run") i++; if (i >= list.Length) yield break; yield return new WaitForSecondsRealtime(3f); yield return MovieFiles.Fetch(list[i]); var raw = MovieFiles.Get(list[i]); if (raw == null) yield break; foreach (var f in new MovieData(raw).Needs()) if (!Made(f)) yield return MovieFiles.Fetch(f);
        }
        void Open(string n)
        {
            if (d == null) { playing = false; return; } name_ = n; t = 0f; playing = true; black = 0f; for (int i = 0; i < d.things.Length; i++) { var g = SetPiece(d.things[i].mesh); if (g != null) things[i] = g; }
            for (int i = 0; i < d.actors.Length; i++) { var s = d.actors[i]; var c = MovieCast.Get(MovieCast.File(s.who, s.look)); if (c == null) continue; bool hero = c.mesh.name.StartsWith("flex") || c.mesh.name == "nyxinf" && s.look == "" || c.mesh.name == "nyx" && s.baby.t.Length == 0; actors[i] = new MovieActor(stage, c, s.look, hero, solidShader); casters.Add(actors[i].View); }
            if (d.egg != null || d.burst != null) { egg = new MovieEgg(stage, MovieFiles.Get("Egg"), solid); casters.Add(egg.View); } if (n == InfFilm) InfOpen(); if (sound.clip != null) { sound.volume = Loud; sound.time = 0f; sound.Play(); } SongOpen(n);
        }
        /// <summary>A piece of the set, or two when the shared part of the Owl's nest belongs to it.</summary>
        GameObject SetPiece(string n)
        {
            var m = MovieMesh.Set(n, out var box); if (m == null) return null; var g = new GameObject(n); g.transform.SetParent(stage, false); void Part(Mesh q, Vector4 b) { var h = Thing(n, q, solid, n != "Hull" && n != "Water" && n != "GreyShip" && !(n == "ForestC" && !name_.StartsWith("01") && !name_.StartsWith("08"))); h.transform.SetParent(g.transform, false); h.transform.localPosition = b; h.transform.localScale = Vector3.one * b.w; } Part(m, box); if (n.StartsWith("Nest")) { var o = MovieMesh.Set("NestBoth", out var b2_); if (o != null) Part(o, b2_); } return g;
        }
        void Close() { InfClose(); casters.Clear(); foreach (var g in things.Values) if (g != null) Destroy(g); things.Clear(); foreach (Transform c in stage) if (c.gameObject != sky) Destroy(c.gameObject); actors.Clear(); egg = null; picture = null; }
        string name_ = ""; float wait;
        static float Loud => FlexNyx.Save.GameState.Data.settings.sfx ? 1f : 0f;

        // ---------------------------------------------------------------- the clock

        void Update()
        {
            dt = Mathf.Min(Time.deltaTime, 0.1f); wait += Time.unscaledDeltaTime; if (over) return; Holding(); if (!playing || d == null) return; float rate = PlayMoment(dt); t += dt * rate;
            if (sound.clip != null && sound.isPlaying) { float off = Mathf.Abs(sound.time - t); if (off > (rate < 0.99f ? 0.6f : 0.14f) && t < sound.clip.length - 0.1f) sound.time = t; sound.volume = Mathf.MoveTowards(sound.volume, Loud * (rate < 0.9f ? 0.35f : 1f), dt * 3f); }
            SongPlay(); if (t >= d.end - 0.02f) { playing = false; black = 1f; sound.Stop(); return; } Show(t * 24f);
        }

        static Vector3 V(float[] v, int o) => new Vector3(v[o], v[o + 1], v[o + 2]);
        static Matrix4x4 Place(float[] v) => Matrix4x4.TRS(V(v, 0), new Quaternion(v[3], v[4], v[5], v[6]).normalized, Vector3.one * v[7]);

        /// <summary>Puts everything where it is at this picture of the film.</summary>
        void Show(float f)
        {
            f = Mathf.Clamp(f, 0f, d.frames - 1.001f); int i = (int)f, j = d.cuts.Contains(i + 1) ? i : Mathf.Min(i + 1, d.frames - 1); float k = f - i; for (int q = 0; q < 10; q++) a[q] = Mathf.Lerp(d.cam[i * 10 + q], d.cam[j * 10 + q], k);
            cam.transform.SetPositionAndRotation(V(a, 0), V(a, 3).sqrMagnitude > 1e-6f ? Quaternion.LookRotation(V(a, 3), V(a, 6)) : cam.transform.rotation); Lens(a[9]); fx.Begin(cam.transform, 540f / filmTan); fx2.Begin(cam.transform, 540f / filmTan); ballN = fireN = 0;
            d.lens.Read(f, a); float focus = a[0], ap = a[1], ext = a[2]; var mid = V(a, 3); lensK = fx.fo * 0.020f * ap; focusOver = 1f / Mathf.Max(0.3f, focus); shadeAt = mid; shadeSize = ext;
            d.light.Read(f, a); for (int q = 0; q < 6; q++) lights[q] = V(a, q * 3); for (int q = 0; q < 6; q += 2) lights[q] = ((Vector3)lights[q]).normalized; shadeFrom = lights[0]; d.amb.Read(f, a); var am = new Vector4[] { V(a, 0), V(a, 3) }; d.haze.Read(f, a); var hz = new Vector4(a[0] * a[5], a[1] * a[5], a[2] * a[5], a[3]); float hd = a[4]; Sky(f); Lamps(f, focus);
            Shader.SetGlobalVectorArray("_MvL", lights); Shader.SetGlobalVectorArray("_MvAmb", am); Shader.SetGlobalVector("_MvHaze", hz); Shader.SetGlobalVector("_MvHazeD", new Vector4(Mathf.Max(1f, hd), 0, 0, 0)); Eye();
            d.post.Read(f, a); post = new Vector4(a[0], a[1], a[2], t); d.flash.Read(f, a); flash = V(a, 0); shut = wake = Vector4.zero;
            foreach (var p in things) { bool on = d.things[p.Key].place.Read(f, a); if (p.Value.activeSelf != on) p.Value.SetActive(on); if (on) { p.Value.transform.localPosition = V(a, 0); p.Value.transform.localRotation = new Quaternion(a[3], a[4], a[5], a[6]).normalized; p.Value.transform.localScale = Vector3.one * a[7]; } }
            if (egg != null) { bool on = d.egg != null && d.egg.Read(f, a), bu = !on && d.burst != null && d.burst.Read(f, a); egg.Shown = on || bu; if (on) { d.eggPlace.Read(f, b2); egg.Break(Place(b2) * Rocked, a[0], a[1], a[2], a[3] + warmer); } else if (bu) { d.burstPlace.Read(f, b2); egg.Burst(Place(b2), a[0]); } }
            Shader.SetGlobalFloat("_MvT", t); bool sk = d.sockets.Read(f, c3); foreach (var p in actors) Act(d.actors[p.Key], p.Value, f, sk); Effects(f); MomentEffects(); if (infFlame != null) InfShow(); fx.End(); fx2.End();
        }
        void Eye() { Shader.SetGlobalVector("_MvEye", cam.transform.position); Shader.SetGlobalVector("_MvFwd", cam.transform.forward); }
        /// <summary>The film is a little taller than wide. Upright, the view stays as wide as the film; sideways, as tall.</summary>
        void Lens(float fov) { filmTan = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad); float asp = Mathf.Max(0.3f, Screen.width / (float)Mathf.Max(1, Screen.height)); viewTan = asp < 0.8f ? filmTan * 0.8f / asp : filmTan; cam.aspect = asp; cam.fieldOfView = 2f * Mathf.Rad2Deg * Mathf.Atan(viewTan); }

        void Sky(float f)
        {
            d.sky.Read(f, a); sky.SetActive(a[0] > 0.5f); if (a[0] < 0.5f) return; Vector4 C(int o) => new Vector4(a[o], a[o + 1], a[o + 2], 1f); skyMat.SetVector("_SkTop", C(3)); skyMat.SetVector("_SkMid", C(6)); skyMat.SetVector("_SkLo", C(9)); var m = V(a, 12); m = m.sqrMagnitude > 0.1f ? m.normalized : Vector3.zero; skyMat.SetVector("_SkMoon", new Vector4(m.x, m.y, m.z, m == Vector3.zero ? 0f : a[15]));
            skyMat.SetVector("_SkC0", C(16)); skyMat.SetVector("_SkC1", C(19)); skyMat.SetVector("_SkA", new Vector4(a[22], a[23], a[24], a[25])); skyMat.SetVector("_SkB", new Vector4(a[26], a[27], a[2], a[1])); skyMat.SetVector("_SkMoonC", C(28)); skyMat.SetFloat("_SkOn", a[0]); SkyView(skyMat);
        }
        void SkyView(Material m) { var T = cam.transform; Vector4 W(Vector3 v, float w) => new Vector4(v.x, v.y, v.z, w); m.SetVector("_MvF", W(T.forward, 0.625f / filmTan)); m.SetVector("_MvR", W(T.right, viewTan * cam.aspect)); m.SetVector("_MvU", W(T.up, viewTan)); }
        void Lamps(float f, float focus)
        {
            lampP.Clear(); lampC.Clear(); foreach (var l in d.lamps) if (l.Read(f, a) && a[3] + a[4] + a[5] > 0.01f) Lamp(V(a, 0), V(a, 3), a[6]); LampsOn(focus);
        }
        void Lamp(Vector3 p, Vector3 c, float reach) { lampP.Add(new Vector4(p.x, p.y, p.z, 1f / (reach * reach))); lampC.Add(c); }
        void LampsOn(float focus)
        {
            var look = cam.transform.position + cam.transform.forward * Mathf.Min(focus, 8f); int n = 0; for (; n < 10 && lampP.Count > 0; n++) { int best = 0; float bd = 1e9f; for (int q = 0; q < lampP.Count; q++) { float r = 1f / Mathf.Sqrt(lampP[q].w), x = Vector3.Distance(lampP[q], look) - r * 0.7f; if (x < bd) { bd = x; best = q; } } lp[n] = lampP[best]; lc[n] = lampC[best]; lampP.RemoveAt(best); lampC.RemoveAt(best); }
            Shader.SetGlobalVectorArray("_MvLampP", lp); Shader.SetGlobalVectorArray("_MvLampC", lc); Shader.SetGlobalFloat("_MvLamps", n);
        }

        public static readonly string[] SockBone = { "chest", "case_n", "chest", "case_p", "chest", "case_n", "chest", "case_p", "chest", "chest" };
        public static readonly Vector3[] SockAt = { new Vector3(0f, 1.506f, 0.246f), new Vector3(0.112f, 1.44f, -0.289f), new Vector3(0.084f, 1.445f, 0.248f), new Vector3(-0.112f, 1.44f, -0.289f), new Vector3(0.052f, 1.347f, 0.22f), new Vector3(0.112f, 1.191f, -0.318f), new Vector3(-0.052f, 1.347f, 0.22f), new Vector3(-0.112f, 1.191f, -0.318f), new Vector3(-0.084f, 1.445f, 0.248f), new Vector3(0f, 1.577f, -0.226f) };
        void Act(MovieData.Actor s, MovieActor m, float f, bool sockets)
        {
            bool on = s.place.Read(f, a); m.Shown = on; if (!on) return; var at = Place(a); s.times.Read(f, a); int k = s.at; if (k >= s.cf.Length || s.cf[k] > f) k = 0; while (k + 1 < s.cf.Length && s.cf[k + 1] <= f) k++; s.at = k; if (s.egg.Read(f, b2)) at = RockAbout(at);
            float ta = a[0], w = a[1], tb = a[2]; if (s.clips[s.ca[k]] == Walking || s.cb[k] != 255 && s.clips[s.cb[k]] == Walking) Steps(m, ref at, s.clips[s.ca[k]] == Walking, ref ta, ref tb); else m.Glance = 0f; float[] baby = null; if (s.baby.Read(f, b2)) { baby = new[] { b2[0], b2[1], b2[2], b2[3] }; }
            m.Pose(at, s.clips[s.ca[k]], ta, s.cb[k] == 255 ? null : s.clips[s.cb[k]], tb, w, baby); if (s.egg.t.Length > 0) { bool inside = s.egg.Read(f, b2); float wide = inside ? b2[0] : 0f; if (inside) { d.eggPlace.Read(f, b2); m.InEgg(Place(b2) * Rocked, wide); } else m.InEgg(Matrix4x4.identity, 0f); }
            if (s.mats.Length > 0) { m.Plain(); for (int q = 0; q < s.mats.Length; q++) if (s.mat[q].Read(f, a)) { if (s.mats[q] == "eyek") m.Glow("eye", a[0]); else { if (s.mats[q] == "eye" && eyesUp > 0f) for (int z = 0; z < 7; z++) a[z] *= 1f + eyesUp * 6f; m.Paint(s.mats[q], a, s.mats[q].StartsWith("gem")); } } }
            if (s.sock.Read(f, a)) SocketLights(m, a, a[5], a[6], sockets, sockets ? c3[0] : 0f, sockets ? c3[1] : 0f); m.Done();
        }
        const string Walking = "Walk", RunFilm = "04_run_playable";
        /// <summary>Walking: his body goes where his feet go (head and chest still turn a little to where the film had them), and the clip runs by the way he makes, so a planted foot stays on its spot.</summary>
        void Steps(MovieActor m, ref Matrix4x4 at, bool first, ref float ta, ref float tb)
        {
            Vector3 p = at.GetColumn(3), f = at.GetColumn(2); float size = f.magnitude; f.y = 0f; Vector3 way = Vector3.right * (f.x >= 0f ? 1f : -1f); m.Glance = Vector3.SignedAngle(way, f, Vector3.up); at = Matrix4x4.TRS(p, Quaternion.LookRotation(way), Vector3.one * size); float c = m.cast.WalkTime(Walking, Vector3.Dot(p, way) / size); if (first) ta = c; else tb = c;
        }
        /// <summary>The lit places in Flex's armour: the glass takes the colour, and a small Heartglow sits in it.</summary>
        void SocketLights(MovieActor m, float[] lv, float beat, float size, bool balls, float rays, float r)
        {
            for (int i = 0; i < 5; i++)
            {
                float on = lv[i]; if (on > 0.02f) { var c = Heartglow.MainLinear(i); b2[0] = Mathf.Lerp(0.006f, c.x * 0.8f, on); b2[1] = Mathf.Lerp(0.007f, c.y * 0.8f, on); b2[2] = Mathf.Lerp(0.012f, c.z * 0.8f, on); for (int q = 0; q < 3; q++) b2[3 + q] = c[q] * on * (0.45f + 0.5f * beat); b2[6] = 0.9f; m.Paint("gem" + i, b2, true); }
                if (!balls || on < 0.05f) continue; for (int sd = 0; sd < 2; sd++) { var p = m.On(SockBone[i * 2 + sd], SockAt[i * 2 + sd]); var n = m.world[m.cast.Bone("chest")].MultiplyVector(m.cast.inv[m.cast.Bone("chest")].MultiplyVector(sd == 0 ? Vector3.forward : Vector3.back)).normalized; if (Vector3.Dot((cam.transform.position - p).normalized, n) < 0.05f) continue; Ball(p + n * (0.012f * size), r * size, i, beat, on, rays * on, 0.10f * size, 330f); }
            }
        }
    }
}
