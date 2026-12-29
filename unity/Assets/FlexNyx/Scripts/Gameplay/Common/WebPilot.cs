using FlexNyx.Data;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// The start page of the small web build P plays on his iPhone: pick one of two levels, play it, come back. Only in that
    /// build (scene WebPilotMenu, made by Editor/Scenes/WebPilotBuild.cs); the real game starts in the hub.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class WebPilot : MonoBehaviour
    {
        public const string MenuScene = "WebPilotMenu";
        /// <summary>True while playing from this page: levels then come back here instead of to the hub.</summary>
        public static bool Active { get; private set; }

        public LevelData[] levels;
        public string[] blurbs;
        [Tooltip("Words for the Earth realm's card; empty = no card.")]
        public string realm = "";
        public Font font;
        public string version = ""; public static string Version => root != null ? root.version : "editor";

        /// <summary>The old list of levels, opened from the main menu (test version only).</summary>
        public static bool ShowLevels;

        static WebPilot root;
        Texture2D white;
        GUIStyle title, small, name_, blurb;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetForPlay() { Active = ShowLevels = false; root = null; }

        void Awake()
        {
            ShowLevels = false; new GameObject("Title screen").AddComponent<Realm.TitleScreen>();      // every time this scene opens
            if (root != null) { Destroy(gameObject); return; }   // the first one stays for the whole visit
            root = this; Active = true;
            DontDestroyOnLoad(gameObject);
        }

        static bool OnMenu => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == MenuScene;

        void Update()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // The browser sets the pace itself; asking for 60 makes it stutter.
            if (Application.targetFrameRate != -1) Application.targetFrameRate = -1;
#endif
        }

        void OnGUI()
        {
            // Browsers have no system fonts for Unity to fall back on, so the page brings one with stars, hearts and arrows.
            if (font != null && GUI.skin.font != font) GUI.skin.font = font;
            if (!OnMenu || !ShowLevels) return;
            GUI.color = new Color(0.03f, 0.09f, 0.08f, 0.94f); GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            bool wide = Screen.width > Screen.height;                       // phone held sideways: cards side by side
            float s = Screen.height / (wide ? 430f : 932f);
            int cards = levels.Length + (realm != "" ? 1 : 0); if (wide && Screen.width / s < cards * 316f) s = Screen.width / (cards * 316f);
            if (Screen.width / s < 400f) s = Screen.width / 400f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s, h = Screen.height / s, cw = Mathf.Min(wide ? 300f : 360f, w - 40f), x = (w - cw) / 2f, y = h * (wide ? 0.12f : 0.16f);
            if (white == null)
            {
                white = Texture2D.whiteTexture;
                title = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                small = new GUIStyle(GUI.skin.label) { fontSize = 15, alignment = TextAnchor.MiddleCenter, wordWrap = true };
                name_ = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft };
                blurb = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, alignment = TextAnchor.UpperLeft };
                title.normal.textColor = new Color(1f, 0.86f, 0.5f); small.normal.textColor = new Color(0.75f, 0.88f, 0.8f);
                name_.normal.textColor = Color.white; blurb.normal.textColor = new Color(0.8f, 0.92f, 0.85f);
            }
            GUI.Label(new Rect(0, y, w, 46), "FLEX & NYX", title);
            GUI.Label(new Rect(0, y + 44, w, 24), "Wings of the Wild  ·  test build " + version, small);
            y += 100f; float gap = cards > 3 ? 128f : 146f;
            for (int i = 0; i < cards; i++)
            {
                var r = wide ? new Rect(w / 2f + (i - cards / 2f) * (cw + 16f) + 8f, y, cw, 130f) : new Rect(x, y + i * gap, cw, gap - 14f);
                var c = GUI.color;
                bool open = realm != "" && i == 0; int q = realm != "" ? i - 1 : i;      // the realm comes first
                GUI.color = open ? new Color(0.36f, 0.24f, 0.52f, 0.97f) : q == 0 ? new Color(0.13f, 0.32f, 0.24f, 0.95f) : new Color(0.12f, 0.25f, 0.36f, 0.95f); GUI.DrawTexture(r, white);
                GUI.color = new Color(1f, 0.86f, 0.5f, 0.9f); GUI.DrawTexture(new Rect(r.x, r.y, 5f, r.height), white);
                GUI.color = c;
                GUI.Label(new Rect(r.x + 20, r.y + 10, cw - 40, 40), open ? "Earth Realm  (new)" : levels[q].displayName, name_);
                GUI.Label(new Rect(r.x + 20, r.y + 48, cw - 40, 76), open ? realm : blurbs != null && q < blurbs.Length ? blurbs[q] : "", blurb);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { if (open) UnityEngine.SceneManagement.SceneManager.LoadScene("Test_Realm"); else HubSession.EnterFromWebPilot(levels[q]); }
            }
            y += gap * (wide ? 1 : cards); { float rw = Mathf.Min(360f, w - 40f); DifficultyCard.Row(new Rect((w - rw) / 2f, y, rw, 40f)); DifficultyCard.Line(new Rect((w - rw) / 2f, y + 42f, rw, 20f)); y += 60f; }
            { var b = new Rect(w / 2f - 70f, y + 8f, 140f, 38f); GUI.color = new Color(0.3f, 0.38f, 0.5f); GUI.DrawTexture(b, white); GUI.color = Color.white; GUI.Label(b, "Back", small); if (GUI.Button(b, GUIContent.none, GUIStyle.none)) ShowLevels = false; }
        }
    }
}
