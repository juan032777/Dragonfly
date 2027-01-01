using System.Collections.Generic;
using FlexNyx.Gameplay.Movies;
using FlexNyx.Save;
using UnityEngine;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>After level 4: the campfire (claude/scene-campfire.md). Nyx tells what she carries around with her; far away somebody hums the end of her song. Nobody explains it.</summary>
    public partial class RealmLevel
    {
        static Vector3? campSpot;
        /// <summary>A flat, empty place close to the forest folk's camp from where the top of the Giant Tree can be seen.</summary>
        Vector3 CampSpot()
        {
            if (campSpot.HasValue) return campSpot.Value; Vector3 best = OpenNear(FolkSpot.x, FolkSpot.z, 60f); float score = 1e9f; for (float d = 15f; d <= 110f; d += 3f) for (int i = 0; i < 24; i++)
            {
                Vector3 p = OnGround(FolkSpot + Dir_(i * 15f + d * 7f) * d); if (p.y < 1.5f) continue; Vector3 f = Tree - p; f.y = 0f; f.Normalize(); float bad = d * 0.05f; for (int k = 0; k < 24; k++) { Vector3 q = OnGround(p + Dir_(k * 30f) * (k < 12 ? 3.2f : 7f)); bad += Mathf.Abs(q.y - p.y) * (k < 12 ? 1.5f : 0.6f); var w = q; if (solids.Push(ref w, 1.2f, 3f)) bad += 2f; if (q.y < 0.5f) bad += 6f; }
                if (Vector3.Distance(FolkSpot, p - f * 6f) < 13f) bad += 12f; for (float a = 9f; a < 120f; a += 5f) { Vector3 q = p + f * a; var w = q; w.y = q.y = land.Height(q.x, q.z); float wide = a < 30f ? 6.5f : 4.5f; if (solids.Push(ref w, wide, 3f)) bad += a < 60f ? 3f : 1.5f; }
                if (!Seen(p - f * 7f + Vector3.up * 2f, Tree + Vector3.up * 30f)) bad += 12f; if (bad < score) { score = bad; best = p; }
            }
            campSpot = best; return best;
        }
        /// <summary>A flat flame, like a drop; it always turns to the camera.</summary>
        Transform Flame(Transform in_, Color color, float wide, float high)
        {
            const int N = 14; var v = new Vector3[2 * N + 2]; var t = new List<int>(); for (int i = 0; i <= N; i++) { float u = i / (float)N, half = wide * Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.62f)) * (1f - 0.35f * u) * 0.62f + (i == 0 ? wide * 0.30f : 0f), bend = 0.10f * wide * Mathf.Sin(u * 4.2f); v[2 * i] = new Vector3(bend - half, u * high, 0f); v[2 * i + 1] = new Vector3(bend + half, u * high, 0f); if (i == N) break; int a = 2 * i; t.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); }
            var c = new Color[v.Length]; for (int i = 0; i < c.Length; i++) c[i] = color; var m = new Mesh { vertices = v, triangles = t.ToArray(), colors = c }; m.RecalculateBounds(); var g = new GameObject("Flame"); g.transform.SetParent(in_, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = new Material(Shader.Find("Sprites/Default")); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g.transform;
        }

        void FilmCamp(Vector3 backAt, float backYaw)
        {
            const float Long = 50f, HumFrom = 34.6f, Turn = 42.2f; SceneOn(MoonAt, Long); fx.StopMusic(1.2f); Vector3 mid = CampSpot(); land.Update(mid, true); plants.Hide(new Vector2(mid.x, mid.z), 9f, true); var set = new GameObject("The Campfire"); set.transform.SetParent(transform, false);
            Vector3 f = Tree - mid; f.y = 0f; f.Normalize(); Vector3 r = Vector3.Cross(Vector3.up, f); float ahead = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; Vector3 O(float x, float y, float z) { var p = mid + r * x + f * z; p.y = land.Height(p.x, p.z) + y; return p; }
            // The fire: a ring of stones, crossed logs, three flat flames and its light.
            var s = new Soup(); for (int i = 0; i < 5; i++) { float a = i * 1.257f + 0.3f; Limb(s, O(Mathf.Sin(a) * 0.62f, 0.02f, Mathf.Cos(a) * 0.62f), O(-Mathf.Sin(a) * 0.06f, 0.42f, -Mathf.Cos(a) * 0.06f), 0.10f, 0.07f, 20, 7); } var logs = Piece("Logs", s.Bake("Logs"), still); logs.SetParent(set.transform, true);
            for (int i = 0; i < 11; i++) { float a = i * 0.571f; var g = Spawn("Rock", O(Mathf.Sin(a) * 0.95f, 0f, Mathf.Cos(a) * 0.95f), Quaternion.Euler(0f, i * 67f, 0f), 1f); if (g == null) break; float big_ = 0.01f; foreach (var q in g.GetComponentsInChildren<Renderer>()) big_ = Mathf.Max(big_, q.bounds.size.magnitude); g.transform.localScale *= 0.52f / big_; g.transform.SetParent(set.transform, true); }
            var fire = new GameObject("Fire").transform; fire.SetParent(set.transform, false); fire.position = O(0f, 0.14f, 0f); Color o_ = new Color(0.95f, 0.38f, 0.10f), g_ = new Color(1f, 0.64f, 0.16f); var tongue = new[] { Flame(fire, o_, 0.50f, 0.92f), Flame(fire, o_, 0.34f, 0.58f), Flame(fire, o_, 0.32f, 0.66f), Flame(fire, g_, 0.34f, 0.62f), Flame(fire, g_, 0.20f, 0.40f), Flame(fire, new Color(1f, 0.91f, 0.55f), 0.19f, 0.38f) }; float[] side = { 0f, -0.20f, 0.19f, 0.02f, -0.16f, 0.01f }; for (int i = 0; i < tongue.Length; i++) tongue[i].GetComponent<Renderer>().sharedMaterial.renderQueue = 3001 + i; var shine = fx.Glow(set.transform, Color.black, 4.6f); var lamp = new Lamp { pos = O(0f, 1.1f, 0f), reach = 14f, color = new Color(1f, 0.66f, 0.32f) }; outLamps.Add(lamp);
            // The log they sit on, and the forest folk.
            { var g = new Soup(); Limb(g, O(-2.0f, 0.12f, 2.05f), O(0.25f, 0.12f, 2.05f), 0.25f, 0.22f, 20, 10); var seat = Piece("Seat", g.Bake("Seat"), still); seat.SetParent(set.transform, true); }
            Person Folk(int who, float x, float z) { var p = NewPerson(who); p.root.SetParent(set.transform, true); p.pos = O(x, 0f, z); p.yaw = Bearing(p.pos, mid); p.Place(); ShowPerson(p, true); p.rig?.Play("Idle", 0f); return p; }
            var mama = Folk(Granny, -2.1f, 0.75f); var sprout = Folk(Sprout, 1.95f, 0.45f); var kib = Folk(Elder, -1.95f, -1.25f); var bowl = Spawn("SeaMossBowl", mid, Quaternion.identity, 1f, WreckMat); var hers = Spawn("SeaMossBowl", mid, Quaternion.identity, 1f, WreckMat); foreach (var b in new[] { bowl, hers }) if (b != null) b.transform.SetParent(set.transform, true); if (Toon.On) Toon.InkAll(set.transform, Toon.Bare); foreach (var q in tongue) foreach (var m in q.GetComponentsInChildren<Renderer>()) if (m.sharedMaterials.Length > 1) m.sharedMaterials = new[] { m.sharedMaterials[0] };
            var sound = set.AddComponent<AudioSource>(); sound.clip = Resources.Load<AudioClip>("Sfx/Campfire"); sound.loop = true; sound.volume = 0f; if (sound.clip != null && !fx.Quiet && GameState.Data.settings.sfx) sound.Play();
            var red = fx.Glow(set.transform, Color.black, 4.2f); red.enabled = false; armWalk?.Show(this, Gun.None, Gun.None); kinNotes.Clear(); Hums(HumFrom, 7, 7, 4.8f, 0.17f, 1, 2, 3); int say = 0; bool lit = false, wind = false, up = false;
            film = new Film { time = Long, end = () => { kinNotes.Clear(); GunChanged(false); outLamps.Remove(lamp); plants.Hide(new Vector2(mid.x, mid.z), 9f, false); nyxView.localScale = Vector3.one; SceneOver(set, backAt, backYaw, 4); }, step = (t, dt) =>
            {
                void Line(int n, float at, string who, string text) { if (dt > 0f && say == n && t > at) { say++; Say(who, text); } } float T = Time.time; foreach (var p in folk) ShowPerson(p, false);
                // The fire burns; when the wind turns the flames lean over.
                float lean = S(33.4f, 34.2f, t) * (1f - S(39f, 41f, t)), glow = 0.86f + 0.09f * Mathf.Sin(T * 9f) + 0.05f * Mathf.Sin(T * 23f); Vector3 eye = cam.transform.position - fire.position; eye.y = 0f; fire.rotation = Quaternion.LookRotation(eye.sqrMagnitude > 0.01f ? -eye : f); for (int i = 0; i < tongue.Length; i++) { float w = Mathf.Sin(T * (7f + 1.3f * i) + i * 2f); tongue[i].localPosition = new Vector3(side[i], 0f, -0.05f - 0.02f * i); tongue[i].localScale = new Vector3(1f - 0.07f * w, 1f + 0.11f * w - 0.22f * lean, 1f); tongue[i].localRotation = Quaternion.Euler(0f, 0f, 5f * Mathf.Sin(T * (3.1f + i)) - 26f * lean); }
                shine.transform.SetPositionAndRotation(fire.position + Vector3.up * 0.5f, cam.transform.rotation); LevelFx.SetGlow(shine, new Color(0.55f, 0.27f, 0.08f) * 0.62f * glow); lamp.power = 0.7f * glow; sound.volume = 0.5f * fx.volume * S(0f, 1.2f, t) * (1f - S(Long - 2.2f, Long - 0.6f, t)); if (dt > 0f && Mathf.Repeat(t, 0.22f) < dt) fx.Mote(fire.position + new Vector3(Random.Range(-0.2f, 0.2f), 0.9f, Random.Range(-0.2f, 0.2f)), new Vector3(Random.Range(-0.2f, 0.2f), 1.1f, 0f) + r * 1.4f * lean, new Color(1f, 0.6f, 0.2f), 0.09f, 1.5f);
                // Flex on the log with his bowl, Nyx low over the ground beside him, both with their backs to the tree.
                float go = S(Turn, Turn + 1.7f, t), rise = S(46.3f, 48.6f, t); Vector3 fAt = O(-0.95f, 0f, 1.98f), nAt = O(0.98f, 0.52f + 0.03f * Mathf.Sin(T * 1.6f), 2.0f); walk.Position = fAt; float fYaw = ahead + 180f + 16f * S(25.6f, 26.6f, t) * -1f * (1f - S(31.8f, 32.8f, t)) - 168f * go, nYaw = ahead + 180f - 26f * S(11.6f, 12.6f, t) * (1f - S(16.4f, 17.6f, t)) + 52f * S(27.6f, 29.2f, t) * (1f - S(32.6f, 34f, t)) + 176f * go; bodyYaw = fYaw;
                flexView.SetPositionAndRotation(fAt + Vector3.up * 0.06f, Quaternion.Euler(0f, fYaw, 0f)); flexRig?.Play("Ride", 0.2f, 0.5f); nAt += Vector3.up * 5.5f * rise * rise + (f * 7f - r * 1.3f) * rise * rise; nyxView.SetPositionAndRotation(nAt, Quaternion.Euler(-16f * rise + 7f * S(17f, 18f, t) * (1f - S(27f, 28f, t)), nYaw, 0f)); nyxRig?.Play(rise > 0.02f ? "Fly" : "Hover", 0.3f, rise > 0.02f ? 1.3f : 0.55f); sceneLook = fAt; if (dt > 0f && !up && rise > 0f) { up = true; fx.Play("Flap", 0.9f); }
                // The bowl goes from her hands into his, then up to his mouth and down again.
                Vector3 Hand(Vector3 p, float yaw, float h, float far) => p + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, h, far); float give = S(1.9f, 3.1f, t), sip = S(4.6f, 5.2f, t) * (1f - S(6.0f, 6.6f, t)) + S(36.0f, 36.8f, t) * (1f - S(41.4f, 42f, t)), tilt = -28f * sip; if (bowl != null) { bowl.transform.localScale = Vector3.one * 0.40f; bowl.transform.SetPositionAndRotation(Vector3.Lerp(Hand(mama.pos, mama.yaw, 0.72f, 0.5f), Hand(fAt, fYaw, 0.94f + 0.27f * sip, 0.50f - 0.08f * sip), give) + Vector3.up * 0.25f * Mathf.Sin(give * Mathf.PI), Quaternion.Euler(0f, fYaw, 0f) * Quaternion.Euler(tilt, 0f, 0f)); if (rise > 0f) bowl.SetActive(t < 47.5f); } if (dt > 0f && t > 5.9f && t - dt <= 5.9f) fx.Play("Pop", 0.25f);
                mama.yaw = t < 3.4f ? Bearing(mama.pos, fAt) : t < 10.8f ? Mathf.LerpAngle(Bearing(mama.pos, fAt), Bearing(mama.pos, mid), S(8f, 9f, t)) : Mathf.LerpAngle(Bearing(mama.pos, mid), Bearing(mama.pos, Tree), S(40.0f, 40.7f, t) * (1f - S(41.7f, 41.95f, t))); mama.rig?.Play(t > 0.9f && t < 2.6f ? "Talk" : "Idle", 0.2f); mama.Place(); if (hers != null) { hers.SetActive(t > 9.5f); hers.transform.localScale = Vector3.one * 0.40f; hers.transform.SetPositionAndRotation(Hand(mama.pos, mama.yaw, 0.70f + 0.14f * S(41.9f, 42.1f, t), 0.5f), Quaternion.Euler(0f, mama.yaw, 0f)); }
                sprout.yaw = Mathf.LerpAngle(Bearing(sprout.pos, mid), Bearing(sprout.pos, nAt), S(9.4f, 10.4f, t)); sprout.rig?.Play(t > 12.4f && t < 14.2f ? "Talk" : "Idle", 0.2f); sprout.Place(); kib.yaw = Mathf.LerpAngle(Bearing(kib.pos, mid), Bearing(kib.pos, nAt), S(14.4f, 15f, t)); kib.rig?.Play("Idle", 0.2f); kib.Place();
                Line(0, 0.9f, "Mama Cocha", "Sea moss, baby."); Line(1, 6.5f, "Flex", "Two out of... no. Nine. Nine out of ten."); Line(2, 12.4f, "Little Sprout", "Where's YOUR mama?"); Line(3, 18.4f, "Nyx", "I was late. When I hatched, they had already left."); Line(4, 23.0f, "Nyx", "I'm a slow egg."); Line(5, 26.8f, "Flex", "I'd have waited."); Line(6, 30.6f, "Nyx", "...Okay."); Line(7, 37.4f, "Nyx", "Nice humming, Flex."); Line(8, 40.0f, "Flex", "...That's not me.");
                if (dt > 0f) { if (t > 15f && t < 28f && !(t > 24.2f && t < 25.4f) && Mathf.Repeat(t, 0.3f) < dt) nyxRig?.Face("Sad", 0.8f); if (!wind && t > 33.2f) { wind = true; fx.Play("Wind", 0.5f); } } SingAt(t, dt);
                // At the very top a small red light.
                { float k = S(44.4f, 44.9f, t) * (0.8f + 0.2f * Mathf.Sin(T * 5f)); red.enabled = k > 0f; if (red.enabled) { Vector3 c = cam.transform.position; red.transform.SetPositionAndRotation(c + (Tree + Vector3.up * 65f - c).normalized * 60f, cam.transform.rotation); LevelFx.SetGlow(red, new Color(1f, 0.16f, 0.12f) * k); if (!lit && dt > 0f) { lit = true; fx.Play("Boom", 0.4f); } } }
                if (t < 4.4f) { float k = S(0f, 4.4f, t); Cut(O(1.0f - 0.7f * k, 2.5f, -6.9f + 0.6f * k), O(-0.05f, 1.45f, 0.6f), 46f, 1.42f); }
                else if (t < 10.4f) Cut(O(-0.75f, 1.45f, -1.2f + 0.05f * (t - 4.4f)), O(-1.0f, 1.2f, 2f), 36f, 1.25f);
                else if (t < 14.5f) Cut(O(0.55f, 1.5f, -2.3f), O(1.5f, 0.85f, 1.2f), 38f, 1.25f);
                else if (t < 17.4f) { float k = S(14.5f, 17.4f, t); Cut(O(0.25f, 2.2f, -6.3f + 0.3f * k), O(-0.05f, 1.35f, 0.6f), 46f, 1.46f); }
                else if (t < 26.0f) { float k = S(17.4f, 26f, t); Cut(O(1.45f - 0.1f * k, 1.2f, -1.2f + 0.45f * k), nAt + Vector3.up * 0.35f, 34f, 1.2f); }
                else if (t < 33.2f) { float k = S(26f, 33.2f, t); Cut(O(0.02f, 1.75f, -2.4f + 0.3f * k), O(0.0f, 1.15f, 2f), 38f, 1.5f); }
                else if (t < 40.0f) { float k = S(33.2f, 40f, t); Shot(O(0f, 1.35f, -5.4f), O(0f, 2.3f + 0.3f * k, 2f), cam.aspect < 1f ? 52f : 40f); }
                else if (t < Turn) Cut(O(-1.0f, 1.5f, -2.6f), O(-1.45f, 1.1f, 1.4f), 38f, 1.45f);
                else { float k = S(Turn + 1.2f, 45.2f, t); Shot(O(0.1f, 1.9f, -3.3f + 1.2f * k), Vector3.Lerp(O(0f, 1.9f, 3f), Tree + Vector3.up * 50f, k), Mathf.Lerp(52f, 24f, S(44.6f, 46.2f, t)) + 14f * rise); }
                filmFlash = 0f;
            } }; film.step(0f, 0f);
        }
        /// <summary>The test button and the picture tour: the scene alone; afterwards he stands at level 4's far doors.</summary>
        void CampTest() { if (place != Place.Out) LeaveInside(); Vector3 at = woodsOut.Spot(0f, 0f, -6.5f); at.y = land.Height(at.x, at.z); StandAt(at, woodsOut.yaw + 180f); Hush(); FilmCamp(at, woodsOut.yaw + 180f); }
    }
}
