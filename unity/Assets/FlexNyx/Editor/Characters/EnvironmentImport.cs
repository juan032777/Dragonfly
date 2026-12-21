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
    /// Import rules for hub props in Art/Environments/&lt;Hub&gt;/: static meshes, no animation, URP Lit materials from
    /// that folder's EnvMaterials.json with GPU instancing on (the hub draws trees and rocks instanced), and
    /// Resources/HubProps_&lt;hub&gt;.asset kept listing the models.
    /// </summary>
    [NoAutoStaticsCleanup]
    partial class EnvironmentImport : AssetPostprocessor
    {
        const string Root = "Assets/FlexNyx/Art/Environments/";

        [System.Serializable] class MatEntry { public string name; public float[] color; public float metallic, smoothness; public float[] emission; public float emissionStrength, alpha; }
        [System.Serializable] class MatTable { public MatEntry[] materials; }

        public override uint GetVersion() => 2;

        bool IsProp => assetPath.StartsWith(Root) && assetPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase);
        string Folder => Path.GetDirectoryName(assetPath).Replace('\\', '/') + "/";

        void OnPreprocessModel()
        {
            if (!IsProp) return;
            var mi = (ModelImporter)assetImporter;
            mi.globalScale = 1f;
            mi.useFileScale = true;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importBlendShapes = false;
            mi.importAnimation = false;
            mi.animationType = ModelImporterAnimationType.None;
            mi.isReadable = false;
            mi.meshCompression = ModelImporterMeshCompression.Medium;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            context.DependsOnSourceAsset(Folder + "EnvMaterials.json");
        }

        void OnPreprocessMaterialDescription(MaterialDescription description, Material material, AnimationClip[] animations)
        {
            if (!IsProp) return;
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit != null) material.shader = lit;
            material.enableInstancing = true;
            var e = Lookup(Folder + "EnvMaterials.json", description.materialName);
            if (e == null) return;
            var c = new Color(e.color[0], e.color[1], e.color[2], e.alpha);
            material.SetColor("_BaseColor", c);
            material.SetColor("_Color", c);
            material.SetFloat("_Metallic", e.metallic);
            material.SetFloat("_Smoothness", e.smoothness);
            if (e.emissionStrength > 0f)
            {
                material.SetColor("_EmissionColor", new Color(e.emission[0], e.emission[1], e.emission[2]) * e.emissionStrength);
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            if (e.alpha < 0.99f)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetFloat("_Cull", (float)CullMode.Off);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.SetOverrideTag("RenderType", "Transparent");
                material.renderQueue = (int)RenderQueue.Transparent;
            }
        }

        static readonly Dictionary<string, (MatTable table, System.DateTime time)> tables = new Dictionary<string, (MatTable, System.DateTime)>();
        static MatEntry Lookup(string path, string name)
        {
            var time = File.Exists(path) ? File.GetLastWriteTimeUtc(path) : default;
            if (!tables.TryGetValue(path, out var cached) || cached.time != time)
            {
                cached = (File.Exists(path) ? JsonUtility.FromJson<MatTable>(File.ReadAllText(path)) : null, time);
                tables[path] = cached;   // reload when the file changes
            }
            var t = cached.table;
            if (t?.materials == null) return null;
            foreach (var m in t.materials) if (m.name == name) return m;
            return null;
        }

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            var hubs = new HashSet<string>();
            foreach (var p in imported)
            {
                if (!p.StartsWith(Root)) continue;
                if (p.EndsWith("EnvMaterials.json")) tables.Clear();
                var rel = p.Substring(Root.Length);
                int slash = rel.IndexOf('/');
                if (slash > 0) hubs.Add(rel.Substring(0, slash));
            }
            foreach (var h in hubs) { string hub = h; EditorApplication.delayCall += () => RefreshSet(hub); }
        }

        [InitializeOnLoadMethod]
        static void OnLoad()
        {
            EditorApplication.delayCall += () =>
            {
                if (!Directory.Exists(Root)) return;
                foreach (var dir in Directory.GetDirectories(Root)) RefreshSet(Path.GetFileName(dir));
            };
        }

        static void RefreshSet(string hubFolder)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            string hubId = hubFolder.ToLowerInvariant();
            string setPath = "Assets/FlexNyx/Resources/HubProps_" + hubId + ".asset";
            var set = AssetDatabase.LoadAssetAtPath<PropSet>(setPath);
            if (set == null) { set = ScriptableObject.CreateInstance<PropSet>(); AssetDatabase.CreateAsset(set, setPath); }
            var list = new List<GameObject>();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Root + hubFolder }))
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (go != null) list.Add(go);
            }
            list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            bool same = list.Count == set.props.Count;
            for (int i = 0; same && i < list.Count; i++) same = list[i] == set.props[i];
            if (same) return;
            set.props = list;
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssetIfDirty(set);
            Debug.Log($"[Flex & Nyx] Hub props linked: {list.Count} models in Resources/HubProps_{hubId}.asset");
        }
    }
}
