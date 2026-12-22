using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>
    /// The Fire Realm look for the side-scroll flying levels (index8.html biome "Volcanic Hellscape": near-black red
    /// sky, an orange moon, volcanoes on the horizon, glowing lava ground and rising embers) plus the views for lava
    /// spires, fire enemies, fireballs, flame jets and baby dragons (Art/Environments/Fire).
    /// Editor: L cycles the test scene through Ancient Forest, f1, f4, f5 and f6 (the Inferno Drake).
    /// </summary>
    public partial class FlyingTestLevel
    {
        static string testLevel;
        static readonly string[] TestCycle = { null, "f1", "f4", "f5", "f6" };
        PropSet fireArt;
        readonly List<Transform> embers = new List<Transform>();

        bool FireWorldId => LevelId.Length >= 2 && LevelId[0] == 'f' && char.IsDigit(LevelId[1]);
        static readonly Color FireSky = new Color(0.11f, 0.025f, 0.035f);

        Transform FireModel(string name, Transform parent)
        {
            fireArt ??= PropSet.Load("fire");
            var prefab = fireArt != null ? fireArt.Get(name) : null;
            if (prefab == null) return null;
            var holder = new GameObject(name).transform;
            holder.SetParent(parent, false);
            var go = Instantiate(prefab, holder);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = prefab.transform.localRotation;
            go.transform.localScale = prefab.transform.localScale;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return holder;
        }

        static void Recolor(Transform t, Material m)
        {
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int k = 0; k < mats.Length; k++) mats[k] = m;
                r.sharedMaterials = mats;
            }
        }

        void FireCameraAndLight()
        {
            cam.backgroundColor = FireSky;
            RenderSettings.fogColor = FireSky;
            foreach (var l in GetComponentsInChildren<Light>())
                if (l.type == LightType.Directional) { l.color = new Color(1f, 0.62f, 0.45f); l.intensity = 1.15f; }
            RenderSettings.ambientLight = new Color(0.32f, 0.14f, 0.11f);
        }

        /// <summary>A tall sky behind everything: black-red at the top to a lava-orange glow on the horizon.</summary>
        Transform SkyCard(Transform root)
        {
            const int n = 64;
            var tex = new Texture2D(1, n) { wrapMode = TextureWrapMode.Clamp };
            Color top = new Color(0.03f, 0f, 0.008f), mid = new Color(0.1f, 0.016f, 0.03f), bot = new Color(0.22f, 0.04f, 0.06f), glow = new Color(0.75f, 0.2f, 0.04f);
            if (LevelId == "f4" || DrakeLair) { top = new Color(0.024f, 0f, 0.04f); mid = new Color(0.063f, 0.008f, 0.047f); bot = new Color(0.125f, 0.03f, 0.094f); glow = new Color(0.6f, 0.12f, 0.06f); }   // lavacave2 purple-maroon
            if (LevelId == "f5") { top = new Color(0.02f, 0f, 0f); mid = new Color(0.07f, 0.008f, 0f); bot = new Color(0.16f, 0.016f, 0f); glow = new Color(1f, 0.3f, 0.02f); }      // Firestorm black-red
            for (int y = 0; y < n; y++)
            {
                float v = y / (n - 1f);   // 0 bottom
                var c = v < 0.5f ? Color.Lerp(bot, mid, v * 2f) : Color.Lerp(mid, top, (v - 0.5f) * 2f);
                c = Color.Lerp(c, glow, Mathf.Pow(Mathf.Clamp01(1f - v * 3.2f), 2f) * 0.7f);
                tex.SetPixel(0, y, c);
            }
            tex.Apply();
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(q.GetComponent<Collider>());
            q.transform.SetParent(root, false);
            var m = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
            q.GetComponent<Renderer>().sharedMaterial = m;
            q.transform.position = new Vector3(0f, 8f, 45f);
            q.transform.localScale = new Vector3(160f, 40f, 1f);
            return q.transform;
        }

        void BuildFireScenery()
        {
            var root = new GameObject("Volcanic scenery").transform;
            root.SetParent(transform, false);
            float ppu = tuning.pixelsPerUnit, floorY = -gameH / ppu / 2f;
            FireCameraAndLight();
            SkyCard(root);
            RenderSettings.fogEndDistance += 25f;   // let the volcanoes show through the smoke
            if (LevelId == "f4" || DrakeLair) BuildCavernBackdrop(root, floorY);
            else if (LevelId == "f5") BuildFirestormBackdrop(root, floorY);
            else BuildVolcanoBackdrop(root, floorY);
            BuildLavaFloor(root, floorY);
        }

        /// <summary>Volcanic Hellscape (f1): orange moon, volcano silhouettes, dark spires.</summary>
        void BuildVolcanoBackdrop(Transform root, float floorY)
        {

            var moon = Prim(PrimitiveType.Sphere, root, Mat(new Color(1f, 0.42f, 0.14f), 0.1f, new Color(1f, 0.35f, 0.08f) * 1.6f));
            moon.localScale = Vector3.one * 3.4f;
            moon.position = new Vector3(10f, 6.4f, 30f);
            fx.Glow(moon, new Color(1f, 0.35f, 0.1f, 0.35f), 3f);

            // Volcanoes on the horizon (two parallax rows) as dark silhouettes with glowing craters, then dark
            // spires in front of them, so the real (lit, glowing) lava spires stand out as the obstacles.
            var volcanoMat = Mat(new Color(0.09f, 0.025f, 0.03f), 0.05f);
            var volcanoFar = Mat(new Color(0.06f, 0.015f, 0.02f), 0.05f);
            for (int layer = 0; layer < 2; layer++)
            {
                float z = 30f + layer * 12f, parallax = 0.14f - layer * 0.06f, span = 100f + layer * 30f;
                int count = 5 + layer;
                for (int i = 0; i < count; i++)
                {
                    var v = FireModel("Volcano", root);
                    if (v == null) break;
                    float size = 5f + Random.value * 3.5f + layer * 3f;
                    v.localScale = new Vector3(size * 1.5f, size, size);
                    v.position = new Vector3(-span / 2f + (i + 0.5f) * span / count + Random.value * 6f, floorY - 0.5f, z);
                    Recolor(v, layer == 0 ? volcanoMat : volcanoFar);
                    var crater = fx.Glow(v, new Color(1f, 0.35f, 0.08f, 0.7f), 0.5f);
                    crater.transform.localPosition = new Vector3(0f, 0.93f, 0f);
                    scenery.Add((v, parallax, span));
                }
            }
            var spireDark = Mat(new Color(0.07f, 0.02f, 0.02f), 0.05f);
            var spireMid = Mat(new Color(0.12f, 0.035f, 0.03f), 0.05f);
            for (int layer = 0; layer < 2; layer++)
            {
                float z = 13f + layer * 7f, parallax = 0.42f - layer * 0.12f, span = 56f + layer * 18f;
                int count = 8 + layer * 2;
                for (int i = 0; i < count; i++)
                {
                    var v = FireModel("LavaSpire", root);
                    if (v == null) break;
                    float h = 1.8f + Random.value * 3f + layer * 1.5f, w = 0.8f + Random.value * 0.9f;
                    v.localScale = new Vector3(w * 1.3f, h, w);
                    v.position = new Vector3(-span / 2f + i * span / count + Random.value * 1.5f, floorY - 0.3f, z);
                    v.rotation = Quaternion.Euler(0f, Random.value * 360f, 0f);
                    Recolor(v, layer == 1 ? spireDark : spireMid);
                    scenery.Add((v, parallax, span));
                }
            }

        }

        void BuildLavaFloor(Transform root, float floorY)
        {
            // Cooled-rock ground with a glowing lava channel along its front edge.
            var ground = Prim(PrimitiveType.Cube, root, Mat(new Color(0.1f, 0.025f, 0.02f), 0.1f));
            ground.position = new Vector3(0f, floorY - 0.3f, 2f);
            ground.localScale = new Vector3(120f, 0.6f, 10f);
            var lava = Prim(PrimitiveType.Cube, root, Mat(new Color(1f, 0.3f, 0.05f), 0.6f, new Color(1f, 0.28f, 0.02f) * 2.2f));
            lava.position = new Vector3(0f, floorY - 0.02f, -0.6f);
            lava.localScale = new Vector3(120f, 0.08f, 0.9f);
            var glowLight = new GameObject("Lava glow").AddComponent<Light>();
            glowLight.type = LightType.Point; glowLight.color = new Color(1f, 0.4f, 0.1f); glowLight.range = 9f; glowLight.intensity = 2.5f;
            glowLight.transform.SetParent(root, false); glowLight.transform.position = new Vector3(0f, floorY + 0.6f, -1.5f);
            for (int i = 0; i < 14; i++)
            {
                var v = FireModel("FlameVent", root);
                if (v == null) break;
                v.localScale = Vector3.one * (0.4f + Random.value * 0.35f);
                v.position = new Vector3(-24f + i * 3.6f + Random.value * 1.5f, floorY, 0.8f + Random.value * 1.4f);
                scenery.Add((v, 1f, 50f));
            }

            // Embers drifting up out of the lava.
            var emberMat = Mat(new Color(1f, 0.6f, 0.2f), 0f, new Color(1f, 0.45f, 0.1f) * 3f);
            var ball = FlexNyx.Gameplay.Hub.HubArt.LowSphere();
            for (int i = 0; i < 46; i++)
            {
                var f = Prim(PrimitiveType.Sphere, root, emberMat);
                f.GetComponent<MeshFilter>().sharedMesh = ball;
                f.localScale = Vector3.one * (0.04f + Random.value * 0.04f);
                f.position = new Vector3(-20f + Random.value * 40f, floorY + Random.value * 9f, 0.5f + Random.value * 6f);
                scenery.Add((f, 0.7f, 40f));
                embers.Add(f);
            }
        }

        /// <summary>Lava Cavern (f4, HTML lavacave2): a cave roof hung with stalactites, dark stalagmites, and a lava fall
        /// pouring down the back of the cavern.</summary>
        void BuildCavernBackdrop(Transform root, float floorY)
        {
            float top = -floorY;
            var rock = Mat(new Color(0.07f, 0.02f, 0.05f), 0.05f);
            var rockFar = Mat(new Color(0.05f, 0.012f, 0.035f), 0.05f);
            var roof = Prim(PrimitiveType.Cube, root, rockFar);
            roof.position = new Vector3(0f, top + 1.6f, 14f); roof.localScale = new Vector3(160f, 3.4f, 30f);
            for (int layer = 0; layer < 2; layer++)
            {
                float z = 12f + layer * 9f, parallax = 0.4f - layer * 0.14f, span = 60f + layer * 20f;
                int count = 14 + layer * 4;
                for (int i = 0; i < count; i++)
                    for (int hang = 0; hang < 2; hang++)
                    {
                        var v = FireModel("CaveSpike", root);
                        if (v == null) break;
                        float h = 1.5f + Random.value * 3.2f, w = 0.7f + Random.value * 0.8f;
                        v.localScale = new Vector3(w * 1.4f, h, w);
                        v.position = new Vector3(-span / 2f + (i + Random.value) * span / count, hang == 0 ? floorY - 0.2f : top + 0.2f, z + Random.value * 3f);
                        if (hang == 1) v.rotation = Quaternion.Euler(0f, 0f, 180f);
                        Recolor(v, layer == 0 ? rock : rockFar);
                        scenery.Add((v, parallax, span));
                    }
            }
            // The lava fall: a bright glowing column down the back wall, with a pool of glow at its foot.
            var fall = new GameObject("Lava fall").transform; fall.SetParent(root, false);
            var fallMat = Mat(new Color(0.9f, 0.3f, 0.06f), 0.2f, new Color(1f, 0.32f, 0.04f) * 1.25f);
            var col = Prim(PrimitiveType.Cube, fall, fallMat);
            col.localScale = new Vector3(1.3f, (top - floorY) * 3f, 0.3f);
            var core = Prim(PrimitiveType.Cube, fall, Mat(new Color(1f, 0.7f, 0.3f), 0.2f, new Color(1f, 0.62f, 0.2f) * 1.6f));
            core.localScale = new Vector3(0.35f, (top - floorY) * 3f, 0.3f); core.localPosition = new Vector3(0f, (top + floorY) / 2f, -0.05f); col.localPosition = new Vector3(0f, (top + floorY) / 2f, 0f);
            for (int k = 0; k < 7; k++) { var g = fx.Glow(fall, new Color(1f, 0.45f, 0.1f, 0.4f), 5f); g.transform.localPosition = new Vector3(0f, floorY + k * (top - floorY) / 6f, -0.5f); }
            fall.position = new Vector3(4f, 0f, 26f);
            scenery.Add((fall, 0.12f, 70f));
            lavaFallLight = new GameObject("Lava fall light").AddComponent<Light>();
            lavaFallLight.type = LightType.Point; lavaFallLight.color = new Color(1f, 0.45f, 0.15f); lavaFallLight.range = 40f; lavaFallLight.intensity = 3f;
            lavaFallLight.transform.SetParent(fall, false); lavaFallLight.transform.localPosition = new Vector3(0f, 0f, -6f);
        }
        Light lavaFallLight;

        /// <summary>Firestorm (f5, HTML 'firestorm'): a burning city skyline under a black-red sky, walls of flame rising in front.</summary>
        void BuildFirestormBackdrop(Transform root, float floorY)
        {
            var dark = Mat(new Color(0.06f, 0.015f, 0.005f), 0.05f);
            var far = Mat(new Color(0.04f, 0.01f, 0.004f), 0.05f);
            var dimWindow = Mat(new Color(0.3f, 0.08f, 0.02f), 0.05f, new Color(0.5f, 0.12f, 0.02f) * 0.6f);
            for (int layer = 0; layer < 2; layer++)
            {
                float z = 16f + layer * 12f, parallax = 0.3f - layer * 0.12f, span = 70f + layer * 30f;
                int count = 12 + layer * 4;
                for (int i = 0; i < count; i++)
                {
                    var v = FireModel("BurntTower", root);
                    if (v == null) break;
                    float h = 2.5f + Random.value * 4f + layer * 2f, w = 1.4f + Random.value * 1.6f;
                    v.localScale = new Vector3(w, h + 3f, w);
                    v.position = new Vector3(-span / 2f + (i + Random.value * 0.5f) * span / count, floorY - 3f, z);   // bases sunk below the horizon line
                    if (layer == 1) Recolor(v, far);
                    else foreach (var r in v.GetComponentsInChildren<Renderer>())
                        {
                            // Dark stone with only a faint ember glow in the windows, so the real (obstacle) towers,
                            // with their bright windows and flames, stand out from the skyline.
                            var mats = r.sharedMaterials;
                            for (int k = 0; k < mats.Length; k++) mats[k] = mats[k] != null && mats[k].IsKeywordEnabled("_EMISSION") ? dimWindow : dark;
                            r.sharedMaterials = mats;
                        }
                    scenery.Add((v, parallax, span));
                }
            }
            // Walls of flame: tall pulsing glows along the ground in front of the city.
            for (int i = 0; i < 7; i++)
            {
                var wall = new GameObject("Flame wall").transform; wall.SetParent(root, false);
                for (int k = 0; k < 4; k++) { var g = fx.Glow(wall, Color.Lerp(new Color(1f, 0.8f, 0.3f, 0.5f), new Color(1f, 0.25f, 0f, 0.35f), k / 3f), 3.5f - k * 0.4f); g.transform.localPosition = new Vector3(0f, k * 1.1f, 0f); flameWalls.Add(g); }
                wall.position = new Vector3(-21f + i * 7f + Random.value * 2f, floorY + 0.6f, 8f);
                scenery.Add((wall, 0.55f, 49f));
            }
        }
        readonly List<Renderer> flameWalls = new List<Renderer>();

        void StepEmbers(float now)
        {
            float floorY = -gameH / tuning.pixelsPerUnit / 2f, top = -floorY;
            for (int i = 0; i < embers.Count; i++)
            {
                var p = embers[i].position;
                p.y += Time.deltaTime * (0.35f + (i % 5) * 0.08f);
                p.x += Mathf.Sin(now * 1.7f + i) * 0.003f;
                if (p.y > top + 0.5f) p.y = floorY;
                embers[i].position = p;
                embers[i].localScale = Vector3.one * (0.05f + 0.025f * Mathf.Sin(now * 5f + i * 1.3f));
            }
            for (int i = 0; i < flameWalls.Count; i++)
                flameWalls[i].transform.localScale = Vector3.one * ((3.5f - (i % 4) * 0.4f) * (0.8f + 0.25f * Mathf.Sin(now * (4f + i % 3) + i)));
            if (lavaFallLight != null) lavaFallLight.intensity = 2.6f + 0.6f * Mathf.Sin(now * 3f);
        }

        // ---------------------------------------------------------------- views

        /// <summary>A lava spire: the model's base sits on the floor (or ceiling) and runs h pixels into the play area.</summary>
        Transform MakeRock(FlyingRules.Tree o)
        {
            float ppu = tuning.pixelsPerUnit;
            var root = new GameObject(o.bottom ? "Lava spire" : "Hanging lava spire").transform;
            root.SetParent(dynamicRoot, false);
            // f4: stalagmites / stalactites (HTML 'dragonlair'); f5: burning towers (HTML 'burningcity'); f1: lava spires.
            var v = FireModel(LevelId == "f4" ? "CaveSpike" : LevelId == "f5" ? "BurntTower" : "LavaSpire", root) ?? FireModel("LavaSpire", root);
            if (v == null)
            {
                // No model: a plain rock box, pivot moved to its base by a holder.
                var holder = new GameObject("Rock").transform; holder.SetParent(root, false);
                var box = Prim(PrimitiveType.Cube, holder, Mat(new Color(0.16f, 0.06f, 0.05f)));
                box.localPosition = new Vector3(0f, 0.5f, 0f);
                v = holder;
            }
            v.localScale = new Vector3(o.w * (LevelId == "f4" ? 1.7f : 1.25f) / ppu, (o.h + 40f) / ppu, o.w / ppu);
            v.localRotation = Quaternion.Euler(0f, o.phase * 57f, 0f);
            if (!o.bottom) root.localRotation = Quaternion.Euler(0f, 0f, 180f);
            return root;
        }

        void PlaceRock(FlyingRules.Tree o)
        {
            // Root at the end attached to the floor or ceiling, pushed 40 px past it so the base is hidden.
            o.view.position = ToWorld(o.Cx, o.bottom ? gameH + 40f : -40f, 0f);
        }

        Transform MakeFireFoe(FlyingRules.Foe e)
        {
            string name = e.kind == FlyingRules.FoeKind.EmberBat ? "EmberBat" : e.kind == FlyingRules.FoeKind.FireWisp ? "FireWisp" : "Magmite";
            var v = FireModel(name, dynamicRoot);
            float size = e.r * (e.kind == FlyingRules.FoeKind.EmberBat ? 4.6f : 3.6f) / tuning.pixelsPerUnit;
            if (v == null) { v = Prim(PrimitiveType.Sphere, dynamicRoot, Mat(new Color(1f, 0.4f, 0.1f), 0.3f, new Color(1f, 0.3f, 0.05f))); v.localScale = Vector3.one * size * 0.6f; }
            else v.localScale = Vector3.one * size;
            fx.Glow(v, new Color(1f, 0.45f, 0.12f, 0.45f), e.kind == FlyingRules.FoeKind.EmberBat ? 1.4f : 2f);
            return v;
        }

        void SyncFireFoe(FlyingRules.Foe e, float now)
        {
            e.view.position = ToWorld(e.x, e.y, -0.1f);
            float size = e.r * (e.kind == FlyingRules.FoeKind.EmberBat ? 4.6f : 3.6f) / tuning.pixelsPerUnit;
            switch (e.kind)
            {
                case FlyingRules.FoeKind.EmberBat:
                    float flap = Mathf.Sin(now * 18f + e.ph);
                    e.view.localScale = new Vector3(size * (0.75f + 0.25f * flap), size, size);
                    e.view.rotation = Quaternion.Euler(0f, 0f, e.diving ? 25f : Mathf.Sin(e.ph * 1.4f) * 8f);
                    break;
                case FlyingRules.FoeKind.FireWisp:
                    e.view.localScale = Vector3.one * size * (1f + Mathf.Sin(now * 14f + e.ph) * 0.08f);
                    e.view.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(now * 6f + e.ph) * 6f);
                    if (Random.value < 0.25f) fx.Mote(e.view.position + new Vector3(0f, size * 0.3f, 0f), new Vector3(0f, 0.9f, 0f), new Color(1f, 0.6f, 0.15f, 0.8f), 0.08f, 0.4f);
                    break;
                default:
                    e.view.localScale = Vector3.one * size;
                    e.view.rotation = Quaternion.Euler(0f, 0f, now * (e.vy < 0f ? 120f : -120f));
                    if (Random.value < 0.3f) fx.Mote(e.view.position, new Vector3(0f, -0.4f, 0f), new Color(1f, 0.45f, 0.1f, 0.8f), 0.1f, 0.5f);
                    break;
            }
        }

        Material fireballMat, jetMat;

        Transform MakeHazard(FlyingRules.Hazard m)
        {
            float ppu = tuning.pixelsPerUnit;
            fireballMat ??= Mat(new Color(1f, 0.55f, 0.15f), 0.2f, new Color(1f, 0.45f, 0.08f) * 3.2f);
            switch (m.kind)
            {
                case FlyingRules.HazardKind.Fireball:
                {
                    var v = Prim(PrimitiveType.Sphere, dynamicRoot, fireballMat);
                    v.GetComponent<MeshFilter>().sharedMesh = FlexNyx.Gameplay.Hub.HubArt.LowSphere();
                    v.localScale = Vector3.one * (m.w * 1.4f / ppu);   // drawn bigger than its hit circle, like the HTML glow
                    var core = Prim(PrimitiveType.Sphere, v, Mat(new Color(1f, 0.95f, 0.6f), 0.2f, new Color(1f, 0.9f, 0.5f) * 4f));
                    core.localScale = Vector3.one * 0.6f; core.localPosition = new Vector3(-0.15f, 0.1f, -0.3f);
                    fx.Glow(v, new Color(1f, 0.5f, 0.15f, 0.8f), 4.5f);
                    return v;
                }
                case FlyingRules.HazardKind.BabyDragon:
                {
                    var v = FireModel("BabyDragon", dynamicRoot);
                    if (v == null) { v = Prim(PrimitiveType.Sphere, dynamicRoot, Mat(new Color(0.72f, 0.16f, 0.1f))); v.localScale = new Vector3(0.6f, 0.3f, 0.3f); }
                    else v.localScale = Vector3.one * (62f / ppu);
                    return v;
                }
                default:
                {
                    // Flame jet: a vent on the floor or ceiling and a column of fire (glows) that bursts out of it.
                    var root = new GameObject("Flame jet").transform; root.SetParent(dynamicRoot, false);
                    var vent = FireModel("FlameVent", root);
                    if (vent != null) { vent.localScale = Vector3.one * 0.7f; vent.localPosition = new Vector3(0f, -0.1f, 0f); }
                    var column = new GameObject("Fire").transform; column.SetParent(root, false);
                    for (int i = 0; i < 9; i++)
                    {
                        var g = fx.Glow(column, new Color(1f, Mathf.Lerp(0.85f, 0.3f, i / 8f), Mathf.Lerp(0.35f, 0.05f, i / 8f), 0.75f), Mathf.Lerp(1.1f, 0.6f, i / 8f));
                        g.transform.localPosition = new Vector3(0f, (i + 0.5f) / 9f, -0.1f);
                    }
                    var warn = fx.Glow(root, new Color(1f, 0.55f, 0.15f, 0.6f), 1.2f);
                    warn.name = "Warning"; warn.transform.localPosition = new Vector3(0f, 0.15f, -0.2f);
                    if (m.top) root.localRotation = Quaternion.Euler(0f, 0f, 180f);
                    return root;
                }
            }
        }

        void SyncFire(float now)
        {
            if (!FireWorldId) return;
            StepEmbers(now);
            float ppu = tuning.pixelsPerUnit;
            foreach (var m in rules.hazards)
            {
                if (m.view == null) m.view = MakeHazard(m);
                switch (m.kind)
                {
                    case FlyingRules.HazardKind.Fireball:
                        m.view.position = ToWorld(m.x, m.y, -0.15f);
                        m.view.Rotate(0f, 0f, 240f * Time.deltaTime);
                        if (Random.value < 0.7f) fx.Mote(m.view.position + new Vector3(0.12f, 0f, 0f), new Vector3(1.2f, 0.25f, 0f), new Color(1f, Random.value * 0.4f + 0.35f, 0.08f, 0.85f), 0.14f, 0.35f);
                        break;
                    case FlyingRules.HazardKind.BabyDragon:
                        m.view.position = ToWorld(m.x, m.y + 12f, -0.15f);
                        m.view.rotation = Quaternion.Euler(Mathf.Sin(now * 12f) * 12f, 0f, Mathf.Cos(m.phase) * 12f);
                        break;
                    default:
                        m.view.position = ToWorld(m.x, m.top ? 0f : gameH, 0f);
                        bool on = rules.JetOn(m), warnOn = rules.JetWarning(m);
                        var column = m.view.Find("Fire");
                        column.gameObject.SetActive(on);
                        if (on) column.localScale = new Vector3(1f + Mathf.Sin(now * 30f) * 0.1f, m.len / ppu, 1f);
                        var w = m.view.Find("Warning");
                        if (w != null) w.gameObject.SetActive(warnOn || on);
                        if (on && Random.value < 0.6f)
                            fx.Mote(m.view.position + new Vector3(Random.Range(-0.15f, 0.15f), (m.top ? -1f : 1f) * Random.value * m.len / ppu, -0.2f), new Vector3(0f, m.top ? -1f : 1.5f, 0f), new Color(1f, 0.7f, 0.2f, 0.9f), 0.12f, 0.3f);
                        break;
                }
            }
            foreach (var b in rules.enemyShots)
            {
                if (b.view == null)
                {
                    b.view = Prim(PrimitiveType.Sphere, dynamicRoot, fireballMat ?? Mat(new Color(1f, 0.55f, 0.15f), 0.2f, new Color(1f, 0.45f, 0.08f) * 3f));
                    b.view.localScale = Vector3.one * 0.16f;
                    fx.Glow(b.view, new Color(1f, 0.6f, 0.2f, 0.7f), 4f);
                }
                b.view.position = ToWorld(b.x, b.y, -0.15f);
            }
        }

#if UNITY_EDITOR
        void FireTestKeys(UnityEngine.InputSystem.Keyboard kb)
        {
            if (kb == null || !kb.lKey.wasPressedThisFrame) return;
            int i = System.Array.IndexOf(TestCycle, testLevel);
            testLevel = TestCycle[(i + 1) % TestCycle.Length];
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
#endif
    }
}
