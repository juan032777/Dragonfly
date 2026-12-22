using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>The Great Owl's babies, drawn the same in every kind of Earth level: a body with two flapping wings.</summary>
    public class OwletView
    {
        public readonly Transform root;
        readonly Transform body, left, right;
        readonly Renderer stare;
        readonly bool older;

        public OwletView(Transform parent, bool older, LevelFx fx)
        {
            this.older = older;
            var set = PropSet.Load("owlets");
            root = new GameObject(older ? "Owlet (hopping)" : "Owlet (flying)").transform; root.SetParent(parent, false);
            body = new GameObject("body").transform; body.SetParent(root, false);
            if (Part(set, older ? "HopOwl" : "BabyOwl", body) == null)
            {
                var ball = BuildSafe.Primitive(PrimitiveType.Sphere).transform; Object.Destroy(ball.GetComponent<Collider>());
                ball.SetParent(body, false); ball.localPosition = Vector3.up * (older ? 0.6f : 0f);
            }
            left = Wing(set, -1f); right = Wing(set, 1f);
            stare = fx.Glow(body, Color.black, older ? 1.4f : 1.7f);
            stare.transform.localPosition = new Vector3(0f, older ? 0.98f : 0.1f, -0.75f);
        }

        Transform Wing(PropSet set, float side)
        {
            // The model's wing points to the left of the screen; the right one is its mirror image.
            var pivot = new GameObject(side < 0f ? "left wing" : "right wing").transform; pivot.SetParent(body, false);
            pivot.localPosition = new Vector3(side * (older ? 0.36f : 0.42f), older ? 0.68f : 0.02f, 0f);
            var flip = new GameObject("flip").transform; flip.SetParent(pivot, false); flip.localScale = new Vector3(side < 0f ? 1f : -1f, 1f, 1f);
            Part(set, older ? "HopOwlWing" : "BabyOwlWing", flip);
            return pivot;
        }

        static GameObject Part(PropSet set, string name, Transform parent)
        {
            var prefab = set != null ? set.Get(name) : null;
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, parent);
            go.transform.localPosition = Vector3.zero; go.transform.localRotation = prefab.transform.localRotation; go.transform.localScale = prefab.transform.localScale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        /// <summary>turn: degrees toward the left of the screen. lift: wing angle, up is positive. squash: 1 = normal height. alert 0..1: eyes flare just before an attack.</summary>
        public void Pose(Vector3 at, float size, float turn, float roll, float lift, float squash = 1f, float alert = 0f)
        {
            root.position = at; root.rotation = Quaternion.Euler(0f, 0f, roll);
            body.localRotation = Quaternion.Euler(0f, turn, 0f);
            root.localScale = new Vector3(size * (2f - squash), size * squash, size);
            left.localRotation = Quaternion.Euler(0f, 0f, -lift); right.localRotation = Quaternion.Euler(0f, 0f, lift);
            LevelFx.SetGlow(stare, new Color(1f, 0.62f, 0.12f) * (0.75f * alert));
        }
    }
}
