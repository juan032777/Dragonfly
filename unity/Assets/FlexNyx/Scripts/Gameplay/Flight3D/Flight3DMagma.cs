using FlexNyx.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// Magma River (index8.html f10, theme 'magmariver' = the river recoloured by fireRecolor 'lava'): a glowing lava river
    /// between scorched basalt banks, rock bars to fly over, basalt beams to fly under, leaping magmites and lava falls.
    /// The rules are River Rapids' exactly.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        PropSet magmaCinder, magmaTube, magmaFire;

        Transform MagmaModel(string name)
        {
            var t = Model(magmaTube, name, transform) ?? Model(magmaCinder, name, transform) ?? Model(magmaFire, name, transform);
            return t;
        }

        /// <summary>A basalt beam across the river (size = its thickness).</summary>
        Transform MagmaBeam(float span, float size, Vector3 centre)
        {
            var t = MagmaModel("BasaltBeam") ?? Prim(PrimitiveType.Cube, transform, new Color(0.16f, 0.1f, 0.09f));
            t.localScale = new Vector3(span / S, size / S, size / S);
            t.position = centre;
            return t;
        }

        void BuildMagmaWorld()
        {
            magmaCinder = PropSet.Load("cinder"); magmaTube = PropSet.Load("lavatube"); magmaFire = PropSet.Load("fire");
            var sky = new Color(0.32f, 0.1f, 0.06f);
            cam.backgroundColor = sky;
            RenderSettings.fogColor = new Color(0.3f, 0.1f, 0.06f);
            RenderSettings.fogStartDistance = 16f; RenderSettings.fogEndDistance = tuning.buildAhead / S * 1.05f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.24f, 0.18f);
            var sun = new GameObject("Volcano glow").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.0f; sun.color = new Color(1f, 0.62f, 0.4f);
            sun.transform.rotation = Quaternion.Euler(35f, -30f, 0f); sun.transform.SetParent(transform, false);
            var under = new GameObject("Lava light").AddComponent<Light>();
            under.type = LightType.Directional; under.intensity = 0.55f; under.color = new Color(1f, 0.4f, 0.12f);
            under.transform.rotation = Quaternion.Euler(-60f, 10f, 0f); under.transform.SetParent(transform, false);   // lights things from below, off the lava

            var root = new GameObject("Magma river world").transform; root.SetParent(transform, false);
            float maxZ = 270f * 1.22f * LevelSeconds + tuning.buildAhead + 600f;
            waterMat = MakeMat(Color.white, 0.6f); waterMat.mainTexture = LavaTexture();
            waterMat.EnableKeyword("_EMISSION"); waterMat.SetTexture("_EmissionMap", waterMat.mainTexture); waterMat.SetColor("_EmissionColor", Color.white * 1.3f);
            Ribbon(root, "Lava", -NyxFlight3D.RiverHalfWidth, NyxFlight3D.RiverHalfWidth, WY, maxZ, waterMat, 0f);
            var crust = MakeMat(new Color(0.16f, 0.09f, 0.08f), 0.1f);
            Ribbon(root, "Bank L", -NyxFlight3D.RiverHalfWidth - 14f, -NyxFlight3D.RiverHalfWidth + 2f, WY - 1f, maxZ, crust, 0f);
            Ribbon(root, "Bank R", NyxFlight3D.RiverHalfWidth - 2f, NyxFlight3D.RiverHalfWidth + 14f, WY - 1f, maxZ, crust, 0f);
            var ash = MakeMat(Color.white, 0.05f); ash.mainTexture = AshTexture(); ash.mainTextureScale = new Vector2(30f, 1f);
            Ribbon(root, "Ash L", -900f, -NyxFlight3D.RiverHalfWidth - 12f, WY - 2f, maxZ, ash, 0f);
            Ribbon(root, "Ash R", NyxFlight3D.RiverHalfWidth + 12f, 900f, WY - 2f, maxZ, ash, 0f);

            // Basalt spires and ember-rocks along the banks where the river had trees.
            var rnd = new System.Random(11);
            for (float z = -40f; z < maxZ; z += 80f)
                for (int side = -1; side <= 1; side += 2)
                {
                    if (rnd.NextDouble() > 0.6) continue;
                    float tz = z + (side > 0 ? 20f : 0f), x = NyxFlight3D.RiverX(tz) + side * (NyxFlight3D.RiverHalfWidth + 30f + (float)rnd.NextDouble() * 120f);
                    var tr = Model(magmaCinder, "BasaltColumnBg", root) ?? Model(magmaFire, "LavaSpire", root);
                    if (tr == null) break;
                    Fit(tr, (50f + (float)rnd.NextDouble() * 60f) / S);
                    tr.position = U(x, WY - 2f, tz); tr.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                    if (rnd.NextDouble() < 0.45)
                    {
                        var b = Model(magmaCinder, rnd.NextDouble() < 0.5 ? "CinderRock" : "ObsidianShard", root);
                        if (b != null) { Fit(b, (8f + (float)rnd.NextDouble() * 8f) / S); b.position = U(NyxFlight3D.RiverX(tz + 40f) + side * (NyxFlight3D.RiverHalfWidth + 16f + (float)rnd.NextDouble() * 20f), WY - 2f, tz + 40f); }
                    }
                }
            // Far volcanoes in the haze.
            for (float z = 0f; z < maxZ; z += 420f)
                for (int side = -1; side <= 1; side += 2)
                {
                    var v = Model(magmaFire, "Volcano", root);
                    if (v == null) break;
                    float sz = 260f + (float)rnd.NextDouble() * 260f;
                    v.localScale = Vector3.one * sz / S;
                    v.position = U(NyxFlight3D.RiverX(z) + side * (650f + (float)rnd.NextDouble() * 300f), WY + 10f, z + 500f);
                }
            // Embers rising off the lava.
            var em = MakeMat(new Color(1f, 0.6f, 0.2f), 0f); em.EnableKeyword("_EMISSION"); em.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * 3f);
            for (int i = 0; i < 260; i++)
            {
                float z = (float)rnd.NextDouble() * maxZ;
                var f = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(f.GetComponent<Collider>());
                f.transform.SetParent(root, false); f.GetComponent<Renderer>().sharedMaterial = em;
                f.transform.localScale = Vector3.one * 0.07f;
                f.transform.position = U(NyxFlight3D.RiverX(z) + ((float)rnd.NextDouble() - 0.5f) * NyxFlight3D.RiverHalfWidth * 2f, WY - 10f - (float)rnd.NextDouble() * 110f, z);
                fireflies.Add(f.transform);
            }
            nyxShadow = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; Destroy(nyxShadow.GetComponent<Collider>());
            nyxShadow.SetParent(transform, false); nyxShadow.localScale = new Vector3(1f, 0.02f, 0.4f);
            nyxShadow.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0.1f, 0.02f, 0f, 0.45f), 0f, true);
        }

        /// <summary>Molten rock: orange-yellow currents with dark crust rafts drifting along (also used as its own emission).</summary>
        static Texture2D LavaTexture()
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "MagmaLava" };
            var px = new Color32[N * N];
            Color deep = new Color(0.85f, 0.22f, 0.03f), hot = new Color(1f, 0.75f, 0.25f), crust = new Color(0.12f, 0.04f, 0.02f);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float n = Mathf.PerlinNoise(u * 6f, v * 3f) * 0.6f + Mathf.PerlinNoise(u * 18f + 5f, v * 7f) * 0.4f;
                    var c = Color.Lerp(deep, hot, Mathf.Clamp01((n - 0.35f) * 2f));
                    float cr = Mathf.PerlinNoise(u * 10f + 13f, v * 4f + 2f);
                    if (cr > 0.66f) c = Color.Lerp(c, crust, Mathf.Clamp01((cr - 0.66f) * 9f));   // crust rafts
                    if (u < 0.05f || u > 0.95f) c = Color.Lerp(c, crust, 0.7f);                    // cooled edges at the banks
                    px[y * N + x] = c;
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        static Texture2D AshTexture()
        {
            const int N = 64;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "MagmaAsh" };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float n = Mathf.PerlinNoise(x / 9f, y / 9f);
                    var c = Color.Lerp(new Color(0.14f, 0.09f, 0.08f), new Color(0.26f, 0.18f, 0.15f), n);
                    if (Mathf.PerlinNoise(x / 4f + 30f, y / 4f) > 0.78f) c = new Color(0.8f, 0.3f, 0.08f);   // glowing cracks
                    px[y * N + x] = c;
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }
    }
}
