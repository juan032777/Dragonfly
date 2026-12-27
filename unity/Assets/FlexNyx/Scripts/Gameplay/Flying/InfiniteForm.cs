using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// Nyx's Infinite Dragonfly look. The transformation takes about 3 seconds while the level keeps moving:
    /// she glows until she is solid white (0-1 s), the white shell breaks off and drifts away behind her (1 s),
    /// lightning strikes her (1.9 s), and she comes out glowing yellow with an aura, rising sparks, a gold streak and
    /// lightning crackling round her (from 2.3 s until the power ends). Flex, riding her, is not changed.
    /// The level calls Begin, then Tick every frame with the seconds since it began, then End.
    /// </summary>
    [NoAutoStaticsCleanup] // only constant colours and a cached texture are static
    public partial class InfiniteForm : MonoBehaviour
    {
        public const float ShellAt = 1.0f, StrikeAt = 1.9f, GoldAt = 2.3f;

        static readonly Color Gold = new Color(1f, 0.8f, 0.16f), GoldGlow = new Color(1f, 0.72f, 0.12f);
        static readonly Color Bolt = new Color(0.75f, 0.9f, 1f);

        LevelFx fx;
        Renderer[] body;                      // Nyx only (not Flex)
        Material[][] original, instance;
        Color[][] originalColor;
        bool active, shellDone, struck;
        float lastT;

        // Effects
        Renderer aura, flame;
        LineRenderer strike, strikeBranch;
        readonly List<LineRenderer> arcs = new List<LineRenderer>();
        readonly float[] arcTimer = new float[4];
        float strikeT = -1f, arcCool;
        Material beamMat, shellMat;

        class Piece { public Transform t; public Vector3 v, spin; public float life; public MaterialPropertyBlock mpb; public Renderer r; }
        readonly List<Piece> pieces = new List<Piece>();

        /// <summary>White screen flash (0..1) for the level's HUD to draw.</summary>
        public float Flash { get; private set; }
        /// <summary>Camera shake the level should add, then reset with TakeShake.</summary>
        float shake;
        public float TakeShake() { float s = shake; shake = 0f; return s; }
        public bool Active => active;

        public void Init(LevelFx effects, IEnumerable<Renderer> nyxBody, CharacterRig nyxRig = null)
        {
            fx = effects; rig = nyxRig;
            body = new List<Renderer>(nyxBody).ToArray();
        }

        // ---------------------------------------------------------------- begin / end

        /// <param name="now">Already gold (after the long scene): no white, no shell, no strike.</param>
        /// <param name="bolt">The scene is switched off: lightning strikes her at once and she is gold half a second later. Start the clock at StrikeAt.</param>
        public void Begin(bool now = false, bool bolt = false)
        {
            if (active || body == null) return;
            active = true; shellDone = false; struck = false; strikeT = -1f; lastT = 0f; Flash = now || bolt ? 0f : 0.35f; if (bolt) { shellDone = true; lastT = StrikeAt; } else if (now) { shellDone = struck = true; lastT = GoldAt + 1f; }
            original = new Material[body.Length][]; instance = new Material[body.Length][]; originalColor = new Color[body.Length][];
            for (int i = 0; i < body.Length; i++)
            {
                var r = body[i];
                if (r == null) continue;
                original[i] = r.sharedMaterials;
                instance[i] = new Material[original[i].Length];
                originalColor[i] = new Color[original[i].Length];
                for (int k = 0; k < original[i].Length; k++)
                {
                    var m = new Material(original[i][k]);
                    originalColor[i][k] = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
                    m.EnableKeyword("_EMISSION");
                    instance[i][k] = m;
                }
                r.sharedMaterials = instance[i];
            }
            EnsureEffects(); GoldReady();
            aura.enabled = true; flame.enabled = false;
        }

        public void End()
        {
            if (!active) return;
            active = false; GoldOff();
            for (int i = 0; i < body.Length; i++)
            {
                if (body[i] != null && original[i] != null) body[i].sharedMaterials = original[i];
                if (instance[i] != null) foreach (var m in instance[i]) Destroy(m);
            }
            if (aura != null) { aura.enabled = false; flame.enabled = false; }
            if (strike != null) { strike.enabled = false; strikeBranch.enabled = false; }
            foreach (var a in arcs) a.enabled = false;
            Flash = 0f;
        }

        void OnDestroy()
        {
            GoldGone();
            foreach (var p in pieces) if (p.t != null) Destroy(p.t.gameObject);
        }

        // ---------------------------------------------------------------- every frame

        /// <param name="t">Seconds since Begin (game time, so pausing holds it).</param>
        /// <param name="at">Nyx's centre in the world.</param>
        /// <param name="scroll">How fast the world slides left, in units a second.</param>
        public void Tick(float t, Vector3 at, float scroll)
        {
            float dt = Mathf.Max(0f, t - lastT); lastT = t; lookedAt = at; lookedT = t; lookedScroll = scroll;
            StepPieces(dt, scroll);
            Flash = Mathf.MoveTowards(Flash, 0f, Time.deltaTime * 2.8f);
            if (!active) return;

            // 1. Glow up to solid white, pulling light in.
            if (t < ShellAt)
            {
                float w = Mathf.SmoothStep(0f, 1f, t / ShellAt);
                Paint(w, Color.white, Color.white * (0.3f + w * 2.6f));
                Glow(aura, at, Color.white, 1.2f + w * 1.4f, 0.15f + w * 0.5f);
                if (Random.value < 0.8f)
                {
                    var dir = (Vector3)Random.insideUnitCircle.normalized;
                    fx.Mote(at + dir * 1.3f, -dir * 2.6f, new Color(1f, 1f, 1f, 0.9f), 0.08f, 0.45f);
                }
                return;
            }

            // 2. The white shell breaks off and drifts behind her.
            if (!shellDone) { shellDone = true; ReleaseShell(scroll); fx.Play("Shatter", 0.9f, 0f); fx.Burst(at, Color.white, 30, 3.4f, 0.14f, 0.6f); shake = 0.15f; }
            if (t < StrikeAt)
            {
                float k = (t - ShellAt) / (StrikeAt - ShellAt);
                Paint(1f, new Color(1f, 0.97f, 0.88f), Color.white * Mathf.Lerp(1.6f, 1.1f, k));
                Glow(aura, at, new Color(1f, 0.97f, 0.85f), 2.0f, 0.35f + 0.1f * Mathf.Sin(t * 30f));
                return;
            }

            // 3. Lightning strikes her.
            if (!struck)
            {
                struck = true; strikeT = 0f;
                Flash = 0.95f; shake = 0.45f;
                fx.Play("Thunder", 1f, 0f);
                fx.Burst(at, Gold, 40, 4.2f, 0.2f, 0.8f);
                fx.Burst(at, Bolt, 24, 3f, 0.12f, 0.5f);
            }
            if (strikeT >= 0f)
            {
                strikeT += dt;
                bool on = strikeT < 0.4f;
                strike.enabled = strikeBranch.enabled = on;
                if (on && (Time.frameCount % 3 == 0 || strikeT < dt * 1.5f)) DrawStrike(at);
                if (on) { strike.widthMultiplier = Mathf.Lerp(0.28f, 0.06f, strikeT / 0.4f); strikeBranch.widthMultiplier = strike.widthMultiplier * 0.5f; }
                if (!on) strikeT = -1f;
            }

            // 4. Gold: glowing yellow with an aura, rising sparks, a gold streak and crackling lightning.
            float g = Mathf.SmoothStep(0f, 1f, (t - StrikeAt) / (GoldAt - StrikeAt));
            float pulse = 0.5f + 0.5f * Mathf.Sin(t * 9f);
            if (rig != null) { GoldPaint(g); Glow(aura, at, Gold, 2.3f * MetreOr1, 0.10f * g); goldG = g; return; }
            Paint(1f, Color.Lerp(new Color(1f, 0.97f, 0.88f), Gold, g), Color.Lerp(Color.white * 1.1f, GoldGlow * (1.3f + 0.6f * pulse), g));
            Glow(aura, at, Gold, 2.3f + 0.15f * pulse, 0.26f + 0.12f * pulse * Random.Range(0.8f, 1f));
            flame.enabled = true;
            flame.transform.position = at + new Vector3(0f, 0.35f, 0.05f);
            flame.transform.localScale = new Vector3(1.7f + 0.1f * pulse, 2.7f + 0.3f * Random.value, 1f);
            LevelFx.SetGlow(flame, new Color(1f, 0.85f, 0.25f, 0.18f + 0.1f * Random.value));

            // Rising aura sparks (the flame) and a gold streak off her tail.
            if (Random.value < 0.6f)
            {
                var o = new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(-0.35f, 0.1f), -0.1f);
                fx.Mote(at + o, new Vector3(-scroll * 0.25f, Random.Range(1.6f, 2.8f), 0f), Color.Lerp(Gold, Color.white, Random.value * 0.5f), Random.Range(0.05f, 0.1f), 0.45f);
            }
            fx.Mote(at + new Vector3(-0.45f, Random.Range(-0.08f, 0.08f), 0f), new Vector3(-scroll, Random.Range(-0.15f, 0.15f), 0f), new Color(1f, 0.82f, 0.3f, 0.55f), 0.1f, 0.3f);
            Crackle(at, dt);
        }

        // ---------------------------------------------------------------- pieces of the white shell

        void ReleaseShell(float scroll)
        {
            foreach (var r in body)
            {
                if (r == null) continue;
                Mesh baked = null;
                Transform frame = r.transform;
                if (r is SkinnedMeshRenderer smr) { baked = new Mesh(); smr.BakeMesh(baked, true); }
                else if (r.TryGetComponent<MeshFilter>(out var mf) && mf.sharedMesh != null)
                {
                    baked = Instantiate(mf.sharedMesh);
                    var s = frame.lossyScale; var vs = baked.vertices;
                    for (int i = 0; i < vs.Length; i++) vs[i] = Vector3.Scale(vs[i], s);
                    baked.vertices = vs;
                }
                if (baked == null) continue;
                Shatter(baked, frame.position, frame.rotation, scroll);
                Destroy(baked);
            }
        }

        /// <summary>Cuts the mesh into chunks by a 3 x 3 x 3 grid over its bounds; each chunk flies off on its own.</summary>
        void Shatter(Mesh mesh, Vector3 pos, Quaternion rot, float scroll)
        {
            var v = mesh.vertices; var n = mesh.normals; var tris = mesh.triangles;
            var b = mesh.bounds;
            var groups = new Dictionary<int, List<int>>();
            for (int i = 0; i < tris.Length; i += 3)
            {
                var c = (v[tris[i]] + v[tris[i + 1]] + v[tris[i + 2]]) / 3f;
                var q = new Vector3((c.x - b.min.x) / Mathf.Max(1e-4f, b.size.x), (c.y - b.min.y) / Mathf.Max(1e-4f, b.size.y), (c.z - b.min.z) / Mathf.Max(1e-4f, b.size.z));
                int key = Mathf.Clamp((int)(q.x * 3f), 0, 2) + Mathf.Clamp((int)(q.y * 3f), 0, 2) * 3 + Mathf.Clamp((int)(q.z * 3f), 0, 2) * 9;
                if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<int>();
                list.Add(i);
            }
            Vector3 centreWorld = pos + rot * b.center;
            foreach (var g in groups.Values)
            {
                if (g.Count < 2) continue;
                var pv = new List<Vector3>(g.Count * 3); var pn = new List<Vector3>(g.Count * 3); var pt = new List<int>(g.Count * 3);
                Vector3 mid = Vector3.zero;
                foreach (int i in g) mid += v[tris[i]] + v[tris[i + 1]] + v[tris[i + 2]];
                mid /= g.Count * 3f;
                foreach (int i in g)
                    for (int k = 0; k < 3; k++)
                    {
                        pt.Add(pv.Count);
                        pv.Add(v[tris[i + k]] - mid);
                        pn.Add(n.Length > 0 ? n[tris[i + k]] : Vector3.up);
                    }
                var m = new Mesh { indexFormat = pv.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
                m.SetVertices(pv); m.SetNormals(pn); m.SetTriangles(pt, 0); m.RecalculateBounds();

                var go = new GameObject("Shell piece");
                go.transform.SetPositionAndRotation(pos + rot * mid, rot);
                go.AddComponent<MeshFilter>().sharedMesh = m;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = shellMat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var outward = (go.transform.position - centreWorld); outward.z = 0f;
                outward = outward.sqrMagnitude > 1e-4f ? outward.normalized : (Vector3)Random.insideUnitCircle.normalized;
                pieces.Add(new Piece
                {
                    t = go.transform, r = mr, mpb = new MaterialPropertyBlock(), life = Random.Range(1.0f, 1.5f),
                    v = outward * Random.Range(0.8f, 1.7f) + new Vector3(-scroll * 0.55f, Random.Range(0.2f, 0.7f), Random.Range(-0.3f, 0.3f)),
                    spin = Random.insideUnitSphere * 260f,
                });
                var made = pieces[pieces.Count - 1];
                made.mpb.SetColor("_BaseColor", Color.white); mr.SetPropertyBlock(made.mpb);
            }
        }

        void StepPieces(float dt, float scroll)
        {
            for (int i = pieces.Count - 1; i >= 0; i--)
            {
                var p = pieces[i];
                p.life -= dt;
                if (p.life <= 0f || p.t == null) { if (p.t != null) { Destroy(p.t.GetComponent<MeshFilter>().sharedMesh); Destroy(p.t.gameObject); } pieces.RemoveAt(i); continue; }
                p.v += new Vector3(-scroll * 0.25f, -1.2f, 0f) * dt;   // the world slides away and they fall a little
                p.t.position += p.v * dt;
                p.t.rotation *= Quaternion.Euler(p.spin * dt);
                p.t.localScale = Vector3.one * Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(p.life / 1.0f));
                float a = Mathf.Clamp01(p.life / 0.6f);
                p.mpb.SetColor("_BaseColor", new Color(1f, 1f, 1f, a));
                p.r.SetPropertyBlock(p.mpb);
                if (Random.value < 0.08f && fx != null) fx.Mote(p.t.position, p.v * 0.3f, new Color(1f, 1f, 1f, a), 0.06f, 0.35f);
            }
        }

        // ---------------------------------------------------------------- lightning

        void DrawStrike(Vector3 at)
        {
            // From well above the screen down to Nyx, jagged, with one branch.
            var top = at + new Vector3(Random.Range(-1.2f, 1.2f), 9f, -0.2f);
            Jag(strike, top, at, 12, 0.45f);
            var mid = strike.GetPosition(5);
            Jag(strikeBranch, mid, mid + new Vector3(Random.Range(-2f, 2f), Random.Range(-2.5f, -1.2f), 0f), 6, 0.3f);
        }

        static void Jag(LineRenderer lr, Vector3 a, Vector3 b, int segs, float rough)
        {
            lr.positionCount = segs + 1;
            var side = Vector3.Cross(b - a, Vector3.forward).normalized;
            for (int i = 0; i <= segs; i++)
            {
                float k = i / (float)segs;
                float off = (i == 0 || i == segs) ? 0f : Random.Range(-rough, rough) * Mathf.Sin(k * Mathf.PI) * 1.4f;
                lr.SetPosition(i, Vector3.Lerp(a, b, k) + side * off);
            }
        }

        /// <summary>Short electric arcs that flicker on and off round her body.</summary>
        void Crackle(Vector3 at, float dt)
        {
            arcCool -= dt;
            if (arcCool <= 0f)
            {
                arcCool = Random.Range(0.05f, 0.22f);
                int i = Random.Range(0, arcs.Count);
                arcTimer[i] = Random.Range(0.06f, 0.12f);
            }
            for (int i = 0; i < arcs.Count; i++)
            {
                arcTimer[i] -= dt;
                bool on = arcTimer[i] > 0f;
                arcs[i].enabled = on;
                if (!on) continue;
                float r = Random.Range(0.45f, 0.8f), a0 = Random.Range(0f, Mathf.PI * 2f), span = Random.Range(0.6f, 1.2f);
                arcs[i].positionCount = 6;
                for (int k = 0; k < 6; k++)
                {
                    float a = a0 + span * k / 5f;
                    arcs[i].SetPosition(k, at + new Vector3(Mathf.Cos(a) * r * 1.2f, Mathf.Sin(a) * r * 0.8f, -0.3f) + (Vector3)Random.insideUnitCircle * 0.07f);
                }
                arcs[i].widthMultiplier = Random.Range(0.04f, 0.08f);
            }
        }

        // ---------------------------------------------------------------- helpers

        void Paint(float w, Color baseTarget, Color emission)
        {
            for (int i = 0; i < body.Length; i++)
            {
                if (instance[i] == null) continue;
                for (int k = 0; k < instance[i].Length; k++)
                {
                    var m = instance[i][k];
                    var c = Color.Lerp(originalColor[i][k], baseTarget, w);
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); else m.color = c;
                    if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emission);
                }
            }
        }

        static void Glow(Renderer r, Vector3 at, Color c, float size, float alpha)
        {
            r.enabled = true;
            r.transform.position = at + new Vector3(0f, 0f, 0.1f);
            r.transform.localScale = Vector3.one * size;
            LevelFx.SetGlow(r, new Color(c.r, c.g, c.b, alpha));
        }

        void EnsureEffects()
        {
            if (aura != null) return;
            aura = fx.Glow(transform, Color.white, 2f);
            flame = fx.Glow(transform, Gold, 2f);
            flame.enabled = false;

            // Beams: additive, soft across their width.
            var src = aura.sharedMaterial;
            beamMat = new Material(src) { mainTexture = BeamTex() };
            LevelFx.SetGlow(aura, Color.white);
            strike = Line("Lightning", new Color(0.85f, 0.93f, 1f));
            strikeBranch = Line("Lightning branch", new Color(0.7f, 0.85f, 1f));
            for (int i = 0; i < 4; i++) arcs.Add(Line("Arc", i % 2 == 0 ? Bolt : new Color(1f, 0.95f, 0.6f)));

            // Shell: unlit white that can fade out.
            var unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            shellMat = new Material(unlit) { color = Color.white };
            if (shellMat.HasProperty("_Surface"))
            {
                shellMat.SetFloat("_Surface", 1f); shellMat.SetFloat("_Blend", 0f); shellMat.SetFloat("_Cull", 0f);
                shellMat.SetOverrideTag("RenderType", "Transparent");
                shellMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                shellMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                shellMat.SetInt("_ZWrite", 0);
                shellMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                shellMat.renderQueue = 3000;
            }
        }

        LineRenderer Line(string name, Color c)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = new Material(beamMat);
            LevelFx.SetGlow(lr, c);
            lr.useWorldSpace = true;
            lr.numCapVertices = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.textureMode = LineTextureMode.Stretch;
            lr.enabled = false;
            return lr;
        }

        static Texture2D beamTex;
        static Texture2D BeamTex()
        {
            if (beamTex != null) return beamTex;
            beamTex = new Texture2D(4, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 32; y++)
            {
                float d = Mathf.Abs((y + 0.5f) / 32f * 2f - 1f);
                float a = Mathf.Clamp01(1f - d); a = a * a * (3f - 2f * a);
                for (int x = 0; x < 4; x++) beamTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            beamTex.Apply();
            return beamTex;
        }
    }
}
