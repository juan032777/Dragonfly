using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Crates, pots, logs, boulders and power cells are solid while they stand: you stop at them and can jump on top. Not while the beam carries or throws them, and
    /// not once they are broken. Shots still hit the thing itself (their solids are "soft"). Also Nyx when she flies low, creatures and aliens.
    /// </summary>
    public partial class RealmLevel
    {
        class Thing { public RealmLayout.Deck deck; public bool on; public Vector3 at; } readonly Dictionary<object, Thing> things = new Dictionary<object, Thing>(); readonly Dictionary<string, Vector3> thingSize = new Dictionary<string, Vector3>(); readonly List<object> thingGone = new List<object>();
        /// <summary>Half width, height and half length of a model at size 1.</summary>
        Vector3 SizeOf(string model)
        {
            if (thingSize.TryGetValue(model, out var v)) return v; v = new Vector3(0.6f, 1f, 0.6f); if (RealmPlants.Get(props, model, out var mesh, out var local)) { var b = mesh.bounds; Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < 8; i++) { Vector3 p = local.MultiplyPoint3x4(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); } v = new Vector3(Mathf.Max(-lo.x, hi.x), hi.y, Mathf.Max(-lo.z, hi.z)); } thingSize[model] = v; return v;
        }
        void Stand(object key, bool on, string model, Vector3 foot, float yaw, float scale, bool ball = false)
        {
            if (!things.TryGetValue(key, out var t)) { if (!on) return; things[key] = t = new Thing(); } if (t.on && (!on || (t.at - foot).sqrMagnitude > 0.0025f)) { solids.Remove(t.deck); t.on = false; } if (!on || t.on) return;
            Vector3 z = SizeOf(model) * scale; bool longOne = model == "RottenLog"; float r = Mathf.Max(0.25f, (z.x + z.z) * 0.5f * (ball ? 0.85f : 0.9f)), top = foot.y + z.y * (ball ? 0.92f : 1f); t.deck = new RealmLayout.Deck { kind = longOne ? "box" : "disc", x = foot.x, z = foot.z, y = top, y2 = top, a = longOne ? z.x * 0.85f : r, b = longOne ? z.z * 0.95f : r, yaw = yaw, thick = z.y + 0.6f, soft = true }; t.at = foot; t.on = true; solids.Add(t.deck);
        }
        void StepThings()
        {
            StepSolidThings();             foreach (var b in breaks) if (b.item.kind != "Puffball") Stand(b, !b.item.gone, b.item.kind, b.item.pos, b.item.yaw, b.item.scale); foreach (var s in supplies) Stand(s, !s.gone && s.view != null && s.view.gameObject.activeSelf, "Crate", s.pos, 0f, 1f);
            foreach (var l in looses) { bool ball = l.model == "CaveBoulder"; Stand(l, !l.held && !l.flying && (!l.gone || l == boulder), l.model, ball ? l.pos - Vector3.up * l.r : l.pos, l.view != null ? l.view.eulerAngles.y : 0f, l.size, ball); }
            thingGone.Clear(); foreach (var k in things.Keys) if (k is Loose l && !looses.Contains(l) || k is Supply u && !supplies.Contains(u)) thingGone.Add(k); foreach (var k in thingGone) { if (things[k].on) solids.Remove(things[k].deck); things.Remove(k); }
        }
    }
}
