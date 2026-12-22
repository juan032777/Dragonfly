using System.Collections.Generic;
using FlexNyx.Data;
using UnityEngine;

namespace FlexNyx.Gameplay.OnFoot
{
    /// <summary>What Frog Bog's rules look like (OnFootBog.cs), and the checkpoint lanterns and hidden pages of every reworked level.</summary>
    public partial class OnFootTestLevel
    {
        PropSet bogSet;
        static readonly Color LampCol = new Color(1f, 0.8f, 0.4f), BogPageCol = new Color(1f, 0.86f, 0.45f);
        readonly Dictionary<BigFrog, Transform> toadViews = new Dictionary<BigFrog, Transform>();
        readonly Dictionary<Froglet, Transform> frogletViews = new Dictionary<Froglet, Transform>();
        readonly Dictionary<FrogLog, (Transform log, Transform gate, Renderer[] lamps)> frogLogViews = new Dictionary<FrogLog, (Transform, Transform, Renderer[])>();
        readonly Dictionary<SmugLog, Transform> smugViews = new Dictionary<SmugLog, Transform>();
        readonly Dictionary<Checkpoint, Renderer> lampGlows = new Dictionary<Checkpoint, Renderer>();
        readonly Dictionary<FootPage, Transform> pageViews = new Dictionary<FootPage, Transform>();
        readonly Dictionary<HiddenBlock, Transform> hiddenViews = new Dictionary<HiddenBlock, Transform>();
        Transform bogMoon; Renderer bogHalo;
        GUIStyle pageStyle;

        /// <summary>Levels use the bog set's models too (Model() looks here last).</summary>
        GameObject BogProp(string name) { bogSet ??= PropSet.Load("bog"); return bogSet != null ? bogSet.Get(name) : null; }

        Transform BogLogView(Transform parent, float x, float y, float w)
        {
            var v = Model("BogLog", parent);
            if (v == null) return Box(parent, x, y, w, 34f, 0.5f, new Color(0.35f, 0.23f, 0.13f));
            v.localScale = new Vector3(w / Ppu, 1f, 1f); v.position = ToWorld(x + w / 2f, y, 0f);
            return v;
        }

        void BuildBogViews()
        {
            toadViews.Clear(); frogletViews.Clear(); frogLogViews.Clear(); smugViews.Clear(); lampGlows.Clear(); pageViews.Clear(); hiddenViews.Clear();
            bogMoon = null; bogHalo = null;
            foreach (var f in map.bigFrogs)
            {
                var v = Model("BigFrog", levelRoot);
                if (v == null) { v = Prim(PrimitiveType.Sphere, levelRoot, new Color(0.12f, 0.5f, 0.52f)); v.localScale = new Vector3(1f, 0.6f, 0.8f); }
                toadViews[f] = v;
            }
            foreach (var p in map.frogLogs)
            {
                var log = BogLogView(levelRoot, p.log.x, p.log.y, p.log.w);
                var gate = new GameObject("Reed gate").transform; gate.SetParent(levelRoot, false);
                if (Stretch("ReedGate", gate, p.gate.x, p.gateY0, p.gate.w, p.gate.h, 0.9f) == null) Box(gate, p.gate.x, p.gateY0, p.gate.w, p.gate.h, 0.8f, new Color(0.55f, 0.46f, 0.2f));
                // The rope from the log, over a branch, to the gate: you can see that they are connected.
                float ropeX = p.log.x + p.log.w - 16f, topY = map.groundY - 300f;
                Box(levelRoot, ropeX - 40f, topY - 8f, p.gate.x - ropeX + 100f, 18f, 0.3f, new Color(0.26f, 0.17f, 0.1f)).position += new Vector3(0f, 0f, 0.35f);
                var line = new GameObject("Rope").AddComponent<LineRenderer>(); line.transform.SetParent(log, false);
                line.positionCount = 3; line.useWorldSpace = true; line.widthMultiplier = 0.035f; line.material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.85f, 0.75f, 0.5f) };
                line.name = "rope";
                // Three frog lights on the gate, one for each frog that is still missing.
                var lamps = new Renderer[3];
                for (int i = 0; i < 3; i++) lamps[i] = fx.Glow(levelRoot, Color.black, 0.9f);
                frogLogViews[p] = (log, gate, lamps);
                foreach (var f in p.frogs) frogletViews[f] = MakeFroglet(levelRoot, 0.5f);
            }
            foreach (var g in map.smugLogs)
            {
                var root = new GameObject("Smug frogs").transform; root.SetParent(levelRoot, false);
                var log = Model("BogLog", root); if (log != null) log.localScale = new Vector3(3.1f, 1f, 1f);
                for (int i = 0; i < 4; i++)
                {
                    var f = MakeFroglet(root, 0.62f + (i == 1 ? 0.14f : 0f)); f.name = "f" + i;
                    f.localPosition = new Vector3(-1.1f + i * 0.72f, 0f, 0f);
                }
                smugViews[g] = root;
            }
            // Logs up in the air hang from vines.
            foreach (var m in map.movers)
                if (m.kind == MoverKind.Sink && m.baseY < map.groundY - 45f)
                    foreach (float side in new[] { 0.2f, 0.8f })
                        Box(levelRoot, m.x + m.w * side - 2f, m.baseY - 900f, 4f, 960f, 0.04f, new Color(0.1f, 0.2f, 0.09f)).position += new Vector3(0f, 0f, 0.3f);
            foreach (var c in map.checkpoints)
            {
                if (Place("CheckPost", levelRoot, c.x, c.y, 1.15f, -0.15f) == null) Box(levelRoot, c.x - 4f, c.y - 150f, 8f, 150f, 0.1f, new Color(0.3f, 0.2f, 0.12f));
                var g = fx.Glow(levelRoot, LampCol * 0.12f, 1.2f); g.transform.position = ToWorld(c.x + 33f, c.y - 126f, -0.3f);
                lampGlows[c] = g;
            }
            if (map.moonX > 0f)
            {
                bogMoon = Model("Moon", levelRoot) ?? Prim(PrimitiveType.Sphere, levelRoot, new Color(0.85f, 1f, 0.8f));
                bogMoon.localScale = Vector3.one * 9f;
                var shine = MoonMat(new Color(0.8f, 1f, 0.85f), new Color(0.75f, 1.05f, 0.8f)); var dark = MoonMat(new Color(0.6f, 0.82f, 0.68f), new Color(0.5f, 0.74f, 0.56f));
                foreach (var mr in bogMoon.GetComponentsInChildren<Renderer>()) { var mats = mr.sharedMaterials; for (int i = 0; i < mats.Length; i++) mats[i] = shine; mr.sharedMaterials = mats; }
                foreach (var (cx, cy, cr) in new[] { (-0.2f, 0.14f, 0.13f), (0.12f, 0.24f, 0.08f), (0.17f, -0.08f, 0.16f), (-0.12f, -0.2f, 0.1f), (-0.32f, -0.05f, 0.06f), (0.04f, 0.05f, 0.05f) })
                {
                    float z = Mathf.Sqrt(0.25f - cx * cx - cy * cy);
                    var crater = Prim(PrimitiveType.Sphere, bogMoon, Color.white); crater.GetComponent<Renderer>().sharedMaterial = dark;
                    crater.localPosition = new Vector3(cx, cy, -z); crater.localRotation = Quaternion.LookRotation(new Vector3(cx, cy, -z)); crater.localScale = new Vector3(cr * 2f, cr * 2f, 0.012f);
                }
                bogHalo = fx.Glow(levelRoot, new Color(0.5f, 0.9f, 0.75f) * 0.95f, 32f);
            }
        }

        /// <summary>Glows through the night mist by itself, whatever the level's light is.</summary>
        static Material MoonMat(Color c, Color glow)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = c };
            m.SetFloat("_Smoothness", 0f); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow);
            return m;
        }

        Transform MakeFroglet(Transform parent, float size)
        {
            var v = Model("Froglet", parent);
            if (v == null) v = Prim(PrimitiveType.Sphere, parent, new Color(0.75f, 0.88f, 0.25f));
            v.localScale = Vector3.one * size;
            return v;
        }

        void SyncBogViews()
        {
            float now = Time.time;
            foreach (var kv in toadViews)
            {
                var f = kv.Key; var v = kv.Value;
                float crouch = f.Flying ? 0f : Mathf.Clamp01(f.ready / BigFrog.ReadyTime);
                v.position = ToWorld(f.m.x + f.m.w / 2f, f.m.y, 0.05f);
                bool back = f.Flying && f.to < f.at;
                float tilt = f.Flying ? Mathf.Lerp(16f, -14f, f.air) : 0f;
                v.rotation = Quaternion.Euler(0f, 0f, back ? -tilt : tilt);
                float stretch = f.Flying ? 1.1f - 0.15f * Mathf.Sin(f.air * Mathf.PI) : 1f - 0.16f * crouch + 0.015f * Mathf.Sin(now * 2.2f + f.sx[0]);
                v.localScale = new Vector3((back ? -1f : 1f) / Mathf.Sqrt(stretch), stretch, 1f / Mathf.Sqrt(stretch));   // mirrored, not turned, so we always see his face
            }
            foreach (var kv in frogletViews)
            {
                var f = kv.Key; var v = kv.Value;
                float bob = f.following ? 0f : Mathf.Max(0f, Mathf.Sin(f.hop * 6f)) * (Mathf.Sin(f.hop * 1.3f) > 0.2f ? 10f : 0f);   // little excited hops while waiting
                v.position = ToWorld(f.x, f.y - bob, -0.2f);
                v.localScale = new Vector3(f.x > flex.X + 6f ? -0.5f : 0.5f, 0.5f, 0.5f);
            }
            foreach (var kv in frogLogViews)
            {
                var p = kv.Key; var (log, gate, lamps) = kv.Value;
                log.position = ToWorld(p.log.x + p.log.w / 2f, p.log.y, 0f);
                log.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(now * 1.4f) * 0.8f);
                gate.position = new Vector3(0f, (p.gateY0 - p.gate.y) / Ppu, 0f);
                var line = log.GetComponentInChildren<LineRenderer>();
                if (line != null)
                {
                    float rx = p.log.x + p.log.w - 16f, ty = map.groundY - 300f;
                    line.SetPosition(0, ToWorld(rx, p.log.y, -0.1f)); line.SetPosition(1, ToWorld(rx, ty, 0.1f)); line.SetPosition(2, ToWorld(p.gate.x + p.gate.w / 2f, ty, 0.1f));
                }
                int sat = 0; foreach (var f in p.frogs) if (f.onLog && f.jumpT >= 1f) sat++;
                for (int i = 0; i < 3; i++)
                {
                    bool on = i < sat;
                    lamps[i].transform.position = ToWorld(p.gate.x + p.gate.w / 2f, p.gate.y + p.gate.h - 70f - i * 46f, -0.6f);
                    lamps[i].transform.localScale = Vector3.one * (on ? 1.1f + 0.1f * Mathf.Sin(now * 5f + i) : 0.5f);
                    FlexNyx.Gameplay.LevelFx.SetGlow(lamps[i], on ? new Color(0.8f, 1f, 0.3f) : new Color(0.25f, 0.3f, 0.12f));
                }
            }
            foreach (var kv in smugViews)
            {
                // 0-1 s proud, 1-4 s slowly going under without a flicker of concern, 4-5.5 s only bubbles, then up again, still proud.
                var g = kv.Key; var v = kv.Value; float t = g.t;
                float down = t < 1f ? 0f : t < 4.1f ? Mathf.SmoothStep(0f, 1f, (t - 1f) / 3.1f) * 58f : t < 5.6f ? 58f + (t - 4.1f) * 30f : Mathf.Lerp(100f, -10f, Mathf.SmoothStep(0f, 1f, (t - 5.6f) / 1.1f));
                v.position = ToWorld(g.x, g.y + down, 0.45f);
                v.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(now * 1.7f) * 1.5f);
                bool turn = Mathf.Repeat(t, 2.6f) > 1.9f;
                for (int i = 0; i < 4; i++) { var f = v.Find("f" + i); if (f == null) continue; float size = Mathf.Abs(f.localScale.x); bool left = (flex.X < g.x) != (i == 1 && turn); f.localScale = new Vector3(left ? -size : size, size, size); }
                if (t > 2.4f && t < 5.6f && Random.value < 0.3f) fx.Mote(ToWorld(g.x + Random.Range(-130f, 130f), map.groundY + 12f, -0.95f), Vector3.up * 0.7f, new Color(0.7f, 0.95f, 0.95f), 0.11f, 0.7f);
            }
            foreach (var kv in lampGlows)
            {
                bool lit = kv.Key.lit;
                kv.Value.transform.localScale = Vector3.one * (lit ? 3.2f + 0.2f * Mathf.Sin(now * 4f) : 1.1f);
                FlexNyx.Gameplay.LevelFx.SetGlow(kv.Value, lit ? LampCol * 1.1f : LampCol * 0.12f);
                if (lit && Random.value < 0.05f) fx.Mote(kv.Value.transform.position + (Vector3)Random.insideUnitCircle * 0.3f, Vector3.up * 0.35f, LampCol, 0.07f, 1.1f);
            }
            foreach (var p in map.pages)
            {
                if (!pageViews.TryGetValue(p, out var v))
                {
                    v = Model("SketchPage", levelRoot) ?? Prim(PrimitiveType.Cube, levelRoot, new Color(1f, 0.95f, 0.8f));
                    v.localScale = Vector3.one * 0.55f; fx.Glow(v, BogPageCol * 0.6f, 2.3f);
                    pageViews[p] = v;
                }
                v.gameObject.SetActive(!p.got);
                if (p.got) continue;
                v.position = ToWorld(p.x, p.y + Mathf.Sin(now * 2.4f) * 5f, -0.2f);
                v.rotation = Quaternion.Euler(0f, Mathf.Sin(now * 1.8f) * 30f, Mathf.Sin(now * 1.3f) * 8f);
                if (Random.value < 0.06f) fx.Mote(v.position + (Vector3)Random.insideUnitCircle * 0.4f, Vector3.up * 0.4f, BogPageCol, 0.07f, 0.7f);
            }
            foreach (var h in map.hiddenBlocks)
                if (h.found && !hiddenViews.ContainsKey(h))
                    hiddenViews[h] = Stretch("Stump", levelRoot, h.x, h.y, h.w, h.h, 0.44f) ?? Box(levelRoot, h.x, h.y, h.w, h.h, 0.44f, new Color(0.75f, 0.6f, 0.3f));
            if (bogMoon != null)
            {
                // Far away: it drifts across slowly and stands right behind the last swings.
                float cx = (cam + screenW / 2f), d = (map.moonX - cx) / Ppu;
                bool near = Mathf.Abs(map.moonX - cx) < 3600f;
                bogMoon.gameObject.SetActive(near); bogHalo.enabled = near;
                var at = new Vector3(cx / Ppu + d * 0.8f, mainCam.transform.position.y + 1.7f, 24f);
                bogMoon.position = at; bogHalo.transform.position = at + Vector3.forward * 3f;
            }
        }

        void BogGUI(float w)
        {
            if (map.pages.Count > 0 || map.hiddenBlocks.Count > 0)
            {
                pageStyle ??= new GUIStyle(label) { alignment = TextAnchor.UpperRight, normal = { textColor = new Color(1f, 0.86f, 0.45f) } };
                int n = (pagesFound & 1) + (pagesFound >> 1 & 1) + (pagesFound >> 2 & 1);
                GUI.Label(new Rect(w - 216, 76, 200, 24), $"Pages {n}/3", pageStyle);
            }
            if (backFade > 0.01f)
            {
                var c = GUI.color; GUI.color = new Color(0.02f, 0.03f, 0.05f, Mathf.Clamp01(backFade * 1.3f));
                GUI.DrawTexture(new Rect(0, 0, w, H), Texture2D.whiteTexture); GUI.color = c;
            }
        }
    }
}
