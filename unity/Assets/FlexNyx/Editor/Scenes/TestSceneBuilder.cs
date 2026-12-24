// Builds the test scenes (flying, on foot, 3D flight) (one camera + one test-level component each), puts them first in the
// build (flying, then on foot) and sets portrait orientation. Runs by itself for any test scene
// that is missing; menu Flex and Nyx > Build Test Scenes rebuilds both.
using System.Collections.Generic;
using System.IO;
using FlexNyx.Data;
using FlexNyx.Gameplay.Cutscenes;
using FlexNyx.Gameplay.Flight3D;
using FlexNyx.Gameplay.Flying;
using FlexNyx.Gameplay.Hub;
using FlexNyx.Gameplay.OnFoot;
using FlexNyx.Gameplay.Realm;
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
        const string Flight3DPath = "Assets/FlexNyx/Scenes/Test_Flight3D.unity";
        const string HubPath = "Assets/FlexNyx/Scenes/Test_Hub.unity";
        const string RealmPath = "Assets/FlexNyx/Scenes/Test_Realm.unity";
        const string CutscenePath = "Assets/FlexNyx/Scenes/Test_CutsceneLook.unity";
        const string DatabasePath = "Assets/FlexNyx/Data/GameDatabase.asset";

        static TestSceneBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                bool needOnFoot = !File.Exists(OnFootPath), needFlying = !File.Exists(FlyingPath), need3D = !File.Exists(Flight3DPath), needHub = !File.Exists(HubPath), needCut = !File.Exists(CutscenePath), needRealm = !File.Exists(RealmPath);
                if (!needOnFoot && !needFlying && !need3D && !needHub && !needCut && !needRealm) return;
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
                if (needRealm) BuildRealm();
                if (needCut) BuildCutsceneLook();
                if (needHub) BuildHub();
                if (need3D) BuildFlight3D();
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
            BuildRealm();
            BuildCutsceneLook();
            BuildHub();
            BuildFlight3D();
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

        static void BuildFlight3D()
        {
            NewSceneWithCamera();
            var level = new GameObject("Flight3DTestLevel").AddComponent<Flight3DTestLevel>();
            if (Db != null) level.level = Db.FindLevel("e8");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Flight3DPath);
            Debug.Log("[Flex & Nyx] Built " + Flight3DPath);
        }

        static void BuildCutsceneLook()
        {
            NewSceneWithCamera();
            new GameObject("CutsceneLookTest").AddComponent<CutsceneLookTest>();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), CutscenePath);
            Debug.Log("[Flex & Nyx] Built " + CutscenePath);
        }

        static void BuildHub()
        {
            NewSceneWithCamera();
            var level = new GameObject("HubTestLevel").AddComponent<HubTestLevel>();
            if (Db != null) { level.world = Db.FindWorld("earth"); level.secretWorld = Db.FindWorld("grove"); }
            level.skinsJson = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/FlexNyx/Data/Exported/Skins.json");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), HubPath);
            Debug.Log("[Flex & Nyx] Built " + HubPath);
        }

        [MenuItem("Flex and Nyx/Open Flying Test")] static void OpenFlying() => EditorSceneManager.OpenScene(FlyingPath);
        [MenuItem("Flex and Nyx/Open On-Foot Test")] static void OpenOnFoot() => EditorSceneManager.OpenScene(OnFootPath);
        [MenuItem("Flex and Nyx/Open 3D Flight Test")] static void Open3D() => EditorSceneManager.OpenScene(Flight3DPath);

        /// <summary>The Earth realm: everything in it is built by RealmLevel when it starts.</summary>
        [MenuItem("Flex and Nyx/Open Earth Realm")]
        static void BuildRealm()
        {
            NewSceneWithCamera();
            new GameObject("RealmLevel").AddComponent<RealmLevel>();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), RealmPath);
            Debug.Log("[Flex & Nyx] Built " + RealmPath);
        }

        static void UpdateBuildList()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == FlyingPath || s.path == OnFootPath || s.path == Flight3DPath || s.path == HubPath || s.path == RealmPath || s.path == CutscenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(RealmPath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(CutscenePath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(HubPath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(Flight3DPath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(OnFootPath, true));
            scenes.Insert(0, new EditorBuildSettingsScene(FlyingPath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        }
    }
}
