// Turns Data/Exported/Worlds.json (made by unity/Tools/exporter from index8.html) into
// WorldData, LevelData and GameDatabase assets. Existing assets are updated in place,
// so references to them never break. Runs automatically when Worlds.json changes or the
// database is missing; also from the menu Flex and Nyx > Import Exported Data.
// This assembly only compiles once the Newtonsoft JSON package is installed.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using FlexNyx.Data;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    public static class DataImporter
    {
        public const string WorldsJsonPath = "Assets/FlexNyx/Data/Exported/Worlds.json";
        const string WorldsDir = "Assets/FlexNyx/Data/Worlds";
        const string LevelsDir = "Assets/FlexNyx/Data/Levels";
        public const string DatabasePath = "Assets/FlexNyx/Data/GameDatabase.asset";

        [MenuItem("Flex and Nyx/Import Exported Data")]
        public static void ImportAll()
        {
            if (!File.Exists(WorldsJsonPath))
            {
                Debug.LogError("[Flex & Nyx] Missing " + WorldsJsonPath + ". Run the exporter first.");
                return;
            }

            JObject root;
            try { root = JObject.Parse(File.ReadAllText(WorldsJsonPath)); }
            catch (System.Exception e)
            {
                Debug.LogError("[Flex & Nyx] Could not read Worlds.json: " + e.Message);
                return;
            }

            if (!(root["WORLDS"] is JArray worldsJson))
            {
                Debug.LogError("[Flex & Nyx] Worlds.json has no WORLDS table.");
                return;
            }

            var db = LoadOrCreate<GameDatabase>(DatabasePath);
            db.worlds.Clear();
            int levelCount = 0;
            var warnings = new List<string>();

            foreach (var wToken in worldsJson)
            {
                if (!(wToken is JObject w)) continue;
                string worldId = Str(w, "id");
                if (string.IsNullOrEmpty(worldId)) continue;

                var world = LoadOrCreate<WorldData>(WorldsDir + "/" + worldId + ".asset");
                world.id = worldId;
                world.displayName = Str(w, "name");
                world.element = Str(w, "element");
                world.icon = Str(w, "icon");
                world.color = HexColor(Str(w, "color"), Color.white);
                world.borderColor = HexColor(Str(w, "border"), world.color);
                world.glowColor = RgbColor(Str(w, "glow"), world.borderColor);
                world.unlockedAtStart = Bool(w, "unlocked");
                world.isSecret = Bool(w, "hidden");
                world.unlockHint = Str(w, "skinReqName");
                world.levels.Clear();

                if (w["levels"] is JArray levelsJson)
                {
                    foreach (var lToken in levelsJson)
                    {
                        if (!(lToken is JObject l)) continue;
                        string levelId = Str(l, "id");
                        if (string.IsNullOrEmpty(levelId)) continue;

                        var level = LoadOrCreate<LevelData>(LevelsDir + "/" + worldId + "/" + levelId + ".asset");
                        FillLevel(level, l, worldId, warnings);
                        EditorUtility.SetDirty(level);
                        world.levels.Add(level);
                        levelCount++;
                    }
                }

                EditorUtility.SetDirty(world);
                db.worlds.Add(world);
            }

            // Secret worlds: which hub hides them and their keys.
            if (root["SECRETS"] is JObject secrets)
            {
                foreach (var prop in secrets.Properties())
                {
                    if (!(prop.Value is JObject sec)) continue;
                    var world = db.worlds.Find(x => x != null && x.id == prop.Name);
                    if (world == null) { warnings.Add("Secret world " + prop.Name + " has no WORLDS entry"); continue; }
                    world.isSecret = true;
                    world.parentWorldId = Str(sec, "parent");
                    world.keys.Clear();
                    if (sec["keys"] is JArray keys)
                        foreach (var k in keys)
                            if (k is JObject ko)
                                world.keys.Add(new SecretKey { levelId = Str(ko, "lvl"), levelName = Str(ko, "name"), clue = Str(ko, "clue"), sense = Str(ko, "sense") });
                    EditorUtility.SetDirty(world);
                }
            }

            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();

            foreach (var msg in warnings) Debug.LogWarning("[Flex & Nyx] " + msg);
            Debug.Log($"[Flex & Nyx] Imported {db.worlds.Count} worlds and {levelCount} levels.");
            ImportStory();
        }

        public const string StoryJsonPath = "Assets/FlexNyx/Data/Exported/Story.json";
        public const string StoryDbPath = "Assets/FlexNyx/Resources/StoryDb.asset";

        /// <summary>Story.json (the HTML STORY table) -> Resources/StoryDb.asset.</summary>
        [MenuItem("Flex and Nyx/Import Story Text")]
        public static void ImportStory()
        {
            if (!File.Exists(StoryJsonPath)) { Debug.LogWarning("[Flex & Nyx] Missing " + StoryJsonPath); return; }
            JObject root;
            try { root = JObject.Parse(File.ReadAllText(StoryJsonPath)); }
            catch (System.Exception e) { Debug.LogError("[Flex & Nyx] Story.json: " + e.Message); return; }
            if (!(root["STORY"] is JObject story)) { Debug.LogError("[Flex & Nyx] Story.json has no STORY table."); return; }

            EnsureFolder("Assets/FlexNyx/Resources");
            var sdb = LoadOrCreate<StoryDb>(StoryDbPath);
            sdb.stories.Clear();
            foreach (var prop in story.Properties())
            {
                if (!(prop.Value is JObject so)) continue;
                var st = new StoryDb.Story { id = prop.Name, title = Str(so, "title") };
                if (so["panels"] is JArray panels)
                    foreach (var pt in panels)
                        if (pt is JObject po)
                            st.panels.Add(new StoryDb.Panel { art = Str(po, "art"), world = Str(po, "w"), speaker = Str(po, "sp"), text = Str(po, "tx"), bond = Bool(po, "bond") });
                sdb.stories.Add(st);
            }
            EditorUtility.SetDirty(sdb);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Flex & Nyx] Imported {sdb.stories.Count} story scenes.");
        }

        static void FillLevel(LevelData level, JObject l, string worldId, List<string> warnings)
        {
            level.id = Str(l, "id");
            level.worldId = worldId;
            level.displayName = Str(l, "name");
            level.description = Str(l, "desc");
            level.icon = Str(l, "icon");
            level.durationSeconds = Float(l, "duration", 0f);
            level.biomeIndex = (int)Float(l, "biomeIdx", 0f);
            level.isTutorial = Bool(l, "isTutorial");
            level.isHard = Bool(l, "hard");
            level.rewardSkinId = Str(l, "reward");

            bool isBoss = Bool(l, "isBoss");
            bool is3D = Bool(l, "is3D");
            bool ground = Bool(l, "ground");
            level.playType = isBoss ? PlayType.Boss
                : is3D ? PlayType.Flight3D
                : ground ? PlayType.OnFoot
                : PlayType.Flying;

            // The Great Owl has no bossType in the HTML game; every other boss does.
            level.bossType = isBoss ? Str(l, "bossType", "owl") : "";

            level.theme = Str(l, "theme");
            level.flightSpeedMultiplier = Float(l, "spd3D", 1f);
            level.flightStyle = ParseStyle(Str(l, "mode"), level.id, warnings);

            level.groundTheme = Str(l, "groundTheme");
            level.chunks.Clear();
            if (l["groundSeq"] is JArray seq)
                foreach (var c in seq)
                    if (c.Type == JTokenType.String) level.chunks.Add((string)c);
        }

        static FlightStyle ParseStyle(string mode, string levelId, List<string> warnings)
        {
            switch (mode)
            {
                case "": return FlightStyle.Standard;
                case "rings": return FlightStyle.Rings;
                case "shoot": return FlightStyle.Shoot;
                case "outrun": return FlightStyle.Outrun;
                case "current": return FlightStyle.Current;
                case "fork": return FlightStyle.Fork;
                case "rescue": return FlightStyle.Rescue;
                case "deliver": return FlightStyle.Deliver;
                default:
                    warnings.Add($"Level {levelId}: unknown 3D mode '{mode}', using Standard.");
                    return FlightStyle.Standard;
            }
        }

        // ---- helpers ----

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        static string Str(JObject o, string key, string fallback = "")
        {
            var t = o[key];
            if (t == null || t.Type == JTokenType.Null) return fallback;
            return t.Type == JTokenType.String ? (string)t : t.ToString();
        }

        static bool Bool(JObject o, string key)
        {
            var t = o[key];
            if (t == null) return false;
            if (t.Type == JTokenType.Boolean) return (bool)t;
            if (t.Type == JTokenType.Integer || t.Type == JTokenType.Float) return (double)t != 0;
            return false;
        }

        static float Float(JObject o, string key, float fallback)
        {
            var t = o[key];
            if (t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float)) return (float)t;
            if (t != null && t.Type == JTokenType.String &&
                float.TryParse((string)t, NumberStyles.Float, CultureInfo.InvariantCulture, out var f)) return f;
            return fallback;
        }

        static Color HexColor(string hex, Color fallback)
        {
            return !string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out var c) ? c : fallback;
        }

        // "144,96,255" -> Color
        static Color RgbColor(string rgb, Color fallback)
        {
            if (string.IsNullOrEmpty(rgb)) return fallback;
            var parts = rgb.Split(',');
            if (parts.Length < 3) return fallback;
            var v = new float[3];
            for (int i = 0; i < 3; i++)
                if (!float.TryParse(parts[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v[i])) return fallback;
            return new Color(v[0] / 255f, v[1] / 255f, v[2] / 255f);
        }
    }

    /// <summary>Re-imports when Worlds.json changes, and once if the database is missing.</summary>
    [InitializeOnLoad]
    class DataImporterAuto : AssetPostprocessor
    {
        static DataImporterAuto()
        {
            EditorApplication.delayCall += () =>
            {
                if (File.Exists(DataImporter.WorldsJsonPath) &&
                    AssetDatabase.LoadAssetAtPath<GameDatabase>(DataImporter.DatabasePath) == null)
                    DataImporter.ImportAll();
                else if (File.Exists(DataImporter.StoryJsonPath) &&
                    AssetDatabase.LoadAssetAtPath<StoryDb>(DataImporter.StoryDbPath) == null)
                    DataImporter.ImportStory();
            };
        }

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (var p in imported)
            {
                if (p == DataImporter.WorldsJsonPath)
                {
                    EditorApplication.delayCall += DataImporter.ImportAll;
                    return;
                }
                if (p == DataImporter.StoryJsonPath) { EditorApplication.delayCall += DataImporter.ImportStory; return; }
            }
        }
    }
}
