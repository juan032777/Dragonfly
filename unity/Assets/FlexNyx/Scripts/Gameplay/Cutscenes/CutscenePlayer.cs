using System;
using System.Collections.Generic;
using FlexNyx.Data;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace FlexNyx.Gameplay.Cutscenes
{
    /// <summary>One camera shot for one story panel, plus what the actors do while it plays.</summary>
    public class CutShot
    {
        public int panel;                       // index into the story's panels (text and speaker come from there)
        public Vector3 camFrom, camTo, lookFrom, lookTo;
        public float fov = 32f, focus = 6f, aperture = 2.8f;
        public float move = 6f;                 // seconds for the camera move
        public bool fog = true;
        public Action<CutscenePlayer> start;    // set the stage when the shot begins
        public Action<CutscenePlayer, float> tick; // t = seconds since the shot began
    }

    /// <summary>Who stages a story: its shots, the reset for a replay, and acting after the animation pose.</summary>
    public interface ICutStaging
    {
        List<CutShot> Shots(CutscenePlayer p);
        void Reset(CutscenePlayer p);
        void Act(CutscenePlayer p, string speaking, float t);
    }

    class PrologueStagingAdapter : ICutStaging
    {
        public List<CutShot> Shots(CutscenePlayer p) => PrologueStaging.Shots(p);
        public void Reset(CutscenePlayer p) => PrologueStaging.Reset(p);
        public void Act(CutscenePlayer p, string speaking, float t) => PrologueStaging.Act(p, speaking, t);
    }

    /// <summary>
    /// Plays a story scene in the game's engine: shots with camera moves, the story text from StoryDb, speech box
    /// with name tag and typewriter text, tap to advance (first tap finishes the line), Skip, pause (Esc / P /
    /// controller Start), music and sound cues, and framing that works on an upright phone as well as wide screens.
    /// The staging (which shot shows which panel, and the acting) comes from a staging class such as PrologueStaging.
    /// </summary>
    [NoAutoStaticsCleanup] // only the editor's test-story pick is static
    public partial class CutscenePlayer : MonoBehaviour
    {
        public string storyId = "intro";
        public string music = "BoltsLullaby";
        /// <summary>Raised when the scene ends (last tap or Skip).</summary>
        public event Action Finished;

        public ForestCrashSet set { get; private set; }
        public LevelFx fx { get; private set; }
        StoryDb.Story story;
        List<CutShot> shots;
        ICutStaging staging;
        /// <summary>Editor test: 1 / 2 / 3 play the Prologue / The Great Owl / The Forest Wakes.</summary>
        static string testStory;
        int index = -1;
        float shotT, flash, shake;
        bool paused, done;
        string speaking;

        protected virtual void Awake()
        {
            Application.targetFrameRate = 60;
            string asked = !string.IsNullOrEmpty(StoryFlow.Pending) ? StoryFlow.Pending : !string.IsNullOrEmpty(testStory) ? testStory : storyId;
            if (Movies.MoviePlayer.Plays(asked)) { enabled = false; storyId = asked; bool game = !string.IsNullOrEmpty(StoryFlow.Pending); new GameObject("Movies").AddComponent<Movies.MoviePlayer>().Begin(asked, () => { Finished?.Invoke(); if (game) StoryFlow.Continue(); }); return; }     // the story movies play by themselves
            set = new GameObject("Forest set").AddComponent<ForestCrashSet>();
            set.transform.SetParent(transform, false);
            set.Build();
            fx = gameObject.AddComponent<LevelFx>();
            if (!string.IsNullOrEmpty(StoryFlow.Pending)) storyId = StoryFlow.Pending;   // played from the game
            else if (!string.IsNullOrEmpty(testStory)) storyId = testStory;
            var db = StoryDb.Load();
            story = db != null ? db.Get(storyId) : null;
            staging = storyId == "before_e7" || storyId == "after_e7" ? new OwlStaging(storyId) : (ICutStaging)new PrologueStagingAdapter();
            shots = staging.Shots(this);
            if (!string.IsNullOrEmpty(music)) fx.PlayMusic(music, 2.5f);
            Next();
        }

        // ---------------------------------------------------------------- flow

        StoryDb.Panel Panel(int i) => story != null && i >= 0 && i < story.panels.Count ? story.panels[i] : null;
        CutShot Current => shots[Mathf.Clamp(index, 0, shots.Count - 1)];
        string Text => Panel(Current.panel)?.text ?? "";
        public float ShotTime => shotT;
        int Typed => Mathf.Min(Text.Length, Mathf.FloorToInt(shotT * CharsPerSecond));
        const float CharsPerSecond = 42f;

        void Next()
        {
            if (index + 1 >= shots.Count) { Finish(); return; }
            index++;
            shotT = 0f;
            var s = Current;
            speaking = Panel(s.panel)?.speaker ?? "";
            RenderSettings.fog = s.fog;
            s.start?.Invoke(this);
        }

        void Finish()
        {
            if (done) return;
            done = true;
            fx.StopMusic(1.5f);
            Finished?.Invoke();
            if (!string.IsNullOrEmpty(StoryFlow.Pending)) StoryFlow.Continue();   // back to the game
        }

        public void Replay()
        {
            done = false; index = -1;
            staging.Reset(this);
            fx.PlayMusic(music, 1f);
            Next();
        }

        /// <summary>White flash over the picture (impact, magic).</summary>
        public void Flash(float amount) => flash = Mathf.Max(flash, amount);
        public void Shake(float amount) => shake = Mathf.Max(shake, amount);

        void SetPaused(bool on)
        {
            if (done) return;
            paused = on;
            Time.timeScale = on ? 0f : 1f;
            fx.PauseMusic(on);
        }

        void OnDisable() { Time.timeScale = 1f; }

        // ---------------------------------------------------------------- update

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            if ((kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)) || (pad != null && pad.startButton.wasPressedThisFrame))
                SetPaused(!paused);
            if (paused) return;
#if UNITY_EDITOR
            if (kb != null && (kb.digit1Key.wasPressedThisFrame || kb.digit2Key.wasPressedThisFrame || kb.digit3Key.wasPressedThisFrame))
            {
                testStory = kb.digit2Key.wasPressedThisFrame ? "before_e7" : kb.digit3Key.wasPressedThisFrame ? "after_e7" : "intro";
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                return;
            }
#endif

            if (!done && AdvancePressed())
            {
                // First tap finishes the line, the next one moves on.
                if (Typed < Text.Length) shotT = Text.Length / CharsPerSecond + 0.01f;
                else Next();
            }
            else if (done && AdvancePressed()) Replay();

            shotT += Time.deltaTime;
            var s = Current;
            s.tick?.Invoke(this, shotT);
            Frame(s);
            flash = Mathf.Max(0f, flash - Time.deltaTime * 1.6f);
            shake = Mathf.Max(0f, shake - Time.deltaTime * 1.2f);
        }

        bool AdvancePressed()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var touch = UnityEngine.InputSystem.Touchscreen.current;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            Vector2? at = null;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame) at = mouse.position.ReadValue();
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame) at = touch.primaryTouch.position.ReadValue();
            if (at.HasValue && SkipRect().Contains(new Vector2(at.Value.x, Screen.height - at.Value.y))) return false; // Skip handles it
            return at.HasValue || (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) ||
                   (pad != null && pad.buttonSouth.wasPressedThisFrame);
        }

        /// <summary>
        /// Camera for the shot. Shots are designed for a 16:9 frame; on a narrower (upright phone) screen the camera
        /// opens its field of view a little and backs off along its line of sight, so the same action stays in frame.
        /// </summary>
        void Frame(CutShot s)
        {
            var cam = set.cam;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(shotT / Mathf.Max(0.1f, s.move)));
            Vector3 pos = Vector3.Lerp(s.camFrom, s.camTo, k), look = Vector3.Lerp(s.lookFrom, s.lookTo, k);
            float fov = s.fov, focus = s.focus;
            const float designAspect = 16f / 9f;
            float aspect = Mathf.Max(0.3f, cam.aspect);
            if (aspect < designAspect)
            {
                float tanH = Mathf.Tan(s.fov * 0.5f * Mathf.Deg2Rad) * designAspect;    // half-width the shot was framed for
                float newFov = Mathf.Min(58f, Mathf.Atan(tanH / aspect) * 2f * Mathf.Rad2Deg);
                float tanNew = Mathf.Tan(newFov * 0.5f * Mathf.Deg2Rad) * aspect;
                var dir = pos - look; float dist = dir.magnitude;
                float newDist = dist * tanH / Mathf.Max(1e-3f, tanNew);
                newDist = Mathf.Min(newDist, dist + 3f);   // don't back into the trees
                pos = look + dir.normalized * newDist;
                focus += newDist - dist;
                fov = newFov;
            }
            pos += new Vector3(Mathf.Sin(Time.time * 0.7f), Mathf.Sin(Time.time * 0.9f) * 0.6f, 0f) * 0.012f;
            if (shake > 0f) pos += UnityEngine.Random.insideUnitSphere * shake * 0.12f;
            cam.transform.position = pos;
            cam.transform.rotation = Quaternion.LookRotation(look - pos);
            cam.fieldOfView = fov;
            if (set.dof != null) { set.dof.focusDistance.value = focus; set.dof.aperture.value = s.aperture; }
        }

        void LateUpdate()
        {
            if (paused) return;
            staging.Act(this, speaking, shotT);
        }

        // ---------------------------------------------------------------- UI

        GUIStyle body, narration, nameTag, panelStyle, tagStyle, small;
        float UiScale => Mathf.Min(Screen.height / 932f, Screen.width / 430f);
        bool Portrait => Screen.height > Screen.width;

        Rect SkipRect()
        {
            float s = UiScale;
            return new Rect(Screen.width - 112 * s, (Portrait ? 52 : 58) * s, 96 * s, 34 * s);
        }

        void OnGUI()
        {
            float s = UiScale;
            float w = Screen.width / s, h = Screen.height / s;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            if (body == null)
            {
                body = new GUIStyle(GUI.skin.label) { fontSize = 19, wordWrap = true, richText = true };
                body.normal.textColor = new Color(0.95f, 0.97f, 1f);
                narration = new GUIStyle(body) { fontStyle = FontStyle.Italic, alignment = TextAnchor.MiddleCenter };
                nameTag = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                nameTag.normal.textColor = Color.white;
                small = new GUIStyle(nameTag) { fontSize = 13 };
                panelStyle = new GUIStyle { border = new RectOffset(20, 20, 20, 20) };
                panelStyle.normal.background = Rounded(64, 64, 18, 2.5f, new Color(0.04f, 0.06f, 0.14f, 0.86f), new Color(0.86f, 0.93f, 1f, 0.95f));
                tagStyle = new GUIStyle { border = new RectOffset(14, 14, 14, 14) };
                tagStyle.normal.background = Rounded(32, 32, 13, 0f, Color.white, Color.white);
            }
            var keep = GUI.color;

            // Cinematic bars: thin on an upright phone (space is precious), wider on wide screens.
            float bar = Portrait ? 34 : 46;
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0, 0, w, bar), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, h - bar, w, bar), Texture2D.whiteTexture);
            if (flash > 0f) { GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(flash)); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); }
            GUI.color = keep;

            if (done)
            {
                GUI.Label(new Rect(0, h * 0.42f, w, 40), story != null ? story.title : "", nameTag);
                GUI.Label(new Rect(0, h * 0.42f + 34, w, 30), "tap to watch again", small);
                return;
            }

            // Skip.
            GUI.color = new Color(1f, 1f, 1f, 0.8f);
            if (GUI.Button(new Rect(w - 112, Portrait ? 52 : 58, 96, 34), "SKIP ▶▶", tagStyleButton())) Finish();
            GUI.color = keep;

            // Speech box: full width on a phone, centred on wide screens.
            var p = Panel(Current.panel);
            if (p == null) return;
            float bw = Portrait ? w - 28 : Mathf.Min(w - 40, 760), bh = Portrait ? 150 : 140;
            float bx = (w - bw) / 2, by = h - bar - bh - (Portrait ? 26 : 20);
            float appear = Mathf.Clamp01(shotT / 0.25f);
            GUI.color = new Color(1, 1, 1, appear);
            GUI.Box(new Rect(bx, by, bw, bh), GUIContent.none, panelStyle);
            bool spoken = !string.IsNullOrEmpty(p.speaker);
            if (spoken)
            {
                var c = p.speaker == "NYX" ? new Color(0.58f, 0.3f, 0.95f) : p.speaker == "FLEX" ? new Color(0.16f, 0.55f, 0.28f)
                      : p.speaker == "THE GREAT OWL" ? new Color(0.62f, 0.42f, 0.16f) : new Color(0.45f, 0.45f, 0.5f);
                float tagW = Mathf.Max(116f, nameTag.CalcSize(new GUIContent(p.speaker)).x + 32f);
                GUI.color = new Color(c.r, c.g, c.b, appear);
                GUI.Box(new Rect(bx + 22, by - 17, tagW, 34), GUIContent.none, tagStyle);
                GUI.color = new Color(1, 1, 1, appear);
                GUI.Label(new Rect(bx + 22, by - 17, tagW, 34), p.speaker, nameTag);
            }
            string shown = Text.Substring(0, Typed);
            GUI.Label(new Rect(bx + 24, by + (spoken ? 24 : 14), bw - 48, bh - (spoken ? 40 : 28)), shown, spoken ? body : narration);
            if (Typed >= Text.Length && Mathf.Repeat(Time.unscaledTime, 1f) < 0.6f) GUI.Label(new Rect(bx + bw - 40, by + bh - 34, 26, 26), "▼", nameTag);
            GUI.color = keep;

            if (paused)
            {
                GUI.color = new Color(0, 0, 0, 0.55f); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); GUI.color = keep;
                GUI.Label(new Rect(0, h * 0.4f, w, 40), "PAUSED", nameTag);
                GUI.Label(new Rect(0, h * 0.4f + 34, w, 30), "Esc / P / Start to continue", small);
            }
        }

        GUIStyle skipStyle;
        GUIStyle tagStyleButton()
        {
            if (skipStyle == null)
            {
                skipStyle = new GUIStyle(tagStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold };
                skipStyle.normal.background = Rounded(32, 32, 13, 1.5f, new Color(0.04f, 0.06f, 0.14f, 0.7f), new Color(0.86f, 0.93f, 1f, 0.9f));
                skipStyle.normal.textColor = Color.white;
                skipStyle.hover = skipStyle.normal; skipStyle.active = skipStyle.normal;
            }
            return skipStyle;
        }

        static Texture2D Rounded(int w, int h, int r, float edgeWidth, Color fill, Color edge)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float qx = Mathf.Max(Mathf.Abs(px - w / 2f) - (w / 2f - r), 0f), qy = Mathf.Max(Mathf.Abs(py - h / 2f) - (h / 2f - r), 0f);
                float d = Mathf.Sqrt(qx * qx + qy * qy) - r;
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
