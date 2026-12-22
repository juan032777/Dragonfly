using Unity.Scripting.LifecycleManagement;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// Carries The Great Owl fight between scenes (index8.html f3StartOwl / f3EndOwl): at 30% health she flees into
    /// the giant tree and the 3D scene runs the chase; when she falls (or escapes the tunnel) the side-scroll scene
    /// The Inferno Drake uses the same hand-off: at 30% the Drake flees up the volcano's throat.
    /// picks the fight back up with her health, Nyx's lives and the moths caught so far.
    /// </summary>
    [NoAutoStaticsCleanup] // the hand-off has to survive the scene load
    public static partial class BossChase
    {
        public const string FlyingScene = "Test_Flying", ChaseScene = "Test_Flight3D";

        /// <summary>The 3D chase is running (the 3D scene turns into the owl's tunnel).</summary>
        public static bool Active;
        /// <summary>The chase is over; the side-scroll scene resumes the fight from these numbers.</summary>
        public static bool Returning;
        public static int HP, Lives, Moths;
        public static bool Drake;      // this is the Inferno Drake's chase (up the throat), not the Owl's
        public static bool TestBoss;   // the editor boss test, so the side-scroll scene comes back as the boss

        /// <summary>The Drake's on-foot phase is over: Nyx has caught Flex and the flying fight starts from this health.</summary>
        public static bool FromFoot;
        public static void StartFlight(int hp, int lives, int moths, bool test)
        {
            Active = false; Returning = false; Drake = true; FromFoot = true; TestDrake = test; HP = hp; Lives = lives; Moths = moths;
            SceneManager.LoadScene(FlyingScene);
        }
        public static bool TestDrake;   // editor: the flying scene should come up as the Drake's fight

        public static void StartChase(int hp, int lives, int moths, bool testBoss, bool drake = false)
        {
            Drake = drake;
            Active = true; Returning = false; HP = hp; Lives = lives; Moths = moths; TestBoss = testBoss;
            SceneManager.LoadScene(ChaseScene);
        }

        public static void EndChase(int hp, int lives, int moths)
        {
            Active = false; Returning = true; HP = hp; Lives = lives; Moths = moths;
            SceneManager.LoadScene(FlyingScene);
        }

        /// <summary>Out of lives in the chase: back to the start of the boss fight.</summary>
        public static void Abort()
        {
            Active = false; Returning = false;
            SceneManager.LoadScene(FlyingScene);
        }
    }
}
