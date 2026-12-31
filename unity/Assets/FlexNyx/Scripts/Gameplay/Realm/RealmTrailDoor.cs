using System.Collections.Generic;
using FlexNyx.Gameplay.OnFoot;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// Inside the Hollow Tree (fix list of Dec 27): the old round door that falls when the light hits it, the wall with clear cracks, the steps in the dark run that
    /// get chewed, the termites that run at him out of the dark, the ropes he catches by himself, and the camera that shows the next hold.
    /// </summary>
    public partial class RealmLevel
    {
        // ---------------------------------------------------------------- the camera: the next hold, and a quick look at something

        float peekT; Vector2 peekAt;
        bool NearRopes => SX > 7740f && SX < 8740f; Anchor SoonRope { get { Anchor best = null; float near = 330f; foreach (var a in sm.map.anchors) { if (sf.SwingOn != null && sf.SwingOn.a == a) continue; float dx = a.x - SX, dh = -a.y - SH; if (dx < -40f || dh < 20f || dh > 400f || dx > near) continue; near = dx; best = a; } return best; } }
        /// <summary>The rope, ledge or step he goes to next: the lowest one that is well above him, near him. For the ropes: the next one ahead.</summary>
        bool NextHold(out Vector2 at)
        {
            at = default; if (NearRopes || sf.SwingOn != null) { var r = SoonRope; if (r != null) { at = new Vector2(r.x, -r.y - 130f); return true; } if (sf.SwingOn != null) { at = new Vector2(SX + 210f, SH); return true; } return false; }
            if (SX < 13110f || SX > 13960f || SH > TrailSideMap.TopH - 10f) return false; float best = 1e9f; Vector2 got = default; void Try(float x, float h, float extra = 0f) { float dh = h - SH; if (dh < 45f || dh > 335f || x < 13100f || x > 13970f) return; float m = dh + Mathf.Abs(x - SX) * 0.35f + extra; if (m < best) { best = m; got = new Vector2(x, h); } }
            foreach (var s in sm.shelves) if (s.on) Try(s.x + s.w * 0.5f, s.h); foreach (var c in sm.chews) if (c.back <= 0f) Try(c.s.x + c.s.w * 0.5f, c.home); foreach (var b in sm.blocks) if (b.look != TrailSideMap.Look.Roof && b.s.w < 400f) Try(b.s.x + b.s.w * 0.5f, -b.s.y, 30f); foreach (var a in sm.map.anchors) Try(a.x, -a.y - 150f); if (best > 1e8f) return false; at = got; return true;
        }

        // ---------------------------------------------------------------- the woodpecker is well in the picture

        bool PeckLook => peckT >= 0f && peckT < 7f && Mathf.Abs(SX - TrailSideMap.PeckX) < 330f; bool PeckSeen { get { Vector3 v = cam.WorldToViewportPoint(SW(TrailSideMap.PeckX, 315f)); return v.z > 0f && v.x > 0.04f && v.x < 0.96f && v.y > 0.04f && v.y < 0.97f; } }
        void StepPeek(float dt) { }

        // ---------------------------------------------------------------- the round door

        const float DoorR = 4.15f, DoorTurn = 48f; float roundT = -1f; Transform[] planks; readonly List<Transform> rim = new List<Transform>(); class Clinger_ { public Transform view; public Renderer eye; public Vector2 on; public float roll, late; } readonly List<Clinger_> clingers = new List<Clinger_>(); static readonly Quaternion DoorYaw = Quaternion.Euler(0f, 180f - DoorTurn, 0f);
        static Vector3 DoorAt(float u, float y, float front) => SW(TrailSideMap.DoorX + 30f, 0f) + DoorYaw * new Vector3(-u, y, front);
        void StartDoor() { roundT = 0f; peekT = 3.0f; peekAt = new Vector2(TrailSideMap.DoorX + 10f, 118f); fx.Play("Star", 1f); }
        /// <summary>From a later lantern on: the acorn is on its plate, the light is on, the door lies in pieces.</summary>
        void DoorAlreadyOpen() { roundT = 99f; acornIn = true; sm.acornX = TrailSideMap.PlateX; sm.acornH = -30f + TrailSideMap.AcornR; beamBent = 2f; var z = PuzzleLight; z.open = true; z.t = 9f; z.bright = 1f; sm.map.solids.Remove(sm.door); }
        void StepSideDoor(float dt)
        {
            if (roundT < 0f || roundT > 50f) return; float was = roundT; roundT += dt; bool At(float t) => was < t && roundT >= t; if (At(0.35f)) { fx.Play("Ghost", 0.6f); fx.Play("Pop", 0.5f, 0.3f); shake = 0.25f; } if (At(0.9f) || At(1.15f)) { fx.Play("Crack", 1f, 0.2f); shake = 0.45f; for (int i = 0; i < 6; i++) fx.Burst(DoorAt(Random.Range(-3f, 3f), Random.Range(1f, 7f), 0.5f), SapGold, 6, 2.5f, 0.25f, 0.6f); }
            if (At(1.4f)) { sm.map.solids.Remove(sm.door); fx.Play("Shatter", 0.8f); } if (At(1.95f)) { fx.Play("Boom", 0.8f); shake = 0.7f; for (int i = 0; i < 9; i++) Smoke(SW(TrailSideMap.DoorX + Random.Range(-60f, 190f), 12f, Random.Range(-1f, 1.4f)), Vector3.up, 2.2f, 1.2f); } if (roundT > 1.7f) beamBent = Mathf.Min(2f, beamBent + dt * 1.6f); if (At(2.4f)) Big("The door is free!");
        }

        void BuildSideDoor()
        {
            var root = new GameObject("The round door").transform; root.SetParent(sideRoot, false); sideDoorView = root.gameObject; var r = new System.Random(12); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); const int N = 7; planks = new Transform[N]; float w = 2f * DoorR / N; Vector3 See = DoorYaw * Vector3.forward;
            // Seven upright planks cut to a circle, with rings and a leaf spiral carved into them. Each is its own piece, so it can fall.
            float Half(float u) => Mathf.Sqrt(Mathf.Max(0.02f, DoorR * DoorR - u * u)); Vector3 P(float u, float y, float f, float mid) => DoorYaw * new Vector3(-(u - mid), y, f); var soups = new Wood_[N]; for (int k = 0; k < N; k++)
            {
                var q = soups[k] = new Wood_(k + 300); float u0 = -DoorR + k * w + 0.04f, u1 = u0 + w - 0.08f, mid = (u0 + u1) * 0.5f; int tone = k % 3; for (int i = 0; i < 3; i++) { float a = Mathf.Lerp(u0, u1, i / 3f), b = Mathf.Lerp(u0, u1, (i + 1) / 3f), ha = Half(a), hb = Half(b); for (int j = 0; j < 6; j++) { float v0 = -1f + j / 3f, v1 = -1f + (j + 1) / 3f; q.Quad(P(a, DoorR + ha * v0, 0.24f, mid), P(b, DoorR + hb * v0, 0.24f, mid), P(b, DoorR + hb * v1, 0.24f, mid), P(a, DoorR + ha * v1, 0.24f, mid), See, () => tone == 0 ? cRing : tone == 1 ? cIn : q.R() < 0.5f ? cIn2 : cRing, 1.7f); q.Quad(P(a, DoorR + ha * v0, -0.24f, mid), P(b, DoorR + hb * v0, -0.24f, mid), P(b, DoorR + hb * v1, -0.24f, mid), P(a, DoorR + ha * v1, -0.24f, mid), -See, () => cIn2, 1.2f); } q.Quad(P(a, DoorR + ha, 0.24f, mid), P(b, DoorR + hb, 0.24f, mid), P(b, DoorR + hb, -0.24f, mid), P(a, DoorR + ha, -0.24f, mid), Vector3.up, () => cLight, 2f); }
                foreach (float u in new[] { u0, u1 }) q.Quad(P(u, DoorR - Half(u), 0.24f, mid), P(u, DoorR + Half(u), 0.24f, mid), P(u, DoorR + Half(u), -0.24f, mid), P(u, DoorR - Half(u), -0.24f, mid), DoorYaw * new Vector3(u == u0 ? 1f : -1f, 0f, 0f), () => cBark, 0.8f);
            }
            void Carve(float u, float y, float turn, float len, float wide, int col, float shade) { int k = Mathf.Clamp((int)((u + DoorR) / w), 0, N - 1); float mid = -DoorR + (k + 0.5f) * w; Vector2 d = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * len * 0.5f, n = new Vector2(-d.y, d.x).normalized * wide * 0.5f, c = new Vector2(u, y - DoorR); Vector3 C(Vector2 v) => P(v.x, DoorR + v.y, 0.30f, mid); soups[k].Quad(C(c - d - n), C(c + d - n), C(c + d + n), C(c - d + n), See, () => col, shade); }
            foreach (float ring in new[] { 3.55f, 2.5f }) { int n = Mathf.RoundToInt(ring * 10f); for (int i = 0; i < n; i++) { float a = i * 6.2832f / n; Carve(ring * Mathf.Cos(a), DoorR + ring * Mathf.Sin(a), a + 1.5708f, 6.2832f * ring / n * 0.82f, 0.17f, cLight, 2.3f); } } for (int i = 0; i < 46; i++) { float a = i * 0.36f, d = 0.25f + i * 0.04f; Carve(d * Mathf.Cos(a), DoorR + d * Mathf.Sin(a), a + 1.6f, 0.30f, 0.16f, cSap, 2.4f); } for (int i = 0; i < 12; i++) { float a = i * 0.5236f; Carve(3.02f * Mathf.Cos(a), DoorR + 3.02f * Mathf.Sin(a), a, 0.52f, 0.24f, i % 2 == 0 ? cSap : cLight, 2.2f); }
            for (int k = 0; k < N; k++) { planks[k] = WoodPiece("Plank", soups[k]); planks[k].SetParent(root, true); }
            // The frame: a ring of thick, mossy blocks. The top ones come down with the door, the rest stays.
            const int M = 18; for (int i = 0; i < M; i++) { float a0 = i * 6.2832f / M + 0.02f, a1 = (i + 1) * 6.2832f / M - 0.02f, am = (a0 + a1) * 0.5f; if (Mathf.Sin(am) < -0.86f) continue; var q = new Wood_(i + 400); Vector2 c = new Vector2(Mathf.Cos(am), Mathf.Sin(am)) * (DoorR + 0.5f); Vector3 B(float a, float d, float f) => DoorYaw * new Vector3(-(Mathf.Cos(a) * d - c.x), Mathf.Sin(a) * d - c.y, f); float ri = DoorR + 0.03f, ro = DoorR + 1.02f + 0.12f * (i % 2); int Col() => q.R() < 0.55f ? cRing2 : cBark; q.Quad(B(a0, ri, 0.55f), B(a1, ri, 0.55f), B(a1, ro, 0.5f), B(a0, ro, 0.5f), See, Col, 1.9f); q.Quad(B(a0, ro, 0.5f), B(a1, ro, 0.5f), B(a1, ro, -0.6f), B(a0, ro, -0.6f), new Vector3(0f, Mathf.Sin(am), 0f) + DoorYaw * new Vector3(-Mathf.Cos(am), 0f, 0f), () => Mathf.Sin(am) > 0.1f ? cMoss : cBark, 2.1f); q.Quad(B(a0, ri, 0.55f), B(a1, ri, 0.55f), B(a1, ri, -0.6f), B(a0, ri, -0.6f), -(new Vector3(0f, Mathf.Sin(am), 0f) + DoorYaw * new Vector3(-Mathf.Cos(am), 0f, 0f)), () => cIn2, 1.2f); foreach (float a in new[] { a0, a1 }) q.Quad(B(a, ri, 0.55f), B(a, ro, 0.5f), B(a, ro, -0.6f), B(a, ri, -0.6f), DoorYaw * new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * (a == a0 ? 1f : -1f), () => cIn3, 1.2f); var t = WoodPiece("Frame", q); t.SetParent(root, true); t.position = DoorAt(c.x, DoorR + c.y, 0f); t.name = am > 0.75f && am < 2.4f ? "Top" : "Side"; rim.Add(t); }
            for (int i = 0; i < 13; i++) { float a = i * 2.4f, d = 0.6f + 3.1f * Mathf.Sqrt((i + 0.5f) / 13f); var c = new Clinger_ { on = new Vector2(d * Mathf.Cos(a), DoorR + d * Mathf.Sin(a)), roll = R(0f, 360f), late = R(0f, 0.3f) }; var g = In(sideDoorView, "TermiteFar", DoorAt(c.on.x, c.on.y, 0.45f), Quaternion.identity, R(1.0f, 1.35f)); if (g == null) continue; c.view = g.transform; c.eye = fx.Glow(root, Color.black, 0.75f); clingers.Add(c); }
        }
        Quaternion termTurn; bool termTurnGot;
        void PoseSideDoor(bool near)
        {
            sideDoorView.SetActive(near); if (!near) return; float T = Time.time, t = roundT; float w = 2f * DoorR / planks.Length;
            for (int k = 0; k < planks.Length; k++)
            {
                // One after the other they tip over to the far side and stay there, flat on the floor.
                float mid = -DoorR + (k + 0.5f) * w, u = t < 0f ? 0f : Mathf.Clamp01((t - 1.3f - 0.05f * ((k * 3) % 7)) / 0.62f), e = u * u, shiver = t > 0.6f && u <= 0f ? 0.05f * Mathf.Sin(T * 70f + k * 2f) : 0f; Vector3 stand = DoorAt(mid + shiver, 0f, 0f), lie = SW(TrailSideMap.DoorX + 40f + 22f * ((k * 5) % 7) + 8f * k, 4f + 2.2f * (k % 3), -1.7f + 0.42f * ((k * 4) % 7)); var flat = Quaternion.AngleAxis(-28f + 19f * ((k * 3) % 5), Vector3.up) * Quaternion.FromToRotation(DoorYaw * Vector3.forward, Vector3.up);
                planks[k].SetPositionAndRotation(Vector3.Lerp(stand, lie, e) + Vector3.up * 0.7f * Mathf.Sin(e * Mathf.PI), Quaternion.Slerp(Quaternion.identity, flat, e)); planks[k].localScale = new Vector3(1f, u > 0f ? Mathf.Lerp(1f, k % 2 == 0 ? 0.55f : 0.75f, u) : 1f, 1f);
            }
            int top = 0; for (int i = 0; i < rim.Count; i++) if (rim[i].name == "Top") { if (!rimAt.TryGetValue(i, out var at)) rimAt[i] = at = rim[i].position; float u = t < 0f ? 0f : Mathf.Clamp01((t - 1.45f - 0.07f * top) / 0.6f), e = u * u; Vector3 lie = SW(TrailSideMap.DoorX - 40f + 47f * top, 10f, -2.2f + 0.9f * (top % 2)); rim[i].SetPositionAndRotation(Vector3.Lerp(at, lie, e), Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(80f, 40f * top, 20f), e)); top++; }
            foreach (var c in clingers)
            {
                float run = t < 0f ? 0f : Mathf.Max(0f, t - 0.4f - c.late), fall = Mathf.Clamp01(run / 0.35f); bool gone = run > 1.5f; c.view.gameObject.SetActive(!gone); c.eye.enabled = !gone; if (gone) continue; if (!termTurnGot) { termTurn = c.view.rotation; termTurnGot = true; } Vector3 on = DoorAt(c.on.x, c.on.y, 0.42f), p = on; Quaternion q = Quaternion.AngleAxis(c.roll + 9f * Mathf.Sin(T * 3f + c.roll), DoorYaw * Vector3.forward) * Quaternion.FromToRotation(Vector3.up, DoorYaw * Vector3.forward);
                if (run > 0f) { Vector3 floor = on; floor.y = SideO.y + 0.1f; floor += Vector3.forward * (0.6f + 9f * Mathf.Max(0f, run - 0.3f)); p = run < 0.35f ? Vector3.Lerp(on, floor, fall * fall) : floor + Vector3.up * 0.12f * Mathf.Abs(Mathf.Sin(T * 22f + c.roll)); q = Quaternion.Slerp(q, Quaternion.identity, fall); }
                c.view.SetPositionAndRotation(p, q * termTurn); Vector3 to = (cam.transform.position - p).normalized; c.eye.transform.SetPositionAndRotation(p + to * 0.5f, ToEye); LevelFx.SetGlow(c.eye, new Color(1f, 0.42f, 0.10f) * (0.75f + 0.35f * Mathf.Sin(T * 2.3f + c.roll)));
            }
        }
        readonly Dictionary<int, Vector3> rimAt = new Dictionary<int, Vector3>();

        // ---------------------------------------------------------------- the bent beam runs on to the floor

        Renderer bentPool; readonly List<Renderer> ropeGlow = new List<Renderer>();
        void SoftEnd(Renderer r) { var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave }; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float u = Mathf.Abs(x - 31.5f) / 31.5f, v = y / 63f, e = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.35f, 1f, u)) * (0.85f + 0.15f * Mathf.Sin(x * 0.7f)) * Mathf.SmoothStep(0f, 1f, v / 0.06f) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.80f, 1f, v)); tex.SetPixel(x, y, new Color(e, e, e, e)); } tex.Apply(); r.sharedMaterial.mainTexture = tex; if (r.sharedMaterial.HasProperty("_BaseMap")) r.sharedMaterial.SetTexture("_BaseMap", tex); }
        void PoseBent()
        {
            bool lit = PuzzleLight.open; bentView.gameObject.SetActive(lit); bentPool.gameObject.SetActive(lit); if (!lit) return; Vector3 a = SW(TrailSideMap.SapX, TrailSideMap.SapH, 0.4f), end = acornIn ? SW(TrailSideMap.DoorX + 372f, 0f, 0.4f) : SW(TrailSideMap.SapX - 300f, 0f, 0.4f); float toDoor = 1f - 392f / 752f, reach = !acornIn ? 1f : beamBent <= 1f ? beamBent * (1f - toDoor) : Mathf.Lerp(1f - toDoor, 1f, beamBent - 1f); bool down = reach >= 0.995f; Vector3 d = (end - a) * (down ? 1.24f : reach * 1.1f);
            bentView.position = a + d * 0.5f; bentView.rotation = Quaternion.LookRotation(Vector3.left, d.normalized); bentView.localScale = new Vector3(1.8f, d.magnitude, 1f); LevelFx.SetGlow(bentView.GetComponent<Renderer>(), new Color(1f, 0.78f, 0.36f) * (acornIn ? 0.8f : 0.5f)); bentPool.enabled = down; bentPool.transform.SetPositionAndRotation(end + new Vector3(0.3f, 0.12f, 0f), ToEye * Quaternion.Euler(62f, 0f, 0f)); bentPool.transform.localScale = new Vector3(7.5f, 4.2f, 1f); LevelFx.SetGlow(bentPool, new Color(1f, 0.82f, 0.45f) * (acornIn ? 1.1f : 0.7f));
        }

        // ---------------------------------------------------------------- the wall with cracks

        Mark wallMark; void BuildCracks(Solid s)
        {
            var w = new Wood_(77); float z0 = s.x / 30f - 0.25f, y1 = -s.y / 30f, y0 = y1 - s.h / 30f, z1 = z0 + s.w / 30f + 0.5f, cz = (z0 + z1) * 0.5f, cy = (y0 + y1) * 0.5f; var r = new System.Random(5); float R(float a, float b) => a + (b - a) * (float)r.NextDouble(); void Line(Vector2 a, Vector2 b, float wide) { Vector2 n = new Vector2(-(b - a).y, (b - a).x).normalized * wide * 0.5f; Vector3 Q(Vector2 v) => new Vector3(1.42f, v.y - y1, v.x - cz); w.Quad(Q(a - n), Q(b - n * 0.6f), Q(b + n * 0.6f), Q(a + n), Vector3.right, () => cSap, 2.6f); }
            for (int k = 0; k < 7; k++) { Vector2 p = new Vector2(cz + R(-0.1f, 0.1f), cy + (k - 3) * 0.55f); float side = k % 2 == 0 ? 1f : -1f; for (int i = 0; i < 3; i++) { Vector2 q = p + new Vector2(side * R(0.16f, 0.3f), R(-0.34f, 0.42f)); Line(p, q, 0.15f - i * 0.035f); p = q; } } { Vector2 p = new Vector2(cz, y0 + 0.1f); while (p.y < y1 - 0.3f) { Vector2 q = new Vector2(cz + R(-0.32f, 0.32f), p.y + R(0.4f, 0.7f)); Line(p, q, 0.2f); p = q; } }
            var t = WoodPiece("Cracks", w, glowMat); t.position = SideO + new Vector3(0f, y1, cz); t.SetParent(crackedView.transform, true); var g = fx.Glow(crackedView.transform, new Color(1f, 0.80f, 0.42f) * 0.75f, 3.4f); g.transform.SetPositionAndRotation(SideO + new Vector3(1.7f, cy, cz), Quaternion.Euler(0f, 270f, 0f)); g.transform.localScale = new Vector3(3.2f, 6.6f, 1f);
        }

        // ---------------------------------------------------------------- the dark run

        /// <summary>A step in the dark: safe to stand on, but they chew at it. It shakes, falls after about 4 s, and is back 3 s later.</summary>
        void StepChewed(TrailSideMap.Shelf s, float dt)
        {
            if (s.back > 0f) { s.back -= dt; if (s.back <= 0f) { s.on = true; s.t = 0f; sm.map.oneWays.Add(s.o); fx.Burst(SW(s.x + s.w * 0.5f, s.h), new Color(0.6f, 0.8f, 0.4f), 10, 2f, 0.2f, 0.5f); } return; } bool on = sf.OnGround && Mathf.Abs(SH - s.h) < 3f && SX > s.x - 12f && SX < s.x + s.w + 12f; if (!on && s.t <= 0f) return; s.t += on ? dt : dt * 0.35f;
            if (Mathf.Repeat(s.t, 0.35f) < dt) { fx.Play("Crack", 0.15f + 0.1f * s.t, 0.3f); fx.Burst(SW(Random.Range(s.x, s.x + s.w), s.h - 12f, 0.8f), new Color(0.8f, 0.55f, 0.32f), 3 + (int)s.t * 2, 2f, 0.2f, 0.5f); } if (s.t < Difficulty.Of(5f, 4f, 3.2f)) return; s.back = 3f; s.on = false; sm.map.oneWays.Remove(s.o); fx.Play("Shatter", 0.5f); for (int i = 0; i < 5; i++) fx.Burst(SW(Random.Range(s.x, s.x + s.w), s.h - 6f, 0.6f), new Color(0.8f, 0.55f, 0.32f), 8, 3f, 0.3f, 0.7f);
        }
        class Rush_ { public float x, dir, t; public bool back; } readonly List<Rush_> rush = new List<Rush_>(); float rushRest; readonly List<Renderer> rushEyes = new List<Renderer>();
        bool LitHere(float x) { foreach (var l in sm.lights) if (l.moves && l.bright > 0.5f && x > l.x0 - 8f && x < l.x1 + 8f) return true; return false; }
        void StartRush()
        {
            // They come from the side where the dark goes on the furthest, so he sees them.
            float Dark(float dir) { float x = SX; for (int i = 0; i < 30; i++) { x += dir * 14f; if (LitHere(x) || x < TrailSideMap.Dark0 || x > TrailSideMap.Dark1) break; } return Mathf.Abs(x - SX); } float side = Dark(1f) >= Dark(-1f) ? 1f : -1f, far = Mathf.Clamp(Dark(side), 130f, 260f); for (int i = 0; i < 3; i++) rush.Add(new Rush_ { x = SX + side * (far + i * 26f), dir = -side }); fx.Play("Charge", 0.6f); fx.Play("Ghost", 0.3f); if (TellOnce(28)) { tip = "Eyes! Into the light, or up on a step!"; tipT = 3.5f; }
        }
        void StepRush(float dt, bool safe)
        {
            for (int i = rush.Count - 1; i >= 0; i--)
            {
                var q = rush[i]; q.t += dt; if (!q.back && (safe || rushRest > 0f || LitHere(q.x) || q.t > 2.5f)) { q.back = true; q.t = 0f; q.dir = -Mathf.Sign(SX - q.x); if (q.dir == 0f) q.dir = 1f; } if (!q.back && q.t > 0.45f) q.dir = Mathf.Sign(SX - q.x); q.x += q.dir * (q.back ? 260f : q.t < 0.45f ? 40f : 300f) * dt; if (q.back && q.t > 0.7f) { rush.RemoveAt(i); sideDark = 0f; continue; }
                if (!q.back && Mathf.Abs(q.x - SX) < 24f && SH < 34f) { sideDark = 0f; rushRest = 2f; SideHurt("The swarm! Stay in the light", q.dir * 0.6f, 280f); if (inBlack != null) { rush.Clear(); return; } safeT = Mathf.Max(safeT, 2f); }
            }
        }
        void PoseRushEyes() { while (rushEyes.Count < 3) rushEyes.Add(fx.Glow(sideRoot, Color.black, 1f)); for (int i = 0; i < 3; i++) { var e = rushEyes[i]; e.enabled = i < rush.Count; if (!e.enabled) continue; var q = rush[i]; e.transform.SetPositionAndRotation(SW(q.x + q.dir * 12f, 18f, 1.1f), ToEye); e.transform.localScale = new Vector3(1.7f, 1.1f, 1f); LevelFx.SetGlow(e, new Color(1f, 0.32f, 0.08f) * 1.3f); } }

        /// <summary>The slow spider between the ropes: half a heart, and he keeps his hold.</summary>
        void SideNip() { if (safeT > 0f || noHurt || sf != null && sf.Carry > 0f) return; fx.Burst(Me + Vector3.up * (mode == Mode.Fly ? 0f : 1f), new Color(1f, 0.8f, 0.4f), 10, 2.5f, 0.2f, 0.3f); if (!halfGone) { RepLost("nip", true); halfGone = true; safeT = 1.8f; heartShake = 0.5f; fx.Play("Hurt", 0.7f); Toast("Ouch! Half a heart"); } else { halfGone = false; Hurt("Ouch!"); } }
    }
}
