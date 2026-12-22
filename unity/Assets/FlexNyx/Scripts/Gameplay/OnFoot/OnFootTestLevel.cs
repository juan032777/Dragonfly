using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Test level for on-foot play: Flex (placeholder shapes) with the HTML game's controls and
    /// physics, on a short course of the basic chunks (pyramid, pits, beetles, ledge, floating
    /// platform, vine wall, crates, moving leaf, thorns). Built entirely in code.
    /// </summary>
    public partial class OnFootTestLevel : MonoBehaviour
    {
        [Tooltip("Optional: name shown in the HUD.")]
        public LevelData level;
        [System.NonSerialized] public OnFootTuning tuning = new OnFootTuning();
        public int startingLives = 3;
        [Tooltip("Chunks used when no level is set (the hub sets one). Default: Mossy Trail (index8.html W1_SEQ.e10).")]
        public string[] defaultChunks = { "lonebeetle", "bricks", "stumps", "vine", "greattree", "canopy", "perchgap", "canopyswing", "treedown", "boulder", "beetle", "thorn", "acorn", "wasp", "staircase" };
        /// <summary>Frog Bog (index8.html W1_SEQ.e3). In the editor, keys 1 and 2 switch the test scene between the two.</summary>
        [System.NonSerialized] public string[] frogBogChunks =   // not saved in the scene, so this list is the only one
        {
            "lilysafe", "lily", "frog", "sinksafe", "lilyFrog", "skim", "sinkLong", "smuglog", "checkpoint", "owlets1", "frogs3", "spider1", "tworoads", "sinkclimb", "frogpuzzle", "checkpoint",
            "bigfrog1", "bigfrog2", "hidblock", "tree", "spider2", "lilygauntlet", "chute", "highpage", "highbranches", "skim2", "owlets2", "checkpoint",
            "swingfinale", "froglaunch", "treetoprun",
        };
        /// <summary>Levels redesigned for the remake (the density pass) use the layouts in this file, not the HTML game's chunk list.</summary>
        IList<string> LevelChunks => level.id == "e3" ? frogBogChunks : (IList<string>)level.chunks;
        public string[] crabCoveChunks = { "crab", "coconut", "wave", "cliffs", "clifftop", "perchcanyon", "cliffdown", "crab", "wave", "crates", "crab", "wave", "coconut", "step" };
        public string[] glowshroomChunks = { "stalac", "beetle", "crates", "mush", "shroomclimb", "liftpit", "crates", "shroomdoor", "stalac", "wasp", "liftpit2", "beetle", "crates", "step" };
        public string[] enchantedChunks = { "enchgrove", "mush", "beetle", "moonsteps", "wisps", "crates", "fairyring", "shroomclimb", "wisps2", "moonclimb", "beetle", "moonsteps2", "staircase" };
        /// <summary>Cinder Path (index8.html W2_SEQ.f7), the first Fire Realm on-foot level. Key 6 in the test scene.</summary>
        public string[] cinderChunks = { "vent", "sala", "vent2", "basalt", "gdrag", "firewall", "slug", "plugvent", "bdrag", "lavalake", "spark", "vent", "salaBig", "vent2", "odrag", "firewall", "gdrag" };
        int testLayout;   // 0 Mossy Trail, 1 Frog Bog, 2 Crab Cove, 3 Glowshroom Caves, 4 Enchanted Forest, 5 Cinder Path (when no level came from the hub)
        bool Cinder => FromLevel ? level.groundTheme == "cinder" : testLayout == 5;
        /// <summary>Scorched Dunes (index8.html W2_SEQ.f2). Key 7 in the test scene.</summary>
        public string[] dunesChunks = { "dunestart", "beetle", "quicksand", "sala", "pillars", "sandstorm", "gdrag", "quicksand2", "crates", "sandstorm2", "bdrag", "pillars2", "sala", "beetle", "step" };
        bool Dunes => FromLevel ? level.groundTheme == "dunes" : testLayout == 6;
        /// <summary>Obsidian Bridges (index8.html FIRE_SEQ.obsidian). Key 8 in the test scene.</summary>
        public string[] obsidianChunks = { "crumble", "sala", "firebar", "geyser", "bridges", "bdrag", "firebeetle", "lavapool", "firebar2", "slug", "bridgeclimb", "gdrag", "crumble2", "odrag", "geyser", "firebar", "brock", "crumble", "bdrag2" };
        bool Obsidian => FromLevel ? level.groundTheme == "obsidian" : testLayout == 7;
        /// <summary>Ember Mines (index8.html W2_SEQ.f11). Key 9 in the test scene.</summary>
        public string[] minesChunks = { "crates", "ebat", "slug", "embers", "cart", "gdrag", "runes", "ebat2", "spark", "shaft", "crates", "odrag", "cart2", "embers", "sala", "firewall" };
        bool Mines => FromLevel ? level.groundTheme == "mines" : testLayout == 8;
        /// <summary>Magma Falls (index8.html W2_SEQ.f13). Key M in the test scene.</summary>
        public string[] magmaChunks = { "lavafall", "sala", "updraft", "lavafall2", "gdrag", "firebeetle", "lavapool", "risinglava", "bdrag", "updraft2", "odrag", "geyser", "lavafall", "salaBig", "spark", "bdrag2", "firewall", "odrag" };
        bool Magma => FromLevel ? level.groundTheme == "magma" : testLayout == 9;
        bool Ench => FromLevel ? level.groundTheme == "enchanted" : testLayout == 4;
        bool Cave => FromLevel ? level.groundTheme == "cave" : testLayout == 3;
        bool Beach => FromLevel ? level.groundTheme == "beach" : testLayout == 2;
        bool FromLevel => level != null && level.chunks != null && level.chunks.Count > 0;
        bool Bog => FromLevel ? level.groundTheme == "bog" : testLayout == 1;
        string DefaultName => testLayout == 1 ? "Frog Bog" : testLayout == 2 ? "Crab Cove" : testLayout == 3 ? "Glowshroom Caves" : testLayout == 4 ? "Enchanted Forest" : testLayout == 5 ? "Cinder Path" : testLayout == 6 ? "Scorched Dunes" : testLayout == 7 ? "Obsidian Bridges" : testLayout == 8 ? "Ember Mines" : testLayout == 9 ? "Magma Falls" : testLayout == 10 ? "The Inferno Drake" : "Mossy Trail";

        const float Dt = 1f / 60f;
        const string OtherTestScene = "Test_Flight3D";

        enum Phase { Playing, Goal, GameOver }

        class Bolt { public float x, y, vx, life; public Transform view; }
        class Snack { public float x, y, vy, t; public Transform view; }

        Phase phase;
        float accumulator, timeLeft, cam, camY, nyxX, nyxY;
        int lives, moths, feed, invincible;
        float fireCooldown;

        OnFootMap map;
        FlexOnFoot flex;
        OnFootInput input;
        Camera mainCam;
        float screenW;

        Transform levelRoot, flexView, nyxView;
        CharacterRig flexRig, nyxRig;
        bool wasAirborne;
        float lastVY;
        readonly List<Transform> nyxWings = new List<Transform>();
        readonly List<Renderer> flexRenderers = new List<Renderer>();
        readonly Dictionary<Solid, Transform> crateViews = new Dictionary<Solid, Transform>();
        readonly Dictionary<Beetle, Transform> beetleViews = new Dictionary<Beetle, Transform>();
        readonly Dictionary<Moth, Transform> mothViews = new Dictionary<Moth, Transform>();
        readonly Dictionary<Mover, Transform> moverViews = new Dictionary<Mover, Transform>();
        readonly Dictionary<Wasp, Transform> waspViews = new Dictionary<Wasp, Transform>();
        readonly Dictionary<Acorn, Transform> acornViews = new Dictionary<Acorn, Transform>();
        readonly Dictionary<Frog, Transform> frogViews = new Dictionary<Frog, Transform>();
        readonly Dictionary<Skimmer, Transform> skimViews = new Dictionary<Skimmer, Transform>();
        bool splashed;
        readonly Dictionary<Coconut, Transform> cocoViews = new Dictionary<Coconut, Transform>();
        readonly Dictionary<Wave, Transform> waveViews = new Dictionary<Wave, Transform>();

        /// <summary>gSurface: the top of the highest solid at x below y (for bouncing coconuts); NaN if none.</summary>
        float Surface(float x, float y)
        {
            float best = float.NaN;
            foreach (var so in map.solids) if (map.IsSolid(so) && x > so.x && x < so.x + so.w && so.y >= y && (float.IsNaN(best) || so.y < best)) best = so.y;
            return best;
        }

        /// <summary>Crab Cove: palm trees throw coconuts (bounce, stomp +1, they hurt) and waves roll in (jump them).</summary>
        void StepBeach(float prevY, float hy0, float hy1)
        {
            foreach (var t in map.cocoTrees)
                if (t.n > 0 && t.x - flex.X < 380f && t.x > flex.X + 60f)
                {
                    t.timer -= Dt;
                    if (t.timer <= 0f) { t.timer = 1.1f; t.n--; map.coconuts.Add(new Coconut { x = t.x - 10f, y = t.y - 150f, vx = -150f }); fx.Play("Whoosh", 0.3f, 0.15f); }
                }
            foreach (var c in map.coconuts)
            {
                if (!c.alive) continue;
                c.vy += 1500f * Dt; c.x += c.vx * Dt; c.y += c.vy * Dt; c.rot -= Dt * 8f;
                float cs = Surface(c.x, c.y - 30f);
                if (!float.IsNaN(cs) && c.y >= cs - 9f && c.vy > 0f) { c.y = cs - 9f; if (c.vy > 300f) fx.Play("Pop", 0.3f, 0.2f); c.vy = c.vy > 300f ? -c.vy * 0.3f : 0f; }
                if (c.y > H + 40f) c.alive = false;
                if (Mathf.Abs(c.x - flex.X) < 20f && c.y > hy0 && c.y < hy1 + 4f)
                {
                    if (flex.VY > 0f && prevY <= c.y - 8f) { c.alive = false; flex.VY = -420f; moths += 1; fx.Play("Crack", 0.7f, 0.1f); fx.Burst(W(c.x, c.y), new Color(0.5f, 0.32f, 0.15f), 12, 2.4f, 0.12f, 0.5f); }
                    else if (flex.Carry <= 0f) { c.alive = false; if (Hurt() && phase != Phase.Playing) return; }
                }
            }
            foreach (var w in map.waves)
            {
                if (w.state == 0 && w.x - flex.X < 330f) { w.state = 1; w.wx = w.x; Toast("🌊 Wave! Jump!"); fx.Play("Wind", 0.8f, 0f); }
                if (w.state == 1)
                {
                    w.wx -= 230f * Dt;
                    if (w.wx < cam - 200f) w.state = 2;
                    if (Mathf.Abs(w.wx - flex.X) < 30f && hy1 > w.y - 46f && flex.Carry <= 0f) { if (Hurt() && phase != Phase.Playing) return; }
                }
            }
        }
        bool god;
        readonly List<Bolt> bolts = new List<Bolt>();
        readonly List<Snack> snacks = new List<Snack>();
        Snack diving;
        string toast; float toastT;

        float Ppu => tuning.pixelsPerUnit;
        float H => tuning.screenHeight;
        float UiScale => Screen.height / H;

        // ---------------------------------------------------------------- setup

        void Awake()
        {
            level = HubSession.LevelOr(level); // the level picked in the hub, if we came from there
            Application.targetFrameRate = 60;
            flex = new FlexOnFoot(tuning);
            input = new OnFootInput { tuning = tuning, IsOnFireButton = OnFireButton, UiScale = () => UiScale };
            SetUpCamera();
            mossy = PropSet.Load("mossytrail"); forest = PropSet.Load("ancientforest"); cinderSet = PropSet.Load("cinder"); dunesSet = PropSet.Load("dunes"); minesSet = PropSet.Load("mines"); fireSet = PropSet.Load("fire"); magmaSet = PropSet.Load("magma");
            fx = gameObject.AddComponent<FlexNyx.Gameplay.LevelFx>();
            if (FindAnyObjectByType<Light>() == null)
            {
                // Moonlight (the Ancient Forest look): soft green-white key from the upper left, a cool rim from behind.
                var moon = moonLight = new GameObject("Moonlight").AddComponent<Light>();
                moon.type = LightType.Directional; moon.intensity = 1.25f; moon.color = new Color(0.82f, 1f, 0.8f);
                moon.transform.rotation = Quaternion.Euler(35f, 25f, 0f);
                moon.transform.SetParent(transform, false);
                var rim = rimLight = new GameObject("Rim").AddComponent<Light>();
                rim.type = LightType.Directional; rim.intensity = 0.45f; rim.color = new Color(0.55f, 0.7f, 1f);
                rim.transform.rotation = Quaternion.Euler(20f, 200f, 0f);
                rim.transform.SetParent(transform, false);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.2f, 0.3f, 0.24f);
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogColor = new Color(0.04f, 0.08f, 0.1f);
                RenderSettings.fogStartDistance = 14f; RenderSettings.fogEndDistance = 52f;
            }
            BuildFlexAndNyx();
            StartLevel(resetLives: true);
        }

        Light moonLight, rimLight;

        /// <summary>Moonlit forest by default; caves are darker and violet, lit mostly by the glowing shrooms and crystals.</summary>
        void ApplyLook()
        {
            bool cave = map.caveLook, ench = map.enchLook;
            if (map.mines)
            {
                // Ember Mines: dark shafts lit by lanterns and glowing ore.
                if (moonLight != null) { moonLight.intensity = 0.9f; moonLight.color = new Color(1f, 0.75f, 0.5f); }
                if (rimLight != null) { rimLight.intensity = 0.55f; rimLight.color = new Color(1f, 0.5f, 0.2f); }
                RenderSettings.ambientLight = new Color(0.3f, 0.22f, 0.17f);
                RenderSettings.fogColor = new Color(0.06f, 0.035f, 0.02f);
                mainCam.backgroundColor = new Color(0.05f, 0.03f, 0.02f);
                return;
            }
            if (map.dunesLook)
            {
                // Scorched Dunes: a hot, hazy afternoon sun.
                if (moonLight != null) { moonLight.intensity = 1.35f; moonLight.color = new Color(1f, 0.88f, 0.7f); }
                if (rimLight != null) { rimLight.intensity = 0.5f; rimLight.color = new Color(1f, 0.6f, 0.35f); }
                RenderSettings.ambientLight = new Color(0.55f, 0.42f, 0.32f);
                RenderSettings.fogColor = new Color(0.86f, 0.62f, 0.4f);
                mainCam.backgroundColor = new Color(0.93f, 0.68f, 0.42f);
                return;
            }
            if (map.magma)
            {
                // Magma Falls: a red gorge lit gold by the lava pouring down it.
                if (moonLight != null) { moonLight.intensity = 1.25f; moonLight.color = new Color(1f, 0.8f, 0.62f); }
                if (rimLight != null) { rimLight.intensity = 0.85f; rimLight.color = new Color(1f, 0.5f, 0.15f); }
                RenderSettings.ambientLight = new Color(0.42f, 0.24f, 0.2f);
                RenderSettings.fogColor = new Color(0.3f, 0.09f, 0.05f);
                mainCam.backgroundColor = new Color(0.24f, 0.065f, 0.04f);
                return;
            }
            if (map.lair)
            {
                // The Drake's lair: purple-black rock lit from below, like the flying fight's cavern.
                if (moonLight != null) { moonLight.intensity = 1.25f; moonLight.color = new Color(1f, 0.74f, 0.6f); }
                if (rimLight != null) { rimLight.intensity = 0.9f; rimLight.color = new Color(1f, 0.4f, 0.2f); }
                RenderSettings.ambientLight = new Color(0.38f, 0.22f, 0.26f);
                RenderSettings.fogColor = new Color(0.17f, 0.045f, 0.075f);
                mainCam.backgroundColor = new Color(0.12f, 0.03f, 0.06f);
                return;
            }
            if (map.fireLook)
            {
                // Cinder Path: a warm orange key from the volcano glow, a red rim, smoky dark-red sky.
                if (moonLight != null) { moonLight.intensity = 1.15f; moonLight.color = new Color(1f, 0.72f, 0.5f); }
                if (rimLight != null) { rimLight.intensity = 0.7f; rimLight.color = new Color(1f, 0.35f, 0.15f); }
                RenderSettings.ambientLight = new Color(0.32f, 0.2f, 0.17f);
                RenderSettings.fogColor = new Color(0.16f, 0.05f, 0.035f);
                mainCam.backgroundColor = new Color(0.12f, 0.035f, 0.025f);
                return;
            }
            if (moonLight != null) { moonLight.intensity = cave ? 0.95f : 1.25f; moonLight.color = cave ? new Color(0.7f, 0.65f, 1f) : ench ? new Color(0.85f, 0.85f, 1f) : new Color(0.82f, 1f, 0.8f); }
            if (rimLight != null) { rimLight.intensity = cave ? 0.6f : 0.45f; rimLight.color = cave ? new Color(0.4f, 0.9f, 1f) : new Color(0.55f, 0.7f, 1f); }
            RenderSettings.ambientLight = cave ? new Color(0.27f, 0.23f, 0.38f) : ench ? new Color(0.24f, 0.22f, 0.36f) : new Color(0.2f, 0.3f, 0.24f);
            RenderSettings.fogColor = cave ? new Color(0.04f, 0.03f, 0.07f) : ench ? new Color(0.08f, 0.06f, 0.16f) : new Color(0.04f, 0.08f, 0.1f);
            mainCam.backgroundColor = cave ? new Color(0.025f, 0.02f, 0.045f) : ench ? new Color(0.05f, 0.035f, 0.1f) : new Color(0.035f, 0.07f, 0.1f);
        }

        void SetUpCamera()
        {
            mainCam = Camera.main;
            if (mainCam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                mainCam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            mainCam.fieldOfView = 35f;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.035f, 0.07f, 0.1f);   // moonlit night sky
            mainCam.nearClipPlane = 0.3f;
            mainCam.farClipPlane = 200f;
        }

        float CamDistance => (H / Ppu / 2f) / Mathf.Tan(mainCam.fieldOfView * 0.5f * Mathf.Deg2Rad);

        void StartLevel(bool resetLives)
        {
            if (levelRoot != null) Destroy(levelRoot.gameObject);
            crateViews.Clear(); beetleViews.Clear(); mothViews.Clear(); moverViews.Clear(); waspViews.Clear(); acornViews.Clear();
            ClearCaveViews(); ClearEnchViews(); ClearCinderViews(); ClearDunesViews(); ClearObsidianViews(); ClearMinesViews(); ClearMagmaViews(); ClearDrakeViews();
            foreach (var b in bolts) Destroy(b.view.gameObject);
            foreach (var s in snacks) Destroy(s.view.gameObject);
            bolts.Clear(); snacks.Clear(); diving = null;

            map = OnFootMap.Build(Lair ? lairChunks : FromLevel ? LevelChunks : testLayout == 1 ? frogBogChunks : testLayout == 2 ? crabCoveChunks : testLayout == 3 ? glowshroomChunks : testLayout == 4 ? enchantedChunks : testLayout == 5 ? cinderChunks : testLayout == 6 ? dunesChunks : testLayout == 7 ? obsidianChunks : testLayout == 8 ? minesChunks : testLayout == 9 ? magmaChunks : defaultChunks, tuning, practicePyramid: false, bog: Bog, beach: Beach, cave: Cave, ench: Ench, fire: Cinder, dunes: Dunes, obsidian: Obsidian, mines: Mines, magma: Magma, lair: Lair);
            ApplyLook();
            frogViews.Clear(); skimViews.Clear(); splashed = false; cocoViews.Clear(); waveViews.Clear();
            if (map.skipped.Count > 0) Debug.LogWarning("[Flex & Nyx] On-foot test skipped unknown chunks: " + string.Join(", ", map.skipped));
            flex.Reset(map); ResetBog();
            flex.CrateBroken = OnCrateBroken;
            flex.RideEnded = () => Toast("Thanks, Nyx!");
            flex.SwingStarted = () => { fx.Play("Shot", 0.6f, 0.1f); if (!swingHint) { swingHint = true; Toast("Push ◀ ▶ to swing · tap jump to let go"); } };
            owletViews.Clear(); owletsMet = false;
            BuildLevelViews();

            if (resetLives) { lives = startingLives; moths = 0; }
            feed = 0; invincible = 0; fireCooldown = 0f;
            timeLeft = map.TimeLimit(tuning.levelTime);
            screenW = H * mainCam.aspect;
            cam = 0f; camY = 0f;
            nyxX = flex.X; nyxY = flex.Y - 140f;
            accumulator = 0f;
            phase = Phase.Playing;
            fx.Play("LevelStart", 0.8f, 0f);
            fx.PlayMusic(drake != null ? "InfernoDrake" : map.fireLook || map.dunesLook ? "FireRealm" : "AncientForest");
        }

        // ---------------------------------------------------------------- Blender props (Art/Environments/MossyTrail, AncientForest)

        PropSet mossy, forest;
        FlexNyx.Gameplay.LevelFx fx;
        Vector3 W(float x, float y) => ToWorld(x, y, -0.4f);

        /// <summary>A Blender prop under a holder (so the holder can be moved and stretched); null if not imported.</summary>
        Transform Model(string name, Transform parent)
        {
            var prefab = mossy != null ? mossy.Get(name) : null;
            if (prefab == null && forest != null) prefab = forest.Get(name);
            if (prefab == null && cinderSet != null) prefab = cinderSet.Get(name);
            if (prefab == null && dunesSet != null) prefab = dunesSet.Get(name);
            if (prefab == null && minesSet != null) prefab = minesSet.Get(name);
            if (prefab == null && fireSet != null) prefab = fireSet.Get(name);
            if (prefab == null && magmaSet != null) prefab = magmaSet.Get(name);
            if (prefab == null) prefab = BogProp(name);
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

        /// <summary>Stretches a unit-box prop (bottom-centred, 1 x 1 x 1) over an HTML rect; null if not imported.</summary>
        Transform Stretch(string name, Transform parent, float x, float y, float w, float h, float depth, float z = 0f)
        {
            var v = Model(name, parent);
            if (v == null) return null;
            v.position = ToWorld(x + w / 2f, y + h, z);
            v.localScale = new Vector3(w / Ppu, h / Ppu, depth);
            return v;
        }

        /// <summary>A prop scaled evenly, centred on an HTML point.</summary>
        readonly Dictionary<(Material, Color), Material> sandMats = new Dictionary<(Material, Color), Material>();
        /// <summary>Beach cliffs: re-tint the mossy rock kit to warm sandstone (one shared copy per material).</summary>
        void Sandstone(Transform t) => Sandstone(t, new Color(0.62f, 0.5f, 0.34f));
        void Sandstone(Transform t, Color tone)
        {
            if (t == null) return;
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++)
                {
                    if (ms[i] == null) continue;
                    if (!sandMats.TryGetValue((ms[i], tone), out var sm))
                    {
                        sm = new Material(ms[i]);
                        Color c = ms[i].HasProperty("_BaseColor") ? ms[i].GetColor("_BaseColor") : Color.gray;
                        float l = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
                        Color sand = tone * (0.5f + l * 1.6f); sand.a = 1f;
                        if (sm.HasProperty("_BaseColor")) sm.SetColor("_BaseColor", sand);
                        sandMats[(ms[i], tone)] = sm;
                    }
                    ms[i] = sm;
                }
                r.sharedMaterials = ms;
            }
        }

        Transform Place(string name, Transform parent, float x, float y, float size, float z = 0f, float yaw = 0f)
        {
            var v = Model(name, parent);
            if (v == null) return null;
            v.position = ToWorld(x, y, z);
            v.localScale = Vector3.one * size;
            v.rotation = Quaternion.Euler(0f, yaw, 0f);
            return v;
        }

        Transform Prim(PrimitiveType type, Transform parent, Color color)
        {
            var go = BuildSafe.Primitive(type);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.SetParent(parent, false);
            go.GetComponent<Renderer>().material.color = color;
            return go.transform;
        }

        /// <summary>A box covering an HTML rect (x, y = top-left, y down), depth in units.</summary>
        Transform Box(Transform parent, float x, float y, float w, float h, float depth, Color c)
        {
            var t = Prim(PrimitiveType.Cube, parent, c);
            t.localScale = new Vector3(w / Ppu, h / Ppu, depth);
            t.position = ToWorld(x + w / 2f, y + h / 2f);
            return t;
        }

        Vector3 ToWorld(float x, float y, float z = 0f) => new Vector3(x / Ppu, (map.groundY - y) / Ppu, z);

        void BuildLevelViews()
        {
            levelRoot = new GameObject("Level").transform;
            levelRoot.SetParent(transform, false);

            foreach (var s in map.solids)
            {
                if (s.kind == SolidKind.Boulder || s.kind == SolidKind.Gate || s.kind == SolidKind.Crumble || s.kind == SolidKind.BreakRock || s.kind == SolidKind.RuneBlock) continue;   // they move: BuildPuzzleViews
                // Ground and ledges reach far below the screen in the HTML game; draw only the top part.
                float h = Mathf.Min(s.h, map.groundY + 400f - s.y);
                if (Dress(s, h)) continue;
                Color c;
                switch (s.kind)
                {
                    case SolidKind.Ground: c = new Color(0.30f, 0.22f, 0.13f); break;
                    case SolidKind.Block: c = new Color(0.55f, 0.45f, 0.3f); break;
                    case SolidKind.Crate: c = new Color(0.66f, 0.45f, 0.24f); break;
                    case SolidKind.Wall: c = new Color(0.25f, 0.3f, 0.2f); break;
                    case SolidKind.Log: c = new Color(0.42f, 0.28f, 0.16f); break;
                    case SolidKind.Rock: c = new Color(0.45f, 0.45f, 0.48f); break;
                    case SolidKind.Stump: c = new Color(0.48f, 0.32f, 0.18f); break;
                    case SolidKind.Trunk: c = new Color(0.33f, 0.22f, 0.13f); break;
                    case SolidKind.Branch: c = new Color(0.4f, 0.27f, 0.15f); break;
                    default: c = new Color(0.36f, 0.3f, 0.2f); break;
                }
                var v = Box(levelRoot, s.x, s.y, s.w, h, s.kind == SolidKind.Ground ? 2f : 0.6f, c);
                if (s.kind == SolidKind.Branch || s.kind == SolidKind.Stump || s.kind == SolidKind.Trunk)
                {
                    var moss = Box(levelRoot, s.x, s.y - 3f, s.w, 7f, 0.65f, new Color(0.3f, 0.62f, 0.22f));
                    moss.SetParent(v, true);
                }
                if (s.kind == SolidKind.Ground)
                {
                    var grass = Box(levelRoot, s.x, s.y - 4f, s.w, 10f, 2.05f, new Color(0.25f, 0.55f, 0.2f));
                    grass.SetParent(v, true);
                }
                if (s.kind == SolidKind.Crate) crateViews[s] = v;
            }
            foreach (var o in map.oneWays) if (!map.lairLedges.Contains(o) && !map.moons.Exists(m => m.o == o)) Box(levelRoot, o.x, o.y, o.w, 14f, 0.6f, new Color(0.35f, 0.6f, 0.3f));
            BuildRideAndSwingViews();
            BuildPuzzleViews();
            BuildBogViews();
            BuildCaveViews();
            BuildEnchViews();
            BuildCinderViews();
            BuildDunesViews();
            BuildObsidianViews();
            BuildMinesViews();
            BuildMagmaViews();
            BuildDrakeViews();
            foreach (var mk in map.markers)
            {
                Color mc = mk.kind == "perch" ? new Color(0.65f, 0.3f, 0.95f) : mk.kind == "spider" ? new Color(0.9f, 0.9f, 0.9f) : mk.kind == "anchor" ? new Color(0.8f, 0.8f, 0.6f) : new Color(0.5f, 0.5f, 0.5f);
                var v = Prim(PrimitiveType.Sphere, levelRoot, mc);
                v.localScale = Vector3.one * (mk.kind == "boulder" ? 46f / Ppu : 0.22f);
                v.position = ToWorld(mk.x, mk.y + (mk.kind == "boulder" ? 23f : 0f), -0.1f);
            }
            foreach (var w in map.wasps)
            {
                var v = Place("Wasp", levelRoot, w.x, w.y, 0.55f);
                if (v == null)
                {
                    v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.95f, 0.75f, 0.1f));
                    v.localScale = new Vector3(0.3f, 0.2f, 0.2f);
                    var stripe = Prim(PrimitiveType.Cube, v, new Color(0.1f, 0.08f, 0.05f));
                    stripe.localScale = new Vector3(0.25f, 1.05f, 1.05f);
                }
                waspViews[w] = v;
            }
            foreach (var ct in map.cocoTrees)
                Place("PalmTreeBg", levelRoot, ct.x + 20f, ct.y, 150f / Ppu / 1.5f, 0.15f, 180f);
            foreach (var at in map.acornTrees)
            {
                // An oak bough hanging into the screen top (the acorn drops from it).
                if (Place("OakBough", levelRoot, at.x + 10f, map.groundY - 285f, 1.6f, 0.2f) != null) continue;
                var crown = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.2f, 0.45f, 0.2f));
                crown.localScale = new Vector3(2.2f, 1.1f, 1f);
                crown.position = ToWorld(at.x + 10f, map.groundY - 300f, 0.4f);
            }
            foreach (var vn in map.vines)
            {
                bool tiled = false;
                for (float y = vn.y0; y < vn.y1 - 4f; y += 44f)
                    tiled |= Stretch("VineSegment", levelRoot, vn.x - 30f, y, 60f, 46f, 0.6f, -0.8f) != null;
                if (tiled) continue;
                var leaves = Box(levelRoot, vn.x - 6f, vn.y0, 10f, vn.y1 - vn.y0, 0.7f, new Color(0.2f, 0.75f, 0.25f));
                leaves.position += new Vector3(0f, 0f, -0.05f);
            }
            foreach (var t in map.thorns)
            {
                if (Stretch("Thorns", levelRoot, t.x - 4f, t.y - 28f, t.w + 8f, 30f, 0.6f, -0.2f) != null) continue;
                int n = Mathf.Max(2, Mathf.RoundToInt(t.w / 14f));
                for (int i = 0; i < n; i++)
                {
                    var spike = Prim(PrimitiveType.Cube, levelRoot, new Color(0.7f, 0.15f, 0.2f));
                    spike.localScale = new Vector3(0.1f, 0.1f, 0.3f);
                    spike.rotation = Quaternion.Euler(0f, 0f, 45f);
                    spike.position = ToWorld(t.x + (i + 0.5f) * t.w / n, t.y - 8f);
                }
            }
            foreach (var m in map.movers)
            {
                if (m.kind == MoverKind.Frog || m.kind == MoverKind.Still) continue;   // drawn by BuildBogViews
                Transform mv = null;
                if (m.kind == MoverKind.Lily) mv = Stretch("LilyPad", levelRoot, m.x - 4f, m.y, m.w + 8f, 60f, 0.95f);
                else if (m.kind == MoverKind.Sink) mv = Stretch("SinkStep", levelRoot, m.x - 2f, m.y, m.w + 4f, 60f, 0.7f);
                else if (m.leaf) mv = Stretch("LeafLift", levelRoot, m.x - 8f, m.y, m.w + 16f, 30f, 0.9f);
                else mv = Stretch("Branch", levelRoot, m.x, m.y, m.w, 16f, 0.5f);
                if (mv != null)
                {
                    // Stretch puts the pivot at the bottom; movers are tracked by their top, so shift the model up.
                    var model = mv.GetChild(0); model.localPosition = new Vector3(0f, m.kind == MoverKind.Lily ? -0.1f : m.leaf ? -0.75f : -1f, 0f);
                    if (m.kind == MoverKind.Lily) mv.localScale = new Vector3((m.w + 8f) / Ppu, 0.6f, 0.95f);
                    moverViews[m] = mv;
                }
                else moverViews[m] = Box(levelRoot, m.x, m.y, m.w, 12f, 0.6f, new Color(0.4f, 0.75f, 0.3f));
            }
            if (map.bog)
            {
                // Murky bog water behind the banks, with a faint lighter surface.
                Box(levelRoot, -400f, map.groundY + 16f, map.length + 1200f, 420f, 1.9f, new Color(0.015f, 0.045f, 0.045f)).position += new Vector3(0f, 0f, 0.06f);
                var surf = Box(levelRoot, -400f, map.groundY + 14f, map.length + 1200f, 3f, 1.9f, new Color(0.08f, 0.17f, 0.15f));
                surf.position += new Vector3(0f, 0f, 0.05f);
            }
            foreach (var b in map.beetles)
            {
                var v = Place(b.crab ? "Crab" : "Beetle", levelRoot, b.x, b.y, b.crab ? 0.5f : 0.6f);
                if (v == null) { v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.15f, 0.45f, 0.3f)); v.localScale = new Vector3(0.4f, 0.26f, 0.3f); }
                beetleViews[b] = v;
            }
            foreach (var mo in map.moths)
            {
                var v = Place(mo.golden ? "MothGold" : "Moth", levelRoot, mo.x, mo.y, mo.golden ? 0.36f : 0.3f, -0.1f);
                if (v == null)
                {
                    v = Prim(PrimitiveType.Sphere, levelRoot, mo.golden ? new Color(1f, 0.85f, 0.2f) : new Color(0.55f, 0.75f, 1f));
                    v.localScale = Vector3.one * 0.14f;
                    v.position = ToWorld(mo.x, mo.y);
                }
                mothViews[mo] = v;
            }
            // Goal flag.
            if (Place("GoalFlag", levelRoot, map.goalX, map.groundY, 220f / Ppu, -0.2f) == null)
            {
                Box(levelRoot, map.goalX, map.groundY - 220f, 8f, 220f, 0.1f, new Color(0.9f, 0.9f, 0.9f));
                Box(levelRoot, map.goalX + 8f, map.groundY - 220f, 60f, 36f, 0.05f, new Color(0.6f, 0.3f, 0.9f));
            }
            if (mossy != null) BuildBackdrop();
            else
            {
                for (int i = 0; i < 14; i++)
                {
                    var hill = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.12f, 0.3f, 0.16f));
                    float size = 4f + (i * 37 % 5);
                    hill.localScale = new Vector3(size * 1.6f, size, 1f);
                    hill.position = new Vector3(i * 9f, -1.5f + size * 0.2f, 10f + (i % 3) * 4f);
                }
            }
        }

        // ---------------------------------------------------------------- Nyx's perch, the silk spider, swing anchors

        readonly Dictionary<Perch, Transform> perchViews = new Dictionary<Perch, Transform>();
        readonly Dictionary<Spider, Transform> spiderViews = new Dictionary<Spider, Transform>();
        readonly Dictionary<Anchor, Renderer> anchorGlows = new Dictionary<Anchor, Renderer>();
        LineRenderer silkLine;

        void BuildRideAndSwingViews()
        {
            perchViews.Clear(); spiderViews.Clear(); anchorGlows.Clear();
            foreach (var p in map.perches)
            {
                var pm = Place("Perch", levelRoot, p.x, p.y, 1.4f, -0.1f);
                if (pm != null) { perchViews[p] = pm; continue; }
                // A glowing purple wing-mark where Nyx waits for Flex.
                var v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.7f, 0.35f, 1f));
                v.localScale = Vector3.one * 0.2f;
                foreach (int side in new[] { -1, 1 })
                {
                    var wing = Prim(PrimitiveType.Sphere, v, new Color(0.85f, 0.7f, 1f));
                    wing.localScale = new Vector3(1.6f, 0.5f, 0.3f);
                    wing.localPosition = new Vector3(side * 0.9f, 0.6f, 0f);
                    wing.localRotation = Quaternion.Euler(0f, 0f, side * 25f);
                }
                perchViews[p] = v;
            }
            foreach (var sp in map.spiders)
            {
                var sm = Place("Spider", levelRoot, sp.x, sp.y, 0.55f, -0.1f);
                if (sm != null) { spiderViews[sp] = sm; continue; }
                var v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.92f, 0.92f, 0.96f));
                v.localScale = new Vector3(0.22f, 0.2f, 0.2f);
                for (int i = 0; i < 8; i++)
                {
                    var leg = Prim(PrimitiveType.Cube, v, new Color(0.8f, 0.8f, 0.85f));
                    int side = i < 4 ? -1 : 1; float k = (i % 4) - 1.5f;
                    leg.localScale = new Vector3(1.1f, 0.12f, 0.12f);
                    leg.localPosition = new Vector3(side * 0.7f, -0.1f, k * 0.25f);
                    leg.localRotation = Quaternion.Euler(0f, k * 15f, side * -30f);
                }
                // Its thread up into the leaves.
                var thread = Box(levelRoot, sp.x - 1f, sp.y - 160f, 2f, 150f, 0.02f, new Color(0.95f, 0.95f, 1f));
                thread.SetParent(v, true);
                spiderViews[sp] = v;
            }
            foreach (var a in map.anchors)
            {
                var knot = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.75f, 0.7f, 0.55f));
                knot.localScale = Vector3.one * 0.18f;
                knot.position = ToWorld(a.x, a.y, -0.05f);
                if (Place("Anchor", levelRoot, a.x, a.y, 0.9f, -0.05f) != null) knot.GetComponent<Renderer>().enabled = false;
                var glow = Prim(PrimitiveType.Sphere, knot, new Color(0.8f, 0.85f, 1f));
                glow.localScale = Vector3.one * 2.2f;
                var gr = glow.GetComponent<Renderer>();
                gr.material.color = new Color(0.8f, 0.85f, 1f);
                anchorGlows[a] = gr;
                // A short leafy bough the anchor hangs from.
                if (mossy == null) Box(levelRoot, a.x - 50f, a.y - 26f, 100f, 14f, 0.4f, new Color(0.25f, 0.5f, 0.2f));
            }
            if (silkLine == null)
            {
                silkLine = new GameObject("Silk").AddComponent<LineRenderer>();
                silkLine.transform.SetParent(transform, false);
                silkLine.material = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default")) { color = new Color(0.95f, 0.96f, 1f) };
                silkLine.widthMultiplier = 0.035f;
                silkLine.positionCount = 2;
                silkLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            silkLine.enabled = false;
        }

        void StepPerchesAndSpiders()
        {
            float hy0 = flex.Y - tuning.bodyHeight, hy1 = flex.Y;
            foreach (var p in map.perches)
            {
                if (!p.got && flex.Carry <= 0f && Mathf.Abs(p.x - flex.X) < 30f && p.y > flex.Y - tuning.bodyHeight - 20f && p.y < flex.Y + 20f)
                {
                    p.got = true; p.cool = 0f; flex.StartRide();
                    fx.Play("Wind", 0.8f, 0f); fx.Burst(W(p.x, p.y), new Color(0.75f, 0.5f, 1f), 18, 2.4f, 0.12f, 0.5f);
                    Toast("Nyx grabs you! Hold JUMP to fly up, let go to glide");
                }
                if (p.got && flex.Ride <= 0f) { p.cool += Dt; if (p.cool > 2.5f) p.got = false; }
            }
            foreach (var sp in map.spiders)
            {
                if (sp.got) continue;
                if (Mathf.Abs(sp.x - flex.X) < 26f && sp.y > hy0 - 10f && sp.y < hy1 + 10f)
                {
                    sp.got = true; flex.Silk = 25f;
                    fx.Play("Chime", 0.7f, 0f); fx.Burst(W(sp.x, sp.y), Color.white, 16, 2f, 0.1f, 0.5f);
                    Toast("Spider silk! Tap jump in the air near a glowing branch to swing");
                }
            }
        }

        bool swingHint;

        // ---------------------------------------------------------------- boulder gate (index8.html w1Tick, puz k:'plate')

        readonly Dictionary<BoulderPuzzle, (Transform boulder, Transform gate, Transform plate)> puzzleViews = new Dictionary<BoulderPuzzle, (Transform, Transform, Transform)>();

        void StepPuzzles(float stickX)
        {
            float gy = map.groundY;
            foreach (var p in map.puzzles)
            {
                var b = p.boulder;
                // Push: walking into its side on the same level moves it (and Flex) at 95 px/s.
                int dir = stickX > 0.3f ? 1 : stickX < -0.3f ? -1 : 0;
                bool feetOn = Mathf.Abs(flex.Y - (b.y + b.h)) < 6f;
                if (dir != 0 && feetOn && flex.OnGround)
                {
                    float edge = dir > 0 ? b.x - (flex.X + tuning.bodyWidth / 2f) : (flex.X - tuning.bodyWidth / 2f) - (b.x + b.w);
                    if (edge > -4f && edge < 5f)
                    {
                        float nx = b.x + dir * 95f * Dt; bool blocked = false;
                        foreach (var so in map.solids)
                        {
                            if (so == b || (so.kind == SolidKind.Gate && p.open >= 1f)) continue;
                            if (nx < so.x + so.w && nx + b.w > so.x && b.y + b.h - 2f > so.y && b.y + 2f < so.y + so.h) blocked = true;
                        }
                        if (!blocked) { b.x = nx; p.rot += dir * 95f * Dt / 23f; flex.X += dir * 95f * Dt * 0.9f; }
                    }
                }
                // Gravity: it drops off the ledge and lands with a thud.
                float top = float.NaN;
                foreach (var so in map.solids)
                {
                    if (so == b || so.kind == SolidKind.Gate || !map.IsSolid(so)) continue;
                    if (b.x + b.w - 6f > so.x && b.x + 6f < so.x + so.w && so.y >= b.y + b.h - 2f && (float.IsNaN(top) || so.y < top)) top = so.y;
                }
                if (float.IsNaN(top) || top > b.y + b.h + 0.5f)
                {
                    p.vy += 1500f * Dt; b.y += p.vy * Dt;
                    if (!float.IsNaN(top) && b.y + b.h >= top) { b.y = top - b.h; if (p.vy > 300f) { Toast("THUD!"); fx.Play("Boom", 0.5f, 0.05f); fx.Burst(W(b.x + b.w / 2f, b.y + b.h), new Color(0.6f, 0.55f, 0.45f), 18, 2.2f, 0.12f, 0.5f); } p.vy = 0f; }
                    if (b.y > H + 200f) { b.y = p.startY; b.x = p.startX; p.vy = 0f; }
                }
                bool bOn = b.x + b.w / 2f > p.plateX0 && b.x + b.w / 2f < p.plateX1 && Mathf.Abs(b.y + b.h - gy) < 3f;
                bool fOn = flex.OnGround && Mathf.Abs(flex.Y - gy) < 3f && flex.X > p.plateX0 && flex.X < p.plateX1;
                p.down = bOn || fOn;
                if (bOn && !p.solved) { p.solved = true; Toast(map.fireGates.Contains(p) ? "🔥 VENT PLUGGED!" : "✨ GATE OPEN!"); fx.Play("Chime", 0.9f, 0f); fx.Burst(W(p.gate.x + 22f, map.groundY - 200f), new Color(0.5f, 1f, 0.7f), 26, 2.6f, 0.14f, 0.7f); }
                if (!p.hinted && Mathf.Abs(flex.X - p.gate.x) < 260f) { p.hinted = true; if (!p.solved) Toast(map.fireGates.Contains(p) ? "Push the boulder onto the vent to put the fire out!" : "The gate needs something heavy on the stone plate..."); }
                p.open = Mathf.Clamp01(p.open + (p.down ? 2f : -1.5f) * Dt);
                p.gate.y = p.gateY0 - p.open * 470f;
            }
        }

        void BuildPuzzleViews()
        {
            puzzleViews.Clear();
            foreach (var p in map.puzzles)
            {
                Transform boulder;
                var bm = Model("Boulder", levelRoot);
                if (bm != null)
                {
                    // Pivot at the middle so it can roll.
                    boulder = new GameObject("Boulder pivot").transform; boulder.SetParent(levelRoot, false);
                    bm.SetParent(boulder, false); bm.localPosition = new Vector3(0f, -0.5f, 0f);
                    boulder.localScale = Vector3.one * (p.boulder.w / Ppu) * 1.1f;
                }
                else
                {
                    boulder = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.52f, 0.52f, 0.46f));
                    boulder.localScale = Vector3.one * (p.boulder.w / Ppu) * 1.05f;
                    var moss = Prim(PrimitiveType.Sphere, boulder, new Color(0.3f, 0.55f, 0.22f));
                    moss.localScale = new Vector3(0.7f, 0.35f, 0.7f); moss.localPosition = new Vector3(0f, 0.38f, 0f);
                }
                var gate = new GameObject("Gate").transform; gate.SetParent(levelRoot, false);
                if (map.fireGates.Contains(p)) { }   // a wall of fire: drawn by BuildCinderViews
                else if (Stretch("Gate", gate, p.gate.x, p.gate.y, p.gate.w, p.gate.h, 0.8f) == null)
                {
                    Box(gate, p.gate.x, p.gate.y, p.gate.w, p.gate.h, 0.8f, new Color(0.3f, 0.3f, 0.34f));
                    for (int i = 0; i < 4; i++) Box(gate, p.gate.x + 4f, p.gate.y + 40f + i * 110f, p.gate.w - 8f, 10f, 0.85f, new Color(0.55f, 0.5f, 0.35f));
                }
                var plate = Stretch("Plate", levelRoot, p.plateX0, map.groundY - 8f, p.plateX1 - p.plateX0, 8f, 1.0f, -0.3f)
                            ?? Box(levelRoot, p.plateX0, map.groundY - 6f, p.plateX1 - p.plateX0, 8f, 1.2f, new Color(0.62f, 0.6f, 0.52f));
                if (map.fireLook) { Sandstone(boulder, new Color(0.3f, 0.2f, 0.18f)); Sandstone(plate, new Color(0.25f, 0.16f, 0.14f)); }   // basalt, not mossy stone
                puzzleViews[p] = (boulder, gate, plate);
            }
        }

        void SyncPuzzleViews()
        {
            foreach (var kv in puzzleViews)
            {
                var p = kv.Key; var (boulder, gate, plate) = kv.Value;
                boulder.position = ToWorld(p.boulder.x + p.boulder.w / 2f, p.boulder.y + p.boulder.h / 2f, 0f);
                boulder.rotation = Quaternion.Euler(0f, 0f, -p.rot * Mathf.Rad2Deg);
                gate.position = new Vector3(0f, (p.gateY0 - p.gate.y) / Ppu, 0f);
                plate.position = mossy != null ? ToWorld((p.plateX0 + p.plateX1) / 2f, map.groundY + (p.down ? 4f : 0f), -0.3f)
                                               : ToWorld((p.plateX0 + p.plateX1) / 2f, map.groundY - (p.down ? 1f : 4f), 0f);
            }
        }

        static readonly Color GorgeTone = new Color(0.42f, 0.21f, 0.18f);   // Magma Falls: red gorge rock
        /// <summary>Draws a solid with the Mossy Trail props. False if the props aren't imported (grey boxes then).</summary>
        bool Dress(Solid s, float h)
        {
            if (mossy == null) return false;
            Transform v = null;
            if (map.pillars.Contains(s) && Stretch("SandPillar", levelRoot, s.x, s.y, s.w, map.groundY + 60f - s.y, 0.9f) != null) return true;
            if (s.kind == SolidKind.Rail)
            {
                // Track: a dark ground body with ties and rails along the top.
                Box(levelRoot, s.x, s.y + 6f, s.w, h - 6f, 2f, new Color(0.12f, 0.08f, 0.05f));
                var tr = Stretch("RailTrack", levelRoot, s.x, s.y - 8f, s.w, 14f, 1.2f);
                if (tr != null) { Stretch("MineCap", levelRoot, s.x - 4f, s.y - 2f, s.w + 8f, 14f, 2.05f, 0.1f); return true; }
                return false;
            }
            if (s.kind == SolidKind.Slab) return Stretch("MagmaSlab", levelRoot, s.x, s.y, s.w, s.h + 10f, 0.8f) != null;
            if (s.kind == SolidKind.Beam) return Stretch("TimberBeam", levelRoot, s.x, s.y, s.w, s.h + 4f, 0.7f) != null;
            switch (s.kind)
            {
                case SolidKind.Ground:
                case SolidKind.Ledge:
                case SolidKind.Wall:
                {
                    var body = Box(levelRoot, s.x, s.y + 6f, s.w, h - 6f, s.kind == SolidKind.Ground ? 2f : 0.8f,
                        s.kind == SolidKind.Ground ? (map.mines ? new Color(0.14f, 0.09f, 0.06f) : map.dunesLook ? new Color(0.55f, 0.38f, 0.2f) : map.fireLook ? new Color(0.09f, 0.05f, 0.045f) : map.beachLook ? new Color(0.3f, 0.24f, 0.15f) : map.caveLook ? new Color(0.09f, 0.075f, 0.12f) : map.enchLook ? new Color(0.1f, 0.075f, 0.15f) : new Color(0.16f, 0.1f, 0.055f)) : map.fireLook ? new Color(0.08f, 0.045f, 0.04f) : new Color(0.11f, 0.12f, 0.1f));
                    var capT = Stretch(map.mines ? "MineCap" : map.dunesLook ? "DuneCap" : map.fireLook ? "CinderCap" : map.beachLook ? "SandCap" : map.caveLook ? "CaveCap" : map.enchLook ? "EnchCap" : "GrassCap", levelRoot, s.x - 4f, s.y - 6f, s.w + 8f, 20f, s.kind == SolidKind.Ground ? 2.05f : 0.85f);
                    if (map.magma) Sandstone(capT, GorgeTone);
                    if (map.obsidian) Sandstone(capT, new Color(0.24f, 0.18f, 0.3f));   // glassy black-violet obsidian
                    if (s.kind == SolidKind.Ground) DressGround(s);
                    // Front faces: pebbles and roots in the soil, stacked mossy stones on ledges and cliffs.
                    float front = s.kind == SolidKind.Ground ? -1.02f : -0.42f;
                    if (s.kind == SolidKind.Ground && (map.beachLook || map.dunesLook)) { }
                    else if (s.kind == SolidKind.Ground)
                        for (float x = s.x + 10f; x < s.x + s.w - 30f; x += 64f)
                        {
                            var sf = Stretch(map.fireLook ? "BasaltFace" : map.caveLook ? "CaveFace" : "SoilFace", levelRoot, x, s.y + 10f, 60f, 46f, 0.1f, front);
                            if (map.magma) Sandstone(sf, GorgeTone);
                            if (map.obsidian) Sandstone(sf, new Color(0.24f, 0.18f, 0.3f));
                        }
                    else if (s.kind != SolidKind.Ground)
                    {
                        float bottom = Mathf.Min(s.y + h, map.groundY + 60f);
                        for (float y = s.y + 12f; y < bottom - 20f; y += 62f)
                            for (float x = s.x + 4f; x < s.x + s.w - 20f; x += 64f)
                            {
                                var rf = Stretch(map.fireLook ? "BasaltFace" : map.caveLook ? "CaveFace" : "RockFace", levelRoot, x, y, Mathf.Min(68f, s.x + s.w - x), 64f, 0.2f, front);
                                if (map.magma) Sandstone(rf, GorgeTone);
                                if (map.obsidian) Sandstone(rf, new Color(0.24f, 0.18f, 0.3f));
                                else if (map.beachLook || map.dunesLook) Sandstone(rf);
                                else if (map.enchLook) Sandstone(rf, new Color(0.34f, 0.3f, 0.55f));
                            }
                    }
                    return true;
                }
                case SolidKind.Stump: v = Stretch("Stump", levelRoot, s.x - 4f, s.y, s.w + 8f, s.h, 0.7f); break;
                case SolidKind.Trunk: v = Stretch("TrunkWall", levelRoot, s.x, s.y, s.w, h, 1.4f); if (v != null) Stretch("GrassCap", levelRoot, s.x - 6f, s.y - 6f, s.w + 12f, 20f, 1.45f); break;
                case SolidKind.Branch: v = Stretch("Branch", levelRoot, s.x - 6f, s.y - 2f, s.w + 12f, s.h + 14f, 0.5f); break;   // a bit chunkier than its 22 px top
                case SolidKind.Crate: v = Stretch("Crate", levelRoot, s.x, s.y, s.w, s.h, 0.42f); if (v != null) crateViews[s] = v; break;
                case SolidKind.Block: v = Stretch("StoneBlock", levelRoot, s.x, s.y, s.w, s.h, 0.42f); break;
                case SolidKind.Log: v = Stretch("Branch", levelRoot, s.x, s.y, s.w, s.h, 0.5f); break;
                case SolidKind.Rock:
                    v = Stretch("Boulder", levelRoot, s.x, s.y, s.w, s.h, 0.6f);
                    if (map.fireLook) Sandstone(v, new Color(0.3f, 0.2f, 0.17f));   // no green moss in the Fire Realm
                    break;
            }
            return v != null;
        }

        /// <summary>Ferns, grass tufts, mushrooms and rocks along the ground's front edge (seeded by position).</summary>
        void DressGround(Solid s)
        {
            var rnd = new System.Random((int)s.x * 31 + 7);
            string[] kinds = map.mines ? new[] { "CinderRock", "CinderRock", "ObsidianShard" } : map.dunesLook ? new[] { "Cactus", "Bone", "Rock", "Cactus" } : map.fireLook ? new[] { "CinderRock", "ObsidianShard", "CinderRock" } : map.enchLook ? new[] { "GlowFlower", "Fern", "GrassTuft", "GlowFlower", "Mushrooms", "GrassTuft" } : map.caveLook ? new[] { "Crystal", "Stalagmite", "Rock", "Mushrooms", "Crystal", "Stalagmite" } : map.beachLook ? new[] { "Shell", "Starfish", "Seaweed", "Rock", "Shell" } : map.bog ? new[] { "Reeds", "GrassTuft", "Reeds", "Mushrooms", "Fern" } : new[] { "GrassTuft", "Fern", "GrassTuft", "Mushrooms", "GrassTuft", "Rock" };
            for (float x = s.x + 20f; x < s.x + s.w - 20f; x += 55f + (float)rnd.NextDouble() * 70f)
            {
                string k = kinds[rnd.Next(kinds.Length)];
                float size = k == "Rock" ? 0.35f : k == "Fern" ? 0.7f : k == "Reeds" ? 1.1f : k == "Shell" || k == "Starfish" ? 0.22f : k == "Seaweed" ? 0.5f : k == "GlowFlower" ? 0.3f : k == "Crystal" ? 0.4f : k == "CinderRock" ? 0.4f : k == "Cactus" ? 0.75f : k == "Bone" ? 0.35f : k == "ObsidianShard" ? 0.5f : k == "Stalagmite" ? 0.45f : 0.55f;
                Place(k, levelRoot, x, s.y + 2f, size * (0.8f + (float)rnd.NextDouble() * 0.5f), -0.7f - (float)rnd.NextDouble() * 0.4f, (float)rnd.NextDouble() * 360f);
            }
        }

        void BuildBackdrop()
        {
            // Moon, misty tree lines behind (dark blue silhouettes, as in Ancient Forest) and fireflies.
            var root = new GameObject("Backdrop").transform; root.SetParent(levelRoot, false);
            var moon = map.caveLook || map.fireLook || map.dunesLook ? null : Model("Moon", root);
            if (moon != null) { moon.localScale = Vector3.one * 5f; moon.position = new Vector3(14f, 9f, 45f); }
            var rnd = new System.Random(5);
            string[] kinds = map.mines ? new[] { "MineSupport", "MineSupport" } : map.dunesLook ? new[] { "DuneBg", "PyramidBg" } : map.fireLook ? new[] { "BasaltColumnBg", "Volcano" } : map.caveLook ? new[] { "CavePillar", "Stalagmite" } : map.enchLook ? new[] { "EnchTree", "EnchTree" } : map.beachLook ? new[] { "PalmTreeBg", "PalmTreeBg" } : new[] { "BgTree", "BgTreeTall" };
            if (map.beachLook)
            {
                // The night sea behind the beach, with a pale strip where the moon catches it.
                var sea = BuildSafe.Primitive(PrimitiveType.Cube); Destroy(sea.GetComponent<Collider>());
                sea.transform.SetParent(root, false);
                sea.transform.position = new Vector3(map.length / Ppu / 2f, -1.6f, 30f);
                sea.transform.localScale = new Vector3(map.length / Ppu + 200f, 0.2f, 60f);
                sea.GetComponent<Renderer>().material.color = new Color(0.03f, 0.08f, 0.14f);
            }
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (map.magma) BuildMagmaBackdrop(root, rnd);
            if (map.lair) BuildLairBackdrop(root, rnd);
            for (int layer = 0; layer < 3 && !map.magma && !map.lair; layer++)
            {
                var mat = new Material(shader) { color = map.mines ? Color.Lerp(new Color(0.16f, 0.1f, 0.06f), new Color(0.08f, 0.05f, 0.03f), layer / 2f) : map.dunesLook ? Color.Lerp(new Color(0.88f, 0.64f, 0.4f), new Color(0.92f, 0.7f, 0.47f), layer / 2f) : map.fireLook ? Color.Lerp(new Color(0.07f, 0.03f, 0.03f), new Color(0.1f, 0.035f, 0.03f), layer / 2f) : map.caveLook ? Color.Lerp(new Color(0.07f, 0.055f, 0.1f), new Color(0.04f, 0.03f, 0.06f), layer / 2f) : Color.Lerp(new Color(0.045f, 0.09f, 0.13f), new Color(0.03f, 0.06f, 0.09f), layer / 2f) };
                if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0f);
                float z = 12f + layer * 9f, len = map.length / Ppu + 40f;
                for (float x = -20f; x < len; x += 4f + (float)rnd.NextDouble() * 4f + layer * 2f)
                {
                    var v = Model(kinds[rnd.Next(2)], root);
                    if (v == null) return;
                    float size = (map.beachLook ? 2.5f : 5f) + (float)rnd.NextDouble() * 3f + layer * 2.5f;
                    v.localScale = Vector3.one * (map.mines ? size * 0.6f : map.dunesLook ? size * 0.42f : map.fireLook ? size * 0.5f : map.beachLook ? size * 0.55f : map.caveLook ? size * 0.45f : map.enchLook ? size * 0.6f : size);
                    v.position = new Vector3(x, -1.2f, z);
                    v.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                    if (map.enchLook && layer == 0) continue;   // the nearest row keeps its glowing teal and violet leaves
                    foreach (var r in v.GetComponentsInChildren<Renderer>())
                    {
                        var mats = r.sharedMaterials;
                        for (int k = 0; k < mats.Length; k++) mats[k] = mat;
                        r.sharedMaterials = mats;
                    }
                }
            }
            Color flyC = map.mines ? new Color(1f, 0.6f, 0.2f) : map.dunesLook ? new Color(1f, 0.92f, 0.75f) : map.fireLook ? new Color(1f, 0.55f, 0.2f) : map.caveLook ? new Color(0.4f, 0.9f, 1f) : map.enchLook ? new Color(1f, 0.75f, 1f) : new Color(0.6f, 1f, 0.35f);   // cave: drifting glow spores
            var flyMat = new Material(shader) { color = flyC };
            flyMat.EnableKeyword("_EMISSION"); flyMat.SetColor("_EmissionColor", flyC * 2.2f);
            if (map.caveLook)
            {
                // The cave roof: a dark rock band above the play area with hanging stalactites.
                var roofMat = new Material(shader) { color = new Color(0.05f, 0.04f, 0.07f) };
                var roof = BuildSafe.Primitive(PrimitiveType.Cube); Destroy(roof.GetComponent<Collider>());
                roof.transform.SetParent(root, false); roof.GetComponent<Renderer>().sharedMaterial = roofMat;
                roof.transform.position = new Vector3(map.length / Ppu / 2f, 9.6f, 6f);
                roof.transform.localScale = new Vector3(map.length / Ppu + 60f, 3f, 20f);
                for (float x = -5f; x < map.length / Ppu + 10f; x += 1.5f + (float)rnd.NextDouble() * 2.5f)
                {
                    var st = Model("Stalactite", root);
                    if (st == null) break;
                    float sz = 1.2f + (float)rnd.NextDouble() * 1.6f;
                    st.localScale = Vector3.one * sz; st.position = new Vector3(x, 8.3f - sz * 1.4f, 4f + (float)rnd.NextDouble() * 6f);
                    foreach (var r in st.GetComponentsInChildren<Renderer>()) r.sharedMaterial = roofMat;
                }
            }
            for (int i = 0; i < 70; i++)
            {
                var f = BuildSafe.Primitive(PrimitiveType.Sphere); Destroy(f.GetComponent<Collider>());
                f.transform.SetParent(root, false);
                f.GetComponent<Renderer>().sharedMaterial = flyMat;
                f.transform.localScale = Vector3.one * (0.05f + (float)rnd.NextDouble() * 0.04f);
                f.transform.position = new Vector3((float)rnd.NextDouble() * map.length / Ppu, -1f + (float)rnd.NextDouble() * 12f, 1.5f + (float)rnd.NextDouble() * 5f);
            }
        }

        void BuildFlexAndNyx()
        {
            flexView = new GameObject("Flex").transform;
            flexView.SetParent(transform, false);
            nyxView = new GameObject("Nyx").transform;
            nyxView.SetParent(transform, false);
            // Blender models (Art/Characters) when imported; simple shapes otherwise.
            flexRig = CharacterRig.SpawnFlex(flexView, tuning.bodyHeight / Ppu * 1.2f, Vector3.right);
            nyxRig = CharacterRig.SpawnNyx(nyxView, 0.6f, Vector3.right);
            if (flexRig != null && nyxRig != null)
            {
                flexRenderers.AddRange(flexRig.Renderers);
                flexRig.Play("Idle", 0f);
                nyxRig.Play("Hover", 0f);
                return;
            }
            if (flexRig != null) Destroy(flexRig.gameObject);
            if (nyxRig != null) Destroy(nyxRig.gameObject);
            flexRig = nyxRig = null;
            var body = Prim(PrimitiveType.Capsule, flexView, new Color(0.18f, 0.45f, 0.25f));
            body.localScale = new Vector3(tuning.bodyWidth / Ppu * 1.3f, tuning.bodyHeight / Ppu / 2f, tuning.bodyWidth / Ppu * 1.3f);
            body.localPosition = new Vector3(0f, tuning.bodyHeight / Ppu / 2f, 0f);
            var visor = Prim(PrimitiveType.Sphere, flexView, new Color(1f, 0.7f, 0.2f));
            visor.localScale = new Vector3(0.12f, 0.07f, 0.12f);
            visor.localPosition = new Vector3(0.06f, tuning.bodyHeight / Ppu * 0.85f, 0f);
            flexRenderers.AddRange(flexView.GetComponentsInChildren<Renderer>());

            var nb = Prim(PrimitiveType.Capsule, nyxView, new Color(0.55f, 0.25f, 0.85f));
            nb.localRotation = Quaternion.Euler(0f, 0f, 90f);
            nb.localScale = new Vector3(0.1f, 0.2f, 0.1f);
            for (int i = 0; i < 2; i++)
            {
                var pivot = new GameObject("Wing").transform;
                pivot.SetParent(nyxView, false);
                pivot.localPosition = new Vector3(0f, 0.03f, i == 0 ? -0.04f : 0.04f);
                var w = Prim(PrimitiveType.Cube, pivot, new Color(0.75f, 0.85f, 1f));
                w.localPosition = new Vector3(0f, 0.11f, 0f);
                w.localScale = new Vector3(0.08f, 0.22f, 0.015f);
                nyxWings.Add(pivot);
            }
        }

        void AnimateFlex()
        {
            if (flexRig == null) return;
            bool airborne = !flex.OnGround && flex.Climb == null;
            if (!airborne)
            {
                float speed = Mathf.Abs(flex.VX);
                if (speed > 25f) flexRig.Play("Run", 0.1f, Mathf.Clamp(speed / tuning.runSpeed * 1.3f, 0.5f, 1.6f));
                else flexRig.Play("Idle", 0.15f);
            }
            else if (!wasAirborne && flex.VY < 0f) flexRig.Restart("Jump");
            else if (wasAirborne && flex.VY < lastVY - 250f) flexRig.Restart("DoubleJump"); // second jump or flutter kick
            else if (flex.VY > 80f) flexRig.Play("Fall", 0.2f);
            wasAirborne = airborne;
            lastVY = flex.VY;
        }

        // ---------------------------------------------------------------- loop

        void Update()
        {
#if UNITY_EDITOR
            // Test keys: ] jumps to the start of the next chunk, G toggles no damage.
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.gKey.wasPressedThisFrame) { god = !god; Toast(god ? "No damage (G)" : "Damage on"); }
            if (kb != null && kb.rightBracketKey.wasPressedThisFrame && phase == Phase.Playing) SkipToNextChunk();
            AutoKeys(kb);
            if (kb != null && !FromLevel && (kb.digit1Key.wasPressedThisFrame || kb.digit2Key.wasPressedThisFrame || kb.digit3Key.wasPressedThisFrame || kb.digit4Key.wasPressedThisFrame || kb.digit5Key.wasPressedThisFrame || kb.digit6Key.wasPressedThisFrame || kb.digit7Key.wasPressedThisFrame || kb.digit8Key.wasPressedThisFrame || kb.digit9Key.wasPressedThisFrame || kb.mKey.wasPressedThisFrame || kb.nKey.wasPressedThisFrame))
            {
                testLayout = kb.digit2Key.wasPressedThisFrame ? 1 : kb.digit3Key.wasPressedThisFrame ? 2 : kb.digit4Key.wasPressedThisFrame ? 3 : kb.digit5Key.wasPressedThisFrame ? 4 : kb.digit6Key.wasPressedThisFrame ? 5 : kb.digit7Key.wasPressedThisFrame ? 6 : kb.digit8Key.wasPressedThisFrame ? 7 : kb.digit9Key.wasPressedThisFrame ? 8 : kb.mKey.wasPressedThisFrame ? 9 : kb.nKey.wasPressedThisFrame ? 10 : 0;
                StartLevel(true); Toast(DefaultName);
            }
#endif
            screenW = H * mainCam.aspect;
            input.Poll();
            accumulator += Mathf.Min(Time.deltaTime, 0.1f);
            while (accumulator >= Dt)
            {
                SimStep();
                accumulator -= Dt;
            }
            SyncViews();
        }

        void SimStep()
        {
            if (phase != Phase.Playing)
            {
#if UNITY_EDITOR
                if (auto) { input.ConsumeEvents(); AutoLevelEnded(); return; }
#endif
                bool tapped = false;
                foreach (var e in input.JumpEvents) if (e) tapped = true;
                input.ConsumeEvents();
                if (tapped) StartLevel(resetLives: phase == Phase.GameOver);
                return;
            }

            if (invincible > 0) invincible--;
            if (toastT > 0f) toastT -= Dt;

            Vector2 stick = input.Stick;
#if UNITY_EDITOR
            if (auto) { input.JumpEvents.Clear(); stick = AutoStep(); }
#endif
            foreach (var press in input.JumpEvents)
            {
                if (press)
                {
                    DunesPress();
                    bool wasGround = flex.OnGround, wasSwing = flex.SwingOn != null;
                    float vy0 = flex.VY;
                    flex.Press();
                    if (wasSwing && flex.SwingOn == null) fx.Play("Whoosh", 0.35f, 0.05f);
                    else if (flex.VY < vy0 - 1f) fx.Play("Flap", wasGround ? 0.7f : 0.85f, 0.06f, 0.04f);   // jump / double jump
                }
                else flex.Release();
            }
            bool firePressed = input.FirePressed, fireHeld = input.FireHeld;
            input.ConsumeEvents();

            preStepVY = flex.VY;
            float preX = flex.X;
            bool fell = flex.Step(stick);
            StepCarts(preX);
            StepPerchesAndSpiders();
            StepPuzzles(stick.x);
            if (fell)
            {
#if UNITY_EDITOR
                AutoNote("fall");
#endif
                if (Hurt() && phase != Phase.Playing) return;
                flex.Respawn();
            }

            UpdateCamera();
            StepEnemies(flex.PrevY);
            StepFire(firePressed, fireHeld);
            StepMoths();
            StepNyx();

            if (flex.X >= map.goalX)
            {
                phase = Phase.Goal;
                fx.Play("LevelClear", 0.9f, 0f); fx.StopMusic(1.2f);
                Toast("GOAL!  Time bonus +" + Mathf.FloorToInt(timeLeft) * 5);
                GameState.AddMoths(moths);
                GameState.RecordLevel(level != null ? level.id : "test_foot", Mathf.FloorToInt(timeLeft) * 50, 0, moths);
                if (pagesFound != 0) GameState.RecordFound(level != null ? level.id : "test_foot", pagesFound);
                GameState.Save();
                return;
            }

            if (flex.Carry <= 0f)
            {
                timeLeft -= Dt;
                if (timeLeft <= 30f && timeLeft + Dt > 30f) Toast("Hurry up! 30 seconds left");
                if (timeLeft <= 0f)
                {
                    invincible = 0;
                    Toast("Time's up!");
                    if (Hurt() && phase == Phase.Playing) StartLevel(resetLives: false);
                }
            }
        }

#if UNITY_EDITOR
        void SkipToNextChunk()
        {
            foreach (var c in map.chunkStarts)
            {
                if (c.x <= flex.X + 60f) continue;
                // Land just before the chunk start, or on the first surface after it (chunks can begin with a gap).
                float x = c.x + 20f, top = float.MaxValue;
                for (float probe = c.x - 30f; probe < c.x + 500f && top == float.MaxValue; probe += 10f)
                {
                    x = probe;
                    foreach (var so in map.solids) if (map.IsSolid(so) && x > so.x + 4f && x < so.x + so.w - 4f) top = Mathf.Min(top, so.y);
                    foreach (var o in map.oneWays) if (x > o.x + 4f && x < o.x + o.w - 4f) top = Mathf.Min(top, o.y);
                }
                if (top == float.MaxValue) { x = c.x + 20f; top = map.groundY; }
                flex.X = x; flex.Y = top - 1f; flex.VY = 0f; flex.VX = 0f; flex.Climb = null; flex.SafeX = x; flex.SafeY = top - 1f;
                cam = Mathf.Max(0f, x - screenW * tuning.camLeadFraction);
                Toast("▶ " + c.name);
                return;
            }
        }
#endif

        void UpdateCamera()
        {
            float target = flex.X - screenW * tuning.camLeadFraction;
            if (target > cam) cam += (target - cam) * tuning.camLerp;
            else if (flex.X < cam + screenW * tuning.camBackFraction) cam += ((flex.X - screenW * tuning.camBackFraction) - cam) * tuning.camLerp;
            if (cam > map.length - screenW) cam = map.length - screenW;
            if (cam < 0f) cam = 0f;
            // w1Tick: follow Flex upward when he climbs high.
            float ty = Mathf.Max(0f, H * tuning.camYTargetFraction - flex.Y);
            if (flex.Carry > 0f) ty = Mathf.Max(0f, H * tuning.camYTargetFraction - flex.SafeY + tuning.carryHeightAboveSafe);
            camY += (ty - camY) * tuning.camYLerp;
        }

        void StepEnemies(float prevY)
        {
            float hx0 = flex.X - tuning.bodyWidth / 2f, hx1 = flex.X + tuning.bodyWidth / 2f;
            float hy0 = flex.Y - tuning.bodyHeight, hy1 = flex.Y;
            foreach (var b in map.beetles)
            {
                if (!b.alive) continue;
                b.x += b.vx * Dt;
                if (!float.IsNaN(b.minX) && (b.x < b.minX || b.x > b.maxX)) b.vx *= -1f;
                if (Mathf.Abs(b.x - flex.X) < 24f && hy1 > b.y - 30f && hy0 < b.y)
                {
                    if (flex.VY > 0f && prevY <= b.y - 18f) { Defeat(b, "STOMP +2"); flex.Bounce(); }
                    else if (flex.Carry <= 0f) { if (Hurt() && phase != Phase.Playing) return; }
                }
            }
            StepBog(hy0, hy1);
            StepOwlets(prevY, hy0, hy1);
            if (phase != Phase.Playing) return;
            StepWaspsAndAcorns(prevY, hx0, hx1, hy0, hy1);
            if (phase != Phase.Playing) return;
            StepBeach(prevY, hy0, hy1);
            if (phase != Phase.Playing) return;
            StepCave(hx0, hx1, hy0, hy1);
            if (phase != Phase.Playing) return;
            StepEnch(hy0, hy1);
            if (phase != Phase.Playing) return;
            StepCinder(prevY, hx0, hx1, hy0, hy1);
            if (phase != Phase.Playing) return;
            StepDunes();
            if (phase != Phase.Playing) return;
            StepObsidian(hx0, hx1, hy0, hy1);
            if (phase != Phase.Playing) return;
            StepMines(hy0, hy1);
            if (phase != Phase.Playing) return;
            StepMagma();
            if (phase != Phase.Playing) return;
            StepDrake(prevY);
            if (phase != Phase.Playing) return;
            foreach (var t in map.thorns)
            {
                if (hx1 > t.x + 4f && hx0 < t.x + t.w - 4f && hy1 > t.y - 24f && flex.Carry <= 0f)
                {
                    if (Hurt() && phase != Phase.Playing) return;
                }
            }
        }

        /// <summary>index8.html gUpdate flyers: wasps (hover, dive, rise; stomp +3) and acorns dropped by overhanging trees.</summary>
        void StepWaspsAndAcorns(float prevY, float hx0, float hx1, float hy0, float hy1)
        {
            foreach (var f in map.wasps)
            {
                if (!f.alive) continue;
                f.ph += Dt * 3f;
                float dx = flex.X - f.x;
                if (f.state == WaspState.Hover)
                {
                    f.x = f.hx + Mathf.Sin(f.ph) * 40f; f.y = f.hy + Mathf.Cos(f.ph * 1.7f) * 14f;
                    if (dx > -120f && dx < 60f && flex.Carry <= 0f) { f.state = WaspState.Dive; f.dvx = (flex.X - f.x) * 1.4f; f.dvy = 260f; }
                }
                else if (f.state == WaspState.Dive) { f.x += f.dvx * Dt; f.y += f.dvy * Dt; if (f.y > map.groundY - 20f) f.state = WaspState.Rise; }
                else { f.y -= 180f * Dt; f.x += (f.hx - f.x) * 0.02f; if (f.y <= f.hy) { f.state = WaspState.Hover; f.hy = f.y; } }
                if (Mathf.Abs(f.x - flex.X) < 22f && f.y > hy0 - 6f && f.y < hy1)
                {
                    if (flex.VY > 0f && prevY - tuning.bodyHeight < f.y - 4f && flex.Y < f.y + 12f)
                    {
                        f.alive = false; flex.VY = -480f; flex.OnGround = false; moths += 3; Toast("WASP +3");
                        fx.Play("Pop", 0.85f, 0.06f); fx.Burst(W(f.x, f.y), new Color(1f, 0.8f, 0.2f), 12, 2.6f, 0.13f, 0.5f);
                        AddSnack(f.x, f.y);
                    }
                    else if (Hurt() && phase != Phase.Playing) return;
                }
            }
            foreach (var f in map.frogs)
            {
                if (!f.alive) continue;
                if (!f.air)
                {
                    f.cool -= Dt;
                    if (f.cool <= 0f && Mathf.Abs(flex.X - f.x) < 320f) { f.air = true; f.vy = -520f; f.vx = (flex.X < f.x ? -1f : 1f) * 90f; f.cool = 1.3f + Random.value * 0.6f; fx.Play("Croak", 0.5f, 0.15f, 0.2f); }
                }
                else
                {
                    f.vy += 1500f * Dt; f.x += f.vx * Dt; f.y += f.vy * Dt;
                    if (f.x < f.homeX - 80f || f.x > f.homeX + 80f) f.vx *= -1f;
                    if (f.y >= f.baseY) { f.y = f.baseY; f.air = false; f.vy = 0f; }
                }
                if (Mathf.Abs(f.x - flex.X) < 24f && hy1 > f.y - 28f && hy0 < f.y)
                {
                    if (flex.VY > 0f && prevY <= f.y - 16f)
                    {
                        f.alive = false; flex.VY = -500f; flex.OnGround = false; moths += 3; Toast("STOMP +3"); AddSnack(f.x, f.y);
                        fx.Play("Pop", 0.85f, 0.06f); fx.Burst(W(f.x, f.y - 10f), new Color(0.35f, 0.8f, 0.3f), 14, 2.6f, 0.13f, 0.5f);
                    }
                    else if (flex.Carry <= 0f && Hurt() && phase != Phase.Playing) return;
                }
            }
            foreach (var f in map.skimmers)
            {
                if (!f.alive) continue;
                f.ph += Dt * 9f;
                if (!f.go && flex.X > f.trig && flex.Carry <= 0f) { f.go = true; fx.Play("Whoosh", 0.35f, 0.1f); }
                if (f.go) f.x -= 175f * Dt;
                f.y = f.hy + Mathf.Sin(f.ph) * 3f;
                if (f.x < cam - 120f) { f.alive = false; continue; }
                if (Mathf.Abs(f.x - flex.X) < 22f && f.y > hy0 - 6f && f.y < hy1)
                {
                    if (flex.VY > 0f && prevY - tuning.bodyHeight < f.y - 4f && flex.Y < f.y + 12f)
                    {
                        f.alive = false; flex.VY = -480f; moths += 3; Toast("BUG +3"); AddSnack(f.x, f.y);
                        fx.Play("Pop", 0.8f, 0.06f); fx.Burst(W(f.x, f.y), new Color(1f, 0.55f, 0.2f), 12, 2.4f, 0.12f, 0.5f);
                    }
                    else if (flex.Carry <= 0f && Hurt() && phase != Phase.Playing) return;
                }
            }
            // Bog: falling between the pads splashes into the water.
            if (map.bog && !splashed && flex.Y > map.groundY + 40f) { splashed = true; fx.Play("Pop", 0.7f, 0f); fx.Burst(W(flex.X, map.groundY + 30f), new Color(0.55f, 0.8f, 0.75f), 22, 3f, 0.13f, 0.6f); }
            if (flex.OnGround) splashed = false;
            foreach (var t in map.acornTrees)
                if (!t.dropped && flex.X > t.x - 90f) { t.dropped = true; map.acorns.Add(new Acorn { x = t.x + 10f, y = map.groundY - 260f }); }
            foreach (var a in map.acorns)
            {
                if (a.gone) continue;
                a.vy += 900f * Dt; a.y += a.vy * Dt;
                if (a.y > map.groundY - 8f) a.gone = true;
                if (Mathf.Abs(a.x - flex.X) < 18f && a.y > hy0 && a.y < hy1 + 4f) { a.gone = true; if (Hurt() && phase != Phase.Playing) return; }
            }
        }

        void AddSnack(float x, float y)
        {
            var sn = new Snack { x = x, y = y - 26f, vy = -160f };
            sn.view = Prim(PrimitiveType.Sphere, transform, new Color(0.9f, 0.8f, 0.4f));
            sn.view.localScale = Vector3.one * 0.09f;
            snacks.Add(sn);
        }

        void Defeat(Beetle b, string msg)
        {
            b.alive = false;
            moths += 2;
            Toast(msg);
            fx.Play("Crack", 0.8f, 0.06f); fx.Burst(W(b.x, b.y - 12f), new Color(0.4f, 0.65f, 1f), 14, 2.6f, 0.13f, 0.5f);
            var sn = new Snack { x = b.x, y = b.y - 26f, vy = -160f };
            sn.view = Prim(PrimitiveType.Sphere, transform, new Color(0.9f, 0.8f, 0.4f));
            sn.view.localScale = Vector3.one * 0.09f;
            snacks.Add(sn);
        }

        void OnCrateBroken(Solid c)
        {
            fx.Play("Crack", 0.75f, 0.08f); fx.Burst(W(c.x + c.w / 2f, c.y + c.h / 2f), new Color(0.85f, 0.6f, 0.3f), 14, 2.4f, 0.12f, 0.5f);
            moths += 3;
            Toast("+3");
            if (crateViews.TryGetValue(c, out var v)) v.gameObject.SetActive(false);
        }

        void StepFire(bool pressed, bool held)
        {
            if (fireCooldown > 0f) { fireCooldown -= Dt; if (fireCooldown < 0f) fireCooldown = 0f; }
            if ((pressed || held) && fireCooldown <= 0f && flex.Carry <= 0f)
            {
                fireCooldown = tuning.fireRate;
                float ox = flex.X + flex.Face * 18f, oy = flex.Y - 36f;
                for (int i = 0; i < tuning.jetBolts; i++)
                {
                    var b = new Bolt { x = ox - i * 22f * flex.Face, y = oy + (i - 1) * 3f, vx = tuning.jetSpeed * flex.Face, life = tuning.jetLife };
                    b.view = Prim(PrimitiveType.Sphere, transform, new Color(0.6f, 0.9f, 1f));
                    b.view.localScale = new Vector3(0.12f, 0.06f, 0.06f);
                    bolts.Add(b);
                }
            }
            for (int i = bolts.Count - 1; i >= 0; i--)
            {
                var b = bolts[i];
                b.x += b.vx * Dt; b.life -= Dt;
                bool hit = false;
                foreach (var be in map.beetles)
                {
                    if (!be.alive) continue;
                    // Placeholder hit area; the real per-weapon targeting (flexTargets) comes later.
                    if (Mathf.Abs(b.x - be.x) < 22f && Mathf.Abs(b.y - (be.y - 14f)) < 28f) { Defeat(be, "SPLASH +2"); hit = true; break; }
                }
                if (!hit) hit = BoltHitsWisp(b.x, b.y);
                if (!hit) hit = BoltHitsOwlet(b.x, b.y);
                if (!hit) hit = BoltHitsFire(b.x, b.y);
                if (!hit) hit = BoltHitsDrake(b.x, b.y);
                if (hit || b.life <= 0f) { Destroy(b.view.gameObject); bolts.RemoveAt(i); }
            }
        }

        void StepMoths()
        {
            float hy0 = flex.Y - tuning.bodyHeight, hy1 = flex.Y;
            foreach (var mo in map.moths)
            {
                if (mo.got) continue;
                if (Mathf.Abs(mo.x - flex.X) < 24f && mo.y > hy0 - 12f && mo.y < hy1 + 8f)
                {
                    mo.got = true;
                    moths += mo.golden ? 3 : 1;
                    fx.Play(mo.golden ? "MothGold" : "Moth", 0.7f, 0.04f);
                    fx.Burst(W(mo.x, mo.y), mo.golden ? new Color(1f, 0.8f, 0.25f) : new Color(0.7f, 0.55f, 1f), mo.golden ? 12 : 6, 1.8f, 0.1f, 0.4f);
                    mothViews[mo].gameObject.SetActive(false);
                }
            }
        }

        // Nyx flies above Flex, swoops down to eat snacks from stomped enemies; 8 snacks = 1-UP.
        void StepNyx()
        {
            float t = Time.time;
            float tx = flex.X + 18f * flex.Face + Mathf.Sin(t * 1.3f) * 14f;
            float ty = (flex.Carry > 0f || flex.Lift > 0f) ? flex.Y - 62f : flex.Y - 140f + Mathf.Sin(t * 2f) * 10f;
            float lx = 0.12f, ly = 0.18f;
            foreach (var sn in snacks) { sn.t += Dt; sn.vy *= 0.9f; sn.y += sn.vy * Dt; }
            if (diving == null && snacks.Count > 0 && flex.Carry <= 0f && flex.Lift <= 0f) diving = snacks[0];
            if (diving != null)
            {
                tx = diving.x; ty = diving.y; lx = 0.22f; ly = 0.22f;
                if (Mathf.Abs(nyxX - tx) + Mathf.Abs(nyxY - ty) < 22f || diving.t > 2.6f)
                {
                    snacks.Remove(diving);
                    Destroy(diving.view.gameObject);
                    diving = null;
                    feed++;
                    Toast("CHOMP!");
                    fx.Play("Pop", 0.5f, 0.1f);
                    if (feed >= tuning.snacksPerOneUp) { feed = 0; lives++; Toast("Nyx made you a 1-UP! +1 Life"); }
                }
            }
            if (flex.Carry > 0f || flex.Ride > 0f) { tx = flex.X; ty = flex.Y - 62f; lx = ly = 0.3f; }
            nyxX += (tx - nyxX) * lx;
            nyxY += (ty - nyxY) * ly;
        }

        bool Hurt()
        {
            if (invincible > 0 || phase != Phase.Playing) return false;
#if UNITY_EDITOR
            AutoNote("hit");
#endif
            if (god) { invincible = tuning.invincibleFrames; return false; }
            lives--;
            fx.Play("Hurt", 0.85f, 0.02f); fx.Burst(W(flex.X, flex.Y - 30f), new Color(1f, 0.35f, 0.4f), 14, 2.4f, 0.12f, 0.45f);
            invincible = tuning.invincibleFrames;
            if (lives <= 0) { phase = Phase.GameOver; fx.Play("GameOver", 0.9f, 0f); fx.StopMusic(0.8f); }
            else if (map.checkpoints.Count > 0) BackToCheckpoint();
            return true;
        }

        void Toast(string msg) { toast = msg; toastT = 1.4f; }

        // ---------------------------------------------------------------- views

        void SyncViews()
        {
            float cx = cam + screenW / 2f, cy = H / 2f - camY;
            var center = ToWorld(cx, cy);
            mainCam.transform.SetPositionAndRotation(new Vector3(center.x, center.y, -CamDistance), Quaternion.identity);

            flexView.position = ToWorld(flex.X, flex.Y);
            flexView.rotation = Quaternion.Euler(0f, flex.Face > 0 ? 0f : 180f, 0f);
            bool visible = invincible == 0 || (invincible / 4) % 2 == 0;
            foreach (var r in flexRenderers) r.enabled = visible;
            AnimateFlex();

            nyxView.position = ToWorld(nyxX, nyxY, -0.2f);
            nyxView.rotation = Quaternion.Euler(0f, flex.Face > 0 ? 0f : 180f, 0f);
            float flap = Mathf.Sin(Time.time * 45f) * 35f;
            for (int i = 0; i < nyxWings.Count; i++) nyxWings[i].localRotation = Quaternion.Euler(i == 0 ? flap : -flap, 0f, 0f);

            foreach (var kv in beetleViews)
            {
                kv.Value.gameObject.SetActive(kv.Key.alive);
                if (kv.Key.alive)
                {
                    kv.Value.position = ToWorld(kv.Key.x, kv.Key.y - (mossy != null ? 0f : 12f));
                    kv.Value.rotation = kv.Key.crab ? Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 16f) * 4f) : Quaternion.Euler(0f, kv.Key.vx > 0f ? 180f : 0f, 0f);
                }
            }
            foreach (var kv in waspViews)
            {
                kv.Value.gameObject.SetActive(kv.Key.alive);
                if (kv.Key.alive) { kv.Value.position = ToWorld(kv.Key.x, kv.Key.y, -0.1f); kv.Value.rotation = Quaternion.Euler(0f, 0f, kv.Key.state == WaspState.Dive ? -35f : Mathf.Sin(Time.time * 8f) * 8f); }
            }
            foreach (var a in map.acorns)
            {
                if (!acornViews.TryGetValue(a, out var av))
                {
                    av = Place("Acorn", levelRoot, a.x, a.y, 0.24f, -0.1f);
                    if (av == null) { av = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.55f, 0.35f, 0.15f)); av.localScale = new Vector3(0.16f, 0.2f, 0.16f); }
                    acornViews[a] = av;
                }
                av.gameObject.SetActive(!a.gone);
                if (!a.gone) av.position = ToWorld(a.x, a.y, -0.1f);
            }
            SyncPuzzleViews();
            SyncCaveViews();
            SyncEnchViews();
            SyncCinderViews();
            SyncDunesViews();
            SyncObsidianViews();
            SyncMinesViews();
            SyncMagmaViews();
            SyncDrakeViews();
            SyncBogViews();
            foreach (var kv in perchViews)
            {
                kv.Value.gameObject.SetActive(!kv.Key.got);
                kv.Value.position = ToWorld(kv.Key.x, kv.Key.y + Mathf.Sin(Time.time * 3f) * 4f, -0.1f);
            }
            foreach (var kv in spiderViews)
            {
                kv.Value.gameObject.SetActive(!kv.Key.got);
                kv.Value.position = ToWorld(kv.Key.x, kv.Key.y + Mathf.Sin(Time.time * 2f) * 6f, -0.1f);
            }
            foreach (var kv in anchorGlows)
            {
                kv.Value.enabled = flex.Silk > 0f;
                kv.Value.transform.localScale = Vector3.one * (2.0f + 0.4f * Mathf.Sin(Time.time * 6f));
            }
            if (silkLine != null)
            {
                var sw = flex.SwingOn;
                silkLine.enabled = sw != null;
                if (sw != null)
                {
                    silkLine.SetPosition(0, ToWorld(sw.a.x, sw.a.y, -0.15f));
                    silkLine.SetPosition(1, ToWorld(flex.X + 6f * flex.Face, flex.Y - 46f, -0.15f));
                }
            }
            foreach (var kv in moverViews)
                kv.Value.position = mossy != null ? ToWorld(kv.Key.x + kv.Key.w / 2f, kv.Key.y, 0f) : ToWorld(kv.Key.x + kv.Key.w / 2f, kv.Key.y + 6f);
            foreach (var f in map.frogs)
            {
                if (!frogViews.TryGetValue(f, out var fv))
                {
                    fv = Place("Frog", levelRoot, f.x, f.y, 0.55f, -0.1f);
                    if (fv == null) { fv = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.25f, 0.65f, 0.25f)); fv.localScale = new Vector3(0.32f, 0.24f, 0.28f); }
                    frogViews[f] = fv;
                }
                fv.gameObject.SetActive(f.alive);
                if (!f.alive) continue;
                fv.position = ToWorld(f.x, f.y, -0.1f);
                fv.rotation = Quaternion.Euler(0f, flex.X < f.x ? 0f : 180f, f.air ? (f.vy < 0f ? -15f : 10f) : 0f);
                float crouch = f.air ? 1f : 1f - Mathf.Clamp(0.25f - f.cool, 0f, 0.25f) * 1.2f;   // squats just before a hop
                fv.localScale = new Vector3(0.55f, 0.55f * crouch, 0.55f);
            }
            foreach (var c in map.coconuts)
            {
                if (!cocoViews.TryGetValue(c, out var cv))
                {
                    cv = Place("Coconut", levelRoot, c.x, c.y, 0.2f, -0.1f);
                    if (cv == null) { cv = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.45f, 0.28f, 0.12f)); cv.localScale = Vector3.one * 0.18f; }
                    cocoViews[c] = cv;
                }
                cv.gameObject.SetActive(c.alive);
                if (c.alive) { cv.position = ToWorld(c.x, c.y, -0.1f); cv.rotation = Quaternion.Euler(0f, 0f, -c.rot * Mathf.Rad2Deg); }
            }
            foreach (var w in map.waves)
            {
                if (!waveViews.TryGetValue(w, out var wv))
                {
                    wv = Stretch("WaveCrest", levelRoot, w.x - 45f, w.y - 60f, 90f, 64f, 1.6f, -0.2f);
                    if (wv == null) wv = Box(levelRoot, w.x - 40f, w.y - 46f, 80f, 46f, 1.2f, new Color(0.2f, 0.45f, 0.75f));
                    waveViews[w] = wv;
                }
                wv.gameObject.SetActive(w.state == 1);
                if (w.state == 1) wv.position = ToWorld(w.wx, w.y + 4f, -0.2f);
            }
            foreach (var f in map.skimmers)
            {
                if (!skimViews.TryGetValue(f, out var sv))
                {
                    sv = Place("Skimmer", levelRoot, f.x, f.y, 0.45f, -0.1f);
                    if (sv == null) { sv = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.85f, 0.45f, 0.15f)); sv.localScale = new Vector3(0.3f, 0.12f, 0.12f); }
                    skimViews[f] = sv;
                }
                sv.gameObject.SetActive(f.alive);
                if (f.alive) sv.position = ToWorld(f.x, f.y, -0.1f);
            }
            SyncOwlets();
            foreach (var b in bolts) b.view.position = ToWorld(b.x, b.y, -0.1f);
            foreach (var s in snacks) s.view.position = ToWorld(s.x, s.y, -0.1f);
        }

        // ---------------------------------------------------------------- HUD

        Vector2 FireCenterScreen => new Vector2(Screen.width - 70f * UiScale, 214f * UiScale);
        bool OnFireButton(Vector2 p) => Vector2.Distance(p, FireCenterScreen) < 44f * UiScale;

        GUIStyle label, big, center, box;

        void OnGUI()
        {
            float s = UiScale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
                label.normal.textColor = new Color(0.9f, 0.9f, 1f);
                big = new GUIStyle(label) { fontSize = 30, alignment = TextAnchor.MiddleCenter, richText = true };
                center = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
                box = new GUIStyle(GUI.skin.box) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                box.normal.textColor = Color.white;
            }
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s;

            string name = level != null ? level.displayName : DefaultName;
            int secs = Mathf.Max(0, Mathf.CeilToInt(timeLeft));
            GUI.Label(new Rect(16, 40, 320, 24), name.ToUpperInvariant(), label);
            GUI.Label(new Rect(16, 62, 360, 24), $"{secs / 60}:{secs % 60:00}   Lives {lives}   Moths {moths}   Nyx {feed}/{tuning.snacksPerOneUp}", label);
            GUI.Label(new Rect(16, 84, 360, 24), $"Saved moths {GameState.Data.wallet.moths}", label);
#if UNITY_EDITOR
            AutoGUI(w);
#endif
            DunesGUI(w);
            ObsidianGUI(w);
            MinesGUI(w);
            MagmaGUI(w);
            DrakeGUI(w);

            if (HubSession.FromHub) { if (GUI.Button(new Rect(w - 120, 40, 104, 30), "◀ " + HubSession.HomeName)) HubSession.ReturnToHub(); }
            else if (GUI.Button(new Rect(w - 120, 40, 104, 30), "3D TEST ▶")) SceneManager.LoadScene(OtherTestScene);

            // Joystick on the left (it comes to the thumb), FIRE and jump on the right. Same look as the flying levels.
            var home = new Vector2(84f, H - 150f);
            if (input.StickActive)
            {
                var o = new Vector2(input.StickOrigin.x / s, (Screen.height - input.StickOrigin.y) / s);
                TouchHud.Stick(o, new Vector2(input.StickKnob.x / s, (Screen.height - input.StickKnob.y) / s), tuning.stickRadius, true);
            }
            else TouchHud.Stick(home, home, tuning.stickRadius, false);
            if (timeLeft > map.TimeLimit(tuning.levelTime) - 12f) GUI.Label(new Rect(w * 0.5f, H - 128, w * 0.48f, 56), "tap = hop\nhold = jump high", center);
            TouchHud.Button(w - 70f, H - 214f, 32f, "FIRE", input.FireHeld);

            if (flex.Ride > 0f) GUI.Label(new Rect(0, 136, w, 26), $"NYX {Mathf.CeilToInt(flex.Ride)}s · HOLD JUMP TO FLY", center);
            if (flex.Silk > 0f) GUI.Label(new Rect(0, 158, w, 26), $"SILK {Mathf.CeilToInt(flex.Silk)}s", center);
            if (toastT > 0f) GUI.Label(new Rect(0, 110, w, 30), toast, center);
            BogGUI(w);
            if (phase == Phase.Goal) GUI.Label(new Rect(0, H * 0.4f, w, 80), "GOAL!\n<size=16>tap jump to play again</size>", big);
            if (phase == Phase.GameOver) GUI.Label(new Rect(0, H * 0.4f, w, 80), "GAME OVER\n<size=16>tap jump to try again</size>", big);
        }
    }
}
