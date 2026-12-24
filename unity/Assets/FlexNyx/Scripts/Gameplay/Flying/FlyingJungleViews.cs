using System.Collections.Generic;
using UnityEngine;

namespace FlexNyx.Gameplay.Flying
{
    /// <summary>How Jungle Canopy looks (rules in FlyingJungle.cs, models in Tools/art/props_jungle.py): late-afternoon sun through hazy leaves, vines, monkeys, the waterfall and the rope bridge.</summary>
    public partial class FlyingTestLevel
    {
        bool JungleId => LevelId == "e2"; static readonly Color JungleSky = new Color(0.60f, 0.83f, 0.66f), JungleFar = new Color(0.50f, 0.74f, 0.56f);
        bool saidThrow, saidSnake, saidFalls, saidBridge; Material waterMat, foamMat, ropeMat; readonly List<Transform> sunBeams = new List<Transform>();

        void BuildJungleScenery()
        {
            var root = new GameObject("Jungle").transform; root.SetParent(transform, false); sceneryRoot = root; float ppu = tuning.pixelsPerUnit, floorY = -gameH / ppu / 2f; cam.backgroundColor = JungleSky; RenderSettings.fogColor = JungleSky; RenderSettings.fogStartDistance = -camHome.z + 3f; RenderSettings.fogEndDistance = -camHome.z + 38f; RenderSettings.ambientLight = new Color(0.52f, 0.60f, 0.50f);
            var sun = FindAnyObjectByType<Light>(); if (sun != null) { sun.color = new Color(1f, 0.94f, 0.76f); sun.intensity = 1.25f; }
            var ball = fx.Glow(root, new Color(1f, 0.93f, 0.62f), 1f); ball.transform.position = new Vector3(5f, 6.5f, 33f); ball.transform.localScale = Vector3.one * 26f; LevelFx.SetGlow(ball, new Color(1f, 0.88f, 0.5f) * 0.55f);
            var ground = Prim(PrimitiveType.Cube, root, Mat(new Color(0.20f, 0.42f, 0.16f), 0.1f)); ground.position = new Vector3(0f, floorY - 0.3f, 2f); ground.localScale = new Vector3(120f, 0.6f, 10f);
            string[] kinds = { "BgTree", "BgTreeTall" }; for (int layer = 0; layer < 4; layer++)
            {
                // Closer = greener and darker; far ones melt into the haze.
                float z = 5f + layer * 6f, parallax = 0.55f - layer * 0.13f, span = 44f + layer * 18f; int count = 10 + layer * 3; var a = Mat(Color.Lerp(new Color(0.16f, 0.40f, 0.22f), JungleFar, layer / 3.4f), 0.05f); var b = Mat(Color.Lerp(new Color(0.24f, 0.50f, 0.24f), JungleFar * 1.05f, layer / 3.4f), 0.05f);
                for (int i = 0; i < count; i++) { float x = -span / 2f + i * span / count + Random.value * 1.5f, size = 4.6f + Random.value * 3f + layer * 2.2f; var v = Model(kinds[i % 2], root); if (v == null) break; v.localScale = Vector3.one * size; v.position = new Vector3(x, floorY, z); v.rotation = Quaternion.Euler(0f, Random.value * 360f, 0f); Recolor(v, i % 2 == 0 ? a : b); scenery.Add((v, parallax, span)); }
            }
            // Leaves hanging in from the top, and big ferns along the bottom.
            for (int i = 0; i < 18; i++) { var v = Model(i % 3 == 0 ? "BigLeaf" : "JungleCrown", root); if (v == null) break; float x = -25f + i * 2.8f + Random.value; v.localScale = Vector3.one * (i % 3 == 0 ? 1.9f : 2.4f + Random.value); v.position = new Vector3(x, -floorY + (i % 3 == 0 ? 0.25f : 0.75f), 1.4f + Random.value); v.rotation = Quaternion.Euler(i % 3 == 0 ? 180f : 0f, Random.value * 360f, Random.Range(-14f, 14f)); scenery.Add((v, 0.9f, 50f)); }
            string[] near = { "Fern", "BigLeaf", "Fern", "Rock" }; for (int i = 0; i < 18; i++) { var v = Model(near[i % 4], root); if (v == null) break; v.localScale = Vector3.one * (0.8f + Random.value * 0.7f) * (i % 4 == 1 ? 1.5f : 1f); v.position = new Vector3(-24f + i * 2.8f + Random.value, floorY, 0.9f + Random.value * 1.2f); v.rotation = Quaternion.Euler(0f, Random.value * 360f, 0f); scenery.Add((v, 1f, 50f)); }
            for (int i = 0; i < 5; i++) { var g = fx.Glow(root, Color.white, 1f); g.transform.localScale = new Vector3(1.8f + Random.value * 1.4f, 26f, 1f); g.transform.position = new Vector3(-11f + i * 5.4f, 3f, 4f + i); g.transform.rotation = Quaternion.Euler(0f, 0f, -24f); LevelFx.SetGlow(g, new Color(1f, 0.93f, 0.6f) * 0.10f); sunBeams.Add(g.transform); scenery.Add((g.transform, 0.25f, 30f)); }
            waterMat = Mat(new Color(0.16f, 0.46f, 0.60f), 0f, new Color(0.02f, 0.10f, 0.14f)); foamMat = Mat(new Color(0.55f, 0.80f, 0.86f), 0f, new Color(0.03f, 0.08f, 0.1f)); ropeMat = Mat(new Color(0.85f, 0.72f, 0.47f), 0.1f);
        }

        void WireJungle()
        {
            saidThrow = saidSnake = saidFalls = saidBridge = false; rules.JungleSaid += (x, y, what) =>
            {
                switch (what)
                {
                    case "throw": fx.Play("Whoosh", 0.5f, 0.15f, 0.05f); if (!saidThrow) { saidThrow = true; Toast("Coconuts! Shoot one and it goes back to him"); } break;
                    case "crack": fx.Play("Crack", 0.8f, 0.1f); fx.Burst(ToWorld(x, y, -0.3f), new Color(1f, 0.92f, 0.7f), 12, 2.6f, 0.14f, 0.5f); break;
                    case "bonk": fx.Play("Pop", 1f, 0.05f); fx.Play("Crack", 0.6f); fx.Burst(ToWorld(x, y, -0.3f), new Color(1f, 0.86f, 0.35f), 22, 3.4f, 0.17f, 0.8f); break;
                    case "snake": fx.Play("Whoosh", 0.7f, 0.3f); if (!saidSnake) { saidSnake = true; Toast("That's not a vine!"); } break;
                    case "banana": fx.Play("Pop", 0.8f, 0.3f); Toast("That was his lunch."); break;
                    case "plank": fx.Play("Crack", 0.4f, 0.2f, 0.05f); shake = Mathf.Max(shake, 0.07f); fx.Burst(ToWorld(x, y, 0f), new Color(0.8f, 0.6f, 0.35f), 6, 2f, 0.12f, 0.5f); if (!saidBridge) { saidBridge = true; Toast("The bridge is coming apart. Fly!"); fx.Play("Boom", 0.6f); } break;
                }
            };
        }

        Transform Thing(string name, float px) { var v = Model(name, dynamicRoot) ?? Prim(PrimitiveType.Sphere, dynamicRoot, leafMat); v.localScale = Vector3.one * (px / tuning.pixelsPerUnit); return v; }

        void SyncVine(FlyingRules.Vine v, float now)
        {
            float ppu = tuning.pixelsPerUnit; if (v.view == null)
            {
                var root = new GameObject(v.snake ? "Snake" : "Vine").transform; root.SetParent(dynamicRoot, false); var rope = new GameObject("rope").transform; rope.SetParent(root, false); int n = Mathf.CeilToInt(v.full / ppu / 1.1f); for (int i = 0; i < n; i++) { var r = Model("VineRope", rope); if (r == null) break; r.localScale = Vector3.one * 1.12f; r.localPosition = Vector3.up * (i * 1.1f); r.localRotation = Quaternion.Euler(0f, i * 70f, 0f); }
                var end = Model("VineClump", root); if (end != null) { end.name = "clump"; end.localScale = Vector3.one * (v.r * (v.snake ? 1.5f : 2.3f) / ppu); }
                if (v.snake) { var body = new GameObject("body").transform; body.SetParent(root, false); for (int i = 0; i < n; i++) { var r = Model("SnakeBody", body); if (r == null) break; r.localScale = new Vector3(1.35f, 1.3f, 1.35f); r.localPosition = new Vector3(0.09f * Mathf.Sin(i * 1.3f), i * 1.1f, 0f); } var h = Model("SnakeHead", root); if (h != null) { h.name = "head"; h.localScale = Vector3.one * (v.r * 2.6f / ppu); } }
                v.view = root;
            }
            // The pivot is the clump, so it leaves the screen with what can be hit; the rope runs up to the canopy.
            v.view.position = ToWorld(v.Tx, v.Ty, -0.05f); v.view.rotation = Quaternion.Euler(0f, 0f, v.A * Mathf.Rad2Deg); for (int i = 0; i < v.view.childCount; i++)
            {
                var c = v.view.GetChild(i); switch (c.name) { case "rope": c.gameObject.SetActive(!v.awake); break; case "clump": c.gameObject.SetActive(!v.awake); c.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(now * 2f + v.x * 0.01f) * 5f); break; case "body": c.gameObject.SetActive(v.awake); break; case "head": c.gameObject.SetActive(v.awake); c.localRotation = Quaternion.Euler(0f, 30f, Mathf.Sin(now * 7f) * 9f); break; }
            }
        }

        void SyncMonkey(FlyingRules.Monkey m, float now)
        {
            float ppu = tuning.pixelsPerUnit; if (m.view == null) { m.view = new GameObject("Monkey").transform; m.view.SetParent(dynamicRoot, false); foreach (var k in new[] { "Monkey", "MonkeyShock" }) { var v = Model(k, m.view); if (v != null) { v.name = k; v.localScale = Vector3.one * (78f / ppu); v.localRotation = Quaternion.Euler(0f, 24f, 0f); } } }
            bool upset = m.sad || m.hit; if (m.view.childCount > 1) { m.view.GetChild(0).gameObject.SetActive(!upset); m.view.GetChild(1).gameObject.SetActive(upset); } float wind = m.t > m.every - 26 ? (m.t - m.every + 26) / 26f : 0f, bob = Mathf.Abs(Mathf.Sin(now * 4f + m.x * 0.02f)) * 0.06f; m.view.position = ToWorld(m.x, m.y, 0.05f) + Vector3.up * bob; m.view.rotation = Quaternion.Euler(0f, 0f, m.hit ? m.view.eulerAngles.z + 420f * Time.deltaTime : m.sad ? Mathf.Sin(now * 9f) * 6f : -28f * wind);
        }

        void SyncFalls(FlyingRules.Falls f, float now)
        {
            float ppu = tuning.pixelsPerUnit, wide = (f.w1 - f.w0) / ppu, high = gameH / ppu + 2f; if (f.view == null)
            {
                f.view = new GameObject("Waterfall").transform; f.view.SetParent(dynamicRoot, false); var sheet = Prim(PrimitiveType.Cube, f.view, waterMat); sheet.localScale = new Vector3(wide * 0.86f, high, 0.2f); sheet.localPosition = new Vector3(0f, 0f, 1.7f);
                for (int i = 0; i < 70; i++) { var s = Prim(PrimitiveType.Cube, f.view, foamMat); s.name = "foam"; s.localScale = new Vector3(0.05f + Random.value * 0.10f, 0.7f + Random.value * 1.6f, 0.05f); s.localPosition = new Vector3(Random.Range(-0.42f, 0.42f) * wide, Random.Range(-0.5f, 0.5f) * high, 1.55f); }
                for (int i = 0; i < 12; i++) { var r = Model("FallRock", f.view); if (r == null) break; bool left = i < 6; r.localScale = Vector3.one * (1.9f + Random.value); r.localPosition = new Vector3((left ? -0.46f : 0.46f) * wide + Random.Range(-0.5f, 0.5f), -high * 0.5f + (i % 6) * high / 5.4f - 0.6f, 1.3f); r.localRotation = Quaternion.Euler(0f, Random.value * 360f, Random.Range(-20f, 20f)); }
                // The rainbow stands in the spray.
                Color[] bow = { new Color(1f, 0.35f, 0.35f), new Color(1f, 0.65f, 0.25f), new Color(1f, 0.95f, 0.4f), new Color(0.45f, 0.95f, 0.5f), new Color(0.4f, 0.7f, 1f), new Color(0.75f, 0.5f, 1f) }; for (int b = 0; b < 6; b++) { var l = new GameObject("bow").AddComponent<LineRenderer>(); l.transform.SetParent(f.view, false); l.useWorldSpace = false; l.sharedMaterial = Mat(bow[b], 0f, bow[b] * 0.55f); l.widthMultiplier = 0.13f; l.positionCount = 40; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; float r = 4.3f - b * 0.125f; for (int k = 0; k < 40; k++) { float a = Mathf.PI * (k / 39f); l.SetPosition(k, new Vector3(Mathf.Cos(a) * r + wide * 0.18f, Mathf.Sin(a) * r - high * 0.42f, 1.25f)); } }
            }
            f.view.position = ToWorld((f.x0 + f.x1) / 2f, gameH / 2f, 0f); for (int i = 0; i < f.view.childCount; i++) { var c = f.view.GetChild(i); if (c.name != "foam") continue; var p = c.localPosition; p.y -= (7f + (i % 7) * 0.7f) * Time.deltaTime * (rules.SlowMo ? 0.4f : 1f); if (p.y < -high * 0.5f) p.y += high; c.localPosition = p; }
            if (f.x0 < gameW && f.x1 > 0f && phase == Phase.Playing) { if (!saidFalls && f.x0 < NyxX + 200f) { saidFalls = true; fx.Play("Wind", 0.9f, 0f); Toast("Down the waterfall!"); } if (Random.value < 0.25f) fx.Mote(ToWorld(Random.Range(Mathf.Max(0f, f.x0 + 150f), Mathf.Min(gameW, f.x1 - 150f)), gameH - 20f, 0.2f), new Vector3(Random.Range(-1f, 1f), 1.6f, 0f), new Color(0.5f, 0.7f, 0.75f), 0.12f, 0.9f); }
        }

        void SyncJungle(float now)
        {
            if (!rules.IsJungle) return; float ppu = tuning.pixelsPerUnit; foreach (var v in rules.vines) SyncVine(v, now); foreach (var m in rules.monkeys) SyncMonkey(m, now); foreach (var f in rules.falls) SyncFalls(f, now);
            foreach (var c in rules.cocos) { if (c.view == null) c.view = Thing(c.banana ? "Banana" : "Coconut", c.banana ? 46f : 34f); c.view.position = ToWorld(c.x, c.y, -0.2f); c.view.rotation = Quaternion.Euler(0f, 0f, c.spin * 57f); if (c.back && Random.value < 0.6f) fx.Mote(c.view.position, Vector3.zero, new Color(1f, 0.85f, 0.4f), 0.16f, 0.4f); }
            foreach (var p in rules.planks)
            {
                if (p.view == null) { p.view = new GameObject("Plank").transform; p.view.SetParent(dynamicRoot, false); var b = Model("Plank", p.view); if (b != null) b.localScale = Vector3.one * (36f / ppu); foreach (float z in new[] { -0.26f, 0.26f }) { var r = Prim(PrimitiveType.Cube, p.view, ropeMat); r.localScale = new Vector3(40f / ppu, 0.035f, 0.035f); r.localPosition = new Vector3(0f, 0.36f, z); } if (((int)(p.x / 38f) & 3) == 0) foreach (float z in new[] { -0.26f, 0.26f }) { var q = Model("BridgePost", p.view); if (q == null) break; q.localScale = new Vector3(0.45f, 0.42f, 0.45f); q.localPosition = new Vector3(0f, 0f, z); } }
                p.view.position = ToWorld(p.x, p.y + (p.fall ? 0f : Mathf.Sin(now * 3f + p.x * 0.012f) * 3f), 0f); p.view.rotation = Quaternion.Euler(0f, 0f, p.vy * 6f);
            }
        }
    }
}
