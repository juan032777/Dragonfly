using System.Collections.Generic;
using System.IO;
using FlexNyx.Data;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.EditorTools
{
    /// <summary>
    /// Import rules for the Blender characters in Art/Characters:
    /// legacy animation with clean clip names, URP Lit materials built from CharacterMaterials.json,
    /// and Resources/CharacterModels.asset kept pointing at the models.
    /// </summary>
    [NoAutoStaticsCleanup]
    partial class CharacterImport : AssetPostprocessor
    {
        const string Folder = "Assets/FlexNyx/Art/Characters/";
        const string MaterialTable = Folder + "CharacterMaterials.json";
        const string SetPath = "Assets/FlexNyx/Resources/CharacterModels.asset";
        static readonly string[] WoodFolk = { "LeafBaby", "ShadowMoth", "RolyBeetle", "WoodOwlet", "JungleMonkey", "RotHand", "SneezeShroom", "OwlEyes", "CeibahHand", "CeibahDoor" };
        static readonly HashSet<string> Loops = new HashSet<string> { "Idle", "Run", "Fall", "Ride", "Fly", "Hover", "Dive", "Glide", "Walk", "Aim", "Sing", "Talk", "Sleepwalk", "Sit", "Party", "Lurk", "Swim", "Chase", "AimOne", "AimTwo", "AimBig", "Nap", "Play", "Listen", "Dance", "Stuck", "Climb", "Knot", "Sad", "Cheer", "Hide", "Tumble", "LeanLeft", "LeanRight", "March", "Float", "Dizzy", "Gallop", "Dash", "Duck", "Scared", "Air", "Trapped", "BowStay", "Curl", "Cry", "Hold", "Laugh", "Sleep", "Cling", "Hop", "GeraldHop", "Flail", "OopsStay", "Hang", "Wave", "Tickle", "Gust", "Cloak", "Stunned", "Watch", "Calm", "Stare", "Still", "Shut", "Wide", "Grounded", "CryQuiet", "CryHard", "Hum", "Nuzzle" };

        [System.Serializable] class MatEntry { public string name; public float[] color; public float metallic, smoothness; public float[] emission; public float emissionStrength, alpha; }
        [System.Serializable] class MatTable { public MatEntry[] materials; }

        public override uint GetVersion() => 13;

        bool IsCharacter => assetPath.StartsWith(Folder) && assetPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase);

        void OnPreprocessModel()
        {
            if (!IsCharacter) return;
            var mi = (ModelImporter)assetImporter;
            mi.globalScale = 1f;
            mi.useFileScale = true;
            mi.bakeAxisConversion = false;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importBlendShapes = false;
            mi.importVisibility = false;
            { string file = Path.GetFileName(assetPath); mi.isReadable = file.StartsWith("Flex") || file.StartsWith("Nyx") || file.StartsWith("Grey") || file.StartsWith("Heron") || file.StartsWith("Duck") || file.StartsWith("Heru") || System.Array.IndexOf(WoodFolk, Path.GetFileNameWithoutExtension(file)) >= 0 || file.StartsWith("GreatOwl") || file.StartsWith("Kin") || file.StartsWith("Heartglow") || file.StartsWith("FrogBaby"); }      // the cartoon look adds an outline to their mesh (Toon.cs)
            mi.meshCompression = ModelImporterMeshCompression.Low;
            mi.optimizeMeshPolygons = true;
            mi.optimizeMeshVertices = true;
            mi.animationType = ModelImporterAnimationType.Legacy;
            mi.importAnimation = true;
            mi.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            context.DependsOnSourceAsset(MaterialTable);
        }

        void OnPreprocessAnimation()
        {
            if (!IsCharacter) return;
            var mi = (ModelImporter)assetImporter;
            var clips = mi.defaultClipAnimations;
            foreach (var c in clips)
            {
                string take = c.takeName;
                c.name = take.Substring(take.LastIndexOf('|') + 1);
                bool loop = Loops.Contains(c.name);
                c.loopTime = loop;
                c.wrapMode = loop ? WrapMode.Loop : WrapMode.ClampForever;
            }
            mi.clipAnimations = clips;
        }

        void OnPreprocessMaterialDescription(MaterialDescription description, Material material, AnimationClip[] animations)
        {
            if (!IsCharacter) return;
            var entry = Lookup(description.materialName);
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit != null) material.shader = lit;
            if (entry == null) return;

            var c = new Color(entry.color[0], entry.color[1], entry.color[2], entry.alpha);
            material.SetColor("_BaseColor", c);
            material.SetColor("_Color", c);
            material.SetFloat("_Metallic", entry.metallic);
            material.SetFloat("_Smoothness", entry.smoothness);

            if (entry.emissionStrength > 0f)
            {
                var e = new Color(entry.emission[0], entry.emission[1], entry.emission[2]) * entry.emissionStrength;
                material.SetColor("_EmissionColor", e);
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }

            if (entry.alpha < 0.99f) // wings: see-through and visible from both sides
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetFloat("_Cull", (float)CullMode.Off);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetOverrideTag("RenderType", "Transparent");
                material.renderQueue = (int)RenderQueue.Transparent;
                if (entry.name.StartsWith("Nyx_wing")) // stained glass with its own shader: under Unity's own light the panes wash out
                {
                    var wing = Shader.Find("FlexNyx/Nyx Wing"); if (wing == null) return;
                    material.shader = wing; material.renderQueue = (int)RenderQueue.Transparent; c = new Color(entry.emission[0], entry.emission[1], entry.emission[2], 0.72f); material.SetColor("_BaseColor", c);
                }
            }
        }

        static MatTable table;
        static System.DateTime tableTime;
        static MatEntry Lookup(string name)
        {
            if (!File.Exists(MaterialTable)) return null;
            // Reload when the file changes, so editing the colours re-colours on the next import.
            var t = File.GetLastWriteTimeUtc(MaterialTable);
            if (table == null || t != tableTime)
            {
                table = JsonUtility.FromJson<MatTable>(File.ReadAllText(MaterialTable));
                tableTime = t;
            }
            if (table?.materials == null) return null;
            foreach (var m in table.materials) if (m.name == name) return m;
            return null;
        }

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            foreach (var p in imported)
            {
                if (p == MaterialTable) table = null;
                if (p.StartsWith(Folder)) { EditorApplication.delayCall -= EnsureModelSet; EditorApplication.delayCall += EnsureModelSet; }
            }
        }

        [InitializeOnLoadMethod]
        static void OnLoad() => EditorApplication.delayCall += EnsureModelSet;

        /// <summary>Creates or refreshes Resources/CharacterModels.asset, re-importing models that came in before these rules existed.</summary>
        static void EnsureModelSet()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var flex = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Flex.fbx");
            var nyx = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Nyx.fbx");
            var flexHD = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Flex_HD.fbx");
            var nyxHD = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Nyx_HD.fbx");
            // A model imported before these rules compiled has no legacy Animation: re-import it once per session.
            foreach (var go in new[] { flex, nyx, flexHD, nyxHD })
            {
                if (go == null || go.GetComponentInChildren<Animation>() != null) continue;
                string path = AssetDatabase.GetAssetPath(go), key = "FlexNyx.Reimported." + path;
                if (SessionState.GetBool(key, false)) continue;
                SessionState.SetBool(key, true);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                return; // the import calls back here when done
            }
            if (flex == null && nyx == null) return;
            var set = AssetDatabase.LoadAssetAtPath<CharacterModelSet>(SetPath);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<CharacterModelSet>();
                AssetDatabase.CreateAsset(set, SetPath);
            }
            var greys = System.Array.ConvertAll(new[] { "Scout", "Trooper", "Shield", "Sniper", "Captain" }, k => AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "Grey" + k + "Lite.fbx"));
            bool same = set.greys != null && set.greys.Length == greys.Length; for (int i = 0; same && i < greys.Length; i++) same = set.greys[i] == greys[i];
            var night = System.Array.ConvertAll(new[] { "MysticFox", "FolkElder", "FolkGranny", "FolkTrickster", "FolkSprout", "Siren" }, k => AssetDatabase.LoadAssetAtPath<GameObject>(Folder + k + "Lite.fbx"));
            same = same && set.night != null && set.night.Length == night.Length; for (int i = 0; same && i < night.Length; i++) same = set.night[i] == night[i];
            var thunder = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "ThunderbirdLite.fbx"); same = same && set.thunder == thunder;
            var bigs = System.Array.ConvertAll(new[] { "Walker", "StoneGiant", "GiantFrog", "ElderPike", "CrabKing", "CrabThrone", "OldEcho", "WaveDolphin", "WaveDolphinBaby", "GloomBat", "Heron", "FrogBabyGreen", "FrogBabyOrange", "FrogBabyBlue", "FrogBabyPink", "FrogBabyPurple", "DuckTrooper", "DuckCaptain", "Heru", "LeafBaby", "ShadowMoth", "RolyBeetle", "WoodOwlet", "JungleMonkey", "RotHand", "SneezeShroom", "GreatOwl", "Heartglow", "OwlEyes", "CeibahHand", "CeibahDoor", "Kin" }, k => AssetDatabase.LoadAssetAtPath<GameObject>(Folder + k + (k.StartsWith("FrogBaby") || k.StartsWith("Duck") || System.Array.IndexOf(WoodFolk, k) >= 0 ? ".fbx" : "Lite.fbx"))); same = same && set.bigs != null && set.bigs.Length == bigs.Length; for (int i = 0; same && i < bigs.Length; i++) same = set.bigs[i] == bigs[i];
            if (same && set.flex == flex && set.nyx == nyx && set.flexHD == flexHD && set.nyxHD == nyxHD) return;
            set.greys = greys;
            set.night = night;
            set.thunder = thunder;
            set.bigs = bigs;
            set.flex = flex;
            set.nyx = nyx;
            set.flexHD = flexHD;
            set.nyxHD = nyxHD;
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssetIfDirty(set);
            Debug.Log("[Flex & Nyx] Character models linked (Resources/CharacterModels.asset).");
        }
    }
}
