// Installs the packages the remake needs the first time the project opens (and checks
// once per editor session after that). Packages are added one at a time by name, so Unity
// picks the version that matches the installed editor, and one failure (for example no
// internet) does not stop the others. Failures are listed with Unity's reason.
// Menu: Flex and Nyx > Install Required Packages runs it again by hand.
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    [InitializeOnLoad]
    [NoAutoStaticsCleanup] // keep state across Play mode; nothing here should reset
    static partial class PackageBootstrap
    {
        static readonly string[] Required =
        {
            "com.unity.render-pipelines.universal", // URP: rendering on phones (and consoles later)
            "com.unity.inputsystem",                // touch + controller from one set of actions
            "com.unity.ugui",                       // UI + TextMeshPro
            "com.unity.nuget.newtonsoft-json",      // reading the exported JSON
            "com.unity.timeline",                   // cutscenes and boss intros
            "com.unity.cinemachine",                // side rail, chase and boss cameras
            "com.unity.splines",                    // 3D flight paths, Ring Road
            "com.unity.addressables",               // load worlds on demand
        };

        const string SessionKey = "FlexNyx.PackageBootstrap.Checked";
        static ListRequest listRequest;
        static AddRequest addRequest;
        static readonly Queue<string> queue = new Queue<string>();
        static readonly List<string> installed = new List<string>();
        static readonly List<string> failed = new List<string>();
        static string current;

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
            installed.Clear(); failed.Clear(); queue.Clear();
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
                var have = new HashSet<string>(listRequest.Result.Select(p => p.name));
                listRequest = null;
                foreach (var n in Required) if (!have.Contains(n)) queue.Enqueue(n);
                if (queue.Count == 0)
                {
                    Debug.Log("[Flex & Nyx] All required packages are installed.");
                    Finish();
                    return;
                }
                Debug.Log("[Flex & Nyx] Installing " + queue.Count + " packages, one at a time: " + string.Join(", ", queue));
                Next();
                return;
            }

            if (addRequest != null)
            {
                if (!addRequest.IsCompleted) return;
                if (addRequest.Status == StatusCode.Success) installed.Add(current);
                else
                {
                    failed.Add(current);
                    Debug.LogWarning("[Flex & Nyx] Could not install " + current + ": " + addRequest.Error?.message);
                }
                addRequest = null;
                Next();
            }
        }

        static void Next()
        {
            if (queue.Count == 0)
            {
                if (installed.Count > 0) Debug.Log("[Flex & Nyx] Installed: " + string.Join(", ", installed));
                if (failed.Count > 0)
                    Debug.LogError("[Flex & Nyx] Not installed: " + string.Join(", ", failed) +
                                   ". Check the Mac is online and signed in to Unity Hub, then use Flex and Nyx > Install Required Packages.");
                else Debug.Log("[Flex & Nyx] All required packages are installed.");
                Finish();
                return;
            }
            current = queue.Dequeue();
            addRequest = Client.Add(current);
        }

        static void Finish()
        {
            listRequest = null;
            addRequest = null;
            EditorApplication.update -= Poll;
        }
    }
}
