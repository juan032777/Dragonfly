using FlexNyx.Save;

namespace FlexNyx
{
    /// <summary>
    /// Easy, Normal, Hard, for the whole game. Every number that changes with it is read here, so each level and world uses the same ones.
    /// Normal is exactly how the game was tuned; Easy and Hard are measured from there. Changing it never loses anything.
    /// </summary>
    public static class Difficulty
    {
        public static readonly string[] Names = { "Easy", "Normal", "Hard" }; static readonly string[] ids = { "easy", "normal", "hard" };
        public static readonly string[] Lines = { "More hearts, more time, gentler foes", "How the game is meant to feel", "Faster, tighter, and they shoot back" };
        /// <summary>0 easy, 1 normal, 2 hard.</summary>
        public static int Level
        {
            get { var d = GameState.Data?.settings?.difficulty; return d == "easy" ? 0 : d == "hard" ? 2 : 1; }
            set { GameState.Data.settings.difficulty = ids[value < 0 ? 0 : value > 2 ? 2 : value]; GameState.Data.settings.difficultyPicked = true; GameState.MarkDirty(); }
        }
        public static bool Picked => GameState.Data.settings.difficultyPicked;
        public static float Of(float easy, float normal, float hard) { int l = Level; return l == 0 ? easy : l == 2 ? hard : normal; }
        public static int Of(int easy, int normal, int hard) { int l = Level; return l == 0 ? easy : l == 2 ? hard : normal; }

        static string lostAt = ""; static int lost;
        /// <summary>Out of lives here. After the third time in the same place Easy is offered, kindly, once ever.</summary>
        public static void Lost(string where) { if (where != lostAt) { lostAt = where; lost = 0; } lost++; }
        public static bool OfferEasy => lost >= 3 && Level > 0 && !GameState.Data.settings.easyOffered;
        public static void Offered() { GameState.Data.settings.easyOffered = true; lost = 0; GameState.MarkDirty(); }

        // From the HTML game (easy 0.82, normal 0.95, hard 1.15 and so on), as shares of Normal.
        /// <summary>How fast flying levels go.</summary>
        public static float FlySpeed => Of(0.82f / 0.95f, 1f, 1.15f / 0.95f);
        /// <summary>Room between things to fly through.</summary>
        public static float Room => Of(1.3f / 1.08f, 1f, 0.88f / 1.08f);
        /// <summary>Safe time after a hit.</summary>
        public static float Safe => Of(2f / 1.25f, 1f, 0.75f / 1.25f);
        public static bool FallCostsLife => Level > 0;
        /// <summary>Extra enemies on foot.</summary>
        public static float Foes => Of(0.7f, 1f, 1.4f);

        // The open worlds.
        public static int RealmHearts => Of(5, 3, 3);
        public static int Shooters => Of(2, 4, 5);
        /// <summary>Seconds without progress before Nyx gives a clearer hint; very long = only when asked.</summary>
        public static float HintAfter => Of(120f, 240f, 1e9f);
        // The thunderbird.
        public static float BirdLife => Of(60f, 80f, 96f);
        public static float BirdWarn => Of(1.7f, 1.3f, 0.95f);
        public static int BirdBolts => Of(2, 3, 3);
        /// <summary>Life of the realm's other big fights.</summary>
        public static float BossLife => Of(0.75f, 1f, 1.25f);
    }
}
