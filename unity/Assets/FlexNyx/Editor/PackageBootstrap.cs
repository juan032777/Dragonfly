// Installs the packages the remake needs the first time the project opens (and checks
// once per editor session after that). Adding by name lets Unity pick the version that
// matches the installed editor, so nothing here has to guess version numbers.
// Menu: Flex and Nyx > Install Required Packages runs it again by hand.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    [InitializeOnLoad]
    static class PackageBootstrap
    {
        static readonly string[] Required =
        {
            "com.unity.render-pipelines.universal", // URP: rendering on phones (and consoles later)
            "com.unity.inputsystem",                // touch + controller from one set of actions
            "com.unity.cinemachine",                // side rail, chase and boss cameras
            "com.unity.splines",                    // 3D flight paths, Ring Road
            "com.unity.timeline",                   // cutscenes and boss intros
            "com.unity.addressables",               // load worlds on demand
            "com.unity.ugui",                       // UI + TextMeshPro
            "com.unity.nuget.newtonsoft-json",      // reading the exported JSON
        };

        const string SessionKey = "FlexNyx.PackageBootstrap.Checked";
        static ListRequest listRequest;
        static AddAndRemoveRequest addRequest;

        static PackageBootstrap()
        {
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += Run;
        }

        [MenuItem("Flex and Nyx/Install Required Packages")]
        static void Run()
        {
            if (listRequest != null || addRequest != null) return;
            listRequest = Client.List(true, false);
            EditorApplication.update += Poll;
        }

        static void Poll()
        {
            if (listRequest != null)
            {
                if (!listRequest.IsCompleted) return;
                if (listRequest.Status != StatusCode.Success)
                {
                    Debug.LogError("[Flex & Nyx] Could not list packages: " + listRequest.Error?.message);
                    Finish();
                    return;
                }
                var installed = new HashSet<string>(listRequest.Result.Select(p => p.name));
                var missing = Required.Where(n => !installed.Contains(n)).ToArray();
                listRequest = null;
                if (missing.Length == 0)
                {
                    Debug.Log("[Flex & Nyx] All required packages are installed.");
                    Finish();
                    return;
                }
                Debug.Log("[Flex & Nyx] Installing: " + string.Join(", ", missing));
                addRequest = Client.AddAndRemove(missing, null);
                return;
            }

            if (addRequest != null)
            {
                if (!addRequest.IsCompleted) return;
                if (addRequest.Status == StatusCode.Success)
                    Debug.Log("[Flex & Nyx] Packages installed.");
                else
                    Debug.LogError("[Flex & Nyx] Package install failed: " + addRequest.Error?.message);
                Finish();
            }
        }

        static void Finish()
        {
            listRequest = null;
            addRequest = null;
            EditorApplication.update -= Poll;
        }
    }
}
