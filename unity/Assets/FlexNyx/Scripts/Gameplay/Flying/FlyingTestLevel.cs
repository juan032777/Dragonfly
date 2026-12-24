using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Side-scroll flying level. Nyx flaps, dives and Flex fires with the HTML game's exact numbers (NyxFlight,
    /// FlexFire); what spawns and what hurts comes from FlyingRules (index8.html's Ancient Forest rules for e1).
    /// Art comes from the level's Blender props (Resources/HubProps_ancientforest) when imported, simple shapes
    /// otherwise. The simulation runs at a fixed 60 steps per second, like the HTML game.
    /// </summary>
    [NoAutoStaticsCleanup] // only constant colours and a cached texture are static
    public partial class FlyingTestLevel : MonoBehaviour
    {
        [Tooltip("Optional. Uses its id, name and duration (e1 Ancient Forest by default).")]
        public LevelData level;
        // Not saved in the scene, so the HTML numbers in FlyingTuning.cs stay the single source of truth.
        [System.NonSerialized] public FlyingTuning tuning = new FlyingTuning();
        public int startingLives = 3;

        const float StepSeconds = 1f / 60f;
        const float RefScreenHeight = 932f; // HTML layout was designed on a 932 pt tall phone
        const string ArtSet = "ancientforest";

        enum Phase { Ready, Playing, Paused, Cleared, GameOver }

        Phase phase;
        float accumulator;
        float gameW, gameH;
        int readyFrames, endStars, endMoths;
        bool newBest;

        NyxFlight nyx;
        FlexFire fire;
        FlyInput input;
        FlyingRules rules;
        PropSet art;
        LevelFx fx;
        float hurtFlash;

        Camera cam;
        Vector3 camHome;
        float shake;
        Transform nyxRoot, flexBody;
        CharacterRig nyxRig, flexRig;
        readonly List<Transform> wings = new List<Transform>();
        readonly List<Renderer> nyxRenderers = new List<Renderer>();
        readonly List<Transform> shotViews = new List<Transform>();
        readonly List<Transform> fireflies = new List<Transform>();
        readonly List<(Transform view, float parallax, float span)> scenery = new List<(Transform, float, float)>();
        Transform shotRoot, dynamicRoot;
        Material barkMat, leafMat, leafDarkMat, mothMat, goldMat, windMat, waspMat, beetleMat, frogMat, shotMat;

        class Pop { public Vector3 world; public string text; public bool golden; public float t; }
        readonly List<Pop> pops = new List<Pop>();
        string toast; float toastT;

        // Power-ups: orb colours (HTML: blue Slow-Mo, violet Ghost, orange Magnet), auras, and charges for the bar.
        static readonly Color SlowCol = new Color(0.4f, 0.78f, 1f), GhostCol = new Color(0.8f, 0.6f, 1f), MagnetCol = new Color(1f, 0.6f, 0.25f);
        static Color PickupColor(FlyingRules.PickupKind k) => k == FlyingRules.PickupKind.SlowMo ? SlowCol : k == FlyingRules.PickupKind.Ghost ? GhostCol : MagnetCol;
        Renderer ghostAura, magnetAura, slowAura;
        float slowTint;
        /// <summary>Charges for the tap-to-use power-up bar. The moth shop will fill these; the editor's C key adds one of each.</summary>
        readonly int[] charges = new int[4];   // Slow-Mo, Ghost, Magnet, Infinite
        const int InfiniteCharge = 3;
        static readonly Color InfCol = new Color(1f, 0.82f, 0.2f);
        InfiniteForm form;

        float NyxX => gameW * tuning.nyxScreenXFraction;
        string LevelId => testLevel ?? (level != null ? level.id : "e1");
        // Each level's music (Resources/Music). Ancient Forest plays Bolt's lullaby as a forest waltz.
        // The Fire Realm has its own dark version, and the Inferno Drake a heavier one. Other levels are still silent.
        string MusicTrack => IsBoss ? (Drake ? "InfernoDrake" : null) : LevelId == "e1" || LevelId == "e2" ? "AncientForest" : LevelId.StartsWith("f") ? "FireRealm" : null;
        string LevelName => IsBoss ? BossName : LevelId == "e2" ? "Jungle Canopy" : testLevel == "f1" ? "Volcanic Hellscape" : testLevel == "f4" ? "Lava Cavern" : testLevel == "f5" ? "Firestorm"
                          : level != null ? level.displayName : "Ancient Forest";
        float LevelSeconds => level != null && level.durationSeconds > 0f ? level.durationSeconds : 80f;

        // ---------------------------------------------------------------- setup

        void Awake()
        {
            level = HubSession.LevelOr(level); // the level picked in the hub, if we came from there
            if (BossChase.FromFoot && BossChase.TestDrake) testLevel = "f6";
            drakeOutside = BossChase.Returning && BossChase.Drake;
            if (BossChase.Returning) testBoss = testBoss || BossChase.TestBoss;
            Application.targetFrameRate = 60; // phones default to 30
            nyx = new NyxFlight(tuning);
            fire = new FlexFire(tuning);
            input = new FlyInput { IsOnFireButton = OnFireButton, IsOnUi = OnUi };
            art = PropSet.Load(ArtSet);
            fx = gameObject.AddComponent<LevelFx>();
            fire.Fired += () =>
            {
                fx.Play("Shot", 0.7f, 0.08f, 0.05f);
                fx.Burst(ToWorld(NyxX + tuning.shotOffset.x, nyx.Y + tuning.shotOffset.y, -0.3f), new Color(1f, 0.75f, 0.3f), 3, 1.2f, 0.08f, 0.15f);
            };

            SetUpCamera();
            MakeMaterials();
            BuildLighting();
            BuildScenery();
            BuildNyx();
            form = new GameObject("Infinite form").AddComponent<InfiniteForm>();
            form.transform.SetParent(transform, false);
            var nyxOnly = nyxRig != null ? (IEnumerable<Renderer>)nyxRig.Renderers : nyxRenderers.FindAll(r => flexBody == null || r.transform != flexBody);
            form.Init(fx, nyxOnly);
            shotRoot = new GameObject("Shots").transform;
            shotRoot.SetParent(transform, false);
            dynamicRoot = new GameObject("Trees+Enemies+Moths").transform;
            dynamicRoot.SetParent(transform, false);
            Restart();
        }

        void SetUpCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            gameH = tuning.referenceGameHeight;
            cam.fieldOfView = 35f;
            // Distance at which the playfield height exactly fills the screen at z = 0.
            float halfH = gameH / tuning.pixelsPerUnit / 2f;
            float dist = halfH / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            camHome = new Vector3(0f, 0f, -dist);
            cam.transform.SetPositionAndRotation(camHome, Quaternion.identity);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.025f, 0.075f, 0.035f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.025f, 0.075f, 0.035f);   // = the sky, so far trees melt into it
            RenderSettings.fogStartDistance = dist + 4f;
            RenderSettings.fogEndDistance = dist + 52f;
            UpdateWidth();
        }

        void UpdateWidth() { gameW = gameH * cam.aspect; if (rules != null) rules.gameW = gameW; }

        void BuildLighting()
        {
            if (FindAnyObjectByType<Light>() != null) return;
            // Moonlight: soft green-white key from the upper left, dim green fill (HTML Ancient Forest palette).
            var moon = new GameObject("Moonlight").AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.intensity = 1.35f;
            moon.color = new Color(0.82f, 1f, 0.78f);
            moon.transform.rotation = Quaternion.Euler(35f, 25f, 0f);
            moon.transform.SetParent(transform, false);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.22f, 0.34f, 0.24f);
        }

        Material Mat(Color c, float smooth = 0.25f, Color? glow = null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(shader) { color = c };
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (glow.HasValue)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", glow.Value);
            }
            return m;
        }

        void MakeMaterials()
        {
            barkMat = Mat(new Color(0.30f, 0.20f, 0.12f), 0.15f);
            leafMat = Mat(new Color(0.16f, 0.42f, 0.14f), 0.35f);
            leafDarkMat = Mat(new Color(0.08f, 0.22f, 0.10f), 0.2f);
            mothMat = Mat(new Color(0.85f, 0.75f, 1f), 0.5f, new Color(0.7f, 0.5f, 1f) * 1.6f);
            goldMat = Mat(new Color(1f, 0.85f, 0.3f), 0.7f, new Color(1f, 0.7f, 0.1f) * 2.2f);
            windMat = Mat(new Color(0.7f, 0.92f, 1f, 1f), 0.8f, new Color(0.4f, 0.8f, 1f) * 1.8f);
            waspMat = Mat(new Color(0.95f, 0.75f, 0.12f), 0.5f);
            beetleMat = Mat(new Color(0.25f, 0.35f, 0.55f), 0.8f);
            frogMat = Mat(new Color(0.23f, 0.54f, 0.13f), 0.6f);
            shotMat = Mat(new Color(1f, 0.85f, 0.3f), 0.5f, new Color(1f, 0.6f, 0.1f) * 2.5f);
        }

        void BuildScenery()
        {
            if (FireWorldId) { BuildFireScenery(); return; }
            if (JungleId) { BuildJungleScenery(); return; }
            var root = new GameObject("Scenery").transform;
            root.SetParent(transform, false);
            sceneryRoot = root;
            float ppu = tuning.pixelsPerUnit, floorY = -gameH / ppu / 2f;

            // Moon, far behind everything (does not scroll).
            var moon = Model("Moon", root);
            if (moon == null)
            {
                moon = Prim(PrimitiveType.Sphere, root, Mat(new Color(0.75f, 1f, 0.62f), 0.1f, new Color(0.55f, 0.9f, 0.45f) * 1.2f));
                moon.localScale = Vector3.one * 5f;
            }
            else moon.localScale = Vector3.one * 5f;
            moon.position = new Vector3(10f, 6.2f, 26f);   // behind every tree layer
            moon.localScale = Vector3.one * 3.6f;
            moon.SetParent(transform, true); sceneryMoon = moon;   // it stays when the forest sinks away in the finale

            // Ground strip along the floor, and forest floor dressing that scrolls with the action.
            var ground = Prim(PrimitiveType.Cube, root, Mat(new Color(0.09f, 0.19f, 0.05f), 0.1f));
            ground.position = new Vector3(0f, floorY - 0.3f, 2f);
            ground.localScale = new Vector3(120f, 0.6f, 10f);

            // Parallax layers: far misty tree line, mid trees, near ferns and mushrooms.
            string[] farKinds = { "BgTree", "BgTreeTall" };
            for (int layer = 0; layer < 3; layer++)
            {
                float z = 7f + layer * 7f;
                float parallax = 0.5f - layer * 0.14f;
                float span = 46f + layer * 18f;
                int count = 9 + layer * 3;
                // HTML Ancient Forest background trees are dark blue silhouettes (treeCol), so the green
                // obstacle trees read clearly in front of them.
                var col = Color.Lerp(new Color(0.06f, 0.11f, 0.17f), new Color(0.035f, 0.07f, 0.11f), layer / 2f);
                var layerMat = Mat(col, 0.1f);
                for (int i = 0; i < count; i++)
                {
                    float x = -span / 2f + i * span / count + (float)Random.value * 1.5f;
                    float size = 4.5f + Random.value * 3f + layer * 2.2f;
                    var v = Model(farKinds[i % 2], root);
                    if (v != null)
                    {
                        v.localScale = Vector3.one * size;
                        v.position = new Vector3(x, floorY, z);
                        v.rotation = Quaternion.Euler(0f, Random.value * 360f, 0f);
                        foreach (var r in v.GetComponentsInChildren<Renderer>())
                        {
                            var mats = r.sharedMaterials;
                            for (int k = 0; k < mats.Length; k++) mats[k] = layerMat;
                            r.sharedMaterials = mats;
                        }
                    }
                    else
                    {
                        v = Prim(PrimitiveType.Sphere, root, layerMat);
                        v.localScale = new Vector3(size * 0.9f, size * 1.3f, 1f);
                        v.position = new Vector3(x, floorY + size * 0.35f, z);
                    }
                    scenery.Add((v, parallax, span));
                }
            }
            // Fireflies drifting in the middle distance.
            var flyMat = Mat(new Color(0.75f, 1f, 0.5f), 0f, new Color(0.6f, 1f, 0.35f) * 2.2f);
            var ball = FlexNyx.Gameplay.Hub.HubArt.LowSphere();
            for (int i = 0; i < 36; i++)
            {
                var f = Prim(PrimitiveType.Sphere, root, flyMat);
                f.GetComponent<MeshFilter>().sharedMesh = ball;
                f.localScale = Vector3.one * (0.05f + Random.value * 0.04f);
                f.position = new Vector3(-20f + Random.value * 40f, -3.5f + Random.value * 8f, 1.5f + Random.value * 5f);
                scenery.Add((f, 0.7f, 40f));
                fireflies.Add(f);
            }

            // Near ground cover in front of the trees' feet.
            string[] near = { "Fern", "Mushrooms", "Fern", "Rock" };
            for (int i = 0; i < 16; i++)
            {
                var v = Model(near[i % near.Length], root);
                if (v == null) break;
                float x = -24f + i * 3.1f + Random.value;
                v.localScale = Vector3.one * (0.7f + Random.value * 0.5f);
                v.position = new Vector3(x, floorY, 0.9f + Random.value * 1.2f);
                v.rotation = Quaternion.Euler(0f, Random.value * 360f, 0f);
                scenery.Add((v, 1f, 50f));
            }
        }

        void BuildNyx()
        {
            nyxRoot = new GameObject("Nyx").transform;
            nyxRoot.SetParent(transform, false);
            // Blender models (Art/Characters) when imported; simple shapes otherwise.
            nyxRig = CharacterRig.SpawnNyx(nyxRoot, 1.1f, Vector3.right);
            if (nyxRig != null)
            {
                flexRig = CharacterRig.SeatRider(nyxRig);
                nyxRenderers.AddRange(nyxRoot.GetComponentsInChildren<Renderer>());
                return;
            }
            var body = Prim(PrimitiveType.Capsule, nyxRoot, Mat(new Color(0.55f, 0.25f, 0.85f)));
            body.localRotation = Quaternion.Euler(0f, 0f, 90f);
            body.localScale = new Vector3(0.16f, 0.32f, 0.16f);
            for (int i = 0; i < 4; i++)
            {
                var pivot = new GameObject("Wing" + i).transform;
                pivot.SetParent(nyxRoot, false);
                pivot.localPosition = new Vector3(i < 2 ? 0.06f : -0.08f, 0.05f, i % 2 == 0 ? -0.05f : 0.05f);
                var wing = Prim(PrimitiveType.Cube, pivot, Mat(new Color(0.75f, 0.85f, 1f)));
                wing.localPosition = new Vector3(0f, 0.17f, 0f);
                wing.localScale = new Vector3(0.12f, 0.34f, 0.02f);
                wings.Add(pivot);
            }
            flexBody = Prim(PrimitiveType.Capsule, nyxRoot, Mat(new Color(0.18f, 0.45f, 0.25f)));
            flexBody.localPosition = new Vector3(0.02f, 0.2f, 0f);
            flexBody.localScale = new Vector3(0.09f, 0.11f, 0.09f);
            nyxRenderers.AddRange(nyxRoot.GetComponentsInChildren<Renderer>());
        }

        Transform Prim(PrimitiveType type, Transform parent, Material mat)
        {
            var go = BuildSafe.Primitive(type);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col); // collisions are checked in code, like the HTML game
            go.transform.SetParent(parent, false);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        /// <summary>
        /// A Blender prop under a holder object, so the holder can be moved, turned and scaled freely while the
        /// model keeps its import rotation (Blender's axis change). Null when the props are not imported.
        /// </summary>
        PropSet jungleSet;
        Transform Model(string name, Transform parent)
        {
            var prefab = art != null ? art.Get(name) : null; if (prefab == null && JungleId) prefab = (jungleSet ??= PropSet.Load("jungle"))?.Get(name);
            if (prefab == null) return null;
            var holder = new GameObject(name).transform;
            holder.SetParent(parent, false);
            var go = Instantiate(prefab, holder);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = prefab.transform.localRotation;
            go.transform.localScale = prefab.transform.localScale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return holder;
        }

        // ---------------------------------------------------------------- loop

        void Restart()
        {
            rules?.ClearAll();
            form?.End();
            rules = new FlyingRules(LevelId, LevelSeconds, gameH, gameW, tuning, startingLives, System.Environment.TickCount);
            rules.Removed += v => { if (v != null) Destroy(v.gameObject); };
            rules.Popup += (x, y, text, golden) => pops.Add(new Pop { world = ToWorld(x, y, -0.5f), text = text, golden = golden });
            rules.Toast += Toast;
            rules.Hurt += why =>
            {
                shake = 0.35f; hurtFlash = 0.45f;
                fx.Play("Hurt", 0.9f, 0.02f);
                fx.Burst(ToWorld(NyxX, nyx.Y, -0.4f), new Color(1f, 0.35f, 0.4f), 14, 2.6f, 0.13f, 0.45f);
                if (why == "floor") nyx.ClampInside(gameH);
            };
            rules.MothCollected += (x, y, golden) =>
            {
                fx.Play(golden ? "MothGold" : "Moth", golden ? 0.9f : 0.8f, 0.03f);
                fx.Burst(ToWorld(x, y, -0.4f), golden ? new Color(1f, 0.8f, 0.25f) : new Color(0.7f, 0.5f, 1f), golden ? 14 : 8, golden ? 2.4f : 1.8f, golden ? 0.15f : 0.11f);
            };
            rules.FoeKilled += (x, y, beetle) =>
            {
                fx.Play(beetle ? "Crack" : "Pop", 0.85f, 0.06f);
                fx.Burst(ToWorld(x, y, -0.3f), beetle ? new Color(0.4f, 0.65f, 1f) : new Color(1f, 0.8f, 0.2f), beetle ? 16 : 12, 2.8f, 0.14f, 0.5f);
            };
            rules.ArmorHit += (x, y) => { fx.Play("Armor", 0.7f); fx.Burst(ToWorld(x, y, -0.3f), new Color(0.75f, 0.85f, 1f), 5, 1.5f, 0.08f, 0.2f); };
            rules.WindGrabbed += (x, y) => { fx.Play("Wind", 0.9f, 0f); fx.Burst(ToWorld(x, y, -0.4f), new Color(0.6f, 0.9f, 1f), 20, 3f, 0.14f, 0.6f); };
            rules.FrogLeaped += (x, y) => fx.Play("Croak", 0.8f, 0.1f);
            rules.JetWarn += (x, top) => fx.Play("Whoosh", 0.35f, 0.1f, 0.3f);
            rules.WispSpat += (x, y) => fx.Play("Shot", 0.35f, 0.15f, 0.1f);
            rules.PickupGrabbed += (x, y, k) => PowerOn(k, ToWorld(x, y, -0.4f));
            rules.GhostUsed += (x, y) =>
            {
                fx.Play("GhostPass", 0.9f, 0f);
                fx.Burst(ToWorld(NyxX, nyx.Y, -0.4f), GhostCol, 22, 2.6f, 0.16f, 0.6f);
                fx.Burst(ToWorld(x, y, -0.2f), new Color(0.45f, 0.8f, 0.35f), 26, 3.2f, 0.2f, 0.7f);   // the tree fades into leaves
            };
            rules.PowerFaded += k => { if (k == FlyingRules.PickupKind.SlowMo) fx.SetMusicPitch(1f); };
            rules.InfiniteStarted += () =>
            {
                form.Begin();
                fx.Play("InfiniteOn", 1f, 0f);
                fx.PlayMusic("Infinite", 0.4f);
            };
            rules.InfiniteEnded += () => { form.End(); fx.PlayMusic(MusicTrack, 1f); };
            rules.Smashed += (x, y) =>
            {
                fx.Play("Crack", 0.55f, 0.12f, 0.06f);
                fx.Burst(ToWorld(x, y, -0.3f), InfCol, 14, 3.2f, 0.14f, 0.5f);
                fx.Burst(ToWorld(x, y, -0.2f), new Color(0.45f, 0.8f, 0.35f), 10, 2.6f, 0.16f, 0.6f);
            };
            WireCourse(); if (JungleId) WireJungle();
            fx.SetMusicPitch(1f);
            fx.Play("LevelStart", 0.8f, 0f);
            fx.PlayMusic(MusicTrack);
            nyx.Reset(gameH);
            fire.Reset();
            StartBoss();
            accumulator = 0f;
            readyFrames = 90;
            phase = Phase.Ready;
            pops.Clear();
        }

        void Toast(string msg) { toast = msg; toastT = 2.6f; }

        /// <summary>Sound and sparkle for a power-up turning on (orb grabbed or charge tapped).</summary>
        void PowerOn(FlyingRules.PickupKind k, Vector3 at)
        {
            var c = PickupColor(k);
            fx.Play(k == FlyingRules.PickupKind.SlowMo ? "SlowMo" : k == FlyingRules.PickupKind.Ghost ? "Ghost" : "Magnet", 0.9f, 0f);
            fx.Burst(at, c, 22, 3f, 0.15f, 0.6f);
            if (k == FlyingRules.PickupKind.SlowMo) { fx.SetMusicPitch(0.82f); slowTint = 1f; }
        }

        void UseInfinite()
        {
            if (phase != Phase.Playing || charges[InfiniteCharge] <= 0 || rules.Infinite) return;
            charges[InfiniteCharge]--;
            rules.StartInfinite(1800);   // tapped from the bar: the rest of the level, at least 30 s
        }

        void UseCharge(FlyingRules.PickupKind k)
        {
            int i = (int)k;
            if (phase != Phase.Playing || charges[i] <= 0) return;
            if (k == FlyingRules.PickupKind.SlowMo && rules.SlowMo) return;
            if (k == FlyingRules.PickupKind.Ghost && rules.GhostArmed) return;
            if (k == FlyingRules.PickupKind.Magnet && rules.MagnetActive) return;
            charges[i]--;
            rules.Activate(k);
            PowerOn(k, ToWorld(NyxX, nyx.Y, -0.4f));
        }

        void Update()
        {
#if UNITY_EDITOR
            // Test keys: B autopilot, G no damage (any time, so they work during "Get ready" too).
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.bKey.wasPressedThisFrame) { autopilot = !autopilot; Toast(autopilot ? "Autopilot on (B)" : "Autopilot off"); }
            if (kb != null && kb.gKey.wasPressedThisFrame) { god = !god; Toast(god ? "No damage (G)" : "Damage on"); }
            if (kb != null && kb.cKey.wasPressedThisFrame) { for (int i = 0; i < charges.Length; i++) charges[i]++; Toast("+1 charge of each power-up (C)"); }
            if (kb != null && kb.jKey.wasPressedThisFrame && phase == Phase.Playing) rules.SpawnJar();
            FireTestKeys(kb);
            if (kb != null && kb.nKey.wasPressedThisFrame && phase == Phase.Playing) rules.SkipSection();
            if (kb != null && kb.oKey.wasPressedThisFrame) { testBoss = !testBoss; Restart(); Toast(testBoss ? "Boss test: The Great Owl (O)" : "Back to Ancient Forest"); }
            rules.God = god;
#endif
            // Pause: Esc or P on a keyboard, Start on a controller.
            var keys = UnityEngine.InputSystem.Keyboard.current;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            if ((keys != null && (keys.escapeKey.wasPressedThisFrame || keys.pKey.wasPressedThisFrame)) ||
                (pad != null && pad.startButton.wasPressedThisFrame))
                SetPaused(phase != Phase.Paused);
            // Controller: d-pad left / up / right use a Slow-Mo / Ghost / Magnet charge.
            if (pad != null)
            {
                if (pad.dpad.left.wasPressedThisFrame) UseCharge(FlyingRules.PickupKind.SlowMo);
                if (pad.dpad.up.wasPressedThisFrame) UseCharge(FlyingRules.PickupKind.Ghost);
                if (pad.dpad.right.wasPressedThisFrame) UseCharge(FlyingRules.PickupKind.Magnet);
                if (pad.dpad.down.wasPressedThisFrame) UseInfinite();
            }
            UpdateWidth();
            input.Poll();
            accumulator += Mathf.Min(Time.deltaTime, 0.1f);
            while (accumulator >= StepSeconds)
            {
                SimStep();
                accumulator -= StepSeconds;
            }
            SyncViews();
        }

        void SimStep()
        {
            if (phase == Phase.Paused) { input.ConsumeEvents(); return; }
            if (phase == Phase.Ready)
            {
                // A short "Get ready" where Nyx hovers; the first tap starts early.
                readyFrames--;
                if (input.FlapPresses > 0 || readyFrames <= 0) { phase = Phase.Playing; backAtLantern = false; }
                input.ConsumeEvents();
                return;
            }
            if (phase != Phase.Playing)
            {
                if (input.FlapPresses > 0 && phase == Phase.Cleared && AfterStory()) { input.ConsumeEvents(); return; }
                if (input.FlapPresses > 0) Restart();
                input.ConsumeEvents();
                return;
            }

#if UNITY_EDITOR
            if (autopilot) { if (boss != null) AutoBoss(); else Autopilot(); }
#endif
            // Input -> Nyx and Flex (same order as the HTML game: touch events, then update()).
            for (int i = 0; i < input.FlapPresses; i++) if (nyx.Press()) { fx.Play("Flap", 0.75f, 0.07f, 0.06f); BossTap(); }
            if (!input.FlapHeld && nyx.Holding && !PilotOn) nyx.Release();
            fire.Held = input.FireHeld;
            if (input.FirePressed) fire.TryFire(NyxX, nyx.Y);
            input.ConsumeEvents();

            StepCourseFlight();
            nyx.Step();
            ClampCourseFlight();
            if (nyx.OutOfBounds(gameH) && (rules.Invincible > 0 || rules.Infinite)) nyx.ClampInside(gameH);
            fire.Step(NyxX, nyx.Y, gameW + 40f);
            rules.Step(NyxX, nyx.Y, fire.Shots);
            StepBoss();
            ScrollScenery(rules.Speed);

            if (phase == Phase.Cleared) return;
            if (rules.Dead) { Difficulty.Lost("fly" + (level != null ? level.name : "")); phase = Phase.GameOver; fx.Play("GameOver", 0.9f, 0f); fx.StopMusic(0.8f); return; }
            if (rules.Cleared) Finish();
        }

#if UNITY_EDITOR
        bool autopilot, god;
        bool PilotOn => autopilot && rules.Course;
        int autoCool;

        /// <summary>The pilot for hand-placed levels: the rules know the way, this only taps and dives.</summary>
        void CoursePilot()
        {
            float target = rules.BotTarget(NyxX, nyx.Y, true);
            if (autoCool > 0) autoCool--;
            if (nyx.Holding && target - nyx.Y < 70f) nyx.Release();
            if (!nyx.Holding && target - nyx.Y > 120f && autoCool == 0) { nyx.Press(); autoCool = 12; }
            else if (nyx.Y > target + 6f && nyx.VY > -3f && autoCool == 0) { nyx.Press(); nyx.Release(); autoCool = 6; }
            bool shoot = false;
            foreach (var e in rules.foes) if (e.x > NyxX && Mathf.Abs(e.y - (nyx.Y - 8f)) < e.r + 8f) shoot = true;
            foreach (var p in rules.pods) if (p.x > NyxX && p.x < NyxX + 500f && Mathf.Abs(p.y - (nyx.Y - 8f)) < p.r + 6f) shoot = true;
            if (shoot) fire.TryFire(NyxX, nyx.Y);
        }

        /// <summary>Editor test helper (B): flies past trees, chases moths and shoots, for screenshots and checks.</summary>
        void Autopilot()
        {
            if (rules.Course) { CoursePilot(); return; }
            float x = NyxX, target = gameH * 0.5f;
            FlyingRules.Tree next = null;
            foreach (var o in rules.trees)
                if (o.Cx + o.Rx > x - 20f && o.Cx - o.Rx < x + 320f && (next == null || o.Cx < next.Cx)) next = o;
            if (next != null)
            {
                float top = 30f, bottom = gameH - 40f;
                foreach (var o in rules.trees)
                    if (Mathf.Abs(o.Cx - next.Cx) < 4f)
                    {
                        if (o.bottom) bottom = Mathf.Min(bottom, o.Cy - o.Ry - 26f);
                        else top = Mathf.Max(top, o.Cy + o.Ry + 26f);
                    }
                target = (top + bottom) / 2f;
            }
            else
            {
                FlyingRules.Moth best = null;
                foreach (var m in rules.moths) if (m.x > x && (best == null || m.x < best.x)) best = m;
                if (best != null) target = best.y;
                foreach (var o in rules.pickups) if (o.x > x && o.x < x + 300f) { target = o.y + o.Bob; break; }
            }
            if (rules.jar != null && rules.jar.x > x - 10f) target = rules.jar.y + rules.jar.Bob;   // always go for the jar
            if (autoCool > 0) autoCool--;
            if (nyx.Y > target + 6f && nyx.VY > -3f && autoCool == 0) { nyx.Press(); autoCool = 6; }
            if (nyx.Holding) nyx.Release();
            bool foeAhead = false;
            foreach (var e in rules.foes) if (e.x > x && Mathf.Abs(e.y - (nyx.Y - 8f)) < e.r + 8f) foeAhead = true;
            if (foeAhead) fire.TryFire(NyxX, nyx.Y);
        }
#endif

#if !UNITY_EDITOR
        const bool PilotOn = false;
#endif

        void Finish()
        {
            phase = Phase.Cleared;
            endStars = rules.Stars;
            endMoths = rules.RunMoths;
            var before = GameState.Data.progress.Level(LevelId);
            newBest = before == null || rules.Score / 10 > before.score;
            if (testLevel == null) GameState.RecordLevel(LevelId, rules.Score / 10, endStars, endMoths);   // editor test levels don't count
            SavePages();
            GameState.AddMoths(endMoths);
            GameState.Save();
            fx.Play("LevelClear", 0.9f, 0f);
            fx.StopMusic(1.2f);
            StartCoroutine(StarSounds());
        }

        System.Collections.IEnumerator StarSounds()
        {
            yield return new WaitForSecondsRealtime(1.0f);
            fx.PlaySequence("Star", endStars, 0.28f, 0.9f);
        }

        void SetPaused(bool on)
        {
            if (on && (phase == Phase.Playing || phase == Phase.Ready)) { resumeTo = phase; phase = Phase.Paused; fx.PauseMusic(true); }
            else if (!on && phase == Phase.Paused) { phase = resumeTo; accumulator = 0f; fx.PauseMusic(false); }
        }
        Phase resumeTo;

        // Leaving the app (call, home button) pauses the level.
        void OnApplicationPause(bool paused) { if (paused) SetPaused(true); }
        void OnApplicationFocus(bool focus) { if (!focus && !Application.isEditor) SetPaused(true); }

        void ScrollScenery(float speedPx)
        {
            float dx = speedPx / tuning.pixelsPerUnit;
            foreach (var (view, parallax, span) in scenery)
            {
                var p = view.position;
                p.x -= dx * parallax;
                if (p.x < -span / 2f) p.x += span;
                view.position = p;
            }
        }

        // ---------------------------------------------------------------- views

        Vector3 ToWorld(float x, float y, float z = 0f)
        {
            float ppu = tuning.pixelsPerUnit;
            return new Vector3(x / ppu - gameW / ppu / 2f, (gameH / 2f - y) / ppu, z);
        }

        Transform MakeTree(FlyingRules.Tree o)
        {
            float ppu = tuning.pixelsPerUnit;
            var root = new GameObject(o.bottom ? "Tree" : "Hanging tree").transform;
            root.SetParent(dynamicRoot, false);
            // Pivot at the crown centre; the trunk runs from there to the floor (or up to the canopy).
            float trunkLen = (o.bottom ? gameH - o.Cy : o.Cy) + 60f + (o.slideFrom > 0f ? 380f : 0f);   // moving trunks reach further past the edge
            float tw = o.TrunkW / ppu;
            var trunk = Model(JungleId ? "JungleTrunk" : "TreeTrunk", root);
            if (trunk == null) trunk = Prim(PrimitiveType.Cylinder, root, barkMat);
            else trunk.localScale = Vector3.one; // set below
            if (trunk.GetComponent<MeshFilter>() != null)
            {
                trunk.localScale = new Vector3(tw, trunkLen / ppu / 2f, tw);
                trunk.localPosition = new Vector3(0f, (o.bottom ? -1f : 1f) * trunkLen / ppu / 2f, 0.05f);
            }
            else
            {
                // Blender trunk: 1 unit tall from its base, 1 unit wide.
                trunk.localScale = new Vector3(tw * 1.25f, trunkLen / ppu, tw * 1.25f);
                trunk.localPosition = new Vector3(0f, (o.bottom ? -1f : 1f) * trunkLen / ppu, 0.05f);
                trunk.localRotation = o.bottom ? Quaternion.identity : Quaternion.Euler(180f, 0f, 0f);
            }
            var crown = Model(JungleId ? "JungleCrown" : "TreeCrown", root);
            if (crown == null)
            {
                crown = Prim(PrimitiveType.Sphere, root, leafMat);
                var back = Prim(PrimitiveType.Sphere, root, leafDarkMat);
                back.localScale = new Vector3(o.Rx * 2.2f, o.Ry * 2.1f, o.Rx) / ppu;
                back.localPosition = new Vector3(o.w * 0.2f / ppu, o.Ry * 0.25f / ppu, 0.5f);
            }
            crown.localScale = new Vector3(o.Rx * 2f, o.Ry * 2f, o.Rx * 1.6f) / ppu;
            crown.localRotation = Quaternion.Euler(0f, o.phase * 57f, o.bottom ? 0f : 180f);
            if (o.bottom)
            {
                var roots = Model("TreeRoots", root);
                if (roots != null)
                {
                    roots.localScale = Vector3.one * (o.TrunkW * 2.6f / ppu);
                    roots.localPosition = new Vector3(0f, -(gameH - o.Cy) / ppu, 0.05f);
                }
            }
            return root;
        }

        Transform MakeFoe(FlyingRules.Foe e)
        {
            if (e.kind == FlyingRules.FoeKind.Parrot) { var bird = new GameObject("Parrot").transform; bird.SetParent(dynamicRoot, false); var body = Model("Parrot", bird); if (body != null) { body.localRotation = Quaternion.identity; foreach (float z in new[] { -0.12f, 0.16f }) { var w = Model("ParrotWing", bird); w.name = "wing"; w.localPosition = new Vector3(0.05f, 0.08f, z); } } bird.localScale = Vector3.one * (e.r * 3.3f / tuning.pixelsPerUnit); return bird; }
            var v = Model(e.beetle ? "Beetle" : "Wasp", dynamicRoot);
            float size = e.r * 2.6f / tuning.pixelsPerUnit;
            if (v == null)
            {
                v = Prim(PrimitiveType.Sphere, dynamicRoot, e.beetle ? beetleMat : waspMat);
                v.localScale = new Vector3(size, size * 0.75f, size * 0.75f);
            }
            else v.localScale = Vector3.one * size;
            return v;
        }

        Transform MakeFrog()
        {
            var v = Model("Frog", dynamicRoot);
            if (v == null)
            {
                v = Prim(PrimitiveType.Sphere, dynamicRoot, frogMat);
                v.localScale = new Vector3(0.3f, 0.26f, 0.26f);
            }
            else v.localScale = Vector3.one * 0.45f;
            return v;
        }

        Transform MakeMoth(FlyingRules.Moth m)
        {
            var v = Model(m.golden ? "MothGold" : "Moth", dynamicRoot);
            float size = m.golden ? 0.55f : 0.44f;
            if (v == null)
            {
                v = Prim(PrimitiveType.Sphere, dynamicRoot, m.golden ? goldMat : mothMat);
                v.localScale = Vector3.one * size * 0.6f;
            }
            else v.localScale = Vector3.one * size;
            return v;
        }

        Transform MakeWind()
        {
            var v = Model("WindOrb", dynamicRoot);
            if (v == null)
            {
                v = Prim(PrimitiveType.Sphere, dynamicRoot, windMat);
                v.localScale = Vector3.one * 0.4f;
            }
            else v.localScale = Vector3.one * 0.5f;
            return v;
        }

        Transform MakePickup(FlyingRules.PickupKind k)
        {
            string name = k == FlyingRules.PickupKind.SlowMo ? "SlowMoOrb" : k == FlyingRules.PickupKind.Ghost ? "GhostOrb" : "MagnetOrb";
            var v = Model(name, dynamicRoot);
            var c = PickupColor(k);
            if (v == null)
            {
                v = Prim(PrimitiveType.Sphere, dynamicRoot, Mat(c, 0.8f, c * 1.8f));
                v.localScale = Vector3.one * 0.42f;
            }
            else v.localScale = Vector3.one * 0.8f;   // a bit bigger than the hit area so the icon reads on a phone
            fx.Glow(v, new Color(c.r, c.g, c.b, 0.55f), 1.4f);
            return v;
        }

        /// <summary>Ghost: a violet shimmer round Nyx. Magnet: an orange glow with sparks pulled in. Slow-Mo: a cool blue halo.</summary>
        void SyncAuras(float now)
        {
            var at = ToWorld(NyxX, nyx.Y, -0.35f);
            if (ghostAura == null)
            {
                ghostAura = fx.Glow(transform, GhostCol, 1.6f);
                magnetAura = fx.Glow(transform, MagnetCol, 1.9f);
                slowAura = fx.Glow(transform, SlowCol, 2.2f);
            }
            bool playing = phase == Phase.Playing || phase == Phase.Paused;
            float pulse = 0.5f + 0.5f * Mathf.Sin(now * 5f);
            ghostAura.enabled = playing && rules.GhostArmed;
            ghostAura.transform.position = at;
            ghostAura.transform.localScale = Vector3.one * (1.4f + 0.15f * pulse);
            LevelFx.SetGlow(ghostAura, new Color(GhostCol.r, GhostCol.g, GhostCol.b, 0.35f + 0.2f * pulse));
            magnetAura.enabled = playing && rules.MagnetActive;
            magnetAura.transform.position = at;
            LevelFx.SetGlow(magnetAura, new Color(MagnetCol.r, MagnetCol.g, MagnetCol.b, 0.25f + 0.15f * pulse));
            slowAura.enabled = playing && rules.SlowMo;
            slowAura.transform.position = at;
            LevelFx.SetGlow(slowAura, new Color(SlowCol.r, SlowCol.g, SlowCol.b, 0.18f + 0.08f * pulse));
            if (phase != Phase.Playing) return;
            // Motes: ghost wisps trail off, magnet sparks fly in from a ring.
            if (rules.GhostArmed && Random.value < 0.35f)
                fx.Mote(at + (Vector3)Random.insideUnitCircle * 0.35f, new Vector3(-1.2f, 0.25f, 0f), new Color(0.85f, 0.7f, 1f, 0.8f), 0.12f, 0.6f);
            if (rules.MagnetActive && Random.value < 0.5f)
            {
                var dir = (Vector3)Random.insideUnitCircle.normalized;
                fx.Mote(at + dir * 1.1f, -dir * 2.2f, MagnetCol, 0.09f, 0.45f);
            }
        }

        void SyncViews()
        {
            float now = Time.time;
            float ppu = tuning.pixelsPerUnit;

            // Camera shake when hurt.
            shake = Mathf.Max(0f, shake - Time.deltaTime);
            cam.transform.position = camHome + (Vector3)(Random.insideUnitCircle * shake * 0.25f);

            nyxRoot.position = ToWorld(NyxX, nyx.Y);
            nyxRoot.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(-nyx.VY * 3f, -30f, 30f));
            float flap = Mathf.Sin(now * (rules.SlowMo ? 28f : 45f)) * 35f;
            for (int i = 0; i < wings.Count; i++)
                wings[i].localRotation = Quaternion.Euler(i % 2 == 0 ? flap : -flap, 0f, 0f);
            int inv = rules.Invincible;
            bool visible = inv == 0 || (inv / 4) % 2 == 0;
            foreach (var r in nyxRenderers) r.enabled = visible;
            if (nyxRig != null)
            {
                // Holding dives, rising flaps hard, otherwise she glides down.
                if (nyx.Holding && nyx.VY > 3f) nyxRig.Play("Dive", 0.1f);
                else if (nyx.VY < -0.5f || phase == Phase.Ready) nyxRig.Play("Fly", 0.08f, 1.4f);
                else nyxRig.Play("Glide", 0.25f);
            }
            if (flexRig != null) { flexRig.Play("Ride", 0.12f); if (fire.Held || fire.Shots.Count > 0) GloveAim.On(flexRig).Point(Vector3.right, 0.3f); }

            for (int i = 0; i < fireflies.Count; i++)
            {
                var p = fireflies[i].position;
                p.y += Mathf.Sin(now * 1.3f + i) * 0.004f;
                fireflies[i].position = p;
                fireflies[i].localScale = Vector3.one * (0.06f + 0.03f * Mathf.Sin(now * 3f + i * 1.7f));
            }
            foreach (var o in rules.trees)
            {
                if (o.rock) { if (o.view == null) o.view = MakeRock(o); PlaceRock(o); continue; }
                if (o.view == null) o.view = MakeTree(o);
                float sway = Mathf.Sin(now * 0.9f + o.phase) * 1.2f;
                o.view.position = ToWorld(o.Cx, o.Cy);
                o.view.rotation = Quaternion.Euler(0f, 0f, sway);
            }
            foreach (var e in rules.foes)
            {
                if (e.kind == FlyingRules.FoeKind.Owlet) { SyncOwlet(e, now); continue; }
                bool fireFoe = e.kind >= FlyingRules.FoeKind.EmberBat;
                if (e.view == null) e.view = fireFoe ? MakeFireFoe(e) : MakeFoe(e);
                if (fireFoe) { SyncFireFoe(e, now); continue; }
                e.view.position = ToWorld(e.x, e.y, -0.1f); if (e.kind == FlyingRules.FoeKind.Parrot) { float beat = Mathf.Sin(now * 15f + e.ph); for (int i = 1; i < e.view.childCount; i++) e.view.GetChild(i).localRotation = Quaternion.Euler((i == 1 ? -1f : 1f) * (35f + 60f * beat), 0f, 0f); }
                float bob = e.hurt > 0 ? 25f : Mathf.Sin(e.ph * 3f) * 8f;
                e.view.rotation = Quaternion.Euler(0f, 0f, bob * 0.6f);
            }
            foreach (var f in rules.frogs)
            {
                if (f.view == null) f.view = MakeFrog();
                f.view.position = ToWorld(f.x, f.y, 0.2f);
                float squash = f.state == FlyingRules.FrogState.Leap ? 0.8f : 1f + Mathf.Sin(f.phase * 3f) * 0.04f;
                f.view.localScale = new Vector3(0.45f, 0.45f * squash, 0.45f);
            }
            SyncFire(now);
            foreach (var m in rules.moths)
            {
                if (m.view == null) m.view = MakeMoth(m);
                m.view.position = ToWorld(m.x, m.y + Mathf.Sin(m.ph * 2f) * 6f, -0.2f);
                m.view.rotation = Quaternion.Euler(0f, Mathf.Sin(m.ph * 4f) * 30f, Mathf.Sin(now * 6f + m.ph) * 12f);
            }
            foreach (var o in rules.pickups)
            {
                if (o.view == null) o.view = MakePickup(o.kind);
                o.view.position = ToWorld(o.x, o.y + o.Bob, -0.2f);
                o.view.rotation = Quaternion.Euler(0f, Mathf.Sin(now * 1.6f + o.ph) * 25f, Mathf.Sin(now * 2f + o.ph) * 8f);
            }
            SyncAuras(now);
            SyncBoss();
            SyncCourse(now);
            if (rules.jar != null)
            {
                var j = rules.jar;
                if (j.view == null)
                {
                    j.view = Model("LightningJar", dynamicRoot);
                    if (j.view == null) { j.view = Prim(PrimitiveType.Cylinder, dynamicRoot, Mat(new Color(0.6f, 0.85f, 1f), 0.9f, InfCol)); j.view.localScale = new Vector3(0.35f, 0.25f, 0.35f); }
                    else j.view.localScale = Vector3.one * 0.85f;
                    fx.Glow(j.view, new Color(1f, 0.85f, 0.3f, 0.6f), 1.8f);
                }
                j.view.position = ToWorld(j.x, j.y + j.Bob, -0.2f);
                j.view.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(now * 3f) * 10f);
                if (Random.value < 0.15f) fx.Mote(j.view.position + (Vector3)Random.insideUnitCircle * 0.45f, Vector3.zero, new Color(0.5f, 0.75f, 1f), 0.08f, 0.15f);
            }
            if (rules.Infinite || form.Active)
            {
                if (phase == Phase.Playing || phase == Phase.Cleared || phase == Phase.GameOver)
                    form.Tick(rules.InfiniteFrame / 60f, ToWorld(NyxX, nyx.Y, -0.35f), rules.Speed * 60f / ppu);
                shake = Mathf.Max(shake, form.TakeShake());
            }
            foreach (var w in rules.winds)
            {
                if (w.view == null) w.view = MakeWind();
                w.view.position = ToWorld(w.x, w.y + Mathf.Sin(w.ph) * 6f, -0.2f);
                w.view.rotation = Quaternion.Euler(0f, 0f, now * 200f);
            }

            while (shotViews.Count < fire.Shots.Count)
            {
                var v = Prim(PrimitiveType.Capsule, shotRoot, shotMat);
                v.localRotation = Quaternion.Euler(0f, 0f, 90f);
                v.localScale = new Vector3(0.11f, 0.2f, 0.11f);
                shotViews.Add(v);
            }
            for (int i = 0; i < shotViews.Count; i++)
            {
                bool on = i < fire.Shots.Count;
                shotViews[i].gameObject.SetActive(on);
                if (on) shotViews[i].position = ToWorld(fire.Shots[i].x, fire.Shots[i].y, -0.1f);
            }

            for (int i = pops.Count - 1; i >= 0; i--)
            {
                pops[i].t += Time.deltaTime;
                pops[i].world += Vector3.up * Time.deltaTime * 0.8f;
                if (pops[i].t > 0.9f) pops.RemoveAt(i);
            }
            if (toastT > 0f) toastT -= Time.deltaTime;
            if (hurtFlash > 0f) hurtFlash -= Time.deltaTime;
            slowTint = Mathf.MoveTowards(slowTint, rules.SlowMo ? 0.6f : 0f, Time.deltaTime * 1.5f);

            // Hurt enemies flash and jolt.
            foreach (var e in rules.foes)
                if (e.view != null && e.hurt > 0) e.view.position += new Vector3(0.04f * (e.hurt % 2 == 0 ? 1f : -1f), 0f, 0f);
        }

        // ---------------------------------------------------------------- HUD + FIRE button

        float UiScale => Screen.height / RefScreenHeight;

        static Texture2D edgeTex;
        /// <summary>Clear in the middle, solid at the edges (a vignette for screen tints).</summary>
        static Texture2D EdgeTex()
        {
            if (edgeTex != null) return edgeTex;
            const int n = 64;
            edgeTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) / n * 2f - 1f), dy = Mathf.Abs((y + 0.5f) / n * 2f - 1f);
                    float d = Mathf.Max(dx, dy);
                    edgeTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, (d - 0.45f) / 0.55f)));
                }
            edgeTex.Apply();
            return edgeTex;
        }

        GUIStyle badge;
        /// <summary>
        /// Power-up bar (HTML #powerupBar): a badge for each power-up that is on, with its time left, and a TAP badge
        /// for each stored charge. Sits under the moth counter.
        /// </summary>
        void PowerBar(float w)
        {
            uiRects.Clear();
            if (phase != Phase.Playing && phase != Phase.Ready) return;
            uiRects.Add(new Rect(w - 66, 40, 50, 30));
            if (badge == null)
            {
                badge = new GUIStyle(GUI.skin.box) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, richText = true };
                badge.normal.background = Texture2D.whiteTexture;
            }
            float x = 16f, y = 118f;

            void Badge(string text, Color col, float fill, bool tap, FlyingRules.PickupKind? use)
            {
                var r = new Rect(x, y, 112f, 26f);
                var c0 = GUI.color;
                GUI.color = new Color(0.04f, 0.06f, 0.1f, 0.72f); GUI.DrawTexture(r, Texture2D.whiteTexture);
                if (fill > 0f) { GUI.color = new Color(col.r, col.g, col.b, 0.35f); GUI.DrawTexture(new Rect(r.x, r.y, r.width * fill, r.height), Texture2D.whiteTexture); }
                GUI.color = col; GUI.DrawTexture(new Rect(r.x, r.yMax - 2f, r.width, 2f), Texture2D.whiteTexture);
                GUI.color = c0;
                var st = new GUIStyle(hint) { fontSize = 12, wordWrap = false, clipping = TextClipping.Overflow }; st.normal.textColor = Color.Lerp(col, Color.white, 0.45f);
                GUI.Label(r, text, st);
                if (tap) { uiRects.Add(r); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { if (use.HasValue) UseCharge(use.Value); else UseInfinite(); } }
                x += 118f;
            }
            if (rules.Infinite) Badge($"INFINITE {rules.InfiniteSecondsLeft}s", InfCol, rules.InfiniteLeft, false, null);
            else if (charges[InfiniteCharge] > 0) { Badge($"INFINITE · TAP x{charges[InfiniteCharge]}", InfCol, 0f, true, null); }
            if (rules.WindActive) Badge($"WIND {Mathf.CeilToInt(rules.WindLeft * 7f)}s", new Color(0.62f, 0.9f, 1f), rules.WindLeft, false, null);
            if (rules.SlowMo) Badge($"SLOW {Mathf.CeilToInt(rules.SlowLeft * 8f)}s", SlowCol, rules.SlowLeft, false, null);
            else if (charges[0] > 0) Badge($"SLOW · TAP x{charges[0]}", SlowCol, 0f, true, FlyingRules.PickupKind.SlowMo);
            if (rules.GhostArmed) Badge("GHOST READY", GhostCol, 1f, false, null);
            else if (charges[1] > 0) Badge($"GHOST · TAP x{charges[1]}", GhostCol, 0f, true, FlyingRules.PickupKind.Ghost);
            if (rules.MagnetActive) Badge($"MAGNET {Mathf.CeilToInt(rules.MagnetLeft * 6f)}s", MagnetCol, rules.MagnetLeft, false, null);
            else if (charges[2] > 0) Badge($"MAGNET · TAP x{charges[2]}", MagnetCol, 0f, true, FlyingRules.PickupKind.Magnet);
        }

        // FIRE button: HTML ffBtn at (W-66, H-150), radius 34, touch radius 34+14.
        Vector2 FireCenterScreen => new Vector2(Screen.width - TouchHud.FireRight * UiScale, TouchHud.FireBottom * UiScale);

        bool OnFireButton(Vector2 screenPos) => Vector2.Distance(screenPos, FireCenterScreen) < 48f * UiScale;

        // On-screen buttons in GUI units (filled each OnGUI): the pause button and the power-up badges you can tap.
        readonly List<Rect> uiRects = new List<Rect>();
        bool OnUi(Vector2 screenPos)
        {
            var g = new Vector2(screenPos.x / UiScale, (Screen.height - screenPos.y) / UiScale);
            foreach (var r in uiRects) if (r.Contains(g)) return true;
            return false;
        }

        GUIStyle label, big, button, hint, pop, popGold;

        void OnGUI()
        {
            float s = UiScale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, richText = true };
                label.normal.textColor = new Color(0.88f, 1f, 0.85f);
                big = new GUIStyle(label) { fontSize = 30, alignment = TextAnchor.MiddleCenter };
                button = new GUIStyle(GUI.skin.box) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                button.normal.textColor = Color.white;
                hint = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
                pop = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, fontSize = 15 };
                pop.normal.textColor = new Color(0.93f, 0.88f, 1f);
                popGold = new GUIStyle(pop) { fontSize = 18 };
                popGold.normal.textColor = new Color(1f, 0.85f, 0.3f);
            }
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s;

            // Top bar: name, time bar, lives, moths.
            if (JungleId) GUI.DrawTexture(new Rect(6, 32, 338, 82), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(0.03f, 0.14f, 0.08f, 0.55f), 0f, 14f);
            GUI.Label(new Rect(16, 36, 300, 24), LevelName.ToUpperInvariant(), label);
            GUI.Box(new Rect(16, 60, 160, 8), GUIContent.none);
            var prev = GUI.color;
            GUI.color = new Color(0.5f, 1f, 0.45f);
            GUI.DrawTexture(new Rect(16, 60, 160 * rules.Progress, 8), Texture2D.whiteTexture);
            GUI.color = prev;
            string hearts = new string('♥', Mathf.Max(0, rules.Lives));
            string combo = rules.Combo >= 3 ? $"   <color=#ff88ff>x{rules.ComboMult} COMBO</color>" : "";
            string time = IsBoss || rules.Course ? "" : $"{rules.SecondsLeft}s   ";
            if (rules.Course) combo += $"   <color=#ffdc73>Pages {CountBits(rules.PagesFound)}/3</color>";
            GUI.Label(new Rect(16, 72, 520, 24), $"{time}<color=#ff7a9a>{hearts}</color>   Moths {rules.RunMoths}{combo}", label);

            if (slowTint > 0.01f)
            {
                // Slow-Mo: a cool blue wash at the screen edges.
                var c0 = GUI.color; GUI.color = new Color(0.25f, 0.55f, 1f, slowTint * 0.45f);
                GUI.DrawTexture(new Rect(0, 0, w, RefScreenHeight), EdgeTex(), ScaleMode.StretchToFill);
                GUI.color = c0;
            }
            if (form != null && form.Flash > 0.01f)
            {
                var cf = GUI.color; GUI.color = new Color(1f, 0.98f, 0.9f, form.Flash);
                GUI.DrawTexture(new Rect(0, 0, w, RefScreenHeight), Texture2D.whiteTexture);
                GUI.color = cf;
            }
            if (hurtFlash > 0f)
            {
                var c0 = GUI.color; GUI.color = new Color(1f, 0.1f, 0.15f, hurtFlash * 0.55f);
                GUI.DrawTexture(new Rect(0, 0, w, RefScreenHeight), Texture2D.whiteTexture);
                GUI.color = c0;
            }
            if (phase == Phase.Playing || phase == Phase.Ready)
            {
                if (GUI.Button(new Rect(w - 66, 40, 50, 30), "II", button)) SetPaused(true);
            }
            else if (phase != Phase.Paused)
            {
                if (HubSession.FromHub) { if (GUI.Button(new Rect(w - 120, 40, 104, 30), "◀ " + HubSession.HomeName)) HubSession.ReturnToHub(); }
                else if (GUI.Button(new Rect(w - 120, 40, 104, 30), "FOOT TEST ▶")) SceneManager.LoadScene("Test_OnFoot");
            }
            if (phase == Phase.Paused)
            {
                var c1 = GUI.color; GUI.color = new Color(0f, 0f, 0f, 0.55f);
                GUI.DrawTexture(new Rect(0, 0, w, RefScreenHeight), Texture2D.whiteTexture);
                GUI.color = c1;
                float bx = w / 2 - 110, by = RefScreenHeight * 0.32f;
                GUI.Label(new Rect(0, by, w, 50), "PAUSED", big);
                if (GUI.Button(new Rect(bx, by + 70, 220, 48), "RESUME", button)) SetPaused(false);
                if (GUI.Button(new Rect(bx, by + 128, 220, 48), "RESTART LEVEL", button)) Restart();
                string quit = HubSession.FromHub ? "BACK TO " + HubSession.HomeName : "NEXT TEST SCENE";
                if (GUI.Button(new Rect(bx, by + 186, 220, 48), quit, button))
                {
                    if (HubSession.FromHub) HubSession.ReturnToHub(); else SceneManager.LoadScene("Test_OnFoot");
                }
                return;
            }

            // Heat bar.
            GUI.Box(new Rect(16, 100, 120, 8), GUIContent.none);
            GUI.color = fire.Overheated ? Color.red : Color.Lerp(Color.cyan, new Color(1f, 0.5f, 0f), fire.Heat);
            GUI.DrawTexture(new Rect(16, 100, 120 * fire.Heat, 8), Texture2D.whiteTexture);
            GUI.color = prev;

            PowerBar(w);

            // FIRE button (drawn where the touch area is).
            TouchHud.Fire(w, RefScreenHeight, fire.Held, fire.Overheated, fire.Heat);

            // Moth and kill pops, at their place in the world.
            foreach (var p in pops)
            {
                var sp = cam.WorldToScreenPoint(p.world);
                var c = GUI.color; GUI.color = new Color(1f, 1f, 1f, 1f - p.t / 0.9f);
                GUI.Label(new Rect(sp.x / s - 60, (Screen.height - sp.y) / s - 12, 120, 24), p.text, p.golden ? popGold : pop);
                GUI.color = c;
            }
            BossGUI(w);
            CourseGUI(w);
            if (toastT > 0f && JungleId) { float tw = Mathf.Min(w - 16f, hint.CalcSize(new GUIContent(toast)).x + 28f); GUI.DrawTexture(new Rect((w - tw) / 2f, 150, tw, 34), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(0.03f, 0.14f, 0.08f, 0.6f), 0f, 14f); }
            if (toastT > 0f) GUI.Label(new Rect(0, 152, w, 30), toast, hint); if (JungleId && phase != Phase.Playing) GUI.DrawTexture(new Rect(12, RefScreenHeight * 0.38f + 4f, w - 24f, 112), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(0.03f, 0.14f, 0.08f, 0.6f), 0f, 18f);

            if (phase == Phase.Ready)
                GUI.Label(new Rect(0, RefScreenHeight * 0.38f, w, 120), backAtLantern ? $"{rules.Lives} {(rules.Lives == 1 ? "life" : "lives")} left\n<size=16>Tap to fly on</size>" : IsBoss ? $"{LevelName}\n<size=16>{(Drake ? "Tap near the Drake to strike · FIRE knocks fireballs down" : "Tap near the Owl to strike · FIRE knocks her feathers down")}</size>" : $"{LevelName}\n<size=16>Tap to flap · hold to dive · FIRE to shoot</size>", big);
            if (phase == Phase.Cleared)
            {
                string stars = new string('★', endStars) + new string('☆', 3 - endStars);
                GUI.Label(new Rect(0, RefScreenHeight * 0.34f, w, 160),
                    $"LEVEL CLEAR\n<color=#ffd84a>{stars}</color>\n<size=17>+{endMoths} moths{(rules.Course ? $" · {CountBits(rules.PagesFound)} of 3 pages" : "")}{(newBest ? " · new best!" : "")}</size>\n<size=15>{(AfterStoryWaiting ? "tap to continue" : "tap to play again")}</size>", big);
            }
            if (phase == Phase.GameOver) DifficultyCard.Offer(w, RefScreenHeight * 0.62f);
            if (phase == Phase.GameOver)
                GUI.Label(new Rect(0, RefScreenHeight * 0.4f, w, 80), "GAME OVER\n<size=16>tap to try again</size>", big);
        }
    }
}
