using System;
using UnityEngine;

namespace FlexNyx.Save
{
    /// <summary>
    /// Three save spots. Spot 1 is the old save.json, so nobody loses anything; spots 2 and 3 are save2.json and save3.json, each with its own backup.
    /// What belongs to the player and not to a story (sound, controls, glow, purchases) lives in shared.json and is the same in every spot.
    /// </summary>
    public static partial class GameState
    {
        public const int Slots = 3;
        [Serializable] class Shared { public int last = -1; public bool made, told; public Settings settings = new Settings(); public Entitlements entitlements = new Entitlements(); public int flySpeed = 1, runSpeed = 1; public bool glow = true, softFlash; }
        static readonly ISaveStorage[] stores = new ISaveStorage[Slots]; static readonly SaveData[] peek = new SaveData[Slots]; static ISaveStorage sharedStore; static Shared shared; static string sharedWas; static int slot = -1;
        static ISaveStorage Store(int i) => stores[i] ?? (stores[i] = new LocalFileStorage(null, i == 0 ? "save" : "save" + (i + 1)));

        /// <summary>Just before a save is written (levels put their last numbers in), and just after.</summary>
        public static event Action Saving, Saved;
        /// <summary>A level can say "not now": in a fall, a fade or a film.</summary>
        public static Func<bool> CanAutosave;
        public static bool Dirty => dirty;
        /// <summary>The spot in use, 0 to 2.</summary>
        public static int Slot { get { EnsureLoaded(); return slot; } }
        /// <summary>"The game saves by itself" is said once, ever.</summary>
        public static bool ToldAutosave { get { ReadShared(); return shared.told; } set { ReadShared(); shared.told = value; WriteShared(); } }

        /// <summary>Has anything been played in this save?</summary>
        public static bool Used(SaveData d)
        {
            if (d == null) return false; foreach (var r in d.realms) if (r.runTime > 0f) return true;
            return d.progress.storySeen.Count > 0 || d.progress.levels.Count > 0 || d.wallet.moths > 0 || d.stats.lifetimeMoths > 0 || d.hub.hasSpot;
        }
        /// <summary>What is in a spot, to look at; null when it is empty.</summary>
        public static SaveData Look(int i)
        {
            EnsureLoaded(); if (i == slot) return Used(data) ? data : null; if (peek[i] == null) peek[i] = ReadSlot(i); return Used(peek[i]) ? peek[i] : null;
        }
        public static bool AnySave { get { for (int i = 0; i < Slots; i++) if (Look(i) != null) return true; return false; } }

        /// <summary>While the scenes under "Movies" play, the game works on a copy and nothing is written.</summary>
        public static bool Watching { get; private set; }
        public static void BeginWatching() { EnsureLoaded(); if (Watching) return; SaveIfDirty(); kept = data; data = Copy(data); Watching = true; }
        public static void EndWatching() { if (!Watching) return; Watching = false; data = kept; kept = null; dirty = false; }
        static SaveData kept;
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void NotWatching() => EndWatching();

        /// <summary>Plays on in this spot.</summary>
        public static void Use(int i)
        {
            EnsureLoaded(); if (i == slot) { shared.last = i; WriteShared(); return; } SaveIfDirty(); slot = i; peek[i] = null; data = null; shared.last = i; WriteShared(); EnsureLoadedIn(i);
        }
        /// <summary>A new game in this spot. Whatever was there stays as its backup file until the next save.</summary>
        public static void StartNew(int i, string difficulty)
        {
            EnsureLoaded(); if (i != slot) SaveIfDirty(); slot = i; peek[i] = null; data = new SaveData(); data.Realm("earth"); ShareInto(data); data.settings.difficulty = difficulty; data.settings.difficultyPicked = true; data.settings.easyOffered = false; data.progress.storySeen.Add("start"); Save();
        }
        public static void Delete(int i)
        {
            EnsureLoaded(); Store(i).Delete(); peek[i] = null; if (i == slot) { data = null; dirty = false; slot = -1; } if (shared.last == i) shared.last = -1; WriteShared(); EnsureLoaded();
        }

        static void EnsureLoadedIn(int i) { data = ReadSlot(i) ?? new SaveData(); Migrate(data); ShareInto(data); data.lives.Settle(NowMs); dirty = false; }
        static SaveData ReadSlot(int i)
        {
            var s = Store(i); var d = Parse(s.TryRead(out var json) ? json : null); if (d != null || !s.TryReadBackup(out var bak)) return d;
            d = Parse(bak); if (d != null) { LoadedFromBackup = true; Debug.LogWarning("[Flex & Nyx] Save " + (i + 1) + " was damaged; restored the backup."); } return d;
        }
        /// <summary>The last one played; without that, the newest one there is; without any, the first.</summary>
        static void PickSlot()
        {
            ReadShared(); if (slot >= 0) return; slot = shared.last; if (slot >= 0 && slot < Slots && Used(peek[slot] = ReadSlot(slot))) return; long best = -1; slot = 0; for (int i = 0; i < Slots; i++) { var d = peek[i] = ReadSlot(i); if (Used(d) && d.savedAtUnixMs > best) { best = d.savedAtUnixMs; slot = i; } }
        }

        // ---------------------------------------------------------------- shared by all spots

        static void ReadShared()
        {
            if (shared != null) return; if (sharedStore == null) sharedStore = new LocalFileStorage(null, "shared"); foreach (bool bak in new[] { false, true }) { if (shared != null) break; if (bak ? sharedStore.TryReadBackup(out var j) : sharedStore.TryRead(out j)) try { shared = JsonUtility.FromJson<Shared>(j); } catch (Exception) { shared = null; } }
            if (shared == null) shared = new Shared(); sharedWas = JsonUtility.ToJson(shared);
        }
        static void WriteShared() { string j = JsonUtility.ToJson(shared); if (j == sharedWas) return; try { sharedStore.Write(j); sharedWas = j; } catch (Exception e) { Debug.LogError("[Flex & Nyx] Settings could not be saved: " + e.Message); } }
        static T Copy<T>(T t) => JsonUtility.FromJson<T>(JsonUtility.ToJson(t));
        static void ShareInto(SaveData d)
        {
            if (!shared.made) { ShareFrom(d); return; }      // the first time: what the old save had counts for everyone
            var own = d.settings; d.settings = Copy(shared.settings); d.settings.difficulty = own.difficulty; d.settings.difficultyPicked = own.difficultyPicked; d.settings.easyOffered = own.easyOffered; d.entitlements = Copy(shared.entitlements); foreach (var r in d.realms) { r.flySpeed = shared.flySpeed; r.runSpeed = shared.runSpeed; r.glow = shared.glow; r.softFlash = shared.softFlash; }
        }
        static void ShareFrom(SaveData d)
        {
            shared.made = true; shared.settings = Copy(d.settings); shared.entitlements = Copy(d.entitlements); foreach (var r in d.realms) { shared.flySpeed = r.flySpeed; shared.runSpeed = r.runSpeed; shared.glow = r.glow; shared.softFlash = r.softFlash; break; } WriteShared();
        }
    }
}
