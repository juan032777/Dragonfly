using FlexNyx.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// Ashstorm Canyon (index8.html f12, theme 'ashsky' = the sky race recoloured by fireRecolor 'ash'): race above a
    /// burnt, smouldering forest under a smoky orange sky. Burnt tree spires, ember bat flocks, drifting fire wisps,
    /// race gates and volcanoes on the horizon. The rules are Treetop Sky Race's exactly.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        PropSet ashFire, ashCinder;

        Transform AshModel(string name, Transform parent) => Model(ashFire, name, parent) ?? Model(ashCinder, name, parent);

        /// <summary>A burnt tree spire: a charred trunk up to the HTML spire height with a smouldering crown.</summary>
        Transform AshSpire(Obj3D o)
        {
            var holder = new GameObject("Burnt spire").transform; holder.SetParent(transform, false);
            var t = AshModel("LavaSpire", holder) ?? Prim(PrimitiveType.Cylinder, holder, new Color(0.15f, 0.08f, 0.06f));
            t.localScale = new Vector3(44f / S, o.y / S, 44f / S);
            holder.position = U(o.x, CY + 6f, o.z);
            holder.rotation = Quaternion.Euler(0f, o.z * 13f % 360f, 0f);
            var g = fx.Glow(holder, new Color(1f, 0.45f, 0.12f) * 0.5f, 52f / S * 1.6f);
            g.transform.localPosition = new Vector3(0f, o.y / S, 0f);
            return holder;
        }

        void BuildAshWorld()
        {
            ashFire = PropSet.Load("fire"); ashCinder = PropSet.Load("cinder");
            cam.backgroundColor = new Color(0.45f, 0.24f, 0.15f);
            RenderSettings.fogColor = new Color(0.5f, 0.3f, 0.2f);
            RenderSettings.fogStartDistance = 18f; RenderSettings.fogEndDistance = tuning.buildAhead / S * 1.05f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.46f, 0.34f, 0.28f);
            var sun = new GameObject("Smoky sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.1f; sun.color = new Color(1f, 0.7f, 0.48f);
            sun.transform.rotation = Quaternion.Euler(35f, 30f, 0f); sun.transform.SetParent(transform, false);

            var root = new GameObject("Ash world").transform; root.SetParent(transform, false);
            float maxZ = 300f * 1.3f * LevelSeconds + tuning.buildAhead + 600f;
            // The burnt forest below: an ash floor with glowing embers, and charred stumps where the treetops were.
            var floor = MakeMat(Color.white, 0.05f); floor.mainTexture = AshTexture(); floor.mainTextureScale = new Vector2(40f, 1f);
            floor.EnableKeyword("_EMISSION"); floor.SetTexture("_EmissionMap", floor.mainTexture); floor.SetColor("_EmissionColor", new Color(0.35f, 0.2f, 0.15f));
            SkyRibbon(root, -1200f, 1200f, CY + 6f, maxZ, floor);
            var rnd = new System.Random(21);
            var charred = MakeMat(new Color(0.12f, 0.07f, 0.05f), 0.05f);
            for (float z = -40f; z < maxZ; z += 70f)
                for (int b = 0; b < 3; b++)
                {
                    var t = AshModel("BasaltColumnBg", root);
                    if (t == null) break;
                    float x = NyxFlight3D.SkyX(z) + ((float)rnd.NextDouble() - 0.5f) * 640f, size = 20f + (float)rnd.NextDouble() * 30f;
                    t.localScale = new Vector3(size, size * 0.1f, size) / S;   // low charred stumps, well under the race height
                    t.position = U(x, CY + 4f, z + (float)rnd.NextDouble() * 40f);
                    t.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                    foreach (var r in t.GetComponentsInChildren<Renderer>()) { var ms = r.sharedMaterials; for (int k = 0; k < ms.Length; k++) if (ms[k] != null && !ms[k].IsKeywordEnabled("_EMISSION")) ms[k] = charred; r.sharedMaterials = ms; }
                }
            // Volcanoes on the horizon, where the sky race had snowy mountains.
            for (float z = 0f; z < maxZ; z += 380f)
                for (int side = -1; side <= 1; side += 2)
                {
                    var v = AshModel("Volcano", root);
                    if (v == null) break;
                    float h = 280f + (float)rnd.NextDouble() * 260f;
                    v.localScale = new Vector3(h * 1.3f, h, h * 1.3f) / S;
                    v.position = U(NyxFlight3D.SkyX(z) + side * (900f + (float)rnd.NextDouble() * 400f), CY + 20f, z + 500f);
                }
            // Ash clouds: the sky race's clouds, dark and smoky.
            var smoke = MakeMat(new Color(0.24f, 0.17f, 0.14f, 0.8f), 0f, true);
            for (float z = 0f; z < maxZ; z += 160f)
            {
                var c = Model(skySet, "Cloud", root);
                if (c == null) break;
                foreach (var r in c.GetComponentsInChildren<Renderer>()) { var ms = r.sharedMaterials; for (int k = 0; k < ms.Length; k++) ms[k] = smoke; r.sharedMaterials = ms; }
                c.localScale = Vector3.one * ((60f + (float)rnd.NextDouble() * 70f) / S);
                c.position = U(NyxFlight3D.SkyX(z) + ((float)rnd.NextDouble() - 0.5f) * 900f, CY - 200f - (float)rnd.NextDouble() * 180f, z + 300f);
                clouds.Add(c);
            }
            // Falling ash and rising embers.
            var em = MakeMat(new Color(1f, 0.6f, 0.2f), 0f); em.EnableKeyword("_EMISSION"); em.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.12f) * 2.5f);
            var ashM = MakeMat(new Color(0.7f, 0.65f, 0.6f), 0f);
            for (int i = 0; i < 300; i++)
            {
                float z = (float)rnd.NextDouble() * maxZ;
                var f = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(f.GetComponent<Collider>());
                f.transform.SetParent(root, false); f.GetComponent<Renderer>().sharedMaterial = i % 3 == 0 ? em : ashM;
                f.transform.localScale = Vector3.one * (i % 3 == 0 ? 0.07f : 0.05f);
                f.transform.position = U(NyxFlight3D.SkyX(z) + ((float)rnd.NextDouble() - 0.5f) * 400f, CY - (float)rnd.NextDouble() * 220f, z);
                if (i % 3 == 0) fireflies.Add(f.transform);
            }
            nyxShadow = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; Destroy(nyxShadow.GetComponent<Collider>());
            nyxShadow.SetParent(transform, false); nyxShadow.localScale = new Vector3(1f, 0.02f, 0.4f);
            nyxShadow.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(0.05f, 0.02f, 0f, 0.35f), 0f, true);
        }
    }
}
