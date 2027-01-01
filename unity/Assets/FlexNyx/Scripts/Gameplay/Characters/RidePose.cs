using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>Flex in the saddle on the title screen: right fist up, left arm held out in front (Tools/art/concepts/title-screen/scripts/pose.py). k: 0 = just riding, 1 = the whole pose.</summary>
    public class RidePose : MonoBehaviour
    {
        public float k = 1f; public Transform nyx; Transform shN, upN, foN, shP, upP, foP;
        public static RidePose On(CharacterRig rig, Transform nyx) { var c = rig.gameObject.AddComponent<RidePose>(); c.nyx = nyx; c.shN = rig.Bone("shoulder_n"); c.upN = rig.Bone("upper_n"); c.foN = rig.Bone("fore_n"); c.shP = rig.Bone("shoulder_p"); c.upP = rig.Bone("upper_p"); c.foP = rig.Bone("fore_p"); return c; }
        void Turn(Transform b, float right, float ahead, float up) { if (b != null) b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.up, (nyx.right * right + nyx.forward * ahead + nyx.up * up).normalized), k) * b.rotation; }
        void LateUpdate()
        {
            if (k <= 0f || nyx == null) return; float pump = 0.10f * Mathf.Sin(Time.unscaledTime * 2.1f); Turn(shN, 1f, 0.05f, 0.30f); Turn(upN, 0.80f, 0.25f, 0.62f + pump); Turn(foN, 0.10f + pump, 0.22f, 1f); Turn(shP, -1f, 0.05f, 0f); Turn(upP, -0.66f, 0.30f, -0.72f); Turn(foP, 0.30f, 0.95f, -0.22f + pump);
        }
    }
}
