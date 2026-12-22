using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.Flight3D
{
    /// <summary>
    /// Lava Tube Run (index8.html f8, theme 'lavatube', mode 'deliver'): the tunnel as a glowing magma tube with rock bars
    /// to dodge. Grab an ember, then fly it through a lantern to light it (+5); getting hit drops the ember.
    /// </summary>
    public partial class Flight3DTestLevel
    {
        bool Lava => !FlexNyx.Gameplay.Flying.BossChase.Active && (testTheme >= 0 ? testTheme == 4 : level != null && level.theme == "lavatube");
        PropSet lavaProps, fireProps;
        readonly List<(Obj3D o, Renderer glow, Light light)> lanterns = new List<(Obj3D, Renderer, Light)>();
        Renderer carryGlow;
        static readonly Color EmberCol = new Color(1f, 0.55f, 0.15f), LanternLit = new Color(1f, 0.78f, 0.35f);

        void ApplyLavaLook()
        {
            lavaProps = PropSet.Load("lavatube"); fireProps = PropSet.Load("fire");
            tuning.speed = 280f; tuning.gap = 500f;   // HTML F3_THEMES.lavatube spd 280, gap 500
            cam.backgroundColor = new Color(30 / 255f, 8 / 255f, 4 / 255f);   // HTML fog [30,8,4]
            RenderSettings.fogColor = cam.backgroundColor;
            RenderSettings.ambientLight = new Color(0.28f, 0.14f, 0.1f);
        }

        /// <summary>Dark basalt (HTML wall #3a2626) streaked with glowing magma cracks (moss #ff5a10), as an emission map.</summary>
        void LavaTunnelMaterial()
        {
            const int W = 256, Hh = 256;
            var tex = new Texture2D(W, Hh, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "LavaRock" };
            var emi = new Texture2D(W, Hh, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "LavaCracks" };
            var px = new Color32[W * Hh]; var ex = new Color32[W * Hh];
            Color rock = new Color(0x3a / 255f, 0x26 / 255f, 0x26 / 255f), dark = new Color(0.08f, 0.04f, 0.04f), magma = new Color(1f, 0.35f, 0.06f), hot = new Color(1f, 0.8f, 0.35f);
            for (int y = 0; y < Hh; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W, v = y / (float)Hh;
                    float grain = Mathf.PerlinNoise(u * 30f, v * 6f);
                    var c = Color.Lerp(dark, rock, 0.3f + grain * 0.7f);
                    // Cracks: thin bands where a noise field crosses 0.5, wider where a second field says "hot zone" (mossP 0.3).
                    float n = Mathf.PerlinNoise(u * 9f + 3f, v * 3f + 1f), zone = Mathf.PerlinNoise(u * 4f + 20f, v * 2f + 9f);
                    // Sparse: only in the hot zones (about a third of the wall, HTML mossP 0.3), thin elsewhere none.
                    float crack = zone > 0.55f ? Mathf.Clamp01(1f - Mathf.Abs(n - 0.5f) * 40f) * Mathf.Clamp01((zone - 0.55f) * 8f) : 0f;
                    Color e = Color.black;
                    if (crack > 0f) { e = Color.Lerp(magma, hot, crack * crack) * crack; c = Color.Lerp(c, magma * 0.6f, crack * 0.6f); }
                    px[y * W + x] = c; ex[y * W + x] = e;
                }
            for (int y = 0; y < Hh; y++)
                for (int x = 0; x < 16; x++)
                {
                    float k = x / 16f; int a = y * W + (W - 16 + x), b = y * W + x;
                    px[a] = Color32.Lerp(px[a], px[b], k); ex[a] = Color32.Lerp(ex[a], ex[b], k);
                }
            tex.SetPixels32(px); tex.Apply(true); emi.SetPixels32(ex); emi.Apply(true);
            var tm = tunnelView.GetComponent<Renderer>().material;
            tm.mainTexture = tex;
            tm.EnableKeyword("_EMISSION");
            if (tm.HasProperty("_EmissionMap")) tm.SetTexture("_EmissionMap", emi);
            tm.SetColor("_EmissionColor", Color.white * 1.1f);
            if (tm.HasProperty("_EmissionMap")) tm.SetTextureScale("_EmissionMap", tm.mainTextureScale);
        }

        Transform LavaModel(string name, Transform parent) => Model(lavaProps, name, parent) ?? Model(fireProps, name, parent);

        /// <summary>Ember crystals on the walls, drifting embers and the furnace-bright way out.</summary>
        void DressLavaTunnel()
        {
            var rnd = new System.Random(8);
            var root = new GameObject("Lava tube dressing").transform; root.SetParent(transform, false);
            for (float z = 200f; z < EndZ + 400f; z += 80f + (float)rnd.NextDouble() * 100f)
            {
                float a = (float)rnd.NextDouble() * 6.2832f, r = tuning.radius * 0.97f;
                var v = LavaModel("EmberCrystal", root);
                if (v == null) break;
                var wall = U(TunnelPath.X(z) + Mathf.Cos(a) * r, TunnelPath.Y(z) + Mathf.Sin(a) * r, z);
                var centre = U(TunnelPath.X(z), TunnelPath.Y(z), z);
                v.position = wall;
                v.rotation = Quaternion.FromToRotation(Vector3.up, (centre - wall).normalized);
                v.localScale = Vector3.one * (0.8f + (float)rnd.NextDouble() * 0.7f);
            }
            var flyMat = new Material(ringMaterial) { color = new Color(1f, 0.7f, 0.3f) };
            flyMat.EnableKeyword("_EMISSION"); flyMat.SetColor("_EmissionColor", new Color(1f, 0.7f, 0.31f) * 3f);   // HTML fly 255,180,80
            for (int i = 0; i < 260; i++)
            {
                float z = (float)rnd.NextDouble() * (EndZ + 300f), a = (float)rnd.NextDouble() * 6.2832f, rr = tuning.radius * (0.5f + (float)rnd.NextDouble() * 0.45f);
                var f = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(f.GetComponent<Collider>());
                f.transform.SetParent(root, false); f.GetComponent<Renderer>().sharedMaterial = flyMat;
                f.transform.localScale = Vector3.one * 0.05f;
                f.transform.position = U(TunnelPath.X(z) + Mathf.Cos(a) * rr, TunnelPath.Y(z) + Mathf.Sin(a) * rr, z);
                fireflies.Add(f.transform);
            }
            // The way out (HTML endIn #fff6c0, endMid #ffb040, endLight 200,90,30).
            float ez = EndZ + 80f;
            var exit = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(exit.GetComponent<Collider>());
            exit.transform.SetParent(root, false);
            exit.transform.position = U(TunnelPath.X(ez), TunnelPath.Y(ez), ez);
            exit.transform.localScale = new Vector3(tuning.radius * 1.9f / S, tuning.radius * 1.9f / S, 0.2f);
            var em = new Material(ringMaterial) { color = new Color(1f, 0.96f, 0.75f) };
            em.EnableKeyword("_EMISSION"); em.SetColor("_EmissionColor", new Color(1f, 0.7f, 0.25f) * 4f);
            exit.GetComponent<Renderer>().sharedMaterial = em;
            var sun = new GameObject("Furnace light").AddComponent<Light>();
            sun.type = LightType.Point; sun.range = 40f; sun.intensity = 6f; sun.color = new Color(200 / 255f, 90 / 255f, 30 / 255f);
            sun.transform.SetParent(root, false); sun.transform.position = exit.transform.position - new Vector3(0f, 0f, 2f);
            carryGlow = fx.Glow(nyxView, EmberCol, 1.1f);
            carryGlow.transform.localPosition = new Vector3(0f, 0.35f, -0.1f);
            carryGlow.enabled = false;
        }

        bool MakeLavaView(Obj3D o)
        {
            switch (o.kind)
            {
                case Obj3DKind.Root:
                {
                    var t = LavaModel("BasaltBeam", transform);
                    if (t == null) return false;
                    float cx = TunnelPath.X(o.z) + o.nx * o.offset, cy = TunnelPath.Y(o.z) + o.ny * o.offset;
                    var dir = new Vector3(Mathf.Cos(o.angle), -Mathf.Sin(o.angle), 0f);
                    float thick = tuning.rootHalfWidth * 2f / S;
                    t.rotation = Quaternion.FromToRotation(Vector3.right, dir);
                    t.localScale = new Vector3(tuning.radius * 2.3f / S, thick * 1.1f, thick * 1.1f);
                    t.position = U(cx, cy, o.z);
                    o.view = t; return true;
                }
                case Obj3DKind.Target:
                {
                    var t = LavaModel("EmberBat", transform);
                    if (t == null) return false;
                    t.localScale = Vector3.one * 1.1f;
                    // No turn needed: Blender +Y (its face) already looks back up the tunnel at Nyx, as at the side-scroll camera.
                    t.position = U(o.x, o.y, o.z);
                    o.view = t; return true;
                }
                case Obj3DKind.Orb:
                {
                    var t = new GameObject("Ember").transform; t.SetParent(transform, false);
                    t.position = U(o.x, o.y, o.z);
                    fx.Glow(t, EmberCol, 2.2f);
                    fx.Glow(t, new Color(1f, 0.94f, 0.7f), 0.8f).transform.localPosition = new Vector3(0f, 0f, -0.05f);
                    var core = Prim(PrimitiveType.Sphere, t, new Color(1f, 0.9f, 0.6f)); core.localScale = Vector3.one * 0.22f;
                    o.view = t; return true;
                }
                case Obj3DKind.Lantern:
                {
                    var t = LavaModel("Lantern", transform) ?? Prim(PrimitiveType.Cube, transform, new Color(0.3f, 0.22f, 0.16f));
                    t.localScale = Vector3.one * 1.1f;
                    t.position = U(o.x, o.y, o.z);
                    var g = fx.Glow(t, LanternLit * 0.15f, 1.6f); g.transform.localPosition = Vector3.zero;
                    var l = new GameObject("Lantern light").AddComponent<Light>(); l.type = LightType.Point; l.range = 6f; l.intensity = 0f; l.color = LanternLit;
                    l.transform.SetParent(t, false);
                    lanterns.Add((o, g, l));
                    o.view = t; return true;
                }
            }
            return false;
        }

        /// <summary>SimStep: an ember or lantern was reached. Returns true when handled.</summary>
        bool LavaGot(Obj3D o)
        {
            if (o.kind == Obj3DKind.Orb)
            {
                Toast("🔥 GOT THE EMBER!"); fx.Play("Chime", 0.6f, 0.05f);
                if (o.view != null) { fx.Burst(o.view.position, EmberCol, 14, 2.4f, 0.1f, 0.5f); o.view.gameObject.SetActive(false); }
                return true;
            }
            if (o.kind == Obj3DKind.Lantern)
            {
                if (o.collected) { moths += 5; Toast("🏮 LANTERN LIT! +5"); fx.Play("Star", 0.9f, 0f); if (o.view != null) fx.Burst(o.view.position, LanternLit, 26, 3f, 0.12f, 0.6f); }
                else Toast("🏮 Bring an ember!");
                return true;
            }
            return false;
        }

        void LavaHit()
        {
            if (sim.Carry) { sim.Carry = false; Toast("💨 You dropped the ember!"); }
        }

        void SyncLava()
        {
            if (!Lava) return;
            float t = Time.time;
            if (carryGlow != null)
            {
                carryGlow.enabled = sim.Carry;
                carryGlow.transform.localPosition = new Vector3(Mathf.Sin(t * 6f) * 0.08f, 0.35f, -0.1f);
            }
            for (int i = lanterns.Count - 1; i >= 0; i--)
            {
                var (o, g, l) = lanterns[i];
                if (o.view == null) { lanterns.RemoveAt(i); continue; }
                bool lit = o.collected;
                float pulse = !lit && sim.Carry ? 0.45f + 0.35f * Mathf.Sin(t * 8f) : 0f;   // shows where to take the ember
                LevelFx.SetGlow(g, lit ? LanternLit * (0.9f + 0.1f * Mathf.Sin(t * 9f)) : LanternLit * (0.12f + pulse));
                g.transform.localScale = Vector3.one * (lit ? 2.2f : 1.4f + pulse);
                l.intensity = lit ? 3f : 0f;
                o.view.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.5f + o.z) * 6f);
            }
            foreach (var o in sim.Objects)
                if (o.kind == Obj3DKind.Orb && o.view != null) o.view.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(t * 7f + o.z));
        }
    }
}
