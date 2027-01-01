using System;
using System.Collections.Generic;

namespace FlexNyx.Save
{
    /// <summary>
    /// Everything the game remembers, in one versioned file. Built from the HTML game's save
    /// (localStorage 'dragonflySave' plus its df_* and fn_* keys); the HTML name is noted on each
    /// field. Uses only types Unity's JsonUtility can write (no dictionaries).
    /// Purchases listed here are a cache: the store receipt is the truth (see entitlements).
    /// Dev cheats from the HTML build (preset defeated bosses, NG+, 50,000 moths) are not carried over.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;
        public int version = CurrentVersion;
        public long savedAtUnixMs;
        public double playSeconds;            // time played, all of it, not counting the menus

        public Progress progress = new Progress();
        public Wallet wallet = new Wallet();
        public Boosts boosts = new Boosts();
        public Cosmetics cosmetics = new Cosmetics();
        public Entitlements entitlements = new Entitlements();
        public Daily daily = new Daily();
        public Settings settings = new Settings();
        public Stats stats = new Stats();
        public Lives lives = new Lives();
        public string lullaby = "";         // the player's own hummed (or tapped) tune, as notes (new; no HTML equivalent). Empty = the original
        public Bag bag = new Bag();           // key items and treasures that travel between worlds (new; no HTML equivalent)
        public GunSave guns = new GunSave();  // found guns and their ammo: they go with him from world to world (new; no HTML equivalent)
        public int moves;                     // moves Nyx has learned for good, from finishing levels (bits: 1 the Spin, 2 he has been told)
        public HubSave hub = new HubSave();   // Unity hub islands (new; no HTML equivalent)
        public List<RealmSave> realms = new List<RealmSave>();   // open-world realms (new; no HTML equivalent)

        /// <summary>This realm's save, made the first time it is asked for.</summary>
        public RealmSave Realm(string id) { foreach (var r in realms) if (r.id == id) return r; var n = new RealmSave { id = id }; realms.Add(n); return n; }
    }

    /// <summary>Flex's found guns. The numbers are the enum Gun in RealmArms.cs: never change their order.</summary>
    [Serializable]
    public class GunSave
    {
        public int known;                                    // every kind ever found, one bit each
        public int gun0 = -1, gun1 = -1, ammo0, ammo1;       // the two he carries, and what is in them
        public bool moved;                                   // taken over from an older save, which kept them in the realm
    }

    /// <summary>One bag for the whole game. Key items are never lost or used up; every world and level can ask for them.</summary>
    [Serializable]
    public class Bag
    {
        public List<string> keys = new List<string>(), treasures = new List<string>(), weapons = new List<string>();
        public bool Has(string id) => keys.Contains(id) || treasures.Contains(id) || weapons.Contains(id);
        public bool Add(List<string> pocket, string id) { if (pocket.Contains(id)) return false; pocket.Add(id); return true; }
    }

    /// <summary>What has been found in one open-world realm.</summary>
    [Serializable]
    public class RealmSave
    {
        public string id;
        public int lantern = -1;                             // the last lantern touched: where you come back to
        public List<string> lit = new List<string>();        // lanterns lit, by area name
        public List<string> seen = new List<string>();       // areas visited
        public List<int> moths = new List<int>();            // placed moths taken
        public int gun0 = -1, gun1 = -1, ammo0, ammo1;      // found guns he carries
        public int dropsWon;                                 // Light Drops beaten
        public int cracks;                                   // rocks with gold cracks that Infinite Nyx has broken (bits)
        public int build;                                    // which test version this save was made in; a new version starts a fresh run
        public int percent = -1;                             // how much of this world is done, for the save spots; -1 = not counted yet
        public float runTime;                                // seconds played in this run
        public int follow;                                   // the objective on the compass: 0 camps, 1 accelerator, 2 frogs, 3 race, 4 the ship
        public int clues;                                    // clues heard, one bit each (0-10 the talking plants, 16-20 Nyx's own clearer hints)
        public bool beam, shipDown, boarded, page, lunch;    // has the Tractor Beam, the cargo ship is on the ground, he has been inside, and two finds in its storeroom
        public int chests, frogs, gerald;                    // one bit each: chests opened, caged frogs freed, places where Gerald is proud of himself
        public int raceMedal; public float raceBest;         // ring race: 0-3 (gold), best time in seconds
        public int ships;                                    // supply ships shot down
        public int campsBeaten;                              // one bit for each alien camp
        public int aliens, creatures, heartsLost, runMoths;  // for the results page
        public int souls, golden, soulsEaten;                // not used any more (souls fill Nyx's bar now, see Boosts.Bar), golden hearts in hand, and all souls eaten
        public bool awake;                                   // the moths are home and Old Mossback has woken: the realm is won
        public bool welcomed;                                // the first Greys, by the village, are beaten
        public double dayStart;                              // when this forest's first morning began (seconds since 2026): the 40-minute clock counts from here, game open or not
        public int blooms, fliesCaught;                      // sleeping flowers woken (one bit each), and all fireflies caught
        public bool folkFriend, trickster, foxGift;          // the forest folk trust Flex, he has caught the Trickster once, the fox has shown him something
        public bool note, shell, pearl, sawFalls, groveChest;            // the scratched note, the siren's shell, the Moon Pearl, and he has seen the waterfall
        public bool thunder, sawStorm, sawHunt, toldStone, stoneChest, softFlash; public int feathers, stones, heartPieces;      // the thunderbird has bowed to him, he has seen a storm, and storm feathers in the Bag
        public int gunsKnown; public bool gunGift; public int itemPick;     // guns ever found (bits), Nyx has given him the Spark Pistol, and which power-up is on the item button
        public int stoneLooks;                               // gun stones where the camera has shown him what to shoot at (bits)
        public int mothSum;                                  // moths since the last golden heart (every 100 give one)
        public bool rackTold;                                // Nyx has told him about the weapon rack
        public int spyChests, spyCamps;                      // seen through the scope: on the map (bits)
        public int gunFinds, gunSeen;                        // secrets with a gun's picture: found and seen (bits)
        public int bigs;                                     // big adventures done, one bit each: see enum Big_ in RealmAdventure.cs
        public List<int> explored = new List<int>();         // the map page: 32 rows of 32 squares, one bit each
        /// <summary>Level 1 (RealmTrail.cs), bits: 1 saved at the catch, 2 beaten, 4 to 16 the hidden carvings, 64 and up the films seen. trailBest: fastest time.</summary>
        public int ceibah, ceibahAt, bossTries; public float ceibahBest, ceibahClock, bossBest;        // level 5: 1 = seen, 2 = complete, 4 = saved on the way, 8 16 32 = goals, 64 = met La Misteriosa, 128 = beat her, 256 = saw the ending; ceibahAt: the part to go on from
        public int woods, woodsMiss, woodsAt; public float woodsBest, woodsClock;        // level 4: 1 = opening seen, 2 = beaten, 4 = saved on the way, 8 16 32 = goals, woodsMiss: times thrown off, and the chests from bit 256 on; woodsAt: the lantern to go on from
        public int river, riverMiss; public float riverBest, riverClock, riverAt;        // level 3: 1 = saved on the way, 2 = beaten, 8 16 32 = goals; riverMiss: 1 = a baby missed, 2 = a heart lost to the heron
        public int beach, beachSlips; public float beachBest, beachClock;        // level 2: 1 = lantern saved, 2 = beaten, 4 8 16 = shells, 64 = first view seen, 128 = played as far as it is built
        public int trail; public float trailBest, trailClock; public int trailSlips;   // trail bits 8192 to 65536: the prizes given for the three goals; clock and slips: time and falls so far, for going on from a lantern
        public int crab, crabBest, crabTune, crabDay; public bool crabGift;        // the crab cave: door open, song played, chest taken and small treasures (bits), most notes right the first time, which tune he plays and the day he last played
        public int looks, hearts9, drawings, waveMedal, saved, geraldFlights; public float hordeBest;   // lookouts, heart pieces and treasure drawings found (bits), best wave medal, creatures saved from the beam, Gerald's lessons, best Horde wave
        public int taught, doorsSeen; public float welcomedAt;       // tutorial boxes shown (bits, RealmTeach.cs), levels whose doors have opened in a scene (bit 1 = level 1), and when the first small fight was won
        public bool plantMet;                                // the first talking plant: Nyx has explained it to Flex
        public bool sawNight;                                // Nyx has said her words about the first night
        public bool glow = true;                             // bloom on or off (pause card)
        public int flySpeed = 1, runSpeed = 1;               // the speeds being tried out (pause card)
    }

    /// <summary>Where you were on a hub island, so the game puts you back there. Older saves load with this empty.</summary>
    [Serializable]
    public class HubSave
    {
        public string lastHub = "";   // world id, e.g. earth
        public bool hasSpot;
        public float x, y, z, yaw;
        public bool walking;
        public float nyxX, nyxY, nyxZ; // where Nyx waits when Flex is on foot
        public List<string> mothsFound = new List<string>();  // placed hub moths taken, "earth:17"
        public string dailyDay = "";                           // yyyy-MM-dd the daily moths belong to
        public List<string> dailyFound = new List<string>();  // daily hub moths taken that day, "earth:3"
        public List<RaceTime> raceBest = new List<RaceTime>();     // ring race records
        public List<string> challengesDone = new List<string>();  // "earth:mothdash"
    }

    [Serializable]
    public class RaceTime
    {
        public string id;       // "earth:shore"
        public float seconds;   // best time
        public int medal;       // 0 none, 1 bronze, 2 silver, 3 gold (moths are paid once per medal step)
    }

    [Serializable]
    public class LevelRecord
    {
        public string id;   // HTML level id (e1, g17)
        public int score;
        public int stars;
        public int moths;   // best moths in one run
        public int found;   // hidden things found, one bit each (sketchbook pages)
    }

    [Serializable]
    public class SecretWorldState
    {
        public string id;                         // grove, caldera, grotto, aurora
        public List<string> keysFound = new List<string>(); // fn_<id>_keys
        public bool seen;                         // fn_<id>_seen
        public bool hinted;                       // fn_<id>_hint
        public bool returned;                     // fn_<id>_return
    }

    [Serializable]
    public class Progress
    {
        public List<LevelRecord> levels = new List<LevelRecord>(); // levelProgress
        public List<string> defeatedBosses = new List<string>();   // defeatedBosses (owl, dragon, leviathan, tempest, grey, jeanjacket)
        public bool newGamePlusUnlocked;                            // ngPlusUnlocked
        public bool tutorialShown;                                  // tutorialShown
        public string mapWorld = "earth";                           // df_wm_world
        public string mapLastLevel = "";                            // df_wm_last
        public List<SecretWorldState> secretWorlds = new List<SecretWorldState>();
        public List<string> storySeen = new List<string>();         // fn_story_seen
        public bool world2PopupSeen;                                // fn_w2_popup
        public List<string> gemBossDone = new List<string>();       // gemBossDone

        public LevelRecord Level(string id)
        {
            foreach (var l in levels) if (l.id == id) return l;
            return null;
        }

        public SecretWorldState Secret(string id)
        {
            foreach (var s in secretWorlds) if (s.id == id) return s;
            var n = new SecretWorldState { id = id };
            secretWorlds.Add(n);
            return n;
        }
    }

    [Serializable]
    public class Wallet
    {
        public int moths;          // mothsTotal
        public int gems;           // gems
        public int goldenFeathers; // goldenFeathers
        public int mothBank;       // piggyMoths (Moth Bank)
        public int mothBankBreaks; // piggyBreaks
    }

    /// <summary>What fills Nyx's bar, in hundredths. One table for the whole game (P, Dec 27); change the numbers here.</summary>
    public static class Charge { public const int Soul = 2, Triple = 5, TwoInOne = 5, Untouched = 8, Hidden = 10, Medal = 15, Camp = 25, Boss = 30, Level = 40; }

    [Serializable]
    public class Boosts
    {
        public int bankedLives;       // bankedLives (bought lives, added at level start)
        public bool shieldActive;     // shieldActive
        public int infinite;          // infiniteCharges (Infinite Lightning Jar)
        public float jar;             // how full Nyx's bar is, 0 to 1 (saves from before Dec 27 counted 20 souls, also 0 to 1)
        /// <summary>How full Nyx's bar is, 0 to 100. Full = she can turn gold; it never goes past that: one charge at most. What fills it: Charge below.</summary>
        public int Bar { get => Math.Min(100, (int)Math.Round(jar * 100f)); set => jar = Math.Max(0, Math.Min(100, value)) / 100f; }
        public bool Full => Bar >= 100;
        public bool sawInfinite;      // Nyx has turned Infinite once, so the long scene has been shown
        public int slowMo;            // slowMoCharges
        public int ghost;             // ghostCharges
        public int phoenix;           // phoenixCharges (Phoenix Feather revives)
        public int doubleMoths;       // doubleMothsCharges
        public int bossBuster;        // bossBusterCharges
        public int magnet;            // magnetCharges
        public int tiny;              // tinyCharges
        public int comboKeep;         // comboKeepCharges
        public int wingTrailRuns;     // wingTrailRuns
        public int jarPity;           // fn_jar_pity (levels since the last jar drop)
    }

    [Serializable]
    public class Cosmetics
    {
        public List<string> nyxSkins = new List<string> { "default" }; // ownedSkins
        public string nyxSkin = "default";                             // activeSkin
        public List<string> flexSkins = new List<string> { "classic" }; // fn_tw_owned + earned sets
        public string flexSkin = "classic";                            // fn_flex_skin
        public List<string> levelLooks = new List<string>();           // level looks the player may wear anywhere: all of them once the last boss is beaten (LevelLooks.All)
        public List<string> trails = new List<string>();               // ownedTrails
        public string trail = "";                                      // activeTrail
        public int looksSeen = 2;                                      // how many skins they had when the Outfits page was last open: more now = the red dot
        public bool transformationPowers;                              // fn_w5_power
    }

    /// <summary>Cache of what the player bought. Rebuilt from store receipts on launch.</summary>
    [Serializable]
    public class Entitlements
    {
        public bool noAds;              // noAds / df_noads
        public bool infiniteDragonfly;  // infiniteOwned
        public bool royalBundle;        // df_royal
        public bool ultimateCollector;  // df_ultimate
        public bool starterPack;        // df_starter
        public bool adventurerPack;     // df_adventurer
        public bool secretPack;         // df_secret
        public List<string> firstBuyUsed = new List<string>(); // df_firstbuy
    }

    [Serializable]
    public class DayCount { public string day = ""; public int count; }

    [Serializable]
    public class DealDay { public string tier; public string day; }

    [Serializable]
    public class Daily
    {
        public string rewardLastDay = ""; // df_daily.lastDay
        public int rewardStreak;          // df_daily.streak
        public bool rewardClaimed;        // df_daily.claimed
        public string challengeDay = "";  // df_challenge.day
        public bool challengeDone;        // df_challenge.completed
        public List<DealDay> dealsBought = new List<DealDay>(); // df_deal_<tier>
        public DayCount revivesToday = new DayCount();  // df_revives
        public DayCount feathersToday = new DayCount(); // df_feathers
        // Milestones (df_mile) and festival (df_fest)
        public string milestoneId = "";
        public int milestoneProgress;
        public int milestoneClaimed;
        public int festivalId;
        public int festivalPoints;
        public List<int> festivalClaimedFree = new List<int>(); // df_fest.cf
        public List<int> festivalClaimedGold = new List<int>(); // df_fest.cg
        public bool festivalGold;
    }

    [Serializable]
    public class Settings
    {
        public string difficulty = "normal"; // fn_difficulty: easy, normal, hard
        public bool difficultyPicked;        // fn_diff_picked
        public bool easyOffered;             // Easy has been offered after three game overs in one place
        public bool banter = true;           // fn_banter ('1' meant off in the HTML game)
        public bool skipChange;              // the scene in which Nyx turns gold is switched off: lightning strikes her instead
        public bool ownLooks;                // level looks are switched off: Flex and Nyx keep their own skins inside the levels
        public bool sfx = true;              // not saved in the HTML game
        public bool music = true;
        public bool haptics = true;
        public string playerName = "";       // df_playerName
    }

    [Serializable]
    public class ScoreEntry
    {
        public string name; public int score; public int level; public string biome; public int moths; public string time; public long dateUnixMs;
    }

    [Serializable]
    public class Achievement { public string id; public long unlockedUnixMs; }

    [Serializable]
    public class Stats
    {
        public int highScoreStory, highScoreInfinite, bestScore;
        public List<ScoreEntry> leaderboard = new List<ScoreEntry>(); // top 10
        public List<Achievement> achievements = new List<Achievement>(); // unlockedAchievements
        public long lifetimeMoths;
        public int levelsCleared, bestNoDamageLevels, bestNoDamageStreak, infiniteUses, worldsVisited, nearMisses,
                   bossDefeats, deaths, powerupsUsed, stars, mothsInOneLevelBest, ghostUses, slowMoUses;
        public float infiniteSeconds;
    }

    /// <summary>Lives that refill over time (df_lives): one every 20 minutes up to 3.</summary>
    [Serializable]
    public class Lives
    {
        public const int Max = 3;
        public const long RegenMs = 20L * 60L * 1000L;
        public int stored = Max;
        public long timerStartUnixMs; // 0 = not counting

        /// <summary>Lives right now, after any refills since the timer started.</summary>
        public int Current(long nowMs)
        {
            if (stored >= Max || timerStartUnixMs <= 0) return Math.Min(stored, Max);
            long gained = Math.Max(0, (nowMs - timerStartUnixMs) / RegenMs);
            return (int)Math.Min(Max, stored + gained);
        }

        /// <summary>Milliseconds until the next life, or 0 when full.</summary>
        public long MsToNext(long nowMs)
        {
            if (Current(nowMs) >= Max || timerStartUnixMs <= 0) return 0;
            long elapsed = nowMs - timerStartUnixMs;
            return RegenMs - (elapsed % RegenMs);
        }

        /// <summary>Bring 'stored' up to date, keeping the partial progress toward the next life.</summary>
        public void Settle(long nowMs)
        {
            if (stored >= Max || timerStartUnixMs <= 0) { if (stored >= Max) timerStartUnixMs = 0; return; }
            long gained = Math.Max(0, (nowMs - timerStartUnixMs) / RegenMs);
            stored = (int)Math.Min(Max, stored + gained);
            timerStartUnixMs = stored >= Max ? 0 : timerStartUnixMs + gained * RegenMs;
        }

        public bool Spend(long nowMs)
        {
            Settle(nowMs);
            if (stored <= 0) return false;
            if (stored >= Max) timerStartUnixMs = nowMs; // start refilling from now
            stored--;
            return true;
        }
    }
}
