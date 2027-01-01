using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The middle of level 4 (claude/level-4-plan.md): on foot, without Nyx and without Heru, who shines in from outside. Three puzzles with light: the mirror and the sleeping flowers, the sneezing mushroom, the moon door.
    /// A shot at a mirror turns it one step. Nobody can lose any of them. Where they stand: WoodsMap.cs (1, 2, 3 in its line Foot).
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- change these

        /// <summary>The sneeze: seconds of tickling before it, how near the ring he must stand (30 = a metre), how hard it throws (up, along) and for how long it pushes.</summary>
        const float AhLong = 3.7f, RingNear = 44f, SneezeUp = 1420f, SneezeOn = 236f, SneezePush = 1.15f;
        /// <summary>The moon door: seconds of light it needs, seconds between two shadow moths, seconds until a moth that sits in the light turns a mirror away.</summary>
        const float DoorNeeds = 6f, MothTurns = 5f; static float EaterEvery => Difficulty.Of(4.2f, 3.0f, 2.3f);

        // ----------------------------------------------------------------

        bool Inner => woodsOn && heru_ == Heru_.None;
        class WMirror { public Vector2 at; public Transform view; public int step, right; public float turn; public Vector2[] to; public Mark mark; }
        class Eater { public Transform v; public CharacterRig rig; public int seg; public float u, t, out_ = -1f; public Vector3 pos; public Mark mark; public bool on; }
        readonly List<WMirror> mirrors = new List<WMirror>(); readonly Renderer[] wRays = new Renderer[6]; readonly Eater[] eaters = new Eater[4]; Transform[] sleepers, wakers; readonly bool[] awake = new bool[3]; Transform shroomView, gateA, gateB, ringView; CharacterRig shroomRig; Renderer[] shineIn; Renderer moonFace; float ahT = -1f, sneezeT = 9f, doorLight, eatT, gateOpenT = -1f; static Texture2D rayPic; int sneezes;
        WoodsMap.Puzzle P_(int k) => wm.puzzles[k];

        void BuildPuzzles(WoodsMap m)
        {
            Renderer Ray_() { var r = fx.Glow(woodsRoot, Color.black, 1f); if (rayPic == null) { rayPic = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 32; i++) { float a = 1f - Mathf.Abs(i - 15.5f) / 15.5f; a = Mathf.Min(1f, a * a * 1.6f); rayPic.SetPixel(0, i, new Color(1f, 1f, 1f, a)); } rayPic.Apply(); } r.sharedMaterial.mainTexture = rayPic; if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", rayPic); r.gameObject.SetActive(false); return r; }
            for (int i = 0; i < wRays.Length; i++) wRays[i] = Ray_(); mirrors.Clear(); Vector2 V(WoodsMap.Puzzle p, float x, float h) => new Vector2(p.x + x * 30f, p.h + h * 30f);
            WMirror M(Vector2 at, int right, params Vector2[] to) { var q = new WMirror { at = at, right = right, to = to, view = new GameObject("Mirror").transform }; q.view.SetParent(woodsRoot, false); q.view.position = SW(at.x, at.y, -0.4f); if (glassMesh == null) glassMesh = GlassMesh(); var gl = Piece("Glass", glassMesh, woodsMat); gl.SetParent(q.view, false); InkNew(q.view); mirrors.Add(q); return q; }
            shineIn = new Renderer[3]; for (int k = 0; k < 3; k++) { var p = m.puzzles[k]; shineIn[k] = fx.Glow(woodsRoot, new Color(1f, 0.93f, 0.68f) * 0.55f, 9f); shineIn[k].transform.SetPositionAndRotation(SW(p.src.x, p.src.y, -2.5f), Quaternion.Euler(0f, 270f, 0f)); }
            void Stand(Vector2 at, float floor) { var w = new Stone_((int)at.x); float d = (at.y - floor) / 30f; Tube(w, new Vector3(0f, -d, 0f), new Vector3(0f, -0.95f, 0f), 0.16f, 0.1f, 16, 28, 6); Tube(w, new Vector3(0f, -d, 0f), new Vector3(0f, -d + 0.14f, 0f), 0.5f, 0.42f, 46, 58, 8); WoodsPiece("Stand", w, SW(at.x, at.y, -0.4f)); }
            // 1. The mirror and three sleeping flowers on long stems.
            { var p = m.puzzles[0]; sleepers = new Transform[3]; wakers = new Transform[3]; var to = new Vector2[4]; to[0] = V(p, 16f, 0.2f); for (int i = 0; i < 3; i++) { var s = p.steps[i]; float stand = -s.y, mid = s.x + s.w * 0.5f; var w = new Stone_(200 + i); Vector3 a = new Vector3(-0.3f, 0f, 0f); float high = (stand - p.h) / 30f - 1.5f; for (int j = 0; j < 6; j++) { float u = (j + 1) / 6f; var b = new Vector3(-0.3f + 0.25f * Mathf.Sin(u * 5f + i), high * u, 0.35f * Mathf.Sin(u * 4f + i * 2f) * (1f - u)); Tube(w, a, b, 0.17f, 0.15f, 37, 36, 6); a = b; } WoodsPiece("Stem", w, SW(mid, p.h)); Vector3 at = SW(mid, stand - 45f, -0.1f); sleepers[i] = InW("SleepFlower", at, 270f, 1.25f, woodsMat); wakers[i] = InW("WakeFlower", at, 270f, 1.25f, woodsMat); to[i + 1] = new Vector2(mid, stand - 20f); } M(V(p, 9f, 1.6f), -1, to); Stand(V(p, 9f, 1.6f), p.h); }
            // 2. The mushroom that sneezes.
            { var p = m.puzzles[1]; shroomView = new GameObject("Sneezing mushroom").transform; shroomView.SetParent(woodsRoot, false); shroomView.SetPositionAndRotation(SW(p.x + 300f, p.h, -2.0f), Quaternion.Euler(0f, 25f, 0f)); shroomView.localScale = Vector3.one * 1.35f; shroomRig = WoodBody(shroomView, 25, woodsMat); InkNew(shroomView); M(V(p, 4.5f, 1.6f), -1, V(p, 11.6f, 2.0f)); Stand(V(p, 4.5f, 1.6f), p.h); var g = fx.Glow(woodsRoot, Gold * 0.9f, 3.2f); g.sharedMaterial.mainTexture = RingPicture(); if (g.sharedMaterial.HasProperty("_BaseMap")) g.sharedMaterial.SetTexture("_BaseMap", RingPicture()); ringView = g.transform; var w = new Stone_(210); const int N = 14; for (int i = 0; i < N; i++) { Vector3 C(int k) { float a = k * 2f * Mathf.PI / N; return new Vector3(Mathf.Cos(a) * 1.3f, 0.04f, Mathf.Sin(a) * 1.9f * (1f + 0.1f * Mathf.Sin(a * 4f))); } Out_Tri(w, new Vector3(0f, 0.04f, 0f), C(i), C(i + 1), Vector3.down * 5f, 16); } WoodsPiece("Mud", w, SW(p.x + 18.2f * 30f, p.h)); }
            // 3. Three mirrors in a row, and the moon door behind the way.
            {
                var p = m.puzzles[2]; Vector2 a = V(p, 8f, 1.6f), b = V(p, 17f, 6.6f), c = V(p, 25f, 1.6f), moon = V(p, 34f, 4.55f); M(a, 2, V(p, 14f, 0.1f), V(p, 20f, 2.4f), b, V(p, 9f, 9f)); M(b, 1, V(p, 17f, 0.1f), c, V(p, 30f, 8.5f), V(p, 10f, 8f)); M(c, 3, V(p, 30f, 0.1f), V(p, 24f, 9f), V(p, 31f, 9f), moon); Stand(a, p.h); Stand(c, p.h); { var w = new Stone_(220); Tube(w, new Vector3(-0.5f, 7f, 0f), new Vector3(-0.45f, 0.9f, 0f), 0.1f, 0.1f, 16, 28, 5); WoodsPiece("Vine", w, SW(b.x, b.y)); }
                var g = new GameObject("Moon door").transform; g.SetParent(woodsRoot, false); g.SetPositionAndRotation(SW(p.x + 34f * 30f, p.h, -3.4f), Quaternion.Euler(0f, 270f, 0f)); InW("MoonGate", g.position, 270f, 1f, woodsMat).SetParent(g, true); gateA = InW("MoonGateLeaf", g.TransformPoint(new Vector3(-1.3f, 0f, 0f)), 270f, 1f, woodsMat); gateB = InW("MoonGateLeaf", g.TransformPoint(new Vector3(1.3f, 0f, 0f)), 90f, 1f, woodsMat); gateA.SetParent(g, true); gateB.SetParent(g, true); gateA0 = gateA.localRotation; gateB0 = gateB.localRotation; var w2 = new Stone_(221); for (int i = 0; i < 9; i++) foreach (float s in new[] { -1f, 1f }) Blob(w2, new Vector3(-0.5f - w2.R(), 0.6f + i * 0.8f, s * (3.3f + 0.8f * w2.R() + 0.1f * i)), new Vector3(1.1f, 0.8f, 1.3f), wLeaf); for (int i = 0; i < 7; i++) Blob(w2, new Vector3(-0.6f, 6.3f + w2.R(), -3.3f + 1.1f * i), new Vector3(1.1f, 0.9f, 1.3f), wLeaf); WoodsPiece("Leaf wall", w2, g.position); moonFace = fx.Glow(woodsRoot, Color.black, 4.2f); moonFace.transform.SetPositionAndRotation(SW(moon.x, moon.y, -2.9f), Quaternion.Euler(0f, 270f, 0f)); InkNew(g);
                for (int i = 0; i < eaters.Length; i++) { var e = eaters[i] = new Eater { v = new GameObject("Shadow moth").transform }; e.v.SetParent(woodsRoot, false); e.v.localScale = Vector3.one * 0.55f; e.rig = WoodBody(e.v, 20, woodsMat); InkNew(e.v); e.v.gameObject.SetActive(false); }
            }
        }
        Mesh glassMesh;
        /// <summary>A round mirror in a gold ring. It looks along +Z and a little toward the camera, so that it never shows only its edge.</summary>
        static Mesh GlassMesh() { var w = new Stone_(230); const int N = 18; Quaternion q = Quaternion.Euler(0f, 42f, 0f); Vector3 C(int i, float r, float z) { float a = i * 2f * Mathf.PI / N; return q * new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z); } for (int i = 0; i < N; i++) { Out_Tri(w, q * new Vector3(0f, 0f, 0.06f), C(i, 0.78f, 0.06f), C(i + 1, 0.78f, 0.06f), q * Vector3.back * 5f, i % 6 < 3 ? 4 : 43); Out_Tri(w, q * new Vector3(0f, 0f, -0.1f), C(i, 0.9f, -0.06f), C(i + 1, 0.9f, -0.06f), q * Vector3.forward * 5f, 33); Tube(w, C(i, 0.86f, 0f), C(i + 1, 0.86f, 0f), 0.11f, 0.11f, 12, 31, 6); } return w.Bake("Glass"); }
        Quaternion gateA0, gateB0;
        void ResetPuzzles(int from)
        {
            int done = from >= wm.footFrom ? from - wm.footFrom - 1 : -1; for (int i = 0; i < 3; i++) { awake[i] = false; if (done >= 1) OpenFlower(i, true); else { sleepers[i].gameObject.SetActive(true); wakers[i].gameObject.SetActive(false); } } ahT = -1f; sneezeT = 9f; doorLight = 0f; eatT = 0f; gateOpenT = done >= 3 ? 9f : -1f; sneezes = 0; OpenGate(done >= 3 ? 1f : 0f); foreach (var e in eaters) { e.on = false; e.v.gameObject.SetActive(false); } int[] start = { 0, 0, 0, 2, 0 }; for (int i = 0; i < mirrors.Count; i++) { var m = mirrors[i]; int k = i; m.step = start[i]; m.turn = Face(m); AddWoodMark(m.mark = new Mark { pos = m.view.position + Vector3.right * 0.4f, r = 1.15f, inside = true, live = () => woodsOn && Inner && !MirrorDone(k), hit = (p, d) => TurnMirror(k) }); } foreach (var e in eaters) { var q = e; AddWoodMark(e.mark = new Mark { r = 0.95f, inside = true, foe = true, live = () => woodsOn && q.on && q.out_ < 0f, hit = (p, d) => EaterOff(q) }); } shroomRig?.Play("Sleep", 0f);
        }
        bool MirrorDone(int k) => k == 0 ? awake[0] && awake[1] && awake[2] : k == 1 ? ahT >= 0f || sneezeT < 2.2f : gateOpenT >= 0f;
        void TurnMirror(int k) { var m = mirrors[k]; m.step = (m.step + 1) % m.to.Length; fx.Play("Ting", 0.9f, 0.05f); fx.Play("Chime", 0.35f, 0.1f); fx.Burst(m.view.position + Vector3.right * 0.6f, Gold, 14, 3f, 0.3f, 0.6f); if (k == 1) { ahT = 0f; shroomRig?.Restart("Tickle", 0.2f); fx.Play("Boing", 0.3f); } }
        /// <summary>A mirror stands half way between where the light comes from and where it goes.</summary>
        float Face(WMirror m) { int i = mirrors.IndexOf(m); Vector2 a = (From(i) - m.at).normalized, b = (m.to[m.step] - m.at).normalized, h = a + b; if (h.sqrMagnitude < 0.01f) h = Vector2.up; return Mathf.Atan2(h.y, h.x) * Mathf.Rad2Deg; }
        Vector2 From(int i) => i == 0 ? P_(0).src : i == 1 ? P_(1).src : i == 2 ? P_(2).src : mirrors[i - 1].at;
        void OpenFlower(int i, bool quiet = false) { if (awake[i]) return; awake[i] = true; sleepers[i].gameObject.SetActive(false); wakers[i].gameObject.SetActive(true); wm.map.oneWays.Add(P_(0).steps[i]); if (quiet) return; fx.Play("Bloom", 1f); fx.Burst(wakers[i].position + Vector3.up, new Color(1f, 0.7f, 0.9f), 30, 4f, 0.35f, 1f); flowerPop[i] = 0f; if (awake[0] && awake[1] && awake[2]) { fx.Play("Star", 0.9f); tip = "Climb the flowers!"; tipT = 4f; } }
        readonly float[] flowerPop = { 9f, 9f, 9f };
        void OpenGate(float k) { k = Mathf.SmoothStep(0f, 1f, k); gateA.localRotation = Quaternion.Euler(0f, 105f * k, 0f) * gateA0; gateB.localRotation = Quaternion.Euler(0f, -105f * k, 0f) * gateB0; }

        // ---------------------------------------------------------------- the loop

        void SetRay(int i, Vector2 a, Vector2 b, float k, float da = -0.5f, float db = -0.5f)
        {
            var r = wRays[i]; bool on = k > 0.01f; if (r.gameObject.activeSelf != on) r.gameObject.SetActive(on); if (!on) return; Vector3 p = SW(a.x, a.y, da), q = SW(b.x, b.y, db), d = q - p; Vector3 see = (cam.transform.position - (p + q) * 0.5f).normalized; Vector3 n = Vector3.Cross(d.normalized, Vector3.Cross(see, d.normalized)).normalized; r.transform.SetPositionAndRotation((p + q) * 0.5f, Quaternion.LookRotation(-n, Vector3.Cross(-n, d.normalized))); r.transform.localScale = new Vector3(d.magnitude, 0.75f + 0.08f * Mathf.Sin(woodsT * 3f + i), 1f); LevelFx.SetGlow(r, new Color(1f, 0.92f, 0.62f) * (0.62f * k));
        }
        void StepPuzzles(float dt)
        {
            if (!Inner) { foreach (var r in wRays) if (r.gameObject.activeSelf) r.gameObject.SetActive(false); return; } for (int i = 0; i < mirrors.Count; i++) { var m = mirrors[i]; m.turn = Mathf.MoveTowardsAngle(m.turn, Face(m), 400f * dt); m.view.rotation = Quaternion.Euler(-m.turn, 0f, 0f); }
            for (int i = 0; i < 3; i++) if (flowerPop[i] < 1f) { flowerPop[i] += dt * 1.6f; float u = Mathf.Min(1f, flowerPop[i]); wakers[i].localScale = Vector3.one * (wakeSize * (1f + 0.25f * Mathf.Sin(u * Mathf.PI * 3f) * (1f - u))); } else if (wakeSize <= 0f) wakeSize = wakers[i].localScale.x;
            // 1
            var p1 = P_(0); bool near = SX > p1.x - 400f && SX < p1.x + 1500f; { var m = mirrors[0]; bool still_ = Mathf.Abs(Mathf.DeltaAngle(m.turn, Face(m))) < 2f; SetRay(0, p1.src, m.at, near ? 1f : 0f, -2.5f); SetRay(1, m.at, m.to[m.step], near && still_ ? 1f : 0f); if (near && still_ && m.step > 0) OpenFlower(m.step - 1); if (near && SX > p1.x && SX < p1.x + 500f && TellOnce(20)) { tip = "Shoot the mirror: it turns"; tipT = 5f; } }
            // 2
            var p2 = P_(1); near = SX > p2.x - 400f && SX < p2.x + 1100f; float ring = p2.x + WoodsMap.RingAt * 30f; if (sneezeT < 9f) sneezeT += dt; if (ahT >= 0f)
            {
                float was = ahT; ahT += dt; if (was < 1.55f && ahT >= 1.55f) { shroomRig?.Restart("Ahh", 0.15f); } if (was < 0.5f && ahT >= 0.5f) { Say("Mushroom", "Ah... ahh..."); } if (ahT >= AhLong) { ahT = -1f; sneezeT = 0f; shroomRig?.Restart("Sneeze", 0.05f); }
            }
            if (sneezeT < 9f && sneezeT >= 9f / 24f && sneezeT - dt < 9f / 24f) Sneeze(p2, ring); if (sneezeT > 34f / 24f && sneezeT < 9f) { sneezeT = 9f; mirrors[1].step = 0; shroomRig?.Play("Sleep", 0.4f); } if (sneezePush > 0f) { sneezePush -= dt; sf.VX = SneezeOn; if (sf.OnGround && sneezePush < SneezePush - 0.3f) sneezePush = 0f; }
            SetRay(near ? 2 : 5, p2.src, mirrors[1].at, near ? 1f : 0f, -2.5f); SetRay(near ? 3 : 5, mirrors[1].at, mirrors[1].to[0], near && ahT >= 0f ? 1f : 0f, -0.5f, -1.6f); ringView.gameObject.SetActive(near); ringView.SetPositionAndRotation(SW(ring, p2.h + 3f, 0f), Quaternion.Euler(90f, 0f, 0f)); ringView.localScale = Vector3.one * (ahT >= 0f ? 3.1f + 0.4f * Mathf.Sin(woodsT * 9f) : 2.6f); if (near && SX > p2.x && TellOnce(21)) { tip = "Light tickles him. Then stand in the ring!"; tipT = 6f; }
            // 3
            var p3 = P_(2); near = SX > p3.x - 500f && SX < p3.x + 1700f; if (near || SX > p3.x) StepMoonDoor(p3, dt, near);
        }
        float wakeSize, sneezePush;
        void Sneeze(WoodsMap.Puzzle p, float ring)
        {
            sneezes++; fx.Play("Whoosh", 1f); fx.Play("Boom", 0.8f); fx.Sing("Pop", 1f, 0.45f); shake = 0.7f; Vector3 nose = SW(p.x + 360f, p.h + 50f, -1.2f); for (int i = 0; i < 30; i++) fx.Mote(nose + Random.insideUnitSphere * 0.6f, new Vector3(Random.Range(-1f, 3f), Random.Range(-1f, 4f), Random.Range(8f, 18f)), new Color(0.85f, 1f, 0.8f), Random.Range(0.3f, 0.7f), 0.9f);
            float d = SX - ring; if (!sf.OnGround && SH > p.h + 60f || SX < p.x + 330f || SX > p.x + 24f * 30f) return; if (Mathf.Abs(d) < RingNear) { sf.VY = -SneezeUp; sf.OnGround = false; sf.Hold = false; sneezePush = SneezePush; fx.Play("Star", 0.8f); flexRig?.Restart("DoubleJump", 0.05f); if (TellOnce(22)) Say("Flex", "WHOOAAA!"); } else { sf.VY = -420f; sf.VX = 300f; sf.OnGround = false; mudT = 0f; }
        }
        void ToDoor() { sf.X = P_(2).x + 29f * 30f; sf.Y = -P_(2).h; }
        void TryClimb(int i) { var s = P_(0).steps[i]; sf.X = s.x + s.w * 0.5f; sf.Y = s.y - 30f; sf.VX = sf.VY = 0f; }
        void ToRing() { sf.X = P_(1).x + WoodsMap.RingAt * 30f; sf.Y = -P_(1).h; sf.VX = 0f; }
        float mudT = 9f;
        void StepMud(float dt) { if (mudT > 5f) return; mudT += dt; var p = P_(1); float mud = p.x + 18.2f * 30f; if (mudT < 1.4f && !sf.OnGround) sf.VX = Mathf.Clamp((mud - SX) * 3f, -300f, 300f); if (sf.OnGround && mudT > 0.25f) { mudT = 9f; sf.VX = 0f; fx.Play("Surf", 0.9f); fx.Sing("Pop", 1f, 0.5f); shake = 0.3f; fx.Burst(SW(SX, SH + 10f, 0.4f), new Color(0.42f, 0.27f, 0.2f), 40, 5.5f, 0.42f, 1f); Toast("Mud. Stand in the ring next time"); } }

        // ---------------------------------------------------------------- the moon door

        void StepMoonDoor(WoodsMap.Puzzle p, float dt, bool near)
        {
            // How far the light gets: 0 the first mirror, 1 the second, 2 the third, 3 the door.
            int far = 0; for (int i = 0; i < 3; i++) { var m = mirrors[2 + i]; bool still_ = Mathf.Abs(Mathf.DeltaAngle(m.turn, Face(m))) < 2f; if (m.step == m.right && still_) far++; else break; } Vector2[] pts = { p.src, mirrors[2].at, mirrors[3].at, mirrors[4].at }; bool open = gateOpenT >= 0f; int cut = 9; foreach (var e in eaters) if (e.on && e.out_ < 0f && e.t > 0.6f) cut = Mathf.Min(cut, e.seg); SetRay(0, pts[0], pts[1], near ? cut <= 0 ? 0.35f : 1f : 0f, -2.5f); for (int i = 1; i < 4; i++) { var m = mirrors[1 + i]; bool lit = near && i - 1 <= far && cut >= i; SetRay(i, pts[i], m.to[m.step], lit ? cut == i ? 0.35f : 1f : 0f, -0.5f, i == 3 && m.step == m.right ? -3f : -0.5f); }
            if (open) { gateOpenT += dt; OpenGate(Mathf.Clamp01((gateOpenT - 0.5f) / 2f)); LevelFx.SetGlow(moonFace, new Color(1f, 0.95f, 0.75f) * Mathf.Lerp(1.1f, 0.5f, gateOpenT)); if (gateOpenT > 2.3f && SX > p.x + 33f * 30f && sf.OnGround && inBlack == null) IntoTheHall(); return; }
            bool whole = far == 3 && cut == 9; if (whole) { doorLight += dt; if (Mathf.Repeat(doorLight, 0.5f) < dt) fx.Play("Ting", 0.3f + 0.1f * doorLight, 0.02f); } LevelFx.SetGlow(moonFace, new Color(1f, 0.93f, 0.7f) * (0.15f + 0.95f * doorLight / DoorNeeds)); if (doorLight >= DoorNeeds) { gateOpenT = 0f; fx.Play("LevelClear", 0.7f); fx.Play("Roll", 0.8f); shake = 0.6f; fx.Burst(moonFace.transform.position, Gold, 60, 6f, 0.45f, 1.2f); foreach (var e in eaters) if (e.on) EaterOff(e); tip = "Through the door!"; tipT = 4f; return; }
            if (near && SX > p.x && TellOnce(23)) { tip = "Bring the light to the moon on the door"; tipT = 6f; }
            // Shadow moths: they sit in the light and eat it. One that sits too long turns a mirror away.
            if (far >= 1 && near) { eatT += dt; if (eatT > EaterEvery) { eatT = 0f; foreach (var e in eaters) if (!e.on) { e.on = true; e.out_ = -1f; e.t = 0f; e.seg = Random.Range(1, far + 1); e.u = Random.Range(0.3f, 0.7f); e.pos = SW(p.x + Random.Range(5f, 30f) * 30f, p.h + 330f, 0.5f); e.v.gameObject.SetActive(true); e.rig?.Play("Fly", 0f); if (TellOnce(24)) { tip = "They eat the light! Shoot them"; tipT = 5f; } break; } } }
            foreach (var e in eaters)
            {
                if (!e.on) continue; if (e.out_ >= 0f) { e.out_ += dt; e.pos += new Vector3(0f, 3f, 1f) * dt; e.v.position = e.pos; if (e.out_ > 0.8f) { e.on = false; e.v.gameObject.SetActive(false); } continue; } var m = mirrors[1 + e.seg]; Vector2 g = Vector2.Lerp(pts[e.seg], m.to[m.step], e.u); Vector3 goal = SW(g.x, g.y, 0.1f) + new Vector3(0f, 0.15f * Mathf.Sin(woodsT * 3f + e.u * 9f), 0f); float d = (goal - e.pos).magnitude; e.pos = Vector3.MoveTowards(e.pos, goal, 6.5f * dt); if (d < 0.3f) { e.t += dt; e.rig?.Play("Cling", 0.2f); if (Mathf.Repeat(e.t, 0.3f) < dt) fx.Mote(e.pos, Vector3.up, Gold, 0.25f, 0.5f); } else e.rig?.Play("Fly", 0.2f); e.v.SetPositionAndRotation(e.pos, Quaternion.Euler(0f, 60f, 0f)); e.mark.pos = e.pos; if (e.t > MothTurns) { e.t = 0.6f; if (m.step == m.right) { m.step = (m.step + 1) % m.to.Length; fx.Play("Hiss", 0.7f); } }
            }
        }
        void EaterOff(Eater e) { if (e.out_ >= 0f) return; e.out_ = 0f; e.rig?.Restart("Burn", 0.04f); fx.Play("Spark", 0.7f, 0.1f); fx.Burst(e.pos, Gold, 16, 4f, 0.35f, 0.7f); Fill(Charge_Soul, null, e.pos); }

        // ---------------------------------------------------------------- the way is too small for Heru

        void FilmTooSmall()
        {
            float x0 = SX / 30f, h0 = wm.Floor(SX) / 30f, wall = wm.end / 30f - 7f; ClearFoes(); int say = 0; WoodsFilm(9.2f, (t, dt) =>
            {
                WoodsLight(); woodsT += dt; void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } float stop = wall - 4.6f, u = S(0f, 1.4f, t); Vector3 her = ST(0f, h0, Mathf.Lerp(x0, stop, u)); bool off = t > 1.9f; HeruAt(her, 0f, t < 1.3f ? "Gallop" : t > 5.4f ? "LookBack" : "Idle", 0.2f, 1.2f); if (!off) { heruSeat ??= heruRig?.Bone("seat"); seatLean = 4f; safeT = 0f; SeatFlex(); walk.Position = flexView.position; }
                else { float w = Mathf.Clamp01((t - 2.0f) / 0.4f), go = Mathf.Clamp01((t - 6.3f) / 2.4f); Vector3 a = her + new Vector3(0.9f, 0.9f * (1f - w), 0.6f), b = ST(0f, h0, wall + 2.5f); FlexAt(Vector3.Lerp(a, b, go), t < 5.8f && t > 4.2f ? 180f : 0f, go > 0f ? "Walk" : "Idle", 1.3f); }
                NyxAbove(ST(-0.5f, h0 + 10f + 1.5f * S(3f, 6f, t), stop - 0.5f), 0f); Line(0, 2.3f, "Nyx", "Flex? I can't see you any... Flex?"); Line(1, 5.0f, "Flex", "Wait here, boy. I won't be long."); Shot(ST(18f, h0 + 3.4f, stop + 1.2f), ST(0f, h0 + 3.2f, stop + 1.6f), 44f);
            }, () => { glance = 0f; film = null; int f = wm.footFrom; EnterWoods(f); black = 1f; });
        }
        void IntoTheHall() { Through(StepOutOfWoods); }
    }
}
