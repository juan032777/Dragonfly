using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Things the editor does for free but a finished build doesn't. Unity's plain shapes come with a material that only
    /// works in the editor under URP (they turn pink in a build), so in a build they get our own plain one instead.
    /// The materials in Resources/ShaderKeep also make sure every look the code asks for is included in a build.
    /// </summary>
    public static class BuildSafe
    {
        public static GameObject Primitive(PrimitiveType type)
        {
            var go = GameObject.CreatePrimitive(type);
#if !UNITY_EDITOR
            var plain = Resources.Load<Material>("ShaderKeep/Lit");
            if (plain != null) go.GetComponent<Renderer>().sharedMaterial = plain;
#endif
            return go;
        }
    }
}
