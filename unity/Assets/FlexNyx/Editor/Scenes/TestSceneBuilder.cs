// Builds Scenes/Test_Flying.unity (one camera + the FlyingTestLevel component), makes it the
// first scene in the build, and sets portrait orientation. Runs by itself once if the scene is
// missing; menu Flex and Nyx > Build Flying Test Scene rebuilds it.
using System.Collections.Generic;
using System.IO;
using FlexNyx.Data;
using FlexNyx.Gameplay.Flying;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    [InitializeOnLoad]
    static class TestSceneBuilder
    {
        const string ScenePath = "Assets/FlexNyx/Scenes/Test_Flying.unity";
        const string DatabasePath = "Assets/FlexNyx/Data/GameDatabase.asset";

        static TestSceneBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (!File.Exists(ScenePath)) Build(false);
            };
        }

        [MenuItem("Flex and Nyx/Build Flying Test Scene")]
        static void BuildFromMenu() => Build(true);

        static void Build(bool askToSave)
        {
            if (askToSave && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();

            var levelGo = new GameObject("FlyingTestLevel");
            var level = levelGo.AddComponent<FlyingTestLevel>();
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (db != null) level.level = db.FindLevel("e1");

            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            Debug.Log("[Flex & Nyx] Built " + ScenePath + (level.level != null ? " (Ancient Forest)" : " (no level data yet; uses defaults)"));
        }
    }
}
