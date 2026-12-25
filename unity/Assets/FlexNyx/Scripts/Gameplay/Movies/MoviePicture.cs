using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>The effects of the film, the last touch on the picture, and the words.</summary>
    public partial class MoviePlayer
    {
        struct BallOne { public Matrix4x4 m; public MaterialPropertyBlock b; } readonly List<BallOne> balls = new List<BallOne>(); int ballN; struct Flame { public Mesh m; public MaterialPropertyBlock b; } readonly List<Flame> flames = new List<Flame>(); int fireN;
        /// <summary>A Heartglow in the movie: r in metres; room = how deep it may sit in things before it is hidden.</summary>
        void Ball(Vector3 p, float r, int kind, float beat, float alive, float rays, float room, float most)
        {
            float z = fx.Depth(p); if (z < 0.35f) return; r = Mathf.Min(r, most * z / fx.fo); if (r * fx.fo / z < 0.8f) { fx.Spark(p, r, alive, Heartglow.MainLinear(kind), Vector3.one); return; } if (ballN >= balls.Count) balls.Add(new BallOne { b = new MaterialPropertyBlock() }); var o = balls[ballN]; o.m = Matrix4x4.TRS(p, Quaternion.identity, Vector3.one * r); Heartglow.Dress(o.b, kind, alive, rays, beat); o.b.SetFloat("_Tol", room); o.b.SetFloat("_Clock", t); balls[ballN++] = o;
        }
        /// <summary>The small things that float round a near one: leaves, embers, bubbles, snow, stars.</summary>
        void Floating(Vector3 p, float r, int e, float alive)
        {
            var rnd = new System.Random(e * 7 + 3); float R() => (float)rnd.NextDouble(); var C = cam.transform; var col = Heartglow.MainLinear(e); for (int i = 0; i < 12; i++)
            {
                float s0 = R(), s1 = R(), s2 = R(), s3 = R(), s4 = R(), an = s0 * 6.283f + t * 1.0472f * (e == 3 ? 2f : 1f), x, y, z, al = 1f; if (e == 1 || e == 2) { float u = Mathf.Repeat(s1 + t / 3f * (s2 < 0.5f ? 0.5f : 1f), 1f); x = Mathf.Cos(s0 * 6.283f) * (1f + 0.35f * s3) + Mathf.Sin(t * 2.094f + i) * 0.08f; y = -(1.1f - 2.8f * u); z = Mathf.Sin(s0 * 6.283f); al = Mathf.Sin(u * Mathf.PI); }
                else { float q = 1.36f + 0.45f * s1; x = Mathf.Cos(an) * q; y = -Mathf.Sin(an) * q * 0.38f - (s3 - 0.5f) * 1.1f; z = Mathf.Sin(an); }
                var at = p + (C.right * x + C.up * y - C.forward * (z * 0.9f)) * r; float size = r * (0.075f + 0.05f * s4) * (1f + 0.25f * z) * (e == 4 ? 0.55f : 0.7f); var b = z > 0 ? fx2 : fx; if (e == 2) b.Circle(at, size * 1.3f, new Vector3(0.7f, 0.96f, 1f), al * alive); else b.Spark(at, size, al * alive * 0.8f, col, e == 0 ? new Vector3(0.35f, 0.95f, 0.3f) : Vector3.one);
            }
        }
        static Vector3 Hx(string h) { var c = Outfits.Hex(h); return new Vector3(Mathf.GammaToLinearSpace(c.r), Mathf.GammaToLinearSpace(c.g), Mathf.GammaToLinearSpace(c.b)); }
        static readonly Vector3 ConeC = Hx("#d8ffe4"), Fire1 = Hx("#ff7a2a"), Fire2 = Hx("#ff8a20"), GreenC = Hx("#6fff3a"), SmokeC = Hx("#6a78b8") * 0.8f, WaterC = Hx("#1c78d8"), RingC = Hx("#c0ffb0"), SunC = Hx("#ffc070");

        void Effects(float f)
        {
            foreach (var e in d.fx) switch (e.kind)
            {
                case 1: case 2: case 3: case 4:
                    if (!e.head.Read(f, a)) break; var col = V(a, 0) * a[6]; var core = V(a, 3) * a[6]; bool test = a[7] > 0.5f; float behind = a[7], times = a[6]; var plain = V(a, 0); foreach (var i in e.items) if (i.Read(f, b2)) switch (e.kind) { case 1: fx.Spark(V(b2, 0), b2[3], b2[4], col, core); break; case 2: fx.Trail(V(b2, 0), V(b2, 3), b2[6], b2[7], col, core, test); break; case 3: fx.Note(V(b2, 0), b2[3], V(b2, 4), b2[7], b2[8]); break; default: fx.Streak(b2[0], b2[1], b2[2], b2[3], b2[4], b2[5], plain * times, behind); break; } break;
                case 5: if (e.one.Read(f, a)) fx.Shine(V(a, 0), a[3], V(a, 4), a[7], a[8], a[9] > 0.5f); break;
                case 8: if (e.one.Read(f, a)) { int k = Mathf.RoundToInt(a[4]); Ball(V(a, 0), a[3], k, a[5], a[6], a[7], a[9] > 0.5f ? 0.05f : 98f, a[10]); if (a[8] > 0.5f && a[6] > 0.3f && a[3] * fx.fo / Mathf.Max(0.3f, fx.Depth(V(a, 0))) > 24f) Floating(V(a, 0), a[3], k, a[6]); } break;
                case 6: if (e.one.Read(f, a)) Blaze(V(a, 0), V(a, 3).normalized, a[6], a[7], a[8], a[9], a[10]); break;
                case 7: if (e.one.Read(f, a)) Boom(V(a, 0), a[3], a[4], a[5], a[6]); break;
                case 9: if (e.one.Read(f, a)) Special(e.name, f); break;
            }
        }
        void Special(string n, float f)
        {
            switch (n)
            {
                case "cone": fx.Cone(new Vector3(3.6f, 0f, -13.3f), ConeC, a[1]); break; case "shut": shut = new Vector4(a[0] * Mathf.Clamp01(1f - eyesUp), a[1], a[2], shut.w); break; case "grade": shut.w = a[0]; break;
                case "horizon": fx.Wide(V(a, 0), a[3] * 864f, a[4] * 1080f, Fire1, a[5], true); break; case "sun": fx.Wide(V(a, 0), a[3] * 864f, a[3] * 864f, SunC, a[4], false); break; case "smoke": fx.Smoke(V(a, 0), a[3], SmokeC, a[4]); break;
                case "beam": fx.Beam(V(a, 0), V(a, 3), a[6], a[7], GreenC, a[8]); break; case "under": fx2.Water(V(a, 0), a[3], WaterC); break; case "ring": fx.Ring(V(a, 0), a[3], a[4], RingC, a[5]); break;
                case "wake": var p = fx.Px(V(a, 0)); wake = new Vector4(p.x / 864f, p.y / 1080f, a[3], a[4] > 0.5f ? 2f : 1f); break; case "year": Year(a[0]); break; case "doors": Doors(); break;
            }
        }
        // ---- fire
        Flame NewFlame() { if (fireN >= flames.Count) flames.Add(new Flame { m = new Mesh { name = "Fire", vertices = new Vector3[4], uv = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 9999f) }, b = new MaterialPropertyBlock() }); return flames[fireN++]; }
        void Blaze(Vector3 o, Vector3 dir, float L, float r0, float r1, float time, float k)
        {
            if (k < 0.02f) return; var v = (o + dir * L * 0.5f - fx.eye).normalized; var s = dir - v * Vector3.Dot(v, dir); float q = s.magnitude; s = q > 0.05f ? s / q : cam.transform.up; var u = Vector3.Cross(v, s); float rr = Mathf.Max(r0, r1) * 1.45f * 1.3f, hx = q * L * 0.5f + rr * 1.4f; var c = o + dir * L * 0.5f; var fl = NewFlame(); fl.m.vertices = new[] { c - s * hx - u * rr * 1.3f, c + s * hx - u * rr * 1.3f, c + s * hx + u * rr * 1.3f, c - s * hx + u * rr * 1.3f };
            fl.b.SetVector("_O", new Vector4(o.x, o.y, o.z, L)); fl.b.SetVector("_Dr", new Vector4(dir.x, dir.y, dir.z, r0)); fl.b.SetVector("_P", new Vector4(r1, time, k, 0f)); fx.Shine(o + dir * Mathf.Min(L * 0.4f, r1 * 3f), Mathf.Max(r0, r1) * 1.9f, Fire2, 0.28f * k, 120f, false);
        }
        void Boom(Vector3 p, float R, float time, float age, float seed)
        {
            float z = fx.Depth(p); if (z < 0.5f || R < 0.2f) return; float h = R * 1.5f; var C = cam.transform; var fl = NewFlame(); fl.m.vertices = new[] { p + (-C.right + -C.up) * h, p + (C.right - C.up) * h, p + (C.right + C.up) * h, p + (-C.right + C.up) * h }; fl.b.SetVector("_P", new Vector4(0f, time, 1f, 1f)); fl.b.SetVector("_Q", new Vector4(age, seed, 0f, 0f)); fx.Shine(p, R * 1.05f, Fire2, 0.3f * Mathf.Clamp01(1.4f - age), 300f, false);
        }

        // ---------------------------------------------------------------- painted views

        const int YearCols = 10, YearRows = 12; const float YearFps = 8f;
        IEnumerator Painted(string n) { var q = Resources.LoadAsync<Texture2D>(Dir + (n == "year" ? "Year" : "FireRealm")); yield return q; painted = q.asset as Texture2D; }
        Texture2D painted;
        void Year(float at)
        {
            if (painted == null) return; float u = at - 16.6f; if (picture == null)
            {
                const int N = 48; var v = new Vector3[N + 1]; var w = new Vector2[N + 1]; var ix = new int[N * 3]; w[0] = Vector2.one * 0.5f; for (int i = 0; i < N; i++) { float q = i / (float)N * Mathf.PI * 2f; v[i + 1] = new Vector3(Mathf.Cos(q), Mathf.Sin(q), 0f) * 1.13f; w[i + 1] = new Vector2(0.5f + v[i + 1].x / 2.4f, 0.5f + v[i + 1].y / 2.4f); ix[i * 3] = 0; ix[i * 3 + 1] = i + 1; ix[i * 3 + 2] = (i + 1) % N + 1; }
                picture = Thing("The year outside", new Mesh { vertices = v, uv = w, triangles = ix }, picMat, false); picture.transform.localPosition = new Vector3(0.55f, 3.25f, 3.9f); picMat.SetTexture("_BaseMap", painted); picMat.SetFloat("_Mul", 1f);
            }
            float x = Mathf.Clamp(u * YearFps, 0f, YearCols * YearRows - 1.01f); int k = (int)x; Vector4 Cell(int i) => new Vector4(1f / YearCols, 1f / YearRows, (i % YearCols) / (float)YearCols, 1f - (i / YearCols + 1) / (float)YearRows); picMat.SetVector("_A", Cell(k)); picMat.SetVector("_B", Cell(k + 1)); picMat.SetFloat("_Mix", x - k);
            int s = Mathf.Min(4, (int)(u / 2.95f)); var rnd = new System.Random(4); int many = new[] { 26, 16, 30, 60, 20 }[s]; var c = Hx(new[] { "#ffb8d8", "#fff4a0", "#ff9a3a", "#ffffff", "#ffb8d8" }[s]) * 1.1f;       // petals, seeds, leaves, snow
            for (int j = 0; j < many; j++) { float px = (float)rnd.NextDouble() * 2.2f - 1.1f, fs = (0.25f + 0.35f * (float)rnd.NextDouble()) * (s == 1 ? -0.12f : 1f), py = 1.1f - Mathf.Repeat((float)rnd.NextDouble() * 2.2f + at * fs, 2.2f); px += 0.12f * Mathf.Sin(at * 1.7f + j); if (px * px + py * py < 1.15f) fx.Spark(new Vector3(px + 0.55f, py + 3.25f, 3.97f), s == 1 ? 0.013f : 0.024f, 0.5f, c * 0.4f, c); }
        }
        void Doors()
        {
            if (painted == null || picture != null) return; const int N = 60; var v = new Vector3[N + 2]; var w = new Vector2[N + 2]; var ix = new int[N * 3 + 3]; ix[N * 3 + 1] = N + 1; ix[N * 3 + 2] = 1; for (int i = 0; i <= N; i++) { float q = i / (float)N * Mathf.PI, x = Mathf.Cos(q) * 8f, y = 6.5f + Mathf.Sin(q) * 9.5f; if (i == 0 || i == N) y = -0.6f; v[i + 1] = new Vector3(x, y, 0f); } v[0] = new Vector3(0f, 3f, 0f);
            for (int i = 0; i < v.Length; i++) w[i] = new Vector2((v[i].x + 8.2f) / 16.4f, (v[i].y + 0.6f) / 16.6f); for (int i = 0; i < N; i++) { ix[i * 3] = 0; ix[i * 3 + 1] = i + 1; ix[i * 3 + 2] = i + 2; } picture = Thing("The Fire Realm", new Mesh { vertices = v, uv = w, triangles = ix }, picMat, false); picture.transform.localPosition = new Vector3(0f, 0f, 11.3f);
            picMat.SetTexture("_BaseMap", painted); picMat.SetVector("_A", new Vector4(1, 1, 0, 0)); picMat.SetVector("_B", new Vector4(1, 1, 0, 0)); picMat.SetFloat("_Mix", 0f); picMat.SetFloat("_Mul", 0.95f);
        }

        // ---------------------------------------------------------------- the last touch

        RenderTexture main, half, half2, quarter, quarter2, sharp, eighth, eighth2, small, small2, done; int rw, rh; CommandBuffer cb;
        static RenderTexture RT(int w, int h, RenderTextureFormat f, int depth, int aa) { var r = new RenderTexture(Mathf.Max(4, w), Mathf.Max(4, h), depth, f, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, antiAliasing = aa, useMipMap = false }; r.Create(); return r; }
        void Targets()
        {
            float asp = Screen.width / (float)Mathf.Max(1, Screen.height); int w, h; if (asp < 0.8f) { w = Mathf.Min(Screen.width, 900); h = Mathf.RoundToInt(w / asp); } else { h = Mathf.Min(Screen.height, 1000); w = Mathf.RoundToInt(h * asp); } if (w > 1800) { h = h * 1800 / w; w = 1800; } if (main != null && rw == w && rh == h) return; rw = w; rh = h;
            foreach (var r in new[] { main, half, half2, quarter, quarter2, sharp, eighth, eighth2, small, small2, done }) if (r != null) r.Release(); var F = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGBFloat;
            main = RT(w, h, F, 24, 2); sharp = RT(w, h, F, 0, 1); half = RT(w / 2, h / 2, F, 0, 1); half2 = RT(w / 2, h / 2, F, 0, 1); quarter = RT(w / 4, h / 4, F, 0, 1); quarter2 = RT(w / 4, h / 4, F, 0, 1); eighth = RT(w / 8, h / 8, F, 0, 1); eighth2 = RT(w / 8, h / 8, F, 0, 1); small = RT(w / 16, h / 16, F, 0, 1); small2 = RT(w / 16, h / 16, F, 0, 1); done = RT(w, h, RenderTextureFormat.ARGB32, 0, 1); cam.targetTexture = main;
        }
        void LateUpdate() { if (cam != null) { Targets(); cam.enabled = (playing || running) && !over; } }
        void Pass(int p, RenderTexture from, RenderTexture to, float sx, float sy) { cb.SetGlobalTexture("_A", from); cb.SetGlobalVector("_Step", new Vector4(sx / from.width, sy / from.height, 0, 0)); cb.SetRenderTarget(to); cb.DrawMesh(tri, Matrix4x4.identity, postMat, 0, p); }
        void Soften(RenderTexture x, RenderTexture y, float step) { Pass(1, x, y, step, 0); Pass(1, y, x, 0, step); }
        void Finish(ScriptableRenderContext ctx, Camera c)
        {
            if (c != cam || main == null) return; if (cb == null) cb = new CommandBuffer { name = "Movie picture" }; cb.Clear(); float px = rh * filmTan / viewTan / 1080f;       // screen dots for one of the film's
            var from = main; if (lensK > 0.0001f) { Pass(0, main, half, 0.5f, 0.5f); Soften(half, half2, 0.62f * px); Pass(0, half, quarter, 0.5f, 0.5f); Soften(quarter, quarter2, 0.95f * px); }
            cb.SetGlobalTexture("_B", half); cb.SetGlobalTexture("_C", quarter); cb.SetGlobalVector("_Lens", new Vector4(focusOver, lensK, 0, 0)); Pass(3, from, sharp, 0, 0);
            cb.SetGlobalTexture("_Pic", main); cb.SetGlobalFloat("_DepOn", 1f); cb.SetViewProjectionMatrices(c.worldToCameraMatrix, c.projectionMatrix); if (fx.Count > 0) cb.DrawMesh(fx.Mesh, Matrix4x4.identity, fxMat, 0, 0); for (int i = 0; i < fireN; i++) cb.DrawMesh(flames[i].m, Matrix4x4.identity, fireMat, 0, 0, flames[i].b); for (int i = 0; i < ballN; i++) cb.DrawMesh(quad, balls[i].m, orbMat, 0, 0, balls[i].b); if (fx2.Count > 0) cb.DrawMesh(fx2.Mesh, Matrix4x4.identity, fxMat, 0, 0);
            Pass(0, sharp, half, 0.5f, 0.5f); Pass(2, half, half2, 0, 0); Pass(0, half2, quarter, 0.5f, 0.5f); Soften(quarter, quarter2, 0.7f * px); Pass(0, quarter, eighth, 0.5f, 0.5f); Soften(eighth, eighth2, 1.25f * px); Pass(0, eighth, small, 0.5f, 0.5f); Soften(small, small2, 1.9f * px);
            cb.SetGlobalTexture("_B", quarter); cb.SetGlobalTexture("_C", eighth); cb.SetGlobalTexture("_D2", small); cb.SetGlobalVector("_Post", post); cb.SetGlobalVector("_Flash", flash); cb.SetGlobalVector("_Shut", shut); cb.SetGlobalVector("_Wake", wake); cb.SetGlobalVector("_WakeC", (Vector4)(Hx("#8fffa0") * 0.35f)); cb.SetGlobalVector("_Film", new Vector4(viewTan * c.aspect / (filmTan * 0.8f), viewTan / filmTan, 0, 0)); Pass(4, sharp, done, 0, 0);
            ctx.ExecuteCommandBuffer(cb); ctx.Submit();
        }

        // ---------------------------------------------------------------- words

        static readonly Color[] Who = { Color.white, new Color(0.77f, 0.886f, 1f), new Color(0.84f, 1f, 0.808f), new Color(0.91f, 0.83f, 1f), new Color(0.745f, 0.965f, 0.94f), new Color(1f, 0.90f, 0.667f), new Color(1f, 0.91f, 0.784f) }; GUIStyle say, sayThin;
        void Styles() { if (say != null) return; say = new GUIStyle(GUI.skin.label) { font = Resources.Load<Font>(Dir + "Poppins-Medium"), alignment = TextAnchor.MiddleCenter, wordWrap = false, clipping = TextClipping.Overflow, richText = false, fontStyle = FontStyle.Normal }; sayThin = new GUIStyle(say) { font = Resources.Load<Font>(Dir + "Poppins-MediumItalic") }; }
        void Say(Rect r, string s, GUIStyle st, Color c, float dark = 0.85f)
        {
            float o = st.fontSize * 0.055f; GUI.color = Color.white; st.normal.textColor = st.hover.textColor = new Color(0.03f, 0.04f, 0.09f, dark * c.a * 0.55f); for (int i = 0; i < 8; i++) { float q = i * 0.785f; GUI.Label(new Rect(r.x + Mathf.Cos(q) * o * 1.6f, r.y + Mathf.Sin(q) * o * 1.6f + o, r.width, r.height), s, st); } st.normal.textColor = st.hover.textColor = c; GUI.Label(r, s, st);
        }
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) { return; } Styles(); GUI.matrix = Matrix4x4.identity; float W = Screen.width, H = Screen.height; if (done != null && (playing || running) && !over && black < 0.999f) GUI.DrawTexture(new Rect(0, 0, W, H), done, ScaleMode.StretchToFill, false); if (tint.a > 0.003f && playing) { GUI.color = tint; GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture); GUI.color = Color.white; } if (black > 0f || over) { GUI.color = new Color(0, 0, 0, over ? 1f : black); GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture); GUI.color = Color.white; }
            float s = Mathf.Min(W / 864f, H / 1080f); bool wide = W > H * 0.8f; if (wide) s = Mathf.Min(H / 760f, W / 1200f); else s = W / 800f; if (playing && d != null) { foreach (var l in d.lines) if (t >= l.a && t < l.b) { float al = Mathf.Clamp01(Mathf.Min((t - l.a) / 0.16f, (l.b - t) / 0.18f)); var st = l.who == 1 ? sayThin : say; st.fontSize = Mathf.RoundToInt(40f * s); float long_ = st.CalcSize(new GUIContent(l.text)).x; if (long_ > W * 0.90f) st.fontSize = Mathf.FloorToInt(st.fontSize * W * 0.90f / long_); var c = Who[Mathf.Clamp(l.who, 0, 6)]; c.a = al; int rows = l.text.Split('\n').Length; float h = rows * 54f * s; Say(new Rect(0, H - (wide ? 46f : 190f) * s - h, W, h), l.text, st, c); } }
            if (!playing && !running && !over && wait > 0.8f) { say.fontSize = Mathf.RoundToInt(44f * s); Say(new Rect(0, H * 0.5f - 40f * s, W, 80f * s), new string('·', 1 + (int)(Time.unscaledTime * 3f) % 3), say, new Color(0.8f, 0.9f, 1f, 0.7f)); }
            MomentGui(W, H, s); if (hold > 0.25f) { float w = 260f * s, k = Mathf.Clamp01((hold - 0.25f) / 0.85f); var r = new Rect(W - w - 36f * s, 60f * s + (wide ? 0f : 70f * s), w, 10f * s); GUI.color = new Color(0, 0, 0, 0.5f); GUI.DrawTexture(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), Texture2D.whiteTexture); GUI.color = new Color(1f, 0.95f, 0.8f, 0.95f); GUI.DrawTexture(new Rect(r.x, r.y, r.width * k, r.height), Texture2D.whiteTexture); GUI.color = Color.white; say.fontSize = Mathf.RoundToInt(28f * s); Say(new Rect(r.x, r.y + 12f * s, w, 40f * s), skipped && !overlay ? "Skip the whole story" : "Skip", say, Color.white); }
        }

#if UNITY_EDITOR
        /// <summary>With a list of pictures to take, Play goes straight to the movies.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Straight() { if (System.IO.File.Exists("Builds/shots/movie.txt")) UnityEngine.SceneManagement.SceneManager.LoadScene(StoryFlow.CutsceneScene); }
        /// <summary>For checking against the films: "name 1 2.5 9" on each line saves a picture of those seconds.</summary>
        IEnumerator Pictures(string[] lines)
        {
            foreach (var l in lines)
            {
                var p = l.Trim().Split(' '); if (p.Length < 2) continue; yield return Load(p[0]); Open(p[0]); playing = false; running = true; sound.Stop(); for (int i = 1; i < p.Length; i++)
                { t = float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture); Show(t * 24f); yield return null; Show(t * 24f); yield return new WaitForEndOfFrame(); var old = RenderTexture.active; RenderTexture.active = done; var q = new Texture2D(done.width, done.height, TextureFormat.RGB24, false); q.ReadPixels(new Rect(0, 0, done.width, done.height), 0, 0); q.Apply(); RenderTexture.active = old; System.IO.File.WriteAllBytes("Builds/shots/mv_" + p[0].Substring(0, 6) + "_" + p[i] + ".jpg", q.EncodeToJPG(88)); Destroy(q); }
                running = false;
            }
            Debug.Log("[Movies] pictures done"); over = true;
        }
#endif
    }
}
