using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The Comet Rifle's scope (claude/safe-houses-and-scope.md, step 3; P said yes Dec 31). SCOPE goes in and out; drag to look; running or being hit closes it.
    /// Binoculars: what he looks at for a second gets on the map. Shooting: one exact, strong shot at a time, up to 80 m. Creatures far beyond where they wake up are shown as simple figures while he looks through it.
    /// </summary>
    public partial class RealmLevel
    {
        const float ScopeFar = 80f, ScopeFov = 15f, ScopePower = 4f, ScopeWait = 0.85f, SpyFar = 320f, SpyTime = 1f, FarFrom = 86f, FarTo = 260f; const int ScopeRounds = 3, FarMost = 12;
        bool scopeOn; float scopeYaw, scopePitch, scopeShot, scopeKick, scopeRun, scopeT, spyT; int scopeHearts; string spyName, spyNow; float spyFlash, spyDist; Texture2D scopeRing; readonly Dictionary<Nest, List<Beast>> farOnes = new Dictionary<Nest, List<Beast>>(); float farT;

        bool CanScope => mode == Mode.Walk && !sideOn && !Seated && !Loaded && arms.Current == Gun.Comet && (place == Place.Out || place == Place.Trail || place == Place.Beach) && film == null && scene <= 0f && glance <= 0f && inBlack == null && !gloomOn && !shaftOn;
        bool ScopeShown => (CanScope && walk.OnGround || scopeOn) && swapFor == null; Vector2 ScopeAt => new Vector2(W - 62f, H - 284f);

        void OpenScope() { scopeOn = true; scopeYaw = camYaw; scopePitch = 0f; scopeT = scopeRun = spyT = 0f; scopeHearts = hearts; spyNow = null; fx.Play("GunFlip", 0.6f); fx.Play("Ting", 0.35f); }
        void CloseScope()
        {
            if (!scopeOn) return; scopeOn = false; camYaw = scopeYaw; camPitch = 0f; walk.Yaw = bodyYaw = scopeYaw; cam.fieldOfView = Fov; camPos = WalkCameraWant(); flexRig?.SetVisible(true); nyxRig?.SetVisible(true); armWalk?.Visible(true); foreach (var k in farOnes) foreach (var b in k.Value) DropFar(b); farOnes.Clear(); fx.Play("GunFlip", 0.4f);
        }
        void DropFar(Beast b) { beasts.Add(b); Forget(b); }

        /// <summary>Once a frame, before he walks. True while he looks through it: then he stands still.</summary>
        bool StepScope(float dt)
        {
            if (input.ScopePressed && ScopeShown) { if (scopeOn) CloseScope(); else OpenScope(); }
            if (!scopeOn) return false; scopeT += dt; scopeRun = input.Steer.magnitude > 0.5f ? scopeRun + dt : 0f; if (!CanScope || scopeRun > 0.12f || input.MainPressed || hearts < scopeHearts || !walk.OnGround) { CloseScope(); return false; }
            float slow = 0.30f; scopeYaw += input.Look.x * slow; scopePitch = Mathf.Clamp(scopePitch - input.Look.y * slow, -55f, 50f); scopeShot -= dt; scopeKick = Mathf.MoveTowards(scopeKick, 0f, dt * 5f);
            if ((input.FirePressed || input.Fire) && scopeShot <= 0f && scopeT > 0.25f) ShootScope(); Spy(dt); FarOnes(dt); return scopeOn;
        }
        Vector3 ScopeEye => walk.Position + Vector3.up * 1.62f; Vector3 ScopeDir => Quaternion.Euler(scopePitch - scopeKick * 1.1f, scopeYaw, 0f) * Vector3.forward;
        /// <summary>After his normal camera: the eye behind the glass. He and Nyx aren't in the picture.</summary>
        void ScopeCamera()
        {
            float sway = Mathf.Sin(Time.time * 1.1f) * 0.05f, bob = Mathf.Sin(Time.time * 1.7f) * 0.04f; cam.transform.SetPositionAndRotation(ScopeEye, Quaternion.LookRotation(ScopeDir) * Quaternion.Euler(bob, sway, 0f)); cam.fieldOfView = Mathf.Lerp(Fov * 0.6f, ScopeFov, Mathf.SmoothStep(0f, 1f, scopeT / 0.18f)); camPos = cam.transform.position; camYaw = scopeYaw; flexRig?.SetVisible(false); nyxRig?.SetVisible(false); armWalk?.Visible(false);
        }

        void ShootScope()
        {
            Bolt b = null; foreach (var q in bolts) if (!q.on) { b = q; break; } if (b == null) return; var gun = GunInfo.Of(Gun.Comet); Vector3 f = cam.transform.forward; scopeShot = ScopeWait; scopeKick = 1f; shake = Mathf.Max(shake, 0.15f); aimDir = f;
            b.on = true; b.dir = f * 190f; b.pos = ScopeEye + f * 1.5f - Vector3.up * 0.10f; b.left = ScopeFar / 190f; b.power = ScopePower; b.fair = 1f; b.gun = gun; b.which = Gun.Comet; b.orange = true; b.look.sharedMaterial = BoltOf(Gun.Comet); b.view.localScale = new Vector3(0.16f, 0.16f, 3.2f); b.view.gameObject.SetActive(true); Turn(b); fx.Play("LanceShot", 0.55f, 0.05f); fx.Play("CometShot", 0.5f, 0.05f);
            for (int i = 0; i < ScopeRounds; i++) if (arms.Spend()) { Toast(gun.name + " is empty"); fx.Play("GunFlip", 0.7f); GunChanged(); CloseScope(); break; }
        }

        // ---------------------------------------------------------------- binoculars

        void Spy(float dt)
        {
            if (spyFlash > 0f) spyFlash -= dt; string best = null; float close = 3.2f; Vector3 at = Vector3.zero; System.Action mark = null; Vector3 eye = ScopeEye, f = ScopeDir;
            void Try(string name, Vector3 p, System.Action m) { Vector3 d = p - eye; float far = d.magnitude; if (far > SpyFar || far < 12f) return; float a = Vector3.Angle(f, d), wide = 3.2f + 60f / far; if (a > wide || a / wide * 3.2f > close) return; if (!Clear(eye, Vector3.MoveTowards(p, eye, 3f))) return; close = a / wide * 3.2f; best = name; at = p; mark = m; }
            if (place == Place.Out)
            {
                foreach (var c in chests) if (!c.open && !c.hidden) { int i = c.i; Try("Chest", c.pos + Vector3.up * 0.6f, (save.spyChests & 1 << i) != 0 ? null : () => save.spyChests |= 1 << i); }
                for (int k = 0; k < posts.Count; k++) if (posts[k].away <= 0f) { int i = k; Try("Alien camp", posts[k].at + Vector3.up * 4f, (save.spyCamps & 1 << i) != 0 ? null : () => save.spyCamps |= 1 << i); }
                foreach (var s in secrets) if (!s.level && s.state < 2) { var q = s; Try("Secret", s.at + Vector3.up, (save.gunSeen & 1 << s.i) != 0 ? null : () => save.gunSeen |= 1 << q.i); }
                foreach (var l in lanterns) { var q = l; Try(l.area.name, new Vector3(l.area.lx, l.area.ly + 2f, l.area.lz), Drawn(l.area.lx, l.area.lz) ? null : () => { }); }
            }
            if (best == null) { spyT = 0f; spyNow = null; return; } spyDist = Vector3.Distance(eye, at); if (spyNow != best) { spyNow = best; spyT = 0f; } if (mark == null) { spyT = SpyTime; return; }
            spyT += dt; if (spyT < SpyTime) return; mark(); Explore(at, 46f); GameState.Save(); spyName = best; spyFlash = 2.2f; spyT = SpyTime; fx.Play("Chime", 0.7f);
        }

        // ---------------------------------------------------------------- the ones far away

        /// <summary>Nests too far away to wake up: a few simple figures that walk about or sleep, only while he looks through the glass. Inside 86 m the real ones wake up (StepBeasts), so everything he can hit is real.</summary>
        void FarOnes(float dt)
        {
            if (place != Place.Out) return; Vector3 eye = ScopeEye, f = ScopeDir; if ((farT -= dt) <= 0f)
            {
                farT = 0.25f; var gone_ = new List<Nest>(); foreach (var k in farOnes) { Vector3 d = k.Key.at - eye; if (k.Key.here || d.magnitude < FarFrom || Vector3.Angle(f, d) > 16f) gone_.Add(k.Key); } foreach (var n in gone_) { foreach (var b in farOnes[n]) DropFar(b); farOnes.Remove(n); }
                int many = 0; foreach (var k in farOnes) many += k.Value.Count; foreach (var n in nests)
                {
                    if (many >= FarMost) break; if (n.here || n.away > 0f || farOnes.ContainsKey(n)) continue; Vector3 d = n.at - eye; float far = d.magnitude; if (far < FarFrom || far > FarTo || Vector3.Angle(f, d) > 12f) continue; var l = new List<Beast>(); farOnes[n] = l;
                    for (int i = 0; i < n.count; i++) { float a = i * 2.4f; Vector3 at = n.at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (i == 0 ? 0f : 3f); at.y = solids.Floor(at.x, at.z, at.y + 2f); if (at.y < 0.2f) at = n.at; if (Sorts[(int)n.kind].way == Way.Air) at.y += 2.4f + i * 0.6f; l.Add(new Beast { kind = n.kind, pos = at, home = at, hp = 1f, yaw = i * 130f, side = i, asleep = n.asleep, view = BeastLook(n.kind) }); many++; }
                }
            }
            foreach (var k in farOnes) foreach (var b in k.Value)
            {
                b.t += dt; b.age += dt; if (!b.asleep) { float a = b.age * 0.35f + b.side * 2f; Vector3 to = b.home + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a * 0.8f)) * 2.6f; to.y = Sorts[(int)b.kind].way == Way.Air ? b.home.y + 0.4f * Mathf.Sin(b.age * 2f) : solids.Floor(to.x, to.z, b.home.y + 1f); b.yaw = Bearing(b.pos, to); b.pos = Vector3.MoveTowards(b.pos, to, 1.2f * dt); } Show(b, dt);
            }
        }

        // ---------------------------------------------------------------- the picture

        void ScopeHud(float w, float h)
        {
            if (scopeRing == null)
            {
                const int n = 256; scopeRing = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float r = new Vector2(x - n / 2f + 0.5f, y - n / 2f + 0.5f).magnitude / (n / 2f); float dark = Mathf.SmoothStep(0f, 1f, (r - 0.955f) / 0.012f), shade = Mathf.Clamp01((r - 0.72f) / 0.24f); px[y * n + x] = new Color(0.02f, 0.03f, 0.06f, Mathf.Max(dark * 0.97f, shade * shade * 0.38f)); } scopeRing.SetPixels(px); scopeRing.Apply(false, true);
            }
            float d = Mathf.Min(w * 0.98f, h * 0.86f); var c = new Vector2(w * 0.5f, h * 0.5f); GUI.color = Color.white; GUI.DrawTexture(new Rect(c.x - d / 2f, c.y - d / 2f, d, d), scopeRing); GUI.color = new Color(0.02f, 0.03f, 0.06f, 0.97f); var t = Texture2D.whiteTexture; GUI.DrawTexture(new Rect(0f, 0f, w, c.y - d / 2f), t); GUI.DrawTexture(new Rect(0f, c.y + d / 2f - 1f, w, h), t); GUI.DrawTexture(new Rect(0f, c.y - d / 2f, c.x - d / 2f, d), t); GUI.DrawTexture(new Rect(c.x + d / 2f, c.y - d / 2f, w, d), t);
            GUI.color = new Color(1f, 0.62f, 0.2f, 0.85f); float g = 9f, l = d * 0.12f; GUI.DrawTexture(new Rect(c.x - g - l, c.y - 0.8f, l, 1.6f), t); GUI.DrawTexture(new Rect(c.x + g, c.y - 0.8f, l, 1.6f), t); GUI.DrawTexture(new Rect(c.x - 0.8f, c.y - g - l, 1.6f, l), t); GUI.DrawTexture(new Rect(c.x - 0.8f, c.y + g, 1.6f, l), t); GUI.color = Color.white; TouchHud.Disc(c.x, c.y, 2.2f, new Color(1f, 0.35f, 0.15f), Color.clear);
            if (spyNow != null) { float k = Mathf.Clamp01(spyT / SpyTime); string s = spyNow + "  " + Mathf.RoundToInt(spyDist) + " m"; Label(new Rect(0f, c.y + d * 0.20f, w, 26f), s, mid, Color.white); if (k < 1f) { GUI.color = new Color(1f, 1f, 1f, 0.25f); GUI.DrawTexture(new Rect(c.x - 40f, c.y + d * 0.20f + 26f, 80f, 4f), t); GUI.color = Gold; GUI.DrawTexture(new Rect(c.x - 40f, c.y + d * 0.20f + 26f, 80f * k, 4f), t); GUI.color = Color.white; } }
            if (spyFlash > 0f) Label(new Rect(0f, c.y - d * 0.30f, w, 28f), spyName + " is on your map", mid, new Color(1f, 0.9f, 0.5f), Mathf.Clamp01(spyFlash * 2f));
        }
    }
}
