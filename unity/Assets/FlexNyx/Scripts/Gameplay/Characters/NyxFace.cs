using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Nyx's face: she blinks by herself, and shows Happy, Focus, Shout or Sad when a level asks. The face clips play on her lids, brows and jaw
    /// only, on a layer above whatever she is doing, so flying is never interrupted.
    /// </summary>
    public class NyxFace : MonoBehaviour
    {
        static readonly string[] Clips = { "Blink", "Happy", "Focus", "Shout", "Sad" };
        Animation anim; AnimationState now; float hold, held, nextBlink = 2f; bool leaving; readonly System.Collections.Generic.List<(Transform b, Vector3 p, Quaternion r)> rest = new(); float relax;

        public static void Add(CharacterRig rig)
        {
            if (rig == null || rig.Anim == null || rig.Anim["Blink"] == null) return;
            var face = rig.gameObject.AddComponent<NyxFace>(); face.anim = rig.Anim;
            foreach (var b in new[] { "lid_L", "lid_R", "low_L", "low_R", "brow_L", "brow_R", "jaw" }) { var t = rig.Bone(b); if (t != null) face.rest.Add((t, t.localPosition, t.localRotation)); }
            foreach (var c in Clips)
            {
                var s = rig.Anim[c]; if (s == null) continue; s.layer = 5; s.wrapMode = WrapMode.ClampForever;
                foreach (var b in new[] { "lid_L", "lid_R", "low_L", "low_R", "brow_L", "brow_R", "jaw" }) { var t = rig.Bone(b); if (t != null) s.AddMixingTransform(t, false); }
                if (c == "Sad") { var h = rig.Bone("head"); if (h != null) s.AddMixingTransform(h, false); }
            }
        }

        /// <summary>Shows a face, and keeps it for this many extra seconds.</summary>
        public void Show(string clip, float keep = 0f)
        {
            var s = anim[clip]; if (s == null) return; if (now == s && !leaving && clip != "Blink") { hold = Mathf.Max(hold, held + keep); return; }
            now = s; s.time = 0f; s.speed = 1f; hold = keep; held = 0f; leaving = false; anim.CrossFade(clip, 0.08f);
        }

        void OnEnable() { now = null; relax = 0.6f; }

        /// <summary>Her flying clips don't move lids or jaw, so after a face they go back to rest by hand; otherwise her mouth stays open.</summary>
        void LateUpdate()
        {
            if (now != null || relax <= 0f) return; relax -= Time.deltaTime; float k = relax <= 0f ? 1f : 1f - Mathf.Exp(-14f * Time.deltaTime);
            foreach (var (b, p, r) in rest) if (b != null) { b.localPosition = Vector3.Lerp(b.localPosition, p, k); b.localRotation = Quaternion.Slerp(b.localRotation, r, k); }
        }

        void Update()
        {
            if (anim == null) return; float dt = Time.deltaTime;
            if (now != null)
            {
                if (!leaving && held < hold && now.time >= now.length * 0.45f) { now.speed = 0f; held += dt; if (held >= hold) now.speed = 1f; }
                if (!leaving && now.time >= now.length - 0.05f) { leaving = true; anim.Blend(now.name, 0f, 0.15f); }
                if (leaving && now.weight <= 0.01f) { anim.Stop(now.name); now = null; relax = 0.6f; }
                return;
            }
            nextBlink -= dt; if (nextBlink > 0f) return; nextBlink = Random.value < 0.2f ? 0.35f : Random.Range(2.2f, 5.5f); Show("Blink");
        }
    }
}
