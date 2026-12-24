using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace FlexNyx.Save
{
    /// <summary>
    /// Saves when the app is backgrounded or closed (phones kill backgrounded apps), and once a minute if something changed. In the browser the page
    /// itself tells us when it is hidden (WebGLTemplates/FlexNyxPilot), because phones often don't say that it is being closed.
    /// </summary>
    public class SaveOnPause : MonoBehaviour
    {
        const float Every = 60f; float since; double played;
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void FlexKeepFiles();
#else
        static void FlexKeepFiles() { }
#endif
        /// <summary>Set by the title screen: time there is not time played.</summary>
        public static bool InMenu;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            var go = new GameObject("SaveKeeper") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            go.AddComponent<SaveOnPause>();
        }

        void Update()
        {
            if (InMenu) return; float dt = Mathf.Min(Time.unscaledDeltaTime, 0.25f); played += dt; since += dt; if (played > 1.0) { GameState.Data.playSeconds += played; played = 0.0; }
            if (since < Every || !GameState.Dirty || GameState.CanAutosave != null && !GameState.CanAutosave()) return; since = 0f; GameState.Save(); FlexKeepFiles();
        }

        void OnEnable() => GameState.Saved += Fresh;
        void OnDisable() => GameState.Saved -= Fresh;
        void Fresh() => since = 0f;

        /// <summary>Called by the web page when it is hidden or closed.</summary>
        public void PageHidden() { GameState.SaveIfDirty(); FlexKeepFiles(); }
        void OnApplicationPause(bool paused) { if (paused) GameState.SaveIfDirty(); }
        void OnApplicationQuit() => GameState.SaveIfDirty();
    }
}
