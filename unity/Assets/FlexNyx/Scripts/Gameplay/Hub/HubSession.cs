using FlexNyx.Data;
using FlexNyx.Save;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Carries the trip from the hub into a level and back: which level to play, and where Flex and Nyx
    /// were standing or flying so the hub puts them back in the same spot.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static partial class HubSession
    {
        public const string HubScene = "Test_Hub";

        /// <summary>The level picked in the hub, or null when a level scene was opened directly.</summary>
        public static LevelData Level { get; private set; }
        public static bool FromHub => Level != null;

        // Where to put the player back in the hub.
        public static bool HasReturn { get; private set; }
        public static Vector3 ReturnPosition { get; private set; }
        public static float ReturnYaw { get; private set; }
        public static bool ReturnWalking { get; private set; }
        public static Vector3 ReturnNyxPark { get; private set; }
        public static string LastLevelName { get; private set; }
        public static bool LastLevelNewlyCleared { get; private set; }
        static bool hadRecord;
        static string lastLevelId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetForPlay()
        {
            Level = null; HasReturn = false; hadRecord = false; lastLevelId = null;
            LastLevelName = null; LastLevelNewlyCleared = false;
        }

        public static string SceneFor(PlayType type)
        {
            switch (type)
            {
                case PlayType.OnFoot: return "Test_OnFoot";
                case PlayType.Flight3D: return "Test_Flight3D";
                default: return "Test_Flying"; // boss levels use the flying scene until the boss scene exists
            }
        }

        /// <summary>The Inferno Drake starts on foot, then hands over to the flying scene by itself.</summary>
        public static string SceneFor(LevelData level) => level.bossType == "dragon" ? "Test_OnFoot" : SceneFor(level.playType);

        /// <summary>Leave the hub for a level, remembering where to come back to.</summary>
        public static void Enter(LevelData level, Vector3 position, float yaw, bool walking, Vector3 nyxPark)
        {
            Level = level;
            ReturnPosition = position; ReturnYaw = yaw; ReturnWalking = walking; ReturnNyxPark = nyxPark;
            HasReturn = true;
            lastLevelId = level.id;
            LastLevelName = level.displayName;
            hadRecord = GameState.Data.progress.Level(level.id) != null;
            GameState.Save();
            // A level with a story scene in front of it (The Great Owl) plays it first, once.
            string before = "before_" + level.id;
            if (StoryFlow.ShouldPlay(before)) StoryFlow.Play(before, SceneFor(level));
            else SceneManager.LoadScene(SceneFor(level));
        }

        /// <summary>Back to the hub from a level (the level's own save of a clear has already happened).</summary>
        public static void ReturnToHub()
        {
            LeaveLevel();
            SceneManager.LoadScene(WebPilot.Active ? WebPilot.MenuScene : HubScene);
        }
        /// <summary>What the way-out buttons say.</summary>
        public static string HomeName => WebPilot.Active ? "MENU" : "HUB";

        /// <summary>The two-level web build starts levels from its own page: no hub, no story scenes.</summary>
        public static void EnterFromWebPilot(LevelData level)
        {
            Level = level; HasReturn = false;
            lastLevelId = level.id; LastLevelName = level.displayName;
            hadRecord = GameState.Data.progress.Level(level.id) != null;
            SceneManager.LoadScene(SceneFor(level));
        }

        /// <summary>The level is over (its clear is saved); the caller loads the hub, maybe after a story scene.</summary>
        public static void LeaveLevel()
        {
            LastLevelNewlyCleared = !hadRecord && lastLevelId != null && GameState.Data.progress.Level(lastLevelId) != null;
            Level = null;
        }

        /// <summary>Called by the hub once it has put the player back.</summary>
        public static void ClearReturn() { HasReturn = false; }

        /// <summary>A level scene's starting data: the hub's pick if there is one, otherwise its own.</summary>
        public static LevelData LevelOr(LevelData own) => Level != null ? Level : own;
    }
}
