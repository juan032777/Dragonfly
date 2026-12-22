using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Scripting.LifecycleManagement;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// River Rapids (index8.html theme 'river'): open air over a winding river. Rocks to steer round, logs to fly over,
    /// branches to fly under, leaping fish and waterfall gates to thread. Same 3D camera and steering as the tunnel.
    /// </summary>
    [NoAutoStaticsCleanup]
    public partial class Flight3DTestLevel
    {
        static int testTheme = -1;   // editor keys 1 / 2 / 3 pick Hollow Tree / River Rapids / Treetop Sky Race in the test scene
        bool River => !FlexNyx.Gameplay.Flying.BossChase.Active && (testTheme >= 0 ? testTheme == 1 || testTheme == 5 : level != null && (level.theme == "river" || level.theme == "magmariver"));
        /// <summary>Magma River (f10, theme 'magmariver'): River Rapids recoloured into a lava river (HTML fireRecolor 'lava').</summary>
        bool Magma => !FlexNyx.Gameplay.Flying.BossChase.Active && (testTheme >= 0 ? testTheme == 5 : level != null && level.theme == "magmariver");
        bool Sky => !FlexNyx.Gameplay.Flying.BossChase.Active && (testTheme >= 0 ? testTheme == 2 || testTheme == 6 : level != null && (level.theme == "sky" || level.theme == "ashsky"));
        /// <summary>Ashstorm Canyon (f12, theme 'ashsky'): Treetop Sky Race recoloured into a burning ash sky (HTML fireRecolor 'ash').</summary>
        bool Ash => !FlexNyx.Gameplay.Flying.BossChase.Active && (testTheme >= 0 ? testTheme == 6 : level != null && level.theme == "ashsky");
        bool Climb => Throat || !FlexNyx.Gameplay.Flying.BossChase.Active && (testTheme >= 0 ? testTheme == 3 : level != null && level.theme == "climb");
        bool OpenAir => River || Sky || Climb;   // not the tunnel: no forks

        PropSet earth, riverSet;
        Transform nyxShadow;
        Material waterMat;

        float WY => NyxFlight3D.RiverWaterY;

        void BuildRiverWorld()
        {
            earth = PropSet.Load("earth"); riverSet = PropSet.Load("river");
            if (Magma) { BuildMagmaWorld(); return; }
            var sky = new Color(0.55f, 0.74f, 0.88f);
            cam.backgroundColor = sky;
            RenderSettings.fogColor = new Color(0.72f, 0.8f, 0.82f);
            RenderSettings.fogStartDistance = 20f; RenderSettings.fogEndDistance = tuning.buildAhead / S * 1.1f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.6f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.3f; sun.color = new Color(1f, 0.93f, 0.78f);
            sun.transform.rotation = Quaternion.Euler(40f, -30f, 0f); sun.transform.SetParent(transform, false);

            var root = new GameObject("River world").transform; root.SetParent(transform, false);
            float maxZ = 270f * 1.22f * LevelSeconds + tuning.buildAhead + 600f;
            // Water, sandy banks and grass, as long ribbons following the river's curve.
            waterMat = MakeMat(Color.white, 0.85f); waterMat.mainTexture = WaterTexture(); waterMat.mainTextureScale = new Vector2(1f, 1f);
            Ribbon(root, "Water", -NyxFlight3D.RiverHalfWidth, NyxFlight3D.RiverHalfWidth, WY, maxZ, waterMat, 0.02f);
            var sand = MakeMat(new Color(0.85f, 0.78f, 0.55f), 0.1f);
            Ribbon(root, "Bank L", -NyxFlight3D.RiverHalfWidth - 14f, -NyxFlight3D.RiverHalfWidth + 2f, WY - 1f, maxZ, sand, 0f);
            Ribbon(root, "Bank R", NyxFlight3D.RiverHalfWidth - 2f, NyxFlight3D.RiverHalfWidth + 14f, WY - 1f, maxZ, sand, 0f);
            var grass = MakeMat(Color.white, 0.05f); grass.mainTexture = GrassTexture(); grass.mainTextureScale = new Vector2(30f, 1f);
            Ribbon(root, "Grass L", -900f, -NyxFlight3D.RiverHalfWidth - 12f, WY - 2f, maxZ, grass, 0f);
            Ribbon(root, "Grass R", NyxFlight3D.RiverHalfWidth + 12f, 900f, WY - 2f, maxZ, grass, 0f);

            // Trees along both banks (HTML: 75% chance every 80 units on each side), bushes and rocks between.
            var rnd = new System.Random(11);
            for (float z = -40f; z < maxZ; z += 80f)
                for (int side = -1; side <= 1; side += 2)
                {
                    if (rnd.NextDouble() > 0.75) continue;
                    float tz = z + (side > 0 ? 20f : 0f), x = NyxFlight3D.RiverX(tz) + side * (NyxFlight3D.RiverHalfWidth + 30f + (float)rnd.NextDouble() * 120f);
                    var tr = Model(earth, rnd.NextDouble() < 0.6 ? "TreeOak" : "TreePine", root);
                    if (tr == null) break;
                    Fit(tr, (60f + (float)rnd.NextDouble() * 50f) / S);
                    tr.position = U(x, WY - 2f, tz); tr.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                    if (rnd.NextDouble() < 0.4)
                    {
                        var b = Model(earth, rnd.NextDouble() < 0.5 ? "Bush" : "Rock", root);
                        if (b != null) { Fit(b, (10f + (float)rnd.NextDouble() * 8f) / S); b.position = U(NyxFlight3D.RiverX(tz + 40f) + side * (NyxFlight3D.RiverHalfWidth + 16f + (float)rnd.NextDouble() * 20f), WY - 2f, tz + 40f); }
                    }
                }
            // Far hills: big soft mounds either side, out in the haze.
            var hill = MakeMat(new Color(0.32f, 0.5f, 0.38f), 0f);
            for (float z = 0f; z < maxZ; z += 260f)
                for (int side = -1; side <= 1; side += 2)
                {
                    var h = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(h.GetComponent<Collider>());
                    h.transform.SetParent(root, false); h.GetComponent<Renderer>().sharedMaterial = hill;
                    float sz = 300f + (float)rnd.NextDouble() * 300f;
                    h.transform.localScale = new Vector3(sz, sz * 0.35f, sz) / S;
                    h.transform.position = U(NyxFlight3D.RiverX(z) + side * (650f + (float)rnd.NextDouble() * 300f), WY + 20f, z + 400f);
                }
            nyxShadow = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; Destroy(nyxShadow.GetComponent<Collider>());
            nyxShadow.SetParent(transform, false); nyxShadow.localScale = new Vector3(1f, 0.02f, 0.4f);
            nyxShadow.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0f, 0.12f, 0.24f, 0.35f), 0f, true);
        }

        Material MakeMat(Color c, float smooth, bool transparent = false)
        {
            var m = new Material(ringMaterial) { color = c };
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            m.DisableKeyword("_EMISSION");
            if (transparent)
            {
                m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
                m.SetOverrideTag("RenderType", "Transparent");
                // URP Lit keeps these as float properties (SetInt would not reach them).
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f);
                m.SetShaderPassEnabled("DepthOnly", false); m.SetShaderPassEnabled("ShadowCaster", false);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
            }
            return m;
        }

        /// <summary>A flat strip from x0 to x1 (relative to the river's centre) at height y, along the whole river.</summary>
        void Ribbon(Transform parent, string name, float x0, float x1, float y, float maxZ, Material mat, float vScroll)
        {
            int n = Mathf.CeilToInt(maxZ / 40f) + 1;
            var v = new Vector3[n * 2]; var uv = new Vector2[n * 2]; var tri = new int[(n - 1) * 6];
            for (int i = 0; i < n; i++)
            {
                float z = i * 40f - 40f, c = NyxFlight3D.RiverX(z);
                v[i * 2] = U(c + x0, y, z); v[i * 2 + 1] = U(c + x1, y, z);
                uv[i * 2] = new Vector2(0f, z / 200f); uv[i * 2 + 1] = new Vector2(1f, z / 200f);
            }
            for (int i = 0, k = 0; i < n - 1; i++)
            {
                int a = i * 2;
                tri[k++] = a; tri[k++] = a + 2; tri[k++] = a + 1;
                tri[k++] = a + 1; tri[k++] = a + 2; tri[k++] = a + 3;
            }
            var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, vertices = v, uv = uv, triangles = tri };
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            if (mesh.normals[0].y < 0f) { for (int t = 0; t < tri.Length; t += 3) { int s2 = tri[t + 1]; tri[t + 1] = tri[t + 2]; tri[t + 2] = s2; } mesh.triangles = tri; mesh.RecalculateNormals(); }
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        static Texture2D WaterTexture()
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "RiverWater" };
            var px = new Color32[N * N];
            Color deep = new Color(0.15f, 0.45f, 0.68f), light = new Color(0.4f, 0.7f, 0.88f);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float n = Mathf.PerlinNoise(u * 8f, v * 3f) * 0.6f + Mathf.PerlinNoise(u * 20f + 5f, v * 6f) * 0.4f;
                    var c = Color.Lerp(deep, light, n);
                    if (Mathf.PerlinNoise(u * 30f, v * 4f + 9f) > 0.74f) c = Color.Lerp(c, Color.white, 0.6f);   // foam streaks
                    if (u < 0.06f || u > 0.94f) c = Color.Lerp(c, Color.white, 0.5f);                            // foam at the banks
                    px[y * N + x] = c;
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        static Texture2D GrassTexture()
        {
            const int N = 64;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "RiverGrass" };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float n = Mathf.PerlinNoise(x / 9f, y / 9f);
                    px[y * N + x] = Color.Lerp(new Color(0.21f, 0.48f, 0.18f), new Color(0.32f, 0.6f, 0.24f), n);
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        /// <summary>Scales a model so its height is h (Unity units), resting on its origin.</summary>
        static void Fit(Transform t, float h)
        {
            var rs = t.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float cur = Mathf.Max(0.001f, b.size.y / Mathf.Max(0.001f, t.lossyScale.y));
            t.localScale = Vector3.one * (h / cur);
        }

        bool MakeRiverView(Obj3D o)
        {
            float c = NyxFlight3D.RiverX(o.z), span = (NyxFlight3D.RiverHalfWidth + 40f) * 2f;
            switch (o.kind)
            {
                case Obj3DKind.Rock:
                {
                    var t = (Magma ? MagmaModel("CinderRock") : null) ?? Model(earth, "RockBig", transform) ?? Prim(PrimitiveType.Sphere, transform, new Color(0.5f, 0.52f, 0.56f));
                    Fit(t, o.r * 1.6f / S);
                    t.position = U(o.x, WY + o.r * 0.3f, o.z);
                    t.rotation = Quaternion.Euler(0f, o.z * 7f % 360f, 0f);
                    o.view = t; return true;
                }
                case Obj3DKind.Log:
                {
                    var t = (Magma ? MagmaModel("BasaltBeam") : null) ?? Model(riverSet, "RiverLog", transform) ?? Prim(PrimitiveType.Cube, transform, new Color(0.45f, 0.28f, 0.14f));
                    t.localScale = new Vector3(span / S, 24f / S, 24f / S);
                    t.position = U(c, WY - 14f, o.z);
                    o.view = t; return true;
                }
                case Obj3DKind.Branch:
                {
                    if (Magma) { o.view = MagmaBeam(span, 18f, U(c, WY - 76f, o.z)); return true; }
                    o.view = Tiled("LeafyBranch", span, 18f, U(c, WY - 76f, o.z), o.z, new Color(0.3f, 0.6f, 0.25f)); return true;
                }
                case Obj3DKind.Fish:
                {
                    var t = (Magma ? MagmaModel("Magmite") : null) ?? Model(riverSet, "Fish", transform) ?? Prim(PrimitiveType.Capsule, transform, new Color(0.9f, 0.5f, 0.2f));
                    t.localScale = Vector3.one * (26f / S);
                    t.gameObject.SetActive(false);
                    o.view = t; return true;
                }
                case Obj3DKind.Gate:
                {
                    o.view = Waterfall(o, c); return true;
                }
            }
            return false;
        }

        /// <summary>A curtain of falling water across the river with a round opening (HTML: radius 24 around the ring), under a rock ledge.</summary>
        Transform Waterfall(Obj3D o, float c)
        {
            var holder = new GameObject("Waterfall").transform; holder.SetParent(transform, false);
            float x0 = c - NyxFlight3D.RiverHalfWidth - 20f, x1 = c + NyxFlight3D.RiverHalfWidth + 20f, top = WY - 118f, hole = 24f;
            float hx = o.x, hy = WY - o.y;
            // A smooth round opening: fan from the hole's circle out to the curtain's edges (corners included),
            // instead of square cells that left a stepped edge.
            var verts = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
            var angles = new List<float>();
            for (int i = 0; i < 72; i++) angles.Add(i / 72f * Mathf.PI * 2f);
            foreach (var cx in new[] { x0, x1 }) foreach (var cy in new[] { top, WY })
            { float a = Mathf.Atan2(cy - hy, cx - hx); if (a < 0f) a += Mathf.PI * 2f; angles.Add(a); }
            angles.Sort();
            Vector2 Edge(float a)
            {
                float dx = Mathf.Cos(a), dy = Mathf.Sin(a), t = float.MaxValue;
                if (dx > 1e-5f) t = Mathf.Min(t, (x1 - hx) / dx); else if (dx < -1e-5f) t = Mathf.Min(t, (x0 - hx) / dx);
                if (dy > 1e-5f) t = Mathf.Min(t, (WY - hy) / dy); else if (dy < -1e-5f) t = Mathf.Min(t, (top - hy) / dy);
                return new Vector2(hx + dx * t, hy + dy * t);
            }
            void Add(Vector2 p) { verts.Add(U(p.x, p.y, o.z)); uv.Add(new Vector2((p.x - x0) / 40f, (p.y - top) / 40f)); }
            for (int i = 0; i < angles.Count; i++)
            {
                float a0 = angles[i], a1 = angles[(i + 1) % angles.Count];
                int b = verts.Count;
                Add(new Vector2(hx + Mathf.Cos(a0) * hole, hy + Mathf.Sin(a0) * hole)); Add(Edge(a0));
                Add(new Vector2(hx + Mathf.Cos(a1) * hole, hy + Mathf.Sin(a1) * hole)); Add(Edge(a1));
                tris.AddRange(new[] { b, b + 1, b + 2, b + 2, b + 1, b + 3 });
            }
            var mesh = new Mesh { name = "Waterfall", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(verts); mesh.SetUVs(0, uv); mesh.SetTriangles(tris, 0);
            var nrm = new Vector3[verts.Count]; for (int i = 0; i < nrm.Length; i++) nrm[i] = Vector3.back;   // faces the camera
            mesh.normals = nrm; mesh.RecalculateBounds();
            var go = new GameObject("Curtain"); go.transform.SetParent(holder, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            if (fallMat == null)
            {
                fallMat = MakeMat(Magma ? new Color(1f, 0.55f, 0.2f, 0.75f) : new Color(0.55f, 0.75f, 0.95f, 0.5f), 0.8f, true);
                fallMat.SetFloat("_Cull", 0f);   // seen from either side
                fallMat.mainTexture = Magma ? LavaTexture() : WaterTexture(); fallMat.mainTextureScale = new Vector2(1f, 0.5f);
                if (Magma) { fallMat.EnableKeyword("_EMISSION"); fallMat.SetTexture("_EmissionMap", fallMat.mainTexture); fallMat.SetColor("_EmissionColor", Color.white * 1.4f); }
            }
            go.AddComponent<MeshRenderer>().sharedMaterial = fallMat;
            if (Magma) MagmaBeam(x1 - x0, 16f, U(c, top + 2f, o.z)).SetParent(holder, true);
            else Tiled("Lintel", x1 - x0, 16f, U(c, top + 2f, o.z), o.z, new Color(0.5f, 0.52f, 0.56f)).SetParent(holder, true);
            var glow = fx.Glow(holder, new Color(1f, 0.9f, 0.55f) * 0.35f, hole * 2.6f / S);
            glow.transform.position = U(hx, hy, o.z - 1f);
            return holder;
        }
        Material fallMat;

        /// <summary>Lays a 1-unit-long model end to end across the river at its natural proportions (size = its thickness).</summary>
        Transform Tiled(string name, float span, float size, Vector3 centre, float z, Color fallback)
        {
            var holder = new GameObject(name).transform; holder.SetParent(transform, false);
            float s = size / S, len = span / S;
            int n = Mathf.Max(1, Mathf.CeilToInt(len / s));
            for (int i = 0; i < n; i++)
            {
                var t = Model(riverSet, name, holder) ?? Prim(PrimitiveType.Cube, holder, fallback);
                t.localScale = Vector3.one * s;
                t.position = centre + new Vector3(-len / 2f + (i + 0.5f) * (len / n), 0f, 0f);
                t.localRotation = Quaternion.Euler(0f, (i * 37) % 2 == 0 ? 0f : 180f, 0f);
            }
            return holder;
        }

        void StepRiverViews()
        {
            foreach (var o in sim.Objects)
            {
                if (o.kind != Obj3DKind.Fish || o.view == null || !o.alive) continue;
                bool show = o.ph > 0f && o.ph < 1f;
                o.view.gameObject.SetActive(show);
                if (!show) continue;
                var f = NyxFlight3D.FishPos(o);
                o.view.position = U(f.x, f.y, o.z);
                // Head along the arc: up as it leaves the water, down as it dives back in.
                o.view.rotation = Quaternion.Euler(0f, o.dir > 0 ? 180f : 0f, 0f) * Quaternion.Euler(0f, 0f, (-0.9f + o.ph * 1.8f) * Mathf.Rad2Deg * -1f);
            }
            if (fallMat != null) fallMat.mainTextureOffset = new Vector2(0f, Time.time * 1.2f);
            if (waterMat != null) { waterMat.mainTextureOffset = new Vector2(0f, -Time.time * (Magma ? 0.06f : 0.15f)); if (Magma) waterMat.SetTextureOffset("_EmissionMap", waterMat.mainTextureOffset); }
            if (nyxShadow != null) nyxShadow.position = U(sim.PX, WY - 0.5f, sim.CamZ + tuning.nyxDistance);
        }
    }
}
