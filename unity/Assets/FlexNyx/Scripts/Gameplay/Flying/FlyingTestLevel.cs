using System.Collections.Generic;
using FlexNyx.Data;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Test level for side-scroll flying: Nyx (placeholder shapes) flaps, dives and fires
    /// with the HTML game's exact numbers. Obstacles and enemies are placeholders.
    /// Everything is built in code so the scene only needs this one component.
    /// The simulation runs at a fixed 60 steps per second, like the HTML game.
    /// </summary>
    public class FlyingTestLevel : MonoBehaviour
    {
        [Tooltip("Optional. Uses its name and duration (e1 Ancient Forest by default).")]
        public LevelData level;
        // Not saved in the scene, so the HTML numbers in FlyingTuning.cs stay the single source of truth.
        [System.NonSerialized] public FlyingTuning tuning = new FlyingTuning();
        public int startingLives = 3;

        const float StepSeconds = 1f / 60f;
        const float RefScreenHeight = 932f; // HTML layout was designed on a 932 pt tall phone

        enum Phase { Playing, Cleared, GameOver }

        class Obstacle { public float x, y, w, h; public Transform view; }
        class Enemy { public float x, y, baseY, r, t; public Transform view; }
        class Scenery { public Transform view; public float parallax; public float span; }

        Phase phase;
        float accumulator;
        int lives, score, framesLeft, obstacleTimer, obstacleInterval, enemyTimer, invincible;
        float gameW, gameH;

        NyxFlight nyx;
        FlexFire fire;
        FlyInput input;

        Camera cam;
        Transform nyxRoot, flexBody;
        CharacterRig nyxRig, flexRig;
        readonly List<Transform> wings = new List<Transform>();
        readonly List<Renderer> nyxRenderers = new List<Renderer>();
        readonly List<Obstacle> obstacles = new List<Obstacle>();
        readonly List<Enemy> enemies = new List<Enemy>();
        readonly List<Transform> shotViews = new List<Transform>();
        readonly List<Scenery> scenery = new List<Scenery>();
        Transform shotRoot, dynamicRoot;
        System.Random rng = new System.Random();

        float NyxX => gameW * tuning.nyxScreenXFraction;
        float Scroll => tuning.scrollSpeed * tuning.speedMultiplier;
        string LevelName => level != null ? level.displayName : "Flying Test";
        float LevelSeconds => level != null && level.durationSeconds > 0f ? level.durationSeconds : 80f;

        // ---------------------------------------------------------------- setup

        void Awake()
        {
            level = HubSession.LevelOr(level); // the level picked in the hub, if we came from there
            Application.targetFrameRate = 60; // phones default to 30
            nyx = new NyxFlight(tuning);
            fire = new FlexFire(tuning);
            input = new FlyInput { IsOnFireButton = OnFireButton };

            SetUpCamera();
            BuildLighting();
            BuildScenery();
            BuildNyx();
            shotRoot = new GameObject("Shots").transform;
            shotRoot.SetParent(transform, false);
            dynamicRoot = new GameObject("Obstacles+Enemies").transform;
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
            cam.transform.SetPositionAndRotation(new Vector3(0f, 0f, -dist), Quaternion.identity);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.10f, 0.07f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            UpdateWidth();
        }

        void UpdateWidth() { gameW = gameH * cam.aspect; }

        void BuildLighting()
        {
            if (FindAnyObjectByType<Light>() != null) return;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
            sun.transform.SetParent(transform, false);
            RenderSettings.ambientLight = new Color(0.25f, 0.35f, 0.3f);
        }

        void BuildScenery()
        {
            var root = new GameObject("Scenery").transform;
            root.SetParent(transform, false);

            // Ground strip along the floor.
            var ground = Prim(PrimitiveType.Cube, root, new Color(0.16f, 0.32f, 0.12f));
            ground.position = ToWorld(0f, gameH + 30f, 1f) + new Vector3(0f, 0f, 0f);
            ground.localScale = new Vector3(80f, 0.6f, 4f);

            // Distant hills and tree blobs that scroll slower than the action (depth = parallax).
            for (int layer = 0; layer < 3; layer++)
            {
                float z = 6f + layer * 6f;
                float parallax = 0.55f - layer * 0.15f;
                var col = Color.Lerp(new Color(0.10f, 0.30f, 0.12f), new Color(0.05f, 0.12f, 0.10f), layer / 2f);
                for (int i = 0; i < 7; i++)
                {
                    var blob = Prim(PrimitiveType.Sphere, root, col);
                    float size = 3f + (float)rng.NextDouble() * 3f + layer * 1.5f;
                    blob.localScale = new Vector3(size * 1.4f, size, 1f);
                    float x = -14f + i * 5f + (float)rng.NextDouble() * 2f;
                    blob.position = new Vector3(x, -gameH / tuning.pixelsPerUnit / 2f + size * 0.25f, z);
                    scenery.Add(new Scenery { view = blob, parallax = parallax, span = 35f });
                }
            }
        }

        void BuildNyx()
        {
            nyxRoot = new GameObject("Nyx").transform;
            nyxRoot.SetParent(transform, false);
            // Blender models (Art/Characters) when imported; simple shapes otherwise.
            nyxRig = CharacterRig.SpawnNyx(nyxRoot, 0.8f, Vector3.right);
            if (nyxRig != null)
            {
                flexRig = CharacterRig.SeatRider(nyxRig);
                nyxRenderers.AddRange(nyxRoot.GetComponentsInChildren<Renderer>());
                return;
            }
            var body = Prim(PrimitiveType.Capsule, nyxRoot, new Color(0.55f, 0.25f, 0.85f));
            body.localRotation = Quaternion.Euler(0f, 0f, 90f);
            body.localScale = new Vector3(0.16f, 0.32f, 0.16f);
            var head = Prim(PrimitiveType.Sphere, nyxRoot, new Color(0.65f, 0.8f, 1f));
            head.localPosition = new Vector3(0.3f, 0.02f, 0f);
            head.localScale = Vector3.one * 0.17f;
            for (int i = 0; i < 4; i++)
            {
                var pivot = new GameObject("Wing" + i).transform;
                pivot.SetParent(nyxRoot, false);
                pivot.localPosition = new Vector3(i < 2 ? 0.06f : -0.08f, 0.05f, i % 2 == 0 ? -0.05f : 0.05f);
                var wing = Prim(PrimitiveType.Cube, pivot, new Color(0.75f, 0.85f, 1f, 0.7f));
                wing.localPosition = new Vector3(0f, 0.17f, 0f);
                wing.localScale = new Vector3(0.12f, 0.34f, 0.02f);
                wings.Add(pivot);
            }
            // Flex riding on her back.
            flexBody = Prim(PrimitiveType.Capsule, nyxRoot, new Color(0.18f, 0.45f, 0.25f));
            flexBody.localPosition = new Vector3(0.02f, 0.2f, 0f);
            flexBody.localScale = new Vector3(0.09f, 0.11f, 0.09f);
            var visor = Prim(PrimitiveType.Sphere, flexBody, new Color(1f, 0.7f, 0.2f));
            visor.localPosition = new Vector3(0.4f, 0.55f, 0f);
            visor.localScale = new Vector3(0.6f, 0.4f, 0.6f);
            nyxRenderers.AddRange(nyxRoot.GetComponentsInChildren<Renderer>());
        }

        Transform Prim(PrimitiveType type, Transform parent, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col); // collisions are checked in code, like the HTML game
            go.transform.SetParent(parent, false);
            go.GetComponent<Renderer>().material.color = color;
            return go.transform;
        }

        // ---------------------------------------------------------------- loop

        void Restart()
        {
            foreach (var o in obstacles) Destroy(o.view.gameObject);
            foreach (var e in enemies) Destroy(e.view.gameObject);
            obstacles.Clear();
            enemies.Clear();
            nyx.Reset(gameH);
            fire.Reset();
            lives = startingLives;
            score = 0;
            framesLeft = Mathf.RoundToInt(LevelSeconds * 60f);
            obstacleTimer = 0;
            obstacleInterval = tuning.obstacleIntervalStart;
            enemyTimer = 0;
            invincible = 0;
            accumulator = 0f;
            phase = Phase.Playing;
        }

        void Update()
        {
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
            if (phase != Phase.Playing)
            {
                if (input.FlapPresses > 0) Restart();
                input.ConsumeEvents();
                return;
            }

            // Input -> Nyx and Flex (same order as the HTML game: touch events, then update()).
            for (int i = 0; i < input.FlapPresses; i++) nyx.Press();
            if (!input.FlapHeld && nyx.Holding) nyx.Release();
            fire.Held = input.FireHeld;
            if (input.FirePressed) fire.TryFire(NyxX, nyx.Y);
            input.ConsumeEvents();

            nyx.Step();
            fire.Step(NyxX, nyx.Y, gameW + 40f);
            framesLeft--;
            if (invincible > 0) invincible--;

            StepObstacles();
            StepEnemies();
            StepScenery();
            CheckHits();

            if (phase == Phase.Playing && framesLeft <= 0)
            {
                phase = Phase.Cleared;
                GameState.RecordLevel(level != null ? level.id : "test_fly", score, 0, 0);
                GameState.Save();
            }
        }

        void StepObstacles()
        {
            for (int i = obstacles.Count - 1; i >= 0; i--)
            {
                var o = obstacles[i];
                o.x -= Scroll;
                if (o.x + o.w < -20f) { Destroy(o.view.gameObject); obstacles.RemoveAt(i); }
            }
            obstacleTimer++;
            if (obstacleTimer >= obstacleInterval)
            {
                SpawnObstacle();
                obstacleTimer = 0;
                obstacleInterval = Mathf.Max(tuning.obstacleIntervalMin, obstacleInterval - 1);
            }
        }

        // Placeholder trunks from the top or bottom (sizes from the HTML Great Owl tree spawns).
        void SpawnObstacle()
        {
            bool bottom = rng.NextDouble() < 0.55;
            float w = 32f + (float)rng.NextDouble() * 14f;
            float h = gameH * (0.25f + (float)rng.NextDouble() * 0.18f);
            var o = new Obstacle { x = gameW + 30f, y = bottom ? gameH - h : 0f, w = w, h = h };
            var root = new GameObject("Trunk").transform;
            root.SetParent(dynamicRoot, false);
            var trunk = Prim(PrimitiveType.Cube, root, new Color(0.36f, 0.22f, 0.12f));
            trunk.localScale = new Vector3(w, h, 40f) / tuning.pixelsPerUnit;
            var cap = Prim(PrimitiveType.Sphere, root, new Color(0.2f, 0.5f, 0.18f));
            cap.localScale = new Vector3(w * 2.4f, w * 1.6f, w * 1.6f) / tuning.pixelsPerUnit;
            cap.localPosition = new Vector3(0f, (bottom ? h : -h) / 2f / tuning.pixelsPerUnit, 0f);
            o.view = root;
            obstacles.Add(o);
        }

        void StepEnemies()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                e.t += 1f;
                e.x -= Scroll * 1.3f;
                e.y = e.baseY + Mathf.Sin(e.t * 0.05f) * 30f;
                if (e.x < -40f) { Destroy(e.view.gameObject); enemies.RemoveAt(i); }
            }
            enemyTimer++;
            if (enemyTimer >= tuning.enemyInterval)
            {
                enemyTimer = 0;
                float y = gameH * (0.15f + (float)rng.NextDouble() * 0.55f);
                var e = new Enemy { x = gameW + 30f, y = y, baseY = y, r = 14f };
                e.view = Prim(PrimitiveType.Sphere, dynamicRoot, new Color(0.9f, 0.75f, 0.15f));
                e.view.localScale = Vector3.one * (e.r * 2f / tuning.pixelsPerUnit);
                enemies.Add(e);
            }

            // Flex's shots vs enemies.
            for (int s = fire.Shots.Count - 1; s >= 0; s--)
            {
                var shot = fire.Shots[s];
                for (int i = enemies.Count - 1; i >= 0; i--)
                {
                    var e = enemies[i];
                    if (Mathf.Abs(shot.x - e.x) < e.r + 6f && Mathf.Abs(shot.y - e.y) < e.r + 6f)
                    {
                        Destroy(e.view.gameObject);
                        enemies.RemoveAt(i);
                        fire.Shots.RemoveAt(s);
                        score += 10;
                        break;
                    }
                }
            }
        }

        void StepScenery()
        {
            float dx = Scroll / tuning.pixelsPerUnit;
            foreach (var s in scenery)
            {
                var p = s.view.position;
                p.x -= dx * s.parallax;
                if (p.x < -s.span / 2f) p.x += s.span;
                s.view.position = p;
            }
        }

        void CheckHits()
        {
            if (invincible > 0) return;
            if (nyx.OutOfBounds(gameH)) { Hit(); nyx.ClampInside(gameH); return; }

            float hw = tuning.hitbox.x, hh = tuning.hitbox.y;
            float hx = NyxX - hw / 2f, hy = nyx.Y - hh / 2f;
            foreach (var o in obstacles)
            {
                if (hx < o.x + o.w / 2f && hx + hw > o.x - o.w / 2f && hy < o.y + o.h && hy + hh > o.y) { Hit(); return; }
            }
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var e = enemies[i];
                if (Mathf.Abs(NyxX - e.x) < e.r + hw / 2f && Mathf.Abs(nyx.Y - e.y) < e.r + hh / 2f)
                {
                    Destroy(e.view.gameObject);
                    enemies.RemoveAt(i);
                    Hit();
                    return;
                }
            }
        }

        void Hit()
        {
            lives--;
            invincible = tuning.invincibleFrames;
            if (lives <= 0) phase = Phase.GameOver;
        }

        // ---------------------------------------------------------------- views

        Vector3 ToWorld(float x, float y, float z = 0f)
        {
            float ppu = tuning.pixelsPerUnit;
            return new Vector3(x / ppu - gameW / ppu / 2f, (gameH / 2f - y) / ppu, z);
        }

        void SyncViews()
        {
            nyxRoot.position = ToWorld(NyxX, nyx.Y);
            nyxRoot.rotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(-nyx.VY * 3f, -30f, 30f));
            float flap = Mathf.Sin(Time.time * 45f) * 35f;
            for (int i = 0; i < wings.Count; i++)
                wings[i].localRotation = Quaternion.Euler(i % 2 == 0 ? flap : -flap, 0f, 0f);
            bool visible = invincible == 0 || (invincible / 4) % 2 == 0;
            foreach (var r in nyxRenderers) r.enabled = visible;
            if (nyxRig != null)
            {
                // Holding dives, rising flaps hard, otherwise she glides down.
                if (nyx.Holding && nyx.VY > 3f) nyxRig.Play("Dive", 0.1f);
                else if (nyx.VY < -0.5f) nyxRig.Play("Fly", 0.08f, 1.4f);
                else nyxRig.Play("Glide", 0.25f);
            }

            foreach (var o in obstacles)
                o.view.position = ToWorld(o.x, o.y + o.h / 2f);
            foreach (var e in enemies)
                e.view.position = ToWorld(e.x, e.y);

            while (shotViews.Count < fire.Shots.Count)
            {
                var v = Prim(PrimitiveType.Capsule, shotRoot, new Color(1f, 0.85f, 0.3f));
                v.localRotation = Quaternion.Euler(0f, 0f, 90f);
                v.localScale = new Vector3(0.09f, 0.16f, 0.09f);
                var r = v.GetComponent<Renderer>();
                r.material.EnableKeyword("_EMISSION");
                r.material.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.1f) * 2.5f);
                shotViews.Add(v);
            }
            for (int i = 0; i < shotViews.Count; i++)
            {
                bool on = i < fire.Shots.Count;
                shotViews[i].gameObject.SetActive(on);
                if (on) shotViews[i].position = ToWorld(fire.Shots[i].x, fire.Shots[i].y);
            }
        }

        // ---------------------------------------------------------------- HUD + FIRE button

        float UiScale => Screen.height / RefScreenHeight;

        // FIRE button: HTML ffBtn at (W-66, H-150), radius 34, touch radius 34+14.
        Vector2 FireCenterScreen => new Vector2(Screen.width - 66f * UiScale, 150f * UiScale);

        bool OnFireButton(Vector2 screenPos)
        {
            return Vector2.Distance(screenPos, FireCenterScreen) < 48f * UiScale;
        }

        GUIStyle label, big, button, hint;

        void OnGUI()
        {
            float s = UiScale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
                label.normal.textColor = new Color(0.85f, 0.8f, 1f);
                big = new GUIStyle(label) { fontSize = 30, alignment = TextAnchor.MiddleCenter, richText = true };
                button = new GUIStyle(GUI.skin.box) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                button.normal.textColor = Color.white;
                hint = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
            }
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s;

            GUI.Label(new Rect(16, 40, 300, 24), LevelName.ToUpperInvariant(), label);
            GUI.Label(new Rect(16, 62, 300, 24), $"{Mathf.CeilToInt(framesLeft / 60f)}s   Lives {lives}   Score {score}   Saved moths {GameState.Data.wallet.moths}", label);

            if (HubSession.FromHub) { if (GUI.Button(new Rect(w - 120, 40, 104, 30), "◀ HUB")) HubSession.ReturnToHub(); }
            else if (GUI.Button(new Rect(w - 120, 40, 104, 30), "FOOT TEST ▶")) SceneManager.LoadScene("Test_OnFoot");

            // Heat bar.
            GUI.Box(new Rect(16, 90, 120, 10), GUIContent.none);
            var prev = GUI.color;
            GUI.color = fire.Overheated ? Color.red : Color.Lerp(Color.cyan, new Color(1f, 0.5f, 0f), fire.Heat);
            GUI.DrawTexture(new Rect(16, 90, 120 * fire.Heat, 10), Texture2D.whiteTexture);
            GUI.color = prev;

            // FIRE button (drawn where the touch area is).
            float cx = w - 66f, cy = RefScreenHeight - 150f;
            GUI.color = fire.Overheated ? new Color(1f, 0.4f, 0.4f, 0.9f) : new Color(1f, 1f, 1f, 0.85f);
            GUI.Box(new Rect(cx - 34, cy - 34, 68, 68), fire.Overheated ? "HOT" : "FIRE", button);
            GUI.color = prev;

            if (phase == Phase.Playing && framesLeft > Mathf.RoundToInt(LevelSeconds * 60f) - 240)
                GUI.Label(new Rect(0, RefScreenHeight * 0.62f, w, 40), "Tap to flap · hold to dive · FIRE to shoot", hint);
            if (phase == Phase.Cleared)
                GUI.Label(new Rect(0, RefScreenHeight * 0.4f, w, 80), "LEVEL CLEAR\n<size=16>tap to play again</size>", big);
            if (phase == Phase.GameOver)
                GUI.Label(new Rect(0, RefScreenHeight * 0.4f, w, 80), "GAME OVER\n<size=16>tap to try again</size>", big);
        }
    }
}
