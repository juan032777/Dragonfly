using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace FlexNyx.Data
{
    /// <summary>
    /// Points at the imported character models. Lives at Resources/CharacterModels.asset so any scene can load it.
    /// The editor fills it in automatically when Flex.fbx or Nyx.fbx is imported.
    /// </summary>
    [CreateAssetMenu(menuName = "Flex and Nyx/Character Model Set")]
    [NoAutoStaticsCleanup]
    public partial class CharacterModelSet : ScriptableObject
    {
        public const string ResourcePath = "CharacterModels";

        public GameObject flex;
        public GameObject nyx;
        [Tooltip("Close-up versions for cutscenes (same rig and clips, more detail). Optional.")]
        public GameObject flexHD;
        public GameObject nyxHD;

        [Tooltip("The Greys, light copies for the game: Scout, Trooper, Shield, Sniper, Captain.")]
        public GameObject[] greys = new GameObject[0];
        [Tooltip("The four big creatures: walking machine, stone giant, giant frog, Elder pike.")]
        public GameObject[] bigs = new GameObject[0];

        [Tooltip("The night people, light copies: Mystic Fox, Elder, Granny, Trickster, Little Sprout, Siren.")]
        public GameObject[] night = new GameObject[0];

        [Tooltip("The thunderbird, light copy.")]
        public GameObject thunder;

        static CharacterModelSet cached;
        static bool looked;

        public static CharacterModelSet Load()
        {
            if (!looked) { cached = Resources.Load<CharacterModelSet>(ResourcePath); looked = true; }
            return cached;
        }
    }
}
