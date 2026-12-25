using FlexNyx.Data;
using FlexNyx.Save;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Plays story scenes between the game's scenes, once each like the HTML game (fn_story_seen): the Prologue on a
    /// new game before the hub, "before_&lt;level&gt;" when a level with one is entered from the hub, and
    /// "after_&lt;level&gt;" after it is cleared. The cutscene scene asks for the pending story and calls
    /// Continue() when it ends (last tap or Skip), which loads the scene that comes next.
    /// </summary>
    [NoAutoStaticsCleanup] // the hand-off has to survive the scene loads
    public static partial class StoryFlow
    {
        public const string CutsceneScene = "Test_CutsceneLook";

        /// <summary>The story the cutscene scene should play, or null when it was opened directly.</summary>
        public static string Pending { get; private set; }
        static string nextScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetForPlay() { Pending = null; nextScene = null; }

        public static bool Exists(string storyId)
        {
            var db = StoryDb.Load();
            return db != null && !string.IsNullOrEmpty(storyId) && db.Get(storyId) != null;
        }

        public static bool Seen(string storyId) => GameState.Data.progress.storySeen.Contains(storyId);

        /// <summary>True when the story exists and has not been watched yet.</summary>
        public static bool ShouldPlay(string storyId) => Exists(storyId) && !Seen(storyId);

        /// <summary>Play a story, then load <paramref name="thenScene"/>. Marked seen right away, so Skip counts.</summary>
        public static void Play(string storyId, string thenScene)
        {
            Pending = storyId; nextScene = thenScene;
            if (!Seen(storyId)) { GameState.Data.progress.storySeen.Add(storyId); GameState.Save(); }
            SceneManager.LoadScene(CutsceneScene);
        }

        /// <summary>Just watch it (test version): nothing is saved.</summary>
        public static void Watch(string storyId, string thenScene) { Pending = storyId; nextScene = thenScene; SceneManager.LoadScene(CutsceneScene); }

        /// <summary>Called by the cutscene scene when the story ends.</summary>
        public static void Continue()
        {
            string next = nextScene;
            Pending = null; nextScene = null;
            if (!string.IsNullOrEmpty(next)) SceneManager.LoadScene(next);
        }
    }
}
