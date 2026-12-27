using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>
    /// "Run!": the player runs through the alien ship after Bolt, about twenty seconds. Joystick to steer, JUMP over the red bars, keep out of the way of the shots.
    /// A hit only pushes him back a few steps; it can't be lost. Look, camera, lamps and speed are film 04's own numbers.
    /// </summary>
    public partial class MoviePlayer
    {
        const float TankZ = 80f; float tankSide = 1f; /// <summary>The purple tank stands in the middle of the hall: 1 beside it, 0 away from it.</summary>
        static float Round(float z) => Mathf.SmoothStep(0f, 1f, 1f - Mathf.Clamp01((Mathf.Abs(z - TankZ) - 1.7f) / 3f));
        const float RunSpeed = 5.4f, RunFrom = 9.5f, RunTo = 122.5f, JumpTime = 0.85f, JumpHigh = 1.55f; static readonly float[] Bars = { 32f, 57f, 84f };
        float rz, rx, rvx, ry, jumpAt, pushed, runT, stickA, hurtT, tripped, runBlack; int stickId; Vector2 stickFrom, stickNow; bool stickOn, jumpHeld; readonly int[] tries = new int[3]; readonly bool[] barOff = new bool[3];
        struct Bolt_ { public float x, y, z, vx; public bool aimed, spent; } readonly List<Bolt_> bolts = new List<Bolt_>(); float nextWild, aimX; readonly float[] guard = new float[Guards.Length]; /// <summary>Aliens who stand in the hall ahead: side, place. Never where he has to jump.</summary>
        static readonly Vector2[] Guards = { new Vector2(-2.3f, 46f), new Vector2(2.2f, 72f), new Vector2(-2.3f, 99f), new Vector2(2.3f, 115f) };
        static readonly (float a, float b, string s)[] RunSay = { (0.8f, 2.4f, "Which way?"), (6.0f, 8.0f, "That way? You're sure?"), (13.0f, 15.4f, "...You don't sound sure!") };

        IEnumerator RunGame()
        {
            const string n = "04_run_playable"; yield return Load(n); if (d == null) yield break; StartCoroutine(Ahead(now + 1)); name_ = "run"; SetPiece("HallRun"); var ship = SetPiece("MyShip"); if (ship != null) ship.transform.localPosition = new Vector3(0f, 0.07f, 131f); var aims = SetPiece("AimScout"); var bars = new GameObject[6]; var bar = MovieMesh.Set("Laser", out var bb); for (int i = 0; i < 6 && bar != null; i++) { bars[i] = Thing("Bar", bar, solid, false); bars[i].transform.localScale = Vector3.one * bb.w; }
            var flex = new MovieActor(stage, MovieCast.Get("flex"), "", true, solidShader); var bolt = new MovieActor(stage, MovieCast.Get("bolt"), "", false, solidShader); var grey = new MovieActor(stage, MovieCast.Get("gScout"), "", false, solidShader); sky.SetActive(false); casters.Add(flex.View); casters.Add(bolt.View); casters.Add(grey.View);
            rz = RunFrom; rx = 0f; rvx = 0f; ry = 0f; jumpAt = -9f; pushed = 0f; runT = 0f; stickA = 0f; hurtT = 9f; stickOn = false; bolts.Clear(); nextWild = 0.2f; for (int i = 0; i < guard.Length; i++) guard[i] = 0f; for (int i = 0; i < 3; i++) { tries[i] = 0; barOff[i] = false; } running = true; black = 0f; float legs = 0f, bx = -1.5f, step = 0f; leaveRun = false; runBlack = 1f; sfx.PlayMusic("HollowEscape", 0.4f); float cx = 0f, alarm = 0f, end = -1f;
            while (true)
            {
                float s = Mathf.Min(Time.deltaTime, 0.05f); runT += s; t = runT; hurtT += s; if (paused_) { yield return null; continue; } runBlack = Mathf.MoveTowards(runBlack, end >= 0f ? Mathf.Clamp01(end / 0.6f) : 0f, s * 3f); if (end >= 0f) { end += s; if (end > 0.75f) break; }
                if (leaveRun) break;
                RunInput(s, out float steer, out bool jump); stickA = Mathf.Clamp01((runT - 0.7f) / 0.8f); if (jump && runT - jumpAt > JumpTime) { jumpAt = runT; sfx.Play("Whoosh", 0.35f, 0.05f); }
                rvx = Mathf.MoveTowards(rvx, steer * 4.2f, s * 26f); rx = Mathf.Clamp(rx + rvx * s, -2.1f, 2.1f); if (Mathf.Abs(rx) >= 2.1f) rvx = 0f; if (rz < TankZ - 5f) tankSide = rx < 0f ? -1f : 1f; float round = Mathf.Max(1.95f * Round(rz), rz > TankZ && rz < TankZ + 8f ? 0.6f : 0f); if (rx * tankSide < round) { rx = tankSide * round; rvx = Mathf.Max(0f, rvx * tankSide) * tankSide; } float air = (runT - jumpAt) / JumpTime; ry = air < 1f ? 4f * air * (1f - air) * JumpHigh : 0f; float go = pushed > 0f ? -5f : RunSpeed * Mathf.Min(1f, 0.55f + runT); float was = rz; rz += go * s; pushed = Mathf.Max(0f, pushed - s); legs += s * (pushed > 0f ? 0.4f : 1.25f);
                step += s; if (step > 0.27f && ry <= 0f && pushed <= 0f) { step = 0f; sfx.Play("Armor", 0.12f, 0.1f); } alarm -= s; if (alarm < 0f) { alarm = 1.45f; sfx.Play("Alarm", 0.16f); }
                for (int i = 0; i < 3; i++) if (!barOff[i] && was < Bars[i] - 0.1f && rz >= Bars[i] - 0.1f && ry < 0.72f && hurtT > 0.5f) { tries[i]++; Knock("Zap"); if (tries[i] >= 3) { barOff[i] = true; sfx.Play("Spark", 0.6f); } }
                RunBolts(s); if (rz > RunTo && end < 0f) end = 0f;
                // the camera and the light, from the film
                cx = Mathf.Lerp(cx, rx, 1f - Mathf.Exp(-s * 8f)); float sh = 0.012f + (hurtT < 0.35f ? 0.10f : 0f); var j = new Vector3(Mathf.PerlinNoise(runT * 9f, 1f) - 0.5f, Mathf.PerlinNoise(runT * 9f, 5f) - 0.5f, 0f) * sh * 2f; var eye = new Vector3(cx * 0.55f - 0.15f, 2.75f + 0.25f * ry, rz - 5.4f) + j; float past = Round(eye.z); eye.x = Mathf.Lerp(eye.x, tankSide * 1.9f, past); var look = new Vector3(Mathf.Lerp(cx * 0.75f, tankSide * 1.9f, past), 1.35f + 0.35f * ry, rz + 4f) + j; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); Lens(2f * Mathf.Rad2Deg * Mathf.Atan(0.72f)); if (cam.aspect < 0.8f) { viewTan *= 0.84f; filmTan *= 0.84f; cam.fieldOfView = 2f * Mathf.Rad2Deg * Mathf.Atan(viewTan); }
                fx.Begin(cam.transform, 540f / filmTan); fx2.Begin(cam.transform, 540f / filmTan); ballN = fireN = 0; lensK = 0f; RunLight(); var g = new Vector4[] { new Vector3(-2, 6, -5).normalized, Hx("#ffe8dc") * 0.95f, new Vector3(4, 4, 3).normalized, Hx("#ff6a50") * 0.5f, new Vector3(-4, 3, 4).normalized, Hx("#9cc4ff") * 0.5f }; Shader.SetGlobalVectorArray("_MvL", g); shadeFrom = g[0]; shadeAt = new Vector3(rx, 1f, rz + 2f); shadeSize = 7f; Shader.SetGlobalVectorArray("_MvAmb", new Vector4[] { Hx("#a08890") * 0.55f, Hx("#5a4048") * 0.4f }); var hz = Hx("#7a2c30"); Shader.SetGlobalVector("_MvHaze", new Vector4(hz.x, hz.y, hz.z, 0.5f)); Shader.SetGlobalVector("_MvHazeD", new Vector4(42f, 0, 0, 0)); Eye(); Shader.SetGlobalFloat("_MvT", runT);
                post = new Vector4(1.25f, 0.35f, 1f - runBlack, runT); flash = hurtT < 0.3f ? (Vector4)(new Vector3(0.45f, 0.05f, 0.04f) * (1f - hurtT / 0.3f)) : Vector4.zero; shut = wake = Vector4.zero;
                // the runners
                var at = Matrix4x4.TRS(new Vector3(rx, ry + 0.02f, rz), Quaternion.Euler(0f, rvx * 9f, -rvx * 3f), Vector3.one * 1.15f); if (pushed > 0f) flex.Pose(at, "A", 3.45f + (0.42f - pushed) * 0.6f); else if (air < 1f) flex.Pose(at, "Jump", Mathf.Min(0.44f, (runT - jumpAt) * 1.1f), "Run", legs % 0.83f, Mathf.Clamp01(Mathf.Min(air, 1f - air) * 9f)); else flex.Pose(at, "Run", legs % (20f / 24f)); flex.Done();
                float want = rx > 0.6f ? -1.5f : rx < -0.6f ? 1.5f : bx > 0f ? 1.5f : -1.5f; float bz = Mathf.Max(rz, 0f) + 2.6f + 0.3f * Mathf.Sin(runT * 1.3f); if (Round(bz) > 0f) want = Mathf.Sign(bx) * 2.1f; bx = Mathf.MoveTowards(bx, want, s * 2.4f); var bp = new Vector3(bx, 0f, bz); bolt.Pose(Matrix4x4.TRS(bp, Quaternion.Euler(0f, 6f * Mathf.Sin(runT * 4f), 0f), Vector3.one * 1.35f), "Roll", runT % 1f); bolt.Done(); float beat = Heartglow.Beat(runT); fx.Shine(bp + Vector3.up * 1.42f, 0.36f, Heartglow.MainLinear(0), 0.6f * (0.6f + 0.6f * beat), 200f, false);
                bool any = false; aims.SetActive(false); for (int i = 0; i < Guards.Length; i++) { var q = Guards[i]; if (any || q.y < rz - 3f || q.y > rz + 22f) continue; any = true; float g_ = guard[i]; if (g_ > 0f && g_ < 1.7f) { var gp = new Vector3(q.x, 0f, q.y); aims.SetActive(true); aims.transform.localPosition = gp; aims.transform.localRotation = Quaternion.LookRotation(new Vector3(aimX - q.x, 0f, rz - q.y)); aims.transform.localScale = Vector3.one * 1.35f; any = true; grey.Shown = false; float up = Mathf.Clamp01(g_ / 0.95f), blink = 0.7f + 0.3f * Mathf.Sin(runT * (14f + 26f * up)); var gun = aims.transform.TransformPoint(new Vector3(0f, 1.0f, 0.66f)); if (g_ < 1f) { fx.Shine(gun, 0.45f + 0.8f * up, new Vector3(1f, 0.16f, 0.08f), 1.5f * up * blink, 260f, false); fx.Trail(new Vector3(aimX, 0.05f, rz - 1.2f), new Vector3(aimX, 0.05f, rz + 6.5f), 0.16f, (0.45f + 0.55f * up) * blink, new Vector3(1f, 0.08f, 0.04f), new Vector3(1f, 0.45f, 0.35f), true); fx.Trail(gun, new Vector3(aimX, 0.05f, rz + 6.5f), 0.07f, (0.25f + 0.5f * up) * blink, new Vector3(1f, 0.08f, 0.04f), new Vector3(1f, 0.4f, 0.3f), true); } continue; } grey.Pose(Matrix4x4.TRS(new Vector3(q.x, 0f, q.y), Quaternion.Euler(0f, 180f - q.x * 8f, 0f), Vector3.one * 1.35f), "Idle", runT % 2.5f); grey.Done(); grey.Shown = true; } if (!any) grey.Shown = false;
                for (int i = 0; i < 6; i++) if (bars[i] != null) { bool on = !barOff[i / 2]; bars[i].SetActive(on); if (on) { var p = new Vector3(0f, i % 2 == 0 ? 0.35f : 0.75f, Bars[i / 2]); bars[i].transform.localPosition = p + (Vector3)bb; if (Mathf.Abs(p.z - rz) < 45f) fx.Trail(p + Vector3.left * 3.3f, p + Vector3.right * 3.3f, 0.05f, 0.75f + 0.25f * Mathf.Sin(runT * 23f + i), new Vector3(1f, 0.05f, 0.02f), new Vector3(1f, 0.5f, 0.4f), true); } }
                var rnd = new System.Random(Time.frameCount / 2); var pp = fx.Px(new Vector3(rx * 0.75f, 1.35f, rz + 60f)); if (pushed <= 0f) for (int i = 0; i < 26; i++) { float q = (float)rnd.NextDouble() * 6.283f, r0 = (0.25f + 0.65f * (float)rnd.NextDouble()) * 1080f, x = 432f + pp.x, y = 540f - pp.y; fx.Streak(x + Mathf.Cos(q) * r0, y + Mathf.Sin(q) * r0, x + Mathf.Cos(q) * r0 * 1.12f, y + Mathf.Sin(q) * r0 * 1.12f, 1.2f, 0.04f + 0.12f * (float)rnd.NextDouble(), new Vector3(1f, 0.69f, 0.57f), 0f); }
                fx.End(); fx2.End(); yield return null;
            }
            running = false; black = 1f; sfx.StopMusic(0.5f); Close();
        }
        bool paused_ => Time.timeScale == 0f;
        void Knock(string how) { hits++; pushed = 0.42f; hurtT = 0f; jumpAt = -9f; sfx.Play(how, 0.6f); sfx.Play("Hurt", 0.3f, 0.05f); }
        void RunLight()
        {
            lampP.Clear(); lampC.Clear(); float al = 0.5f + 0.5f * Mathf.Sin(runT * 8f); var red = Hx("#ff2418"); int k0 = Mathf.FloorToInt((rz - 12f) / 7.5f); for (int k = k0; k < k0 + 6; k++) Lamp(new Vector3((k & 1) != 0 ? 3.2f : -3.2f, 4.2f, 8f + 7.5f * k), red * (3.6f * (0.4f + 0.6f * al)), 7f); Lamp(new Vector3(0f, 4.4f, rz + 3f), Hx("#ffe8d6") * 2.2f, 9f); Lamp(new Vector3(0f, 3.6f, rz - 3f), Hx("#ffd8c0") * 2.4f, 8f); for (int i = 0; i < 3; i++) if (!barOff[i] && Mathf.Abs(Bars[i] - rz) < 14f) Lamp(new Vector3(0f, 0.6f, Bars[i]), Hx("#ff2a1c") * 3f, 5f); if (rz > 88f) { float n = Mathf.Clamp01((rz - 88f) / 20f); Lamp(new Vector3(0f, 3.5f, 124f), Hx("#f2fffa") * (2.4f * n), 16f); Lamp(new Vector3(0f, 5f, 131f), Hx("#ffffff") * (2f * n), 13f); } LampsOn(6f);
        }
        void RunBolts(float s)
        {
            // From behind: only show, always past him. From ahead: an alien raises his gun and glows for a second, then shoots where he was. Nothing else can hit.
            nextWild -= s; if (nextWild < 0f) { nextWild = 0.34f; float side = rx > 0.8f ? -1f : rx < -0.8f ? 1f : Random.value < 0.5f ? -1f : 1f; bolts.Add(new Bolt_ { x = Mathf.Clamp(rx + side * Random.Range(1.2f, 2.4f), -2.9f, 2.9f), y = Random.Range(0.9f, 2.8f), z = rz - 6f }); sfx.Play("Shot", 0.14f, 0.1f); }
            for (int i = 0; i < guard.Length; i++)
            {
                var q = Guards[i]; float far = q.y - rz; if (guard[i] <= 0f) { if (far < 15.5f && far > 9f && pushed <= 0f) { guard[i] = 0.001f; aimX = rx; sfx.Play("Charge", 0.4f, 0.05f); } continue; } float was = guard[i]; guard[i] += s; if (guard[i] < 0.72f) aimX = Mathf.Lerp(aimX, rx, 1f - Mathf.Exp(-9f * s));
                if (was < 1f && guard[i] >= 1f && far > 2f) { float time = Mathf.Max(0.05f, far - 0.8f) / 26f; bolts.Add(new Bolt_ { x = q.x, y = 1.1f, z = q.y - 0.8f, vx = (aimX - q.x) / time, aimed = true }); sfx.Play("Shot", 0.5f, 0.05f); }
            }
            for (int i = bolts.Count - 1; i >= 0; i--)
            {
                var b = bolts[i]; if (b.aimed)
                {
                    float z0 = b.z; b.z -= s * 21f; b.x += b.vx * s; if (!b.spent && z0 >= rz && b.z < rz) { if (Mathf.Abs(b.x - rx) < 0.40f && ry < 0.8f && hurtT > 0.8f) { b.spent = true; Knock("Zap"); } b.vx *= 0.2f; } if (b.z < rz - 9f || b.spent) { bolts.RemoveAt(i); continue; } bolts[i] = b; var dir = new Vector3(b.vx, 0f, -21f).normalized; fx.Trail(new Vector3(b.x, b.y, b.z), new Vector3(b.x, b.y, b.z) - dir * 2.2f, 0.13f, 1f, new Vector3(1f, 0.12f, 0.05f), new Vector3(1f, 0.85f, 0.7f), true); continue;
                }
                b.z += s * 46f; if (b.z > rz + 34f) { bolts.RemoveAt(i); continue; } bolts[i] = b; if (b.z > rz - 5f) fx.Trail(new Vector3(b.x, b.y, b.z), new Vector3(b.x, b.y, b.z - 3f), 0.07f, 1f, GreenC, new Vector3(0.9f, 1f, 0.85f), true);
            }
        }
        // ---- hands: joystick on the left, JUMP on the right, the same as in level 1
        Vector2 JumpPlace(float W, float H, float s) => new Vector2(W - 120f * s, H - (W > H ? 130f : 230f) * s); float JumpSize(float s) => 74f * s;
        void RunInput(float s, out float steer, out bool jump)
        {
            steer = 0f; jump = false; float W = Screen.width, H = Screen.height, u = Unit, R = 95f * u; bool seen = false; jumpHeld = false; var jp = JumpPlace(W, H, u); void Finger(int id, Vector2 p, bool first) { p.y = H - p.y; if (first && Vector2.Distance(p, jp) < JumpSize(u) * 1.5f || first && p.x > W * 0.5f && p.y > H * 0.3f) { jumpNow = true; } if (Vector2.Distance(p, jp) < JumpSize(u) * 1.5f) jumpHeld = true; if (first && p.x <= W * 0.5f && p.y > H * 0.3f && !stickOn) { stickOn = true; stickId = id; stickFrom = p; } if (stickOn && id == stickId) { seen = true; stickNow = p; } }
            jumpNow = false; var ts = Touchscreen.current; bool touch = false; if (ts != null) foreach (var q in ts.touches) if (q.press.isPressed) { touch = true; Finger(q.touchId.ReadValue(), q.position.ReadValue(), q.press.wasPressedThisFrame); } var m = Mouse.current; if (!touch && m != null && m.leftButton.isPressed) Finger(-5, m.position.ReadValue(), m.leftButton.wasPressedThisFrame); if (!seen) stickOn = false;
            if (stickOn) { var v = stickNow - stickFrom; if (v.magnitude > R) stickFrom = stickNow - v.normalized * R; steer = Mathf.Clamp((stickNow.x - stickFrom.x) / (R * 0.75f), -1f, 1f); if (Mathf.Abs(steer) < 0.12f) steer = 0f; } jump = jumpNow; var k = Keyboard.current; if (k != null) { if (k.leftArrowKey.isPressed || k.aKey.isPressed) steer = -1f; if (k.rightArrowKey.isPressed || k.dKey.isPressed) steer = 1f; if (k.spaceKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) jump = true; } var g = Gamepad.current; if (g != null) { if (Mathf.Abs(g.leftStick.x.ReadValue()) > 0.2f) steer = g.leftStick.x.ReadValue(); if (g.buttonSouth.wasPressedThisFrame) jump = true; } if (autoRun > 0) { steer = 0f; foreach (var b in Bars) if (b - rz > 0f && b - rz < 2.0f) jump = true; if (autoRun == 1) { for (int i = 0; i < guard.Length; i++) if (guard[i] > 0.8f && guard[i] < 2f) steer = aimX > 0f ? -1f : 1f; } } if (runT < 0.9f) { steer = 0f; jump = false; }
        }
        bool jumpNow; int autoRun, hits;
        void RunGui(float W, float H, float s)
        {
            if (runBlack > 0.99f) return; bool wide = W > H * 0.8f; float k = stickA; var o = stickOn ? stickFrom : new Vector2(150f * s, H - (wide ? 140f : 240f) * s); float R = 95f * s; var n = stickOn ? stickFrom + Vector2.ClampMagnitude(stickNow - stickFrom, R) : o; Circle_(o, R, new Color(0.05f, 0.08f, 0.12f, 0.42f * k), false); Circle_(o, R, new Color(1f, 1f, 1f, 0.8f * k), true); Circle_(n, R * 0.44f, new Color(0.75f, 0.92f, 1f, 0.9f * k), false);
            var j = JumpPlace(W, H, s); float r = JumpSize(s) * (jumpHeld ? 0.94f : 1f); Circle_(j, r, new Color(0.20f, 0.62f, 0.42f, (jumpHeld ? 0.9f : 0.68f) * k), false); Circle_(j, r, new Color(1f, 1f, 1f, 0.9f * k), true); say.fontSize = Mathf.RoundToInt(32f * s); Say(new Rect(j.x - 90f * s, j.y - 30f * s, 180f * s, 60f * s), "JUMP", say, new Color(1f, 1f, 1f, k));
            foreach (var l in RunSay) if (runT >= l.a && runT < l.b) { say.fontSize = Mathf.RoundToInt(40f * s); var c = Who[2]; c.a = Mathf.Clamp01(Mathf.Min((runT - l.a) / 0.16f, (l.b - runT) / 0.18f)); Say(new Rect(0f, H * (wide ? 0.10f : 0.16f), W, 60f * s), l.s, say, c); }
            foreach (var b in Bars) if (b > rz && b - rz < 9f && b - rz > 1f) { say.fontSize = Mathf.RoundToInt(38f * s); Say(new Rect(0f, H * (wide ? 0.20f : 0.24f), W, 60f * s), "JUMP!", say, new Color(1f, 0.85f, 0.5f, 0.6f + 0.4f * Mathf.Sin(runT * 18f))); }
        }
    }
}
