using System.Collections.Generic;
using FlexNyx.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FlexNyx.Gameplay.Realm
{
    /// <summary>
    /// The beginning and the end. Beginning: Nyx points at the ship that took the forest's moths. End: the ship falls apart, Flex and Nyx fly home in
    /// the middle of the swarm, colour runs back through the forest, Old Mossback opens his eyes, and the results page. Also draws the swarm.
    /// </summary>
    public partial class RealmLevel
    {
        Material seedMat, blossomMat; Transform mossback; readonly Transform[] eyes = new Transform[2]; bool results; float scene; static int Count(int bits) { int n = 0; for (; bits != 0; bits &= bits - 1) n++; return n; }

        void SetUpHome()
        {
            Material Glow(Color c, Color e) { var m = new Material(Resources.Load<Material>("ShaderKeep/LitGlow")); m.color = c; m.SetColor("_BaseColor", c); m.SetColor("_EmissionColor", e); return m; }
            seedMat = Glow(new Color(1f, 0.93f, 0.72f), new Color(1.5f, 1.2f, 0.62f)); blossomMat = Glow(new Color(1f, 0.75f, 0.85f), new Color(1.3f, 0.75f, 0.95f)); foreach (Transform c in transform) if (c.name == "Mossback") mossback = c;
            for (int i = 0; i < posts.Count; i++) if ((save.campsBeaten & 1 << i) != 0) { posts[i].away = 99999f; posts[i].up = 1f; } if (save.awake) { OpenEyes(1f); Bloom(); } Pale(save.awake ? 0f : PaleStart, -100f); RealmPlants.Get(props, "Moth", out mothMesh, out mothLocal); goalIcons = Resources.Load<Texture2D>("Realm/GoalIcons"); toldReady = save.shipDown;
        }

        // ---------------------------------------------------------------- the forest without its moths is a little pale

        const float PaleStart = 0.44f; void Pale(float how, float back) => Shader.SetGlobalVector("_RealmFade", new Vector4(how, back, 60f, -360f));

        Transform bloom;
        /// <summary>The Moon Tree in the middle of the lake flowers when the moths are home.</summary>
        void Bloom()
        {
            if (bloom != null) return; var r = new System.Random(40); float R(float a, float c) => a + (c - a) * (float)r.NextDouble(); var m = Hub.HubArt.LowSphere(6, 3); var parts = new CombineInstance[430]; for (int i = 0; i < parts.Length; i++) { float a = R(0f, 6.283f), up = R(-0.35f, 1f), q = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up * 0.8f)) * 32.5f; parts[i] = new CombineInstance { mesh = m, transform = Matrix4x4.TRS(new Vector3(Mathf.Sin(a) * q, 81.3f + up * 21f, Mathf.Cos(a) * q), Quaternion.identity, Vector3.one * R(1.2f, 2.7f)) }; } var all = new Mesh { name = "Bloom", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; all.CombineMeshes(parts, true, true); bloom = Piece("Blossom", all, blossomMat);
        }

        // ---------------------------------------------------------------- the first seconds

        bool introDone;
        void StepIntro()
        {
            if (introDone || save.welcomed || save.runTime > 30f || bot) { introDone = true; return; } if (playT < 1.4f || black > 0f) return; introDone = true; fx.Play("Beam", 0.5f);
            Glance(new Vector3(6f, ShipHigh + 19f, -426f), () => ShipAt - Vector3.up * 5f, 10.5f, ""); Say("Nyx", "Do you see how pale the forest is? The Greys took our moths. Every last one."); Say("Nyx", "They're up there, in that ship."); Say("Flex", "Then that's where we're going.");
        }
        bool toldHow; void StepHow() { if (toldHow || !save.welcomed || Talking || fightT > 0f || place != Place.Out || save.campsBeaten != 0) { if (save.campsBeaten != 0) toldHow = true; return; } toldHow = true; Say("Nyx", "First that shield has to go. And let's ask around. The trees here know everything."); Say("Flex", "Trees don't talk, Nyx."); tip = "Tap the pause button to see your objectives"; tipT = 7f; }

        void CampBeaten(int i) { if ((save.campsBeaten & 1 << i) != 0) return; save.campsBeaten |= 1 << i; posts[i].away = 99999f; SaveNear(posts[i].at); GameState.Save(); fx.Play("LevelClear", 0.8f); Big("Camp beaten!"); campLook = 1.6f; }
        float campLook; void StepCampLook(float dt) { if (campLook <= 0f || mode == Mode.Rescue || mode == Mode.Mounting || mode == Mode.Landing) return; campLook -= dt; if (campLook <= 0f) ShieldWeaker(); }
        /// <summary>Your place is saved at the lantern nearest to where something important happened.</summary>
        void SaveNear(Vector3 at) { int k = -1; float best = 1e9f; for (int i = 0; i < lanterns.Count; i++) { var a = lanterns[i].area; float d = Vector3.Distance(at, new Vector3(a.lx, a.ly, a.lz)); if (d < best) { best = d; k = i; } } if (k < 0) return; save.lantern = k; var l = lanterns[k]; if (!l.lit) { l.lit = true; l.light?.SetActive(true); save.lit.Add(l.area.name); } }

        // ---------------------------------------------------------------- the swarm

        Mesh mothMesh; Matrix4x4 mothLocal; bool swarmOn; int swarmCount; Vector3 swarmAt; float swarmWide = 5f; readonly Matrix4x4[] swarmM = new Matrix4x4[360];
        void DrawSwarm(float dt)
        {
            if (mothMesh == null) return; if (swarmOn && place == Place.Ship) { Vector3 want = Me + Vector3.up * 3f; swarmAt = (swarmAt - want).sqrMagnitude > 1600f ? want : Vector3.Lerp(swarmAt, want, 1f - Mathf.Exp(-1.6f * dt)); swarmWide = 6f; }
            int n = swarmOn ? Mathf.Min(swarmCount, swarmM.Length) : 0; if (n > 0) SendMoths(n, swarmAt, swarmWide, swarmWide * 0.55f, place == Place.Ship ? 0.42f : 0.62f, 0);
            if (place != Place.Ship) return; int per = 26; foreach (var t in tanks) if (!t.open && (t.pos - Me).sqrMagnitude < 55f * 55f) SendMoths(per, t.pos + Vector3.up * 3.8f, 1.2f, 2.3f, 0.36f, (int)t.pos.z);
        }
        void SendMoths(int n, Vector3 c, float wide, float high, float size, int seed)
        {
            float t = Time.time; Vector3 eye = cam.transform.position; for (int i = 0; i < n; i++) { float k = Mathf.Repeat(i * 0.618f + seed * 0.37f, 1f), q = Mathf.Repeat(i * 0.367f + seed * 0.11f, 1f), sp = (0.7f + k) * (i % 2 == 0 ? 1f : -1f) * 1.5f, a = i * 2.4f + t * sp, r = wide * (0.35f + 0.75f * q); var p = c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(t * (0.9f + q) + i) * high, Mathf.Sin(a) * r); swarmM[i] = Matrix4x4.TRS(p, Quaternion.Euler(18f * Mathf.Sin(t * 9f + i), -a * Mathf.Rad2Deg + (sp > 0f ? 0f : 180f), 30f * Mathf.Sin(t * 13f + i * 1.7f)), new Vector3(0.35f + 0.65f * Mathf.Abs(Mathf.Sin(t * 11f + i)), 1f, 1f) * ((p - eye).sqrMagnitude < 26f ? 0f : size * (0.8f + 0.5f * k))) * mothLocal; }
            Graphics.RenderMeshInstanced(new RenderParams(still) { worldBounds = new Bounds(c, Vector3.one * 260f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, mothMesh, 0, swarmM, n);
        }

        // ---------------------------------------------------------------- flying home

        const float BreakEnds = 3.4f, FlyEnds = 13f, SceneEnds = 22f; Vector3 sceneLook; int rumble; bool shipGone;
        static readonly Vector3[] HomeWay = { new Vector3(56f, 9f, -360f), new Vector3(30f, 34f, -372f), new Vector3(-40f, 46f, -424f), new Vector3(-110f, 40f, -452f), new Vector3(-168f, 46f, -392f), new Vector3(-150f, 58f, -290f), new Vector3(-84f, 66f, -190f), new Vector3(-20f, 72f, -96f), new Vector3(30f, 76f, -46f) };
        static Vector3 OnWay(float u) { float f = Mathf.Clamp(u, 0f, 0.9999f) * (HomeWay.Length - 1); int i = (int)f; float t = f - i; Vector3 a = HomeWay[Mathf.Max(0, i - 1)], b = HomeWay[i], c = HomeWay[i + 1], d = HomeWay[Mathf.Min(HomeWay.Length - 1, i + 2)]; return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t); }

        void FlyHome() => Through(() =>
        {
            LeaveInside(); if (Clock > SunsetAt - 30f && Clock < SunriseAt + HalfTurn) MoveClock(SunriseAt + HalfTurn); save.awake = true; GameState.Save(); Hush(); scene = 0.001f; rumble = -1; shipGone = false; swarmOn = false; swarmCount = 360; fx.StopMusic(0.8f); greys.shots.ForEach(s => s.on = false); if (shipHull != null) { solids.Remove(shipHull); shipHull = null; }
            bubble.gameObject.SetActive(false); walk.Reset(new Vector3(30f, land.Height(30f, -396f), -396f), 0f); flexView.gameObject.SetActive(false); rider?.SetVisible(true); nyxView.position = HomeWay[0] + Vector3.down * 200f; land.Update(new Vector3(20f, 14f, -398f), true);
        });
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

        void StepScene(float dt)
        {
            float was = scene; scene += dt; if (shake > 0f) shake -= dt; bool At(float t) => was < t && scene >= t; Vector3 at, look; float back = Mathf.Lerp(-60f, 1000f, Mathf.Pow(Mathf.Clamp01((scene - 1.6f) / 14f), 1.5f)); Pale(PaleStart * (scene > 17f ? 0f : 1f), back); StepSmoke(dt);
            if (scene < BreakEnds)
            {
                // The ship comes apart, light bursting out of every seam.
                Vector3 s = new Vector3(60f, ShipFloor, -360f); if (Mathf.Repeat(scene, 0.32f) < dt) { Vector3 p = s + new Vector3(Random.Range(-13f, 13f), Random.Range(1f, 8f), Random.Range(-7f, -4f)); fx.Burst(p, new Color(1f, 0.7f, 0.35f), 26, 8f, 0.6f, 0.9f); Smoke(p, Vector3.up * 3f, 5f, 2.5f); fx.Play("Boom", 0.6f, 0.2f); shake = 0.7f; }
                float k = Mathf.Clamp01((scene - 1.4f) / 1.6f); cargoShip.SetPositionAndRotation(s + new Vector3(Mathf.Sin(scene * 40f) * 0.15f, -7f * k * k, 0f), Quaternion.Euler(-9f * k, ShipYaw, 13f * k)); if (At(1.5f)) { fx.Play("Shatter", 1f); fx.Play("LevelClear", 0.8f); fx.Burst(s + Vector3.up * 8f, new Color(0.85f, 0.75f, 1f), 160, 20f, 0.8f, 2.2f); swarmOn = true; shake = 1.4f; }
                swarmAt = Vector3.Lerp(s + Vector3.up * 6f, s + Vector3.up * 24f, Mathf.Clamp01((scene - 1.5f) / 1.9f)); swarmWide = Mathf.Lerp(3f, 14f, Mathf.Clamp01((scene - 1.5f) / 1.9f)); nyxView.position = HomeWay[0] + Vector3.down * 200f; at = new Vector3(24f, ShipFloor + 18f, -400f); look = s + Vector3.up * (5f + 9f * Mathf.Clamp01((scene - 1.4f) / 2f));
            }
            else if (scene < FlyEnds)
            {
                if (!shipGone) { shipGone = true; cargoShip.gameObject.SetActive(false); fx.PlayMusic("BoltsLullaby", 0.6f); fx.Play("Boom", 1f); for (int i = 0; i < 12; i++) Smoke(new Vector3(60f + Random.Range(-14f, 14f), ShipFloor + 2f, -360f + Random.Range(-8f, 8f)), Vector3.up * 2.5f, 6f, 3.5f); Say("Nyx", "Look down! The colour is coming back!"); Say("Flex", "Best cargo I ever stole."); }
                float u = (scene - BreakEnds) / (FlyEnds - BreakEnds); Vector3 p = OnWay(u), next = OnWay(u + 0.02f), dir = (next - p).normalized; float turn = Mathf.DeltaAngle(Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, Bearing(next, OnWay(u + 0.05f))); nyxView.SetPositionAndRotation(p, Quaternion.LookRotation(dir) * Quaternion.Euler(0f, 0f, -turn * 1.4f)); nyxRig?.Play("Fly", 0.2f, 1.3f); rider?.Play("Ride", 0.12f); swarmAt = Vector3.Lerp(swarmAt, p + dir * 3f + Vector3.up * 1.5f, 1f - Mathf.Exp(-3f * dt)); swarmWide = 13f;
                float swing = Mathf.Lerp(24f, -38f, u); at = p - Quaternion.Euler(0f, swing, 0f) * new Vector3(dir.x, 0f, dir.z).normalized * 11.5f + Vector3.up * 4.2f; look = p + dir * 3f; if (u < 0.03f) camPos = at; camPos = Vector3.Lerp(camPos, at, 1f - Mathf.Exp(-5f * dt)); at = camPos;
            }
            else
            {
                // Old Mossback opens his eyes.
                float t = scene - FlyEnds + 2.6f, open = t < 4.4f ? 0f : t < 5.4f ? Mathf.SmoothStep(0f, 0.55f, t - 4.4f) : t < 5.9f ? Mathf.Lerp(0.55f, 0.1f, (t - 5.4f) * 2f) : Mathf.SmoothStep(0.1f, 1f, (t - 5.9f) * 1.4f); OpenEyes(open); int beat = Mathf.FloorToInt(t / 1.5f); if (beat != rumble) { rumble = beat; if (t < 7f) { fx.Play("Boom", 0.5f, 0.15f); shake = Mathf.Max(shake, 0.8f); } }
                if (mossback != null) { var m = mossback.position; m.y = 0.35f * Mathf.Sin(t * 1.1f); mossback.position = m; } if (bloom == null) Bloom(); if (At(FlyEnds + 3.6f)) { Hush(); Say("Nyx", "Flex... the hill just looked at me."); }
                nyxView.SetPositionAndRotation(new Vector3(10f + Mathf.Sin(t) * 1.5f, 16f + Mathf.Sin(t * 1.7f), -236f), Quaternion.Euler(0f, 20f, 0f)); nyxRig?.Play("Hover", 0.2f); swarmAt = new Vector3(6f, 24f, -206f); swarmWide = 26f;
                float k = Mathf.SmoothStep(0f, 1f, (t - 2.6f) / 8f); at = Vector3.Lerp(new Vector3(46f, 17f, -262f), new Vector3(31f, 9f, -240f), k); look = Vector3.Lerp(new Vector3(9f, 9f, -206f), new Vector3(15f, 5.6f, -213f), k);
            }
            sceneLook = look; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam.aspect < 1f ? 60f : 46f, 3f * dt); cam.transform.SetPositionAndRotation(at + (shake > 0f ? new Vector3(Mathf.Sin(Time.time * 57f), Mathf.Sin(Time.time * 49f + 1f), 0f) * 0.2f * Mathf.Min(shake, 1f) : Vector3.zero), Quaternion.LookRotation(look - at)); if (scene < SceneEnds) return;
            scene = 0f; results = true; Pale(0f, -100f); if (mossback != null) { var p = mossback.position; p.y = 0f; mossback.position = p; } swarmAt = new Vector3(0f, 66f, 0f); swarmWide = 34f; fx.Play("LevelClear", 1f); BotNote("WON"); GameState.Save();
        }

        // ---------------------------------------------------------------- screen

        void SceneHud(float w, float h)
        {
            GUI.color = Color.black; GUI.DrawTexture(new Rect(0f, 0f, w, h * 0.07f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0f, h * 0.93f, w, h * 0.08f), Texture2D.whiteTexture); GUI.color = Color.white; if (scene > FlyEnds + 4.4f) { big.fontSize = 30; Label(new Rect(0f, h * 0.76f, w, 44f), "Old Mossback is awake", big, new Color(1f, 0.95f, 0.8f), Mathf.Clamp01((scene - FlyEnds - 4.4f) * 1.5f)); }
            if (glance > 0f && glanceWords != "") Label(new Rect(20f, h * 0.74f, w - 40f, 60f), glanceWords, new GUIStyle(mid) { fontSize = 20 }, new Color(1f, 0.95f, 0.8f), Mathf.Clamp01((glanceLong - glance) * 2f)); TalkHud();
        }

        void ResultsPage(float w, float h)
        {
            GUI.color = new Color(0.02f, 0.05f, 0.1f, 0.72f); GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture); GUI.color = Color.white; bool flat = h < 620f; float x = w * 0.5f, y = flat ? 8f : Mathf.Max(20f, h * 0.5f - 300f); big.fontSize = 40; Label(new Rect(0f, y, w, 50f), "You did it!", big, new Color(1f, 0.86f, 0.45f)); y += 54f; Label(new Rect(20f, y, w - 40f, 26f), "The moths are home", mid, new Color(0.85f, 0.97f, 1f)); y += flat ? 36f : 48f; int n = 0; float top = y;
            void Line(string a, string b) { var l = new GUIStyle(mid) { alignment = TextAnchor.MiddleLeft }; var r = new GUIStyle(mid) { alignment = TextAnchor.MiddleRight }; float cx = flat ? x + (n % 2 == 0 ? -250f : 10f) : x - 145f, cw = flat ? 240f : 290f, cy = flat ? top + n / 2 * 31f : y; Label(new Rect(cx, cy, cw, 28f), a, l, Color.white); Label(new Rect(cx, cy, cw, 28f), b, r, new Color(1f, 0.92f, 0.65f)); n++; if (!flat) y += 32f; else y = top + (n + 1) / 2 * 31f; }
            int t = (int)save.runTime; Line("Time", $"{t / 60}:{t % 60:00}"); Line("Aliens beaten", save.aliens.ToString()); Line("Moths", save.runMoths.ToString()); Line("Hearts lost", save.heartsLost.ToString()); Line("Clues found", PlantClues + " of " + (Plants - 1)); Line("Creatures beaten", save.creatures.ToString()); Line("Chests found", Count(save.chests) + " of " + chests.Count); Line("Sky race", save.raceMedal > 0 ? $"{Medals[save.raceMedal]}, {save.raceBest:0.0} s" : "not yet"); Line("Ship's storeroom", ((save.page ? 1 : 0) + (save.lunch ? 1 : 0)) + " of 2 finds"); Line("Areas found", save.seen.Count + " of " + map.areas.Length); y += flat ? 12f : 18f; float bx = flat ? x - 280f : x;
            if (Btn(bx, y, "Play again", new Color(0.27f, 0.7f, 0.4f))) { NewRun(); GameState.Save(); SceneManager.LoadScene(SceneManager.GetActiveScene().name); } if (flat) bx += 280f; else y += 58f;
            if (Btn(bx, y, "Keep exploring", new Color(0.25f, 0.5f, 0.9f))) { results = false; swarmOn = false; Hush(); fx.PlayMusic(RealmMusic, 1f); Vector3 v = new Vector3(map.start.x, land.Height(map.start.x, map.start.z), map.start.z); StandAt(v, map.start.yaw); land.Update(v, true); } if (flat) bx += 280f; else y += 58f; if (WebPilot.Active && Btn(bx, y, "Start page", new Color(0.4f, 0.45f, 0.55f))) SceneManager.LoadScene(WebPilot.MenuScene);
        }
    }
}
