using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>Flex climbing a vine: hands reach up one after the other and his knees follow, on top of the clip that is playing. Set says when, and how fast he goes up or down.</summary>
    [DefaultExecutionOrder(60)]
    public class ClimbPose : MonoBehaviour
    {
        Transform upP, upS, foreP, foreS, legP, legS, shinP, shinS, body; float weight, phase, speed; bool on; float cheer, cheerTo;
        public static ClimbPose On(CharacterRig rig)
        {
            if (!rig.TryGetComponent<ClimbPose>(out var c)) { c = rig.gameObject.AddComponent<ClimbPose>(); c.body = rig.transform; c.upP = rig.Bone("upper_p"); c.upS = rig.Bone("upper_n"); c.foreP = rig.Bone("fore_p"); c.foreS = rig.Bone("fore_n"); c.legP = rig.Bone("thigh_p"); c.legS = rig.Bone("thigh_n"); c.shinP = rig.Bone("shin_p"); c.shinS = rig.Bone("shin_n"); } return c;
        }
        public void Set(bool climbing, float up) { on = climbing; speed = up; }
        /// <summary>One fist straight up, 0 to 1.</summary>
        public void Cheer(float k) => cheerTo = k;
        float hang, hangTo;
        /// <summary>Both arms straight up, hanging from somebody's hands, legs trailing. 0 to 1.</summary>
        public void Hang(float k) => hangTo = k;
        float push, pushTo;
        /// <summary>Both hands flat against something heavy in front of him, leaning in. 0 to 1.</summary>
        public void Push(float k) => pushTo = k;
        float hand, handTo;
        /// <summary>One open hand held out in front of him, palm up. 0 to 1.</summary>
        public void Hand(float k) => handTo = k;
        static void Turn(Transform b, Vector3 to, float w) { if (b != null) b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.up, to.normalized), w) * b.rotation; }
        void LateUpdate()
        {
            cheer = Mathf.MoveTowards(cheer, cheerTo, Time.unscaledDeltaTime * 6f); if (cheer > 0f) { float k = Mathf.SmoothStep(0f, 1f, cheer); Vector3 u = Vector3.up, a = transform.parent != null ? transform.parent.forward : body.forward, q = Vector3.Cross(u, a); Turn(upP, u + a * 0.1f + q * 0.25f, k); Turn(foreP, u + a * 0.12f - q * 0.05f, k); }
            hang = Mathf.MoveTowards(hang, hangTo, Time.deltaTime * 9f); if (hang > 0f) { float k = Mathf.SmoothStep(0f, 1f, hang), sway = 0.18f * Mathf.Sin(Time.time * 6f); Vector3 u = body.up, a = body.forward, q = Vector3.Cross(u, a); Turn(upP, u + a * 0.12f + q * 0.16f, k); Turn(upS, u + a * 0.12f - q * 0.16f, k); Turn(foreP, u - q * 0.10f, k); Turn(foreS, u + q * 0.10f, k); Turn(legP, -u - a * (0.35f + sway) + q * 0.14f, k); Turn(legS, -u - a * (0.10f - sway) - q * 0.14f, k); Turn(shinP, -u - a * 0.75f, k); Turn(shinS, -u - a * 0.5f, k); }
            push = Mathf.MoveTowards(push, pushTo, Time.deltaTime * 7f); if (push > 0f) { float k = Mathf.SmoothStep(0f, 1f, push); Vector3 u = Vector3.up, a = transform.parent != null ? transform.parent.forward : body.forward, q = Vector3.Cross(u, a); Turn(upP, a - u * 0.30f + q * 0.34f, k); Turn(upS, a - u * 0.30f - q * 0.34f, k); Turn(foreP, a + u * 0.42f, k); Turn(foreS, a + u * 0.42f, k); }
            hand = Mathf.MoveTowards(hand, handTo, Time.deltaTime * 2.2f); if (hand > 0f) { float k = Mathf.SmoothStep(0f, 1f, hand); Vector3 u = Vector3.up, a = transform.parent != null ? transform.parent.forward : body.forward, q = Vector3.Cross(u, a); Turn(upP, a - u * 0.35f + q * 0.1f, k); Turn(foreP, a + u * 0.10f, k); }
            weight = Mathf.MoveTowards(weight, on ? 1f : 0f, Time.deltaTime * 7f); if (weight <= 0f) return; phase += speed * Time.deltaTime * 2.6f; float s = Mathf.Sin(phase), w = Mathf.SmoothStep(0f, 1f, weight); Vector3 up = Vector3.up, f = transform.parent != null ? transform.parent.forward : body.forward, r = Vector3.Cross(up, f);
            Turn(upP, up * (0.75f + 0.75f * s) + f * 0.8f + r * 0.35f, w); Turn(upS, up * (0.75f - 0.75f * s) + f * 0.8f - r * 0.35f, w); Turn(foreP, up * 1.1f + f * 0.45f - r * 0.2f, w); Turn(foreS, up * 1.1f + f * 0.45f + r * 0.2f, w);
            Turn(legP, -up * (0.75f + 0.55f * s) + f * (0.85f - 0.45f * s) + r * 0.3f, w); Turn(legS, -up * (0.75f - 0.55f * s) + f * (0.85f + 0.45f * s) - r * 0.3f, w); Turn(shinP, -up - f * 0.25f, w); Turn(shinS, -up - f * 0.25f, w);
        }
    }
}
