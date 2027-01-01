using System.Collections.Generic;
using FlexNyx.Save;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>Whatever shows a scene right now: where it is, how long it is, and "go there".</summary>
    public interface IMovieScreen { float At { get; } float Long { get; } void Seek(float to); }

    /// <summary>
    /// "Movies" on the start screen (P, Jan 1, 2027): every scene of the story, one by one or all in a row, with pause, play and a slider.
    /// film = one of the story movies (MoviePlayer); live = a scene played in the game itself (RealmWatch.cs knows how to begin it).
    /// Nothing that happens here is saved: the scenes play in a copy of the save.
    /// </summary>
    [NoAutoStaticsCleanup] // the list goes on over the scene loads
    public static class MovieNight
    {
        public class Scene { public string part, name, film, live; }
        static Scene F(string part, string name, string film) => new Scene { part = part, name = name, film = film };
        static Scene L(string part, string name, string live) => new Scene { part = part, name = name, live = live };
        const string P0 = "The opening", P1 = "Level 1: Mossy Trail", P2 = "Level 2: Tropical Beach", P3 = "Level 3: Frog Bog", P4 = "Level 4: Enchanted Forest", P5 = "Level 5: The Giant Tree", P6 = "The ending of World 1", P7 = "The open world", P8 = "Older movies";
        // ---------------------------------------------------------------- the list; the names are drafts for P
        public static readonly Scene[] All =
        {
            F(P0, "The Ambush", "01_the_ambush"), F(P0, "The Lullaby", "02_the_lullaby"), F(P0, "The Alien Ship", "03_the_alien_ship"), F(P0, "Goodbye, Bolt", "05_goodbye_bolt"), F(P0, "The Fall", "06_the_fall"), F(P0, "The Spark", "07_the_spark"), F(P0, "The Voice in the Water", "08_the_voice_in_the_water"), F(P0, "Half a Song", "09_half_a_song"),
            F(P7, "Nyx Turns Gold", "10_infinite"), L(P7, "The Pale Forest", "pale"), L(P7, "The Old Doors Wake Up", "doors"), L(P7, "The Crabs Knock", "knock"), L(P7, "Atlas Stands Up", "atlas1"), L(P7, "Atlas Sits Down", "atlas2"), L(P7, "The Moths Fly Home", "moths"),
            L(P1, "Into the Valley", "valley"), L(P1, "The Leap", "leap"), L(P1, "Too Small for Nyx", "squeeze"), L(P1, "Miss Woodard Beaten", "breakout"), L(P1, "Out into the Sun", "sunlight"), L(P1, "Little Hunters", "hunters"),
            L(P2, "The Beach", "beach"), L(P2, "The Water Leaves", "wave"), L(P2, "Two Red Eyes", "eyes"), L(P2, "The First Giant Mushroom", "giant0"), L(P2, "The Second Giant Mushroom", "giant1"), L(P2, "The Third Giant Mushroom", "giant2"), L(P2, "The Singing Mushrooms", "song"), L(P2, "The Last Note", "songends"), L(P2, "Old Echo Wakes Up", "den"), L(P2, "Old Echo Sulks", "sulks"), L(P2, "Out into the Evening", "evening"), L(P2, "Into the Sunset", "sunset"), L(P2, "The Crash Site", "crash"),
            L(P3, "Old Gulp's Babies", "bog"), L(P3, "Over the Edge", "fall"), L(P3, "Out of the Dive", "pullup"), L(P3, "The Big Croak", "croak"), L(P3, "Everybody Home", "home"), L(P3, "The Owl's Shadow", "shadow"),
            L(P4, "It's You!", "heru1"), L(P4, "Heru's Memory", "heru2"), L(P4, "Too Small for Heru", "toosmall"), L(P4, "The Old Story", "tale"), L(P4, "Out on Top", "top"), L(P4, "The Campfire", "camp"),
            L(P5, "The Warm Bark", "warm"), L(P5, "The Voice", "branch"), L(P5, "The Little Empty Bed", "bed"), L(P5, "The Moon Goes Out", "moon"),
            L(P6, "The Kin", "ending"), L(P6, "The Lullaby, Together", "lastsong"), L(P6, "Family", "family"),
            F(P8, "Before the Great Owl", "owl_before"), F(P8, "After the Great Owl", "owl_after"),      // from before La Misteriosa: on the list, but "Play all" ends with the ending
        };
        // ----------------------------------------------------------------

        public static int InRow { get { int n = 0; foreach (var s in All) if (s.part != P8) n++; return n; } }
        public static bool On { get; private set; } public static int Index { get; private set; } public static bool Row { get; private set; } public static Scene Now => All[Index]; public static IMovieScreen Screen_;
        /// <summary>The start screen opens on the list again after a scene.</summary>
        public static bool BackToList; static string home; static float pace = 1f; public static bool Paused { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetForPlay() { On = Row = Paused = BackToList = false; Index = 0; Screen_ = null; pace = 1f; }

        public static void Begin(int from, bool row)
        {
#if UNITY_EDITOR
            if (System.IO.File.Exists("Builds/shots/watch.txt")) { from = int.Parse(System.IO.File.ReadAllText("Builds/shots/watch.txt").Trim().Split(' ')[0]); row = true; }
#endif
            if (On) return; home = SceneManager.GetActiveScene().name; GameState.BeginWatching(); On = true; Row = row; Index = from; Paused = false; pace = 1f; MovieBar.Make(); Load();
        }
        /// <summary>Opens the place where this scene plays.</summary>
        public static void Load()
        {
            Screen_ = null; if (!string.IsNullOrEmpty(StoryFlow.Pending)) StoryFlow.Continue(); if (Now.film != null) StoryFlow.Watch("movies", ""); else SceneManager.LoadScene("Test_Realm");
        }
        /// <summary>This scene is over. True: the next one may begin in the same place. False: it is being loaded, or the show is over.</summary>
        public static bool Next()
        {
            bool film = Now.film != null; if (!Row || Index + 1 >= All.Length || All[Index + 1].part == P8) { Leave(); return false; } Index++; Screen_ = null; if (Now.film != null == film) return true; Load(); return false;
        }
        public static void Leave()
        {
            if (!On) return; Pause(false); Time.timeScale = 1f; On = false; Screen_ = null; if (!string.IsNullOrEmpty(StoryFlow.Pending)) StoryFlow.Continue(); GameState.EndWatching(); BackToList = true; SceneManager.LoadScene(home);
        }
        public static void Pause(bool on) { if (on == Paused) return; Paused = on; AudioListener.pause = on; if (on) { pace = Time.timeScale; Time.timeScale = 0f; } else Time.timeScale = pace; }
        /// <summary>Jumps inside the scene; a paused one stays paused.</summary>
        public static void Seek(float to) { if (Screen_ == null) return; if (Paused) Time.timeScale = pace; Screen_.Seek(Mathf.Clamp(to, 0f, Mathf.Max(0f, Screen_.Long - 0.3f))); if (Paused) { pace = Time.timeScale; Time.timeScale = 0f; } }
    }

    /// <summary>The bar over a scene: back, its name, play and pause, and the slider. A tap shows and hides it; by itself it goes after a few seconds.</summary>
    public class MovieBar : MonoBehaviour
    {
        const float Stays = 3.5f; static MovieBar one; float shown; int index = -1; bool drag; float dragTo; Texture2D arrow; GUIStyle name_, time, part;
        public static void Make() { if (one != null) return; var g = new GameObject("Movie bar"); DontDestroyOnLoad(g); one = g.AddComponent<MovieBar>(); }
        void Update()
        {
            if (!MovieNight.On) { one = null; Destroy(gameObject); return; } if (index != MovieNight.Index) { index = MovieNight.Index; shown = Stays; } if (!MovieNight.Paused && !drag && MovieNight.Screen_ != null) shown -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            var k = UnityEngine.InputSystem.Keyboard.current; if (k == null) return; if (k.spaceKey.wasPressedThisFrame) { MovieNight.Pause(!MovieNight.Paused); shown = Stays; } if (k.escapeKey.wasPressedThisFrame) MovieNight.Leave();
        }
#if UNITY_EDITOR
        /// <summary>For checking: with Builds/shots/watch.txt ("first last") every scene is shown at three places, forward and back, with a picture each.</summary>
        System.Collections.IEnumerator Start()
        {
            const string todo = "Builds/shots/watch.txt"; if (!System.IO.File.Exists(todo)) yield break; var q = System.IO.File.ReadAllText(todo).Trim().Split(' '); int last = int.Parse(q[1]);
            while (MovieNight.On && MovieNight.Index <= last)
            {
                float w = 0f; while (MovieNight.Screen_ == null && (w += Time.unscaledDeltaTime) < 40f) yield return null; if (MovieNight.Screen_ == null) { Debug.LogError("[Movies] nothing came: " + MovieNight.Index); yield break; } int i = MovieNight.Index; yield return new WaitForSecondsRealtime(0.5f); var s = MovieNight.Screen_; if (s == null || i != MovieNight.Index) continue; Debug.Log($"[Movies] {i} {MovieNight.Now.name} {s.Long:0.0} s");
                int n = 0; foreach (float k in new[] { 0.3f, 0.82f, 0.55f }) { float t0 = Time.realtimeSinceStartup; MovieNight.Seek(k * s.Long); float took = Time.realtimeSinceStartup - t0; yield return new WaitForSecondsRealtime(0.45f); if (MovieNight.Screen_ == null || i != MovieNight.Index) { Debug.LogError("[Movies] gone: " + i); break; } if (Mathf.Abs(MovieNight.Screen_.At - k * s.Long) > 1.5f) Debug.LogError($"[Movies] {i} is at {MovieNight.Screen_.At:0.0}, not {k * s.Long:0.0}"); if (took > 0.3f) Debug.Log($"[Movies] {i} jump took {took:0.00}"); ScreenCapture.CaptureScreenshot($"Builds/shots/w_{i:00}_{n++}.png"); yield return new WaitForSecondsRealtime(0.15f); }
                if (MovieNight.Screen_ != null && i == MovieNight.Index) MovieNight.Seek(9999f); w = 0f; while (MovieNight.On && MovieNight.Index == i && (w += Time.unscaledDeltaTime) < 12f) yield return null; if (MovieNight.On && MovieNight.Index == i) { Debug.LogError("[Movies] does not end: " + i); yield break; }
            }
            Debug.Log("[Movies] check done"); MovieNight.Leave();
        }
#endif
        static readonly Color Gold_ = new Color(1f, 0.80f, 0.42f), Dark = new Color(0.08f, 0.05f, 0.14f, 0.82f);
        static void Box(Rect r, Color c, float round) => GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, Mathf.Min(round, Mathf.Min(r.width, r.height) * 0.5f));
        static string Clock_(float s) { int n = Mathf.Max(0, Mathf.FloorToInt(s)); return n / 60 + ":" + (n % 60).ToString("00"); }
        void OnGUI()
        {
            if (!MovieNight.On) return; GUI.depth = -1000; bool wide = Screen.width > Screen.height; float s = wide ? Mathf.Min(Screen.height / 400f, Screen.width / 760f) : Mathf.Min(Screen.width / 400f, Screen.height / 720f); GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f)); float w = Screen.width / s, h = Screen.height / s, top = Mathf.Max(0f, Screen.height - Screen.safeArea.yMax) / s; var e = Event.current; var show = MovieNight.Screen_;
            if (name_ == null)
            {
                name_ = new GUIStyle(GUI.skin.label) { font = Resources.Load<Font>("Realm/Cinzel"), fontSize = 20, alignment = TextAnchor.MiddleCenter, wordWrap = false }; part = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter }; time = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }; name_.normal.textColor = part.normal.textColor = time.normal.textColor = Color.white;
                const int N = 64; arrow = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float q = Mathf.Abs(y - 31.5f) / 31.5f, edge = (1f - q) * 56f + 4f; arrow.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(edge - x) * Mathf.Clamp01(x - 3f) * Mathf.Clamp01((1f - q) * 32f))); } arrow.Apply();
            }
            if (show == null) { if (e.type == EventType.Repaint) { Box(new Rect(0f, 0f, w, h), Color.black, 0f); GUI.Label(new Rect(0f, h * 0.5f - 20f, w, 40f), new string('.', 1 + (int)(Time.unscaledTime * 3f) % 3), name_); } }
            bool up = shown > 0f || show == null; float a = Mathf.Clamp01(show == null ? 1f : shown * 3f), y0 = h - (wide ? 60f : 76f); Rect back = new Rect(12f, top + 10f, 48f, 48f), play = new Rect(14f, y0, 54f, 54f), line = new Rect(86f, y0 + 20f, w - 86f - 24f, 8f), grab = new Rect(line.x - 14f, y0 - 8f, line.width + 28f, 62f); float at = show == null ? 0f : drag ? dragTo : show.At, long_ = show == null ? 1f : Mathf.Max(0.1f, show.Long); float On_(float x) => Mathf.Clamp01((x - line.x) / line.width) * long_;
            switch (e.type)
            {
                case EventType.MouseDown:
                    if (!up) { shown = Stays; e.Use(); break; } e.Use(); if (new Rect(0f, 0f, 76f, back.yMax + 10f).Contains(e.mousePosition)) { MovieNight.Leave(); return; } if (show == null) break;
                    if (new Rect(0f, y0 - 10f, 72f, 90f).Contains(e.mousePosition)) { MovieNight.Pause(!MovieNight.Paused); shown = Stays; } else if (grab.Contains(e.mousePosition)) { drag = true; dragTo = On_(e.mousePosition.x); shown = Stays; } else shown = MovieNight.Paused ? Stays : 0f; break;
                case EventType.MouseDrag: if (drag) { dragTo = On_(e.mousePosition.x); shown = Stays; e.Use(); } break;
                case EventType.MouseUp: if (drag) { drag = false; shown = Stays; MovieNight.Seek(On_(e.mousePosition.x)); e.Use(); } break;
                case EventType.Repaint:
                    if (!up) break; Color F(Color c) { c.a *= a; return c; } Box(new Rect(-10f, -10f, w + 20f, back.yMax + 20f), F(Dark), 0f); if (show != null) Box(new Rect(-10f, y0 - 9f, w + 20f, h - y0 + 30f), F(Dark), 0f);
                    Box(back, F(Gold_), 24f); Box(new Rect(back.x + 2f, back.y + 2f, 44f, 44f), F(new Color(0.17f, 0.11f, 0.28f)), 22f); GUI.color = F(new Color(1f, 0.95f, 0.8f)); GUI.DrawTextureWithTexCoords(new Rect(back.x + 14f, back.y + 15f, 16f, 18f), arrow, new Rect(1f, 0f, -1f, 1f));
                    float nw = w - 136f; name_.fontSize = 20; float need = name_.CalcSize(new GUIContent(MovieNight.Now.name)).x; if (need > nw) name_.fontSize = Mathf.Max(12, Mathf.FloorToInt(20f * nw / need)); GUI.color = F(new Color(1f, 0.90f, 0.66f)); GUI.Label(new Rect(68f, back.y + 2f, nw, 28f), MovieNight.Now.name, name_); GUI.color = F(new Color(0.84f, 0.80f, 0.95f)); GUI.Label(new Rect(68f, back.y + 28f, nw, 18f), MovieNight.Row ? $"{MovieNight.Now.part}   {MovieNight.Index + 1} of {MovieNight.InRow}" : MovieNight.Now.part, part);
                    if (show == null) { GUI.color = Color.white; break; }
                    Box(play, F(Gold_), 27f); GUI.color = F(new Color(0.16f, 0.08f, 0.10f)); if (MovieNight.Paused) GUI.DrawTexture(new Rect(play.x + 18f, play.y + 15f, 24f, 24f), arrow); else { GUI.DrawTexture(new Rect(play.x + 17f, play.y + 16f, 7f, 22f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(play.x + 30f, play.y + 16f, 7f, 22f), Texture2D.whiteTexture); }
                    GUI.color = Color.white; float k = Mathf.Clamp01(at / long_); Box(line, F(new Color(1f, 1f, 1f, 0.30f)), 4f); if (k > 0.01f) Box(new Rect(line.x, line.y, line.width * k, line.height), F(Gold_), 4f); float r = drag ? 14f : 11f; Box(new Rect(line.x + line.width * k - r, line.center.y - r, 2f * r, 2f * r), F(new Color(1f, 0.95f, 0.82f)), r); GUI.color = F(Color.white); GUI.Label(new Rect(line.x - 14f, line.y + 14f, 60f, 20f), Clock_(at), time); GUI.Label(new Rect(line.xMax - 46f, line.y + 14f, 60f, 20f), Clock_(long_), time); GUI.color = Color.white; break;
            }
        }
    }
}
