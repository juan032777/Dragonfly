using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Cinder Path (index8.html f7, fireTick): flame vents and fire walls on a rhythm, salamanders that leave burning
    /// trails, lava slugs, the fireball-spitting big salamander, hopping ground dragons, the old dragon (two stomps, fire
    /// breath), baby dragons in the air and drifting sparks. Flex's shots kill them and put fires out for 4 s.
    /// </summary>
    public partial class OnFootTestLevel
    {
        static readonly Color FireCol = new Color(1f, 0.45f, 0.12f), HotCol = new Color(1f, 0.8f, 0.35f);
        float fireT;
        readonly Dictionary<FireZone, float> zoneOut = new Dictionary<FireZone, float>();
        readonly Dictionary<FireZone, (Transform root, List<Renderer> glows)> zoneViews = new Dictionary<FireZone, (Transform, List<Renderer>)>();
        readonly Dictionary<FireFoe, Transform> foeViews = new Dictionary<FireFoe, Transform>();
        readonly Dictionary<FireBit, (Transform t, Renderer g)> bitViews = new Dictionary<FireBit, (Transform, Renderer)>();
        readonly List<(BoulderPuzzle p, List<Renderer> glows)> fireGateViews = new List<(BoulderPuzzle, List<Renderer>)>();
        PropSet cinderSet, fireSet;

        void ClearCinderViews()
        {
            zoneOut.Clear(); zoneViews.Clear(); foeViews.Clear(); fireGateViews.Clear();
            foreach (var kv in bitViews) if (kv.Value.t != null) Destroy(kv.Value.t.gameObject);
            bitViews.Clear(); fireT = 0f;
        }

        // ---------------------------------------------------------------- rules

        bool ZoneOut(FireZone z) => zoneOut.TryGetValue(z, out var t) && t > 0f;

        void StepCinder(float prevY, float hx0, float hx1, float hy0, float hy1)
        {
            if (map.fireFoes.Count == 0 && map.fireZones.Count == 0 && !map.lair) return;   // Cinder Path, and Scorched Dunes' dragons
            fireT += Dt;
            float gy = map.groundY;
            foreach (var z in map.fireZones)
            {
                if (zoneOut.TryGetValue(z, out var o) && o > 0f) zoneOut[z] = o - Dt;
                float c = (fireT + z.ph) % z.Period;
                z.on = c < z.OnTime && !ZoneOut(z);
                z.warn = !z.on && c > z.Period - 0.6f;
                if (z.on && hx1 > z.x - z.HalfWidth && hx0 < z.x + z.HalfWidth && hy0 < gy && hy1 > gy - z.Height)
                    if (FireHurt() && phase != Phase.Playing) return;
            }
            for (int i = map.fireBits.Count - 1; i >= 0; i--)
            {
                var b = map.fireBits[i];
                b.life -= Dt;
                switch (b.kind)
                {
                    case FireBit.Kind.Trail:
                    case FireBit.Kind.Slime:
                        if (b.life > 0f && Mathf.Abs(flex.X - b.x) < 14f && hy1 >= gy - 4f && flex.OnGround && FireHurt() && phase != Phase.Playing) return;
                        break;
                    case FireBit.Kind.Ball:
                        b.vy += 900f * Dt; b.x += b.vx * Dt; b.y += b.vy * Dt;
                        if (b.y > gy) b.life = 0f;
                        if (b.life > 0f && Mathf.Abs(b.x - flex.X) < 16f && b.y > hy0 && b.y < hy1 + 4f) { b.life = 0f; if (FireHurt() && phase != Phase.Playing) return; }
                        break;
                    case FireBit.Kind.Breath:
                    {
                        float fx0 = Mathf.Min(b.x, b.x + b.dir * 80f), fx1 = Mathf.Max(b.x, b.x + b.dir * 80f);
                        if (b.life > 0f && hx1 > fx0 && hx0 < fx1 && hy1 > b.y - 40f && hy0 < b.y && FireHurt() && phase != Phase.Playing) return;
                        break;
                    }
                }
                if (b.life <= 0f)
                {
                    if (b.kind == FireBit.Kind.Ball) fx.Burst(W(b.x, Mathf.Min(b.y, gy)), FireCol, 8, 1.6f, 0.1f, 0.35f);
                    if (bitViews.TryGetValue(b, out var v)) { Destroy(v.t.gameObject); bitViews.Remove(b); }
                    map.fireBits.RemoveAt(i);
                }
            }
            foreach (var f in map.fireFoes)
            {
                if (!f.alive) continue;
                switch (f.kind)
                {
                    case FireFoe.Kind.Salamander:
                        f.ph += Dt * 16f; Patrol(f);
                        if ((f.tr -= Dt) <= 0f) { f.tr = 0.22f; AddBit(FireBit.Kind.Trail, f.x, f.y, 1.0f); }
                        if (FoeTouch(f, prevY, 22f, 18f, "STOMP +2", 2)) return;
                        break;
                    case FireFoe.Kind.Slug:
                        f.ph += Dt * 3f; Patrol(f);
                        if ((f.tr -= Dt) <= 0f) { f.tr = 0.5f; AddBit(FireBit.Kind.Slime, f.x + 12f, f.y, 2.2f); }
                        if (FoeTouch(f, prevY, 24f, 20f, "STOMP +2", 2)) return;
                        break;
                    case FireFoe.Kind.BigSalamander:
                        f.ph += Dt; f.face = flex.X < f.x ? 1 : -1;
                        if (Mathf.Abs(flex.X - f.x) < 420f && (f.cool -= Dt) <= 0f)
                        {
                            f.cool = 2.2f; f.mouth = 0.35f; fx.Play("Shot", 0.5f, 0.15f);
                            map.fireBits.Add(new FireBit { kind = FireBit.Kind.Ball, x = f.x - f.face * 20f, y = f.y - 22f, vx = -f.face * (230f + Mathf.Abs(flex.X - f.x) * 0.3f), vy = -340f, life = 2.4f });
                        }
                        if (f.mouth > 0f) f.mouth -= Dt;
                        if (FoeTouch(f, prevY, 28f, 26f, "STOMP +3", 3)) return;
                        break;
                    case FireFoe.Kind.GroundDragon:
                        f.face = flex.X < f.x ? 1 : -1;
                        if (!f.air)
                        {
                            if ((f.cool -= Dt) <= 0f && Mathf.Abs(flex.X - f.x) < 360f) { f.air = true; f.vy = -400f; f.vx = (flex.X < f.x ? -1f : 1f) * 80f; f.cool = 1.0f + Random.value * 0.6f; }
                        }
                        else
                        {
                            f.vy += 1500f * Dt; f.x += f.vx * Dt; f.y += f.vy * Dt;
                            if (f.x < f.homeX - 80f || f.x > f.homeX + 80f) f.vx *= -1f;
                            if (f.y >= f.baseY) { f.y = f.baseY; f.air = false; f.vy = 0f; }
                        }
                        if (FoeTouch(f, prevY, 22f, 30f, "STOMP +2", 2)) return;
                        break;
                    case FireFoe.Kind.OldDragon:
                        f.face = flex.X < f.x ? 1 : -1;
                        if (f.hurtT > 0f) f.hurtT -= Dt;
                        if (f.breath > 0f) f.breath -= Dt; else Patrol(f);
                        if (Mathf.Abs(flex.X - f.x) < 260f && f.breath <= 0f && (f.cool -= Dt) <= 0f)
                        {
                            f.cool = 2.6f; f.breath = 1.0f; fx.Play("Boom", 0.35f, 0.1f);
                            map.fireBits.Add(new FireBit { kind = FireBit.Kind.Breath, x = f.x - f.face * 26f, y = f.y - 26f, dir = -f.face, life = 1.0f });
                        }
                        if (FoeTouch(f, prevY, 32f, 48f, "STOMP +4", 4)) return;
                        break;
                    case FireFoe.Kind.BabyDragon:
                    {
                        f.ph += Dt * 1.7f;
                        float nx = f.hx + Mathf.Sin(f.ph) * 70f;
                        f.face = nx < f.x ? 1 : -1; f.x = nx; f.y = f.hy + Mathf.Sin(f.ph * 2.2f) * 18f;
                        if (FoeTouch(f, prevY, 18f, 24f, "STOMP +2", 2, 10f)) return;
                        break;
                    }
                    case FireFoe.Kind.EmberBat:
                        // Hangs from the roof, drops at Flex when he passes under, then flaps back up (HTML t:'ebat').
                        f.ph += Dt * 3f;
                        if (f.st == 0)
                        {
                            f.x = f.hx + Mathf.Sin(f.ph) * 10f; f.y = f.hy + Mathf.Sin(f.ph * 2f) * 5f;
                            if (flex.X > f.x - 160f && flex.X < f.x + 40f) { f.st = 1; f.dvx = (flex.X - f.x) * 1.3f; f.dvy = 300f; fx.Play("Whoosh", 0.35f, 0.1f); }
                        }
                        else if (f.st == 1) { f.x += f.dvx * Dt; f.y += f.dvy * Dt; if (f.y > map.groundY - 24f) f.st = 2; }
                        else { f.y -= 170f * Dt; if (f.y <= f.hy) { f.st = 0; f.hx = f.x; } }
                        if (FoeTouch(f, prevY, 16f, 16f, "STOMP +2", 2, 8f)) return;
                        break;
                    case FireFoe.Kind.Spark:
                        f.ph += Dt * 2.5f; f.x = f.hx + Mathf.Sin(f.ph) * 40f; f.y = f.hy + Mathf.Cos(f.ph * 1.6f) * 30f;
                        if (Mathf.Abs(f.x - flex.X) < 12f && f.y > hy0 && f.y < hy1)
                        {
                            f.alive = false; fx.Burst(W(f.x, f.y), HotCol, 10, 2f, 0.1f, 0.35f);
                            if (FireHurt() && phase != Phase.Playing) return;
                        }
                        break;
                }
            }
            // Falling into the lava between the rocks.
            if (map.fireLook && !splashed && flex.Y > gy + 40f) { splashed = true; fx.Play("Boom", 0.5f, 0f); fx.Burst(W(flex.X, gy + 30f), FireCol, 24, 3f, 0.14f, 0.6f); }
        }

        void Patrol(FireFoe f)
        {
            f.x += f.vx * Dt;
            if (f.x < f.minX || f.x > f.maxX) f.vx *= -1f;
        }

        void AddBit(FireBit.Kind k, float x, float y, float life) => map.fireBits.Add(new FireBit { kind = k, x = x, y = y, life = life });

        /// <summary>The HTML touch(): land on top to stomp (the old dragon takes two), otherwise it hurts.</summary>
        bool FoeTouch(FireFoe f, float prevY, float w, float h, string msg, int reward, float lift = 0f)
        {
            float fy = f.y + lift;
            if (Mathf.Abs(f.x - flex.X) >= w || flex.Y <= fy - h || flex.Y - tuning.bodyHeight >= fy) return false;
            if (flex.VY > 0f && prevY < fy - h * 0.5f)
            {
                if (f.hp > 1) { f.hp--; f.hurtT = 0.5f; flex.VY = -520f; flex.OnGround = false; Toast("ROAR!"); fx.Play("Crack", 0.8f, 0.05f); return false; }
                KillFoe(f, msg, reward); flex.VY = -480f; flex.OnGround = false;
                return false;
            }
            return flex.Carry <= 0f && !(lavaDash > 0f && f.kind != FireFoe.Kind.OldDragon) && Hurt() && phase != Phase.Playing;
        }

        void KillFoe(FireFoe f, string msg, int reward)
        {
            f.alive = false; moths += reward; Toast(msg); AddSnack(f.x, f.y);
            fx.Play("Pop", 0.85f, 0.06f); fx.Burst(W(f.x, f.y - 14f), FireCol, 16, 2.6f, 0.13f, 0.5f);
        }

        /// <summary>Flex's shots: kill fire creatures (the old dragon takes two) and put vents and walls out for 4 s.</summary>
        bool BoltHitsFire(float bx, float by)
        {
            foreach (var f in map.fireFoes)
            {
                if (!f.alive) continue;
                float hh = f.kind == FireFoe.Kind.OldDragon ? 48f : f.kind == FireFoe.Kind.BigSalamander ? 26f : 20f;
                float cy = f.kind == FireFoe.Kind.BabyDragon || f.kind == FireFoe.Kind.Spark || f.kind == FireFoe.Kind.EmberBat ? f.y + 8f : f.y - hh / 2f;
                if (Mathf.Abs(bx - f.x) < 24f && Mathf.Abs(by - cy) < hh / 2f + 10f)
                {
                    if (f.hp > 1) { f.hp--; f.hurtT = 0.5f; Toast("ROAR!"); fx.Play("Crack", 0.7f, 0.05f); }
                    else KillFoe(f, "SPLASH +2", 2);
                    return true;
                }
            }
            foreach (var z in map.fireZones)
                if (z.on && Mathf.Abs(bx - z.x) < 30f && by > map.groundY - z.Height)
                {
                    zoneOut[z] = 4f; Toast("💧 FIZZ!"); fx.Play("Pop", 0.6f, 0.1f);
                    fx.Burst(W(z.x, map.groundY - 60f), new Color(0.75f, 0.85f, 1f), 14, 2f, 0.14f, 0.6f);
                    return true;
                }
            return false;
        }

        // ---------------------------------------------------------------- views

        Transform FireModel(string name, float x, float y, float size, float z = 0f)
        {
            var v = Place(name, levelRoot, x, y, size, z);
            return v;
        }

        List<Renderer> FlameStack(Transform parent, float x, float baseY, float height, float width, int n)
        {
            var list = new List<Renderer>();
            for (int k = 0; k < n; k++)
            {
                var g = fx.Glow(parent, FireCol, width / Ppu * 3.6f);
                g.transform.position = ToWorld(x, baseY - (k + 0.5f) * height / n, -0.35f);
                list.Add(g);
            }
            return list;
        }

        void BuildCinderViews()
        {
            float gy = map.groundY;
            // Lava under the whole level: it shows wherever the ground has a gap.
            // Set back behind the ledges' bodies, so it only shows through the gaps.
            if (map.mines) Box(levelRoot, -400f, gy + 40f, map.length + 1200f, 420f, 1.6f, new Color(0.04f, 0.025f, 0.02f)).position += new Vector3(0f, 0f, 1.35f);   // a dark drop, not lava
            if (map.fireLook && !map.mines) {
            var lava = Stretch("LavaPool", levelRoot, -400f, gy + 34f, map.length + 1200f, 6f, 1.6f, 1.3f);
            if (lava == null) Box(levelRoot, -400f, gy + 34f, map.length + 1200f, 8f, 1.6f, new Color(1f, 0.4f, 0.1f)).position += new Vector3(0f, 0f, 1.3f);
            Box(levelRoot, -400f, gy + 40f, map.length + 1200f, 420f, 1.6f, new Color(0.35f, 0.08f, 0.02f)).position += new Vector3(0f, 0f, 1.35f);
            }
            foreach (var z in map.fireZones)
            {
                if (z.kind == FireZone.Kind.Fall) continue;   // drawn by BuildMagmaViews
                var root = new GameObject(z.kind == FireZone.Kind.Wall ? "Fire wall" : "Flame vent").transform; root.SetParent(levelRoot, false);
                var vent = Place("FlameVent", root, z.x, gy + 4f, z.kind == FireZone.Kind.Wall ? 0.9f : 0.6f, -0.2f);
                if (vent == null) Box(root, z.x - 18f, gy - 10f, 36f, 14f, 0.6f, new Color(0.2f, 0.1f, 0.08f));
                var glows = FlameStack(root, z.x, gy - 4f, z.Height, z.HalfWidth * 1.6f, z.kind == FireZone.Kind.Wall ? 12 : 8);
                zoneViews[z] = (root, glows);
            }
            foreach (var f in map.fireFoes)
            {
                string name; float size;
                switch (f.kind)
                {
                    case FireFoe.Kind.Salamander: name = "Salamander"; size = 0.55f; break;
                    case FireFoe.Kind.BigSalamander: name = "BigSalamander"; size = 0.85f; break;
                    case FireFoe.Kind.Slug: name = "LavaSlug"; size = 0.55f; break;
                    case FireFoe.Kind.GroundDragon: name = "GroundDragon"; size = 0.75f; break;
                    case FireFoe.Kind.OldDragon: name = "OldDragon"; size = 1.15f; break;
                    case FireFoe.Kind.BabyDragon: name = "BabyDragon"; size = 0.55f; break;
                    case FireFoe.Kind.EmberBat: name = "EmberBat"; size = 0.5f; break;
                    default: name = "Spark"; size = 0.3f; break;
                }
                var v = Place(name, levelRoot, f.x, f.y, size, -0.1f);
                if (v == null) { v = Prim(PrimitiveType.Sphere, levelRoot, FireCol); v.localScale = Vector3.one * size * 0.4f; }
                if (f.kind == FireFoe.Kind.Spark || f.kind == FireFoe.Kind.BigSalamander) fx.Glow(v, (f.kind == FireFoe.Kind.Spark ? HotCol : FireCol) * 0.5f, f.kind == FireFoe.Kind.Spark ? 1.4f : 1.6f).transform.localPosition = new Vector3(0f, f.kind == FireFoe.Kind.Spark ? 0f : 0.15f, 0.3f);
                foeViews[f] = v;
            }
            foreach (var p in map.puzzles)
            {
                if (!map.fireGates.Contains(p)) continue;
                var root = new GameObject("Fire gate").transform; root.SetParent(levelRoot, false);
                Place("FlameVent", root, p.gate.x + p.gate.w / 2f, gy + 4f, 1.0f, -0.2f);
                var gl = FlameStack(root, p.gate.x + p.gate.w / 2f, gy - 4f, p.gate.h, 34f, 16);
                // The vent the boulder plugs (HTML puz vent:1) glows until it is covered.
                Place("FlameVent", root, (p.plateX0 + p.plateX1) / 2f, gy + 8f, 1.1f, -0.5f);
                gl.AddRange(FlameStack(root, (p.plateX0 + p.plateX1) / 2f, gy, 50f, 40f, 2));
                fireGateViews.Add((p, gl));
            }
        }

        void SyncCinderViews()
        {
            float t = Time.time;
            foreach (var kv in zoneViews)
            {
                var z = kv.Key; var gl = kv.Value.glows;
                for (int k = 0; k < gl.Count; k++)
                {
                    bool show = z.on || (z.warn && k == 0);
                    gl[k].enabled = show;
                    if (!show) continue;
                    float flick = 0.85f + 0.3f * Mathf.Sin(t * 13f + k * 1.7f + z.x);
                    Color c = Color.Lerp(HotCol, FireCol, k / (float)gl.Count) * (z.warn ? 0.45f + 0.35f * Mathf.Sin(t * 30f) : 1f) * flick;
                    LevelFx.SetGlow(gl[k], c);
                    float baseS = z.HalfWidth * 1.6f / Ppu * 3.6f * (1f - 0.45f * k / gl.Count);
                    gl[k].transform.localScale = Vector3.one * baseS * (z.warn ? 0.5f : flick);
                }
            }
            foreach (var kv in foeViews)
            {
                var f = kv.Key; var v = kv.Value;
                v.gameObject.SetActive(f.alive);
                if (!f.alive) continue;
                bool blink = f.hurtT > 0f && Mathf.Sin(t * 60f) > 0f;
                v.localScale = Vector3.one * (blink ? 0.001f : 1f) * BaseSize(f);
                int face = f.kind == FireFoe.Kind.Salamander || f.kind == FireFoe.Kind.Slug ? (f.vx < 0f ? 1 : -1) : f.face;
                float bob = f.kind == FireFoe.Kind.Salamander ? Mathf.Sin(f.ph) * 6f : f.kind == FireFoe.Kind.Slug ? Mathf.Sin(f.ph) * 4f : 0f;
                v.position = ToWorld(f.x, f.y, -0.1f);
                float tilt = f.kind == FireFoe.Kind.GroundDragon && f.air ? (f.vy < 0f ? 12f : -10f) : f.kind == FireFoe.Kind.BigSalamander && f.mouth > 0f ? 10f : 0f;
                v.rotation = Quaternion.Euler(0f, face == 1 ? 0f : 180f, 0f) * Quaternion.Euler(0f, bob, tilt);
                if (f.kind == FireFoe.Kind.Spark) v.rotation = Quaternion.Euler(0f, 0f, t * 200f);
                if (f.kind == FireFoe.Kind.EmberBat)
                {
                    // Faces the camera, wings out: flap by squashing its width, tip into the dive.
                    v.rotation = Quaternion.Euler(0f, 0f, f.st == 1 ? -20f * Mathf.Sign(f.dvx) : Mathf.Sin(f.ph * 1.4f) * 8f);
                    v.localScale = new Vector3(BaseSize(f) * (0.75f + 0.25f * Mathf.Sin(t * 18f + f.ph)), BaseSize(f), BaseSize(f));
                    v.position = ToWorld(f.x, f.y + 8f, -0.1f);
                }
            }
            foreach (var b in map.fireBits)
            {
                if (!bitViews.TryGetValue(b, out var bv))
                {
                    var root = new GameObject("fire bit").transform; root.SetParent(levelRoot, false);
                    float s = b.kind == FireBit.Kind.Ball ? 0.55f : b.kind == FireBit.Kind.Breath ? 0.9f : 0.32f;
                    var g = fx.Glow(root, b.kind == FireBit.Kind.Slime ? new Color(1f, 0.35f, 0.05f) : FireCol, s);
                    if (b.kind == FireBit.Kind.Ball) { var core = Prim(PrimitiveType.Sphere, root, HotCol); core.localScale = Vector3.one * 0.14f; }
                    if (b.kind == FireBit.Kind.Breath)
                        for (int k = 1; k < 4; k++) { var g2 = fx.Glow(root, Color.Lerp(HotCol, FireCol, k / 3f), s * (1f - k * 0.12f)); g2.transform.localPosition = new Vector3(b.dir * k * 0.24f, k * 0.03f, 0f); }
                    bv = (root, g); bitViews[b] = bv;
                }
                float a = b.kind == FireBit.Kind.Trail || b.kind == FireBit.Kind.Slime ? Mathf.Clamp01(b.life) : 1f;
                bv.t.position = ToWorld(b.x, b.kind == FireBit.Kind.Trail || b.kind == FireBit.Kind.Slime ? b.y - 6f : b.y, -0.3f);
                bv.t.localScale = Vector3.one * (0.4f + 0.6f * a) * (b.kind == FireBit.Kind.Breath ? 0.8f + 0.3f * Mathf.Sin(t * 25f) : 1f);
            }
            foreach (var (p, gl) in fireGateViews)
            {
                float a = 1f - p.open;
                for (int k = 0; k < gl.Count; k++)
                {
                    gl[k].enabled = a > 0.02f;
                    float flick = 0.8f + 0.3f * Mathf.Sin(t * 9f + k);
                    LevelFx.SetGlow(gl[k], Color.Lerp(HotCol, FireCol, k / (float)gl.Count) * a * flick);
                    gl[k].transform.localScale = Vector3.one * (1.1f + 0.2f * Mathf.Sin(t * 7f + k * 2f)) * (0.4f + 0.6f * a);
                }
            }
        }

        float BaseSize(FireFoe f) => f.kind switch
        {
            FireFoe.Kind.Salamander => 0.55f, FireFoe.Kind.BigSalamander => 0.85f, FireFoe.Kind.Slug => 0.55f,
            FireFoe.Kind.GroundDragon => 0.75f, FireFoe.Kind.OldDragon => 1.15f, FireFoe.Kind.BabyDragon => 0.55f, FireFoe.Kind.EmberBat => 0.5f, _ => 0.3f,
        };
    }
}
