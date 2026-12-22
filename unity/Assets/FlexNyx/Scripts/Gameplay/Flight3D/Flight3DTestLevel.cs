using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Gameplay.Flying;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// Test level for 3D flight: the Hollow Tree tunnel with roots to dodge, rings to fly through
    /// and moths, steered by dragging anywhere. Built in code; placeholder art.
    /// </summary>
    public partial class Flight3DTestLevel : MonoBehaviour
    {
        [Tooltip("Optional: name and duration (Hollow Tree Run by default).")]
        public LevelData level;
        [System.NonSerialized] public Flight3DTuning tuning = new Flight3DTuning();
        public int startingLives = 3;

        const float Dt = 1f / 60f;
        const string NextScene = "Test_Hub";

        enum Phase { Playing, Cleared, GameOver }

        Phase phase;
        NyxFlight3D sim;
        FlexFire fire;
        readonly List<Obj3D> killed = new List<Obj3D>();
        int targetsHit;
        Material shotMaterial, targetMaterial;
        Flight3DInput input;
        Camera cam;
        float accumulator;
        int frames, lives, moths, invincible, seed = 1;
        float flash;

        Transform nyxView, tunnelView;
        Light nyxLight;
        CharacterRig nyxRig;
        readonly List<Renderer> nyxRenderers = new List<Renderer>();
        readonly List<Transform> wings = new List<Transform>();
        Mesh ringMesh;
        Material ringMaterial;
        readonly List<Obj3D> hits = new List<Obj3D>(), got = new List<Obj3D>();

        PropSet hollow, forest;
        FlexNyx.Gameplay.LevelFx fx;
        string toast; float toastT;
        void Toast(string m) { toast = m; toastT = 1.6f; }

        float S => tuning.unitsPerUnity;
        float LevelSeconds => OwlChase ? (Throat ? ThroatSeconds : ChaseSeconds) : Lava ? (level != null && level.theme == "lavatube" && level.durationSeconds > 0f ? level.durationSeconds : 70f) : Climb ? (level != null && level.theme == "climb" && level.durationSeconds > 0f ? level.durationSeconds : 75f)
                            : Sky ? (level != null && (level.theme == "sky" || level.theme == "ashsky") && level.durationSeconds > 0f ? level.durationSeconds : 72f)
                            : River ? (level != null && (level.theme == "river" || level.theme == "magmariver") && level.durationSeconds > 0f ? level.durationSeconds : 72f)
                                    : level != null && level.durationSeconds > 0f ? level.durationSeconds : tuning.levelSeconds;
        float UiScale => Screen.height / tuning.referenceScreenHeight;
        Vector3 U(float x, float y, float z) => new Vector3(x / S, -y / S, z / S);

        void Awake()
        {
            level = HubSession.LevelOr(level); // the level picked in the hub, if we came from there
            Application.targetFrameRate = 60;
            hollow = PropSet.Load("hollowtree"); forest = PropSet.Load("ancientforest");
            fx = gameObject.AddComponent<FlexNyx.Gameplay.LevelFx>();
            sim = new NyxFlight3D(tuning)
            {
                Spawned = MakeView, Removed = o => { if (o.view != null) Destroy(o.view.gameObject); },
                ShotSpawned = MakeShotView, ShotRemoved = sh => { if (sh.view != null) Destroy(sh.view.gameObject); },
                ForkMode = !OpenAir && !OwlChase && !Lava, DeliverMode = Lava,   // Hollow Tree Run: the tree splits every third ring (HTML mode 'fork')
                River = River, Sky = Sky, Climb = Climb,
                SpeedMultiplier = level != null && ((Sky && level.theme == "sky") || (Climb && level.theme == "climb")) && level.flightSpeedMultiplier > 0f ? level.flightSpeedMultiplier : 1f,
                ForkAhead = () => { Toast("↔ PICK A PATH!"); fx.Play("Whoosh", 0.5f, 0.05f); },
            };
            fire = new FlexFire(new FlyingTuning()); // same heat / overheat rules as side-scroll (ffTryFire)
            input = new Flight3DInput { tuning = tuning, sim = sim, UiScale = () => UiScale, IsOnButton = OnHudButton, IsOnFireButton = OnFireButton };
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(12 / 255f, 26 / 255f, 12 / 255f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = cam.backgroundColor;
            RenderSettings.fogStartDistance = 10f;
            RenderSettings.fogEndDistance = tuning.buildAhead / S;
            RenderSettings.ambientLight = new Color(0.16f, 0.17f, 0.11f);
            RenderSettings.fogStartDistance = 6f;

            ringMesh = TorusMesh(tuning.ringRadius / S, 0.07f, 28, 8);
            var glowSrc = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shotMaterial = new Material(glowSrc.GetComponent<Renderer>().sharedMaterial) { color = new Color(1f, 0.85f, 0.3f) };
            shotMaterial.EnableKeyword("_EMISSION"); shotMaterial.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.1f) * 3f);
            targetMaterial = new Material(glowSrc.GetComponent<Renderer>().sharedMaterial) { color = new Color(0.55f, 1f, 0.35f) };
            targetMaterial.EnableKeyword("_EMISSION"); targetMaterial.SetColor("_EmissionColor", new Color(0.3f, 0.9f, 0.2f) * 1.5f);
            Destroy(glowSrc);
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Sphere); // borrow the pipeline's default material
            ringMaterial = new Material(tmp.GetComponent<Renderer>().sharedMaterial) { color = new Color(1f, 0.85f, 0.25f) };
            Destroy(tmp);
            sim.LevelDuration = LevelSeconds;
            if (Lava) ApplyLavaLook();
            if (Throat) BuildThroatWorld();
            else if (Climb) BuildClimbWorld();
            else if (Sky) BuildSkyWorld();
            else if (River) BuildRiverWorld();
            else if (Lava) BuildTunnel();
            else { BuildTunnel(); DressTunnel(); if (OwlChase) BuildChaseLook(); }
            BuildNyx();
            if (Lava) { LavaTunnelMaterial(); DressLavaTunnel(); }
            Restart();
        }

        void Restart()
        {
            sim.Reset(seed++);
            fire.Reset(); targetsHit = 0;
            frames = 0; lives = startingLives; moths = 0; invincible = 0; flash = 0f; accumulator = 0f;
            phase = Phase.Playing;
            if (!OwlChase) fx.PlayMusic(Lava || Magma || Ash ? "FireRealm" : "AncientForest");
            fx.Play("LevelStart", 0.8f, 0f);
            lanterns.Clear();
            if (Lava) { Toast("🏮 Grab a glowing ember, then fly it through a lantern to light it. Don't get hit!"); return; }
            if (OwlChase) { StartChase(); return; }
            Toast(Ash ? "Race through the gates · dodge burnt spires, ember bats and fire wisps" : Magma ? "Fly over the rock bars, under the beams, through the lava falls" : Climb ? "Climb to the Owl's nest · dodge branches & webs" : Sky ? "Race through the gates · dodge trees, birds and seed pods" : River ? "Fly over logs, under branches, through the waterfalls" : "↔ The tree splits ahead! One side hides a secret, the other has thorns.");
        }

        // ---------------------------------------------------------------- meshes

        void BuildTunnel()
        {
            float maxZ = tuning.speed * (1f + tuning.speedRamp) * LevelSeconds + tuning.buildAhead + 600f;
            int rings = Mathf.CeilToInt(maxZ / tuning.segment) + 1, sides = tuning.sides;
            var verts = new Vector3[rings * (sides + 1)];
            var uv = new Vector2[verts.Length];
            for (int r = 0; r < rings; r++)
            {
                float z = r * tuning.segment, i = z / tuning.segment;
                for (int j = 0; j <= sides; j++)
                {
                    // f3V(z, j): wobbly circle around the path.
                    float a = j / (float)sides * 6.2832f + i * 0.06f;
                    float rad = tuning.radius * (1f + 0.06f * Mathf.Sin(j * 3f + i * 0.7f));
                    verts[r * (sides + 1) + j] = U(TunnelPath.X(z) + Mathf.Cos(a) * rad, TunnelPath.Y(z) + Mathf.Sin(a) * rad, z);
                    uv[r * (sides + 1) + j] = new Vector2(j / (float)sides, r * 0.25f);
                }
            }
            var tris = new int[(rings - 1) * sides * 6];
            int n = 0;
            for (int r = 0; r < rings - 1; r++)
                for (int j = 0; j < sides; j++)
                {
                    int a = r * (sides + 1) + j, b = a + 1, c = a + sides + 1, d = c + 1;
                    tris[n++] = a; tris[n++] = c; tris[n++] = b;
                    tris[n++] = b; tris[n++] = c; tris[n++] = d;
                }
            // Make sure the faces point inward (we fly inside the tube).
            Vector3 v0 = verts[0], v1 = verts[sides + 1], v2 = verts[1];
            Vector3 faceN = Vector3.Cross(v1 - v0, v2 - v0);
            Vector3 inward = U(TunnelPath.X(0f), TunnelPath.Y(0f), 0f) - v0;
            if (Vector3.Dot(faceN, inward) < 0f)
                for (int t = 0; t < tris.Length; t += 3) { int tmp = tris[t + 1]; tris[t + 1] = tris[t + 2]; tris[t + 2] = tmp; }

            var mesh = new Mesh { name = "HollowTunnel", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.vertices = verts; mesh.uv = uv; mesh.triangles = tris;
            mesh.RecalculateNormals(); mesh.RecalculateBounds();

            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            var col = go.GetComponent<Collider>(); if (col != null) Destroy(col);
            go.name = "Tunnel";
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var tm = go.GetComponent<Renderer>().material;
            tm.color = Color.white;
            tm.mainTexture = BarkTexture();
            tm.mainTextureScale = new Vector2(4f, 1f);
            if (tm.HasProperty("_Smoothness")) tm.SetFloat("_Smoothness", 0.15f);
            go.transform.SetParent(transform, false);
            tunnelView = go.transform;
        }

        /// <summary>Bark inside the hollow tree: brown streaks running along the tunnel with moss patches (HTML wall/moss colours).</summary>
        static Texture2D BarkTexture()
        {
            const int W = 256, Hh = 256;
            var tex = new Texture2D(W, Hh, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, name = "HollowBark" };
            var px = new Color32[W * Hh];
            Color bark = new Color(0x6c / 255f, 0x46 / 255f, 0x28 / 255f), dark = new Color(0.2f, 0.12f, 0.06f), moss = new Color(0x46 / 255f, 0x74 / 255f, 0x2e / 255f);
            for (int y = 0; y < Hh; y++)
                for (int x = 0; x < W; x++)
                {
                    // Streaks along the tunnel (v runs along the length), wavy grain, then moss where low-frequency noise is high.
                    float u = x / (float)W, v = y / (float)Hh;
                    float grain = Mathf.PerlinNoise(u * 40f + Mathf.Sin(v * 12f) * 0.8f, v * 3f);
                    float crack = Mathf.PerlinNoise(u * 18f, v * 1.5f + 7f);
                    var c = Color.Lerp(dark, bark, 0.2f + grain * 0.6f);
                    if (crack < 0.28f) c = Color.Lerp(c, dark * 0.6f, (0.28f - crack) * 3f);
                    float m = Mathf.PerlinNoise(u * 6f + 11f, v * 6f + 3f) * 0.7f + Mathf.PerlinNoise(u * 22f, v * 22f) * 0.3f;
                    if (m > 0.6f) c = Color.Lerp(c, moss * (0.8f + grain * 0.4f), Mathf.Clamp01((m - 0.6f) * 6f));
                    px[y * W + x] = c;
                }
            // Seamless across u (around the tunnel): blend the last columns into the first.
            for (int y = 0; y < Hh; y++)
                for (int x = 0; x < 16; x++)
                {
                    float k = x / 16f; int a = y * W + (W - 16 + x), b = y * W + x;
                    px[a] = Color32.Lerp(px[a], px[b], k);
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        Transform Model(PropSet set, string name, Transform parent)
        {
            var prefab = set != null ? set.Get(name) : null;
            if (prefab == null) return null;
            var holder = new GameObject(name).transform; holder.SetParent(parent, false);
            var go = Instantiate(prefab, holder);
            go.transform.localPosition = Vector3.zero;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return holder;
        }

        float EndZ => tuning.speed * LevelSeconds * (1f + tuning.speedRamp * 0.5f) + tuning.nyxDistance;

        /// <summary>Glowing mushrooms on the walls, drifting fireflies and the light at the end of the tree.</summary>
        void DressTunnel()
        {
            var rnd = new System.Random(8);
            var root = new GameObject("Tunnel dressing").transform; root.SetParent(transform, false);
            for (float z = 200f; z < EndZ + 400f; z += 70f + (float)rnd.NextDouble() * 90f)
            {
                float a = (float)rnd.NextDouble() * 6.2832f, r = tuning.radius * 0.97f;
                var v = Model(hollow, rnd.NextDouble() < 0.6 ? "WallShroom" : "WallShroomGreen", root);
                if (v == null) break;
                var wall = U(TunnelPath.X(z) + Mathf.Cos(a) * r, TunnelPath.Y(z) + Mathf.Sin(a) * r, z);
                var centre = U(TunnelPath.X(z), TunnelPath.Y(z), z);
                v.position = wall;
                v.rotation = Quaternion.FromToRotation(Vector3.up, (centre - wall).normalized);
                v.localScale = Vector3.one * (0.7f + (float)rnd.NextDouble() * 0.6f);
            }
            var flyMat = new Material(ringMaterial) { color = new Color(0.8f, 1f, 0.5f) };
            flyMat.EnableKeyword("_EMISSION"); flyMat.SetColor("_EmissionColor", new Color(0.78f, 1f, 0.5f) * 2.5f);
            for (int i = 0; i < 220; i++)
            {
                float z = (float)rnd.NextDouble() * (EndZ + 300f), a = (float)rnd.NextDouble() * 6.2832f, rr = tuning.radius * (0.55f + (float)rnd.NextDouble() * 0.4f);
                var f = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(f.GetComponent<Collider>());
                f.transform.SetParent(root, false); f.GetComponent<Renderer>().sharedMaterial = flyMat;
                f.transform.localScale = Vector3.one * 0.06f;
                f.transform.position = U(TunnelPath.X(z) + Mathf.Cos(a) * rr, TunnelPath.Y(z) + Mathf.Sin(a) * rr, z);
                fireflies.Add(f.transform);
            }
            // The way out: a bright disc of daylight (HTML endIn/endMid) with a warm light pouring in.
            float ez = EndZ + 80f;
            var exit = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(exit.GetComponent<Collider>());
            exit.transform.SetParent(root, false);
            exit.transform.position = U(TunnelPath.X(ez), TunnelPath.Y(ez), ez);
            exit.transform.localScale = new Vector3(tuning.radius * 1.9f / S, tuning.radius * 1.9f / S, 0.2f);
            var em = new Material(ringMaterial) { color = new Color(1f, 0.98f, 0.88f) };
            em.EnableKeyword("_EMISSION"); em.SetColor("_EmissionColor", new Color(1f, 0.95f, 0.75f) * 4f);
            exit.GetComponent<Renderer>().sharedMaterial = em;
            var sun = new GameObject("Daylight").AddComponent<Light>();
            sun.type = LightType.Point; sun.range = 40f; sun.intensity = 6f; sun.color = new Color(0.85f, 0.95f, 0.6f);
            sun.transform.SetParent(root, false); sun.transform.position = exit.transform.position - new Vector3(0f, 0f, 2f);
        }
        readonly List<Transform> fireflies = new List<Transform>();

        static Mesh TorusMesh(float R, float r, int seg, int tube)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            for (int i = 0; i <= seg; i++)
            {
                float u = i / (float)seg * Mathf.PI * 2f;
                for (int j = 0; j <= tube; j++)
                {
                    float v = j / (float)tube * Mathf.PI * 2f;
                    float w = R + r * Mathf.Cos(v);
                    verts.Add(new Vector3(w * Mathf.Cos(u), w * Mathf.Sin(u), r * Mathf.Sin(v)));
                }
            }
            for (int i = 0; i < seg; i++)
                for (int j = 0; j < tube; j++)
                {
                    int a = i * (tube + 1) + j, b = a + tube + 1;
                    tris.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                }
            var m = new Mesh { name = "Ring" };
            m.SetVertices(verts); m.SetTriangles(tris, 0); m.RecalculateNormals();
            return m;
        }

        Transform Prim(PrimitiveType type, Transform parent, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            var col = go.GetComponent<Collider>(); if (col != null) Destroy(col);
            go.transform.SetParent(parent, false);
            go.GetComponent<Renderer>().material.color = color;
            return go.transform;
        }

        void BuildNyx()
        {
            nyxView = new GameObject("Nyx").transform;
            nyxView.SetParent(transform, false);
            // Blender models (Art/Characters) when imported; simple shapes otherwise.
            nyxRig = CharacterRig.SpawnNyx(nyxView, 1.0f, Vector3.forward);
            if (nyxRig != null)
            {
                CharacterRig.SeatRider(nyxRig);
                nyxRig.Play("Fly", 0f, 1.3f);
                nyxRenderers.AddRange(nyxView.GetComponentsInChildren<Renderer>());
                AddNyxLight();
                return;
            }
            var body = Prim(PrimitiveType.Capsule, nyxView, new Color(0.55f, 0.25f, 0.85f));
            body.localRotation = Quaternion.Euler(90f, 0f, 0f); // long axis forward, into the tunnel
            body.localScale = new Vector3(0.22f, 0.45f, 0.22f);
            var flex = Prim(PrimitiveType.Capsule, nyxView, new Color(0.18f, 0.45f, 0.25f));
            flex.localPosition = new Vector3(0f, 0.25f, -0.05f);
            flex.localScale = new Vector3(0.12f, 0.15f, 0.12f);
            for (int i = 0; i < 2; i++)
            {
                var pivot = new GameObject("Wing").transform;
                pivot.SetParent(nyxView, false);
                pivot.localPosition = new Vector3(i == 0 ? -0.08f : 0.08f, 0.06f, 0f);
                var w = Prim(PrimitiveType.Cube, pivot, new Color(0.75f, 0.85f, 1f));
                w.localPosition = new Vector3(i == 0 ? -0.35f : 0.35f, 0f, 0f);
                w.localScale = new Vector3(0.7f, 0.02f, 0.16f);
                wings.Add(pivot);
            }
            nyxRenderers.AddRange(nyxView.GetComponentsInChildren<Renderer>());
            AddNyxLight();
        }

        void AddNyxLight()
        {
            nyxLight = new GameObject("Nyx glow").AddComponent<Light>();
            nyxLight.type = LightType.Point;
            nyxLight.color = new Color(0.82f, 0.76f, 1f);   // soft lavender: the old purple turned the bark pink
            nyxLight.range = 7f;
            nyxLight.intensity = 2f;
            nyxLight.transform.SetParent(nyxView, false);
        }

        void MakeView(Obj3D o)
        {
            if (Lava && MakeLavaView(o)) return;
            if (River && MakeRiverView(o)) return;
            if (Sky && MakeSkyView(o)) return;
            if (Climb && MakeClimbView(o)) return;
            switch (o.kind)
            {
                case Obj3DKind.Root:
                {
                    float cx = TunnelPath.X(o.z) + o.nx * o.offset, cy = TunnelPath.Y(o.z) + o.ny * o.offset;
                    var dir = new Vector3(Mathf.Cos(o.angle), -Mathf.Sin(o.angle), 0f);
                    float thick = tuning.rootHalfWidth * 2f / S;
                    var t = Model(hollow, "Root", transform);
                    if (t != null)
                    {
                        t.rotation = Quaternion.FromToRotation(Vector3.right, dir);
                        t.localScale = new Vector3(tuning.radius * 2.3f / S, thick * 1.1f, thick * 1.1f);
                    }
                    else
                    {
                        t = Prim(PrimitiveType.Cylinder, transform, new Color(0.35f, 0.24f, 0.14f));
                        t.rotation = Quaternion.FromToRotation(Vector3.up, dir);
                        t.localScale = new Vector3(thick, tuning.radius * 1.1f / S, thick);
                    }
                    t.position = U(cx, cy, o.z);
                    o.view = t;
                    break;
                }
                case Obj3DKind.Fork:
                {
                    // The divider follows the tunnel's curve in short slabs.
                    var holder = new GameObject("Fork").transform; holder.SetParent(transform, false);
                    float R = tuning.radius * 1.05f;
                    for (float z = o.z; z < o.z1; z += 40f)
                    {
                        float zm = Mathf.Min(z + 20f, o.z1), depth = Mathf.Min(40f, o.z1 - z);
                        var w = Model(hollow, "ForkWall", holder) ?? Prim(PrimitiveType.Cube, holder, new Color(0.42f, 0.27f, 0.15f));
                        w.position = U(TunnelPath.X(zm), TunnelPath.Y(zm), zm) + (w.childCount > 0 ? new Vector3(0f, -R / S, 0f) : Vector3.zero);
                        w.localScale = new Vector3(20f / S, R * 2f / S, depth / S + 0.02f);
                        if (!o.axisX) w.RotateAround(U(TunnelPath.X(zm), TunnelPath.Y(zm), zm), Vector3.forward, 90f);
                    }
                    o.view = holder;
                    break;
                }
                case Obj3DKind.Chest:
                {
                    var t = Model(hollow, "Chest", transform) ?? Prim(PrimitiveType.Cube, transform, new Color(0.8f, 0.55f, 0.2f));
                    t.localScale = Vector3.one * 0.45f;
                    t.position = U(o.x, o.y + 4f, o.z);
                    fx.Glow(t, new Color(1f, 0.85f, 0.45f) * 0.6f, 2.2f).transform.localPosition = new Vector3(0f, 0.4f, -0.3f);
                    o.view = t;
                    break;
                }
                case Obj3DKind.Thorn:
                {
                    var t = Model(hollow, "ThornBall", transform) ?? Prim(PrimitiveType.Sphere, transform, new Color(0.25f, 0.18f, 0.25f));
                    t.localScale = Vector3.one * 0.85f;
                    t.position = U(o.x, o.y, o.z);
                    o.view = t;
                    break;
                }
                case Obj3DKind.Ring when hollow != null && hollow.Get("GoldRing") != null:
                {
                    var t = Model(hollow, "GoldRing", transform);
                    t.localScale = Vector3.one * (tuning.ringRadius / S);
                    t.position = U(o.x, o.y, o.z);
                    o.view = t;
                    break;
                }
                case Obj3DKind.Ring:
                {
                    var go = new GameObject("Ring");
                    go.AddComponent<MeshFilter>().sharedMesh = ringMesh;
                    go.AddComponent<MeshRenderer>().sharedMaterial = ringMaterial;
                    go.transform.SetParent(transform, false);
                    go.transform.position = U(o.x, o.y, o.z);
                    o.view = go.transform;
                    break;
                }
                case Obj3DKind.Target when forest != null && forest.Get("Wasp") != null:
                {
                    var t = Model(forest, "Wasp", transform);
                    t.localScale = Vector3.one * 0.9f;
                    t.rotation = Quaternion.Euler(0f, 90f, 0f);   // facing Nyx, back up the tunnel
                    t.position = U(o.x, o.y, o.z);
                    o.view = t;
                    break;
                }
                case Obj3DKind.Target:
                {
                    var t = Prim(PrimitiveType.Sphere, transform, Color.white);
                    t.GetComponent<Renderer>().sharedMaterial = targetMaterial;
                    t.localScale = Vector3.one * 0.45f;
                    t.position = U(o.x, o.y, o.z);
                    for (int s2 = -1; s2 <= 1; s2 += 2)
                    {
                        var w = Prim(PrimitiveType.Cube, t, new Color(0.85f, 0.95f, 1f));
                        w.localPosition = new Vector3(0.7f * s2, 0.2f, 0f);
                        w.localScale = new Vector3(0.9f, 0.05f, 0.5f);
                        w.localRotation = Quaternion.Euler(0f, 0f, 20f * s2);
                    }
                    o.view = t;
                    break;
                }
                default:
                {
                    var mt = Model(forest, o.golden ? "MothGold" : "Moth", transform);
                    if (mt != null) { mt.localScale = Vector3.one * 0.55f; mt.position = U(o.x, o.y, o.z); o.view = mt; break; }
                    var t = Prim(PrimitiveType.Sphere, transform, o.golden ? new Color(1f, 0.85f, 0.2f) : new Color(0.6f, 0.8f, 1f));
                    t.localScale = Vector3.one * 0.25f;
                    t.position = U(o.x, o.y, o.z);
                    o.view = t;
                    break;
                }
            }
        }

        void MakeShotView(NyxFlight3D.Shot sh)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            var col = go.GetComponent<Collider>(); if (col != null) Destroy(col);
            go.GetComponent<Renderer>().sharedMaterial = shotMaterial;
            go.transform.SetParent(transform, false);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // long axis down the tunnel
            go.transform.localScale = new Vector3(0.12f, 0.45f, 0.12f);
            go.transform.position = U(sh.x, sh.y, sh.z);
            sh.view = go.transform;
        }

        // ---------------------------------------------------------------- loop

        bool god, autopilot;

        /// <summary>Editor test bot: steers for the next chest (good path) or ring, which the builder always puts on the safe side.</summary>
        void AutoSteer()
        {
            if (Climb) { AutoClimb(); return; }
            float pz = sim.CamZ + tuning.nyxDistance;
            Obj3D best = null;
            foreach (var o in sim.Objects)
            {
                if (o.done || o.z < pz) continue;
                bool ok = o.kind == Obj3DKind.Ring || (o.kind == Obj3DKind.Chest && o.z - pz < 700f)
                          || (o.kind == Obj3DKind.Orb && !sim.Carry) || (o.kind == Obj3DKind.Lantern && sim.Carry);
                if (!ok) continue;
                bool pri = o.kind == Obj3DKind.Chest || o.kind == Obj3DKind.Orb || o.kind == Obj3DKind.Lantern, bpri = best != null && (best.kind == Obj3DKind.Chest || best.kind == Obj3DKind.Orb || best.kind == Obj3DKind.Lantern);
                if (best == null || (pri && !bpri && o.z - pz < 700f) || (pri == bpri && o.z < best.z)) best = o;
            }
            if (best == null) return;
            if (Sky)
            {
                float hs = NyxFlight3D.SkyCanopyY - best.y;
                sim.SetOffset((best.x - NyxFlight3D.SkyX(best.z)) / 95f * 42f, (1f - (hs - 14f) / 104f) * 84f - 42f);
                return;
            }
            if (River)
            {
                float h = NyxFlight3D.RiverWaterY - best.y;
                sim.SetOffset((best.x - NyxFlight3D.RiverX(best.z)) / 78f * 42f, (1f - (h - 8f) / 72f) * 84f - 42f);
                return;
            }
            sim.SetOffset(best.x - TunnelPath.X(best.z), best.y - TunnelPath.Y(best.z));
        }

        void Update()
        {
#if UNITY_EDITOR
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.gKey.wasPressedThisFrame) { god = !god; Toast(god ? "No damage (G)" : "Damage on"); }
            if (kb != null && kb.bKey.wasPressedThisFrame) { autopilot = !autopilot; Toast(autopilot ? "Autopilot (B)" : "Autopilot off"); }
            if (kb != null && !HubSession.FromHub && (kb.digit1Key.wasPressedThisFrame || kb.digit2Key.wasPressedThisFrame || kb.digit3Key.wasPressedThisFrame || kb.digit4Key.wasPressedThisFrame || kb.digit6Key.wasPressedThisFrame || kb.digit7Key.wasPressedThisFrame || kb.digit8Key.wasPressedThisFrame))
            { BossChase.Active = false; testTheme = kb.digit8Key.wasPressedThisFrame ? 6 : kb.digit7Key.wasPressedThisFrame ? 5 : kb.digit6Key.wasPressedThisFrame ? 4 : kb.digit4Key.wasPressedThisFrame ? 3 : kb.digit3Key.wasPressedThisFrame ? 2 : kb.digit2Key.wasPressedThisFrame ? 1 : 0; SceneManager.LoadScene(SceneManager.GetActiveScene().name); return; }
            if (kb != null && !HubSession.FromHub && (kb.digit5Key.wasPressedThisFrame || kb.digit9Key.wasPressedThisFrame))
            { BossChase.Active = true; BossChase.Drake = kb.digit9Key.wasPressedThisFrame; BossChase.HP = BossChase.Drake ? 33 : 24; BossChase.Lives = 3; BossChase.Moths = 0; BossChase.TestBoss = true; SceneManager.LoadScene(SceneManager.GetActiveScene().name); return; }
#endif
            input.Poll(Time.deltaTime);
            if (autopilot && phase == Phase.Playing) AutoSteer();
            if (phase != Phase.Playing)
            {
                if (input.AnyPress) { if (OwlChase) { BossChase.Abort(); return; } Restart(); }
                SyncViews();
                return;
            }
            accumulator += Mathf.Min(Time.deltaTime, 0.1f);
            while (accumulator >= Dt && phase == Phase.Playing)
            {
                SimStep();
                accumulator -= Dt;
            }
            SyncViews();
        }

        void SimStep()
        {
            if (invincible > 0) invincible--;
            if (flash > 0f) flash -= Dt;
            hits.Clear(); got.Clear(); killed.Clear();
            if (River) StepRiverViews();
            if (Sky) StepSkyViews();
            if (Climb) StepClimbViews();
            fire.Held = input.FireHeld && !OpenAir;
            if (input.FirePressed && !OpenAir) fire.TryFire(0f, 0f);
            input.ConsumeEvents();
            fire.Step(0f, 0f, float.MaxValue);
            for (int i = 0; i < fire.Shots.Count; i++) sim.FireShot(); // each FIRE shot becomes a 3D shot
            fire.Shots.Clear();
            sim.Step(hits, got);
            bool burned = Throat && StepThroatLava();
            sim.StepShots(killed);
            foreach (var o in killed)
            {
                targetsHit++; moths += 2;
                fx.Play("Pop", 0.7f, 0.1f); if (o.view != null) fx.Burst(o.view.position, new Color(1f, 0.85f, 0.3f), 14, 3f, 0.12f, 0.5f);
                if (o.view != null) o.view.gameObject.SetActive(false);
            }
            foreach (var o in got)
            {
                if (Lava && LavaGot(o)) continue;
                if (o.kind == Obj3DKind.Chest) { moths += 12; Toast("💎 SECRET PATH! +12"); fx.Play("Chime", 0.9f, 0f); }
                else moths += o.kind == Obj3DKind.Ring ? sim.RingValue(o) : (o.golden ? 3 : 1);
                if (o.kind == Obj3DKind.Ring && sim.RingValue(o) > 1) Toast("GATE +2");
                if (o.kind == Obj3DKind.Ring && OwlChase) LightStrike();
                if (o.kind == Obj3DKind.Ring) fx.Play("Star", 0.6f, 0.05f); else if (o.kind == Obj3DKind.Moth) fx.Play(o.golden ? "MothGold" : "Moth", 0.6f, 0.05f);
                if (o.view != null) fx.Burst(o.view.position, o.kind == Obj3DKind.Ring ? new Color(1f, 0.85f, 0.3f) : new Color(0.7f, 0.85f, 1f), o.kind == Obj3DKind.Chest ? 30 : 10, 2.5f, 0.1f, 0.5f);
                if (o.view != null) o.view.gameObject.SetActive(false);
            }
            if (burned) hits.Add(null);
            if (hits.Count > 0 && invincible <= 0 && god) invincible = tuning.invincibleFrames;
            if (hits.Count > 0 && invincible <= 0)
            {
                if (Lava) LavaHit();
                flash = 0.45f; fx.Play("Hurt", 0.85f, 0.02f);
                if (OpenAir) { fx.Play("Pop", 0.6f, 0.2f); fx.Burst(nyxView.position, new Color(0.85f, 0.95f, 1f), 24, 3.5f, 0.12f, 0.7f); }
                lives--;
                invincible = tuning.invincibleFrames;
                if (lives <= 0) { phase = Phase.GameOver; fx.Play("GameOver", 0.9f, 0f); fx.StopMusic(0.8f); return; }
            }
            frames++;
            sim.Progress = Mathf.Min(1f, frames / (LevelSeconds * 60f));
            if (OwlChase) { StepChase(); return; }
            if (sim.Progress >= 1f)
            {
                phase = Phase.Cleared; fx.Play("LevelClear", 0.9f, 0f); fx.StopMusic(1.2f);
                GameState.AddMoths(moths);
                GameState.RecordLevel(level != null ? level.id : "test_3d", sim.Rings * 100, 0, moths);
                GameState.Save();
            }
        }

        void SyncViews()
        {
            // HTML f3P: focal length = 1.15 x screen width, horizon at 44% from the top.
            float H = Screen.height, W = Screen.width, f = W * tuning.focalWidthMultiplier, n = 0.1f;
            float top = H * tuning.horizonFraction / f * n, bottom = -H * (1f - tuning.horizonFraction) / f * n, half = W * 0.5f / f * n;
            cam.projectionMatrix = Matrix4x4.Frustum(-half, half, bottom, top, n, 200f);
            cam.transform.SetPositionAndRotation(U(sim.CamX, sim.CamY, sim.CamZ), Quaternion.identity);

            nyxView.position = U(sim.PX, sim.PY, sim.CamZ + tuning.nyxDistance);
            nyxView.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(-sim.VX * 0.12f, -35f, 35f));
            float flap = Mathf.Sin(Time.time * 40f) * 30f;
            for (int i = 0; i < wings.Count; i++) wings[i].localRotation = Quaternion.Euler(0f, 0f, i == 0 ? flap : -flap);
            bool visible = invincible == 0 || (invincible / 4) % 2 == 0;
            foreach (var r in nyxRenderers) r.enabled = visible;
            foreach (var sh in sim.Shots) if (sh.view != null) sh.view.position = U(sh.x, sh.y, sh.z);
            float tt = Time.time;
            foreach (var o in sim.Objects)
            {
                if (o.view == null) continue;
                if (o.kind == Obj3DKind.Ring) o.view.localRotation = Quaternion.Euler(0f, 0f, tt * 40f);
                else if (o.kind == Obj3DKind.Moth) o.view.localRotation = Quaternion.Euler(0f, Mathf.Sin(tt * 3f + o.z) * 25f, 0f);
                else if (o.kind == Obj3DKind.Thorn) o.view.localRotation = Quaternion.Euler(tt * 30f, tt * 50f, 0f);
                else if (o.kind == Obj3DKind.Chest) o.view.localRotation = Quaternion.Euler(0f, Mathf.Sin(tt * 2f) * 20f, 0f);
            }
            for (int i = 0; i < fireflies.Count; i += 3) fireflies[i].localScale = Vector3.one * (0.04f + 0.03f * Mathf.Abs(Mathf.Sin(tt * 3f + i)));
            nyxLight.intensity = flash > 0f ? 5f : 2f;
            nyxLight.color = flash > 0f ? new Color(1f, 0.3f, 0.2f) : new Color(0.82f, 0.76f, 1f);
            if (Climb) SyncClimbViews();
            SyncLava();
            SyncChase();
        }

        // ---------------------------------------------------------------- HUD

        Rect NextButtonGui => new Rect(Screen.width / UiScale - 120, 40, 104, 30);
        // FIRE button at the same spot as side-scroll: (W-66, H-150), touch radius 48.
        Vector2 FireCenterScreen => new Vector2(Screen.width - 66f * UiScale, 150f * UiScale);
        bool OnFireButton(Vector2 p) => Vector2.Distance(p, FireCenterScreen) < 48f * UiScale;

        bool OnHudButton(Vector2 screenPos)
        {
            float s = UiScale;
            var g = new Vector2(screenPos.x / s, (Screen.height - screenPos.y) / s);
            return NextButtonGui.Contains(g);
        }

        GUIStyle label, big, center;

        void OnGUI()
        {
            float s = UiScale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
                label.normal.textColor = new Color(0.9f, 0.95f, 0.85f);
                big = new GUIStyle(label) { fontSize = 30, alignment = TextAnchor.MiddleCenter, richText = true };
                center = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
            }
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s, h = tuning.referenceScreenHeight;
            string name = OwlChase ? ChaseName : Ash && (level == null || level.theme != "ashsky") ? "Ashstorm Canyon" : Magma && (level == null || level.theme != "magmariver") ? "Magma River" : Lava && (level == null || level.theme != "lavatube") ? "Lava Tube Run" : Climb && (level == null || level.theme != "climb") ? "Giant Tree Climb" : Sky && (level == null || (level.theme != "sky" && level.theme != "ashsky")) ? "Treetop Sky Race" : River && (level == null || (level.theme != "river" && level.theme != "magmariver")) ? "River Rapids" : level != null ? level.displayName : "3D Flight Test";
            int secs = Mathf.Max(0, Mathf.CeilToInt(LevelSeconds - frames / 60f));
            GUI.Label(new Rect(16, 40, 320, 24), name.ToUpperInvariant(), label);
            GUI.Label(new Rect(16, 62, 360, 24), $"{secs}s   Lives {lives}   Rings {sim.Rings}   Moths {moths}", label);
            GUI.Label(new Rect(16, 84, 360, 24), $"Saved moths {GameState.Data.wallet.moths}", label);
            if (HubSession.FromHub) { if (GUI.Button(NextButtonGui, "◀ HUB")) HubSession.ReturnToHub(); }
            else if (GUI.Button(NextButtonGui, "HUB TEST ▶")) SceneManager.LoadScene(NextScene);
            if (!OpenAir) {
            GUI.Label(new Rect(16, 106, 360, 24), Lava ? $"Bats hit {targetsHit}   🏮 {sim.Lit} lit{(sim.Carry ? "  🔥 carrying an ember" : "")}" : $"Bugs hit {targetsHit}", label);
            GUI.Box(new Rect(16, 130, 120, 10), GUIContent.none);
            var prevC = GUI.color;
            GUI.color = fire.Overheated ? Color.red : Color.Lerp(Color.cyan, new Color(1f, 0.5f, 0f), fire.Heat);
            GUI.DrawTexture(new Rect(16, 130, 120 * fire.Heat, 10), Texture2D.whiteTexture);
            GUI.color = fire.Overheated ? new Color(1f, 0.4f, 0.4f, 0.9f) : new Color(1f, 1f, 1f, 0.85f);
            GUI.Box(new Rect(w - 66 - 34, h - 150 - 34, 68, 68), fire.Overheated ? "HOT" : "FIRE");
            GUI.color = prevC;
            }

            if (input.Dragging)
            {
                var o = new Vector2(input.DragOrigin.x / s, (Screen.height - input.DragOrigin.y) / s);
                var k = new Vector2(input.DragNow.x / s, (Screen.height - input.DragNow.y) / s);
                GUI.Box(new Rect(o.x - 40, o.y - 40, 80, 80), GUIContent.none);
                GUI.Box(new Rect(k.x - 16, k.y - 16, 32, 32), GUIContent.none);
            }
            if (phase == Phase.Playing && frames < 240) GUI.Label(new Rect(0, h * 0.7f, w, 30), Throat ? "Drag to steer · rings strike the Drake and hold the lava back" : "Drag to steer · fly through rings · FIRE at the bugs", center);
            ChaseGUI(w);
            if (toastT > 0f) { if (Event.current.type == EventType.Repaint) toastT -= Time.deltaTime; GUI.Label(new Rect(0, h * 0.2f, w, 30), toast, center); }
            if (phase != Phase.Playing) { var pc = GUI.color; GUI.color = new Color(0f, 0f, 0f, 0.55f); GUI.DrawTexture(new Rect(0, h * 0.4f - 10, w, 100), Texture2D.whiteTexture); GUI.color = pc; }
            if (phase == Phase.Cleared) GUI.Label(new Rect(0, h * 0.4f, w, 80), "LEVEL CLEAR\n<size=16>tap to fly again</size>", big);
            if (phase == Phase.GameOver) GUI.Label(new Rect(0, h * 0.4f, w, 80), "GAME OVER\n<size=16>tap to try again</size>", big);
        }
    }
}
