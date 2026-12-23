using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// How the test version is won: each of the four alien camps guards a moon seed and the first Light Drop gives the fifth. Flex carries them to
    /// the five sockets round the Moon Tree on Old Mossback's back. The fifth wakes him; then comes the "You did it" page.
    /// Later the seeds move to their real homes in the five big areas.
    /// </summary>
    public partial class RealmLevel
    {
        class Seed { public int i; public Vector3 pos; public Transform view, beam; public float t; }
        readonly List<Seed> seeds = new List<Seed>(); readonly List<Vector3> sockets = new List<Vector3>(); Material seedMat, blossomMat; Transform mossback; readonly Transform[] eyes = new Transform[2]; bool results; float scene, placeWait; static readonly Color SeedGold = new Color(1f, 0.86f, 0.5f);
        bool Has(int i) => (save.seedsFound & 1 << i) != 0; bool Placed(int i) => (save.seedsPlaced & 1 << i) != 0; static int Count(int bits) { int n = 0; for (; bits != 0; bits &= bits - 1) n++; return n; }
        int Carried => Count(save.seedsFound) - Count(save.seedsPlaced);

        void SetUpSeeds()
        {
            Material Glow(Color c, Color e) { var m = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); m.color = c; m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", e); return m; }
            seedMat = Glow(new Color(1f, 0.93f, 0.72f), new Color(1.5f, 1.2f, 0.62f)); blossomMat = Glow(new Color(1f, 0.75f, 0.85f), new Color(1.3f, 0.75f, 0.95f)); foreach (var p in map.props) if (p.name == "Socket") sockets.Add(new Vector3(p.x, p.y, p.z));
            foreach (Transform c in transform) if (c.name == "Mossback") mossback = c;
            for (int i = 0; i < posts.Count; i++) if ((save.campsBeaten & 1 << i) != 0) { posts[i].away = 99999f; posts[i].up = 1f; if (!Has(i)) ShowSeed(i, posts[i].at + Vector3.up * 1.2f); }
            if (save.dropsWon > 0 && !Has(4)) ShowSeed(4, dropAt + new Vector3(-4.5f, 1.2f, -3f)); for (int i = 0; i < 5; i++) if (Placed(i)) DressSocket(i, false); if (save.awake) OpenEyes(1f);
        }

        void CampBeaten(int i)
        {
            if ((save.campsBeaten & 1 << i) != 0) return; save.campsBeaten |= 1 << i; posts[i].away = 99999f; GameState.MarkDirty(); fx.Play("LevelClear", 0.8f); Big("Camp beaten!"); if (!Has(i)) ShowSeed(i, posts[i].at + Vector3.up * 1.2f); tip = "They left a moon seed. Pick it up on foot"; tipT = 5f;
        }

        void ShowSeed(int i, Vector3 at)
        {
            foreach (var s in seeds) if (s.i == i) return; at.y = Mathf.Max(solids.Floor(at.x, at.z, at.y + 2f), 0.2f) + 1.3f; var v = new GameObject("Moon seed").transform; v.SetParent(transform, false); v.position = at; var ball = Piece("Seed", Hub.HubArt.LowSphere(10, 6), seedMat); ball.SetParent(v, false); ball.localScale = new Vector3(0.62f, 0.86f, 0.62f);
            for (int k = 0; k < 3; k++) { var leaf = Piece("Leaf", Hub.HubArt.LowSphere(), blossomMat); leaf.SetParent(v, false); leaf.localRotation = Quaternion.Euler(0f, k * 120f, 0f); leaf.localPosition = leaf.localRotation * new Vector3(0f, -0.36f, 0.24f); leaf.localScale = new Vector3(0.2f, 0.1f, 0.42f); } fx.Glow(v, SeedGold * 0.8f, 3.2f);
            var b = Beam("Seed light", 1.2f, 90f, SeedGold, out _); b.position = at - Vector3.up * 1.5f; seeds.Add(new Seed { i = i, pos = at, view = v, beam = b }); fx.Burst(at, SeedGold, 40, 4f, 0.4f, 1f);
        }

        void StepSeeds(float dt)
        {
            bool foot = mode == Mode.Walk; Vector3 me = Me + Vector3.up * (foot ? 0.9f : 0f);
            for (int i = seeds.Count - 1; i >= 0; i--)
            {
                var s = seeds[i]; s.t += dt; s.view.SetPositionAndRotation(s.pos + Vector3.up * Mathf.Sin(s.t * 1.8f) * 0.18f, Quaternion.Euler(0f, s.t * 50f, 8f)); float eye = Vector3.Distance(s.pos, cam.transform.position), wide = Mathf.Max(0.5f, eye * 0.011f); s.beam.localScale = new Vector3(wide, 90f, wide); s.beam.GetComponent<Renderer>().sharedMaterial.SetFloat("_Power", Mathf.Lerp(0.3f, 1f, eye / 80f));
                float d = Vector3.Distance(s.pos, me); if (!foot) { if (mode == Mode.Fly && d < 9f && toastT <= 0f) Toast("Land to pick up the moon seed"); continue; } if (d > 2.1f) continue;
                save.seedsFound |= 1 << s.i; SaveNear(s.pos); GameState.Save(); fx.Play("LevelClear", 0.9f); fx.Burst(s.pos, SeedGold, 60, 5f, 0.45f, 1.1f); nyxRig?.Face("Happy", 1.5f); Destroy(s.view.gameObject); Destroy(s.beam.gameObject); seeds.RemoveAt(i); int n = Count(save.seedsFound); Big(n < 5 ? "Moon seed " + n + " of 5" : "All 5 moon seeds!"); tip = n < 5 ? "Take it to the Moon Tree any time, or find the next one" : "Take them to the Moon Tree, in the middle of the lake"; tipT = 5f;
            }
            if (placeWait > 0f) placeWait -= dt; if (!foot || Carried == 0 || placeWait > 0f) return;
            for (int k = 0; k < sockets.Count && k < 5; k++)
            {
                if (SocketFull(k) || Vector3.Distance(sockets[k], me) > 3.4f) continue; int which = -1; for (int i = 0; i < 5; i++) if (Has(i) && !Placed(i)) which = i; if (which < 0) return;
                save.seedsPlaced |= 1 << which; placeWait = 0.7f; DressSocket(Count(save.seedsPlaced) - 1, true, k); GameState.Save(); int n = Count(save.seedsPlaced); fx.Play("Chime", 1f); fx.Play("LevelClear", 0.6f); shake = 0.5f; if (n < 5) { Big(n + " of 5 in place"); Toast("The Moon Tree blooms"); } else StartScene(); return;
            }
        }
        /// <summary>Your place is saved at the lantern nearest to the seed, so losing every heart never sends you far back.</summary>
        void SaveNear(Vector3 at) { int k = -1; float best = 1e9f; for (int i = 0; i < lanterns.Count; i++) { var a = lanterns[i].area; float d = Vector3.Distance(at, new Vector3(a.lx, a.ly, a.lz)); if (d < best) { best = d; k = i; } } if (k < 0) return; save.lantern = k; var l = lanterns[k]; if (!l.lit) { l.lit = true; l.light?.SetActive(true); save.lit.Add(l.area.name); } }
        readonly bool[] full = new bool[5]; bool SocketFull(int k) => full[k];

        /// <summary>A seed glows in its socket, light runs up to the tree, and one part of the tree blooms.</summary>
        void DressSocket(int n, bool loud, int k = -1)
        {
            if (k < 0) for (int i = 0; i < 5; i++) if (!full[i]) { k = i; break; } if (k < 0 || k >= sockets.Count || full[k]) return; full[k] = true; Vector3 at = sockets[k]; var ball = Piece("Seed in socket", Hub.HubArt.LowSphere(10, 6), seedMat); ball.position = at + Vector3.up * 1.5f; ball.localScale = new Vector3(0.7f, 0.95f, 0.7f); fx.Glow(ball, SeedGold * 0.7f, 4.5f);
            var b = Beam("Socket light", 0.55f, 70f, SeedGold, out var look); look.sharedMaterial.SetFloat("_Power", 0.55f); b.position = at; var r = new System.Random(40 + k); float R(float a, float c) => a + (c - a) * (float)r.NextDouble(); Vector3 mid = new Vector3(0f, at.y, 0f), side = at - mid; side.y = 0f; float turn = Mathf.Atan2(side.x, side.z);
            var verts = new List<CombineInstance>(); var m = Hub.HubArt.LowSphere(6, 3); for (int i = 0; i < 95; i++) { float a = turn + R(-0.62f, 0.62f), up = R(-0.35f, 1f), q = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up * 0.8f)) * 32.5f; verts.Add(new CombineInstance { mesh = m, transform = Matrix4x4.TRS(mid + new Vector3(Mathf.Sin(a) * q, 39f + up * 21f, Mathf.Cos(a) * q), Quaternion.identity, Vector3.one * R(1.2f, 2.7f)) }); }
            var bloom = new Mesh { name = "Bloom" }; bloom.CombineMeshes(verts.ToArray(), true, true); Piece("Blossom", bloom, blossomMat); if (loud) { fx.Burst(at + Vector3.up * 1.5f, SeedGold, 60, 6f, 0.5f, 1.3f); fx.Burst(at * 0.6f + Vector3.up * 14f, new Color(1f, 0.75f, 0.9f), 50, 9f, 0.8f, 1.8f); }
        }

        // ---------------------------------------------------------------- Old Mossback wakes

        void StartScene() { scene = 0.001f; save.awake = true; GameState.Save(); fx.StopMusic(1f); fx.Play("Boom", 1f); shake = 3f; greys.Recall(DropGroup); }
        void OpenEyes(float k)
        {
            for (int s = 0; s < 2; s++)
            {
                if (eyes[s] == null)
                {
                    float x = s == 0 ? -1f : 1f; var e = eyes[s] = new GameObject("Mossback's eye").transform; e.SetParent(transform, false); e.SetPositionAndRotation(new Vector3(x * 18.6f, 5.4f, -214f), Quaternion.Euler(0f, x * 142f, 0f)); var white = Piece("Eye", Hub.HubArt.LowSphere(14, 8), seedMat); white.SetParent(e, false); white.localScale = new Vector3(8.4f, 6.6f, 4.6f); var dark = new Material(Resources.Load<Material>("ShaderKeep/Lit")); dark.color = new Color(0.08f, 0.13f, 0.1f); dark.SetColor("_BaseColor", dark.color); var pupil = Piece("Pupil", Hub.HubArt.LowSphere(12, 6), dark); var amber = new Material(blossomMat); amber.color = new Color(1f, 0.55f, 0.12f); amber.SetColor("_BaseColor", amber.color); amber.SetColor("_EmissionColor", new Color(0.75f, 0.3f, 0.03f)); var iris = Piece("Iris", Hub.HubArt.LowSphere(14, 6), amber); iris.SetParent(e, false); iris.localPosition = new Vector3(0f, -0.1f, 1.25f); iris.localScale = new Vector3(5.2f, 5.4f, 2.6f); pupil.SetParent(e, false); pupil.localPosition = new Vector3(0f, -0.1f, 2.1f); pupil.localScale = new Vector3(2.2f, 3.9f, 1.5f); var shine = Piece("Shine", Hub.HubArt.LowSphere(), seedMat); shine.SetParent(e, false); shine.localPosition = new Vector3(0.8f, 1.2f, 2.65f); shine.localScale = Vector3.one * 0.9f;
                }
                eyes[s].localScale = new Vector3(1f, Mathf.Max(0.02f, k), 1f);
            }
        }
        Vector3 sceneLook; const float SceneLong = 10.5f; int rumble;
        void StepScene(float dt)
        {
            scene += dt; if (shake > 0f) shake -= dt; float open = scene < 4.6f ? 0f : scene < 5.6f ? Mathf.SmoothStep(0f, 0.55f, scene - 4.6f) : scene < 6.1f ? Mathf.Lerp(0.55f, 0.1f, (scene - 5.6f) * 2f) : Mathf.SmoothStep(0.1f, 1f, (scene - 6.1f) * 1.4f); OpenEyes(open);
            int beat = Mathf.FloorToInt(scene / 1.5f); if (beat != rumble) { rumble = beat; if (scene < 7f) { fx.Play("Boom", 0.55f, 0.15f); shake = Mathf.Max(shake, 0.9f); } if (beat == 3) fx.PlayMusic("BoltsLullaby", 1f); }
            if (mossback != null) { var p = mossback.position; p.y = 0.35f * Mathf.Sin(scene * 1.1f) * Mathf.Clamp01(scene - 1f); mossback.position = p; }
            Vector3 at, look; if (scene < 2.6f) { float a = scene * 0.12f; at = new Vector3(Mathf.Sin(a) * 60f, 62f, -Mathf.Cos(a) * 60f); look = new Vector3(0f, 66f, 0f); } else { float k = Mathf.SmoothStep(0f, 1f, (scene - 2.6f) / 7f); at = Vector3.Lerp(new Vector3(46f, 17f, -262f), new Vector3(31f, 9f, -240f), k); look = Vector3.Lerp(new Vector3(9f, 9f, -206f), new Vector3(15f, 5.6f, -213f), k); } sceneLook = look;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam.aspect < 1f ? 58f : 46f, 3f * dt); cam.transform.SetPositionAndRotation(at + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 57f), Mathf.Sin(Time.time * 49f + 1f), 0f) * 0.22f * Mathf.Min(shake, 1f) : Vector3.zero), Quaternion.LookRotation(look - at)); if (scene < SceneLong) return;
            scene = 0f; results = true; if (mossback != null) { var p = mossback.position; p.y = 0f; mossback.position = p; } fx.Play("LevelClear", 1f); BotNote("WON"); GameState.Save();
        }

        // ---------------------------------------------------------------- screen

        void SeedSlots()
        {
            for (int i = 0; i < 5; i++) { bool set = i < Count(save.seedsPlaced), got = i < Count(save.seedsFound); float x = 25f + i * 23f, y = Top + 47f; if (got) TouchHud.Disc(x, y, 10.5f, new Color(1f, 0.85f, 0.45f, set ? 0.55f : 0.25f + 0.15f * Mathf.Sin(Time.time * 4f)), Color.clear); TouchHud.Disc(x, y, 8.5f, set ? new Color(1f, 0.72f, 0.2f, 1f) : got ? new Color(1f, 0.95f, 0.72f, 1f) : new Color(0.2f, 0.27f, 0.36f, 0.7f), new Color(1f, 1f, 1f, 0.85f)); }
            GUI.color = Color.white; if (!save.awake) { int n = Count(save.seedsFound), p = Count(save.seedsPlaced); Label(new Rect(16f, Top + 60f, 260f, 20f), n == 5 ? $"To the Moon Tree: {p} of 5 placed" : $"Find 5 moon seeds: {n} of 5", new GUIStyle(small) { fontSize = 12 }, new Color(1f, 0.95f, 0.78f)); }
        }
        void SeedSigns(Vector3 me, float w, float h)
        {
            var c = new Color(0.86f, 0.62f, 0.2f, 0.95f); Seed near = null; float best = 9999f; foreach (var s in seeds) { float d = Vector3.Distance(s.pos, me); if (d < best) { best = d; near = s; } } if (near != null) Sign(near.pos, me, c, -1, "*", w, h);
            if (!save.awake && Carried > 0 && (Count(save.seedsFound) == 5 || near == null && new Vector2(me.x, me.z).magnitude < 260f)) { Vector3 at = new Vector3(0f, 60f, 0f); best = 9999f; if (mode == Mode.Walk && me.y > 30f && new Vector2(me.x, me.z).magnitude < 60f) for (int k = 0; k < sockets.Count; k++) if (!full[k]) { float d = Vector3.Distance(sockets[k], me); if (d < best) { best = d; at = sockets[k] + Vector3.up * 2f; } } if (best < 9998f || new Vector2(me.x, me.z).magnitude > 45f) Sign(at, me, c, -1, "*", w, h, 3f); }
        }
        void SceneHud(float w, float h) { GUI.color = Color.black; GUI.DrawTexture(new Rect(0f, 0f, w, h * 0.07f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0f, h * 0.93f, w, h * 0.08f), Texture2D.whiteTexture); GUI.color = Color.white; if (scene > 6.6f) { big.fontSize = 30; Label(new Rect(0f, h * 0.76f, w, 44f), "Old Mossback is awake", big, new Color(1f, 0.95f, 0.8f), Mathf.Clamp01((scene - 6.6f) * 1.5f)); } }

        void ResultsPage(float w, float h)
        {
            GUI.color = new Color(0.02f, 0.05f, 0.1f, 0.72f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool flat = h < 620f; float x = w * 0.5f, y = flat ? 8f : Mathf.Max(20f, h * 0.5f - 285f); big.fontSize = 40; Label(new Rect(0f, y, w, 50f), "You did it!", big, new Color(1f, 0.86f, 0.45f)); y += 54f; Label(new Rect(20f, y, w - 40f, 26f), "Old Mossback is awake", mid, new Color(0.85f, 0.97f, 1f)); y += 50f;
            void Line(string a, string b) { var l = new GUIStyle(mid) { alignment = TextAnchor.MiddleLeft }; var r = new GUIStyle(mid) { alignment = TextAnchor.MiddleRight }; Label(new Rect(x - 145f, y, 290f, 28f), a, l, Color.white); Label(new Rect(x - 145f, y, 290f, 28f), b, r, new Color(1f, 0.92f, 0.65f)); y += flat ? 30f : 33f; }
            int t = (int)save.runTime; Line("Time", $"{t / 60}:{t % 60:00}"); Line("Aliens beaten", save.aliens.ToString()); Line("Supply ships shot down", save.ships.ToString()); Line("Creatures beaten", save.creatures.ToString()); Line("Chests found", Count(save.chests) + " of " + chests.Count); Line("Frogs freed", Count(save.frogs) + " of 3"); Line("Ring race", save.raceMedal > 0 ? $"{Medals[save.raceMedal]}, {save.raceBest:0.0} s" : "not yet"); Line("Moths", save.runMoths.ToString()); Line("Hearts lost", save.heartsLost.ToString()); Line("Areas found", save.seen.Count + " of " + map.areas.Length); y += flat ? 12f : 18f; float bx = flat ? x - 280f : x;
            if (Btn(bx, y, "Play again", new Color(0.27f, 0.7f, 0.4f))) { NewRun(); GameState.Save(); SceneManager.LoadScene(SceneManager.GetActiveScene().name); } if (flat) bx += 280f; else y += 58f;
            if (Btn(bx, y, "Keep exploring", new Color(0.25f, 0.5f, 0.9f))) { results = false; fx.PlayMusic("AncientForest", 1f); camPos = WalkCameraWant(); } if (flat) bx += 280f; else y += 58f; if (WebPilot.Active && Btn(bx, y, "Start page", new Color(0.4f, 0.45f, 0.55f))) SceneManager.LoadScene(WebPilot.MenuScene);
        }
    }
}
