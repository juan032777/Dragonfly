// Keeps the app's identity the same on every machine and in cloud builds:
// company 4E Labs, product "Flex & Nyx", bundle ID com.fourelabs.flexnyx (iPhone and Android).
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace FlexNyx.EditorTools
{
    [InitializeOnLoad]
    static class ProjectIdentity
    {
        public const string BundleId = "com.fourelabs.flexnyx";
        const string Company = "4E Labs";
        const string Product = "Flex & Nyx";

        static ProjectIdentity()
        {
            EditorApplication.delayCall += Apply;
        }

        [MenuItem("Flex and Nyx/Apply App Identity")]
        static void Apply()
        {
            bool changed = false;
            if (PlayerSettings.companyName != Company) { PlayerSettings.companyName = Company; changed = true; }
            if (PlayerSettings.productName != Product) { PlayerSettings.productName = Product; changed = true; }
            foreach (var target in new[] { NamedBuildTarget.iOS, NamedBuildTarget.Android })
            {
                if (PlayerSettings.GetApplicationIdentifier(target) != BundleId)
                {
                    PlayerSettings.SetApplicationIdentifier(target, BundleId);
                    changed = true;
                }
            }
            if (changed) Debug.Log("[Flex & Nyx] App identity set: " + Product + " by " + Company + ", " + BundleId);
        }
    }
}
