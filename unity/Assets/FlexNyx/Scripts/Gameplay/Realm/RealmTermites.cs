using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// A termite near the camera, built from its parts (Tools/art/props_termite.py, look approved by P on Dec 27): the jaws open and close, the head nods, the legs step as fast as it
    /// moves, and crumbs of wood fall. The ones in a crowd are one light model (TermiteFar) without any of this.
    /// </summary>
    public partial class RealmLevel
    {
        class TermiteView
        {
            // Where the parts sit: the same numbers as PARTS in the Python file (x forward, y up, z to the side).
            static readonly Vector3[] Head = { new Vector3(0.30f, 0.43f, 0f), new Vector3(0.30f, 0.50f, 0f) }, JawAt = { new Vector3(0.27f, -0.17f, 0.17f), new Vector3(0.36f, -0.20f, 0.23f) };
            static readonly Vector3[][] Legs = { new[] { new Vector3(-0.22f, 0.22f, 0.22f), new Vector3(-0.02f, 0.22f, 0.24f), new Vector3(0.16f, 0.22f, 0.20f) }, new[] { new Vector3(-0.24f, 0.24f, 0.26f), new Vector3(-0.02f, 0.24f, 0.28f), new Vector3(0.17f, 0.24f, 0.24f) } };
            readonly RealmLevel level; readonly Transform grow, head; readonly Transform[] jaws = new Transform[2], legs = new Transform[6]; readonly Vector3 headAt; readonly bool big; Vector3 was; float walk, bite, amble, crumb;
            public TermiteView(RealmLevel l, Transform parent, bool soldier, float size)
            {
                level = l; big = soldier; int k = soldier ? 1 : 0; string s = soldier ? "TermiteS" : "TermiteW"; grow = Node("grow", parent, Vector3.zero); grow.localScale = Vector3.one * size; bite = Random.value * 6f; walk = Random.value * 6f;
                l.Part(s + "Body", grow, Vector3.zero); headAt = Head[k]; head = Node("head", grow, headAt); l.Part(s + "Head", head, Vector3.zero); if (!soldier) l.Part("TermiteChip", head, -headAt);
                for (int i = 0; i < 2; i++) { float d = i == 0 ? 1f : -1f; Vector3 at = JawAt[k]; at.z *= d; jaws[i] = Node("jaw", head, at); l.Part(s + "Jaw", Flip(jaws[i], d), Vector3.zero); for (int q = 0; q < 3; q++) { at = Legs[k][q]; at.z *= d; var g = legs[i * 3 + q] = Node("leg", grow, at); l.Part(s + "Leg", Flip(g, d), Vector3.zero); } }
            }
            static Transform Node(string n, Transform up, Vector3 at) { var t = new GameObject(n).transform; t.SetParent(up, false); t.localPosition = at; return t; }
            static Transform Flip(Transform up, float d) { var t = Node("flip", up, Vector3.zero); t.localScale = new Vector3(1f, 1f, d); return t; }

            /// <param name="angry">About to attack: the jaws are wide open and shiver.</param>
            /// <param name="dazed">Stunned by the light: everything hangs.</param>
            public void Step(float dt, bool angry, bool dazed)
            {
                Vector3 now = grow.position; float sp = dt > 0f ? Mathf.Min(14f, Vector3.Distance(now, was) / dt) : 0f; was = now; amble = Mathf.Lerp(amble, dazed ? 0f : sp, 1f - Mathf.Exp(-12f * dt)); walk += dt * (3f + 3.4f * amble); bite += dt * (dazed ? 1.2f : big ? 6f : 9f);
                float chew = Mathf.Max(0f, Mathf.Sin(bite)), open = dazed ? 9f : angry ? 34f + 4f * Mathf.Sin(bite * 5f) : (big ? 26f : 20f) * chew; for (int i = 0; i < 2; i++) jaws[i].localRotation = Quaternion.Euler(0f, i == 0 ? -open : open, 0f);
                head.localRotation = Quaternion.Euler(4f * Mathf.Sin(bite * 0.31f), 0f, dazed ? -16f + 3f * Mathf.Sin(bite) : angry ? 12f : 6f * Mathf.Sin(bite + 0.6f)); head.localPosition = headAt + Vector3.up * 0.015f * chew;
                float reach = Mathf.Clamp01(amble * 0.5f) * 30f; for (int i = 0; i < 6; i++) legs[i].localRotation = Quaternion.Euler(0f, 0f, reach * Mathf.Sin(walk * 2f + ((i % 3 + i / 3) % 2 == 0 ? 0f : Mathf.PI)));
                if (big || angry || dazed || amble > 5f) return; crumb -= dt; if (crumb > 0f || chew < 0.9f) return; crumb = Random.Range(0.35f, 0.9f); Vector3 mouth = head.TransformPoint(new Vector3(0.5f, -0.27f, 0f)); if ((mouth - level.cam.transform.position).sqrMagnitude < 26f * 26f) level.fx.Burst(mouth, new Color(0.62f, 0.42f, 0.22f), 3, 0.9f, 0.10f, 0.6f);
            }
        }
    }
}
