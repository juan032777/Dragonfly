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
    public class Flight3DTestLevel : MonoBehaviour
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

        float S => tuning.unitsPerUnity;
        float LevelSeconds => level != null && level.durationSeconds > 0f ? level.durationSeconds : tuning.levelSeconds;
        float UiScale => Screen.height / tuning.referenceScreenHeight;
        Vector3 U(float x, float y, float z) => new Vector3(x / S, -y / S, z / S);

        void Awake()
        {
            level = HubSession.LevelOr(level); // the level picked in the hub, if we came from there
            Application.targetFrameRate = 60;
            sim = new NyxFlight3D(tuning)
            {
                Spawned = MakeView, Removed = o => { if (o.view != null) Destroy(o.view.gameObject); },
                ShotSpawned = MakeShotView, ShotRemoved = sh => { if (sh.view != null) Destroy(sh.view.gameObject); },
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
            RenderSettings.ambientLight = new Color(0.35f, 0.3f, 0.25f);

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
            BuildTunnel();
            BuildNyx();
            Restart();
        }

        void Restart()
        {
            sim.Reset(seed++);
            fire.Reset(); targetsHit = 0;
            frames = 0; lives = startingLives; moths = 0; invincible = 0; flash = 0f; accumulator = 0f;
            phase = Phase.Playing;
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
            go.GetComponent<Renderer>().material.color = new Color(0x6c / 255f, 0x46 / 255f, 0x28 / 255f);
            go.transform.SetParent(transform, false);
            tunnelView = go.transform;
        }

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
            nyxLight.color = new Color(190 / 255f, 120 / 255f, 255 / 255f);
            nyxLight.range = 9f;
            nyxLight.intensity = 3f;
            nyxLight.transform.SetParent(nyxView, false);
        }

        void MakeView(Obj3D o)
        {
            switch (o.kind)
            {
                case Obj3DKind.Root:
                {
                    var t = Prim(PrimitiveType.Cylinder, transform, new Color(0.35f, 0.24f, 0.14f));
                    float cx = TunnelPath.X(o.z) + o.nx * o.offset, cy = TunnelPath.Y(o.z) + o.ny * o.offset;
                    t.position = U(cx, cy, o.z);
                    var dir = new Vector3(Mathf.Cos(o.angle), -Mathf.Sin(o.angle), 0f);
                    t.rotation = Quaternion.FromToRotation(Vector3.up, dir);
                    float thick = tuning.rootHalfWidth * 2f / S;
                    t.localScale = new Vector3(thick, tuning.radius * 1.1f / S, thick);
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

        void Update()
        {
            input.Poll(Time.deltaTime);
            if (phase != Phase.Playing)
            {
                if (input.AnyPress) Restart();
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
            fire.Held = input.FireHeld;
            if (input.FirePressed) fire.TryFire(0f, 0f);
            input.ConsumeEvents();
            fire.Step(0f, 0f, float.MaxValue);
            for (int i = 0; i < fire.Shots.Count; i++) sim.FireShot(); // each FIRE shot becomes a 3D shot
            fire.Shots.Clear();
            sim.Step(hits, got);
            sim.StepShots(killed);
            foreach (var o in killed)
            {
                targetsHit++; moths += 2;
                if (o.view != null) o.view.gameObject.SetActive(false);
            }
            foreach (var o in got)
            {
                moths += o.kind == Obj3DKind.Ring ? 1 : (o.golden ? 3 : 1);
                if (o.view != null) o.view.gameObject.SetActive(false);
            }
            if (hits.Count > 0 && invincible <= 0)
            {
                flash = 0.45f;
                lives--;
                invincible = tuning.invincibleFrames;
                if (lives <= 0) { phase = Phase.GameOver; return; }
            }
            frames++;
            sim.Progress = Mathf.Min(1f, frames / (LevelSeconds * 60f));
            if (sim.Progress >= 1f)
            {
                phase = Phase.Cleared;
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
            nyxLight.intensity = flash > 0f ? 6f : 3f;
            nyxLight.color = flash > 0f ? new Color(1f, 0.3f, 0.2f) : new Color(190 / 255f, 120 / 255f, 1f);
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
            string name = level != null ? level.displayName : "3D Flight Test";
            int secs = Mathf.Max(0, Mathf.CeilToInt(LevelSeconds - frames / 60f));
            GUI.Label(new Rect(16, 40, 320, 24), name.ToUpperInvariant(), label);
            GUI.Label(new Rect(16, 62, 360, 24), $"{secs}s   Lives {lives}   Rings {sim.Rings}   Moths {moths}", label);
            GUI.Label(new Rect(16, 84, 360, 24), $"Saved moths {GameState.Data.wallet.moths}", label);
            if (HubSession.FromHub) { if (GUI.Button(NextButtonGui, "◀ HUB")) HubSession.ReturnToHub(); }
            else if (GUI.Button(NextButtonGui, "HUB TEST ▶")) SceneManager.LoadScene(NextScene);
            GUI.Label(new Rect(16, 106, 360, 24), $"Bugs hit {targetsHit}", label);
            GUI.Box(new Rect(16, 130, 120, 10), GUIContent.none);
            var prevC = GUI.color;
            GUI.color = fire.Overheated ? Color.red : Color.Lerp(Color.cyan, new Color(1f, 0.5f, 0f), fire.Heat);
            GUI.DrawTexture(new Rect(16, 130, 120 * fire.Heat, 10), Texture2D.whiteTexture);
            GUI.color = fire.Overheated ? new Color(1f, 0.4f, 0.4f, 0.9f) : new Color(1f, 1f, 1f, 0.85f);
            GUI.Box(new Rect(w - 66 - 34, h - 150 - 34, 68, 68), fire.Overheated ? "HOT" : "FIRE");
            GUI.color = prevC;

            if (input.Dragging)
            {
                var o = new Vector2(input.DragOrigin.x / s, (Screen.height - input.DragOrigin.y) / s);
                var k = new Vector2(input.DragNow.x / s, (Screen.height - input.DragNow.y) / s);
                GUI.Box(new Rect(o.x - 40, o.y - 40, 80, 80), GUIContent.none);
                GUI.Box(new Rect(k.x - 16, k.y - 16, 32, 32), GUIContent.none);
            }
            if (phase == Phase.Playing && frames < 240) GUI.Label(new Rect(0, h * 0.7f, w, 30), "Drag to steer · fly through rings · FIRE at the bugs", center);
            if (phase == Phase.Cleared) GUI.Label(new Rect(0, h * 0.4f, w, 80), "LEVEL CLEAR\n<size=16>tap to fly again</size>", big);
            if (phase == Phase.GameOver) GUI.Label(new Rect(0, h * 0.4f, w, 80), "GAME OVER\n<size=16>tap to try again</size>", big);
        }
    }
}
