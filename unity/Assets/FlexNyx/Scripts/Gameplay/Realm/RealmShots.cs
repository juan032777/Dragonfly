using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// FIRE in the realm: Flex's own arm cannon, on foot and from Nyx's back, never runs out. Shots lean toward the nearest thing worth hitting.
    /// Crates, pots, rotten logs and puffballs break and come back a few minutes after you leave. Found guns come in step 2.
    /// </summary>
    public partial class RealmLevel
    {
        const float Every = 0.2f, BoltSpeed = 62f;
        class Bolt { public Transform view; public Vector3 pos, dir; public float left; public RealmPlants.Item target; public bool on; }
        class Break { public RealmPlants.Item item; public Vector3 mid; public float size; }
        readonly List<Bolt> bolts = new List<Bolt>(); readonly List<Break> breaks = new List<Break>();
        float coolT, fireHeldT; float? aimYaw; int nextHeart = 4;

        void SetUpBreakables()
        {
            foreach (var k in map.breaks) if (plants.items.TryGetValue(k, out var l)) foreach (var it in l) breaks.Add(new Break { item = it, size = (k == "Puffball" ? 1.05f : k == "RottenLog" ? 1.1f : 0.8f) * it.scale, mid = it.pos + Vector3.up * (k == "RottenLog" ? 0.45f : 0.6f) * it.scale });
            var mesh = Gameplay.Hub.HubArt.LowSphere(); var m = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); m.color = new Color(0.4f, 0.95f, 1f); m.SetColor("_BaseColor", m.color); m.SetColor("_EmissionColor", new Color(0.35f, 1.3f, 1.6f) * 1.6f);
            for (int i = 0; i < 18; i++) { var t = Piece("Shot", mesh, m); t.localScale = new Vector3(0.3f, 0.3f, 1.5f); t.gameObject.SetActive(false); bolts.Add(new Bolt { view = t }); }
        }

        /// <summary>The thing nearest the middle of his aim, or null.</summary>
        Break Target(Vector3 at, Vector3 dir, float range, float wide)
        {
            Break best = null; float score = float.MaxValue;
            foreach (var b in breaks)
            {
                if (b.item.gone) continue; Vector3 d = b.mid - at; float m = d.magnitude; if (m > range || m < 0.3f) continue; float a = Vector3.Angle(dir, d); if (a > wide && m > 2.5f) continue;
                float s = m + a * range / 60f; if (s < score && Clear(at, b.mid)) { score = s; best = b; }
            }
            return best;
        }
        bool Clear(Vector3 a, Vector3 b) { int n = Mathf.CeilToInt(Vector3.Distance(a, b) / 1.5f); for (int i = 1; i < n; i++) if (solids.Inside(Vector3.Lerp(a, b, i / (float)n), 0.2f)) return false; return true; }

        void StepShots(float dt)
        {
            if (coolT > 0f) coolT -= dt; if (fireHeldT > 0f) fireHeldT -= dt; else aimYaw = null; bool foot = mode == Mode.Walk;
            if ((input.Fire || input.FirePressed) && (foot || mode == Mode.Fly))
            {
                fireHeldT = 0.35f;
                if (coolT <= 0f)
                {
                    coolT = Every; Vector3 at, dir; Break t;
                    if (foot) { dir = Quaternion.Euler(0f, camYaw, 0f) * Vector3.forward; if (Vector2.Dot(walk.Velocity.normalized, new Vector2(dir.x, dir.z)) < 0.2f && walk.Velocity.magnitude > 2f) dir = Quaternion.Euler(0f, walk.Yaw, 0f) * Vector3.forward; at = walk.Position + Vector3.up * 1.1f; t = Target(at, dir, 38f, 32f); if (t != null) dir = (t.mid - at).normalized; aimYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; at += dir * 0.7f; }
                    else { dir = HubForward; at = sim.Position + Vector3.up * 0.5f; t = Target(at, dir, 85f, 17f); if (t != null) dir = (t.mid - at).normalized; at += dir * 1.8f; }
                    foreach (var b in bolts) if (!b.on) { b.on = true; b.pos = at; b.dir = dir; b.left = foot ? 0.75f : 1.5f; b.target = t?.item; b.view.localScale = foot ? new Vector3(0.24f, 0.24f, 1.1f) : new Vector3(0.42f, 0.42f, 2.2f); b.view.gameObject.SetActive(true); Turn(b); break; }
                    fx.Play("Shot", 0.5f, 0.07f, 0.05f); fx.Burst(at, new Color(0.4f, 0.95f, 1f), 3, 1.4f, 0.16f, 0.16f);
                }
            }
            float speed = BoltSpeed + (foot ? 0f : sim.Speed);
            foreach (var b in bolts)
            {
                if (!b.on) continue; b.left -= dt; Vector3 step = b.dir * speed * dt; bool hit = false;
                for (int i = 1; i <= 3 && !hit; i++)
                {
                    Vector3 p = b.pos + step * (i / 3f);
                    foreach (var k in breaks) if (!k.item.gone && (k.mid - p).sqrMagnitude < (k.size + 0.35f) * (k.size + 0.35f)) { BreakOpen(k); hit = true; break; }
                    if (!hit && (solids.Inside(p, 0.2f) || p.y < 0f)) { fx.Burst(p, p.y < 0f ? new Color(0.8f, 1f, 1f) : new Color(1f, 0.85f, 0.55f), 7, 2.2f, 0.2f, 0.3f); hit = true; }
                }
                b.pos += step; Turn(b); if (hit || b.left <= 0f) { b.on = false; b.view.gameObject.SetActive(false); }
            }
            // Broken things come back once you are well away. Landing on a puffball pops it too.
            foreach (var k in breaks)
            {
                if (k.item.gone) { k.item.back -= dt; if (k.item.back <= 0f && (k.mid - Me).sqrMagnitude > 90f * 90f) plants.Show(k.item, true); }
                else if (foot && k.item.kind == "Puffball" && !walk.OnGround && walk.VY < 0f && (k.mid - walk.Position).sqrMagnitude < 1.7f * 1.7f) BreakOpen(k);
            }
        }
        Vector3 HubForward => Gameplay.Hub.HubFlight.Dir(sim.Yaw + flyLook, sim.Pitch * 0.8f);
        void Turn(Bolt b) => b.view.SetPositionAndRotation(b.pos, Quaternion.LookRotation(b.dir));

        void BreakOpen(Break k)
        {
            plants.Show(k.item, false); k.item.back = 150f; string kind = k.item.kind;
            Color c = kind == "Puffball" ? new Color(1f, 0.92f, 0.8f) : kind == "Pot" ? new Color(0.9f, 0.5f, 0.25f) : new Color(0.85f, 0.6f, 0.32f); fx.Burst(k.mid, c, kind == "Puffball" ? 40 : 22, kind == "Puffball" ? 5f : 3.6f, kind == "Puffball" ? 0.7f : 0.3f, 0.8f);
            if (kind == "Puffball")
            {
                fx.Play("Pop", 1f, 0.08f);
                if (mode == Mode.Walk && Vector3.Distance(walk.Position, k.item.pos) < 5f) { walk.Launch(19f); Toast("Whoosh!"); fx.Play("Wind", 0.7f); }
                return;
            }
            fx.Play(kind == "Pot" ? "Shatter" : "Crack", 0.8f, 0.08f); int n = 3; if (Random.value < 0.18f) { n = 12; fx.Play("MothGold", 0.8f); }
            if (hearts < maxHearts && --nextHeart <= 0) { nextHeart = 4; hearts++; heartShake = 0.4f; fx.Play("Star", 0.8f); Toast("A heart!"); }
            GameState.AddMoths(n); mothCount += n; mothFlash = 1.4f; fx.Play("Moth", 0.6f, 0.06f); fx.Burst(k.mid + Vector3.up * 0.4f, new Color(0.8f, 0.7f, 1f), n * 2, 2.4f, 0.28f, 0.7f);
        }
    }
}
