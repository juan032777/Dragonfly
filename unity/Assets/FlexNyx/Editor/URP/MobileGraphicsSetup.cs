// Switches the project to URP with phone-friendly settings the first time URP is installed.
// Creates Settings/URP_Mobile.asset (+ its renderer) and makes every quality level use it.
// Run again any time from Flex and Nyx > Set Up Mobile Graphics (URP).
// This assembly only compiles once the URP package is installed.
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FlexNyx.EditorTools
{
    [InitializeOnLoad]
    static class MobileGraphicsSetup
    {
        const string Dir = "Assets/FlexNyx/Settings";
        const string PipelinePath = Dir + "/URP_Mobile.asset";
        const string RendererPath = Dir + "/URP_Mobile_Renderer.asset";

        static MobileGraphicsSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (GraphicsSettings.defaultRenderPipeline == null) Apply();
            };
        }

        [MenuItem("Flex and Nyx/Set Up Mobile Graphics (URP)")]
        static void Apply()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
                if (renderer == null)
                {
                    renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(renderer, RendererPath);
                }

                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                // Starting values for mid-range phones; tune on device.
                pipeline.msaaSampleCount = 2;
                pipeline.renderScale = 1f;
                pipeline.shadowDistance = 40f;
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;

            // Clear per-quality-level overrides so every level uses the default pipeline.
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = null;
            }
            QualitySettings.SetQualityLevel(current, false);

            AssetDatabase.SaveAssets();
            Debug.Log("[Flex & Nyx] Mobile URP graphics set up: " + PipelinePath);
        }
    }
}
