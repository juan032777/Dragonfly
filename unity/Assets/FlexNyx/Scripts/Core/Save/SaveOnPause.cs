using UnityEngine;

namespace FlexNyx.Save
{
    /// <summary>Saves when the app is backgrounded or closed (phones kill backgrounded apps).</summary>
    public class SaveOnPause : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            var go = new GameObject("[Save]") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            go.AddComponent<SaveOnPause>();
        }

        void OnApplicationPause(bool paused) { if (paused) GameState.SaveIfDirty(); }
        void OnApplicationQuit() => GameState.SaveIfDirty();
    }
}
