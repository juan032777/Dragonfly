namespace FlexNyx.Gameplay.Realm
{
    /// <summary>What Flex can shoot with. The glove blaster is always there; found guns use ammo.</summary>
    public enum Gun { Cannon, Spark, Comet, GreyBlaster, GreyRifle, GreyLance, Bubble, Acorn, Storm, Hornet, None = -1 }

    public class GunInfo
    {
        public string name, model, sound; public int load, most; public bool orange, big;
        /// <summary>every = seconds between taps, holdEvery = while held down (every gun keeps shooting). power = hearts taken off by one shot. slow = how fast he walks while shooting.</summary>
        public float every, holdEvery, power, range, scale, slow;
        /// <summary>An automatic that warms up: after 'warm' seconds of holding FIRE it shoots every 'fastest' seconds.</summary>
        public float fastest, warm;
        /// <summary>How much faster it eats an energy shield: the job of the automatics. And its job in a few words, for the bag.</summary>
        public float shield = 1f; public string job = "";
        /// <summary>Hearts taken off each one a shot jumps to (the Storm Cannon), and what Nyx says about it.</summary>
        public float jump; public string nyx = "";
        /// <summary>One for each hand, and the hands take turns.</summary>
        public bool pair;
        /// <summary>How it feels: speed, length and width of a shot, size of the flash at the muzzle, how hard his arms jump, how much the picture shakes, sparks where it hits, loudness, and its colour.</summary>
        public float speed = 62f, length = 1.2f, width = 0.26f, flash, kick = 1f, shake, loud = 0.5f; public int sparks; public float r = 0.4f, g = 0.95f, b = 1f;

        /// <summary>Every number about the guns is here, easy to change. The glove does 2.5 hearts a second and stays as it is: it is the backup. Every found gun does at least two to three times that.</summary>
        public static readonly GunInfo[] All =
        {
            new GunInfo { name = "Glove blaster", nyx = "It came with him. It won't come off.", job = "Always works. The backup", model = "", every = 0.2f, holdEvery = 0.2f, power = 0.5f, range = 38f, scale = 1f, slow = 1f, sound = "Shot" },
            // 5.7 a second. The quick one.
            new GunInfo { name = "Spark Pistol", nyx = "It tickles. Don't lick it.", job = "Quick and light", model = "SparkPistol", every = 0.2f, holdEvery = 0.28f, power = 1.6f, range = 34f, scale = 1f, slow = 1f, load = 20, most = 60, sound = "SparkShot", speed = 74f, length = 1.6f, flash = 1.1f, kick = 1.2f, shake = 0.10f, sparks = 8, r = 0.35f, g = 0.85f, b = 1f },
            // 4.6 a second at first, 10.3 once it is warm. The machine gun.
            new GunInfo { name = "Comet Rifle", nyx = "Loud. I like loud.", shield = 2.2f, job = "Swarms and shields", model = "CometRifle", big = true, every = 0.13f, holdEvery = 0.13f, fastest = 0.058f, warm = 1.5f, power = 0.6f, range = 42f, scale = 1f, slow = 0.8f, load = 60, most = 180, orange = true, sound = "CometShot", speed = 82f, length = 1.7f, width = 0.22f, flash = 1.25f, kick = 0.75f, shake = 0.10f, loud = 0.42f, sparks = 5, r = 1f, g = 0.6f, b = 0.2f },
            // 5.6 a second. Slow, heavy pink blobs.
            new GunInfo { name = "Grey blaster", nyx = "It smells like their lunch.", job = "Slow and heavy", model = "GreyBlaster", every = 0.3f, holdEvery = 0.36f, power = 2f, range = 32f, scale = 1.1f, slow = 1f, load = 16, most = 48, sound = "GreyShot", speed = 54f, length = 0.8f, width = 0.44f, flash = 1.3f, kick = 1.4f, shake = 0.12f, sparks = 10, r = 1f, g = 0.45f, b = 0.85f },
            // 6.7 a second. Automatic, even and straight.
            new GunInfo { name = "Grey rifle", nyx = "They had a whole wall of these.", shield = 2.2f, job = "Swarms and shields", model = "GreyRifle", big = true, every = 0.12f, holdEvery = 0.12f, power = 0.8f, range = 40f, scale = 1f, slow = 0.85f, load = 30, most = 90, orange = true, sound = "GreyAuto", speed = 88f, length = 2f, width = 0.18f, flash = 1f, kick = 0.6f, shake = 0.07f, loud = 0.42f, sparks = 5, r = 0.85f, g = 0.5f, b = 1f },
            // 10.9 a second, one shot at a time and from far away.
            new GunInfo { name = "Grey lance", nyx = "You shoot. I'll go and see what you hit.", job = "Far away and big", model = "GreyLance", big = true, every = 1.0f, holdEvery = 1.1f, power = 12f, range = 90f, scale = 0.9f, slow = 0.6f, load = 8, most = 24, sound = "LanceShot", speed = 170f, length = 6.5f, width = 0.34f, flash = 2.6f, kick = 2.2f, shake = 0.5f, loud = 0.8f, sparks = 30, r = 1f, g = 0.4f, b = 0.8f },
            // Floats enemies away; the pop at the end takes 5.
            new GunInfo { name = "Bubble Blaster", nyx = "I popped nine. You missed one.", job = "Floats aliens. Bounce on a bubble", model = "BubbleGun", every = 0.5f, holdEvery = 0.6f, power = 5f, range = 26f, scale = 1.15f, slow = 0.95f, load = 10, most = 30, sound = "Pop", flash = 1f, kick = 0.8f, loud = 0.7f, r = 0.7f, g = 0.95f, b = 1f },
            // 7.5 a second to everyone close by.
            new GunInfo { name = "Acorn Launcher", nyx = "The squirrels want it back.", job = "Blows up groups and cracked rocks", model = "AcornGun", big = true, every = 0.7f, holdEvery = 0.8f, power = 6f, range = 34f, scale = 1.15f, slow = 0.85f, load = 10, most = 30, orange = true, sound = "AcornShot", flash = 1.8f, kick = 2f, shake = 0.35f, loud = 0.8f, r = 1f, g = 0.75f, b = 0.35f },
            // 6.6 a second to the first, 4.8 to each one it jumps to.
            new GunInfo { name = "Storm Cannon", nyx = "My wings still stand up straight.", jump = 2.4f, job = "Jumps on. Wakes dead machines", model = "StormGun", big = true, every = 0.45f, holdEvery = 0.5f, power = 3.3f, range = 32f, scale = 1.1f, slow = 0.8f, load = 16, most = 48, sound = "StormShot", flash = 2.2f, kick = 1.5f, shake = 0.25f, loud = 0.7f, r = 0.65f, g = 0.8f, b = 1f },
            // 7.5 a second from both hands together. Fifteen little stings a second.
            new GunInfo { name = "The Hornet", nyx = "It buzzes. It bit me. It's yours.", shield = 2.2f, job = "Swarms and shields", model = "Hornet", pair = true, every = 0.0667f, holdEvery = 0.0667f, power = 0.5f, range = 32f, scale = 1f, slow = 0.95f, load = 90, most = 270, orange = true, sound = "HornetShot", speed = 78f, length = 1.5f, width = 0.19f, flash = 0.8f, kick = 0.7f, shake = 0.06f, loud = 0.36f, sparks = 4, r = 1f, g = 0.8f, b = 0.15f },
        };
        /// <summary>Seconds between two shots while FIRE is held; heat = how warm an automatic is, 0 to 1.</summary>
        public float Wait(float heat) => fastest > 0f ? holdEvery + (fastest - holdEvery) * heat : holdEvery;
        /// <summary>The four bars on the Guns page, 0 to 1: power (hearts a second, with one jump of the lightning), speed (shots a second), range, ammo (seconds of shooting when full).</summary>
        public float Bar(int i) { float v = i == 0 ? (power + jump) / Wait(1f) / 12f : i == 1 ? (float)System.Math.Sqrt(1f / Wait(1f) / 17.3f) : i == 2 ? range / 90f : most == 0 ? 1f : most * Wait(1f) / 28f; return v > 1f ? 1f : v < 0.04f ? 0.04f : v; }
        /// <summary>Bosses are made for the glove: found guns are quicker there, but never over in a second. No gun takes more than this many hearts a second from the Termite Queen, Old Echo and the thunderbird.</summary>
        public const float BossMost = 4.5f, BirdMost = 6.5f;
        public float Fair(float most, float heat) { float a = power / Wait(heat); return a > most ? most / a : 1f; }
        public static GunInfo Of(Gun g) => All[g == Gun.None ? 0 : (int)g];
    }

    /// <summary>The glove blaster and two found guns, and which one is in use. No Unity objects, so it can be tested by itself.</summary>
    public class RealmArms
    {
        public readonly Gun[] slot = { Gun.None, Gun.None }; public readonly int[] ammo = { 0, 0 };
        /// <summary>0 = the glove blaster, 1 and 2 = the found guns.</summary>
        public int Using { get; private set; }
        /// <summary>A gun he emptied has ammo again: the gun button glows until he picks it.</summary>
        public bool Refilled;

        public Gun Current => Using == 0 ? Gun.Cannon : slot[Using - 1];
        public int Ammo => Using == 0 ? -1 : ammo[Using - 1];
        public bool Full => slot[0] != Gun.None && slot[1] != Gun.None;
        public bool HasGun => slot[0] != Gun.None || slot[1] != Gun.None;
        /// <summary>Some found gun can still shoot.</summary>
        public bool HasAmmo => slot[0] != Gun.None && ammo[0] > 0 || slot[1] != Gun.None && ammo[1] > 0;
        /// <summary>The gun in his other hand: two small ones are held and fired together. Big guns and the glove blaster are used alone.</summary>
        public Gun Second { get { if (Using == 0 || GunInfo.Of(Current).big) return Gun.None; if (Pair) return Current; int o = 2 - Using; return slot[o] != Gun.None && ammo[o] > 0 && !GunInfo.Of(slot[o]).big && !GunInfo.Of(slot[o]).pair ? slot[o] : Gun.None; } }
        /// <summary>The gun he is using is a pair, one in each hand.</summary>
        public bool Pair => GunInfo.Of(Current).pair;
        public void SpendSecond() { if (!Pair && Second != Gun.None) ammo[2 - Using]--; }
        public bool Holds(Gun g) => slot[0] == g || slot[1] == g;
        public bool NeedsAmmo { get { for (int i = 0; i < 2; i++) if (slot[i] != Gun.None && ammo[i] < GunInfo.Of(slot[i]).most) return true; return false; } }

        public bool Use(int i) { if (i < 0 || i > 2 || i > 0 && slot[i - 1] == Gun.None) return false; Using = i; if (i > 0) Refilled = false; return true; }
        public void Next() { for (int k = 1; k <= 3; k++) { int i = (Using + k) % 3; if (i == 0 || slot[i - 1] != Gun.None && ammo[i - 1] > 0) { Use(i); return; } } }

        /// <summary>One shot. Returns true if that was the last one: he has switched to the glove blaster.</summary>
        public bool Spend() { if (Using == 0) return false; int i = Using - 1; if (--ammo[i] > 0) return false; ammo[i] = 0; Using = 0; return true; }

        /// <summary>Picks up a gun: more ammo if he has one like it, else an empty slot. False = both full.</summary>
        public bool Take(Gun g, int rounds, bool use)
        {
            for (int i = 0; i < 2; i++) if (slot[i] == g) { int most = GunInfo.Of(g).most; if (ammo[i] >= most) return false; Fill(i, rounds); return true; }
            for (int i = 0; i < 2; i++) if (slot[i] == Gun.None) { slot[i] = g; ammo[i] = rounds; if (use) Using = i + 1; return true; }
            return false;
        }
        void Fill(int i, int rounds) { if (ammo[i] == 0 && Using != i + 1) Refilled = true; int most = GunInfo.Of(slot[i]).most; ammo[i] = ammo[i] + rounds > most ? most : ammo[i] + rounds; }

        /// <summary>One ammo cell: a load for the gun in his hand, or else the emptiest. False if there was nothing to fill.</summary>
        public bool Reload()
        {
            int best = -1; float low = 0.999f; for (int i = 0; i < 2; i++) { if (slot[i] == Gun.None) continue; float full = ammo[i] / (float)GunInfo.Of(slot[i]).most; if (Using == i + 1 && full < 1f) { best = i; break; } if (full < low) { low = full; best = i; } }
            if (best < 0) return false; Fill(best, GunInfo.Of(slot[best]).load); return true;
        }

        /// <summary>Puts down the gun in his hand (or the emptier one if he is using the cannon) and takes this one.</summary>
        public (Gun gun, int ammo) Swap(Gun g, int rounds)
        {
            int i = Using > 0 ? Using - 1 : ammo[0] <= ammo[1] ? 0 : 1; var old = (slot[i], ammo[i]); slot[i] = g; ammo[i] = rounds; Using = i + 1; Refilled = false; return old;
        }
    }
}
