using System.Collections.Generic;
using FlexNyx.Gameplay.Hub;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Volley (claude/level-3-final-plan.md): hold FIRE, sweep over them, let go. Up to six at once, all six make one big firework. A short tap takes the nearest one.
    /// In level 3's flights it takes the place of the gun.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- how it feels: change these

        /// <summary>Most at once; how near the sweep has to come (share of the screen's height), a tap reaches this much further; metres ahead; seconds a shot is under way.</summary>
        const int VolleyMost = 6; const float VolleyWide = 0.105f, VolleyTap = 1.9f, VolleyFar = 88f, VolleyTime = 0.42f;

        // ----------------------------------------------------------------

        class VTarget { public Vector3 at; public bool on, locked, going; public System.Action hit; public Renderer mark; public float t; } readonly List<VTarget> targets = new List<VTarget>(); class VShot { public VTarget to; public Vector3 from, side; public float t; } readonly List<VShot> volley = new List<VShot>(); int volleyN, volleyHit; bool volleyOn, volleyWas; float volleyRest;
        VTarget Target_(System.Action hit) { var t = new VTarget { hit = hit }; targets.Add(t); return t; }
        void ClearVolley() { foreach (var t in targets) if (t.mark != null) Destroy(t.mark.gameObject); targets.Clear(); volley.Clear(); volleyN = 0; volleyWas = false; }
        int Locked { get { int n = 0; foreach (var t in targets) if (t.locked) n++; return n; } }

        void StepVolley(float dt, Vector3 aim)
        {
            volleyRest -= dt; bool hold = (input.Fire || rvAuto && Mathf.Repeat(rvT, 2.4f) < 2.1f) && inBlack == null && film == null, tap = hold && !volleyWas; Vector3 mid = cam.WorldToViewportPoint(aim); float wide = cam.aspect;
            if (hold && volleyRest <= 0f && Locked < VolleyMost)
            {
                VTarget best = null; float least = VolleyWide * (tap ? VolleyTap : 1f); foreach (var t in targets) { if (!t.on || t.locked || t.going) continue; Vector3 p = cam.WorldToViewportPoint(t.at); if (p.z < 9f || p.z > VolleyFar) continue; float d = new Vector2((p.x - mid.x) * wide, p.y - mid.y).magnitude; if (d < least) { least = d; best = t; } }
                if (best != null) { best.locked = true; best.t = 0f; volleyRest = 0.05f; fx.Sing("Ting", 0.75f, Mathf.Pow(2f, (Locked - 1) * 2f / 12f)); }
            }
            foreach (var t in targets)
            {
                t.t += dt; bool show = t.on && (t.locked || t.going); if (!show) { if (t.mark != null) t.mark.enabled = false; if (!t.on) t.locked = false; continue; } if (t.mark == null) t.mark = fx.Glow(transform, Gold, 1f); t.mark.enabled = true; float far = Mathf.Max(6f, Vector3.Distance(cam.transform.position, t.at)), s = far * 0.055f * (1f + 1.2f * Mathf.Exp(-t.t * 9f) + 0.12f * Mathf.Sin(Time.time * 14f)); t.mark.transform.SetPositionAndRotation(t.at, cam.transform.rotation); t.mark.transform.localScale = Vector3.one * s; LevelFx.SetGlow(t.mark, new Color(1f, 0.55f, 0.15f));
            }
            if (!hold && volleyWas && Locked > 0)
            {
                volleyN = Locked; volleyHit = 0; int i = 0; foreach (var t in targets) { if (!t.locked) continue; t.locked = false; t.going = true; float a = i * 6.28318f / Mathf.Max(1, volleyN); volley.Add(new VShot { to = t, from = nyxView.position + nyxView.forward * 1.4f, side = (nyxView.right * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a)) * 3.4f, t = -0.045f * i }); i++; } fx.Play("StormShot", 0.8f, 0.06f); fx.Play("Whoosh", 0.6f); volleyRest = 0.25f;
            }
            volleyWas = hold;
            for (int i = volley.Count - 1; i >= 0; i--)
            {
                var s = volley[i]; s.t += dt; if (s.t < 0f) continue; float u = Mathf.Clamp01(s.t / VolleyTime); Vector3 p = Vector3.Lerp(s.from, s.to.at, u) + s.side * Mathf.Sin(u * Mathf.PI); fx.Mote(p, Random.insideUnitSphere * 0.6f, new Color(1f, 0.62f, 0.2f), 0.75f, 0.28f); fx.Mote(p, Vector3.zero, Color.white, 0.4f, 0.12f); if (u < 1f) continue;
                volley.RemoveAt(i); s.to.going = false; volleyHit++; if (s.to.on) { s.to.on = false; fx.Burst(s.to.at, new Color(1f, 0.7f, 0.25f), 26, 7f, 0.42f, 0.6f); fx.Sing("Pop", 0.9f, 1f + 0.08f * volleyHit); s.to.hit?.Invoke(); }
                if (volley.Count == 0 && volleyHit >= VolleyMost) { fx.Play("Star", 1f); fx.Play("Boom", 0.5f); for (int k = 0; k < 7; k++) fx.Burst(s.to.at + Random.insideUnitSphere * 5f, Color.HSVToRGB(k / 7f, 0.65f, 1f), 30, 9f, 0.45f, 1.1f); foreach (var b in babies_) if (b != null && b.seat >= 0) Once(b, "Croak", 1f); }
            }
        }
    }
}
