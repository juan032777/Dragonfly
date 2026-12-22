using System;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace FlexNyx.Save
{
    /// <summary>Where save files live. Local file now; iCloud / Google Play Games / console saves later.</summary>
    public interface ISaveStorage
    {
        bool TryRead(out string json);
        bool TryReadBackup(out string json);
        void Write(string json);
    }

    /// <summary>
    /// save.json in the app's private folder. Writes go to a temp file first, the old file is kept
    /// as save.bak, then the temp file replaces it, so a crash mid-write never loses the save.
    /// </summary>
    public class LocalFileStorage : ISaveStorage
    {
        readonly string path, backupPath, tempPath;

        public LocalFileStorage(string folder = null)
        {
            folder = folder ?? Application.persistentDataPath;
            path = Path.Combine(folder, "save.json");
            backupPath = Path.Combine(folder, "save.bak");
            tempPath = Path.Combine(folder, "save.tmp");
        }

        public bool TryRead(out string json) => TryReadFile(path, out json);
        public bool TryReadBackup(out string json) => TryReadFile(backupPath, out json);

        static bool TryReadFile(string p, out string json)
        {
            json = null;
            try { if (File.Exists(p)) json = File.ReadAllText(p); }
            catch (Exception e) { Debug.LogWarning("[Flex & Nyx] Could not read " + p + ": " + e.Message); }
            return !string.IsNullOrEmpty(json);
        }

        public void Write(string json)
        {
            File.WriteAllText(tempPath, json);
            if (File.Exists(path))
            {
                if (File.Exists(backupPath)) File.Delete(backupPath);
                File.Move(path, backupPath);
            }
            File.Move(tempPath, path);
        }
    }

    /// <summary>
    /// The single source of truth for the player's save. Load once at startup, change
    /// GameState.Data, call MarkDirty(); it saves when the app goes to the background or quits,
    /// and whenever Save() is called (level end, purchase).
    /// </summary>
    [NoAutoStaticsCleanup] // keep state across Play mode; nothing here should reset
    public static partial class GameState
    {
        static ISaveStorage storage;
        static SaveData data;
        static bool dirty;

        public static SaveData Data { get { EnsureLoaded(); return data; } }
        public static bool LoadedFromBackup { get; private set; }

        public static long NowMs => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        /// <summary>Swap storage (tests, cloud). Call before first use.</summary>
        public static void UseStorage(ISaveStorage s) { storage = s; data = null; }

        static void EnsureLoaded()
        {
            if (data != null) return;
            if (storage == null) storage = new LocalFileStorage();
            data = Parse(storage.TryRead(out var json) ? json : null);
            if (data == null && storage.TryReadBackup(out var bak))
            {
                data = Parse(bak);
                LoadedFromBackup = data != null;
                if (LoadedFromBackup) Debug.LogWarning("[Flex & Nyx] Save was damaged; restored the backup.");
            }
            if (data == null) data = new SaveData();
            Migrate(data);
            data.lives.Settle(NowMs);
        }

        static SaveData Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            try
            {
                var d = JsonUtility.FromJson<SaveData>(json);
                return d != null && d.version > 0 ? d : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Flex & Nyx] Save could not be read: " + e.Message);
                return null;
            }
        }

        /// <summary>Upgrade older save versions here as the format changes.</summary>
        static void Migrate(SaveData d)
        {
            if (d.version < SaveData.CurrentVersion)
            {
                // version 1 is the first; future steps go here, one per version.
                d.version = SaveData.CurrentVersion;
                dirty = true;
            }
        }

        public static void MarkDirty() => dirty = true;

        public static void Save()
        {
            EnsureLoaded();
            data.savedAtUnixMs = NowMs;
            try
            {
                storage.Write(JsonUtility.ToJson(data, true));
                dirty = false;
            }
            catch (Exception e) { Debug.LogError("[Flex & Nyx] Save failed: " + e.Message); }
        }

        public static void SaveIfDirty() { if (dirty) Save(); }

        // ---- common changes, so game code doesn't repeat the rules ----

        public static void AddMoths(int amount)
        {
            if (amount <= 0) return;
            Data.wallet.moths += amount;
            data.stats.lifetimeMoths += amount;
            MarkDirty();
        }

        public static bool SpendMoths(int amount)
        {
            if (amount < 0 || Data.wallet.moths < amount) return false;
            data.wallet.moths -= amount;
            MarkDirty();
            return true;
        }

        /// <summary>Record a finished level, keeping the best of each value (HTML triggerLevelClear).</summary>
        public static void RecordLevel(string levelId, int score, int stars, int moths)
        {
            var p = Data.progress;
            var rec = p.Level(levelId);
            if (rec == null) { rec = new LevelRecord { id = levelId }; p.levels.Add(rec); }
            rec.score = Math.Max(rec.score, score);
            rec.stars = Math.Max(rec.stars, stars);
            rec.moths = Math.Max(rec.moths, moths);
            data.stats.levelsCleared++;
            data.stats.mothsInOneLevelBest = Math.Max(data.stats.mothsInOneLevelBest, moths);
            data.progress.mapLastLevel = levelId;
            MarkDirty();
        }

        /// <summary>Remembers hidden things found in a finished level (bits add up over several runs).</summary>
        public static void RecordFound(string levelId, int bits)
        {
            var rec = Data.progress.Level(levelId);
            if (rec == null || (rec.found | bits) == rec.found) return;
            rec.found |= bits;
            MarkDirty();
        }

        public static void DefeatBoss(string bossId)
        {
            if (!Data.progress.defeatedBosses.Contains(bossId)) data.progress.defeatedBosses.Add(bossId);
            data.stats.bossDefeats++;
            MarkDirty();
        }

        public static void MarkStorySeen(string sceneId)
        {
            if (!Data.progress.storySeen.Contains(sceneId)) { data.progress.storySeen.Add(sceneId); MarkDirty(); }
        }
    }
}
