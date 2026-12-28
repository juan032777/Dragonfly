using System.Collections.Generic;
using FlexNyx.Gameplay.Movies;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay
{
    /// <summary>
    /// How Infinite Nyx looks while you play, the same as in the film (claude/infinite-dragonfly.md): her own body in gold with the dark violet stripes kept,
    /// a crown and a tail tip of lightning, the sharp flame, stars that circle her, small lightning, and the flame beam she breathes.
    /// </summary>
    public partial class InfiniteForm
    {
        CharacterRig rig; readonly List<GameObject> crown = new List<GameObject>(); GoldFlame blaze; MovieFx lights, front; Material lightMat, fireMat; GameObject lightView, frontView, beamView; Mesh beamMesh; Transform head, tail, mouth; float metre = 1f, goldG, lookedT, lookedScroll; Vector3 lookedAt; bool built;
        readonly List<GameObject> hitViews = new List<GameObject>(); readonly List<Mesh> hitMesh = new List<Mesh>(); MaterialPropertyBlock block;
        /// <summary>How big one of the film's metres is here.</summary>
        float MetreOr1 => rig != null && built ? metre : 1f;
        /// <summary>Her colours in gold: body colour, light, how strong.</summary>
        static readonly Dictionary<string, (string c, string e, float k)> Colours = new Dictionary<string, (string, string, float)> { { "violet", ("#ffc21a", "#ffa400", 0.22f) }, { "dviolet", ("#3a1a78", "#5a2ac8", 0.16f) }, { "lilac", ("#fff0a8", "#ffd860", 0.30f) }, { "gold", ("#fff3c0", "#ffcf40", 0.40f) }, { "dark", ("#2a1450", null, 0f) }, { "glow", ("#bff4ff", "#4fd0ff", 1.1f) }, { "eyeo", ("#0f5ad0", "#1c7cff", 0.4f) }, { "iris", ("#4fd8ff", "#4fd8ff", 0.8f) }, { "irisl", ("#d8fbff", "#b8f6ff", 0.9f) }, { "beetle", ("#fff0a8", "#ffd860", 0.5f) }, { "vein", ("#fff6d0", "#ffd040", 0.6f) }, { "wing0", ("#ffb020", "#ff9c10", 0.35f) }, { "wing1", ("#ffc83a", "#ffb020", 0.35f) }, { "wing2", ("#ffdf6a", "#ffcc40", 0.35f) }, { "wing3", ("#fff0a0", "#ffe070", 0.4f) }, { "wing4", ("#e8fbff", "#a8ecff", 0.45f) }, { "wing5", ("#9fe8ff", "#58c8ff", 0.6f) } };
        static string Part(Material m) { string n = m.name; int i = n.IndexOf("Nyx_", System.StringComparison.Ordinal); if (i < 0) return ""; i += 4; int j = i; while (j < n.Length && char.IsLetterOrDigit(n[j])) j++; return n.Substring(i, j - i); }

        void GoldReady()
        {
            if (rig == null) return; if (!built)
            {
                built = true; block = new MaterialPropertyBlock(); head = rig.Bone("head"); tail = rig.Bone("tail5"); Crown(); blaze = new GoldFlame(transform, false) { size = new Vector2(7.8f, 7.6f), behind = 0.35f }; foreach (var r in body) if (r != null) blaze.body.Add(r); foreach (var c in crown) blaze.body.Add(c.GetComponent<Renderer>());
                lightMat = new Material(Resources.Load<Shader>("Movies/MovieFx")); lightMat.SetFloat("_ZT", (float)CompareFunction.LessEqual); lightMat.SetFloat("_Gam", 1f); lightMat.SetFloat("_DepOn", 0f); lightMat.renderQueue = 3010; lights = new MovieFx(); front = new MovieFx(); lightView = View("Gold lights", lights.Mesh, lightMat); frontView = View("Beam lights", front.Mesh, lightMat);
                fireMat = new Material(Resources.Load<Shader>("Movies/MovieFire")); fireMat.SetFloat("_ZT", (float)CompareFunction.LessEqual); fireMat.SetFloat("_Gam", 1f); fireMat.SetFloat("_DepOn_", 0f); fireMat.renderQueue = 3005; beamMesh = Four(); beamView = View("Flame beam", beamMesh, fireMat); beamView.SetActive(false);
            }
            foreach (var c in crown) c.SetActive(false); goldG = 0f; beamK = 0f; hits.Clear(); for (int i = 0; i < instance.Length; i++) if (instance[i] != null) foreach (var m in instance[i]) if (m.HasProperty("_BaseColor")) { }
        }
        static Mesh Four() => new Mesh { name = "Four corners", vertices = new Vector3[4], uv = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 99999f) };
        GameObject View(string n, Mesh m, Material mat) { var g = new GameObject(n); g.transform.SetParent(transform, false); g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; g.SetActive(false); return g; }

        /// <summary>The crown of lightning on her head and the bolt at the end of her tail (Tools/movies/inf_cast.py): each belongs to one bone.</summary>
        void Crown()
        {
            var raw = Resources.Load<TextAsset>("Movies/NyxCrown")?.bytes; SkinnedMeshRenderer sk = null; foreach (var r in body) if (r is SkinnedMeshRenderer q && q.sharedMesh != null && (sk == null || q.bones.Length > sk.bones.Length)) sk = q; if (raw == null || sk == null || head == null || tail == null) return;
            float F(int i) => System.BitConverter.ToSingle(raw, 4 + i * 4); int n = System.BitConverter.ToInt32(raw, 0); Vector3 h0 = new Vector3(F(0), F(1), F(2)), t0 = new Vector3(F(3), F(4), F(5)); int hi = System.Array.IndexOf(sk.bones, head), ti = System.Array.IndexOf(sk.bones, tail); if (hi < 0 || ti < 0) return; var bp = sk.sharedMesh.bindposes; Vector3 H1 = bp[hi].inverse.GetColumn(3), T1 = bp[ti].inverse.GetColumn(3);
            // from her own metres to the mesh: same turn as the model's, found from three known directions
            var up = sk.transform.InverseTransformDirection(rig.Model.TransformDirection(Vector3.up)).normalized; Vector3 a = (h0 - t0), b = (H1 - T1); float u = b.magnitude / a.magnitude; var turn = Quaternion.LookRotation(b, up) * Quaternion.Inverse(Quaternion.LookRotation(a, Vector3.up)); Vector3 To(Vector3 p) => H1 + turn * (p - h0) * u; metre = u * sk.transform.lossyScale.x;
            var src = Resources.Load<Material>("ShaderKeep/LitGlow"); var mat = new Material(src) { name = "Nyx crown" }; mat.SetColor("_BaseColor", new Color(1f, 0.97f, 0.85f)); mat.color = new Color(1f, 0.97f, 0.85f); mat.SetColor("_EmissionColor", new Color(1.5f, 1.2f, 0.42f)); mat.EnableKeyword("_EMISSION");
            for (int k = 0; k < 2; k++) { var v = new List<Vector3>(); var nr = new List<Vector3>(); var ix = new List<int>(); var m4 = bp[k == 0 ? hi : ti]; for (int i = 0; i < n; i++) { int o = 6 + i * 7; if ((int)F(o + 6) != k) continue; ix.Add(v.Count); v.Add(m4.MultiplyPoint3x4(To(new Vector3(F(o), F(o + 1), F(o + 2))))); nr.Add(m4.MultiplyVector(turn * new Vector3(F(o + 3), F(o + 4), F(o + 5))).normalized); } var m = new Mesh { name = k == 0 ? "Crown" : "Tail bolt" }; m.SetVertices(v); m.SetNormals(nr); m.SetTriangles(ix, 0); m.RecalculateBounds(); var g = new GameObject(m.name); g.transform.SetParent(k == 0 ? head : tail, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; crown.Add(g); }
            mouth = new GameObject("Mouth").transform; mouth.SetParent(head, false); mouth.localPosition = bp[hi].MultiplyPoint3x4(To(new Vector3(-0.93f, 0.04f, 0f)));
        }

        void GoldPaint(float g)
        {
            if (rig != null) rig.PartsOff = true; foreach (var c in crown) if (!c.activeSelf) c.SetActive(true); for (int i = 0; i < body.Length; i++)
            {
                if (instance[i] == null) continue; for (int k = 0; k < instance[i].Length; k++)
                {
                    var m = instance[i][k]; var was = originalColor[i][k]; Color c = was, e = Color.black; if (Colours.TryGetValue(Part(original[i][k]), out var q)) { c = Outfits.Hex(q.c); c.a = was.a; if (q.e != null) e = Outfits.Hex(q.e) * q.k; } c = Color.Lerp(new Color(1f, 0.97f, 0.88f, was.a), c, g); e = Color.Lerp(Color.white * 1.1f, e, g);
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); else m.color = c; if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", e);
                }
            }
        }
        void GoldOff() { if (rig != null) rig.PartsOff = false; foreach (var c in crown) if (c != null) c.SetActive(false); if (blaze != null) blaze.On = false; if (lightView != null) { lightView.SetActive(false); frontView.SetActive(false); beamView.SetActive(false); } foreach (var h in hitViews) h.SetActive(false); goldG = 0f; }
        void GoldGone() { blaze?.Drop(); blaze = null; }

        // ---------------------------------------------------------------- the flame beam

        public struct Struck { public Vector3 at; public float size, age, seed; public bool big; }
        readonly List<Struck> hits = new List<Struck>(); float beamK, beamLen = 1f, beamAge, bangSeed; Vector3 beamDir = Vector3.forward; bool beamOn;
        public Vector3 Mouth => mouth != null ? mouth.position : lookedAt; public bool Blazing => beamK > 0.05f; public float Metre => metre;
        /// <summary>Call every frame while she breathes fire; `at` is where the beam ends, `touch` whether it burns something there.</summary>
        public void Breathe(Vector3 dir, float length, bool touch) { if (!beamOn) { beamAge = 0f; } beamOn = true; beamDir = dir.normalized; beamLen = Mathf.Lerp(beamLen, length, beamAge < 0.05f ? 1f : 0.35f); touching = touch; } bool touching;
        /// <summary>A ball of fire where something bursts.</summary>
        public void Bang(Vector3 at, float size) { if (hits.Count < 8) hits.Add(new Struck { at = at, size = size, seed = bangSeed = (bangSeed + 3.7f) % 40f, big = true }); }

        void LateUpdate()
        {
            if (!active || rig == null || !built || goldG <= 0f) { return; } var cam = Camera.main; if (cam == null || !cam.isActiveAndEnabled) return; float t = lookedT, dt = Mathf.Min(Time.deltaTime, 0.05f), g = goldG, burst = t - StrikeAt;
            // her place and turn from the bones, so it is right in every level
            Vector3 f = head != null && tail != null ? (head.position - tail.position) : Vector3.right; if (f.sqrMagnitude < 1e-4f) f = Vector3.right; f.Normalize(); var turn = Quaternion.LookRotation(f, Mathf.Abs(f.y) > 0.95f ? cam.transform.up : Vector3.up); var body_ = Matrix4x4.TRS(lookedAt, turn, Vector3.one * metre);
            blaze.cam = cam; blaze.On = true; blaze.metre = metre; blaze.clock = t; blaze.centre = lookedAt - f * (0.35f * metre); blaze.strength = Mathf.Min(1f, g * (1f + 0.06f * Mathf.Sin(t * 21f))); blaze.height = 1.02f * (1f + 0.9f * Mathf.Exp(-Mathf.Max(0f, burst - 0.3f) * 2.6f)) * (0.93f + 0.07f * Mathf.Sin(t * 19f)); blaze.lean = Mathf.Clamp(-lookedScroll * 0.03f, -0.35f, 0.35f);
            float focal = 540f / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad); lights.Begin(cam.transform, focal); GoldLights.Draw(lights, body_, t, Mathf.Max(0f, burst - 0.2f), g, 1f, metre, false);
            // golden streaks behind her
            for (int i = 0; i < 3; i++) { Vector3 side = turn * new Vector3(i == 0 ? 0f : i == 1 ? 0.16f : -0.16f, 0.1f, -2.1f) * metre; lights.Trail(lookedAt + side, lookedAt + side - f * ((2.2f + 2.6f * Mathf.Clamp01(lookedFast)) * metre), (i == 0 ? 0.10f : 0.035f) * metre, (i == 0 ? 0.07f : 0.18f) * g, new Vector3(1f, 0.45f, 0.05f), new Vector3(1f, 0.75f, 0.3f), true); } lights.End(); if (!lightView.activeSelf) lightView.SetActive(true);
            // the beam
            beamK = Mathf.MoveTowards(beamK, beamOn ? 1f : 0f, dt * (beamOn ? 20f : 9f)); beamAge += dt; var rnd = new System.Random((int)(Time.time * 15f)); float N() => (float)rnd.NextDouble() * 2f - 1f; front.Begin(cam.transform, focal); Eye(cam); bool show = beamK > 0.02f; if (beamView.activeSelf != show) beamView.SetActive(show); if (show)
            {
                Vector3 o = Mouth, end = o + beamDir * beamLen; float r0 = 0.16f * metre, r1 = 0.55f * metre * (0.92f + 0.08f * Mathf.Sin(t * 31f)); Card(beamMesh, cam, o, beamDir, beamLen, r0, r1); fireMat.SetVector("_O", new Vector4(o.x, o.y, o.z, beamLen)); block.SetVector("_O", new Vector4(o.x, o.y, o.z, beamLen)); block.SetVector("_Dr", new Vector4(beamDir.x, beamDir.y, beamDir.z, r0)); block.SetVector("_P", new Vector4(r1, t, beamK, 0f)); beamView.GetComponent<MeshRenderer>().SetPropertyBlock(block);
                Vector3 a = Vector3.Cross(beamDir, cam.transform.up).normalized, b = Vector3.Cross(beamDir, a); float flat = Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow(Vector3.Dot(beamDir, (o + beamDir * beamLen * 0.4f - cam.transform.position).normalized), 2f)));      // seen from behind, the lightning would pile up to one white pole
                for (int s = 0; s < (flat < 0.6f ? 2 : 4); s++) { Vector3 was = o; int n = Mathf.Clamp((int)(beamLen * Mathf.Lerp(0.25f, 1f, flat) / (0.55f * metre)), 5, 22); for (int i = 1; i <= n; i++) { float u = i / (float)n * beamLen, rr = (r0 + (r1 - r0) * (1f - Mathf.Exp(-u * 1.1f / metre))) * (1.05f + 0.45f * Mathf.Abs(N())), an = s * 1.571f + u / metre * 1.35f - t * 9f + N() * 0.5f; var p = o + beamDir * u + (a * Mathf.Cos(an) + b * Mathf.Sin(an)) * rr; front.Trail(was, p, 0.016f * metre, Mathf.Lerp(0.35f, 0.8f, flat) * beamK, new Vector3(0.07f, 0.4f, 1f), new Vector3(0.8f, 0.92f, 1f), true); was = p; } }
                front.Shine(o, 0.55f * metre, new Vector3(1f, 0.35f, 0.05f), 0.5f * beamK, 200f, true); if (touching) { front.Shine(end, 1.3f * metre, new Vector3(1f, 0.35f, 0.05f), 0.45f * beamK, 300f, false); for (int i = 0; i < 5; i++) { var q = end + new Vector3(N(), N(), N()) * (0.9f * metre); GoldLights.Bolt(front, end, q, rnd, 0.018f * metre, 0.2f, 5, 0.9f * beamK, new Vector3(0.8f, 0.92f, 1f), new Vector3(0.07f, 0.4f, 1f)); } for (int i = 0; i < 7; i++) { var q = new Vector3(N(), N(), N()).normalized; front.Trail(end + q * (0.5f * metre), end + q * ((0.9f + 0.9f * (float)rnd.NextDouble()) * metre), 0.03f * metre, 0.8f * beamK, new Vector3(1f, 0.4f, 0.05f), new Vector3(1f, 0.8f, 0.4f), true); } }
            }
            beamOn = false; int ball = 0; if (show && touching) Ball(ball++, cam, Mouth + beamDir * beamLen, 0.75f * metre, 0.12f, 7f); for (int i = hits.Count - 1; i >= 0; i--) { var h = hits[i]; h.age += dt * 1.9f; hits[i] = h; if (h.age >= 1f) { hits.RemoveAt(i); continue; } Ball(ball++, cam, h.at, h.size * (0.55f + 0.6f * Mathf.Sqrt(h.age)), h.age, h.seed); front.Ring(h.at, focal / Mathf.Max(1f, front.Depth(h.at)) * h.size * (0.6f + 2.6f * h.age), 8f + 14f * h.age, new Vector3(1f, 0.62f, 0.18f), 0.6f * (1f - h.age)); }
            for (int i = ball; i < hitViews.Count; i++) if (hitViews[i].activeSelf) hitViews[i].SetActive(false); front.End(); frontView.SetActive(show || ball > 0);
        }
        /// <summary>0 to 1: how much faster than usual she flies; the trail grows with it.</summary>
        public float Fast { set => lookedFast = value; } float lookedFast;
        void Eye(Camera cam) { Vector3 e = cam.transform.position, f = cam.transform.forward; fireMat.SetVector("_MvEye", e); fireMat.SetVector("_MvFwd", f); lightMat.SetVector("_MvEye", e); lightMat.SetVector("_MvFwd", f); }
        static void Card(Mesh m, Camera cam, Vector3 o, Vector3 dir, float L, float r0, float r1) { var v = (o + dir * L * 0.5f - cam.transform.position).normalized; var s = dir - v * Vector3.Dot(v, dir); float q = s.magnitude; s = q > 0.05f ? s / q : cam.transform.up; var u = Vector3.Cross(v, s); float rr = Mathf.Max(r0, r1) * 1.45f * 1.3f, hx = rr * 1.4f; Vector3 a = o - dir * 0f, b = o + dir * L; m.vertices = new[] { a - s * hx - u * rr * 1.3f, b + s * hx - u * rr * 1.3f, b + s * hx + u * rr * 1.3f, a - s * hx + u * rr * 1.3f }; }
        void Ball(int i, Camera cam, Vector3 p, float R, float age, float seed)
        {
            while (hitViews.Count <= i) { var m = Four(); hitMesh.Add(m); hitViews.Add(View("Fire ball", m, fireMat)); } var C = cam.transform; float h = R * 1.5f; p -= C.forward * (0.3f * metre); hitMesh[i].vertices = new[] { p + (-C.right - C.up) * h, p + (C.right - C.up) * h, p + (C.right + C.up) * h, p + (-C.right + C.up) * h }; block.SetVector("_P", new Vector4(0f, Time.time, 1f, 1f)); block.SetVector("_Q", new Vector4(age, seed, 0f, 0f)); hitViews[i].GetComponent<MeshRenderer>().SetPropertyBlock(block); if (!hitViews[i].activeSelf) hitViews[i].SetActive(true);
        }
    }
}
