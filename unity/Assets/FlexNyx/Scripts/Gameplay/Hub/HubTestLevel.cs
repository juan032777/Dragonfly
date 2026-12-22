using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Hub
{
    /// <summary>
    /// Hub steps 1-7: a gray-box Earth island to fly around freely (joystick flight, follow camera, edge wind),
    /// land on flat ground and walk around as Flex, then take off again. One landmark per Earth level
    /// that opens its level; landmarks unlock in play order, a path of glowing moths leads to the next one,
    /// and the boss gate opens once every level is cleared. Moths to collect (placed + daily), a shop hut
    /// Flex walks into, and a lives spot by the start pad. Ring races, a challenge board, and the secret
    /// world's 3 hidden keys that open a portal. Built in code; Blender-made Earth props (Art/Environments/Earth)
    /// dress the landmarks and scatter trees, rocks and flowers when they are imported, gray boxes otherwise.
    /// </summary>
    public class HubTestLevel : MonoBehaviour
    {
        [Tooltip("World whose levels become landmarks (Earth by default).")]
        public WorldData world;
        [Tooltip("Exported Skins.json, for the shop hut's prices.")]
        public TextAsset skinsJson;
        [Tooltip("The secret world hidden in this hub (Secret Grove for Earth).")]
        public WorldData secretWorld;
        [System.NonSerialized] public HubTuning tuning = new HubTuning();

        const string NextScene = "Test_Flying";
        const float MapHalf = 350f;
        const int GridCells = 160;

        class Landmark
        {
            public string title; public Vector3 pos; public LevelData level; public PlayType type;
            public Transform root;
            public bool open, cleared, bonus;
            public string lockedBy;   // name of the level to clear first
        }
        enum Mode { Fly, Landing, Walk, Mounting }

        Mode mode = Mode.Fly;
        float modeT;
        Vector3 transFrom, transTo;
        HubWalk walk;
        CharacterRig rider, flexRig;
        Transform flexView;
        float walkCamYaw;
        Landmark enterable;
        float enterableSince;
        readonly List<Transform> lights = new List<Transform>();
        Material lightMaterial;
        string WorldId => world != null ? world.id : "earth";
        HubMoths moths;
        HubShop shop;
        Vector3 shopDoor, livesSpot;
        bool nearShop, nearLives, nearBoard;
        HubRaces races;
        HubChallenges challenges;
        HubSecrets secrets;
        HubArt art;
        Vector3 boardSpot;
        string sense;
        float mothFlash;   // time the card was last in reach; it stays up a moment after you pass
        string toast;
        float toastT;
        HubFlight sim;
        HubInput input;
        Camera cam;
        Transform nyxView;
        CharacterRig nyxRig;
        Vector3 camPos;
        float camYawOffset;
        readonly List<Landmark> landmarks = new List<Landmark>();
        Shader lit;

        float UiScale => Screen.height / tuning.referenceScreenHeight;

        // ---------------------------------------------------------------- island shape

        /// <summary>Height of the island at (x, z) in metres. Below 0 is sea.</summary>
        public static float Height(float x, float z)
        {
            float r = Mathf.Sqrt(x * x + z * z);
            float p = 1f - (r / 270f) * (r / 270f);
            float h = 26f * p - 4f;
            h += 45f * Mathf.Exp(-(r / 60f) * (r / 60f));                       // central peak: boss gate
            float hills = 6f * Mathf.Sin(x * 0.031f) * Mathf.Cos(z * 0.027f) + 3f * Mathf.Sin(x * 0.07f + 1.3f) * Mathf.Sin(z * 0.063f);
            h += hills * Mathf.Clamp01(p * 1.5f);
            return h;
        }

        // ---------------------------------------------------------------- setup

        void Awake()
        {
            Application.targetFrameRate = 60;
            // A new game starts with the Prologue, then comes back here.
            if (StoryFlow.ShouldPlay("intro")) { StoryFlow.Play("intro", HubSession.HubScene); enabled = false; return; }
            lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");

            sim = new HubFlight(tuning) { GroundHeight = Height };
            walk = new HubWalk(tuning) { GroundHeight = Height, Pillars = sim.Pillars };
            input = new HubInput { tuning = tuning, UiScale = () => UiScale, IsOnBoostButton = OnBoostButton, IsOnActionButton = OnActionButton, IsOnButton = OnGuiButton };

            art = new HubArt(PropSet.Load(WorldId));
            SetUpCameraAndSky();
            BuildTerrain();
            BuildWater();
            BuildStartPad();
            BuildLandmarks();
            BuildNyx();

            float startZ = -205f;
            sim.Reset(new Vector3(0f, Mathf.Max(Height(0f, startZ), 0f) + 10f, startZ), 0f);
            ApplyProgress();
            shop = new HubShop(skinsJson);
            moths = new HubMoths(WorldId, Height);
            moths.Build(transform, MothMaterial(), tuning.islandRadius);
            moths.Collected += daily => mothFlash = 0.6f;
            races = new HubRaces(WorldId, Height);
            races.Build(transform, Glow(new Color(1f, 0.8f, 0.2f), 1.8f), Mat(new Color(0.55f, 0.5f, 0.42f), 0.2f));
            races.Message += Toast;
            challenges = new HubChallenges(WorldId);
            challenges.Message += Toast;
            moths.Collected += daily => challenges.MothCollected();
            secrets = new HubSecrets(secretWorld);
            secrets.Build(transform, LandmarkPos, Height, Glow(new Color(1f, 0.75f, 0.15f), 1.4f));
            secrets.Message += Toast;
            secrets.Opened += BuildPortal;
            if (secrets.Unlocked) BuildPortal();
            ScatterNature();
            if (HubSession.HasReturn) RestoreReturn();
            else RestoreSavedSpot();
            camPos = sim.Position - sim.Forward * tuning.camBack + Vector3.up * tuning.camUp;
            if (mode == Mode.Walk)
                camPos = walk.Position - Quaternion.Euler(0f, walkCamYaw, 0f) * Vector3.forward * tuning.walkCamBack + Vector3.up * tuning.walkCamUp;
        }

        Material Mat(Color c, float smooth = 0.15f)
        {
            var m = new Material(lit) { color = c };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            return m;
        }

        void SetUpCameraAndSky()
        {
            cam = Camera.main;
            if (cam == null) cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            var sky = new Color(0.55f, 0.75f, 0.95f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = sky;
            cam.fieldOfView = 62f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 900f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = sky;
            RenderSettings.fogStartDistance = 160f;
            RenderSettings.fogEndDistance = 520f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.55f, 0.6f);

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.shadows = LightShadows.None;
            sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            sun.transform.SetParent(transform, false);
        }

        void BuildTerrain()
        {
            int n = GridCells + 1;
            var verts = new Vector3[n * n];
            var uvs = new Vector2[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    float x = -MapHalf + 2f * MapHalf * i / GridCells, z = -MapHalf + 2f * MapHalf * j / GridCells;
                    verts[j * n + i] = new Vector3(x, Height(x, z), z);
                    uvs[j * n + i] = new Vector2((float)i / GridCells, (float)j / GridCells);
                }
            var tris = new int[GridCells * GridCells * 6];
            int t = 0;
            for (int j = 0; j < GridCells; j++)
                for (int i = 0; i < GridCells; i++)
                {
                    int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                    tris[t++] = a; tris[t++] = c; tris[t++] = b;
                    tris[t++] = b; tris[t++] = c; tris[t++] = d;
                }
            var mesh = new Mesh { name = "HubTerrain", vertices = verts, uv = uvs, triangles = tris };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            // Colour by height: sand at the shore, grass, rock high up.
            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true) { wrapMode = TextureWrapMode.Clamp, name = "HubTerrainColour" };
            var px = new Color[size * size];
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float x = -MapHalf + 2f * MapHalf * (i + 0.5f) / size, z = -MapHalf + 2f * MapHalf * (j + 0.5f) / size;
                    float h = Height(x, z);
                    float slope = Mathf.Abs(Height(x + 2f, z) - Height(x - 2f, z)) + Mathf.Abs(Height(x, z + 2f) - Height(x, z - 2f));
                    float noise = Mathf.PerlinNoise(x * 0.05f, z * 0.05f);
                    float patches = Mathf.PerlinNoise(x * 0.013f + 7.3f, z * 0.013f + 2.1f);
                    float fine = Mathf.PerlinNoise(x * 0.31f, z * 0.31f) * 0.06f - 0.03f;
                    Color grassA = new Color(0.31f, 0.6f, 0.2f), grassB = new Color(0.46f, 0.75f, 0.26f), grassDark = new Color(0.24f, 0.5f, 0.17f);
                    Color rockA = new Color(0.55f, 0.54f, 0.49f), rockB = new Color(0.66f, 0.64f, 0.57f), moss = new Color(0.36f, 0.56f, 0.23f);
                    Color c;
                    if (h < -0.5f) c = new Color(0.48f, 0.55f, 0.4f);                                 // sea floor
                    else if (h < 1.4f) c = Color.Lerp(new Color(0.93f, 0.86f, 0.62f), new Color(0.85f, 0.78f, 0.55f), noise);   // beach
                    else if (slope > 6f || h > 52f)
                        c = Color.Lerp(Color.Lerp(rockA, rockB, noise), moss, Mathf.Clamp01(patches * 1.2f - 0.35f));      // cliffs and peak
                    else
                    {
                        c = Color.Lerp(grassA, grassB, noise);
                        c = Color.Lerp(c, grassDark, Mathf.Clamp01((patches - 0.55f) * 3f));                             // darker meadow patches
                        c = Color.Lerp(c, Color.Lerp(rockA, moss, 0.5f), Mathf.Clamp01((slope - 4f) / 2f));              // edge toward cliffs
                    }
                    c += new Color(fine, fine, fine * 0.5f);
                    px[j * size + i] = c;
                }
            tex.SetPixels(px);
            tex.Apply(true);

            var go = new GameObject("Island (gray box)");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var m = Mat(Color.white, 0.05f);
            m.mainTexture = tex;
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
        }

        void BuildWater()
        {
            var w = GameObject.CreatePrimitive(PrimitiveType.Plane);
            Destroy(w.GetComponent<Collider>());
            w.name = "Sea";
            w.transform.SetParent(transform, false);
            w.transform.localScale = new Vector3(120f, 1f, 120f); // 1200 m
            w.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.16f, 0.5f, 0.64f), 0.88f);
        }

        Transform Box(string name, Vector3 pos, Vector3 size, Color c, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent != null ? parent : transform, false);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = Mat(c);
            return go.transform;
        }

        Transform Cylinder(string name, Vector3 basePos, float radius, float height, Color c, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = basePos + Vector3.up * height / 2f;
            go.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            go.GetComponent<Renderer>().sharedMaterial = Mat(c);
            return go.transform;
        }

        void BuildStartPad()
        {
            float z = -205f, y = Mathf.Max(Height(0f, z), 0f);
            var root = new GameObject("Start pad").transform;
            root.SetParent(transform, false);
            Cylinder("Pad", new Vector3(0f, y - 1f, z), 9f, 1.4f, new Color(0.85f, 0.78f, 0.6f), root);
            // Shop hut beside the pad, door facing the pad.
            Vector3 hut = new Vector3(16f, Mathf.Max(Height(16f, z + 4f), 0f), z + 4f);
            Box("Shop hut", hut + Vector3.up * 2.6f, new Vector3(7f, 5.2f, 7f), new Color(0.75f, 0.45f, 0.25f), root);
            var roof = Box("Shop roof", hut + Vector3.up * 5.9f, new Vector3(8.4f, 1.2f, 8.4f), new Color(0.55f, 0.2f, 0.15f), root);
            roof.rotation = Quaternion.Euler(0f, 45f, 0f);
            Box("Shop door", hut + new Vector3(-3.55f, 1.6f, 0f), new Vector3(0.2f, 3.2f, 2.2f), new Color(0.1f, 0.07f, 0.05f), root);
            Box("Shop sign", hut + new Vector3(-3.7f, 4.1f, 0f), new Vector3(0.2f, 0.9f, 3.2f), new Color(1f, 0.85f, 0.3f), root);
            shopDoor = hut + new Vector3(-5f, 0f, 0f);
            sim.Pillars.Add(new HubFlight.Pillar { xz = new Vector2(hut.x, hut.z), radius = 4.6f, top = hut.y + 6.5f });
            // Lives spot: a big flower on the other side of the pad.
            livesSpot = new Vector3(-15f, Mathf.Max(Height(-15f, z + 2f), 0f), z + 2f);
            Cylinder("Lives flower stem", livesSpot, 0.35f, 2.4f, new Color(0.25f, 0.6f, 0.25f), root);
            Cylinder("Lives flower", livesSpot + Vector3.up * 2.4f, 2.4f, 0.4f, new Color(1f, 0.45f, 0.6f), root);
            // Challenge board on the north side of the pad.
            boardSpot = new Vector3(-6f, Mathf.Max(Height(-6f, z + 13f), 0f), z + 13f);
            Cylinder("Board post", boardSpot + Vector3.right * -1.4f, 0.15f, 2.6f, new Color(0.45f, 0.3f, 0.2f), root);
            Cylinder("Board post", boardSpot + Vector3.right * 1.4f, 0.15f, 2.6f, new Color(0.45f, 0.3f, 0.2f), root);
            Box("Challenge board", boardSpot + Vector3.up * 2.3f, new Vector3(3.6f, 1.6f, 0.2f), new Color(0.95f, 0.9f, 0.75f), root);
            landmarks.Add(new Landmark { title = "Start pad · shop hut, lives flower, challenge board", pos = new Vector3(0f, y, z) });
            if (art.Ready)
            {
                foreach (var rend in root.GetComponentsInChildren<Renderer>()) rend.enabled = false;
                art.Spawn("StartPad", root, new Vector3(0f, y, z), Quaternion.identity);
                art.Spawn("ShopHut", root, hut, Quaternion.identity);
                art.Spawn("LivesFlower", root, livesSpot, Quaternion.identity);
                art.Spawn("Board", root, boardSpot, Quaternion.Euler(0f, 180f, 0f));
            }
        }

        void BuildLandmarks()
        {
            var root = new GameObject("Landmarks").transform;
            root.SetParent(transform, false);
            var levels = world != null ? world.levels : null;
            int count = levels != null && levels.Count > 0 ? levels.Count : 13;
            int normal = 0;
            for (int i = 0; i < count; i++)
                if (!(levels != null && (levels[i].playType == PlayType.Boss || levels[i].isBonus))) normal++;

            // Normal levels spiral inward toward the peak in play order; the boss gate sits on top.
            int k = 0;
            for (int i = 0; i < count; i++)
            {
                LevelData lv = levels != null && i < levels.Count ? levels[i] : null;
                if (lv != null && lv.isBonus) continue;   // BuildBonusRaces
                PlayType type = lv != null ? lv.playType : (i == count - 1 ? PlayType.Boss : (PlayType)(i % 3));
                string name = lv != null ? lv.displayName : "Level " + (i + 1);
                if (type == PlayType.Boss)
                {
                    float peak = Height(0f, 0f);
                    var gate = new GameObject("Boss gate: " + name).transform;
                    gate.SetParent(root, false);
                    Cylinder("Tower", new Vector3(0f, peak - 2f, 0f), 6f, 26f, new Color(0.32f, 0.28f, 0.36f), gate);
                    Box("Gate glow", new Vector3(0f, peak + 25f, 0f), new Vector3(8f, 2f, 8f), new Color(1f, 0.75f, 0.3f), gate);
                    sim.Pillars.Add(new HubFlight.Pillar { xz = Vector2.zero, radius = 6f, top = peak + 25f });
                    Dress(gate, "BossTower", new Vector3(0f, peak, 0f), Quaternion.identity);
                    landmarks.Add(new Landmark { title = $"Boss gate · {name}", pos = new Vector3(0f, peak, 0f), level = lv, type = type, root = gate });
                    continue;
                }
                float f = normal > 1 ? (float)k / (normal - 1) : 0f;
                float ang = (200f + f * 560f) * Mathf.Deg2Rad;          // a spiral that circles the island ~1.5 times
                float rad = Mathf.Lerp(215f, 95f, f);
                float x = Mathf.Sin(ang) * rad, z = Mathf.Cos(ang) * rad;
                float y = Mathf.Max(Height(x, z), 0f);
                float faceYaw = Mathf.Atan2(-x, -z) * Mathf.Rad2Deg + 90f;  // side-on to the centre, so you can fly through
                var at = new Vector3(x, y, z);
                var lm = new GameObject($"{k + 1:00} {name}").transform;
                lm.SetParent(root, false);
                lm.position = at;
                lm.rotation = Quaternion.Euler(0f, faceYaw, 0f);
                string kind;
                switch (type)
                {
                    case PlayType.OnFoot:
                        kind = "On foot";
                        Box("Door", at + Vector3.up * 3.5f, new Vector3(7f, 9f, 4f), new Color(0.55f, 0.42f, 0.3f), lm).localRotation = Quaternion.identity;
                        Box("Doorway", at + lm.forward * 2.05f + Vector3.up * 2.5f, new Vector3(3f, 5f, 0.2f), new Color(0.08f, 0.06f, 0.05f), lm).localRotation = Quaternion.identity;
                        sim.Pillars.Add(new HubFlight.Pillar { xz = new Vector2(x, z), radius = 4f, top = y + 8f });
                        break;
                    case PlayType.Flight3D:
                        kind = "3D flight";
                        Cylinder("Stilt", at - Vector3.up, 0.7f, 6f, new Color(0.45f, 0.35f, 0.25f), lm);
                        for (int s = 0; s < 16; s++)
                        {
                            float a = s / 16f * Mathf.PI * 2f;
                            var seg = Box("Ring", Vector3.zero, new Vector3(1.4f, 2.6f, 1.2f), new Color(1f, 0.8f, 0.25f), lm);
                            seg.localPosition = new Vector3(Mathf.Cos(a) * 6f, 11f + Mathf.Sin(a) * 6f, 0f);
                            seg.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                        }
                        break;
                    default:
                        kind = "Side-scroll";
                        foreach (float side in new[] { -6f, 6f })
                        {
                            var post = Box("Arch post", Vector3.zero, new Vector3(2.2f, 13f, 2.2f), new Color(0.7f, 0.66f, 0.56f), lm);
                            post.localPosition = new Vector3(side, 5.5f, 0f);
                            var w = post.position;
                            sim.Pillars.Add(new HubFlight.Pillar { xz = new Vector2(w.x, w.z), radius = 1.6f, top = y + 12f });
                        }
                        var top = Box("Arch top", Vector3.zero, new Vector3(15f, 2.2f, 2.6f), new Color(0.7f, 0.66f, 0.56f), lm);
                        top.localPosition = new Vector3(0f, 12.5f, 0f);
                        break;
                }
                Dress(lm, type == PlayType.OnFoot ? "StumpDoor" : type == PlayType.Flight3D ? "RingGate" : "StoneArch", at, lm.rotation);
                landmarks.Add(new Landmark { title = $"Level {k + 1} · {name} ({kind})", pos = at, level = lv, type = type, root = lm });
                k++;
            }
            if (levels != null) BuildBonusRaces(levels, root);
        }

        /// <summary>
        /// Optional levels (LevelData.isBonus): a race gate with a chequered banner on the coast east of the start pad. They
        /// open once the world's first 3D level is cleared, and nothing waits for them.
        /// </summary>
        void BuildBonusRaces(List<LevelData> levels, Transform root)
        {
            int n = 0;
            foreach (var lv in levels)
            {
                if (lv == null || !lv.isBonus) continue;
                float ang = (155f - 24f * n++) * Mathf.Deg2Rad, x = Mathf.Sin(ang) * 203f, z = Mathf.Cos(ang) * 203f;
                var at = new Vector3(x, Mathf.Max(Height(x, z), 0f), z);
                var lm = new GameObject("Bonus race: " + lv.displayName).transform;
                lm.SetParent(root, false);
                lm.SetPositionAndRotation(at, Quaternion.Euler(0f, Mathf.Atan2(-x, -z) * Mathf.Rad2Deg + 90f, 0f));
                for (int s = 0; s < 16; s++)
                {
                    float a = s / 16f * Mathf.PI * 2f;
                    var seg = Box("Ring", Vector3.zero, new Vector3(1.4f, 2.6f, 1.2f), new Color(1f, 0.8f, 0.25f), lm);
                    seg.localPosition = new Vector3(Mathf.Cos(a) * 6f, 11f + Mathf.Sin(a) * 6f, 0f);
                    seg.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                }
                Dress(lm, "RingGate", at, lm.rotation);
                // The chequered banner between two poles, so it reads as a race and not as the next level.
                foreach (float side in new[] { -8.5f, 8.5f })
                {
                    var pole = Box("Pole", Vector3.zero, new Vector3(0.5f, 21f, 0.5f), new Color(0.9f, 0.88f, 0.82f), lm);
                    pole.localPosition = new Vector3(side, 10f, 0f);
                    sim.Pillars.Add(new HubFlight.Pillar { xz = new Vector2(pole.position.x, pole.position.z), radius = 0.6f, top = at.y + 20f });
                }
                for (int c = 0; c < 14; c++)
                    for (int r = 0; r < 2; r++)
                        Box("Banner", Vector3.zero, new Vector3(1.22f, 1.22f, 0.25f), (c + r) % 2 == 0 ? new Color(0.96f, 0.96f, 0.96f) : new Color(0.07f, 0.07f, 0.09f), lm)
                            .localPosition = new Vector3(-7.9f + c * 1.215f, 18.4f + r * 1.22f, 0f);
                landmarks.Add(new Landmark { title = $"Bonus race · {lv.displayName}", pos = at, level = lv, type = lv.playType, root = lm, bonus = true });
            }
        }

        void BuildNyx()
        {
            nyxView = new GameObject("Nyx").transform;
            nyxView.SetParent(transform, false);
            nyxRig = CharacterRig.SpawnNyx(nyxView, tuning.nyxLength, Vector3.forward);
            flexView = new GameObject("Flex (on foot)").transform;
            flexView.SetParent(transform, false);
            if (nyxRig != null)
            {
                rider = CharacterRig.SeatRider(nyxRig);
                nyxRig.Play("Glide", 0f);
                flexRig = CharacterRig.SpawnFlex(flexView, tuning.flexHeight, Vector3.forward);
                flexView.gameObject.SetActive(false);
                return;
            }
            var fb = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Destroy(fb.GetComponent<Collider>());
            fb.transform.SetParent(flexView, false);
            fb.transform.localPosition = Vector3.up * tuning.flexHeight / 2f;
            fb.transform.localScale = new Vector3(0.6f, tuning.flexHeight / 2f, 0.6f);
            fb.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.18f, 0.45f, 0.25f));
            flexView.gameObject.SetActive(false);
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(nyxView, false);
            body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            body.transform.localScale = new Vector3(0.6f, 1.6f, 0.6f);
            body.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.55f, 0.25f, 0.85f));
        }

        // ---------------------------------------------------------------- loop

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            input.Poll(dt);
            art.Draw(cam);
            if (shop.Open) { var kb0 = UnityEngine.InputSystem.Keyboard.current; if (kb0 != null && kb0.escapeKey.wasPressedThisFrame) shop.Open = false; return; }
            switch (mode)
            {
                case Mode.Fly: UpdateFly(dt); break;
                case Mode.Landing: UpdateLanding(dt); break;
                case Mode.Walk: UpdateWalk(dt); break;
                case Mode.Mounting: UpdateMounting(dt); break;
            }
            var found = FindEnterable();
            if (found != null) { enterable = found; enterableSince = Time.time; }
            else if (enterable != null && (Time.time - enterableSince > 3f || (mode != Mode.Fly && mode != Mode.Walk))) enterable = null;
            if (enterable != null && enterable.level != null && enterable.open && PlayPressed()) EnterLevel(enterable);
            AnimateLights();
            if (mode == Mode.Walk) moths.Check(walk.Position + Vector3.up * 0.8f, HubMoths.WalkReach, Time.time);
            else if (mode == Mode.Fly) moths.Check(sim.Position, HubMoths.FlyReach, Time.time);
            if (mothFlash > 0f) mothFlash -= dt;
            nearShop = mode == Mode.Walk && FlatDistance(walk.Position, shopDoor) < 3.5f;
            nearLives = mode == Mode.Walk && FlatDistance(walk.Position, livesSpot) < 4f;
            if (nearShop && PlayPressed()) shop.Open = true;
            nearBoard = mode == Mode.Walk && FlatDistance(walk.Position, boardSpot) < 3.5f;
            if (mode == Mode.Fly)
            {
                races.Step(sim.Position, dt);
                for (int i = 0; i < landmarks.Count; i++)
                {
                    var l = landmarks[i];
                    if (l.level != null && l.type != PlayType.Boss && FlatDistance(sim.Position, l.pos) < 12f) challenges.LandmarkVisited(i);
                }
            }
            challenges.Step(dt);
            Vector3 me = mode == Mode.Walk ? walk.Position + Vector3.up * 0.8f : sim.Position;
            secrets.Step(me, mode == Mode.Walk, Time.time);
            sense = secrets.Sense(me);
            if (toastT > 0f) toastT -= dt;
#if UNITY_EDITOR
            DebugJump();
#endif
        }

#if UNITY_EDITOR
        int debugIndex = -1, debugRace;
        /// <summary>Testing shortcuts (Unity editor only): T flies you to the next landmark,
        /// K marks the next unplayed level as cleared, O opens the shop, M flies to the nearest moth,
        /// R lines up on the next race ring, J goes to the nearest hidden key.</summary>
        void DebugJump()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb == null) return;
            if (kb.oKey.wasPressedThisFrame) { shop.Open = true; return; }   // O: open the shop from anywhere
            if (kb.rKey.wasPressedThisFrame && mode == Mode.Fly)                // R: line up on the next race ring
            {
                var race = races.Active ?? races.Races[(debugRace++) % races.Races.Count];
                int i = races.Active != null ? races.NextRing : 0;
                Vector3 ring = race.rings[i], from = i > 0 ? race.rings[i - 1] : ring - (race.rings[1] - ring).normalized * 10f;
                Vector3 d = (ring - from); d.y = 0f; d.Normalize();
                sim.Reset(ring - d * 6f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                return;
            }
            if (kb.jKey.wasPressedThisFrame)                                     // J: go to the nearest hidden key
            {
                Vector3 me = mode == Mode.Walk ? walk.Position : sim.Position;
                var k = secrets.Nearest(me);
                if (!k.HasValue) return;
                if (mode == Mode.Walk) walk.Position = k.Value.pos - Vector3.up * 0.8f;
                else sim.Position = k.Value.pos - sim.Forward * 1.5f;
                return;
            }
            if (kb.mKey.wasPressedThisFrame && mode == Mode.Fly)                // M: fly to the nearest moth
            {
                var m = moths.Nearest(sim.Position);
                if (m.HasValue) sim.Position = m.Value - sim.Forward * 1f;
                return;
            }
            if (kb.kKey.wasPressedThisFrame)
            {
                // K: mark the next unplayed level as cleared and reload (tests unlocking without playing).
                foreach (var lm in landmarks)
                    if (lm.level != null && lm.open && !lm.cleared)
                    {
                        GameState.RecordLevel(lm.level.id, 1, 0, 0);
                        SaveSpot();
                        GameState.Save();
                        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                        return;
                    }
                return;
            }
            if (!kb.tKey.wasPressedThisFrame || mode != Mode.Fly || landmarks.Count == 0) return;
            debugIndex = (debugIndex + 1) % landmarks.Count;
            var l = landmarks[debugIndex];
            Vector2 toCentre = -new Vector2(l.pos.x, l.pos.z).normalized;
            Vector3 at = l.pos - new Vector3(toCentre.x, 0f, toCentre.y) * 12f;
            at.y = Mathf.Max(Height(at.x, at.z), 0f) + 8f;
            sim.Reset(at, Mathf.Atan2(toCentre.x, toCentre.y) * Mathf.Rad2Deg);
            camPos = sim.Position - sim.Forward * tuning.camBack + Vector3.up * tuning.camUp;
        }
#endif

        // ---------------------------------------------------------------- progress

        static float FlatDistance(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

        /// <summary>Swaps a landmark's gray boxes for its Blender model, when the props are imported.</summary>
        void Dress(Transform root, string prop, Vector3 pos, Quaternion rot)
        {
            if (!art.Ready || art.set.Get(prop) == null) return;
            foreach (var rend in root.GetComponentsInChildren<Renderer>()) rend.enabled = false;
            art.Spawn(prop, root, pos, rot);
        }

        /// <summary>
        /// Trees, rocks, bushes, mushrooms, flowers and grass, placed the same way every time (seeded per hub),
        /// kept off the shore, the steep peak, landmarks, the start area, the portal and low race rings.
        /// Trees and big rocks are solid for Nyx and Flex.
        /// </summary>
        void ScatterNature()
        {
            if (!art.Ready) return;
            var rng = new System.Random(1234 + WorldId.Length * 977);
            var blockers = new List<Vector3> { new Vector3(0f, 0f, -205f), new Vector3(150f, 0f, 95f) };
            foreach (var l in landmarks) blockers.Add(l.pos);
            bool Clear(float x, float z, float pad)
            {
                if (Mathf.Abs(x) < 34f && Mathf.Abs(z + 205f) < 34f) return false;   // start area
                foreach (var b in blockers) if ((new Vector2(b.x - x, b.z - z)).sqrMagnitude < pad * pad) return false;
                return true;
            }
            bool UnderRing(float x, float z, float top)
            {
                foreach (var race in races.Races)
                    foreach (var ring in race.rings)
                        if ((new Vector2(ring.x - x, ring.z - z)).sqrMagnitude < 64f && ring.y - Height(x, z) < top + 5f) return true;
                return false;
            }
            float Slope(float x, float z) => Mathf.Abs(Height(x + 2f, z) - Height(x - 2f, z)) + Mathf.Abs(Height(x, z + 2f) - Height(x, z - 2f));

            void Place(string name, int count, float minH, float maxSlope, float minR, float pad, float sMin, float sMax, float solidR, float solidTop)
            {
                if (!art.Has(name)) return;
                int placed = 0;
                for (int tries = 0; placed < count && tries < count * 12; tries++)
                {
                    float a = (float)(rng.NextDouble() * Mathf.PI * 2f);
                    float rad = Mathf.Sqrt((float)rng.NextDouble()) * 285f;
                    float x = Mathf.Sin(a) * rad, z = Mathf.Cos(a) * rad;
                    float h = Height(x, z);
                    if (h < minH || rad < minR || Slope(x, z) > maxSlope || !Clear(x, z, pad)) continue;
                    float s = Mathf.Lerp(sMin, sMax, (float)rng.NextDouble());
                    if (solidTop > 0f && UnderRing(x, z, solidTop * s)) continue;
                    art.Add(name, new Vector3(x, h - 0.15f, z), (float)rng.NextDouble() * 360f, s);
                    if (solidR > 0f) sim.Pillars.Add(new HubFlight.Pillar { xz = new Vector2(x, z), radius = solidR * s, top = h + solidTop * s });
                    placed++;
                }
            }
            //    name          count  minH  slope minR  pad   scale       solid r, top
            Place("TreeOak",     260,  2.0f, 4.5f, 60f, 13f, 0.8f, 1.35f, 0.7f, 7.5f);
            Place("TreePine",    170,  4.0f, 6.0f, 50f, 13f, 0.8f, 1.4f,  0.5f, 8.5f);
            Place("Bush",        240,  1.5f, 5.0f, 45f, 9f,  0.7f, 1.4f,  0f,   0f);
            Place("Rock",        110,  0.6f, 9.0f, 0f,  9f,  0.6f, 1.6f,  0f,   0f);
            Place("RockBig",      40,  0.6f, 12f,  0f,  14f, 0.7f, 1.4f,  2.0f, 2.6f);
            Place("Mushrooms",    80,  2.0f, 4.0f, 50f, 9f,  0.7f, 1.3f,  0f,   0f);
            Place("Flowers",     260,  1.5f, 4.0f, 45f, 6f,  0.8f, 1.5f,  0f,   0f);
            Place("Grass",      1800,  1.2f, 5.0f, 40f, 4f,  0.8f, 1.6f,  0f,   0f);
            art.Finish();
        }

        void Toast(string msg) { toast = msg; toastT = 3.5f; }

        Material Glow(Color c, float strength)
        {
            var m = Mat(c, 0.6f);
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * strength);
            return m;
        }

        Vector3? LandmarkPos(string levelId)
        {
            foreach (var l in landmarks) if (l.level != null && l.level.id == levelId) return l.pos;
            return null;
        }

        /// <summary>The secret world's portal: a glowing ring in a hollow on the far side of the island,
        /// built once all its keys are found. Its card plays the secret world's next level.</summary>
        void BuildPortal()
        {
            var next = secrets.NextLevel();
            if (next == null) return;
            float x = 150f, z = 95f, y = Mathf.Max(Height(x, z), 0f);
            var root = new GameObject("Secret portal").transform;
            root.SetParent(transform, false);
            root.position = new Vector3(x, y, z);
            root.rotation = Quaternion.LookRotation(new Vector3(-x, 0f, -z));
            var glow = Glow(new Color(0.45f, 1f, 0.6f), 2f);
            for (int s = 0; s < 18; s++)
            {
                float t = s / 18f * Mathf.PI * 2f;
                var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(seg.GetComponent<Collider>());
                seg.transform.SetParent(root, false);
                seg.transform.localPosition = new Vector3(Mathf.Cos(t) * 5f, 5.5f + Mathf.Sin(t) * 5f, 0f);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, t * Mathf.Rad2Deg);
                seg.transform.localScale = new Vector3(1.1f, 2.2f, 0.8f);
                seg.GetComponent<Renderer>().sharedMaterial = glow;
            }
            Dress(root, "Portal", root.position, root.rotation);
            bool cleared = Cleared(next);
            landmarks.Add(new Landmark
            {
                title = $"{secrets.SecretName} · {next.displayName}", pos = root.position, level = next, type = next.playType,
                root = root, open = true, cleared = cleared,
            });
        }

        Material MothMaterial()
        {
            var glow = new Color(0.85f, 1f, 0.45f);
            var m = Mat(glow, 0.6f);
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", glow * 1.6f);
            return m;
        }

        static bool Cleared(LevelData lv) => lv != null && GameState.Data.progress.Level(lv.id) != null;

        /// <summary>
        /// Levels open in play order: the first is open, each next one opens when the one before is cleared,
        /// and the boss gate opens when all of them are. Locked landmarks are greyed out, cleared ones get a
        /// gold flag, and a path of glowing moths leads from the last cleared landmark to the next level.
        /// </summary>
        void ApplyProgress()
        {
            Landmark prev = null, next = null, lastCleared = null;
            bool allNormalCleared = true;
            foreach (var l in landmarks)
            {
                if (l.level == null) continue;   // start pad
                if (l.type == PlayType.Boss || l.bonus) continue;
                l.cleared = Cleared(l.level);
                l.open = prev == null || prev.cleared;
                l.lockedBy = prev != null ? prev.level.displayName : null;
                if (l.cleared) lastCleared = l;
                else allNormalCleared = false;
                if (next == null && l.open && !l.cleared) next = l;
                prev = l;
            }
            foreach (var l in landmarks)
            {
                if (l.type != PlayType.Boss || l.level == null) continue;
                l.cleared = Cleared(l.level);
                l.open = allNormalCleared;
                if (next == null && l.open && !l.cleared) next = l;
            }

            Landmark first3D = landmarks.Find(l => l.level != null && !l.bonus && l.type == PlayType.Flight3D);
            foreach (var l in landmarks)
            {
                if (!l.bonus) continue;
                l.cleared = Cleared(l.level);
                l.open = first3D == null || first3D.cleared;
                l.lockedBy = first3D != null ? first3D.level.displayName : null;
            }

            foreach (var l in landmarks)
            {
                if (l.root == null) continue;
                if (!l.open) Tint(l.root, 0.35f);
                if (l.cleared)
                {
                    float top = l.type == PlayType.Boss ? 30f : l.bonus ? 23f : l.type == PlayType.Flight3D ? 19f : 15f;
                    Box("Cleared flag", l.pos + Vector3.up * top, new Vector3(1.6f, 1.6f, 1.6f), new Color(1f, 0.82f, 0.2f), l.root)
                        .rotation = Quaternion.Euler(45f, 45f, 0f);
                }
            }

            // Path of lights from the last cleared landmark (or the start pad) to the next level.
            if (next != null)
            {
                Vector3 from = lastCleared != null ? lastCleared.pos : landmarks[0].pos;
                BuildLightPath(from, next.pos);
            }
        }

        void Tint(Transform root, float k)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                var m = r.material;   // own copy, so shared colours elsewhere stay
                Color c = Color.Lerp(new Color(0.35f, 0.35f, 0.38f), m.color, k);
                m.color = c;
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            }
        }

        void BuildLightPath(Vector3 from, Vector3 to)
        {
            if (lightMaterial == null)
            {
                var glow = new Color(1f, 0.85f, 0.35f);
                lightMaterial = Mat(glow, 0.6f);
                lightMaterial.EnableKeyword("_EMISSION");
                if (lightMaterial.HasProperty("_EmissionColor")) lightMaterial.SetColor("_EmissionColor", glow * 2.2f);
            }
            var root = new GameObject("Path of lights").transform;
            root.SetParent(transform, false);
            Vector2 a = new Vector2(from.x, from.z), b = new Vector2(to.x, to.z);
            float len = Vector2.Distance(a, b);
            int n = Mathf.Clamp(Mathf.FloorToInt(len / 9f), 2, 60);
            var ball = HubArt.LowSphere();
            for (int i = 1; i < n; i++)   // skip both ends: they sit inside landmarks
            {
                Vector2 p = Vector2.Lerp(a, b, (float)i / n);
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(go.GetComponent<Collider>());
                go.GetComponent<MeshFilter>().sharedMesh = ball;
                go.name = "Moth light";
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3(p.x, Mathf.Max(Height(p.x, p.y), 0f) + 3f, p.y);
                go.transform.localScale = Vector3.one * 0.6f;
                var rend = go.GetComponent<Renderer>();
                rend.sharedMaterial = lightMaterial;
                rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                lights.Add(go.transform);
            }
        }

        void AnimateLights()
        {
            float t = Time.time;
            for (int i = 0; i < lights.Count; i++)
            {
                var l = lights[i];
                var p = l.localPosition;
                float baseY = Mathf.Max(Height(p.x, p.z), 0f) + 3f;
                p.y = baseY + Mathf.Sin(t * 2.4f + i * 0.7f) * 0.35f;
                l.localPosition = p;
                float pulse = 0.5f + 0.15f * Mathf.Sin(t * 5f - i * 0.5f);   // a wave that runs toward the next level
                l.localScale = Vector3.one * pulse;
            }
        }

        // ---------------------------------------------------------------- levels

        /// <summary>The landmark close enough to enter: fly near it, or walk up to it.</summary>
        Landmark FindEnterable()
        {
            if (mode != Mode.Fly && mode != Mode.Walk) return null;
            Vector3 me = mode == Mode.Walk ? walk.Position : sim.Position;
            float reach = mode == Mode.Walk ? 7f : 20f;
            Landmark best = null;
            float bestD = reach;
            foreach (var l in landmarks)
            {
                if (l.level == null) continue;
                if (mode == Mode.Fly && Mathf.Abs(me.y - l.pos.y) > 40f) continue;
                float d = Vector2.Distance(new Vector2(l.pos.x, l.pos.z), new Vector2(me.x, me.z));
                if (d < bestD) { bestD = d; best = l; }
            }
            return best;
        }

        static bool PlayPressed()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            return (kb != null && kb.pKey.wasPressedThisFrame) || (pad != null && pad.buttonWest.wasPressedThisFrame);
        }

        void EnterLevel(Landmark l)
        {
            bool walking = mode == Mode.Walk;
            Vector3 pos = walking ? walk.Position : sim.Position;
            float yaw = walking ? walk.Yaw : sim.Yaw;
            SaveSpot();
            HubSession.Enter(l.level, pos, yaw, walking, transTo);
        }

        /// <summary>Back from a level: on foot, Flex turns away from the door; flying, Nyx carries on
        /// past the landmark the way she was heading, far enough that its card doesn't pop up again.</summary>
        void RestoreReturn()
        {
            bool walking = HubSession.ReturnWalking;
            Vector3 pos = HubSession.ReturnPosition;
            float yaw = walking ? HubSession.ReturnYaw + 180f : HubSession.ReturnYaw;
            if (walking)
            {
                Vector3 step = HubFlight.Dir(yaw, 0f) * 4f;   // a few steps out so the camera isn't inside the door
                if (Height(pos.x + step.x, pos.z + step.z) >= tuning.shoreHeight) pos += step;
            }
            else pos += HubFlight.Dir(yaw, 0f) * 25f;
            PlaceAt(pos, yaw, walking, HubSession.ReturnNyxPark);
            string name = HubSession.LastLevelName ?? "the level";
            toast = HubSession.LastLevelNewlyCleared ? $"Cleared {name}!" : $"Back from {name}";
            toastT = 3f;
            HubSession.ClearReturn();
        }

        /// <summary>Opening the hub fresh: carry on from the last saved spot on this island.</summary>
        void RestoreSavedSpot()
        {
            var h = GameState.Data.hub;
            if (!h.hasSpot || h.lastHub != WorldId) return;
            PlaceAt(new Vector3(h.x, h.y, h.z), h.yaw, h.walking, new Vector3(h.nyxX, h.nyxY, h.nyxZ));
        }

        void SaveSpot()
        {
            var h = GameState.Data.hub;
            bool walking = mode == Mode.Walk;
            Vector3 p = walking ? walk.Position : sim.Position;
            h.lastHub = WorldId; h.hasSpot = true;
            h.x = p.x; h.y = p.y; h.z = p.z;
            h.yaw = walking ? walk.Yaw : sim.Yaw;
            h.walking = walking;
            h.nyxX = transTo.x; h.nyxY = transTo.y; h.nyxZ = transTo.z;
            GameState.MarkDirty();
        }

        void OnApplicationPause(bool paused) { if (paused && (mode == Mode.Fly || mode == Mode.Walk)) SaveSpot(); }

        /// <summary>Put Flex and Nyx at a spot: on foot (Nyx parked at nyxPark) or flying.</summary>
        void PlaceAt(Vector3 pos, float yaw, bool walking, Vector3 nyxPark)
        {
            if (walking)
            {
                transTo = nyxPark;
                walk.Reset(pos, yaw);
                walkCamYaw = yaw;
                if (rider != null) rider.SetVisible(false);
                flexView.gameObject.SetActive(true);
                SyncFlexView();
                if (flexRig != null) flexRig.Play("Idle", 0f);
                nyxView.position = transTo;
                SetMode(Mode.Walk);
            }
            else
            {
                Vector3 at = pos;
                at.y = Mathf.Max(at.y, Mathf.Max(Height(at.x, at.z), 0f) + 6f);
                sim.Reset(at, yaw);
                SetMode(Mode.Fly);
            }
        }

        void SetMode(Mode m) { mode = m; modeT = 0f; }

        /// <summary>LAND is offered when Nyx is low over flat, dry ground.</summary>
        bool CanLand
        {
            get
            {
                Vector3 p = sim.Position;
                float g = Height(p.x, p.z);
                if (g < 0.5f || p.y - g > tuning.landMaxAltitude) return false;
                float slope = Mathf.Abs(Height(p.x + 2f, p.z) - Height(p.x - 2f, p.z)) + Mathf.Abs(Height(p.x, p.z + 2f) - Height(p.x, p.z - 2f));
                return slope < tuning.landMaxSlope;
            }
        }

        void UpdateFly(float dt)
        {
            sim.Step(input.Steer, input.Boost, dt);
            nyxView.SetPositionAndRotation(sim.Position, Quaternion.Euler(-sim.Pitch, sim.Yaw, sim.Bank));
            if (nyxRig != null)
            {
                if (sim.Pitch < -14f) nyxRig.Play("Dive", 0.15f);
                else if (sim.Pitch > 8f || sim.Boosting) nyxRig.Play("Fly", 0.1f, sim.Boosting ? 1.7f : 1.3f);
                else nyxRig.Play("Glide", 0.3f);
            }
            UpdateCamera(dt);
            if (input.ActionPressed && CanLand)
            {
                races.Cancel("you landed");
                transFrom = sim.Position;
                transTo = new Vector3(sim.Position.x, Height(sim.Position.x, sim.Position.z) + tuning.nyxParkHover, sim.Position.z);
                SetMode(Mode.Landing);
            }
        }

        void UpdateLanding(float dt)
        {
            modeT += dt;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(modeT / tuning.landTime));
            nyxView.SetPositionAndRotation(Vector3.Lerp(transFrom, transTo, k),
                Quaternion.Euler(Mathf.Lerp(-sim.Pitch, 0f, k), sim.Yaw, Mathf.Lerp(sim.Bank, 0f, k)));
            if (nyxRig != null) nyxRig.Play("Hover", 0.2f);
            sim.Position = nyxView.position;
            UpdateCamera(dt);
            if (modeT < tuning.landTime) return;

            // Flex hops off to Nyx's right side.
            Vector3 right = Quaternion.Euler(0f, sim.Yaw, 0f) * Vector3.right;
            Vector3 spot = transTo + right * 1.8f;
            if (Height(spot.x, spot.z) < tuning.shoreHeight) spot = transTo;
            walk.Reset(spot, sim.Yaw);
            walkCamYaw = sim.Yaw;
            camYawOffset = 0f;
            if (rider != null) rider.SetVisible(false);
            flexView.gameObject.SetActive(true);
            SyncFlexView();
            if (flexRig != null) flexRig.Play("Idle", 0f);
            SetMode(Mode.Walk);
            SaveSpot();
        }

        void UpdateWalk(float dt)
        {
            // The stick moves Flex relative to the camera.
            Vector2 stick = input.Steer;
            float c = Mathf.Cos(walkCamYaw * Mathf.Deg2Rad), sn = Mathf.Sin(walkCamYaw * Mathf.Deg2Rad);
            Vector2 move = new Vector2(stick.x * c + stick.y * sn, -stick.x * sn + stick.y * c);
            bool wasAir = !walk.OnGround;
            walk.Step(move, input.JumpPressed, dt);
            SyncFlexView();
            if (flexRig != null)
            {
                if (walk.JustJumped) flexRig.Restart("Jump");
                else if (!walk.OnGround) { if (walk.VY < -1f) flexRig.Play("Fall", 0.2f); }
                else if (walk.HorizontalSpeed > 0.4f) flexRig.Play("Run", 0.12f, Mathf.Clamp(walk.HorizontalSpeed / tuning.walkSpeed * 1.2f, 0.5f, 1.3f));
                else flexRig.Play("Idle", wasAir ? 0.05f : 0.2f);
            }
            // Nyx waits where she landed, hovering and facing Flex.
            Vector3 toFlex = walk.Position - nyxView.position; toFlex.y = 0f;
            if (toFlex.sqrMagnitude > 0.01f)
                nyxView.rotation = Quaternion.RotateTowards(nyxView.rotation, Quaternion.LookRotation(toFlex), 90f * dt);
            nyxView.position = transTo + Vector3.up * Mathf.Sin(Time.time * 2.2f) * 0.15f;
            if (nyxRig != null) nyxRig.Play("Hover", 0.2f);

            // Camera: drag/stick looks around; while walking it swings back behind Flex.
            if (input.Looking) walkCamYaw += input.LookDelta;
            else if (walk.HorizontalSpeed > 0.5f)
                walkCamYaw = Mathf.LerpAngle(walkCamYaw, walk.Yaw, 1f - Mathf.Exp(-tuning.walkCamFollowYaw * dt));
            Vector3 dir = Quaternion.Euler(0f, walkCamYaw, 0f) * Vector3.forward;
            Vector3 target = walk.Position + Vector3.up * tuning.walkCamLookUp;
            Vector3 want = target - dir * tuning.walkCamBack + Vector3.up * tuning.walkCamUp;
            float floor = Mathf.Max(Height(want.x, want.z), 0f) + tuning.camGroundClearance;
            if (want.y < floor) want.y = floor;
            camPos = Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-8f * dt));
            if (camPos.y < floor) camPos.y = floor;
            cam.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation(target - camPos, Vector3.up));

            if (input.ActionPressed)
            {
                transFrom = nyxView.position;
                SetMode(Mode.Mounting);
            }
        }

        void UpdateMounting(float dt)
        {
            // Nyx swoops to Flex, he climbs on, and they lift off facing the way he was facing.
            modeT += dt;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(modeT / tuning.mountTime));
            Vector3 pick = walk.Position + Vector3.up * tuning.nyxParkHover;
            nyxView.SetPositionAndRotation(Vector3.Lerp(transFrom, pick, k),
                Quaternion.Slerp(nyxView.rotation, Quaternion.Euler(0f, walk.Yaw, 0f), k));
            if (nyxRig != null) nyxRig.Play("Fly", 0.15f, 1.4f);
            if (modeT < tuning.mountTime) return;

            flexView.gameObject.SetActive(false);
            if (rider != null) rider.SetVisible(true);
            sim.Reset(pick + Vector3.up * 1.5f, walk.Yaw);
            sim.Pitch = 20f;
            camYawOffset = 0f;
            SetMode(Mode.Fly);
            SaveSpot();
        }

        void SyncFlexView()
        {
            flexView.SetPositionAndRotation(walk.Position, Quaternion.Euler(0f, walk.Yaw, 0f));
        }

        void UpdateCamera(float dt)
        {
            if (input.Looking) camYawOffset = Mathf.Repeat(camYawOffset + input.LookDelta + 180f, 360f) - 180f;
            else camYawOffset = Mathf.Lerp(camYawOffset, 0f, 1f - Mathf.Exp(-tuning.camLookReturn * dt));

            float boostT = Mathf.InverseLerp(tuning.cruiseSpeed, tuning.cruiseSpeed * tuning.boostMultiplier, sim.Speed);
            float back = tuning.camBack + tuning.camBoostBack * boostT;
            Vector3 dir = HubFlight.Dir(sim.Yaw + camYawOffset, sim.Pitch * 0.4f);
            Vector3 want = sim.Position - dir * back + Vector3.up * tuning.camUp;
            float floor = Mathf.Max(Height(want.x, want.z), 0f) + tuning.camGroundClearance;
            if (want.y < floor) want.y = floor;
            camPos = Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-tuning.camFollow * dt));
            if (camPos.y < floor) camPos.y = floor;
            Vector3 lookAt = sim.Position + HubFlight.Dir(sim.Yaw + camYawOffset, 0f) * tuning.camLookAhead;
            cam.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation(lookAt - camPos, Vector3.up));
        }

        // ---------------------------------------------------------------- HUD

        Vector2 BoostCenterScreen => new Vector2(Screen.width - 80f * UiScale, 170f * UiScale);
        bool OnBoostButton(Vector2 p) => Vector2.Distance(p, BoostCenterScreen) < 52f * UiScale;
        Vector2 ActionCenterScreen => new Vector2(Screen.width - 80f * UiScale, 290f * UiScale);
        bool ActionShown => (mode == Mode.Fly && CanLand) || mode == Mode.Walk;
        bool OnActionButton(Vector2 p) => ActionShown && Vector2.Distance(p, ActionCenterScreen) < 44f * UiScale;
        Rect NextButtonGui => new Rect(Screen.width / UiScale - 120, 40, 104, 30);
        Rect BoardCardGui => new Rect(Screen.width / UiScale / 2f - 170f, tuning.referenceScreenHeight - 250f, 340f, 156f);
        Rect PlayButtonGui => new Rect(Screen.width / UiScale / 2f - 60f, tuning.referenceScreenHeight - 150f, 120f, 44f);
        bool OnGuiButton(Vector2 screen)
        {
            var g = new Vector2(screen.x / UiScale, (Screen.height - screen.y) / UiScale);
            if (shop != null && shop.Open) return true;   // the shop panel takes every touch
            return NextButtonGui.Contains(g) || (enterable != null && enterable.open && PlayButtonGui.Contains(g))
                || (nearShop && PlayButtonGui.Contains(g)) || (nearBoard && BoardCardGui.Contains(g));
        }

        GUIStyle label, center;
        Texture2D disc;

        void OnGUI()
        {
            float s = UiScale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
                label.normal.textColor = new Color(0.1f, 0.15f, 0.1f);
                center = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
                disc = MakeDisc(64);
            }
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s, h = tuning.referenceScreenHeight;
            string title = world != null ? world.displayName : "EARTH";
            GUI.Label(new Rect(16, 40, 360, 24), $"{title} HUB", label);
            GUI.Label(new Rect(16, 84, 420, 24), $"Moths here {moths.PlacedFound}/{HubMoths.PlacedCount}   Today {moths.DailyFound}/{HubMoths.DailyCount}   Wallet {GameState.Data.wallet.moths}", label);
            if (mothFlash > 0f) GUI.Label(new Rect(w / 2 - 60, h * 0.42f, 120, 30), "+1 moth", center);
            float line = 106;
            if (secrets.Total > 0) { GUI.Label(new Rect(16, line, 420, 24), $"{secrets.SecretName} keys {secrets.Found}/{secrets.Total}", label); line += 22; }
            if (races.Active != null)
            {
                GUI.Label(new Rect(16, line, 420, 24), $"{races.Active.name} · ring {races.NextRing}/{races.Active.rings.Count - 1} · {races.Elapsed:0.0} s (gold {races.Active.gold:0} s)", label);
                line += 22;
            }
            if (challenges.Active != null)
                GUI.Label(new Rect(16, line, 420, 24), $"{challenges.Active.name} · {challenges.Progress}/{challenges.Active.target} · {Mathf.CeilToInt(challenges.TimeLeft)} s", label);
            if (!string.IsNullOrEmpty(sense)) GUI.Label(new Rect(w / 2 - 170, 236, 340, 30), sense, center);
            if (shop.Open) { shop.Draw(w, h, label, center); return; }
            if (mode == Mode.Walk) GUI.Label(new Rect(16, 62, 360, 24), "On foot as Flex · FLY to take off", label);
            else GUI.Label(new Rect(16, 62, 360, 24), $"Speed {sim.Speed:0} m/s   Height {sim.Position.y:0} m", label);
            if (GUI.Button(NextButtonGui, "FLY TEST ▶")) SceneManager.LoadScene(NextScene);

            // Nearest landmark.
            Landmark near = null;
            float best = 30f;
            Vector3 me = mode == Mode.Walk ? walk.Position : sim.Position;
            foreach (var l in landmarks)
            {
                float d = Vector2.Distance(new Vector2(l.pos.x, l.pos.z), new Vector2(me.x, me.z));
                if (d < best) { best = d; near = l; }
            }
            var raceHere = mode == Mode.Fly ? races.StartNear(sim.Position, 35f) : null;
            if (raceHere != null && enterable == null)
            {
                var raceBest = races.Best(raceHere);
                string bestText = raceBest != null ? $"best {raceBest.seconds:0.0} s ({HubRaces.MedalName(raceBest.medal)})" : "no time yet";
                GUI.Label(new Rect(w / 2 - 170, 140, 340, 60), $"{raceHere.name} race · {bestText}\nGold {raceHere.gold:0} s · Silver {raceHere.silver:0} s · Bronze {raceHere.bronze:0} s\nFly through the big glowing ring to start", center);
            }
            if (nearBoard)
            {
                var card = new Rect(w / 2 - 170, h - 250, 340, 156);
                GUI.Box(card, GUIContent.none);
                GUI.Label(new Rect(card.x + 10, card.y + 6, card.width - 20, 24), "Challenge board", center);
                for (int i = 0; i < challenges.All.Count; i++)
                {
                    var c = challenges.All[i];
                    float y = card.y + 36 + i * 58;
                    GUI.Label(new Rect(card.x + 10, y, card.width - 110, 52), $"{c.name}{(challenges.Done(c) ? " ✓" : $" · +{c.reward}")}\n{c.goal} in {c.seconds:0} s", label);
                    if (GUI.Button(new Rect(card.xMax - 96, y + 8, 86, 34), challenges.Active == c ? "ON" : "START")) challenges.Start(c);
                }
            }
            else if (nearShop)
            {
                GUI.Box(new Rect(w / 2 - 170, h - 210, 340, 116), GUIContent.none);
                GUI.Label(new Rect(w / 2 - 160, h - 204, 320, 48), "Shop hut · Nyx skins for moths", center);
                if (GUI.Button(PlayButtonGui, "ENTER")) shop.Open = true;
            }
            else if (nearLives)
            {
                var lives = GameState.Data.lives;
                long now = GameState.NowMs;
                int cur = lives.Current(now);
                long ms = lives.MsToNext(now);
                string next = cur >= FlexNyx.Save.Lives.Max ? "Lives full" : $"Next life in {ms / 60000}:{(ms / 1000) % 60:00}";
                GUI.Box(new Rect(w / 2 - 170, h - 210, 340, 116), GUIContent.none);
                GUI.Label(new Rect(w / 2 - 160, h - 204, 320, 48), $"Lives flower · {cur}/{FlexNyx.Save.Lives.Max} lives", center);
                GUI.Label(new Rect(w / 2 - 160, h - 150, 320, 44), next, center);
            }
            else if (enterable != null)
            {
                GUI.Box(new Rect(w / 2 - 170, h - 210, 340, 116), GUIContent.none);
                GUI.Label(new Rect(w / 2 - 160, h - 204, 320, 48), enterable.title, center);
                if (!enterable.open)
                    GUI.Label(new Rect(w / 2 - 160, h - 150, 320, 44),
                        enterable.type == PlayType.Boss ? "Sealed until every level here is cleared" : $"Locked · clear {enterable.lockedBy} first", center);
                else if (GUI.Button(PlayButtonGui, enterable.cleared ? "PLAY AGAIN" : "PLAY")) EnterLevel(enterable);
            }
            else if (near != null) GUI.Label(new Rect(w / 2 - 170, 110, 340, 48), near.title, center);
            if (toastT > 0f) GUI.Label(new Rect(w / 2 - 170, 200, 340, 30), toast, center);
            if (sim.Wind > 0.05f) GUI.Label(new Rect(w / 2 - 170, 160, 340, 24), "The wind turns you back toward the island", center);
            if (Time.timeSinceLevelLoad < 6f)
                GUI.Label(new Rect(w / 2 - 170, h * 0.62f, 340, 48), "Left side: joystick to fly · right side: drag to look · hold BOOST · LAND over flat ground", center);

            // Joystick.
            var prev = GUI.color;
            if (input.StickActive)
            {
                Vector2 o = new Vector2(input.StickOrigin.x / s, (Screen.height - input.StickOrigin.y) / s);
                Vector2 n = new Vector2(input.StickNow.x / s, (Screen.height - input.StickNow.y) / s);
                float r = tuning.stickRadius;
                GUI.color = new Color(1f, 1f, 1f, 0.25f);
                GUI.DrawTexture(new Rect(o.x - r, o.y - r, r * 2, r * 2), disc);
                GUI.color = new Color(1f, 1f, 1f, 0.6f);
                GUI.DrawTexture(new Rect(n.x - 24, n.y - 24, 48, 48), disc);
            }
            // BOOST (flying) / JUMP (on foot).
            bool walking = mode == Mode.Walk;
            Vector2 b = new Vector2(w - 80f, h - 170f);
            GUI.color = input.Boost ? new Color(1f, 0.75f, 0.3f, 0.85f) : new Color(1f, 1f, 1f, 0.45f);
            GUI.DrawTexture(new Rect(b.x - 52, b.y - 52, 104, 104), disc);
            // LAND / FLY.
            Vector2 a = new Vector2(w - 80f, h - 290f);
            if (ActionShown)
            {
                GUI.color = walking ? new Color(0.6f, 0.85f, 1f, 0.8f) : new Color(0.55f, 1f, 0.55f, 0.8f);
                GUI.DrawTexture(new Rect(a.x - 44, a.y - 44, 88, 88), disc);
            }
            GUI.color = prev;
            GUI.Label(new Rect(b.x - 52, b.y - 12, 104, 24), walking ? "JUMP" : "BOOST", center);
            if (ActionShown) GUI.Label(new Rect(a.x - 44, a.y - 12, 88, 24), walking ? "FLY" : "LAND", center);
        }

        static Texture2D MakeDisc(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) / 2f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(c - d)));
                }
            t.Apply();
            return t;
        }
    }
}
