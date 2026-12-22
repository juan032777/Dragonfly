using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// Treetop Sky Race (index8.html theme 'sky'): open sky above the forest roof. Tall tree spires, bird flocks crossing,
    /// drifting seed pods, and race gates whose ring counts double.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        PropSet skySet;
        readonly List<Transform> clouds = new List<Transform>();
        float CY => NyxFlight3D.SkyCanopyY;

        void BuildSkyWorld()
        {
            earth = PropSet.Load("earth"); skySet = PropSet.Load("sky");
            if (Ash) { BuildAshWorld(); return; }
            cam.backgroundColor = new Color(0.5f, 0.75f, 0.94f);
            RenderSettings.fogColor = new Color(0.78f, 0.87f, 0.95f);
            RenderSettings.fogStartDistance = 25f; RenderSettings.fogEndDistance = tuning.buildAhead / S * 1.15f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.62f, 0.68f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.35f; sun.color = new Color(1f, 0.96f, 0.85f);
            sun.transform.rotation = Quaternion.Euler(35f, 30f, 0f); sun.transform.SetParent(transform, false);

            var root = new GameObject("Sky world").transform; root.SetParent(transform, false);
            float maxZ = 300f * 1.3f * LevelSeconds + tuning.buildAhead + 600f;
            // The forest roof: a green floor at canopy height covered in round treetops.
            var roof = MakeMat(Color.white, 0.05f); roof.mainTexture = CanopyTexture(); roof.mainTextureScale = new Vector2(40f, 1f);
            SkyRibbon(root, -1200f, 1200f, CY + 6f, maxZ, roof);
            var tops = new GameObject("Treetops").transform; tops.SetParent(root, false);
            var rnd = new System.Random(21);
            for (float z = -40f; z < maxZ; z += 55f)
                for (int b = 0; b < 4; b++)
                {
                    var t = Model(skySet, "Canopy", tops);
                    if (t == null) break;
                    float x = NyxFlight3D.SkyX(z) + ((float)rnd.NextDouble() - 0.5f) * 640f, size = 26f + (float)rnd.NextDouble() * 26f;
                    t.localScale = Vector3.one * (size / S);
                    t.position = U(x, CY + 4f, z + (float)rnd.NextDouble() * 40f);
                    t.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                }
            // Snowy mountains far off on both sides.
            var rockM = MakeMat(new Color(0.55f, 0.65f, 0.78f), 0.05f); var snowM = MakeMat(new Color(0.93f, 0.96f, 1f), 0.2f);
            for (float z = 0f; z < maxZ; z += 340f)
                for (int side = -1; side <= 1; side += 2)
                {
                    float h = 260f + (float)rnd.NextDouble() * 260f, w = h * 1.4f;
                    var m = Cone(root, rockM); m.localScale = new Vector3(w, h, w) / S;
                    var pos = U(NyxFlight3D.SkyX(z) + side * (900f + (float)rnd.NextDouble() * 400f), CY + 20f, z + 500f);
                    m.position = pos;
                    var cap = Cone(root, snowM); cap.localScale = new Vector3(w * 0.3f, h * 0.3f, w * 0.3f) / S;
                    cap.position = pos + new Vector3(0f, h * 0.7f / S + 0.02f, 0f);
                }
            // Clouds drifting high above.
            for (float z = 0f; z < maxZ; z += 160f)
            {
                var c = Model(skySet, "Cloud", root);
                if (c == null) break;
                c.localScale = Vector3.one * ((60f + (float)rnd.NextDouble() * 70f) / S);
                c.position = U(NyxFlight3D.SkyX(z) + ((float)rnd.NextDouble() - 0.5f) * 900f, CY - 200f - (float)rnd.NextDouble() * 180f, z + 300f);
                clouds.Add(c);
            }
            nyxShadow = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; Destroy(nyxShadow.GetComponent<Collider>());
            nyxShadow.SetParent(transform, false); nyxShadow.localScale = new Vector3(1f, 0.02f, 0.4f);
            nyxShadow.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0f, 0.15f, 0f, 0.3f), 0f, true);
        }

        Transform Cone(Transform parent, Material m)
        {
            // A simple 12-sided cone, base at the origin, 1 tall and 1 wide.
            const int N = 12;
            var v = new List<Vector3> { new Vector3(0f, 1f, 0f) }; var tri = new List<int>();
            for (int i = 0; i <= N; i++) { float a = i / (float)N * Mathf.PI * 2f; v.Add(new Vector3(Mathf.Cos(a) * 0.5f, 0f, Mathf.Sin(a) * 0.5f)); }
            for (int i = 1; i <= N; i++) { tri.Add(0); tri.Add(i + 1); tri.Add(i); }
            var mesh = new Mesh(); mesh.SetVertices(v); mesh.SetTriangles(tri, 0); mesh.RecalculateNormals();
            var go = new GameObject("Mountain"); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = m; mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        void SkyRibbon(Transform parent, float x0, float x1, float y, float maxZ, Material mat)
        {
            int n = Mathf.CeilToInt(maxZ / 40f) + 1;
            var v = new Vector3[n * 2]; var uv = new Vector2[n * 2]; var tri = new int[(n - 1) * 6];
            for (int i = 0; i < n; i++)
            {
                float z = i * 40f - 40f, c = NyxFlight3D.SkyX(z);
                v[i * 2] = U(c + x0, y, z); v[i * 2 + 1] = U(c + x1, y, z);
                uv[i * 2] = new Vector2(0f, z / 120f); uv[i * 2 + 1] = new Vector2(1f, z / 120f);
            }
            for (int i = 0, k = 0; i < n - 1; i++) { int a = i * 2; tri[k++] = a; tri[k++] = a + 2; tri[k++] = a + 1; tri[k++] = a + 1; tri[k++] = a + 2; tri[k++] = a + 3; }
            var mesh = new Mesh { name = "Canopy roof", indexFormat = IndexFormat.UInt32, vertices = v, uv = uv, triangles = tri };
            mesh.RecalculateNormals();
            if (mesh.normals[0].y < 0f) { for (int t2 = 0; t2 < tri.Length; t2 += 3) { int s2 = tri[t2 + 1]; tri[t2 + 1] = tri[t2 + 2]; tri[t2 + 2] = s2; } mesh.triangles = tri; mesh.RecalculateNormals(); }
            mesh.RecalculateBounds();
            var go = new GameObject("Canopy roof"); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        static Texture2D CanopyTexture()
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "Canopy" };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float n = Mathf.PerlinNoise(x / 10f, y / 10f) * 0.7f + Mathf.PerlinNoise(x / 3f + 9f, y / 3f) * 0.3f;
                    px[y * N + x] = Color.Lerp(new Color(0.1f, 0.3f, 0.09f), new Color(0.3f, 0.6f, 0.22f), n);
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        bool MakeSkyView(Obj3D o)
        {
            switch (o.kind)
            {
                case Obj3DKind.Spire:
                {
                    if (Ash) { o.view = AshSpire(o); return true; }
                    var t = Model(skySet, "Spire", transform) ?? Prim(PrimitiveType.Cylinder, transform, new Color(0.45f, 0.3f, 0.16f));
                    t.localScale = Vector3.one * (o.y / S);   // crown centre at the spire's height, crown radius ~26 like the HTML
                    t.position = U(o.x, CY + 6f, o.z);
                    t.rotation = Quaternion.Euler(0f, o.z * 13f % 360f, 0f);
                    o.view = t; return true;
                }
                case Obj3DKind.Birds:
                {
                    var flock = new GameObject("Birds").transform; flock.SetParent(transform, false);
                    for (int b = 0; b < 3; b++)
                    {
                        var t = (Ash ? AshModel("EmberBat", flock) : null) ?? Model(skySet, "Bird", flock) ?? Prim(PrimitiveType.Sphere, flock, new Color(0.23f, 0.23f, 0.3f));
                        t.localScale = Vector3.one * (20f / S);
                    }
                    flock.gameObject.SetActive(false);
                    o.view = flock; return true;
                }
                case Obj3DKind.Pod:
                {
                    var t = (Ash ? AshModel("FireWisp", transform) : null) ?? Model(skySet, "SeedPod", transform) ?? Prim(PrimitiveType.Sphere, transform, Color.white);
                    t.localScale = Vector3.one * ((Ash ? 30f : 24f) / S);
                    fx.Glow(t, Ash ? new Color(1f, 0.5f, 0.15f) * 0.5f : new Color(1f, 1f, 1f) * 0.25f, Ash ? 2f : 1.4f);
                    o.view = t; return true;
                }
                case Obj3DKind.RaceGate:
                {
                    var t = Model(skySet, "RaceGate", transform) ?? Prim(PrimitiveType.Cube, transform, new Color(1f, 0.4f, 0.3f));
                    t.localScale = new Vector3(84f / S, (o.y + 34f) / S, 1.2f);
                    t.position = U(o.x, CY + 4f, o.z);
                    o.view = t; return true;
                }
            }
            return false;
        }

        void StepSkyViews()
        {
            float tt = Time.time;
            foreach (var o in sim.Objects)
            {
                if (o.view == null) continue;
                if (o.kind == Obj3DKind.Birds)
                {
                    bool show = o.alive && o.ph > 0f && o.ph < 1f;
                    o.view.gameObject.SetActive(show);
                    if (!show) continue;
                    for (int b = 0; b < 3 && b < o.view.childCount; b++)
                    {
                        var bp = NyxFlight3D.BirdPos(o, b);
                        var bt = o.view.GetChild(b);
                        if ((o.down & (1 << b)) != 0) { bt.gameObject.SetActive(false); continue; }
                        bt.position = U(bp.x, CY - bp.y, o.z);
                        bt.rotation = Ash ? Quaternion.Euler(0f, 0f, Mathf.Sin(tt * 14f + b) * 12f)   // ember bats face Nyx, wings out
                                          : Quaternion.Euler(Mathf.Sin(tt * 14f + b) * 28f, o.dir > 0 ? 180f : 0f, 0f);   // wing-beat roll
                        if (Ash) bt.localScale = new Vector3(20f / S * (0.75f + 0.25f * Mathf.Sin(tt * 18f + b)), 20f / S, 20f / S) * 1.3f;
                    }
                }
                else if (o.kind == Obj3DKind.RaceGate) o.view.gameObject.SetActive(o.z - sim.CamZ > 120f);   // HTML hides the gate as it reaches the camera
                else if (o.kind == Obj3DKind.Pod)
                {
                    o.view.position = U(o.x, CY - (o.y + Mathf.Sin(o.ph) * 6f), o.z);
                    o.view.rotation = Quaternion.Euler(0f, o.ph * 20f, o.ph * 15f);
                }
            }
            for (int i = 0; i < clouds.Count; i++) clouds[i].position += new Vector3(Time.deltaTime * 0.3f, 0f, 0f);
            if (nyxShadow != null) nyxShadow.position = U(sim.PX, CY + 3f, sim.CamZ + tuning.nyxDistance);
        }
    }
}
