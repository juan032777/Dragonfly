using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Flex's glove blaster (Design E): lifts his right arm toward where he shoots, on top of whatever clip is playing, so he can fire while he runs, falls or rides.
    /// Call Point every time he fires; the arm goes down by itself.
    /// </summary>
    public class GloveAim : MonoBehaviour
    {
        Transform upper, fore, hand; Vector3 aim = Vector3.forward; float hold, weight, kick;

        public static GloveAim On(CharacterRig rig)
        {
            if (rig == null) return null; if (!rig.TryGetComponent<GloveAim>(out var g)) { g = rig.gameObject.AddComponent<GloveAim>(); g.upper = rig.Bone("upper_p"); g.fore = rig.Bone("fore_p"); g.hand = rig.Bone("hand_p"); } return g;
        }
        /// <summary>direction in the world; seconds = how long the arm stays up after this shot.</summary>
        public void Point(Vector3 direction, float seconds = 0.35f, bool shot = false) { aim = direction.normalized; hold = Mathf.Max(hold, seconds); if (shot) kick = 1f; }
        /// <summary>Where the shot comes out: the back of the right glove, just past the wrist.</summary>
        public Vector3 Muzzle => hand != null ? hand.position : transform.position;

        static void Turn(Transform b, Vector3 to, float w) { if (b != null) b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.up, to), w) * b.rotation; }

        void LateUpdate()
        {
            float dt = Time.deltaTime; hold -= dt; kick = Mathf.Max(0f, kick - dt * 8f); weight = Mathf.MoveTowards(weight, hold > 0f ? 1f : 0f, dt * (hold > 0f ? 14f : 5f)); if (weight <= 0f) return;
            float w = Mathf.SmoothStep(0f, 1f, weight); Vector3 up = Vector3.up; Turn(upper, (aim * 0.8f - up * 0.5f).normalized, w); Turn(fore, (aim + up * (0.12f + 0.22f * kick)).normalized, w); Turn(hand, aim, w);
        }
    }
}
