// The small web build P plays in his iPhone's browser: a start page plus the Earth realm, Ancient Forest and Frog Bog.
// Menu: Flex and Nyx > Build Web Test. Output goes to unity/Builds/Web (ignored by Git, never committed).
// Needs Unity's Web Build Support module. The live HTML game is not touched by any of this.
using System.IO;
using FlexNyx.Data;
using FlexNyx.Gameplay;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    static class WebPilotBuild
    {
        const string MenuPath = "Assets/FlexNyx/Scenes/" + WebPilot.MenuScene + ".unity";
        const string KeepDir = "Assets/FlexNyx/Resources/ShaderKeep";
        const string Output = "Builds/Web";

        [MenuItem("Flex and Nyx/Build Web Test")]
        static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            KeepShaders();
            BuildMenuScene();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            { Debug.LogError("[Flex & Nyx] Web Build Support is not installed for this Unity version (Unity Hub > Installs > Add modules)."); return; }

            var web = NamedBuildTarget.WebGL;
            bool strip = PlayerSettings.stripEngineCode;
            PlayerSettings.stripEngineCode = false;                                  // shapes are made in code, which stripping can't see
            PlayerSettings.SetManagedStrippingLevel(web, ManagedStrippingLevel.Minimal);
            PlayerSettings.WebGL.template = "PROJECT:FlexNyxPilot";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;                       // works on any plain web host
            PlayerSettings.WebGL.dataCaching = true;
            EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;   // what iPhones and Android phones read directly
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { MenuPath, "Assets/FlexNyx/Scenes/Test_Realm.unity", "Assets/FlexNyx/Scenes/Test_Flying.unity", "Assets/FlexNyx/Scenes/Test_OnFoot.unity", "Assets/FlexNyx/Scenes/Test_CutsceneLook.unity" },
                locationPathName = Output, target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, options = BuildOptions.None,
            });
            PlayerSettings.stripEngineCode = strip;
            var s = report.summary;
            // The page asks for its files with this number, so a phone never mixes files of two builds (that crashed Safari). Copy version.txt online too.
            string stamp = System.DateTime.Now.ToString("MMdd-HHmm"), page = Output + "/index.html"; if (File.Exists(page)) { File.WriteAllText(page, File.ReadAllText(page).Replace("BUILDSTAMP", stamp)); File.WriteAllText(Output + "/version.txt", stamp); }
            Debug.Log($"[Flex & Nyx] Web build {s.result}: {s.totalSize / 1048576f:0.0} MB, {s.totalTime.TotalMinutes:0.0} min, {s.totalErrors} errors -> {Path.GetFullPath(Output)}");
        }

        [MenuItem("Flex and Nyx/Open Web Test Menu")]
        static void BuildMenuScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.03f, 0.09f, 0.08f);
            camGo.AddComponent<AudioListener>();
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/FlexNyx/Data/GameDatabase.asset");   // after NewScene, which unloads it
            var p = new GameObject("Web test menu").AddComponent<WebPilot>();
            p.levels = new[] { db.FindLevel("e1"), db.FindLevel("e2"), db.FindLevel("e3") };
            p.blurbs = new[] { "Flying. Tap to flap, hold to dive, FIRE to shoot.\n3 lives, 2 lanterns, 3 hidden pages.", "New. Flying: swinging vines, monkeys, parrots, a waterfall and a rope bridge that falls apart.", "On foot. Joystick on the left. Tap the right side to hop, hold to jump high, tap again in the air." };
            p.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/FlexNyx/Art/Fonts/DejaVuSansCondensed-Bold.ttf");
            p.realm = "New: Flex with two real hands, outfits for Flex and Nyx, and something the crabs of Crab Cove want to show you.";
            p.version = System.DateTime.Now.ToString("MMM d");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), MenuPath);
        }

        /// <summary>
        /// The levels make their materials in code, and a build only includes the shader versions some material uses. So one
        /// material of each kind the code asks for lives in Resources.
        /// </summary>
        static void KeepShaders()
        {
            Directory.CreateDirectory(KeepDir);
            foreach (var (name, shader) in new[] { ("Lit", "Universal Render Pipeline/Lit"), ("Unlit", "Universal Render Pipeline/Unlit"), ("Particles", "Universal Render Pipeline/Particles/Unlit") })
                for (int k = 0; k < 4; k++)
                {
                    bool glow = (k & 1) != 0, clear = (k & 2) != 0;
                    if (glow && name == "Unlit") continue;
                    string path = $"{KeepDir}/{name}{(glow ? "Glow" : "")}{(clear ? "Clear" : "")}.mat";
                    if (File.Exists(path)) continue;
                    var m = new Material(Shader.Find(shader));
                    if (glow) { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; m.SetColor("_EmissionColor", Color.white); }
                    if (clear)
                    {
                        m.SetFloat("_Surface", 1f); m.SetOverrideTag("RenderType", "Transparent"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                    }
                    AssetDatabase.CreateAsset(m, path);
                }
            var sprite = $"{KeepDir}/Sprite.mat";
            if (!File.Exists(sprite)) AssetDatabase.CreateAsset(new Material(Shader.Find("Sprites/Default")), sprite);
            // The levels switch linear fog on in code; keep it in builds whatever the saved scenes say.
            var gs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
            gs.FindProperty("m_FogStripping").intValue = 1;
            gs.FindProperty("m_FogKeepLinear").boolValue = true; gs.FindProperty("m_FogKeepExp").boolValue = false; gs.FindProperty("m_FogKeepExp2").boolValue = false;
            gs.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }
    }
}
