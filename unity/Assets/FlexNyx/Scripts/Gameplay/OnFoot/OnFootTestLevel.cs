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
    public class OnFootTestLevel : MonoBehaviour
    {
        [Tooltip("Optional: name shown in the HUD.")]
        public LevelData level;
        [System.NonSerialized] public OnFootTuning tuning = new OnFootTuning();
        public int startingLives = 3;
        public string[] chunks = { "pit", "beetle", "step", "float", "vine", "crates", "mover", "thorn", "log", "pit", "beetle", "float", "beetle" };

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
            if (FindAnyObjectByType<Light>() == null)
            {
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional; sun.intensity = 1.2f; sun.color = new Color(1f, 0.96f, 0.88f);
                sun.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
                sun.transform.SetParent(transform, false);
                RenderSettings.ambientLight = new Color(0.28f, 0.36f, 0.3f);
            }
            BuildFlexAndNyx();
            StartLevel(resetLives: true);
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
            mainCam.backgroundColor = new Color(0.08f, 0.16f, 0.12f);
            mainCam.nearClipPlane = 0.3f;
            mainCam.farClipPlane = 200f;
        }

        float CamDistance => (H / Ppu / 2f) / Mathf.Tan(mainCam.fieldOfView * 0.5f * Mathf.Deg2Rad);

        void StartLevel(bool resetLives)
        {
            if (levelRoot != null) Destroy(levelRoot.gameObject);
            crateViews.Clear(); beetleViews.Clear(); mothViews.Clear(); moverViews.Clear();
            foreach (var b in bolts) Destroy(b.view.gameObject);
            foreach (var s in snacks) Destroy(s.view.gameObject);
            bolts.Clear(); snacks.Clear(); diving = null;

            map = OnFootMap.Build(chunks, tuning, practicePyramid: true);
            if (map.skipped.Count > 0) Debug.LogWarning("[Flex & Nyx] On-foot test skipped unknown chunks: " + string.Join(", ", map.skipped));
            flex.Reset(map);
            flex.CrateBroken = OnCrateBroken;
            BuildLevelViews();

            if (resetLives) { lives = startingLives; moths = 0; }
            feed = 0; invincible = 0; fireCooldown = 0f;
            timeLeft = tuning.levelTime;
            screenW = H * mainCam.aspect;
            cam = 0f; camY = 0f;
            nyxX = flex.X; nyxY = flex.Y - 140f;
            accumulator = 0f;
            phase = Phase.Playing;
        }

        Transform Prim(PrimitiveType type, Transform parent, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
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
                // Ground and ledges reach far below the screen in the HTML game; draw only the top part.
                float h = Mathf.Min(s.h, s.kind == SolidKind.Ground || s.kind == SolidKind.Ledge || s.kind == SolidKind.Wall ? 400f : s.h);
                Color c;
                switch (s.kind)
                {
                    case SolidKind.Ground: c = new Color(0.30f, 0.22f, 0.13f); break;
                    case SolidKind.Block: c = new Color(0.55f, 0.45f, 0.3f); break;
                    case SolidKind.Crate: c = new Color(0.66f, 0.45f, 0.24f); break;
                    case SolidKind.Wall: c = new Color(0.25f, 0.3f, 0.2f); break;
                    case SolidKind.Log: c = new Color(0.42f, 0.28f, 0.16f); break;
                    case SolidKind.Rock: c = new Color(0.45f, 0.45f, 0.48f); break;
                    default: c = new Color(0.36f, 0.3f, 0.2f); break;
                }
                var v = Box(levelRoot, s.x, s.y, s.w, h, s.kind == SolidKind.Ground ? 2f : 0.6f, c);
                if (s.kind == SolidKind.Ground)
                {
                    var grass = Box(levelRoot, s.x, s.y - 4f, s.w, 10f, 2.05f, new Color(0.25f, 0.55f, 0.2f));
                    grass.SetParent(v, true);
                }
                if (s.kind == SolidKind.Crate) crateViews[s] = v;
            }
            foreach (var o in map.oneWays) Box(levelRoot, o.x, o.y, o.w, 14f, 0.6f, new Color(0.35f, 0.6f, 0.3f));
            foreach (var vn in map.vines)
            {
                var leaves = Box(levelRoot, vn.x - 6f, vn.y0, 10f, vn.y1 - vn.y0, 0.7f, new Color(0.2f, 0.75f, 0.25f));
                leaves.position += new Vector3(0f, 0f, -0.05f);
            }
            foreach (var t in map.thorns)
            {
                int n = Mathf.Max(2, Mathf.RoundToInt(t.w / 14f));
                for (int i = 0; i < n; i++)
                {
                    var spike = Prim(PrimitiveType.Cube, levelRoot, new Color(0.7f, 0.15f, 0.2f));
                    spike.localScale = new Vector3(0.1f, 0.1f, 0.3f);
                    spike.rotation = Quaternion.Euler(0f, 0f, 45f);
                    spike.position = ToWorld(t.x + (i + 0.5f) * t.w / n, t.y - 8f);
                }
            }
            foreach (var m in map.movers) moverViews[m] = Box(levelRoot, m.x, m.y, m.w, 12f, 0.6f, new Color(0.4f, 0.75f, 0.3f));
            foreach (var b in map.beetles)
            {
                var v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.15f, 0.45f, 0.3f));
                v.localScale = new Vector3(0.4f, 0.26f, 0.3f);
                beetleViews[b] = v;
            }
            foreach (var mo in map.moths)
            {
                var v = Prim(PrimitiveType.Sphere, levelRoot, mo.golden ? new Color(1f, 0.85f, 0.2f) : new Color(0.55f, 0.75f, 1f));
                v.localScale = Vector3.one * 0.14f;
                v.position = ToWorld(mo.x, mo.y);
                mothViews[mo] = v;
            }
            // Goal flag.
            Box(levelRoot, map.goalX, map.groundY - 220f, 8f, 220f, 0.1f, new Color(0.9f, 0.9f, 0.9f));
            Box(levelRoot, map.goalX + 8f, map.groundY - 220f, 60f, 36f, 0.05f, new Color(0.6f, 0.3f, 0.9f));
            // Far hills for depth.
            for (int i = 0; i < 14; i++)
            {
                var hill = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.12f, 0.3f, 0.16f));
                float size = 4f + (i * 37 % 5);
                hill.localScale = new Vector3(size * 1.6f, size, 1f);
                hill.position = new Vector3(i * 9f, -1.5f + size * 0.2f, 10f + (i % 3) * 4f);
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
                bool tapped = false;
                foreach (var e in input.JumpEvents) if (e) tapped = true;
                input.ConsumeEvents();
                if (tapped) StartLevel(resetLives: phase == Phase.GameOver);
                return;
            }

            if (invincible > 0) invincible--;
            if (toastT > 0f) toastT -= Dt;

            foreach (var press in input.JumpEvents) { if (press) flex.Press(); else flex.Release(); }
            bool firePressed = input.FirePressed, fireHeld = input.FireHeld;
            input.ConsumeEvents();

            bool fell = flex.Step(input.Stick);
            if (fell)
            {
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
                Toast("GOAL!  Time bonus +" + Mathf.FloorToInt(timeLeft) * 5);
                GameState.AddMoths(moths);
                GameState.RecordLevel(level != null ? level.id : "test_foot", Mathf.FloorToInt(timeLeft) * 50, 0, moths);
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
            foreach (var t in map.thorns)
            {
                if (hx1 > t.x + 4f && hx0 < t.x + t.w - 4f && hy1 > t.y - 24f && flex.Carry <= 0f)
                {
                    if (Hurt() && phase != Phase.Playing) return;
                }
            }
        }

        void Defeat(Beetle b, string msg)
        {
            b.alive = false;
            moths += 2;
            Toast(msg);
            var sn = new Snack { x = b.x, y = b.y - 26f, vy = -160f };
            sn.view = Prim(PrimitiveType.Sphere, transform, new Color(0.9f, 0.8f, 0.4f));
            sn.view.localScale = Vector3.one * 0.09f;
            snacks.Add(sn);
        }

        void OnCrateBroken(Solid c)
        {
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
                    if (feed >= tuning.snacksPerOneUp) { feed = 0; lives++; Toast("Nyx made you a 1-UP! +1 Life"); }
                }
            }
            if (flex.Carry > 0f) { tx = flex.X; ty = flex.Y - 62f; lx = ly = 0.3f; }
            nyxX += (tx - nyxX) * lx;
            nyxY += (ty - nyxY) * ly;
        }

        bool Hurt()
        {
            if (invincible > 0 || phase != Phase.Playing) return false;
            lives--;
            invincible = tuning.invincibleFrames;
            if (lives <= 0) phase = Phase.GameOver;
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
                if (kv.Key.alive) kv.Value.position = ToWorld(kv.Key.x, kv.Key.y - 12f);
            }
            foreach (var kv in moverViews) kv.Value.position = ToWorld(kv.Key.x + kv.Key.w / 2f, kv.Key.y + 6f);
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

            string name = level != null ? level.displayName : "On-Foot Test";
            int secs = Mathf.Max(0, Mathf.CeilToInt(timeLeft));
            GUI.Label(new Rect(16, 40, 320, 24), name.ToUpperInvariant(), label);
            GUI.Label(new Rect(16, 62, 360, 24), $"{secs / 60}:{secs % 60:00}   Lives {lives}   Moths {moths}   Nyx {feed}/{tuning.snacksPerOneUp}", label);
            GUI.Label(new Rect(16, 84, 360, 24), $"Saved moths {GameState.Data.wallet.moths}", label);

            if (HubSession.FromHub) { if (GUI.Button(new Rect(w - 120, 40, 104, 30), "◀ HUB")) HubSession.ReturnToHub(); }
            else if (GUI.Button(new Rect(w - 120, 40, 104, 30), "3D TEST ▶")) SceneManager.LoadScene(OtherTestScene);

            // Joystick (drawn where the thumb is).
            if (input.StickActive)
            {
                var o = new Vector2(input.StickOrigin.x / s, (Screen.height - input.StickOrigin.y) / s);
                var k = new Vector2(input.StickKnob.x / s, (Screen.height - input.StickKnob.y) / s);
                float r = tuning.stickRadius;
                GUI.Box(new Rect(o.x - r, o.y - r, r * 2, r * 2), GUIContent.none);
                GUI.Box(new Rect(k.x - 18, k.y - 18, 36, 36), GUIContent.none, box);
            }
            else GUI.Label(new Rect(16, H - 120, w * tuning.stickZoneFraction, 30), "◀ ▶ move here", center);
            GUI.Label(new Rect(w * 0.55f, H - 120, w * 0.4f, 30), "tap = hop · hold = jump", center);

            float fx = w - 70f, fy = H - 214f;
            GUI.Box(new Rect(fx - 32, fy - 32, 64, 64), "FIRE", box);

            if (toastT > 0f) GUI.Label(new Rect(0, 110, w, 30), toast, center);
            if (phase == Phase.Goal) GUI.Label(new Rect(0, H * 0.4f, w, 80), "GOAL!\n<size=16>tap jump to play again</size>", big);
            if (phase == Phase.GameOver) GUI.Label(new Rect(0, H * 0.4f, w, 80), "GAME OVER\n<size=16>tap jump to try again</size>", big);
        }
    }
}
