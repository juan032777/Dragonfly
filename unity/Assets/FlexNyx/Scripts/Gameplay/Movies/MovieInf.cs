using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Movies
{
    /// <summary>Nyx turns Infinite for the first time (claude/infinite-dragonfly.md): a movie shown over the level it happens in. Everything that isn't camera, light or pose is made here by the film's clock.</summary>
    public partial class MoviePlayer
    {
        const string InfFilm = "10_infinite"; const float InfCatch = 2f, InfShell = 5.2f, InfSolid = 6.4f, InfEye = 9.62f, InfBurst = 10f, InfDash = 13.5f, InfEnd = 14f;
        bool overlay; readonly System.Collections.Generic.List<GameObject> hiddenCams = new System.Collections.Generic.List<GameObject>(); readonly System.Collections.Generic.List<Light> hiddenLights = new System.Collections.Generic.List<Light>(); bool hadFog;
        /// <summary>Shows one movie over the running level, then gives the level its camera back.</summary>
        public static MoviePlayer Over(string film, System.Action whenOver)
        {
            var m = new GameObject("Movie over the level").AddComponent<MoviePlayer>(); m.overlay = true; Layer = 30; m.hadFog = RenderSettings.fog; foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled) m.hiddenLights.Add(l); foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None)) m.hiddenCams.Add(c.gameObject);
            m.finished = () => { m.GiveBack(); whenOver?.Invoke(); }; m.list = new[] { film }; m.Build(); m.cam.cullingMask = 1 << Layer; m.StartCoroutine(m.Run()); return m;
        }
        /// <summary>Gets the files ready while she still chases the bolt, so the movie starts at once.</summary>
        public static IEnumerator Prepare() { yield return MovieFiles.Fetch(InfFilm); foreach (var f in new[] { "c_nyxinf", "c_flexinf", "InfShell" }) if (!Made(f)) yield return MovieFiles.Fetch(f); }
        void GiveBack() { foreach (var c in hiddenCams) if (c != null) c.SetActive(true); foreach (var l in hiddenLights) if (l != null) l.enabled = true; RenderSettings.fog = hadFog; Layer = 0; Destroy(gameObject); }

        GoldFlame infFlame; Material infSky, infShard; GameObject infSkyView, infShardView; Color tint; readonly System.Collections.Generic.List<Vector3> infBody = new System.Collections.Generic.List<Vector3>();
        void InfOpen()
        {
            infSky = new Material(Resources.Load<Shader>(Dir + "MovieStormSky")); infSky.SetTexture("_Cloud", skyMat.GetTexture("_Cloud")); infSkyView = Thing("Storm sky", sky.GetComponent<MeshFilter>().sharedMesh, infSky, false); infFlame = new GoldFlame(stage, true, Layer) { cam = cam, size = new Vector2(8.6f, 8.6f) }; foreach (var a_ in actors.Values) infFlame.body.Add(a_.View);
            var raw = MovieFiles.Get("InfShell"); if (raw == null) return; int nu = System.BitConverter.ToInt32(raw, 0), nv = System.BitConverter.ToInt32(raw, 4), ni = System.BitConverter.ToInt32(raw, 8), at = 12; var c0 = new Vector4[120]; var sv = new Vector4[120]; Vector4 R4() { var v = new Vector4(System.BitConverter.ToSingle(raw, at), System.BitConverter.ToSingle(raw, at + 4), System.BitConverter.ToSingle(raw, at + 8), System.BitConverter.ToSingle(raw, at + 12)); at += 16; return v; } for (int i = 0; i < nu; i++) c0[i] = R4(); for (int i = 0; i < nu; i++) sv[i] = R4();
            var m = new Mesh { name = "Shell" }; m.SetVertexBufferParams(nv, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float16, 4), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4)); m.SetVertexBufferData(raw, at, 0, nv * 12, 0, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds); MovieMesh.Fill(m, raw, at + nv * 12, ni, nv > 65535); m.bounds = new Bounds(Vector3.zero, Vector3.one * 999f); m.UploadMeshData(true);
            infShard = new Material(Resources.Load<Shader>(Dir + "MovieShards")); infShard.SetVectorArray("_PcC", c0); infShard.SetVectorArray("_PcV", sv); infShardView = Thing("Shell pieces", m, infShard, false); infShardView.SetActive(false); MovieFiles.Forget("InfShell");
        }
        void InfClose() { infFlame?.Drop(); infFlame = null; }

        static readonly Vector3 OrbC = Hx("#ffc840"), OrbL = Hx("#ffd050"), VoltC = Hx("#6fb4ff"), StrikeC = Hx("#ffe9b0"), RingG = Hx("#ffd070"), One3 = new Vector3(1f, 1f, 1f);
        void InfShow()
        {
            MovieActor ny = null; foreach (var q in actors.Values) if (q.cast.mesh.name == "nyxinf" && (q.Shown || ny == null)) ny = q; if (ny == null || infFlame == null) return; float u = t - InfBurst; bool gold = t >= InfBurst + 0.03f; float g = GoldLights.S(t, InfBurst, InfBurst + 0.4f); var rnd = new System.Random((int)(t * 12f)); float Q(float a_, float b_) => a_ + (b_ - a_) * (float)rnd.NextDouble();
            foreach (var q in actors.Values) if (q.cast.mesh.name == "nyxinf")
                {
                    float wx = t < InfShell ? -9f : t < InfSolid + 0.1f ? -3.6f + 5.2f * Mathf.Pow(GoldLights.S(t, InfShell + 0.02f, InfSolid), 0.85f) : 9f, cr = t > 7.9f ? 0.28f * GoldLights.S(t, 7.95f, 8.1f) + 0.42f * GoldLights.S(t, 8.55f, 8.7f) + 0.60f * GoldLights.S(t, 9.05f, 9.2f) + 1.6f * GoldLights.S(t, 9.35f, 9.95f) : 0f; int eyes = 0; if (t > InfEye - 0.02f) foreach (var n in new[] { "eyeo", "iris", "irisl", "pupil", "white" }) eyes |= 1 << Mathf.Max(0, q.cast.Mat(n));
                    q.Extra = !gold; q.Set("_InfOn", gold ? 0f : 1f); q.Set("_InfA", new Vector4(wx, cr, 0.0016f + 0.0034f * GoldLights.S(t, 8.5f, 9.95f), (0.85f + 0.5f * GoldLights.S(t, 9.2f, 10f)) * (1f + 0.35f * Mathf.Sin(t * 17f)) * 0.75f)); q.Set("_Skip", gold ? 0f : q.cast.Mat("spark")); q.Set("_Eyes", eyes); q.Done();
                }
            var M = ny.at; var centre = M.MultiplyPoint3x4(new Vector3(-0.05f, 0.35f, 0f)); var mid = fx.Px(centre); char shot = t < 2.3f ? 'A' : t < InfShell ? 'B' : t < 6.35f ? 'C' : t < 7.75f ? 'D' : t < InfBurst ? 'E' : t < 11.75f ? 'F' : 'G';
            // the sky
            sky.SetActive(false); SkyView(infSky); Vector2 cc = shot >= 'F' ? new Vector2(mid.x / 864f + 0.5f, 0.625f - mid.y / 864f) : new Vector2(0.5f, 0.42f); float ring = u < 0f ? 0f : 0.60f * (1f - Mathf.Exp(-u * 3.4f)) + 0.018f * u, bolt = Mathf.Max(0f, 1f - Mathf.Abs(t - 4.35f) / 0.14f) * 0.25f + Mathf.Max(0f, 1f - Mathf.Abs(t - 8.4f) / 0.14f) * 0.16f; Vector4 drift = Vector4.zero; for (int i = 0; i < 2; i++) { float sp = i == 0 ? 0.05f : 0.11f, sc = i == 0 ? 1.9f : 2.9f, ox, oy; if (shot == 'D' || shot == 'E') { ox = i * 13f; oy = (t - 6.35f) * (shot == 'D' ? 5.2f : 6.5f) * (1f + i * 0.7f) * 0.45f; } else { ox = t * sp * (shot == 'A' ? 1.8f : 1f) * sc + i * 13f + shot; oy = i * 7f; } drift[i * 2] = ox; drift[i * 2 + 1] = oy; }
            infSky.SetVector("_S0", new Vector4(GoldLights.S(t, InfBurst, InfBurst + 0.5f), t, Mathf.Max(0f, u), 0f)); infSky.SetVector("_S1", new Vector4(cc.x, cc.y, ring, bolt)); infSky.SetVector("_S2", drift);
            // the shell flies apart
            if (infShardView != null) { bool on = u >= 0f && u < 1.35f; if (infShardView.activeSelf != on) infShardView.SetActive(on); if (on) infShard.SetFloat("_U", u); }
            // the flame
            infFlame.On = gold; infFlame.centre = M.MultiplyPoint3x4(new Vector3(0.5f, 0.2f, 0f)); infFlame.centre = M.MultiplyPoint3x4(new Vector3(0.45f, 0.15f, 0f)); infFlame.strength = Mathf.Min(1f, g * (1f + 0.06f * Mathf.Sin(t * 21f))); infFlame.height = Mathf.Min(1.02f * (1f + 0.9f * Mathf.Exp(-Mathf.Max(0f, u - 0.05f) * 2.6f)), 430f / Mathf.Max(60f, fx.fo / Mathf.Max(0.5f, mid.z))) * (0.93f + 0.07f * Mathf.Sin(t * 19f)); infFlame.lean = t > 12.9f ? 0.25f : 0f; infFlame.clock = t;
            // the thunderbird's bolt
            if (t < InfCatch + 0.12f && t > 0.2f) { var ob = U3(1.55f + 4.2f * (1f - GoldLights.S(t, 0.2f, 1.95f)), -0.05f, 0.05f + 0.55f * (1f - GoldLights.S(t, 0.2f, 1.9f))); float k = 1f - GoldLights.S(t, InfCatch, InfCatch + 0.12f); fx.Shine(ob, 0.17f, OrbC, 2.2f * k, 900f, false); fx.Shine(ob, 0.52f, OrbC, 0.55f * k, 900f, false); fx.Shine(ob, 1.28f, OrbC, 0.22f * k, 900f, false); for (int i = 0; i < 5; i++) { float a_ = Q(0f, 6.28f), r_ = 0.4f * Q(1.1f, 2.3f); GoldLights.Bolt(fx, ob, ob + (fx.R * Mathf.Cos(a_) + fx.U * Mathf.Sin(a_)) * r_, rnd, 0.012f, 0.13f, 6, k, One3, OrbL); } }
            // lightning on her
            int many = gold ? 1 : t > InfCatch && t < InfShell + 0.9f ? 3 + (int)(6f * GoldLights.S(t, 2.1f, 4.8f)) : 0; float amp = gold ? g * 0.6f : 1f - GoldLights.S(t, InfShell + 0.2f, InfShell + 0.9f); if (many > 0 && amp > 0f)
            {
                infBody.Clear(); for (int b = 0; b < ny.world.Length; b++) { string n = ny.cast.bones[b]; if (n.StartsWith("lid") || n.StartsWith("low") || n.StartsWith("brow") || n == "root") continue; Vector3 p = ny.world[b].GetColumn(3); infBody.Add(p + new Vector3(Q(-1f, 1f), Q(-1f, 1f), Q(-1f, 1f)) * 0.22f); if (n.StartsWith("wing")) infBody.Add(p + (Vector3)ny.world[b].GetColumn(1) * Q(0.4f, 1.6f)); }
                for (int i = 0; i < many; i++) { var a_ = infBody[rnd.Next(infBody.Count)]; for (int tr = 0; tr < 8; tr++) { var b_ = infBody[rnd.Next(infBody.Count)]; float m_ = (a_ - b_).magnitude; if (m_ < 0.45f || m_ > 1.5f) continue; var toward = -fx.F * 0.35f; GoldLights.Bolt(fx, a_ + toward, b_ + toward, rnd, 0.017f * Q(0.6f, 1.1f), 0.15f, 8, amp, One3, VoltC, 0.25f); break; } }
            }
            if (gold) { var body = M * Matrix4x4.Rotate(Quaternion.Euler(0f, -90f, 0f)); GoldLights.Draw(fx, body, t, u, g, 0f, 1f, t < InfDash + 0.2f); }
            // streaks of air
            bool fall = shot == 'D' || shot == 'E'; if (fall || t > InfDash) { var q = new System.Random((int)(t * 24f)); float P(float a_, float b_) => a_ + (b_ - a_) * (float)q.NextDouble(); var c_ = fall ? One3 : Hx("#ffe0a0") * 1.2f; for (int i = 0; i < (fall ? 16 : 40); i++) { if (fall) { float x = P(0f, 864f), y = P(-60f, 1080f); fx.Streak(x, y, x + 4f, y + P(60f, 200f), 1.2f, P(0.08f, 0.3f), c_, 0f); } else { float a_ = P(0f, 6.28f), rr = P(0.25f, 0.9f) * 1080f, cs = Mathf.Cos(a_), sn = Mathf.Sin(a_); fx.Streak(432f + cs * rr, 486f + sn * rr, 432f + cs * rr * 1.35f, 486f + sn * rr * 1.35f, 1.2f, P(0.08f, 0.3f), c_, 0f); } } }
            // the strike, and the one flash
            tint = Color.clear; if (u >= 0f && u < 0.42f)
            {
                float k = Mathf.Exp(-u * 6.5f); var q = new System.Random((int)(u * 12f) + 50); float up = (640f - mid.y) / Mathf.Max(1f, fx.fo / mid.z); GoldLights.Bolt(fx, centre + fx.U * up + fx.R * 0.4f, centre, q, 0.075f * k + 0.01f, 0.075f, 15, 1.4f * k, One3, StrikeC, 0.7f); GoldLights.Bolt(fx, centre + fx.U * up - fx.R * 0.7f, centre, q, 0.03f * k + 0.006f, 0.09f, 13, k, One3, StrikeC, 0.4f);
                fx.Ring(centre, u * 2300f, 26f + u * 115f, RingG, k); fx.Shine(centre, 1.05f, RingG, 1.3f * k, 400f, false); float fl = Mathf.Max(0f, 1f - u / 0.24f) * (FlexNyx.Save.GameState.Data.Realm("earth").softFlash ? 0.25f : 0.80f); tint = new Color(1f, 1f, 0.94f, fl);
            }
            if (t >= InfCatch && t < InfCatch + 0.35f) flash += (Vector4)(Hx("#ffe2a0") * (0.5f * (1f - (t - InfCatch) / 0.35f))); if (t > InfDash + 0.16f) tint = new Color(1f, 0.906f, 0.584f, GoldLights.S(t, InfDash + 0.16f, InfDash + 0.36f));
        }
        static Vector3 U3(float x, float y, float z) => new Vector3(-x, z, -y);
    }
}
