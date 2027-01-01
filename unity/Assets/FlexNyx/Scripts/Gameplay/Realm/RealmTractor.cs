using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Tractor Beam on Flex's arm cannon: BEAM grabs a crate, a pot, a boulder or a Scout in front of him, carries it, and BEAM or FIRE throws it.
    /// Also "marks": things in the world that do something when they are shot (mushrooms, lamps, sand heaps, tanks) or when something heavy hits them.
    /// </summary>
    public partial class RealmLevel
    {
        class Mark { public Vector3 pos; public float r = 1f; public bool inside, heavy, foe; public float pull; public System.Func<bool> live = () => true; public System.Action<float, Vector3> hit; public Transform view; }
        readonly List<Mark> marks = new List<Mark>(); Mark aimMark;
        bool HitMark(Vector3 p, float power, Vector3 dir, bool heavy) { for (int i = 0; i < marks.Count; i++) { var m = marks[i]; float r = m.r + (heavy ? 0.9f : 0f); if ((m.pos - p).sqrMagnitude > r * r || !m.live()) continue; if (m.heavy && !heavy) { fx.Play("Ting", 0.5f, 0.1f, 0.1f); if (toastT <= 0f) Toast(HasBeam ? "Throw something heavy at it" : "Too strong to shoot"); return true; } m.hit(power, dir); return true; } return false; }

        class Loose { public string model; public Vector3 pos, vel, home; public Transform view; public float r, size, t; public bool held, flying, breaks, inside, gone; }
        readonly List<Loose> looses = new List<Loose>(); Loose load; Grey loadGrey; float loadT, pullT; Transform tractor; Renderer tractorLook; static readonly Color BeamBlue = new Color(0.35f, 0.9f, 1f); const float Reach = 15f;

        Loose AddLoose(string model, Vector3 at, float r, float size, bool breaks, bool inside) { var g = Spawn(model, at, Quaternion.Euler(0f, at.x * 40f, 0f), size); var l = new Loose { model = model, r = r, size = size, breaks = breaks, inside = inside, pos = at + Vector3.up * (model == "CaveBoulder" ? r : 0f), view = g != null ? g.transform : new GameObject(model).transform }; l.home = l.pos; l.view.position = l.pos; looses.Add(l); return l; }
        void ClearLoose(bool inside) { for (int i = looses.Count - 1; i >= 0; i--) if (looses[i].inside == inside) { Destroy(looses[i].view.gameObject); looses.RemoveAt(i); } }
        bool Loaded => load != null || loadGrey != null;
        void DropLoad() { if (load != null) { load.held = false; load.flying = true; load.vel = Vector3.zero; load = null; } if (loadGrey != null) { if (loadGrey.Alive) greys.Stun(loadGrey, 0.6f); loadGrey = null; } if (tractor != null) tractorLook.enabled = false; }

        Loose grabLoose; Break grabBreak; Grey grabGrey;
        /// <summary>The best thing to grab: near, and near the middle of the picture.</summary>
        bool FindGrab()
        {
            grabLoose = null; grabBreak = null; grabGrey = null; if (!HasBeam || mode != Mode.Walk) return false; Vector3 at = walk.Position + Vector3.up, view = Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward; float best = 1e9f;
            float Score(Vector3 p) { Vector3 d = p - at; float m = d.magnitude; if (m > Reach) return 1e9f; d.y = 0f; float a = Vector3.Angle(view, d); return a > (m < 3.5f ? 110f : 42f) ? 1e9f : m + a * 0.16f; }
            foreach (var l in looses) if (!l.gone && !l.held && !l.flying) { float s = Score(l.pos); if (s < best) { best = s; grabLoose = l; } }
            foreach (var b in breaks) if (!b.item.gone && (b.item.kind == "Crate" || b.item.kind == "Pot")) { float s = Score(b.mid); if (s < best) { best = s; grabLoose = null; grabBreak = b; } }
            foreach (var g in greys.all) if (g.Alive && g.kind == GreyKind.Scout && g.state != Grey.State.Hover) { float s = Score(g.Chest) - 1.5f; if (s < best) { best = s; grabLoose = null; grabBreak = null; grabGrey = g; } }
            return best < 1e8f;
        }
        /// <summary>In level 1 his glove can grab from the start, whatever he found outside.</summary>
        bool HasBeam => save.beam || place == Place.Trail || place == Place.Ceibah; bool beamCan; bool BeamShown => HasBeam && !Seated && (Loaded || beamCan || PullReady);

        void StepTractor(float dt)
        {
            if (tractor == null) { tractor = Beam("Tractor Beam", 0.3f, 1f, BeamBlue, out tractorLook); tractorLook.enabled = false; }
            bool foot = mode == Mode.Walk; beamCan = false; if (!HasBeam) return; if (!foot && Loaded) DropLoad(); if (foot && !Loaded) beamCan = FindGrab(); tractorLook.enabled = false;
            if (foot && input.BeamPressed)
            {
                if (Loaded) { Throw(); return; }
                if (beamCan) { if (grabBreak != null) { var k = grabBreak; plants.Show(k.item, false); k.item.back = 150f; grabLoose = AddLoose(k.item.kind, k.item.pos, 0.6f * k.item.scale, k.item.scale, true, place != Place.Out); } if (grabGrey != null) { loadGrey = grabGrey; greys.Wake(loadGrey.group); Toast("Gotcha!"); } else { load = grabLoose; load.held = true; } loadT = 0f; fx.Play("Magnet", 0.7f); beamCan = false; } else fx.Play("Ting", 0.25f);
            }
            else if (Loaded && input.FirePressed && loadT > 0.25f) { Throw(); return; }
            if (Loaded)
            {
                loadT += dt; Vector3 fwd = Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward, want = walk.Position + fwd * 3.3f + Vector3.up * (2.0f + 0.12f * Mathf.Sin(Time.time * 3f)) + Quaternion.Euler(0f, camYaw, 0f) * Vector3.right * 0.9f, now;
                if (loadGrey != null) { if (!loadGrey.Alive) { loadGrey = null; return; } greys.Stun(loadGrey, 0.5f); loadGrey.pos = Vector3.Lerp(loadGrey.pos, want - Vector3.up * 0.9f, 1f - Mathf.Exp(-7f * dt)); loadGrey.yaw += 160f * dt; now = loadGrey.Chest; if (loadT > 6f) { DropLoad(); return; } }
                else { load.pos = Vector3.Lerp(load.pos, want, 1f - Mathf.Exp(-7f * dt)); load.view.Rotate(20f * dt, 60f * dt, 0f, Space.World); load.view.position = load.pos; now = load.pos; }
                Vector3 arm = walk.Position + Vector3.up * 1.25f + fwd * 0.5f; TractorLine(arm, now, 0.34f); aimDir = fwd; fireHeldT = Mathf.Max(fireHeldT, 0.1f); if ((int)(loadT * 8f) != (int)((loadT - dt) * 8f)) fx.Mote(Vector3.Lerp(arm, now, Random.value), Random.insideUnitSphere * 0.6f, BeamBlue, 0.25f, 0.5f);
            }
        }
        void TractorLine(Vector3 a, Vector3 b, float wide) { Vector3 d = b - a; tractorLook.enabled = true; tractor.SetPositionAndRotation(a, Quaternion.FromToRotation(Vector3.up, d)); tractor.localScale = new Vector3(wide, d.magnitude * 1.25f, wide); tractorLook.sharedMaterial.SetFloat("_Power", 1.5f + 0.4f * Mathf.Sin(Time.time * 12f)); }

        void Throw()
        {
            Vector3 fwd = Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward, from = load != null ? load.pos : loadGrey.Chest; Vector3 aim = from + fwd * 22f - Vector3.up * 1.2f; var self = loadGrey; float best = 1e9f;
            foreach (var g in greys.all) if (g != self && g.Alive) { Vector3 d = g.Chest - from; if (d.magnitude > 30f) continue; float a = Vector3.Angle(fwd, new Vector3(d.x, 0f, d.z)); if (a < 24f && a + d.magnitude * 0.4f < best) { best = a + d.magnitude * 0.4f; aim = g.Chest; } }
            foreach (var m in marks) if (m.live()) { Vector3 d = m.pos - from; if (d.magnitude > 30f) continue; float a = Vector3.Angle(fwd, new Vector3(d.x, 0f, d.z)); if (a < 32f && a * (m.heavy ? 0.3f : 1f) + d.magnitude * 0.4f < best) { best = a * (m.heavy ? 0.3f : 1f) + d.magnitude * 0.4f; aim = m.pos; } }
            float time = Mathf.Max(0.15f, Vector3.Distance(from, aim) / 27f); Vector3 v = (aim - from) / time + Vector3.up * 0.5f * 14f * time; fx.Play("Whoosh", 1f); fx.Play("Comet", 0.4f); kick = 1f; fx.Burst(from, BeamBlue, 22, 4f, 0.3f, 0.4f);
            if (load != null) { load.held = false; load.flying = true; load.vel = v; load.t = 0f; load = null; } else { var g = loadGrey; loadGrey = null; g.pos += Vector3.zero; tossed.Add(new Toss { g = g, vel = v }); }
        }
        class Toss { public Grey g; public Vector3 vel; public float t; } readonly List<Toss> tossed = new List<Toss>();

        void StepLoose(float dt)
        {
            for (int i = looses.Count - 1; i >= 0; i--)
            {
                var l = looses[i]; if (!l.flying) continue; l.t += dt; l.vel.y -= 14f * dt; bool bang = false; Vector3 step = l.vel * dt; for (int k = 1; k <= 3 && !bang; k++) { Vector3 p = l.pos + step * (k / 3f); if (l.vel.sqrMagnitude > 60f && (HitMark(p, 6f, l.vel, true) || NearFoe(p, l.r + 0.6f, null)) || solids.Inside(p, 0.2f) || p.y - (l.model == "CaveBoulder" ? l.r : 0f) <= solids.Floor(p.x, p.z, p.y + 0.3f)) bang = true; }
                if (!bang) { l.pos += step; l.view.position = l.pos; l.view.Rotate(300f * dt, 90f * dt, 0f, Space.World); if (l.t > 4f) Reset(l); continue; }
                bool hard = l.vel.sqrMagnitude > 60f; if (hard) { Bang(l.pos, 5f, 2.6f, null); shake = Mathf.Max(shake, 0.35f); } if (l.breaks && hard) { fx.Play(l.model == "Pot" ? "Shatter" : "Crack", 0.8f); fx.Burst(l.pos, new Color(0.85f, 0.6f, 0.32f), 26, 4f, 0.3f, 0.8f); Moths(3, l.pos + Vector3.up * 0.4f); Destroy(l.view.gameObject); looses.RemoveAt(i); continue; }
                l.vel = hard ? new Vector3(-l.vel.x, 0f, -l.vel.z) * 0.12f : Vector3.zero; float y = solids.Floor(l.pos.x, l.pos.z, l.pos.y + 0.6f) + (l.model == "CaveBoulder" ? l.r : 0f); if (hard && l.pos.y > y + 0.2f) { l.flying = true; l.pos -= step; continue; } l.flying = false; if (y < l.home.y - 3f) Reset(l); else { l.pos.y = y; l.view.position = l.pos; if (l.model != "CaveBoulder") l.view.rotation = Quaternion.Euler(0f, l.view.eulerAngles.y, 0f) * (props.Get(l.model) != null ? props.Get(l.model).transform.localRotation : Quaternion.identity); }
            }
            for (int i = tossed.Count - 1; i >= 0; i--)
            {
                var s = tossed[i]; s.t += dt; var g = s.g; if (!g.Alive) { tossed.RemoveAt(i); continue; } greys.Stun(g, 0.5f); s.vel.y -= 14f * dt; Vector3 p = g.pos + s.vel * dt; bool bang = solids.Inside(p + Vector3.up * 0.9f, 0.2f) || p.y <= solids.Floor(p.x, p.z, p.y + 0.4f) || NearFoe(p + Vector3.up * 0.9f, 1.1f, g) || HitMark(p + Vector3.up * 0.9f, 4f, s.vel, true); if (!bang && s.t < 3f) { g.pos = p; g.yaw += 700f * dt; continue; }
                tossed.RemoveAt(i); if (g.pos.y < checkpoint.y - 5f && place != Place.Out || s.t >= 3f) { HitGrey(g, 99f, s.vel, g.Chest, true); continue; } Bang(g.Chest, 3f, 2.4f, g); HitGrey(g, 3f, s.vel, g.Chest, true); if (g.Alive) greys.Stun(g, 1.6f);
            }
        }
        void Reset(Loose l) { l.flying = false; l.pos = l.home; l.vel = Vector3.zero; l.view.position = l.pos; fx.Burst(l.pos, BeamBlue, 14, 2f, 0.25f, 0.5f); }
        bool NearFoe(Vector3 p, float r, Grey not) { foreach (var g in greys.all) if (g != not && g.Alive && (g.Chest - p).sqrMagnitude < r * r) return true; foreach (var b in beasts) if ((b.Mid - p).sqrMagnitude < r * r) return true; return false; }
        void Bang(Vector3 at, float power, float r, Grey not) { fx.Play("Boom", 0.55f, 0.1f); fx.Burst(at, new Color(1f, 0.85f, 0.6f), 26, 5f, 0.4f, 0.6f); foreach (var g in greys.all.ToArray()) if (g != not && g.Alive && (g.Chest - at).sqrMagnitude < r * r) { if (g.HasShield) greys.PullShield(g); HitGrey(g, power, g.Chest - at, g.Chest, true); } for (int i = beasts.Count - 1; i >= 0; i--) if (i < beasts.Count && (beasts[i].Mid - at).sqrMagnitude < r * r) HitBeast(beasts[i], power, beasts[i].Mid - at); }
    }
}
