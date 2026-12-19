// Builds the test scenes (one camera + one test-level component each), puts them first in the
// build (flying, then on foot) and sets portrait orientation. Runs by itself for any test scene
// that is missing; menu Flex and Nyx > Build Test Scenes rebuilds both.
using System.Collections.Generic;
using System.IO;
using FlexNyx.Data;
using FlexNyx.Gameplay.Flying;
using FlexNyx.Gameplay.OnFoot;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    [InitializeOnLoad]
    static class TestSceneBuilder
    {
        const string FlyingPath = "Assets/FlexNyx/Scenes/Test_Flying.unity";
        const string OnFootPath = "Assets/FlexNyx/Scenes/Test_OnFoot.unity";
        const string DatabasePath = "Assets/FlexNyx/Data/GameDatabase.asset";

        static TestSceneBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                bool needOnFoot = !File.Exists(OnFootPath), needFlying = !File.Exists(FlyingPath);
                if (!needOnFoot && !needFlying) return;
                // Never close a scene with unsaved work: ask for the menu item instead.
                for (int i = 0; i < EditorSceneManager.sceneCount; i++)
                {
                    if (EditorSceneManager.GetSceneAt(i).isDirty)
                    {
                        Debug.Log("[Flex & Nyx] Test scenes missing. Save your scene, then use Flex and Nyx > Build Test Scenes.");
                        return;
                    }
                }
                string previous = EditorSceneManager.GetActiveScene().path;
                if (needOnFoot) BuildOnFoot();
                if (needFlying) BuildFlying();
                UpdateBuildList();
                if (!string.IsNullOrEmpty(previous) && File.Exists(previous)) EditorSceneManager.OpenScene(previous);
            };
        }

        [MenuItem("Flex and Nyx/Build Test Scenes")]
        static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildOnFoot();
            BuildFlying(); // ends with the flying scene open
            UpdateBuildList();
        }

        static GameDatabase Db => AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);

        static void NewSceneWithCamera()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }

        static void BuildFlying()
        {
            NewSceneWithCamera();
            var level = new GameObject("FlyingTestLevel").AddComponent<FlyingTestLevel>();
            if (Db != null) level.level = Db.FindLevel("e1");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), FlyingPath);
            Debug.Log("[Flex & Nyx] Built " + FlyingPath + (level.level != null ? " (Ancient Forest)" : " (no level data yet; uses defaults)"));
        }

        static void BuildOnFoot()
        {
            NewSceneWithCamera();
            new GameObject("OnFootTestLevel").AddComponent<OnFootTestLevel>();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), OnFootPath);
            Debug.Log("[Flex & Nyx] Built " + OnFootPath);
        }

        static void UpdateBuildList()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == FlyingPath || s.path == OnFootPath);
            scenes.Insert(0, new EditorBuildSettingsScene(OnFootPath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(FlyingPath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        }
    }
}
