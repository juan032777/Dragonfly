namespace FlexNyx.Gameplay.Realm
{
    /// <summary>What Flex can shoot with. The glove blaster is always there; found guns use ammo.</summary>
    public enum Gun { Cannon, Spark, Comet, GreyBlaster, GreyRifle, GreyLance, Bubble, Acorn, Storm, None = -1 }

    public class GunInfo
    {
        public string name, model; public float every, holdEvery, power, range, scale, slow; public int load, most; public bool orange, big; public string sound;
        /// <summary>Every number about the guns is here, easy to change. every = seconds between taps, holdEvery = while held down.</summary>
        public static readonly GunInfo[] All =
        {
            new GunInfo { name = "Glove blaster", model = "", every = 0.2f, holdEvery = 0.2f, power = 0.5f, range = 38f, scale = 1f, slow = 1f, sound = "Shot" },
            new GunInfo { name = "Spark Pistol", model = "SparkPistol", every = 0.25f, holdEvery = 0.45f, power = 1f, range = 32f, scale = 1f, slow = 1f, load = 12, most = 36, sound = "Spark" },
            new GunInfo { name = "Comet Rifle", model = "CometRifle", big = true, every = 0.111f, holdEvery = 0.111f, power = 0.6f, range = 40f, scale = 1f, slow = 0.8f, load = 30, most = 90, orange = true, sound = "Comet" },
            new GunInfo { name = "Grey blaster", model = "GreyBlaster", every = 0.3f, holdEvery = 0.4f, power = 1f, range = 30f, scale = 1.1f, slow = 1f, load = 10, most = 30, sound = "Spark" },
            new GunInfo { name = "Grey rifle", model = "GreyRifle", big = true, every = 0.17f, holdEvery = 0.17f, power = 0.8f, range = 38f, scale = 1f, slow = 0.85f, load = 20, most = 60, orange = true, sound = "Comet" },
            new GunInfo { name = "Grey lance", model = "GreyLance", big = true, every = 1.0f, holdEvery = 1.15f, power = 7f, range = 85f, scale = 0.9f, slow = 0.6f, load = 6, most = 18, sound = "Zap" },
            new GunInfo { name = "Bubble Blaster", model = "BubbleGun", every = 0.5f, holdEvery = 0.6f, power = 0.5f, range = 26f, scale = 1.15f, slow = 0.95f, load = 8, most = 24, sound = "Pop" },
            new GunInfo { name = "Acorn Launcher", model = "AcornGun", big = true, every = 0.7f, holdEvery = 0.8f, power = 4f, range = 34f, scale = 1.15f, slow = 0.85f, load = 8, most = 24, orange = true, sound = "Whoosh" },
            new GunInfo { name = "Storm Cannon", model = "StormGun", big = true, every = 0.55f, holdEvery = 0.6f, power = 2.2f, range = 32f, scale = 1.1f, slow = 0.8f, load = 14, most = 42, sound = "Zap" },
        };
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
        public Gun Second { get { if (Using == 0 || GunInfo.Of(Current).big) return Gun.None; int o = 2 - Using; return slot[o] != Gun.None && ammo[o] > 0 && !GunInfo.Of(slot[o]).big ? slot[o] : Gun.None; } }
        public void SpendSecond() { if (Second != Gun.None) ammo[2 - Using]--; }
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
