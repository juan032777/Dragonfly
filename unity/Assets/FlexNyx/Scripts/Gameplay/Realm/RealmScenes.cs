using System.Collections.Generic;
using FlexNyx.Gameplay.Movies;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The short scenes after a level (claude/world-1-cutscenes-and-names.md), played live with the game's own models after the results page: 1 "Little Hunters", 2 "The Crash Site".
    /// The first time they play through; once he has seen one, three taps skip it, like every scene.
    /// </summary>
    public partial class RealmLevel
    {
        /// <summary>The time of day a scene plays at (seconds of the clock of the day), or less than 0 = the real one.</summary>
        float sceneClock = -1f; const float DuskAt = 1122f, MoonAt = 1500f;
        /// <summary>After the results page of level 1 or 2: the scene, then he stands at the doors again.</summary>
        void AfterLevel(int level) { Vector3 at = Me; float yaw = walk.Yaw; Through(() => { DropLoad(); Hush(); if (level == 1) FilmHunters(at, yaw); else if (level == 2) FilmCrash(at, yaw); else if (level == 3) FilmOwlShadow(at, yaw); else FilmCamp(at, yaw); }); }
        void SceneOver(GameObject set, Vector3 at, float yaw, int level)
        {
            filmFlash = 0f; Through(() => { sceneClock = -1f; if (set != null) Destroy(set); shadow.gameObject.SetActive(true); nyxView.localScale = Vector3.one; StandAt(at, yaw); land.Update(at, true); if (level == 1) trailAsk = 4f; else beachAsk = bogAsk = woodsAsk = 4f; fx.PlayMusic(RealmMusic, 2f); });
        }
        void SceneOn(float clock, float time) { sceneClock = clock; glance = glanceLong = time + 1f; glanceWords = ""; glanceThen = null; shadow.gameObject.SetActive(false); mode = Mode.Walk; rider?.SetVisible(false); flexView.gameObject.SetActive(true); flexRig?.SetVisible(true); while (beasts.Count > 0) { var b = beasts[0]; if (b.nest != null) b.nest.here = false; Forget(b); } }
        /// <summary>A shot in a scene: upright the picture is narrow, so the camera stands further back.</summary>
        void Cut(Vector3 eye, Vector3 look, float fov, float back = 1.32f) => Shot(look + (eye - look) * (cam.aspect < 1f ? back : 1f), look, fov);
        /// <summary>A lump of leaves or a branch in the scene's own flat colours.</summary>
        static void Limb(Soup s, Vector3 a, Vector3 b, float r0, float r1, int color, int sides = 9)
        {
            Vector3 d = (b - a).normalized, u = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.right : Vector3.up).normalized, w = Vector3.Cross(d, u); const int N = 6; Vector3 P(int i, int k) { float t = i / (float)N, an = k * 6.2832f / sides, r = Mathf.Lerp(r0, r1, t) * (1f + 0.07f * Mathf.Sin(i * 2.3f)); return Vector3.Lerp(a, b, t) + (u * Mathf.Cos(an) + w * Mathf.Sin(an)) * r + Vector3.up * 0.15f * Mathf.Sin(t * 5f); }
            for (int i = 0; i < N; i++) for (int k = 0; k < sides; k++) { s.Tri(P(i, k), P(i, k + 1), P(i + 1, k), color, 1f); s.Tri(P(i, k + 1), P(i + 1, k + 1), P(i + 1, k), color, 1f); }
        }

        // ---------------------------------------------------------------- after level 1: Little Hunters

        void FilmHunters(Vector3 backAt, float backYaw)
        {
            const float Long = 32f; SceneOn(DuskAt, Long); fx.StopMusic(1.2f); var set = new GameObject("Little Hunters"); set.transform.SetParent(transform, false);
            // A thick branch high over the valley; the Giant Tree stands far away in front of it.
            Vector3 mid = Tree + new Vector3(150f, 0f, -215f); mid.y = Mathf.Max(land.Height(mid.x, mid.z) + 40f, 92f); Vector3 f = Tree - mid; f.y = 0f; f.Normalize(); Vector3 r = Vector3.Cross(Vector3.up, f); Vector3 O(float x, float y, float z) => mid + r * x + Vector3.up * y + f * z;
            var s = new Soup(); Limb(s, O(-11f, -0.9f, 0.1f), O(9f, -0.35f, 0f), 0.95f, 0.36f, 20); Limb(s, O(-9f, 0.3f, -4.6f), O(7f, 0.55f, -4.3f), 0.55f, 0.26f, 20); Limb(s, O(-12.5f, -45f, -2.4f), O(-11.5f, 26f, -2.4f), 2.6f, 1.9f, 20, 12); var wood = Piece("Branch", s.Bake("Branch"), still); wood.SetParent(set.transform, true);
            var leaves = new GameObject("Leaves").transform; leaves.SetParent(set.transform, false); var rnd = new System.Random(4); for (int i = 0; i < 26; i++) { float x = -9f + 18f * (i + 0.5f) / 26f; bool low = i % 3 == 0; var b = Spawn("Bush", O(x, low ? -1.6f : 0.6f + 2.1f * (float)rnd.NextDouble(), -7.5f - 1.2f * (float)rnd.NextDouble()), Quaternion.Euler((float)rnd.NextDouble() * 40f, i * 71f, 0f), 1.9f + 0.8f * (float)rnd.NextDouble()); if (b != null) b.transform.SetParent(leaves, true); }
            for (int i = 0; i < 5; i++) { var b = Spawn("Bush", O(5.2f + 1.3f * i, 0.1f + 0.5f * (i % 2), 0.6f * (i % 3 - 1)), Quaternion.Euler(0f, i * 60f, 0f), 0.9f); if (b != null) b.transform.SetParent(set.transform, true); }
            var owls = new OwletView[6]; for (int i = 0; i < 6; i++) { owls[i] = new OwletView(set.transform, true, fx); owls[i].root.gameObject.SetActive(false); } var eyes = new Renderer[12]; for (int i = 0; i < 12; i++) { eyes[i] = fx.Glow(set.transform, Color.black, 0.42f); eyes[i].enabled = false; } var red = fx.Glow(set.transform, Color.black, 15f); red.enabled = false; if (Toon.On) Toon.InkAll(set.transform, Toon.Bare);
            Vector3 fAt = O(-0.62f, -0.30f, 0f), nAt = O(1.0f, 0.72f, 0.1f); float ahead = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; int say = 0; bool pop = false, sneeze = false, off = false, lit = false; Vector3 Owl(int i) => O(-2.15f + 0.86f * i, 0.72f + 0.02f * i, -4.45f);
            film = new Film { time = Long, end = () => SceneOver(set, backAt, backYaw, 1), step = (t, dt) =>
            {
                void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } float T = Time.time;
                bool turned = t > 9.6f, gone = t > 21.4f, back = t < 4.7f || gone; if (leaves.gameObject.activeSelf == back) leaves.gameObject.SetActive(!back); float yaw = turned && !gone ? ahead + 180f : ahead; walk.Position = fAt; bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, yaw, dt <= 0f ? 999f : 420f * dt); flexView.SetPositionAndRotation(fAt, Quaternion.Euler(0f, bodyYaw, 0f)); flexRig?.Play(turned && !gone ? "Idle" : "Ride", 0.2f); nyxView.SetPositionAndRotation(nAt + Vector3.up * 0.05f * Mathf.Sin(T * 2f), Quaternion.Euler(0f, bodyYaw + (turned && !gone ? 12f : -10f), 0f)); nyxRig?.Play("Hover", 0.2f, 0.6f); sceneLook = fAt;
                if (dt > 0f && Mathf.Repeat(t, 0.16f) < dt) fx.Mote(O(Random.Range(-5f, 5f), Random.Range(-1.5f, 3f), Random.Range(-1f, 5f)), Vector3.up * 0.25f, new Color(1f, 0.88f, 0.55f), 0.16f, 2.6f);
                Line(0, 0.9f, "Flex", "Hollow tree. Four out of ten. Too many teeth."); Line(1, 7.1f, "Nyx", "Flex. Don't turn around."); Line(2, 10.6f, "Nyx", "They're ADORABLE. That one's Gerald."); Line(3, 14.0f, "Flex", "You can't name the enemies."); Line(4, 16.9f, "Nyx", "Gerald disagrees."); Line(5, 25.6f, "Flex", "Owlets don't have red eyes."); Line(6, 28.4f, "Nyx", "No. They don't.");
                // Eyes in the leaves: two, then ten more.
                for (int i = 0; i < 12; i++) { bool on = !turned && !back && t > (i < 2 ? 5.5f : 6.3f + 0.07f * i); int p = i / 2; if (!turned) eyes[i].enabled = on; if (!on) continue; eyes[i].transform.SetPositionAndRotation(O(p == 0 ? 0.25f + 0.34f * (i % 2) : -3.4f + 1.45f * p + 0.34f * (i % 2), p == 0 ? 1.75f : 1.5f + 0.5f * Mathf.Sin(p * 2.1f), -4.6f), cam.transform.rotation); float wink = Mathf.Repeat(T * 0.5f + p * 0.37f, 1f) < 0.05f ? 0f : 1f; LevelFx.SetGlow(eyes[i], new Color(1f, 0.82f, 0.25f) * wink); } if (dt > 0f && t > 5.5f && t - dt <= 5.5f) fx.Play("Hoot", 0.35f, 0.1f); if (dt > 0f && t > 6.4f && t - dt <= 6.4f) fx.Play("Hoot", 0.5f, 0.2f);
                if (turned && !pop) { pop = true; if (dt > 0f) { fx.Play("Pop", 0.8f); nyxRig?.Face("Happy", 8f); } }
                for (int i = 0; i < 6; i++)
                {
                    if (turned) eyes[i * 2].enabled = eyes[i * 2 + 1].enabled = false; var o = owls[i]; bool on = turned && t < 27f; if (o.root.gameObject.activeSelf != on) o.root.gameObject.SetActive(on); if (!on) continue; float nod = Mathf.Sin(T * 2.4f + i * 0.5f), sq = 1f + 0.03f * nod, lift = -66f; bool alert = false; float roll = Mathf.Lerp(0f, 22f, S(10.2f, 10.8f, t)) * (S(14.6f, 15f, t) > 0.5f ? -1f : 1f); Vector3 p = Owl(i); float face = ahead;
                    if (i == 2 && t > 18.9f && t < 20.4f) { float u = t - 18.9f; sq = u < 0.8f ? 1f + 0.14f * u : u < 1.0f ? 0.72f : 1f; roll = 0f; if (u > 0.8f && !sneeze && dt > 0f) { sneeze = true; fx.Play("Pop", 1f); fx.Play("Hoot", 0.8f, 0.25f); fx.Burst(p + f * 0.6f + Vector3.up * 0.8f, Color.white, 16, 3f, 0.2f, 0.5f); } } if (t > 19.75f && i == 2 || t > 20.7f) { alert = true; roll = 0f; }
                    if (gone) { float u = t - 21.4f - 0.09f * i; if (!off && dt > 0f) { off = true; fx.Play("Flap", 1f); fx.Play("Whoosh", 0.8f); } if (u > 0f) { p += Vector3.up * (2.6f * Mathf.Min(u, 1.2f) + 1.2f * u) + f * (9f * u + 5f * u * u) + r * (i - 2.5f) * 0.35f * u; lift = 50f * Mathf.Sin(T * 34f + i); } }
                    o.Pose(p, 0.86f, 0f, 0f, lift, sq); o.root.rotation = Quaternion.Euler(0f, face, 0f) * Quaternion.Euler(0f, 0f, roll) * Quaternion.Euler(0f, 180f, 0f);
                    for (int e = 0; e < 2; e++) { var g = eyes[i * 2 + e]; g.enabled = alert; if (!alert) continue; g.transform.SetPositionAndRotation(p + r * (e == 0 ? -0.19f : 0.19f) + Vector3.up * 0.90f + (gone ? -f * 0.2f : f * 0.42f), cam.transform.rotation); g.transform.localScale = Vector3.one * 0.62f; LevelFx.SetGlow(g, new Color(1f, 0.10f, 0.06f) * (0.8f + 0.2f * Mathf.Sin(T * 14f))); }
                }
                { float k = S(24.2f, 24.6f, t) * (0.8f + 0.2f * Mathf.Sin(T * 5f)); red.enabled = k > 0f; if (red.enabled) { red.transform.SetPositionAndRotation(Tree + new Vector3(0f, 62f, 0f), cam.transform.rotation); LevelFx.SetGlow(red, new Color(1f, 0.16f, 0.12f) * k); if (!lit && dt > 0f) { lit = true; fx.Play("Boom", 0.5f); fx.Play("Thunder", 0.25f); } } }
                bool tall = cam.aspect < 1f; if (t < 4.7f) { float k = S(0f, 4.7f, t); Cut(O(1.5f - 1.0f * k, 2.1f, -6.6f + 1.0f * k), O(0.2f, 1.0f, 6f), 40f, 1.12f); }
                else if (t < 9.6f) Cut(O(0.3f, 1.3f, 5.6f - 0.12f * (t - 4.7f)), O(0.22f, 0.85f, -0.6f), 36f, 1.3f);
                else if (t < 17.9f) { float k = S(9.6f, 17.9f, t); Shot(O(0.2f, tall ? 3.5f : 2.7f, (tall ? 6.0f : 4.2f) - 0.7f * k), O(0.02f, tall ? 0.95f : 1.15f, -4.4f), 42f); }
                else if (t < 21.4f) Cut(O(-0.45f, 1.25f, -1.3f + 0.1f * (t - 17.9f)), Owl(2) + Vector3.up * 0.42f, 34f, 1.0f);
                else if (t < 25.3f) Shot(O(0.9f, 2.7f, -8.2f), Vector3.Lerp(O(0f, 2.6f, 14f), Tree + Vector3.up * 40f, S(21.6f, 23.6f, t)), Mathf.Lerp(46f, 24f, S(23f, 25f, t)));
                else { float k = S(25.3f, Long, t); Cut(O(2.6f - 0.5f * k, 1.6f, 4.4f), O(0.2f, 0.85f, 0f), 34f, 1.35f); }
                filmFlash = 0f;
            } }; film.step(0f, 0f);
        }

        // ---------------------------------------------------------------- after level 2: The Crash Site

        static Vector3? crashSpot;
        /// <summary>A wide, flat, dry and empty piece of land: where Flex once came down.</summary>
        Vector3 CrashSpot()
        {
            if (crashSpot.HasValue) return crashSpot.Value; Vector3 best = new Vector3(0f, 10f, -200f); float score = 1e9f; for (float x = -420f; x <= 420f; x += 28f) for (float z = -420f; z <= 420f; z += 28f)
            {
                Vector3 p = new Vector3(x, 0f, z); p.y = land.Height(x, z); if (p.y < 3f || p.y > 60f) continue; float bad = Mathf.Sqrt(x * x + z * z) * 0.004f, far = 1e9f; foreach (var a in map.areas) far = Mathf.Min(far, Vector2.Distance(new Vector2(a.lx, a.lz), new Vector2(x, z))); if (far < 45f) continue;
                for (int i = 0; i < 36; i++) { Vector3 q = p + Dir_(i * 30f) * (i < 12 ? 6f : i < 24 ? 12f : 19f); q.y = land.Height(q.x, q.z); bad += Mathf.Abs(q.y - p.y); if (q.y < 1.5f) bad += 20f; var w = q; if (solids.Push(ref w, 1.5f, 3f)) bad += 2.5f; } if (bad < score) { score = bad; best = p; }
            }
            crashSpot = best; return best;
        }

        Material wreckMat; Material WreckMat { get { if (wreckMat == null) { wreckMat = new Material(Resources.Load<Shader>("Realm/RealmSuit")); wreckMat.SetTexture("_BaseMap", Raw("WreckPalette", 64, 2, TextureFormat.RGBA32)); wreckMat.SetFloat("_Lift", 0.1f); wreckMat.SetFloat("_Shine", 0.12f); } return wreckMat; } }
        void FilmCrash(Vector3 backAt, float backYaw)
        {
            const float Long = 43f; SceneOn(MoonAt, Long); fx.StopMusic(1.2f); Vector3 mid = CrashSpot(); land.Update(mid, true); var set = new GameObject("The Crash Site"); set.transform.SetParent(transform, false); Vector3 O(float x, float y, float z) { var p = mid + new Vector3(x, 0f, z); p.y = land.Height(p.x, p.z) + y; return p; } plants.Hide(new Vector2(mid.x, mid.z), 13f, true);
            // The scar: burnt earth, wide at the ship, thin where he first touched the ground.
            var s = new Soup(); const int N = 22; Vector3 G(int i, int k) { float u = i / (float)N, z = 4.2f + 30f * u, w = Mathf.Lerp(2.9f, 0.5f, u) * (1f + 0.16f * Mathf.Sin(i * 1.9f + k)); return O((k - 1.5f) / 1.5f * w + 0.5f * Mathf.Sin(u * 5f), (k == 0 || k == 3) ? 0.12f : 0.05f, z); } for (int i = 0; i < N; i++) for (int k = 0; k < 3; k++) { int c = k == 1 ? 242 : 20; s.Tri(G(i, k), G(i + 1, k), G(i, k + 1), c, 0f); s.Tri(G(i, k + 1), G(i + 1, k), G(i + 1, k + 1), c, 0f); } var scar = Piece("Burnt ground", s.Bake("Burnt ground"), still); scar.SetParent(set.transform, true);
            void P(string n, float x, float y, float z, Vector3 turn, float size) { var g = Spawn(n, O(x, y, z), Quaternion.Euler(turn), size); if (g != null) g.transform.SetParent(set.transform, true); }
            { var w = Spawn("FlexWreck", O(0f, 0f, 2.3f), Quaternion.Euler(0f, 196f, 0f), 1f, WreckMat); if (w != null) w.transform.SetParent(set.transform, true); w = Spawn("FlexWreckWing", O(-3.5f, 0f, 0.8f), Quaternion.Euler(0f, 40f, 0f), 1f, WreckMat); if (w != null) w.transform.SetParent(set.transform, true); } P("WreckRib", 4.2f, -0.4f, 5.2f, new Vector3(0f, 50f, 14f), 0.20f); P("WreckBeam", -3.6f, 0.05f, 4.2f, new Vector3(4f, 20f, 12f), 0.22f); P("WreckBeam", 3.0f, 0.05f, 1.2f, new Vector3(0f, 120f, 6f), 0.16f);
            var rnd = new System.Random(8); for (int i = 0; i < 46; i++) { float a = (float)rnd.NextDouble() * 360f, d = 2.4f + 5.2f * Mathf.Sqrt((float)rnd.NextDouble()); Vector3 q = Dir_(a) * d; if (q.z < -1.2f && Mathf.Abs(q.x) < 2.2f || Mathf.Abs(q.x) < 2.7f && Mathf.Abs(q.z - 0.7f) < 3.3f) continue; P("Flowers", q.x, 0f, q.z + 1.6f, new Vector3(0f, a * 3f, 0f), 0.8f + 0.5f * (float)rnd.NextDouble()); } for (int i = 0; i < 9; i++) P("Fern", 4.5f * Mathf.Cos(i * 2.4f), 0f, 1.5f + 3.6f * Mathf.Sin(i * 2.4f), new Vector3(0f, i * 40f, 0f), 0.9f); if (Toon.On) Toon.InkAll(set.transform, Toon.Bare);
            var blink = fx.Glow(set.transform, Color.black, 0.55f); blink.enabled = false; List<Lullaby.Note> hum = Lullaby.Part(0, 7, 4.6f), taps = Lullaby.Part(7, 7, 3.4f); int humAt = 0, tapAt = 0, say = 0; bool blinked = false; float tapT = 9f; const float HumFrom = 24.2f, TapFrom = 29.4f;
            film = new Film { time = Long, end = () => { plants.Hide(new Vector2(mid.x, mid.z), 13f, false); SceneOver(set, backAt, backYaw, 2); }, step = (t, dt) =>
            {
                void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } float T = Time.time;
                // He walks up to the ship and lays his hand on it; she stays close.
                float go = S(4.2f, 7.4f, t), lean = S(38.2f, 39.4f, t); Vector3 fAt = Vector3.Lerp(O(-1.4f, 0f, -6.4f), O(-0.7f, 0f, -1.35f), go), nAt = Vector3.Lerp(O(1.6f, 1.45f, -6.2f), O(1.85f, 1.15f, -1.9f), S(5f, 8.4f, t)); nAt = Vector3.Lerp(nAt, O(0.75f, 1.1f, -1.7f), lean); walk.Position = fAt; float yaw = t < 7.4f ? 9f : t < 15f ? 18f : t < 24f ? Mathf.LerpAngle(18f, 142f, S(15f, 16f, t)) : Mathf.LerpAngle(142f, 24f, S(24f, 25f, t)); bodyYaw = yaw; tapT += dt; float tap = Mathf.Exp(-tapT * 9f);
                flexView.SetPositionAndRotation(fAt + Vector3.up * 0.02f * tap, Quaternion.Euler(5f * S(7.6f, 8.4f, t) + 2.5f * tap, yaw, 0f)); flexRig?.Play(go > 0.02f && go < 0.98f ? "Walk" : "Idle", 0.25f, 0.95f); float nYaw = t < 14.6f ? -8f : t < 32f ? -62f : Mathf.LerpAngle(-62f, -18f, S(35f, 36.4f, t)); nyxView.SetPositionAndRotation(nAt + Vector3.up * 0.10f * Mathf.Sin(T * 1.8f), Quaternion.Euler(0f, nYaw, 14f * lean)); nyxRig?.Play("Hover", 0.25f, 0.7f); sceneLook = fAt;
                if (dt > 0f && Mathf.Repeat(t, 0.13f) < dt) fx.Mote(O(Random.Range(-7f, 7f), Random.Range(0.2f, 2.6f), Random.Range(-5f, 7f)), new Vector3(Random.Range(-0.2f, 0.2f), 0.25f, 0f), new Color(1f, 0.9f, 0.55f), 0.13f, 2.8f);
                Line(0, 1.0f, "Nyx", "This is where you fell. I was one day old."); Line(1, 4.4f, "Nyx", "You were the first thing I ever saw."); Line(2, 8.2f, "Flex", "I know how to fly this. I know every button."); Line(3, 12.0f, "Flex", "I don't know who taught me."); Line(4, 15.3f, "Nyx", "What's the first thing you remember?"); Line(5, 18.4f, "Flex", "A cold table. Bright lights."); Line(6, 21.2f, "Flex", "...And somebody singing."); Line(7, 34.0f, "Flex", "Home. One out of ten. Bad parking."); Line(8, 37.4f, "Nyx", "Well. You've got a forest now.");
                // She hums the first half; his hand taps the rest, and he doesn't notice.
                if (dt > 0f) { while (humAt < hum.Count && t - HumFrom > hum[humAt].at) { fx.Sing("Hum", 0.6f, Mathf.Pow(2f, (hum[humAt++].midi - 69f) / 12f)); fx.Mote(nAt + new Vector3(0f, 0.6f, 0f), new Vector3(Random.Range(-0.4f, 0.4f), 0.9f, 0f), Gold, 0.3f, 1.4f); } while (tapAt < taps.Count && t - TapFrom > taps[tapAt].at) { tapAt++; tapT = 0f; fx.Sing("Ting", 0.34f, Mathf.Pow(2f, (taps[tapAt - 1].midi - 69f) / 12f) * 0.5f); fx.Play("Pop", 0.16f, 0.1f); } }
                if (t > 40.6f && t < 41.5f) { blink.enabled = true; float k = Mathf.Sin((t - 40.6f) / 0.9f * Mathf.PI); blink.transform.SetPositionAndRotation(O(0f, 0f, 2.3f) + Quaternion.Euler(0f, 196f, 0f) * new Vector3(0.24f, 1.03f, 3.02f), cam.transform.rotation); LevelFx.SetGlow(blink, new Color(0.45f, 1f, 0.75f) * k); if (!blinked && dt > 0f) { blinked = true; fx.Play("Ting", 0.25f); } } else blink.enabled = false;
                if (t < 7.8f) { float k = S(0f, 7.8f, t); Cut(O(-3.6f + 1.0f * k, 2.6f - 0.4f * k, -12.0f + 2.6f * k), O(0.1f, 1.35f, 0f), 42f, 1.1f); }
                else if (t < 15f) Cut(O(-3.1f + 0.05f * (t - 7.8f), 1.7f, -3.6f), O(-0.45f, 1.25f, -1.2f), 38f);
                else if (t < 18.1f) Cut(O(-0.9f, 1.6f, -4.9f), nAt + new Vector3(-0.25f, 0.15f, 0f), 36f);
                else if (t < 24f) Cut(O(0.15f - 0.05f * (t - 18.1f), 1.6f, -3.6f), fAt + new Vector3(0.1f, 1.42f, 0f), 32f, 1.1f);
                else if (t < 33.6f) { float k = S(24f, 33.6f, t); Cut(O(0.5f - 0.4f * k, 1.75f, -7.0f + 0.8f * k), O(0.62f, 1.15f, -1.4f), 38f, 1.4f); }
                else if (t < 39.8f) Cut(O(0.6f, 1.65f, -6.4f), O(0.5f, 1.2f, -1.5f), 36f, 1.4f);
                else { float k = S(39.8f, Long, t); Cut(O(-1.6f, 1.8f + 0.3f * k, -6.2f - 0.6f * k), O(0.1f, 1.3f, -1.0f), 38f); }
                filmFlash = 0f;
            } }; film.step(0f, 0f);
        }
    }
}
