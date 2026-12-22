using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>
    /// Magma Falls (index8.html f13, w2Tick + fireTick): lava pours from carved dragon heads on a rhythm, updrafts of heat
    /// carry Flex up, and one climb has the lava rising under him. The falling lava is a scrolling mesh drawn here.
    /// </summary>
    public partial class OnFootTestLevel
    {
        const float SpoutY = 150f;   // HTML px: where the dragon heads' jaws are (high enough to stay out of a double jump)
        PropSet magmaSet;
        Mesh fallMesh, bgFallMesh;
        Material fallMat, bgFallMat;
        readonly List<(FireZone z, Transform fall, Renderer splash, Renderer mouth)> fallViews = new List<(FireZone, Transform, Renderer, Renderer)>();
        readonly List<(Updraft u, Transform column, List<Renderer> streaks)> draftViews = new List<(Updraft, Transform, List<Renderer>)>();
        readonly List<(RisingLava z, Transform root, Mesh mesh, List<Renderer> glows)> risingViews = new List<(RisingLava, Transform, Mesh, List<Renderer>)>();

        void ClearMagmaViews()
        {
            foreach (var r in risingViews) if (r.mesh != null) Destroy(r.mesh);
            fallViews.Clear(); draftViews.Clear(); risingViews.Clear();
        }

        // ---------------------------------------------------------------- rules

        void StepMagma()
        {
            if (!map.magma) return;
            foreach (var u in map.updrafts)
            {
                if (u.act > 0f) u.act -= Dt;
                if (flex.Carry > 0f || flex.X <= u.x0 || flex.X >= u.x1 || flex.Y <= u.top || flex.SwingOn != null || flex.Climb != null) continue;
                if (u.act <= 0f) fx.Play("Whoosh", 0.55f, 0.08f, 0.5f);
                flex.VY = Mathf.Max(-380f, flex.VY - 2700f * Dt); flex.OnGround = false; flex.Flutter = true; u.act = 0.3f;
            }
            foreach (var z in map.risingLavas)
            {
                bool climbing = flex.X > z.x0 && flex.X < z.x1, inside = flex.X > z.left && flex.X < z.x1;
                if (!z.on && climbing && flex.Carry <= 0f && flex.Y < z.floor - 70f && flex.Y > z.top) { z.on = true; Toast("🌋 The lava is rising! Climb!"); fx.Play("Boom", 0.7f, 0f); }
                if (z.on)
                {
                    z.y = Mathf.Max(z.top, z.y - RisingLava.Speed * Dt);
                    if (flex.X > z.x1 + 60f || flex.X < z.left) z.on = false;
                }
                else z.y = Mathf.Min(z.floor, z.y + RisingLava.Drain * Dt);
                if (!z.on || !inside || flex.Carry > 0f || flex.Y <= z.y + 6f) continue;
                // Caught: back to the foot of the climb with the lava drained.
                fx.Burst(W(flex.X, z.y), FireCol, 24, 3f, 0.14f, 0.6f);
                z.on = false; z.y = z.floor;
                flex.X = z.startX; flex.Y = map.groundY; flex.VX = 0f; flex.VY = 0f; flex.OnGround = true;
                flex.SafeX = flex.X; flex.SafeY = flex.Y;
                if (FireHurt() && phase != Phase.Playing) return;
            }
        }

        // ---------------------------------------------------------------- the falling lava

        /// <summary>Streaky molten texture that tiles both ways: long vertical currents, white-gold in the middle.</summary>
        static Texture2D FallTexture()
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "LavaFall" };
            var px = new Color32[N * N];
            Color deep = new Color(0.62f, 0.1f, 0.02f), mid = new Color(1f, 0.42f, 0.06f), hot = new Color(1f, 0.86f, 0.42f);
            const float T = Mathf.PI * 2f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, v = y / (float)N;
                    float bend = 0.05f * Mathf.Sin(T * (v + 0.2f)) + 0.03f * Mathf.Sin(T * (2f * v + 0.6f));
                    float a = u + bend;
                    float n = 0.5f + 0.2f * Mathf.Sin(T * (3f * a + v)) + 0.17f * Mathf.Sin(T * (7f * a - 2f * v) + 1.3f)
                                   + 0.13f * Mathf.Sin(T * (13f * a + 3f * v) + 4.1f) + 0.1f * Mathf.Sin(T * (2f * a + 5f * v) + 2.2f);
                    float edge = Mathf.Clamp01(Mathf.Min(u, 1f - u) / 0.16f);
                    float h = Mathf.Clamp01(n * (0.45f + 0.75f * edge));
                    var c = h < 0.5f ? Color.Lerp(deep, mid, h * 2f) : Color.Lerp(mid, hot, h * 2f - 1f);
                    c.a = Mathf.Clamp01(edge * 2.5f);
                    px[y * N + x] = c;
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        static Material FallMaterial(Texture2D tex, Color tint)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default"));
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = 3000;
            m.mainTexture = tex; m.color = tint;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tint);
            return m;
        }

        /// <summary>A strip 1 wide and 1 tall hanging down from its origin. All falls share it, so scrolling it once moves them all.</summary>
        static Mesh FallMesh(string name)
        {
            const int Rows = 12;
            var v = new Vector3[(Rows + 1) * 2]; var tri = new int[Rows * 6];
            for (int i = 0; i <= Rows; i++) { v[i * 2] = new Vector3(-0.5f, -i / (float)Rows, 0f); v[i * 2 + 1] = new Vector3(0.5f, -i / (float)Rows, 0f); }
            for (int i = 0; i < Rows; i++)
            {
                int a = i * 2, t = i * 6;
                tri[t] = a; tri[t + 1] = a + 1; tri[t + 2] = a + 2; tri[t + 3] = a + 1; tri[t + 4] = a + 3; tri[t + 5] = a + 2;
            }
            var m = new Mesh { name = name, vertices = v, uv = new Vector2[v.Length], triangles = tri };
            m.RecalculateNormals(); m.bounds = new Bounds(new Vector3(0f, -0.5f, 0f), Vector3.one * 1.4f);
            return m;
        }

        /// <summary>Slides the texture down the strip and wobbles its edges.</summary>
        static void FlowFall(Mesh m, float speed, float tiles, float wobble)
        {
            float t = Time.time;
            var v = m.vertices; var uv = m.uv; int rows = v.Length / 2 - 1;
            for (int i = 0; i <= rows; i++)
            {
                float f = i / (float)rows, vv = Mathf.Repeat(t * speed, 1f) - f * tiles;
                v[i * 2].x = -0.5f + wobble * Mathf.Sin(f * 21f - t * 8f); v[i * 2 + 1].x = 0.5f + wobble * Mathf.Sin(f * 21f - t * 8f + 1f);
                uv[i * 2] = new Vector2(0f, vv); uv[i * 2 + 1] = new Vector2(1f, vv);
            }
            m.vertices = v; m.uv = uv;
        }

        Transform FallView(Transform parent, Mesh mesh, Material mat, float widthUnits, float heightUnits)
        {
            var go = new GameObject("Lava fall"); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.transform.localScale = new Vector3(widthUnits, heightUnits, 1f);
            return go.transform;
        }

        // ---------------------------------------------------------------- views

        void BuildMagmaViews()
        {
            if (!map.magma) return;
            EnsureFalls();
            BuildMagmaPieces();
        }

        void EnsureFalls()
        {
            if (fallMesh == null)
            {
                var tex = FallTexture();
                fallMesh = FallMesh("Lava fall"); bgFallMesh = FallMesh("Lava fall (background)");
                fallMat = FallMaterial(tex, new Color(1.25f, 1.15f, 1.05f)); bgFallMat = FallMaterial(tex, new Color(0.45f, 0.27f, 0.24f));
            }
        }

        void BuildMagmaPieces()
        {
            float gy = map.groundY;
            foreach (var z in map.fireZones)
            {
                if (z.kind != FireZone.Kind.Fall) continue;
                var root = new GameObject("Dragon spout").transform; root.SetParent(levelRoot, false);
                if (Place("DragonSpout", root, z.x, SpoutY, 0.95f, 0.25f) == null) Box(root, z.x - 32f, SpoutY - 60f, 64f, 60f, 0.7f, new Color(0.35f, 0.18f, 0.16f));
                // The rock the head is carved into, up out of the screen.
                Stretch("BasaltFace", root, z.x - 44f, SpoutY - 330f, 88f, 300f, 0.7f, 0.75f);
                var fall = FallView(root, fallMesh, fallMat, z.HalfWidth * 2.4f / Ppu, 1f);
                fall.position = ToWorld(z.x, SpoutY - 12f, -0.3f);
                var mouth = fx.Glow(root, FireCol, 1.1f); mouth.transform.position = ToWorld(z.x, SpoutY - 14f, -0.4f);
                var splash = fx.Glow(root, FireCol, 1.6f); splash.transform.position = ToWorld(z.x, gy - 8f, -0.5f);
                fallViews.Add((z, fall, splash, mouth));
            }
            foreach (var u in map.updrafts)
            {
                var root = new GameObject("Updraft").transform; root.SetParent(levelRoot, false);
                float mid = (u.x0 + u.x1) / 2f, w = u.x1 - u.x0;
                Place("HeatVent", root, mid, gy + 34f, w / Ppu * 0.8f, 0.2f);
                // Overlapping glows make the heat column, fading toward the top.
                var column = new GameObject("Heat").transform; column.SetParent(root, false);
                for (int k = 0; k < 6; k++)
                {
                    var g = fx.Glow(column, Color.Lerp(FireCol, new Color(0.5f, 0.1f, 0.05f), k / 5f) * (0.85f - k * 0.1f), 1f);
                    g.transform.position = ToWorld(mid, gy + 30f - k / 6f * (gy + 30f - u.top), 0.5f);
                    g.transform.localScale = new Vector3(w / Ppu * 1.7f, 2.6f, 1f);
                }
                var streaks = new List<Renderer>();
                for (int k = 0; k < 12; k++) { var s = fx.Glow(root, HotCol, 1f); s.transform.localScale = new Vector3(0.16f, 1.15f, 1f); streaks.Add(s); }
                draftViews.Add((u, column, streaks));
            }
            foreach (var z in map.risingLavas)
            {
                var root = new GameObject("Rising lava").transform; root.SetParent(levelRoot, false);
                const int Seg = 90; float w = (z.x1 - z.left) / Ppu;
                var v = new Vector3[(Seg + 1) * 2]; var uv = new Vector2[v.Length]; var tri = new int[Seg * 6];
                for (int i = 0; i < Seg; i++)
                {
                    int a = i * 2, t = i * 6;
                    tri[t] = a; tri[t + 1] = a + 2; tri[t + 2] = a + 1; tri[t + 3] = a + 1; tri[t + 4] = a + 2; tri[t + 5] = a + 3;
                }
                for (int i = 0; i <= Seg; i++) { v[i * 2] = new Vector3(w * i / Seg, 0f, 0f); v[i * 2 + 1] = new Vector3(w * i / Seg, -7f, 0f); }
                var mesh = new Mesh { name = "Rising lava", vertices = v, uv = uv, triangles = tri };
                mesh.bounds = new Bounds(new Vector3(w / 2f, -3.5f, 0f), new Vector3(w + 2f, 9f, 2f));
                FallView(root, mesh, risingMat ??= FallMaterial(RisingTexture(), Color.white * 1.1f), 1f, 1f).name = "Surface";
                var glows = new List<Renderer>();
                for (float gx = z.x0 - 500f; gx < z.x1; gx += 110f) { var g = fx.Glow(root, FireCol * 0.55f, 2.2f); g.transform.localPosition = new Vector3((gx - z.left) / Ppu, 0f, -0.05f); glows.Add(g); }
                risingViews.Add((z, root, mesh, glows));
            }
        }

        Material risingMat;

        /// <summary>The lava pool seen from the front: gold at the surface, sinking to dark red, with drifting crust.</summary>
        static Texture2D RisingTexture()
        {
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "RisingLava", wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp };
            var px = new Color32[N * N];
            Color hot = new Color(1f, 0.88f, 0.44f), mid = new Color(1f, 0.46f, 0.08f), deep = new Color(0.42f, 0.06f, 0.02f);
            const float T = Mathf.PI * 2f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = x / (float)N, d = 1f - y / (float)(N - 1);   // d: 0 at the surface, 1 deep down
                    float n = 0.5f + 0.25f * Mathf.Sin(T * (2f * u + 3f * d)) + 0.25f * Mathf.Sin(T * (5f * u - 4f * d) + 1.7f);
                    var c = d < 0.06f ? Color.Lerp(hot, mid, d / 0.06f) : Color.Lerp(mid, deep, Mathf.Clamp01((d - 0.06f) * 1.5f));
                    c = Color.Lerp(c, n > 0.5f ? hot : deep, Mathf.Abs(n - 0.5f) * 0.5f * (1f - d));
                    c.a = 0.97f;
                    px[y * N + x] = c;
                }
            tex.SetPixels32(px); tex.Apply(true);
            return tex;
        }

        void SyncMagmaViews()
        {
            if (!(map.magma || map.lair) || fallMesh == null) return;
            float t = Time.time, gy = map.groundY;
            FlowFall(fallMesh, 2.4f, 4f, 0.05f); FlowFall(bgFallMesh, 0.35f, 2f, 0.012f);
            foreach (var (z, fall, splash, mouth) in fallViews)
            {
                // The warning: the mouth glows and drips for 0.6 s, and the lava reaches the floor just as it starts to burn.
                float c = (fireT + z.ph) % z.Period, lead = z.Period - c, len = 0f;
                if (z.on) len = 1f; else if (z.warn) len = Mathf.Clamp01(1f - lead / 0.18f);
                bool thin = !z.on && !ZoneOut(z) && c < z.OnTime + 0.15f && c >= z.OnTime;   // tailing off
                float full = (gy - SpoutY + 12f) / Ppu;
                fall.gameObject.SetActive(len > 0.01f || thin);
                fall.localScale = new Vector3(z.HalfWidth * 2.4f / Ppu * (thin ? 1f - (c - z.OnTime) / 0.15f : 1f), Mathf.Max(0.02f, thin ? full : full * len), 1f);
                float flick = 0.85f + 0.2f * Mathf.Sin(t * 17f + z.x);
                splash.enabled = z.on;
                if (z.on)
                {
                    LevelFx.SetGlow(splash, FireCol * flick); splash.transform.localScale = new Vector3(2f * flick, 1.1f * flick, 1f);
                    if (Mathf.Abs(z.x - flex.X) < 900f && Random.value < Time.deltaTime * 22f)
                        fx.Mote(ToWorld(z.x + Random.Range(-14f, 14f), gy - 6f, -0.5f), new Vector3(Random.Range(-1.4f, 1.4f), Random.Range(1.2f, 2.8f), 0f), HotCol, 0.11f, 0.45f);
                }
                LevelFx.SetGlow(mouth, FireCol * (z.on ? 1f : z.warn ? 0.6f + 0.5f * Mathf.Sin(t * 30f) : 0.25f));
                if (z.warn && Mathf.Abs(z.x - flex.X) < 900f && Random.value < Time.deltaTime * 20f)
                    fx.Mote(ToWorld(z.x + Random.Range(-12f, 12f), SpoutY, -0.4f), new Vector3(0f, -2.5f, 0f), HotCol, 0.13f, 0.7f);
            }
            foreach (var (u, column, streaks) in draftViews)
            {
                float h = gy + 20f - u.top, w = u.x1 - u.x0; bool lift = u.act > 0f;
                for (int k = 0; k < streaks.Count; k++)
                {
                    float p = Mathf.Repeat(t * (lift ? 330f : 220f) + k * 67f, h), y = gy + 20f - p, wx = u.x0 + w * (k + 0.5f) / streaks.Count;
                    streaks[k].transform.position = ToWorld(wx + Mathf.Sin(y * 0.04f + k) * 8f, y, -0.25f);
                    LevelFx.SetGlow(streaks[k], HotCol * (lift ? 1.3f : 0.95f) * Mathf.Clamp01(Mathf.Min(p / 60f, (h - p) / 90f)));
                }
                column.localScale = Vector3.one;
            }
            foreach (var (z, root, mesh, glows) in risingViews)
            {
                bool show = z.y < gy + 26f;
                root.gameObject.SetActive(show);
                if (!show) continue;
                root.position = ToWorld(z.left, z.y, -1.25f);
                var v = mesh.vertices; var uv = mesh.uv;
                for (int i = 0; i < v.Length; i += 2)
                {
                    float px = v[i].x * Ppu;
                    v[i].y = (Mathf.Sin(px * 0.05f + t * 4f) * 4f + Mathf.Sin(px * 0.021f - t * 2.3f) * 3f) / Ppu;
                    uv[i] = new Vector2(v[i].x * 0.4f + t * 0.06f, 1f); uv[i + 1] = new Vector2(v[i].x * 0.4f + t * 0.06f, 0f);
                }
                mesh.vertices = v; mesh.uv = uv;
                for (int k = 0; k < glows.Count; k++) LevelFx.SetGlow(glows[k], FireCol * (0.4f + 0.12f * Mathf.Sin(t * 3f + k * 1.9f)));
                if (z.on && Random.value < Time.deltaTime * 14f)
                    fx.Mote(ToWorld(Random.Range(z.x0, z.x1), z.y, -1.25f), new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.8f, 1.8f), 0f), FireCol, 0.12f, 0.8f);
            }
        }

        /// <summary>The gorge behind the level: buttresses of red rock with wide, slow lava falls between them.</summary>
        void BuildMagmaBackdrop(Transform root, System.Random rnd)
        {
            float len = map.length / Ppu + 14f;
            for (int layer = 0; layer < 2; layer++)
            {
                float z = 9f + layer * 9f;
                // Plain dark rock with no glow, so only things that can burn Flex are bright.
                var rock = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = layer == 0 ? new Color(0.17f, 0.062f, 0.052f) : new Color(0.23f, 0.08f, 0.06f) };
                if (rock.HasProperty("_Smoothness")) rock.SetFloat("_Smoothness", 0f);
                for (float x = -10f; x < len; x += 5.5f + (float)rnd.NextDouble() * 3.5f + layer * 2f)
                {
                    var fall = FallView(root, bgFallMesh, bgFallMat, 1.1f + (float)rnd.NextDouble() * 1.3f + layer * 0.9f, 17f + layer * 5f);
                    fall.position = new Vector3(x + 2.4f, 12f + layer * 3f, z + 0.8f);
                    var pool = fx.Glow(root, FireCol * (0.4f - layer * 0.1f), 6f + layer * 2f);
                    pool.transform.position = new Vector3(x + 2.4f, -0.4f, z + 0.5f);
                    var cliff = Model("GorgeCliff", root);
                    if (cliff == null) continue;
                    cliff.localScale = new Vector3(3.2f, 3.6f + (float)rnd.NextDouble() * 1.4f, 3f) * (1f + layer * 0.35f);
                    cliff.position = new Vector3(x, -3f, z);
                    cliff.rotation = Quaternion.Euler(0f, (float)rnd.NextDouble() * 360f, 0f);
                    foreach (var r in cliff.GetComponentsInChildren<Renderer>())
                    {
                        var ms = r.sharedMaterials;
                        for (int k = 0; k < ms.Length; k++) ms[k] = rock;
                        r.sharedMaterials = ms;
                    }
                }
            }
        }

        void MagmaGUI(float w)
        {
            foreach (var z in map.risingLavas)
                if (z.on) GUI.Label(new Rect(0, 162, w, 26), "🌋 CLIMB!", center);
        }

#if UNITY_EDITOR
        /// <summary>The bot's part for this level: wait for a gap in the falls, ride updrafts, climb slab by slab. Null = play on.</summary>
        Vector2? AutoMagma(bool holdNow)
        {
            if (!map.magma) return null;
            foreach (var z in map.fireZones)
                if (z.kind == FireZone.Kind.Fall && flex.OnGround && z.x - flex.X > 36f && z.x - flex.X < 85f)
                {
                    // Walk through only if it stays dry until Flex is out the other side.
                    float c = (fireT + z.ph) % z.Period;
                    if (z.on || z.Period - c < 0.62f) { autoStuckT = 0f; return Vector2.zero; }
                }
            foreach (var u in map.updrafts)
                if (flex.X > u.x0 + 20f && flex.X < u.x1 && flex.Y > u.top + 60f && !flex.OnGround) { autoStuckT = 0f; return new Vector2(Mathf.Clamp(((u.x0 + u.x1) / 2f + 20f - flex.X) / 30f, -1f, 1f), 0f); }
            foreach (var z in map.risingLavas)
            {
                if (flex.X < z.x0 - 50f || flex.X >= z.x1 || flex.Y <= z.ledge.y || flex.Carry > 0f) continue;
                Solid goal = null;
                float feet = flex.OnGround ? flex.Y : autoClimbFrom;
                if (flex.OnGround) autoClimbFrom = flex.Y;
                foreach (var s in z.slabs) if (s.y < feet - 20f && (goal == null || s.y > goal.y)) goal = s;
                if (goal == null) return null;
                float dx = goal.x + goal.w / 2f - flex.X, edge = Mathf.Abs(dx) - goal.w / 2f;
                autoStuckT = 0f;
                // Step out from under the slab first, then jump up beside it and steer on top.
                if (flex.OnGround)
                {
                    if (edge < 14f) return new Vector2(dx > 0f ? -1f : 1f, 0f);
                    if (edge > 120f) return new Vector2(Mathf.Sign(dx), 0f);
                    if (!holdNow) { input.JumpEvents.Add(true); autoHold = 17; }
                    return new Vector2(Mathf.Sign(dx), 0f);
                }
                if (flex.Y > goal.y - 4f && edge < 16f) return Vector2.zero;
                return new Vector2(Mathf.Clamp(dx / 40f, -1f, 1f), 0f);
            }
            return null;
        }
        float autoClimbFrom;
#endif
    }
}
