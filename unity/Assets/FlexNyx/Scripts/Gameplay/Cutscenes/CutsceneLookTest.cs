using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FlexNyx.Gameplay.Cutscenes
{
    /// <summary>
    /// Look test for in-game cutscenes: the Prologue moment where Nyx finds Flex after the crash, in the moonlit
    /// Ancient Forest. Cinematic lighting (moon key, warm crash glow, cool rim), post effects (bloom, depth of field,
    /// colour grade, vignette), light shafts and drifting motes, camera moves per shot, and a speech box with a name
    /// tag. Tap, click or Space goes to the next shot. Everything is built in code.
    /// </summary>
    public class CutsceneLookTest : MonoBehaviour
    {
        class Shot
        {
            public string speaker, text;
            public Vector3 camFrom, camTo, lookFrom, lookTo;
            public float fov = 32f, focus = 6f, aperture = 2.8f, seconds = 6f;
            public System.Action<CutsceneLookTest> onStart;
        }

        readonly List<Shot> shots = new List<Shot>();
        int shot = -1;
        float shotT;

        Camera cam;
        Volume volume;
        DepthOfField dof;
        PropSet art;
        CharacterRig flex, nyx;
        Transform flexRoot, nyxRoot, flexHead, nyxHead;
        Vector3 nyxHome;
        float talkPulse;
        string speaking;

        // HTML STORY.intro text, forest half.
        void Awake()
        {
            Application.targetFrameRate = 60;
            art = PropSet.Load("ancientforest");
            SetUpCamera();
            BuildLighting();
            BuildSet();
            BuildCharacters();
            BuildAtmosphere();
            BuildPost();
            DefineShots();
            Next();
            if (reflections != null) reflections.RenderProbe();   // once the set is built
        }

        // ---------------------------------------------------------------- set

        void SetUpCamera()
        {
            cam = Camera.main;
            if (cam == null) { var go = new GameObject("Main Camera") { tag = "MainCamera" }; cam = go.AddComponent<Camera>(); go.AddComponent<AudioListener>(); }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.07f, 0.09f);
            cam.nearClipPlane = 0.05f; cam.farClipPlane = 140f;
            cam.allowHDR = true;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.032f;
            RenderSettings.fogColor = new Color(0.07f, 0.14f, 0.17f);
        }

        void BuildLighting()
        {
            // Moon: cool key from high behind-left, soft shadows.
            var moon = new GameObject("Moon light").AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(0.95f, 0.93f, 1f);   // near-white so colours (Nyx's purple) stay true
            moon.intensity = 1.35f;
            moon.shadows = LightShadows.Soft;
            moon.shadowStrength = 0.75f;
            moon.transform.rotation = Quaternion.Euler(38f, 150f, 0f);
            moon.transform.SetParent(transform, false);

            // Rim: a cyan-green edge light from behind the characters (the KH "glow edge").
            var rim = new GameObject("Rim light").AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.45f, 1f, 0.75f);
            rim.intensity = 1.7f;
            rim.shadows = LightShadows.None;
            rim.transform.rotation = Quaternion.Euler(12f, -20f, 0f);
            rim.transform.SetParent(transform, false);

            // Warm glow from the crash embers, lighting faces from below.
            var glow = new GameObject("Crash glow").AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.55f, 0.22f);
            glow.intensity = 2.2f; glow.range = 5f;
            glow.transform.position = new Vector3(-0.6f, 0.25f, 0.9f);
            glow.transform.SetParent(transform, true);
            emberLight = glow;

            var probe = new GameObject("Reflections").AddComponent<ReflectionProbe>();
            probe.transform.SetParent(transform, false);
            probe.transform.position = new Vector3(0f, 1.5f, 0f);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.size = new Vector3(40f, 20f, 40f);
            probe.intensity = 1.3f;
            reflections = probe;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.20f, 0.30f, 0.42f);
            RenderSettings.ambientEquatorColor = new Color(0.10f, 0.18f, 0.16f);
            RenderSettings.ambientGroundColor = new Color(0.05f, 0.06f, 0.04f);
        }
        Light emberLight;
        ReflectionProbe reflections;

        Material Mat(Color c, float smooth = 0.2f, Color? emit = null)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = c };
            m.SetFloat("_Smoothness", smooth);
            if (emit.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emit.Value); }
            return m;
        }

        Transform Model(string name, Vector3 pos, float scale, float yaw)
        {
            var prefab = art != null ? art.Get(name) : null;
            if (prefab == null) return null;
            var holder = new GameObject(name).transform;
            holder.SetParent(transform, false);
            var go = Instantiate(prefab, holder);
            go.transform.localRotation = prefab.transform.localRotation;
            go.transform.localScale = prefab.transform.localScale;
            holder.position = pos; holder.localScale = Vector3.one * scale; holder.rotation = Quaternion.Euler(0f, yaw, 0f);
            return holder;
        }

        void BuildSet()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            Destroy(ground.GetComponent<Collider>());
            ground.transform.SetParent(transform, false);
            ground.transform.localScale = Vector3.one * 12f;
            ground.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.10f, 0.20f, 0.07f), 0.15f);

            Model("Crater", new Vector3(0f, 0.36f, 0f), 1.1f, 20f);   // lifted so the bowl sits on the ground
            // A ring of big gnarled trees framing the clearing, more silhouettes behind.
            var rnd = new System.Random(4);
            float R() => (float)rnd.NextDouble();
            for (int i = 0; i < 11; i++)
            {
                float a = i / 11f * Mathf.PI * 2f + R() * 0.3f, r = 8.5f + R() * 4f;
                Model("BigTree", new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), 1.0f + R() * 0.35f, R() * 360f);
            }
            Model("FallenLog", new Vector3(-3.2f, 0f, 1.8f), 1.1f, 35f);
            Model("FallenLog", new Vector3(3.6f, 0f, -2.4f), 0.9f, -70f);
            for (int i = 0; i < 90; i++)
            {
                float a = R() * Mathf.PI * 2f, r = 2.4f + R() * 9f;
                Model("GrassTuft", new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), 0.8f + R() * 0.8f, R() * 360f);
            }
            for (int i = 0; i < 40; i++)
            {
                float a = R() * Mathf.PI * 2f, r = 16f + R() * 20f;
                Model(i % 2 == 0 ? "BgTree" : "BgTreeTall", new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), 9f + R() * 6f, R() * 360f);
            }
            string[] cover = { "Fern", "Fern", "Mushrooms", "Rock", "Fern" };
            for (int i = 0; i < 70; i++)
            {
                float a = R() * Mathf.PI * 2f, r = 2.8f + R() * 8f;
                Model(cover[i % cover.Length], new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), 0.55f + R() * 0.55f, R() * 360f);
            }
            Model("Moon", new Vector3(-14f, 22f, 40f), 7f, 0f);
        }

        void BuildCharacters()
        {
            flexRoot = new GameObject("Flex").transform;
            flexRoot.SetParent(transform, false);
            flexRoot.position = new Vector3(0.2f, -0.05f, 0.3f);
            flex = CharacterRig.SpawnFlex(flexRoot, 1.75f, Vector3.forward, closeUp: true);
            flexRoot.rotation = Quaternion.Euler(0f, -150f, 0f);   // facing Nyx

            nyxRoot = new GameObject("Nyx").transform;
            nyxRoot.SetParent(transform, false);
            nyxHome = new Vector3(-1.6f, 1.55f, -1.9f);
            nyxRoot.position = nyxHome;
            nyx = CharacterRig.SpawnNyx(nyxRoot, 3.0f, Vector3.forward, closeUp: true);
            nyxRoot.rotation = Quaternion.Euler(0f, 35f, 0f);       // facing Flex
            if (flex != null) { flex.Play("Idle", 0f); flexHead = flex.Bone("head"); }
            if (nyx != null) { nyx.Play("Hover", 0f); nyxHead = nyx.Bone("head"); }
            foreach (var r in GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.On;
        }

        void BuildAtmosphere()
        {
            // Light shafts: soft additive beams slanting down from the canopy gap.
            var shaftMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            shaftMat.SetFloat("_Surface", 1f); shaftMat.SetFloat("_Blend", 2f);
            shaftMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); shaftMat.EnableKeyword("_BLENDMODE_ADD");
            shaftMat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); shaftMat.SetInt("_DstBlend", (int)BlendMode.One); shaftMat.SetInt("_ZWrite", 0);
            shaftMat.renderQueue = 3050;
            shaftMat.mainTexture = ShaftTexture();
            shaftMat.color = new Color(0.6f, 0.85f, 1f, 0.32f);
            var rnd = new System.Random(9);
            for (int i = 0; i < 10; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(transform, false);
                float x = -3f + (float)rnd.NextDouble() * 6f, z = -2f + (float)rnd.NextDouble() * 6f;
                q.transform.position = new Vector3(x, 5f, z);
                q.transform.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, -25f);
                q.transform.localScale = new Vector3(0.8f + (float)rnd.NextDouble() * 1.4f, 12f, 1f);
                var r = q.GetComponent<Renderer>(); r.sharedMaterial = shaftMat; r.shadowCastingMode = ShadowCastingMode.Off;
                shafts.Add(q.transform);
            }

            // Drifting motes and fireflies, plus a few sparks rising from the crater.
            motes = MakeParticles("Motes", new Color(0.7f, 1f, 0.6f), 0.06f, 120, new Vector3(14f, 5f, 14f), new Vector3(0f, 2.5f, 0f), 0.15f);
            sparks = MakeParticles("Crater sparks", new Color(1f, 0.6f, 0.25f), 0.05f, 40, new Vector3(1.6f, 0.2f, 1.6f), new Vector3(0f, 0.2f, 0f), 0.6f);
        }
        readonly List<Transform> shafts = new List<Transform>();
        ParticleSystem motes, sparks;

        ParticleSystem MakeParticles(string name, Color c, float size, int rate, Vector3 box, Vector3 centre, float rise)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); go.transform.position = centre;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 5f; main.startSpeed = 0.05f; main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size * 1.4f);
            main.startColor = c; main.maxParticles = 600; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -rise * 0.05f;
            var em = ps.emission; em.rateOverTime = rate / 5f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = box;
            var noise = ps.noise; noise.enabled = true; noise.strength = 0.25f; noise.frequency = 0.4f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 2f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.EnableKeyword("_BLENDMODE_ADD");
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); mat.SetInt("_DstBlend", (int)BlendMode.One); mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3100; mat.mainTexture = Dot();
            mat.color = new Color(c.r * 3f, c.g * 3f, c.b * 3f, 1f);   // HDR, so bloom catches it
            r.sharedMaterial = mat;
            ps.Play();
            return ps;
        }

        static Texture2D Dot()
        {
            const int n = 32; var t = new Texture2D(n, n) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2 - 1, dy = (y + 0.5f) / n * 2 - 1, a = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dy * dy));
                t.SetPixel(x, y, new Color(1, 1, 1, a * a));
            }
            t.Apply(); return t;
        }

        static Texture2D ShaftTexture()
        {
            const int w = 32, h = 128; var t = new Texture2D(w, h) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w * 2 - 1, v = (y + 0.5f) / h;
                float a = Mathf.Pow(Mathf.Clamp01(1 - Mathf.Abs(u)), 2f) * Mathf.SmoothStep(0, 1, v) * Mathf.SmoothStep(1, 0.6f, v);
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            t.Apply(); return t;
        }

        void BuildPost()
        {
            var go = new GameObject("Cutscene look (post effects)");
            go.transform.SetParent(transform, false);
            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            var p = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = p.Add<Bloom>(true);
            bloom.threshold.Override(0.85f); bloom.intensity.Override(1.4f); bloom.scatter.Override(0.72f);
            bloom.tint.Override(new Color(0.85f, 1f, 0.95f));
            var tone = p.Add<Tonemapping>(true); tone.mode.Override(TonemappingMode.ACES);
            var ca = p.Add<ColorAdjustments>(true);
            ca.postExposure.Override(0.75f); ca.contrast.Override(12f); ca.saturation.Override(22f);
            var st = p.Add<SplitToning>(true);
            st.shadows.Override(new Color(0.48f, 0.5f, 0.56f)); st.highlights.Override(new Color(0.9f, 0.82f, 0.7f)); st.balance.Override(0f);
            var vig = p.Add<Vignette>(true); vig.intensity.Override(0.32f); vig.smoothness.Override(0.45f);
            dof = p.Add<DepthOfField>(true);
            dof.mode.Override(DepthOfFieldMode.Bokeh);
            dof.focusDistance.Override(6f); dof.focalLength.Override(55f); dof.aperture.Override(2.8f);
            volume.sharedProfile = p;
        }

        // ---------------------------------------------------------------- shots

        void DefineShots()
        {
            Vector3 flexFace = new Vector3(0.2f, 1.5f, 0.3f), nyxFace = nyxHome + new Vector3(0.6f, 0.15f, 0.5f);
            shots.Add(new Shot   // establishing: slow crane down into the clearing
            {
                text = "He crashes into a forest no map has ever shown.",
                camFrom = new Vector3(5.5f, 4.8f, -7.5f), camTo = new Vector3(4.2f, 2.2f, -6.2f),
                lookFrom = new Vector3(0f, 0.6f, 0f), lookTo = new Vector3(-0.4f, 1.0f, -0.6f),
                fov = 40f, focus = 7.5f, aperture = 5.6f, seconds = 7f,
            });
            shots.Add(new Shot   // over Flex's shoulder onto Nyx
            {
                speaker = "NYX", text = "You fell out of the SKY. Are you okay? Is the sky okay? Do you do that a lot?",
                camFrom = flexFace + new Vector3(1.15f, 0.3f, 1.0f), camTo = flexFace + new Vector3(1.0f, 0.25f, 0.8f),
                lookFrom = nyxFace, lookTo = nyxFace + new Vector3(0f, -0.05f, 0f),
                fov = 30f, focus = 3.1f, aperture = 2.0f, seconds = 6f,
            });
            shots.Add(new Shot   // low close-up on Flex, rim-lit, slow push in
            {
                speaker = "FLEX", text = "First time. Hopefully the last. I'm Flex. I need to find five lights before the Greys do.",
                camFrom = flexFace + new Vector3(-1.1f, -0.55f, -1.5f), camTo = flexFace + new Vector3(-0.85f, -0.45f, -1.1f),
                lookFrom = flexFace + new Vector3(0f, -0.05f, 0f), lookTo = flexFace,
                fov = 30f, focus = 1.6f, aperture = 1.8f, seconds = 6f,
            });
            shots.Add(new Shot   // two-shot, Nyx dips to let him on
            {
                speaker = "NYX", text = "I'm Nyx! I'm small but I'm fast, and I've never left this forest, so this is GREAT. Hop on, Fell-From-The-Sky.",
                camFrom = new Vector3(2.8f, 1.3f, -3.6f), camTo = new Vector3(2.2f, 1.2f, -3.0f),
                lookFrom = new Vector3(-0.6f, 1.2f, -0.8f), lookTo = new Vector3(-0.7f, 1.1f, -0.9f),
                fov = 34f, focus = 3.8f, aperture = 2.4f, seconds = 7f,
            });
        }

        void Next()
        {
            shot = (shot + 1) % shots.Count;
            shotT = 0f;
            speaking = shots[shot].speaker;
            talkPulse = 1f;
            shots[shot].onStart?.Invoke(this);
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var touch = UnityEngine.InputSystem.Touchscreen.current;
            if ((kb != null && kb.spaceKey.wasPressedThisFrame) || (mouse != null && mouse.leftButton.wasPressedThisFrame) ||
                (touch != null && touch.primaryTouch.press.wasPressedThisFrame)) Next();

            var s = shots[shot];
            shotT += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(shotT / s.seconds));
            cam.transform.position = Vector3.Lerp(s.camFrom, s.camTo, k) + new Vector3(Mathf.Sin(Time.time * 0.7f), Mathf.Sin(Time.time * 0.9f) * 0.6f, 0f) * 0.012f;
            cam.transform.rotation = Quaternion.LookRotation(Vector3.Lerp(s.lookFrom, s.lookTo, k) - cam.transform.position);
            cam.fieldOfView = s.fov;
            dof.focusDistance.value = s.focus; dof.aperture.value = s.aperture;

            // Ember flicker, shafts sway.
            if (emberLight != null) emberLight.intensity = 1.9f + Mathf.PerlinNoise(Time.time * 3f, 0f) * 0.8f;
            talkPulse = Mathf.Max(0f, talkPulse - Time.deltaTime * 0.8f);

            // Nyx hovers and bobs; when she talks she bounces a little more.
            if (nyxRoot != null)
            {
                float bob = Mathf.Sin(Time.time * 2.1f) * 0.08f + (speaking == "NYX" ? Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.05f : 0f);
                float dip = shot == 3 ? Mathf.SmoothStep(0f, -0.55f, Mathf.Clamp01((shotT - 2.5f) / 1.5f)) : 0f;
                nyxRoot.position = nyxHome + new Vector3(0f, bob + dip, 0f);
            }
        }

        void LateUpdate()
        {
            // Small acting on top of the idle/hover animations: the speaker nods and tilts while talking.
            if (flexHead != null && speaking == "FLEX")
                flexHead.localRotation *= Quaternion.Euler(Mathf.Sin(Time.time * 7f) * 4f, Mathf.Sin(Time.time * 2.5f) * 5f, 0f);
            if (nyxHead != null && speaking == "NYX")
                nyxHead.localRotation *= Quaternion.Euler(Mathf.Sin(Time.time * 8f) * 6f, Mathf.Sin(Time.time * 3f) * 8f, 0f);
        }

        // ---------------------------------------------------------------- speech box

        GUIStyle body, nameTag, panelStyle, tagStyle;

        void OnGUI()
        {
            var s = shots[shot];
            float scale = Screen.height / 932f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float w = Screen.width / scale, h = 932f;
            if (body == null)
            {
                body = new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true, richText = true };
                body.normal.textColor = new Color(0.95f, 0.97f, 1f);
                nameTag = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                nameTag.normal.textColor = Color.white;
                panelStyle = new GUIStyle { border = new RectOffset(20, 20, 20, 20) };
                panelStyle.normal.background = Rounded(64, 64, 18, 2.5f, new Color(0.04f, 0.06f, 0.14f, 0.86f), new Color(0.86f, 0.93f, 1f, 0.95f));
                tagStyle = new GUIStyle { border = new RectOffset(14, 14, 14, 14) };
                tagStyle.normal.background = Rounded(32, 32, 13, 0f, Color.white, Color.white);
            }
            // Letterbox bars for a cinematic frame.
            var c = GUI.color; GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0, 0, w, 46), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, h - 46, w, 46), Texture2D.whiteTexture);
            GUI.color = c;

            float bw = Mathf.Min(w - 40, 760), bx = (w - bw) / 2, bh = 150, by = h - 46 - bh - 22;
            float appear = Mathf.Clamp01(shotT / 0.25f);
            GUI.color = new Color(1, 1, 1, appear);
            GUI.Box(new Rect(bx, by, bw, bh), GUIContent.none, panelStyle);
            if (!string.IsNullOrEmpty(s.speaker))
            {
                var tagCol = s.speaker == "NYX" ? new Color(0.55f, 0.3f, 0.95f) : new Color(0.2f, 0.62f, 0.32f);
                var keep = GUI.color; GUI.color = new Color(tagCol.r, tagCol.g, tagCol.b, keep.a);
                GUI.Box(new Rect(bx + 24, by - 18, 120, 36), GUIContent.none, tagStyle);
                GUI.color = keep;
                GUI.Label(new Rect(bx + 24, by - 18, 120, 36), s.speaker, nameTag);
            }
            // Typewriter text.
            int chars = Mathf.Min(s.text.Length, Mathf.FloorToInt(shotT * 45f));
            string shown = s.text.Substring(0, chars);
            var style = body; if (string.IsNullOrEmpty(s.speaker)) { style = new GUIStyle(body) { fontStyle = FontStyle.Italic, alignment = TextAnchor.MiddleCenter }; }
            GUI.Label(new Rect(bx + 28, by + 26, bw - 56, bh - 44), shown, style);
            if (chars >= s.text.Length && Mathf.Repeat(Time.time, 1f) < 0.6f) GUI.Label(new Rect(bx + bw - 44, by + bh - 40, 30, 30), "▼", nameTag);
            GUI.color = c;
        }

        /// <summary>A rounded panel with a thin bright edge, drawn 9-slice so corners stay crisp at any size.</summary>
        static Texture2D Rounded(int w, int h, int r, float edgeWidth, Color fill, Color edge)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float qx = Mathf.Max(Mathf.Abs(px - w / 2f) - (w / 2f - r), 0f), qy = Mathf.Max(Mathf.Abs(py - h / 2f) - (h / 2f - r), 0f);
                float d = Mathf.Sqrt(qx * qx + qy * qy) - r;                 // signed distance to the rounded edge
                float inside = Mathf.Clamp01(0.5f - d);
                float onEdge = edgeWidth > 0f ? Mathf.Clamp01(edgeWidth + 0.5f - Mathf.Abs(d + edgeWidth)) : 0f;
                var c = Color.Lerp(fill, edge, onEdge);
                c.a *= inside;
                t.SetPixel(x, y, c);
            }
            t.Apply(); return t;
        }
    }
}
